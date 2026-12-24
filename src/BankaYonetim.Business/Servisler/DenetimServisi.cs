using BankaYonetim.Data;
using BankaYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>Servislerin yaptıkları işi denetim kaydına yazmak için kullandığı arayüz.</summary>
public interface IDenetim
{
    /// <summary>
    /// Kaydı bağlama ekler ama kaydetmez; asıl değişiklikle aynı SaveChanges içinde yazılır.
    /// Böylece işlem başarısız olursa "yapıldı" diye bir kayıt da kalmaz.
    /// </summary>
    void Yaz(string olay, string aciklama);
}

public record DenetimSatiri(int Id, DateTime Zaman, DateTime IsTarihi, string Kullanici, string Rol, string Olay, string Aciklama);

public class DenetimServisi : IDenetim
{
    private const int AciklamaSiniri = 300;

    private readonly BankaDbContext _baglam;
    private readonly IIsGunu _isGunu;
    private readonly Func<DateTime> _gercekSaat;

    /// <summary>Oturumu açık personel. Giriş yapılmamışsa null.</summary>
    public Personel? Kullanici { get; set; }

    public DenetimServisi(BankaDbContext baglam, IIsGunu isGunu, Func<DateTime>? gercekSaat = null)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _gercekSaat = gercekSaat ?? (() => DateTime.Now);
    }

    public void Yaz(string olay, string aciklama) =>
        _baglam.DenetimKayitlari.Add(new DenetimKaydi
        {
            Zaman = _gercekSaat(),
            IsTarihi = _isGunu.Bugun,
            PersonelId = Kullanici?.Id,
            Olay = olay,
            Aciklama = aciklama.Length <= AciklamaSiniri ? aciklama : aciklama[..AciklamaSiniri]
        });

    /// <summary>İki iş tarihi arasındaki kayıtlar, yeniden eskiye. Yalnızca yönetici görebilir.</summary>
    public IReadOnlyList<DenetimSatiri> Listele(DateTime baslangic, DateTime bitis)
    {
        Yetki.AdminIste(Kullanici);
        return _baglam.DenetimKayitlari.AsNoTracking().Include(k => k.Personel)
            .Where(k => k.IsTarihi >= baslangic.Date && k.IsTarihi <= bitis.Date)
            .OrderByDescending(k => k.Id)
            .ToList()
            .Select(k => new DenetimSatiri(k.Id, k.Zaman, k.IsTarihi, k.Personel?.AdSoyad ?? "(giriş yok)",
                k.Personel is null ? "" : k.Personel.AdminMi ? "Yönetici" : "Gişe", k.Olay, k.Aciklama))
            .ToList();
    }
}
