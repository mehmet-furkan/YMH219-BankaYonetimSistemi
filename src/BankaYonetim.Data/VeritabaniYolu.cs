namespace BankaYonetim.Data;

/// <summary>
/// Veritabanı dosyasının yeri. Dosya repoda değil, kullanıcının yerel uygulama klasöründe tutulur:
/// %LOCALAPPDATA%\BankaYonetim\banka.db
/// </summary>
public static class VeritabaniYolu
{
    public static string Klasor => DenemeKlasoru() ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BankaYonetim");

    public static string Varsayilan() => Path.Combine(Klasor, "banka.db");

    /// <summary>Eğitilmiş yapay zekâ modelinin dosyası; veritabanıyla aynı klasörde durur, repoya girmez.</summary>
    public static string RiskModeli() => Path.Combine(Klasor, "risk-modeli.zip");

    public static string BaglantiDizesi(string dosyaYolu) => $"Data Source={dosyaYolu}";

    /// <summary>
    /// Yalnızca Debug derlemede: BANKA_VERI_KLASORU ortam değişkeni verilirse o klasör kullanılır.
    /// Denemeler asıl veriye dokunmadan yapılabilsin diyedir; Release derlemede bu kod bulunmaz.
    /// </summary>
    private static string? DenemeKlasoru()
    {
#if DEBUG
        return Environment.GetEnvironmentVariable("BANKA_VERI_KLASORU");
#else
        return null;
#endif
    }
}
