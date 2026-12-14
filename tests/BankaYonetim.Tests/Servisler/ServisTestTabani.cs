using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Musteriler;
using BankaYonetim.Tests.Veri;

namespace BankaYonetim.Tests.Servisler;

/// <summary>
/// Servis testlerinin ortak hazırlığı: bellek içi veritabanı, bir şube,
/// bir gişe ve bir admin personeli, elle ilerletilebilen bir saat.
/// </summary>
public abstract class ServisTestTabani : IDisposable
{
    protected readonly TestVeritabani Vt = new();
    protected readonly BankaDbContext Baglam;
    protected readonly Sube Sube;
    protected readonly Personel Gise;
    protected readonly Personel Admin;

    /// <summary>Servislere verilen saat; testler bunu ileri alarak zamanı yönetir.</summary>
    protected DateTime Simdi = new(2026, 12, 15, 10, 0, 0);
    protected DateTime Saat() => Simdi;

    protected ServisTestTabani()
    {
        Baglam = Vt.YeniBaglam();
        Sube = new Sube { Ad = "Merkez", Il = "Ankara" };
        Gise = new Personel { AdSoyad = "Gişe Görevlisi", KullaniciAdi = "gise", Rol = RolTipi.Gise, Sube = Sube };
        Admin = new Personel { AdSoyad = "Şube Müdürü", KullaniciAdi = "admin", Rol = RolTipi.Admin, Sube = Sube };
        Baglam.AddRange(Sube, Gise, Admin);
        Baglam.SaveChanges();
    }

    public void Dispose()
    {
        Baglam.Dispose();
        Vt.Dispose();
    }

    /// <summary>Algoritmaya uyan sahte bir TCKN üretir (gerçek kişiye ait değildir).</summary>
    protected static string Tckn(int sira)
    {
        int[] h = (100_000_000 + sira).ToString().Select(c => c - '0').ToArray();
        int tekler = h[0] + h[2] + h[4] + h[6] + h[8];
        int ciftler = h[1] + h[3] + h[5] + h[7];
        int onuncu = ((tekler * 7 - ciftler) % 10 + 10) % 10;
        int onbirinci = (h.Sum() + onuncu) % 10;
        return string.Concat(h) + onuncu + onbirinci;
    }

    protected BireyselMusteri YeniBireysel(int sira = 1) => new()
    {
        Ad = "Deneme", Soyad = $"Kişi{sira}", Tckn = Tckn(sira),
        Telefon = "05320000000", Eposta = $"kisi{sira}@ornek.com", SubeId = Sube.Id
    };
}
