using BankaYonetim.Business;
using BankaYonetim.Data;

namespace BankaYonetim.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Veritabanı yoksa oluşturulur, boşsa örnek veri yüklenir.
        using (var baglam = BankaDbContext.Olustur())
            VeritabaniHazirlayici.Hazirla(baglam);

        Application.Run(new Form { Text = "Banka Yönetim Sistemi", Width = 1280, Height = 800, StartPosition = FormStartPosition.CenterScreen });
    }
}
