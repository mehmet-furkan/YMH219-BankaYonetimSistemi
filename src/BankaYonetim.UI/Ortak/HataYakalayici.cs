using System.IO;
using BankaYonetim.Data;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>
/// Hiçbir yerde yakalanmamış hataların son durağı: uygulama çökmek yerine Türkçe bir mesaj gösterir,
/// ayrıntıyı %LOCALAPPDATA%\BankaYonetim\hata.log dosyasına yazar.
/// </summary>
public static class HataYakalayici
{
    private static string GunlukDosyasi => Path.Combine(VeritabaniYolu.Klasor, "hata.log");

    /// <summary>İlk pencere açılmadan önce çağrılmalıdır.</summary>
    public static void Baslat()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
        {
            GunlugeYaz(e.Exception);
            XtraMessageBox.Show("Beklenmeyen bir hata oluştu. Son yaptığınız işlemi kontrol edip yeniden deneyin.\n\n" + e.Exception.Message,
                "Beklenmeyen hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) => GunlugeYaz(e.ExceptionObject as Exception);
    }

    private static void GunlugeYaz(Exception? hata)
    {
        try
        {
            Directory.CreateDirectory(VeritabaniYolu.Klasor);
            File.AppendAllText(GunlukDosyasi, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {hata}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (Exception)
        {
            // Günlük yazılamıyorsa yapacak bir şey yok; asıl hatanın mesajı yine gösterilir.
        }
    }
}
