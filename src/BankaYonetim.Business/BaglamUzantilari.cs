using BankaYonetim.Data;
using BankaYonetim.Entities.Hatalar;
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
        try
        {
            using var vtIslemi = baglam.Database.BeginTransaction();
            T sonuc = yapilacakIs();
            // Nesneler ancak Commit başarılı olunca "kaydedildi" sayılır; Commit hata verirse aşağıda geri alınabilsinler.
            baglam.SaveChanges(acceptAllChangesOnSuccess: false);
            vtIslemi.Commit();
            baglam.ChangeTracker.AcceptAllChanges();
            return sonuc;
        }
        catch (DbUpdateConcurrencyException)
        {
            baglam.BellektekiDegisiklikleriGeriAl();
            throw new KayitDegistiException();
        }
        catch
        {
            // Commit edilmeyen işlemi "using" veritabanında geri almıştır; sıra bellekte.
            baglam.BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }

    /// <summary>Kaydeder; kaydedilemezse yarım kalan değişikliklerin sonraki kayda karışmaması için belleği de geri alır.</summary>
    public static void KaydetYaDaGeriAl(this BankaDbContext baglam)
    {
        try
        {
            baglam.SaveChanges();
        }
        catch
        {
            baglam.BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }
}
