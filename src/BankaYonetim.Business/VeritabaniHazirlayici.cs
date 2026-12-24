using BankaYonetim.Business.Servisler;
using BankaYonetim.Data;
using BankaYonetim.Data.OrnekVeri;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business;

/// <summary>Uygulama açılırken veritabanını kullanıma hazırlar.</summary>
public static class VeritabaniHazirlayici
{
    /// <summary>
    /// Bekleyen migration'ları uygular (dosya yoksa oluşturur). Veritabanı boşsa örnek veriyi yükler.
    /// Örnek veri yüklendiyse true döner.
    /// </summary>
    public static bool Hazirla(BankaDbContext baglam, DateTime? bugun = null)
    {
        SemaDegisecekseYedekle(baglam);
        baglam.Database.Migrate();
        if (!OrnekVeriYukleyici.BosMu(baglam))
        {
            IsGunuServisi.IlkGunuAc(baglam, bugun ?? DateTime.Now); // v1'den gelen veritabanında iş günü yoktur
            return false;
        }

        var kimlik = new KimlikServisi(baglam);
        OrnekVeriYukleyici.Yukle(baglam, kimlik.ParolaBelirle, bugun ?? DateTime.Now);
        IsGunuServisi.IlkGunuAc(baglam, bugun ?? DateTime.Now);
        return true;
    }

    /// <summary>
    /// Yeni sürüm tabloları değiştirecekse, önce veritabanının kopyasını aynı klasöre alır
    /// (ör. banka-yedek-20261224-153000.db). Yeni kurulumda yedeklenecek bir şey yoktur.
    /// </summary>
    private static void SemaDegisecekseYedekle(BankaDbContext baglam)
    {
        string dosya = new SqliteConnectionStringBuilder(baglam.Database.GetConnectionString()).DataSource;
        if (!File.Exists(dosya) || !baglam.Database.GetAppliedMigrations().Any() || !baglam.Database.GetPendingMigrations().Any())
            return;

        string yedek = Path.Combine(Path.GetDirectoryName(dosya)!, $"banka-yedek-{DateTime.Now:yyyyMMdd-HHmmss}.db");
        baglam.Database.ExecuteSql($"VACUUM INTO {yedek}"); // SQLite'ın tutarlı kopya alma komutu
    }
}
