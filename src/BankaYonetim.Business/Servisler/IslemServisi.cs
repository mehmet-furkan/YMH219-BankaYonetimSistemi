using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public class IslemServisi : IIslemServisi
{
    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _saat;

    /// <param name="saat">Şimdiki zamanı veren fonksiyon. Testlerde sabit bir tarih verilebilsin diye dışarıdan alınır.</param>
    public IslemServisi(BankaDbContext baglam, Func<DateTime>? saat = null)
    {
        _baglam = baglam;
        _saat = saat ?? (() => DateTime.Now);
    }

    public Islem ParaYatir(string iban, decimal tutar, string aciklama, Personel personel)
    {
        var hesap = HesapGetir(iban);
        hesap.ParaYatir(tutar);
        var islem = YeniIslem(hesap, IslemTuru.Yatirma, tutar, aciklama, personel);
        Kaydet();
        return islem;
    }

    public Islem ParaCek(string iban, decimal tutar, string aciklama, Personel personel)
    {
        var hesap = HesapGetir(iban);
        var simdi = _saat();
        Hesap.TutarDogrula(tutar);
        GunlukLimitDenetle(hesap, tutar, simdi, personel);
        hesap.ParaCek(tutar, simdi);
        var islem = YeniIslem(hesap, IslemTuru.Cekme, tutar, aciklama, personel);
        Kaydet();
        return islem;
    }

    public (Islem Giden, Islem Gelen) Havale(string gonderenIban, string aliciIban, decimal tutar, string aciklama, Personel personel)
    {
        var gonderen = HesapGetir(gonderenIban);
        var alici = HesapGetir(aliciIban);
        if (gonderen.Id == alici.Id)
            throw new GecersizGirdiException("Gönderen ve alıcı hesap aynı olamaz.");
        if (gonderen.ParaBirimi != alici.ParaBirimi)
            throw new GecersizGirdiException(
                $"Farklı para birimli hesaplar arasında havale yapılamaz ({gonderen.ParaBirimi} → {alici.ParaBirimi}).");

        var simdi = _saat();
        Hesap.TutarDogrula(tutar);
        GunlukLimitDenetle(gonderen, tutar, simdi, personel);

        using var vtIslemi = _baglam.Database.BeginTransaction();
        try
        {
            gonderen.ParaCek(tutar, simdi);   // önce gönderenden düşülür
            alici.ParaYatir(tutar);           // alıcı kapalıysa burada hata çıkar; geri alma aşağıda

            var giden = YeniIslem(gonderen, IslemTuru.GidenHavale, tutar, aciklama, personel, alici);
            var gelen = YeniIslem(alici, IslemTuru.GelenHavale, tutar, aciklama, personel, gonderen);

            _baglam.SaveChanges();
            vtIslemi.Commit();
            return (giden, gelen);
        }
        catch
        {
            vtIslemi.Rollback();
            BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }

    public IReadOnlyList<Islem> HesapDokumu(int hesapId) =>
        _baglam.Islemler.Where(i => i.HesapId == hesapId)
            .OrderByDescending(i => i.Tarih).ThenByDescending(i => i.Id)
            .ToList();

    /// <summary>
    /// Vadesiz hesapta bugün yapılan çekme + giden havale toplamı ile yeni tutar günlük limiti aşamaz.
    /// Admin (şube müdürü) yetkisiyle yapılan işlemlerde limit uygulanmaz.
    /// </summary>
    private void GunlukLimitDenetle(Hesap hesap, decimal tutar, DateTime simdi, Personel personel)
    {
        if (hesap is not VadesizHesap vadesiz || personel.AdminMi)
            return;

        var gunBasi = simdi.Date;
        var gunSonu = gunBasi.AddDays(1);
        // SQLite decimal'i metin olarak sakladığı için toplamı SQL'de değil bellekte alıyoruz.
        decimal bugunku = _baglam.Islemler
            .Where(i => i.HesapId == hesap.Id
                        && (i.Tur == IslemTuru.Cekme || i.Tur == IslemTuru.GidenHavale)
                        && i.Tarih >= gunBasi && i.Tarih < gunSonu)
            .Select(i => i.Tutar)
            .ToList()
            .Sum();

        if (bugunku + tutar > vadesiz.GunlukLimit)
            throw new LimitAsildiException(vadesiz.GunlukLimit, Math.Max(0, vadesiz.GunlukLimit - bugunku));
    }

    private Hesap HesapGetir(string iban)
    {
        string temiz = (iban ?? "").Replace(" ", "").ToUpperInvariant();
        return _baglam.Hesaplar.FirstOrDefault(h => h.Iban == temiz)
               ?? throw new GecersizGirdiException($"{iban} numaralı hesap bulunamadı.");
    }

    private Islem YeniIslem(Hesap hesap, IslemTuru tur, decimal tutar, string aciklama, Personel personel, Hesap? karsi = null)
    {
        var islem = new Islem
        {
            Tur = tur,
            Tutar = tutar,
            Tarih = _saat(),
            Aciklama = aciklama ?? "",
            HesapId = hesap.Id,
            KarsiHesapId = karsi?.Id,
            PersonelId = personel.Id,
            RiskPuani = 0 // yapay zekâ risk analizi Gün 5'te eklenecek
        };
        _baglam.Islemler.Add(islem);
        return islem;
    }

    private void Kaydet()
    {
        try
        {
            _baglam.SaveChanges();
        }
        catch
        {
            BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }

    /// <summary>
    /// Veritabanı geri alındıktan sonra bellekteki nesneleri de eski haline getirir;
    /// yoksa bir sonraki SaveChanges yarım kalmış bakiyeyi yanlışlıkla kaydedebilirdi.
    /// </summary>
    private void BellektekiDegisiklikleriGeriAl()
    {
        foreach (var kayit in _baglam.ChangeTracker.Entries().ToList())
        {
            if (kayit.State == EntityState.Added)
                kayit.State = EntityState.Detached;
            else if (kayit.State == EntityState.Modified)
                kayit.Reload();
        }
    }
}
