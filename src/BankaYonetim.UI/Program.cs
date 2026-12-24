using System.Globalization;
using BankaYonetim.Business;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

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
        HataYakalayici.Baslat();
        Tema.Baslat();
        DevExpress.XtraEditors.Controls.Localizer.Active = new TurkceMetinler();

        // Uygulama boyunca tek veritabanı bağlamı kullanılır (masaüstü, tek kullanıcı).
        using var baglam = BankaDbContext.Olustur();
        VeritabaniHazirlayici.Hazirla(baglam); // yoksa oluşturur, boşsa örnek veriyi yükler

        var risk = new RiskServisi(baglam, VeritabaniYolu.RiskModeli());
        YapayZekayiHazirla(risk);

        // Giriş kilidi sayaçları bu nesnede tutulduğu için oturum kapatılıp açılsa da aynı nesne kullanılır.
        var isGunu = new IsGunuServisi(baglam);
        Takvim.Baslat(isGunu);
        var denetim = new DenetimServisi(baglam, isGunu);
        var kimlik = new KimlikServisi(baglam, denetim: denetim);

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

            denetim.Kullanici = personel;
            denetim.Yaz("Oturum açıldı", personel.KullaniciAdi);
            baglam.SaveChanges();

            using var anaForm = new AnaForm(baglam, personel, risk, isGunu, denetim) { AcilisEkrani = KomutSatirindanEkran(args) };
            args = []; // açılış ekranı yalnızca ilk açılışta kullanılır
            Application.Run(anaForm);
            denetim.Yaz("Oturum kapandı", personel.KullaniciAdi);
            baglam.SaveChanges();
            denetim.Kullanici = null;
            if (!anaForm.OturumKapatildi)
                return;
        }
    }

    /// <summary>
    /// Modeli yükler; ilk açılışta eğitir (birkaç saniye). Model hazırlanamazsa banka işlemleri yine
    /// çalışır, yalnızca yeni işlemler puanlanmaz.
    /// </summary>
    private static void YapayZekayiHazirla(RiskServisi risk)
    {
        try
        {
            risk.Hazirla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(
                "Şüpheli işlem modeli hazırlanamadı. Uygulama çalışmaya devam eder ama yeni işlemler puanlanmaz.\n\n" + hata.Message,
                "Yapay zekâ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    /// <summary>Yalnızca Debug derlemede: "--ekran Müşteriler" ile açılışta o ekran da açılır (ekran görüntüsü için).</summary>
    private static string? KomutSatirindanEkran(string[] args)
    {
#if DEBUG
        int i = Array.IndexOf(args, "--ekran");
        if (i >= 0 && i + 1 < args.Length)
            return args[i + 1];
#endif
        return null;
    }
}
