using System.Globalization;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>Onay Merkezi tablosunun bir satırı.</summary>
public record TalepSatiri(int Id, DateTime IstekZamani, string Isteyen, string Tur, string Musteri, string Iban, string KarsiIban,
    decimal Tutar, string ParaBirimi, string Neden, int RiskPuani, string RiskNedeni, string Aciklama,
    TalepDurumu Durum, string DurumAdi, string KararVeren, DateTime? KararZamani, string KararNotu)
{
    /// <summary>Satırın altında görünen açıklama: onay nedeni, yapay zekânın gerekçesi ve varsa karar notu.</summary>
    public string Ayrinti => string.Join("   •   ", new[]
    {
        Neden, RiskNedeni, KarsiIban.Length > 0 ? "Alıcı: " + KarsiIban : "", Aciklama,
        KararNotu.Length > 0 ? "Karar notu: " + KararNotu : ""
    }.Where(m => m.Length > 0));
}

/// <summary>
/// Çift göz ilkesi: gişenin limiti aşan ya da riskli işlemi yönetici onaylamadan yapılmaz.
/// </summary>
public class OnayServisi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly BankaDbContext _baglam;
    private readonly IslemServisi _islemler;
    private readonly IIsGunu _isGunu;
    private readonly IDenetim _denetim;

    public OnayServisi(BankaDbContext baglam, IslemServisi islemler, IIsGunu isGunu, IDenetim denetim)
    {
        _baglam = baglam;
        _islemler = islemler;
        _isGunu = isGunu;
        _denetim = denetim;
    }

    /// <param name="gerekce">İşlem denenince alınan hata; onayın neden gerektiğini taşır.</param>
    public OnayTalebi CekmeIste(string iban, decimal tutar, string aciklama, Personel isteyen, OnayGerekliException gerekce) =>
        TalepOlustur(TalepTuru.Cekme, _islemler.HesapGetir(iban), null, tutar, aciklama, isteyen, gerekce);

    public OnayTalebi HavaleIste(string gonderenIban, string aliciIban, decimal tutar, string aciklama, Personel isteyen,
        OnayGerekliException gerekce) =>
        TalepOlustur(TalepTuru.Havale, _islemler.HesapGetir(gonderenIban), _islemler.HesapGetir(aliciIban), tutar, aciklama, isteyen, gerekce);

    private OnayTalebi TalepOlustur(TalepTuru tur, Hesap hesap, Hesap? karsi, decimal tutar, string aciklama, Personel isteyen,
        OnayGerekliException gerekce)
    {
        _isGunu.IslemeAcikOlmali();
        int? karsiId = karsi?.Id;
        // SQLite decimal'i metin olarak sakladığı için tutar bellekte karşılaştırılır.
        var ayni = _baglam.OnayTalepleri.AsNoTracking()
            .Where(t => t.Durum == TalepDurumu.Bekliyor && t.Tur == tur && t.HesapId == hesap.Id && t.KarsiHesapId == karsiId)
            .ToList().FirstOrDefault(t => t.Tutar == tutar);
        if (ayni is not null)
            throw new BankaException($"Aynı işlem için {ayni.Id} numaralı talep zaten onay bekliyor.");

        var talep = new OnayTalebi
        {
            Tur = tur, HesapId = hesap.Id, KarsiHesapId = karsi?.Id, Tutar = tutar, Aciklama = aciklama ?? "",
            IsteyenId = isteyen.Id, IstekZamani = _isGunu.Simdi()
        };
        talep.NedenYaz(gerekce.Neden, gerekce.RiskPuani, gerekce.RiskNedeni);
        return _baglam.TekIslemde(() =>
        {
            _baglam.OnayTalepleri.Add(talep);
            _denetim.Yaz("Onay istendi", $"{TurAdi(tur)}: {IbanYardimcisi.Bicimle(hesap.Iban)}, " +
                $"{tutar.ToString("N2", Tr)} {hesap.ParaBirimi} ({NedenMetni(talep.Neden)})");
            return talep;
        });
    }

    /// <summary>
    /// Talebi onaylar ve işlemi yapar. Bakiye yetmiyorsa ya da hesap kapandıysa para hareketi olmaz ve talep "geçersiz"
    /// olur. Talep beklerken yeni bir neden çıktıysa (ör. limit de aşılır olduysa) onay geri çevrilir, yönetici yeniden bakar.
    /// </summary>
    /// <returns>İşlem yapıldıysa Onaylandi, yapılamadıysa Gecersiz.</returns>
    public TalepDurumu Onayla(int talepId, Personel yonetici)
    {
        var talep = KararaHazirla(talepId, yonetici);
        try
        {
            return _baglam.TekIslemde(() =>
            {
                talep.KararVer(TalepDurumu.Onaylandi, yonetici, _isGunu.Simdi());
                _denetim.Yaz("Talep onaylandı", TalepMetni(talep));
                _islemler.TalebiUygula(talep);
                return TalepDurumu.Onaylandi;
            });
        }
        catch (KayitDegistiException)
        {
            throw; // talep ya da bakiye bu sırada değişti: talep bekler, yönetici güncel bilgiyle yeniden dener
        }
        catch (KasaException)
        {
            throw; // gişenin kasası kapalı ya da parası yetersiz: kasa hazır olunca aynı talep onaylanabilir
        }
        catch (OnayGerekliException yeni)
        {
            _baglam.TekIslemde(() =>
            {
                talep.NedenYaz(talep.Neden | yeni.Neden, yeni.RiskPuani, yeni.RiskNedeni);
                return 0;
            });
            throw new BankaException(
                $"Talep beklerken koşullar değişti: {NedenMetni(yeni.Neden)}. İşlem yapılmadı; bilgileri yeniden inceleyip karar verin.");
        }
        catch (BankaException hata)
        {
            return Sonuclandir(talep, TalepDurumu.Gecersiz, yonetici, hata.Message, "Talep geçersiz oldu");
        }
    }

    public void Reddet(int talepId, Personel yonetici, string gerekce)
    {
        var talep = KararaHazirla(talepId, yonetici);
        if (string.IsNullOrWhiteSpace(gerekce))
            throw new GecersizGirdiException("Ret gerekçesi yazılmalı.");
        Sonuclandir(talep, TalepDurumu.Reddedildi, yonetici, gerekce.Trim(), "Talep reddedildi");
    }

    /// <summary>Yönetici bütün talepleri, gişe yalnızca kendi istediklerini görür; yeniden eskiye.</summary>
    public IReadOnlyList<TalepSatiri> Listele(Personel bakan, TalepDurumu? durum = null) =>
        _baglam.OnayTalepleri.AsNoTracking()
            .Include(t => t.Hesap!).ThenInclude(h => h.Musteri).Include(t => t.KarsiHesap)
            .Include(t => t.Isteyen).Include(t => t.KararVeren)
            .Where(t => (bakan.Rol == RolTipi.Admin || t.IsteyenId == bakan.Id) && (durum == null || t.Durum == durum))
            .OrderByDescending(t => t.Id)
            .ToList()
            .Select(t => new TalepSatiri(t.Id, t.IstekZamani, t.Isteyen!.AdSoyad, TurAdi(t.Tur), t.Hesap!.Musteri!.GorunenAd,
                IbanYardimcisi.Bicimle(t.Hesap.Iban), t.KarsiHesap is null ? "" : IbanYardimcisi.Bicimle(t.KarsiHesap.Iban),
                t.Tutar, t.Hesap.ParaBirimi.ToString(), NedenMetni(t.Neden), t.RiskPuani, t.RiskNedeni, t.Aciklama,
                t.Durum, DurumAdi(t.Durum), t.KararVeren?.AdSoyad ?? "", t.KararZamani, t.KararNotu))
            .ToList();

    public int BekleyenSayisi(Personel bakan) =>
        _baglam.OnayTalepleri.Count(t => t.Durum == TalepDurumu.Bekliyor && (bakan.Rol == RolTipi.Admin || t.IsteyenId == bakan.Id));

    /// <summary>Talebi güncel haliyle okur ve bu yöneticinin karar verebileceğini denetler.</summary>
    private OnayTalebi KararaHazirla(int talepId, Personel yonetici)
    {
        Yetki.AdminIste(yonetici);
        _isGunu.IslemeAcikOlmali();
        var talep = _baglam.OnayTalepleri.Find(talepId) ?? throw new GecersizGirdiException("Talep bulunamadı.");
        _baglam.Entry(talep).Reload();
        if (talep.Durum != TalepDurumu.Bekliyor)
            throw new BankaException("Bu talep daha önce karara bağlanmış.");
        if (talep.IsteyenId == yonetici.Id)
            throw new BankaException("Kendi talebinizi onaylayamazsınız; kararı başka bir yönetici vermeli.");
        return talep;
    }

    private TalepDurumu Sonuclandir(OnayTalebi talep, TalepDurumu karar, Personel yonetici, string not, string olay) =>
        _baglam.TekIslemde(() =>
        {
            talep.KararVer(karar, yonetici, _isGunu.Simdi(), not.Length <= 200 ? not : not[..200]);
            _denetim.Yaz(olay, $"{TalepMetni(talep)}. {not}");
            return karar;
        });

    private static string TalepMetni(OnayTalebi t) => $"#{t.Id} {TurAdi(t.Tur)}, {t.Tutar.ToString("N2", Tr)}";

    private static string TurAdi(TalepTuru tur) => tur == TalepTuru.Cekme ? "Para çekme" : "Havale";

    public static string NedenMetni(OnayNedeni neden) => string.Join(", ", new[]
    {
        neden.HasFlag(OnayNedeni.Limit) ? "Günlük limit aşılıyor" : "",
        neden.HasFlag(OnayNedeni.Risk) ? "Yapay zekâ şüpheli buldu" : "",
        neden.HasFlag(OnayNedeni.PuanYok) ? "Risk puanı hesaplanamadı" : ""
    }.Where(m => m.Length > 0));

    private static string DurumAdi(TalepDurumu durum) => durum switch
    {
        TalepDurumu.Bekliyor => "Bekliyor",
        TalepDurumu.Onaylandi => "Onaylandı",
        TalepDurumu.Reddedildi => "Reddedildi",
        TalepDurumu.Gecersiz => "Geçersiz",
        _ => "Süresi doldu"
    };
}
