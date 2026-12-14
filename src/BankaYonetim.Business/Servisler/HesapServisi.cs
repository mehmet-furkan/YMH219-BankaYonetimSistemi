using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Business.Servisler;

public class HesapServisi : IHesapServisi
{
    /// <summary>Projedeki hayali bankanın 5 haneli banka kodu (IBAN'ın 5-9. haneleri).</summary>
    public const string BankaKodu = "00999";

    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _saat;

    public HesapServisi(BankaDbContext baglam, Func<DateTime>? saat = null)
    {
        _baglam = baglam;
        _saat = saat ?? (() => DateTime.Now);
    }

    public VadesizHesap VadesizAc(int musteriId, Personel personel, decimal ilkYatirma = 0, decimal gunlukLimit = 50_000m)
    {
        if (gunlukLimit <= 0)
            throw new GecersizGirdiException("Günlük limit sıfırdan büyük olmalı.");
        return Ac(new VadesizHesap { GunlukLimit = gunlukLimit }, musteriId, personel, ilkYatirma);
    }

    public VadeliHesap VadeliAc(int musteriId, Personel personel, DateTime vadeBitis, decimal faizOrani, decimal ilkYatirma = 0)
    {
        if (vadeBitis.Date <= _saat().Date)
            throw new GecersizGirdiException("Vade bitiş tarihi bugünden sonra olmalı.");
        if (faizOrani <= 0 || faizOrani >= 1)
            throw new GecersizGirdiException("Faiz oranı 0 ile 1 arasında olmalı (ör. 0,40 = %40).");
        return Ac(new VadeliHesap { VadeBitis = vadeBitis.Date, FaizOrani = faizOrani }, musteriId, personel, ilkYatirma);
    }

    public DovizHesap DovizAc(int musteriId, Personel personel, ParaBirimi paraBirimi, decimal ilkYatirma = 0)
    {
        DovizHesap.ParaBirimiDogrula(paraBirimi);
        return Ac(new DovizHesap { ParaBirimi = paraBirimi }, musteriId, personel, ilkYatirma);
    }

    public void Kapat(int hesapId)
    {
        var hesap = _baglam.Hesaplar.Find(hesapId) ?? throw new GecersizGirdiException("Hesap bulunamadı.");
        hesap.Kapat(_saat());
        _baglam.SaveChanges();
    }

    public Hesap? IbanIleBul(string iban)
    {
        string temiz = iban.Replace(" ", "").ToUpperInvariant();
        return _baglam.Hesaplar.FirstOrDefault(h => h.Iban == temiz);
    }

    public IReadOnlyList<Hesap> MusteriHesaplari(int musteriId) =>
        _baglam.Hesaplar.Where(h => h.MusteriId == musteriId).OrderBy(h => h.Id).ToList();

    /// <summary>Bütün hesap türleri için ortak açılış adımları (generic: T hangi hesap türüyse o döner).</summary>
    private T Ac<T>(T hesap, int musteriId, Personel personel, decimal ilkYatirma) where T : Hesap
    {
        var musteri = _baglam.Musteriler.Find(musteriId) ?? throw new GecersizGirdiException("Müşteri bulunamadı.");
        if (!musteri.Aktif)
            throw new BankaException("Pasif müşteriye hesap açılamaz.");
        if (ilkYatirma < 0)
            throw new GecersizGirdiException("İlk yatırma tutarı negatif olamaz.");

        var simdi = _saat();
        hesap.MusteriId = musteri.Id;
        hesap.AcilisTarihi = simdi;
        hesap.Iban = IbanYardimcisi.Uret(BankaKodu, YeniHesapNo());

        if (ilkYatirma > 0)
        {
            hesap.ParaYatir(ilkYatirma);
            hesap.Islemler.Add(new Islem
            {
                Tur = IslemTuru.Yatirma, Tutar = ilkYatirma, Tarih = simdi,
                Aciklama = "Hesap açılışı", PersonelId = personel.Id
            });
        }

        _baglam.Hesaplar.Add(hesap);
        _baglam.SaveChanges();
        return hesap;
    }

    /// <summary>Bankamızın IBAN'larındaki 16 haneli hesap numaralarının en büyüğünün bir fazlası.</summary>
    private long YeniHesapNo()
    {
        // IBAN: TR + 2 kontrol + 5 banka kodu + 1 rezerv + 16 hesap no
        return _baglam.Hesaplar.Select(h => h.Iban).ToList()
            .Where(iban => iban.Length == IbanYardimcisi.Uzunluk && iban.Substring(4, 5) == BankaKodu)
            .Select(iban => long.Parse(iban[10..]))
            .DefaultIfEmpty(0)
            .Max() + 1;
    }
}
