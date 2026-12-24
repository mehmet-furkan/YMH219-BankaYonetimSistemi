using System.Globalization;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Business.GunSonu;

/// <summary>
/// Yeni günde vadesi dolan hesapların faizini yatırır. Müşterinin talimatına göre hesap yenilenir ya da
/// para vadesiz hesaba aktarılıp vadeli hesap kapatılır. Müşteri böylece vade günü parasını kullanabilir.
/// </summary>
public class VadeAdimi(BankaDbContext baglam) : IGunSonuAdimi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public string Calistir(GunSonuBilgisi bilgi)
    {
        var hesaplar = VadesiGelenler(baglam, bilgi.YeniGun).ToList();
        decimal toplamFaiz = 0;
        foreach (var hesap in hesaplar)
        {
            var faiz = hesap.VadeyiIsle(bilgi.YeniGun);
            toplamFaiz += faiz.Net;
            if (faiz.Net > 0)
                Kaydet(hesap, IslemTuru.Faiz, faiz.Net, bilgi,
                    $"Vade sonu faizi (brüt {faiz.Brut.ToString("N2", Tr)}, stopaj {faiz.Stopaj.ToString("N2", Tr)})");

            if (hesap.Talimat == VadeTalimati.VadesizeAktar)
                VadesizeAktar(hesap, bilgi);
        }

        return hesaplar.Count == 0
            ? "Vadesi gelen hesap yok."
            : $"{hesaplar.Count} hesabın vadesi işlendi, {toplamFaiz.ToString("N2", Tr)} TL net faiz ödendi.";
    }

    /// <summary>Verilen güne kadar vadesi dolmuş, faizi henüz ödenmemiş ve inceleme beklemeyen hesaplar.</summary>
    public static IQueryable<VadeliHesap> VadesiGelenler(BankaDbContext baglam, DateTime gun)
    {
        var ertesiGun = gun.Date.AddDays(1);
        return baglam.Hesaplar.OfType<VadeliHesap>()
            .Where(h => h.Durum == HesapDurumu.Aktif && !h.VadeIslendi && !h.IncelemeGerekli && h.VadeBitis < ertesiGun)
            .OrderBy(h => h.Id);
    }

    /// <summary>
    /// Müşterinin en eski vadesiz hesabına aktarır. Vadesiz hesabı yoksa ya da tutar tek işlem sınırını
    /// aşıyorsa para vadeli hesapta kalır ve gişeden çekilebilir.
    /// </summary>
    private void VadesizeAktar(VadeliHesap hesap, GunSonuBilgisi bilgi)
    {
        var hedef = baglam.Hesaplar.OfType<VadesizHesap>()
            .Where(h => h.MusteriId == hesap.MusteriId && h.Durum == HesapDurumu.Aktif)
            .OrderBy(h => h.Id)
            .FirstOrDefault();
        decimal tutar = hesap.Bakiye;
        if (hedef is null || tutar <= 0 || tutar > Hesap.EnYuksekTekIslem)
            return;

        hesap.ParaCek(tutar, bilgi.YeniGun);
        hedef.ParaYatir(tutar);
        Kaydet(hesap, IslemTuru.GidenHavale, tutar, bilgi, "Vade sonu aktarımı", hedef);
        Kaydet(hedef, IslemTuru.GelenHavale, tutar, bilgi, "Vade sonu aktarımı", hesap);
        hesap.Kapat(bilgi.YeniGun);
    }

    private void Kaydet(Hesap hesap, IslemTuru tur, decimal tutar, GunSonuBilgisi bilgi, string aciklama, Hesap? karsi = null) =>
        baglam.Islemler.Add(new Islem
        {
            Tur = tur, Tutar = tutar, Tarih = bilgi.YeniGun, Aciklama = aciklama,
            HesapId = hesap.Id, KarsiHesapId = karsi?.Id, PersonelId = bilgi.Yonetici.Id, Otomatik = true
        });
}
