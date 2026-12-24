using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>Bankanın takvimi. Para işlemleri bilgisayarın tarihine değil, açık iş gününe yazılır.</summary>
public interface IIsGunu
{
    /// <summary>Açık iş gününün tarihi.</summary>
    DateTime Bugun { get; }

    /// <summary>İş gününün tarihi ile bilgisayarın saati birlikte.</summary>
    DateTime Simdi();

    /// <summary>Açık gün gerçek tarihin kaç gün gerisinde? Güncelse ya da ilerideyse 0.</summary>
    int GeridekiGun { get; }

    /// <summary>Gün sonu ileri alınarak gelecekteki bir tarihe geçildiyse true.</summary>
    bool DemoTarihiMi { get; }

    /// <summary>Eski gün kapatılmadan yeni para işlemi yapılmasını engeller.</summary>
    void IslemeAcikOlmali();
}

public class IsGunuServisi : IIsGunu
{
    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _gercekSaat;

    public IsGunuServisi(BankaDbContext baglam, Func<DateTime>? gercekSaat = null)
    {
        _baglam = baglam;
        _gercekSaat = gercekSaat ?? (() => DateTime.Now);
    }

    // Her seferinde veritabanından okunur: gün başka bir pencereden kapatılmış olabilir.
    public DateTime Bugun =>
        _baglam.IsGunleri.AsNoTracking().Where(g => g.Acik).Select(g => (DateTime?)g.Tarih).FirstOrDefault()
        ?? throw new BankaException("Açık iş günü bulunamadı.");

    public DateTime Simdi() => Bugun + _gercekSaat().TimeOfDay;

    public int GeridekiGun => Math.Max(0, (_gercekSaat().Date - Bugun).Days);

    public bool DemoTarihiMi => Bugun > _gercekSaat().Date;

    public void IslemeAcikOlmali()
    {
        int geride = GeridekiGun;
        if (geride > 0)
            throw new BankaException(
                $"{Bugun:dd.MM.yyyy} günü henüz kapatılmamış ({geride} gün geride). " +
                "Yönetici Gün Sonu ekranından eski günleri kapatmadan para işlemi yapılamaz.");
    }

    /// <summary>Hiç iş günü yoksa verilen tarihi ilk iş günü olarak açar.</summary>
    public static void IlkGunuAc(BankaDbContext baglam, DateTime tarih)
    {
        if (baglam.IsGunleri.Any())
            return;
        baglam.IsGunleri.Add(new IsGunu { Tarih = tarih.Date });
        baglam.SaveChanges();
    }
}
