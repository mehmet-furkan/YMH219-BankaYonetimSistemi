using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>Bir müşterinin bankadaki bütün durumu tek yerde.</summary>
public record MusteriOzeti(string MusteriNo, string Ad, string Tur, string MaskeliKimlik, string Telefon, string Sube, DateTime KayitTarihi,
    decimal TlVarlik, string DovizVarlik, decimal KrediBorcu, decimal AylikTaksit, int GecikenKredi, int BekleyenSupheli,
    IReadOnlyList<HesapListesiSatiri> Hesaplar, IReadOnlyList<KrediSatiri> Krediler, IReadOnlyList<IslemSatiri> SonIslemler);

public class MusteriOzetServisi(BankaDbContext baglam, IHesapServisi hesaplar, IIslemServisi islemler, KrediServisi krediler)
{
    private const int SonIslemSayisi = 50;

    public MusteriOzeti Getir(int musteriId)
    {
        var m = baglam.Musteriler.AsNoTracking().Include(x => x.Sube).FirstOrDefault(x => x.Id == musteriId)
            ?? throw new GecersizGirdiException("Müşteri bulunamadı.");
        // Müşteri no her müşteride farklı olduğu için arama metni olarak kullanılabilir.
        var hesapListesi = hesaplar.Listele(m.MusteriNo, kapalilariDeGetir: true);
        var krediListesi = krediler.Listele(KrediSuzgeci.Tumu, musteriId);
        var sonIslemler = islemler.Listele(new IslemSuzgeci { Metin = m.MusteriNo, EnFazlaSatir = SonIslemSayisi });
        int supheli = baglam.Islemler.Count(i => i.Hesap!.MusteriId == musteriId
            && i.RiskPuani >= Islem.SupheliEsigi && i.IncelemeDurumu == IncelemeDurumu.Bekliyor);

        var aktif = krediListesi.Where(k => k.Durum == KrediDurumu.Aktif).ToList();
        string doviz = string.Join(" · ", hesapListesi.Where(h => h.Aktif && h.ParaBirimi != "TRY").GroupBy(h => h.ParaBirimi)
            .Select(g => $"{g.Sum(h => h.Bakiye):N2} {g.Key}"));
        return new MusteriOzeti(m.MusteriNo, m.GorunenAd, m.TurAdi, KimligiMaskele(m.KimlikNo), m.Telefon, m.Sube?.Ad ?? "", m.KayitTarihi,
            hesapListesi.Where(h => h.Aktif && h.ParaBirimi == "TRY").Sum(h => h.Bakiye), doviz.Length == 0 ? "Döviz hesabı yok" : doviz,
            aktif.Sum(k => k.KalanAnapara), aktif.Sum(k => k.AylikTaksit), aktif.Count(k => k.GecikenGun > 0), supheli,
            hesapListesi, krediListesi, sonIslemler);
    }

    /// <summary>Kimlik numarasının yalnızca ilk üç ve son iki hanesi görünür: 123******90.</summary>
    public static string KimligiMaskele(string no) =>
        no.Length <= 5 ? no : no[..3] + new string('*', no.Length - 5) + no[^2..];
}
