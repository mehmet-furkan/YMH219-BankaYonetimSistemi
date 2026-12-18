using System.Diagnostics;
using System.IO;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>PDF ve Excel'e aktarmanın ortak adımları: dosya adı sor, yaz, istenirse aç.</summary>
public static class DosyaAktarim
{
    public const string PdfSuzgeci = "PDF dosyası (*.pdf)|*.pdf";
    public const string ExcelSuzgeci = "Excel dosyası (*.xlsx)|*.xlsx";

    public static void Kaydet(Control sahip, string suzgec, string onerilenAd, Action<string> yaz)
    {
        using var pencere = new SaveFileDialog
        {
            Filter = suzgec,
            FileName = string.Concat(onerilenAd.Split(Path.GetInvalidFileNameChars())),
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        };
        if (pencere.ShowDialog(sahip) != DialogResult.OK)
            return;
        try
        {
            yaz(pencere.FileName);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            // En sık neden: aynı adlı dosya Excel'de ya da PDF okuyucuda açık.
            XtraMessageBox.Show(sahip, "Dosya kaydedilemedi. Başka bir programda açıksa kapatıp yeniden deneyin.\n\n" + hata.Message,
                "Dışa aktarma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show(sahip, $"Kaydedildi:\n{pencere.FileName}\n\nDosya açılsın mı?", "Dışa aktarma",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }
        catch (System.ComponentModel.Win32Exception)
        {
            XtraMessageBox.Show(sahip, "Bu dosya türünü açacak bir program bulunamadı.", "Dışa aktarma",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
