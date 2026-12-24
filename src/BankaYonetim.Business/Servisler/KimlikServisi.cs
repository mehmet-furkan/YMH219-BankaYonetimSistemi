using System.Security.Cryptography;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>
/// Personel girişi. Parolalar PBKDF2 (SHA-256, 100.000 tur) ile tuzlanıp özetlenir:
/// aynı parola her personelde farklı özet verir ve özetten parola geri bulunamaz.
/// </summary>
public class KimlikServisi : IKimlikServisi
{
    public const int Tur = 100_000;
    public const int TuzBoyu = 16;     // bayt
    public const int OzetBoyu = 32;    // bayt
    public const int EnFazlaHata = 3;
    public static readonly TimeSpan KilitSuresi = TimeSpan.FromSeconds(30);

    private const string GenelHata = "Kullanıcı adı ya da parola hatalı.";

    /// <summary>Olmayan kullanıcıda da aynı sürede cevap vermek için kullanılan sahte tuz.</summary>
    private static readonly byte[] SahteTuz = new byte[TuzBoyu];

    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _saat;
    private readonly IDenetim? _denetim;

    /// <summary>Kullanıcı adı → (üst üste hatalı deneme sayısı, kilidin biteceği an). Yalnızca bellekte tutulur.</summary>
    private readonly Dictionary<string, (int Hata, DateTime? KilitBitis)> _denemeler = new(StringComparer.OrdinalIgnoreCase);

    public KimlikServisi(BankaDbContext baglam, Func<DateTime>? saat = null, IDenetim? denetim = null)
    {
        _baglam = baglam;
        _saat = saat ?? (() => DateTime.Now);
        _denetim = denetim;
    }

    public void ParolaBelirle(Personel personel, string parola)
    {
        if (string.IsNullOrEmpty(parola) || parola.Length < 6)
            throw new GecersizGirdiException("Parola en az 6 karakter olmalı.");

        byte[] tuz = RandomNumberGenerator.GetBytes(TuzBoyu);
        personel.Tuz = Convert.ToBase64String(tuz);
        personel.ParolaOzeti = Convert.ToBase64String(OzetHesapla(parola, tuz));

        // Kayıtlı personelse hemen kaydedilir; yeni personeli çağıran taraf ekleyip kaydeder.
        if (personel.Id == 0) return;
        if (_baglam.Entry(personel).State == EntityState.Detached)
            _baglam.Personeller.Update(personel);
        _baglam.KaydetYaDaGeriAl();
    }

    public Personel GirisYap(string kullaniciAdi, string parola)
    {
        string ad = (kullaniciAdi ?? "").Trim();
        var simdi = _saat();

        if (_denemeler.TryGetValue(ad, out var durum) && durum.KilitBitis is { } bitis)
        {
            if (simdi < bitis)
            {
                int kalan = (int)Math.Ceiling((bitis - simdi).TotalSeconds);
                throw new BankaException($"Çok fazla hatalı deneme. {kalan} saniye sonra tekrar deneyin.");
            }
            _denemeler.Remove(ad); // kilit süresi doldu, sayaç sıfırdan başlar
        }

        var personel = _baglam.Personeller.FirstOrDefault(p => p.KullaniciAdi == ad);
        bool dogru = personel is not null
            ? ParolaDogruMu(parola ?? "", personel)
            : SahteDenetim(parola ?? "");

        if (!dogru)
        {
            HataKaydet(ad, simdi);
            // Yalnızca var olan kullanıcı yazılır: yanlışlıkla kullanıcı adı kutusuna girilen parola kayda geçmesin.
            if (personel is not null && _denetim is not null)
            {
                _denetim.Yaz("Hatalı giriş", $"{personel.KullaniciAdi} için yanlış parola girildi");
                _baglam.KaydetYaDaGeriAl();
            }
            throw new BankaException(GenelHata); // kullanıcı yok ile parola yanlış aynı mesajı verir
        }

        _denemeler.Remove(ad);
        if (!personel!.Aktif)
            throw new BankaException("Bu kullanıcı pasif durumda. Yöneticinize başvurun.");
        return personel;
    }

    private void HataKaydet(string ad, DateTime simdi)
    {
        int hata = _denemeler.TryGetValue(ad, out var d) ? d.Hata + 1 : 1;
        _denemeler[ad] = hata >= EnFazlaHata ? (0, simdi + KilitSuresi) : (hata, null);
    }

    private static bool ParolaDogruMu(string parola, Personel personel)
    {
        if (string.IsNullOrEmpty(personel.Tuz) || string.IsNullOrEmpty(personel.ParolaOzeti))
            return SahteDenetim(parola);

        byte[] beklenen = Convert.FromBase64String(personel.ParolaOzeti);
        byte[] hesaplanan = OzetHesapla(parola, Convert.FromBase64String(personel.Tuz));
        // Sabit sürede karşılaştırma: kaç baytın tuttuğu süreden anlaşılamaz.
        return CryptographicOperations.FixedTimeEquals(beklenen, hesaplanan);
    }

    private static bool SahteDenetim(string parola)
    {
        OzetHesapla(parola, SahteTuz);
        return false;
    }

    private static byte[] OzetHesapla(string parola, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(parola, tuz, Tur, HashAlgorithmName.SHA256, OzetBoyu);
}
