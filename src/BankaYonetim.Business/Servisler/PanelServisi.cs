using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public interface IPanelServisi
{
    PanelOzeti Ozet();

    /// <summary>Son <paramref name="gun"/> günün (bugün dahil) günlük giriş-çıkışı; işlem olmayan gün 0 olarak gelir.</summary>
    IReadOnlyList<GunlukAkis> GunlukAkislar(int gun = 30);

    /// <summary>Her şubenin TL mevduatı, büyükten küçüğe.</summary>
    IReadOnlyList<SubeMevduati> SubeMevduatlari();
}

/// <summary>
/// Panel (ana sayfa) ekranının verileri. Döviz hesapları kur bilgisi olmadığı için
/// TL toplamlarına ve grafiğe eklenmez; ekranda bu açıkça yazılır.
/// </summary>
public class PanelServisi : IPanelServisi
{
    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _saat;

    public PanelServisi(BankaDbContext baglam, Func<DateTime>? saat = null)
    {
        _baglam = baglam;
        _saat = saat ?? (() => DateTime.Now);
    }

    public PanelOzeti Ozet()
    {
        var bugun = _saat().Date;
        var otuzGunOnce = bugun.AddDays(-29);
        var yarin = bugun.AddDays(1);

        int musteri = _baglam.Musteriler.Count(m => m.Aktif);
        int hesap = _baglam.Hesaplar.Count(h => h.Durum == HesapDurumu.Aktif);
        // SQLite decimal'i metin olarak sakladığı için toplam bellekte alınır.
        decimal mevduat = _baglam.Hesaplar
            .Where(h => h.Durum == HesapDurumu.Aktif && h.ParaBirimi == ParaBirimi.TRY)
            .Select(h => h.Bakiye).ToList().Sum();
        int son30 = _baglam.Islemler.Count(i => i.Tarih >= otuzGunOnce && i.Tarih < yarin);
        int bugunku = _baglam.Islemler.Count(i => i.Tarih >= bugun && i.Tarih < yarin);

        int supheli = _baglam.Islemler.Count(i =>
            i.RiskPuani >= Islem.SupheliEsigi && i.IncelemeDurumu == IncelemeDurumu.Bekliyor);

        return new PanelOzeti(musteri, hesap, mevduat, son30, bugunku, supheli);
    }

    public IReadOnlyList<GunlukAkis> GunlukAkislar(int gun = 30)
    {
        var bugun = _saat().Date;
        var ilkGun = bugun.AddDays(-(gun - 1));
        var yarin = bugun.AddDays(1);

        var islemler = _baglam.Islemler
            .Where(i => i.Tarih >= ilkGun && i.Tarih < yarin && i.Hesap!.ParaBirimi == ParaBirimi.TRY)
            .Select(i => new { i.Tarih, i.Tur, i.Tutar })
            .ToList();

        var gunlere = islemler.ToLookup(i => i.Tarih.Date);
        return Enumerable.Range(0, gun)
            .Select(k => ilkGun.AddDays(k))
            .Select(g => new GunlukAkis(g,
                gunlere[g].Where(i => GirisMi(i.Tur)).Sum(i => i.Tutar),
                gunlere[g].Where(i => !GirisMi(i.Tur)).Sum(i => i.Tutar)))
            .ToList();
    }

    public IReadOnlyList<SubeMevduati> SubeMevduatlari()
    {
        var hesaplar = _baglam.Hesaplar
            .Where(h => h.Durum == HesapDurumu.Aktif && h.ParaBirimi == ParaBirimi.TRY)
            .Select(h => new { SubeId = h.Musteri!.SubeId, h.Bakiye })
            .ToList();
        var subeler = _baglam.Subeler.AsNoTracking().ToList();

        return subeler
            .Select(s => new SubeMevduati(s.Ad, hesaplar.Where(h => h.SubeId == s.Id).Sum(h => h.Bakiye)))
            .OrderByDescending(s => s.TlMevduat)
            .ToList();
    }

    private static bool GirisMi(IslemTuru tur) =>
        tur is IslemTuru.Yatirma or IslemTuru.GelenHavale or IslemTuru.Faiz;
}
