using BankaYonetim.Data;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business;

internal static class BaglamUzantilari
{
    /// <summary>
    /// Kaydedilemeyen değişiklikleri bellekten de atar. Bağlam uygulama boyunca ortak kullanıldığı için
    /// bu yapılmazsa bir sonraki SaveChanges yarım kalmış bakiyeyi yanlışlıkla kaydedebilirdi.
    /// </summary>
    public static void BellektekiDegisiklikleriGeriAl(this BankaDbContext baglam)
    {
        foreach (var kayit in baglam.ChangeTracker.Entries().ToList())
        {
            if (kayit.State == EntityState.Added)
                kayit.State = EntityState.Detached;
            else if (kayit.State is EntityState.Modified or EntityState.Deleted)
                kayit.Reload();
        }
    }

    /// <summary>
    /// İşi tek veritabanı işlemi içinde yapar: hata çıkarsa hem veritabanı hem bellek eski haline döner.
    /// İş, arada SaveChanges çağırmamalıdır; kayıt en sonda bir kez yapılır.
    /// </summary>
    public static T TekIslemde<T>(this BankaDbContext baglam, Func<T> yapilacakIs)
    {
        using var vtIslemi = baglam.Database.BeginTransaction();
        try
        {
            T sonuc = yapilacakIs();
            baglam.SaveChanges();
            vtIslemi.Commit();
            return sonuc;
        }
        catch
        {
            vtIslemi.Rollback();
            baglam.BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }
}
