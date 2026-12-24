using BankaYonetim.Business.Servisler;
using BankaYonetim.Data;
using BankaYonetim.Data.OrnekVeri;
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
}
