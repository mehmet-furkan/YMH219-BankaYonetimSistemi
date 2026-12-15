using System.Globalization;
using BankaYonetim.Business;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;

namespace BankaYonetim.UI;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var tr = CultureInfo.GetCultureInfo("tr-TR");
        CultureInfo.DefaultThreadCurrentCulture = tr;
        CultureInfo.DefaultThreadCurrentUICulture = tr;
        Thread.CurrentThread.CurrentCulture = tr;
        Thread.CurrentThread.CurrentUICulture = tr;

        ApplicationConfiguration.Initialize();
        TemaAyari.Uygula();

        // Uygulama boyunca tek veritabanı bağlamı kullanılır (masaüstü, tek kullanıcı).
        using var baglam = BankaDbContext.Olustur();
        VeritabaniHazirlayici.Hazirla(baglam); // yoksa oluşturur, boşsa örnek veriyi yükler

        // Giriş kilidi sayaçları bu nesnede tutulduğu için oturum kapatılıp açılsa da aynı nesne kullanılır.
        var kimlik = new KimlikServisi(baglam);

        var komutSatiriGirisi = KomutSatirindanGiris(args, kimlik);

        while (true)
        {
            Personel? personel = komutSatiriGirisi;
            komutSatiriGirisi = null; // yalnızca ilk açılışta kullanılır
            if (personel is null)
            {
                using var giris = new GirisFormu(kimlik);
                if (giris.ShowDialog() != DialogResult.OK || giris.GirisYapan is null)
                    return;
                personel = giris.GirisYapan;
            }

            // Ana form bir sonraki adımda eklenecek; şimdilik giriş yapanın adı gösterilir.
            Application.Run(new DevExpress.XtraEditors.XtraForm
            {
                Text = $"Banka Yönetim Sistemi - {personel.AdSoyad}",
                Width = 1280, Height = 800, StartPosition = FormStartPosition.CenterScreen
            });
            return;
        }
    }

    /// <summary>
    /// Yalnızca Debug derlemede: "--giris kullaniciAdi parola" ile giriş ekranı atlanır.
    /// Ekran görüntüsü almak ve otomatik denemeler içindir. Parola yine KimlikServisi ile doğrulanır;
    /// Release derlemede bu kod hiç bulunmaz.
    /// </summary>
    private static Personel? KomutSatirindanGiris(string[] args, KimlikServisi kimlik)
    {
#if DEBUG
        int i = Array.IndexOf(args, "--giris");
        if (i >= 0 && i + 2 < args.Length)
            return kimlik.GirisYap(args[i + 1], args[i + 2]);
#endif
        return null;
    }
}
