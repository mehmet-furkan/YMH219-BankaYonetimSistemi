using System.Globalization;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>
/// Yanlış yapılan işlemi iptal eder. Kayıt silinmez; ters yönde ikinci bir kayıt atılır, böylece hesap dökümünde
/// hem işlem hem iptali görünür. Yalnızca yönetici, yalnızca işlemin yapıldığı iş gününde kullanabilir.
/// </summary>
public class IptalServisi(BankaDbContext baglam, IIsGunu isGunu, IDenetim denetim)
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public void IptalEt(int islemId, string gerekce, Personel yonetici)
    {
        Yetki.AdminIste(yonetici);
        isGunu.IslemeAcikOlmali();
        gerekce = (gerekce ?? "").Trim();
        if (gerekce.Length == 0)
            throw new GecersizGirdiException("İptal gerekçesi yazılmalı.");

        var secilen = baglam.Islemler.Find(islemId) ?? throw new GecersizGirdiException("İşlem bulunamadı.");
        baglam.Entry(secilen).Reload();
        Denetle(secilen);

        // Havalenin iki kaydı birlikte iptal edilir; önce para giren hesaptan geri alınır.
        var kayitlar = secilen.GrupNo is null
            ? [secilen]
            : baglam.Islemler.Where(i => i.GrupNo == secilen.GrupNo).ToList().OrderByDescending(i => i.GirisMi).ToList();
        var hesaplar = kayitlar.ToDictionary(i => i.Id, i => baglam.Hesaplar.Find(i.HesapId)!);
        if (hesaplar.Values.Any(h => h is VadeliHesap))
            throw new BankaException("Vadeli hesabın açılış işlemi iptal edilemez.");

        baglam.TekIslemde(() =>
        {
            foreach (var islem in kayitlar)
                TersKayitAt(islem, hesaplar[islem.Id], gerekce, yonetici);
            denetim.Yaz("İşlem iptal edildi", $"#{secilen.Id} {IslemServisi.TurAdi(secilen.Tur)}, " +
                $"{IbanYardimcisi.Bicimle(hesaplar[secilen.Id].Iban)}, {secilen.Tutar.ToString("N2", Tr)}: {gerekce}");
            return 0;
        });
    }

    private void Denetle(Islem islem)
    {
        bool iptalEdilebilir = islem.Tur is IslemTuru.Yatirma or IslemTuru.Cekme or IslemTuru.GidenHavale or IslemTuru.GelenHavale;
        if (islem.Otomatik || !iptalEdilebilir)
            throw new BankaException("Faiz, kredi ve iptal kayıtları iptal edilemez.");
        if (islem.IptalEdildi)
            throw new BankaException("Bu işlem daha önce iptal edilmiş.");
        if (islem.Tarih.Date != isGunu.Bugun)
            throw new BankaException("Yalnızca bugün yapılan işlem iptal edilebilir.");

        bool havale = islem.Tur is IslemTuru.GidenHavale or IslemTuru.GelenHavale;
        if (havale ? islem.GrupNo is null : islem.KasaOturumuId is null)
            throw new BankaException("Bu işlem programın önceki sürümünde yapıldığı için iptal edilemez.");
    }

    private void TersKayitAt(Islem islem, Hesap hesap, string gerekce, Personel yonetici)
    {
        var simdi = isGunu.Simdi();
        if (islem.GirisMi)
            hesap.ParaCek(islem.Tutar, simdi); // para harcandıysa yetersiz bakiye hatası verir, iptal yapılmaz
        else
            hesap.ParaYatir(islem.Tutar);

        // Nakit işlemde para, işlemin yapıldığı kasaya geri döner; kasa kapandıysa iptal edilemez.
        if (islem.KasaOturumuId is int kasaId)
            baglam.KasaOturumlari.Include(k => k.Bakiyeler).Single(k => k.Id == kasaId)
                .Hareket(hesap.ParaBirimi, islem.Tutar, giris: !islem.GirisMi);

        islem.IptalEdildi = true;
        string aciklama = $"#{islem.Id} iptali: {gerekce}";
        baglam.Islemler.Add(new Islem
        {
            Tur = islem.GirisMi ? IslemTuru.IptalCikis : IslemTuru.IptalGiris,
            Tutar = islem.Tutar, Tarih = simdi, Aciklama = aciklama.Length <= 200 ? aciklama : aciklama[..200],
            HesapId = islem.HesapId, KarsiHesapId = islem.KarsiHesapId, PersonelId = yonetici.Id,
            KasaOturumuId = islem.KasaOturumuId, IptalEdilenId = islem.Id, Otomatik = true
        });
    }
}
