namespace BankaYonetim.Data;

/// <summary>
/// Veritabanı dosyasının yeri. Dosya repoda değil, kullanıcının yerel uygulama klasöründe tutulur:
/// %LOCALAPPDATA%\BankaYonetim\banka.db
/// </summary>
public static class VeritabaniYolu
{
    public static string Klasor =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BankaYonetim");

    public static string Varsayilan() => Path.Combine(Klasor, "banka.db");

    public static string BaglantiDizesi(string dosyaYolu) => $"Data Source={dosyaYolu}";
}
