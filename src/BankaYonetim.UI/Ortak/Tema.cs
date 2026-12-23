using System.IO;
using BankaYonetim.Data;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>Bir temanın (açık ya da koyu) bütün renkleri.</summary>
public record RenkTakimi(
    Color Zemin, Color Yuzey, Color Metin, Color IkincilMetin, Color SonukMetin, Color Kenarlik,
    Color KutuKenarligi, Color SeciliZemin, Color Vurgu, Color Giris, Color Cikis, Color Ucuncu,
    Color Pozitif, Color Negatif, Color UyariZemin);

/// <summary>
/// Uygulamanın açık ve koyu teması. DevExpress'in WXI temasına iki renk paleti eklenir; böylece
/// tablo, düğme, kutu gibi hazır bileşenler de kendi çizdiğimiz menü ve kartlarla aynı renkleri kullanır.
/// Seçim %LOCALAPPDATA%\BankaYonetim\tema.txt dosyasında hatırlanır.
/// </summary>
public static class Tema
{
    private const string WxiTemasi = "WXI", AcikPalet = "Banka Açık", KoyuPalet = "Banka Koyu";
    private const string KoyuKaydi = "koyu", AcikKaydi = "açık";

    private static readonly RenkTakimi Acik = new(
        Zemin: Renk("#F3F6FB"), Yuzey: Renk("#FFFFFF"), Metin: Renk("#142747"), IkincilMetin: Renk("#536681"),
        SonukMetin: Renk("#8997AC"), Kenarlik: Renk("#DCE4EF"), KutuKenarligi: Renk("#B9C6D9"), SeciliZemin: Renk("#EDF3FF"), Vurgu: Renk("#315FED"),
        Giris: Renk("#315FED"), Cikis: Renk("#009E91"), Ucuncu: Renk("#F5AC42"),
        Pozitif: Renk("#00765F"), Negatif: Renk("#BB3548"), UyariZemin: Renk("#FFEBEE"));

    private static readonly RenkTakimi KoyuRenkler = new(
        Zemin: Renk("#0C1424"), Yuzey: Renk("#16243A"), Metin: Renk("#EDF4FF"), IkincilMetin: Renk("#ADBED6"),
        SonukMetin: Renk("#788CA8"), Kenarlik: Renk("#30435E"), KutuKenarligi: Renk("#405574"), SeciliZemin: Renk("#213858"), Vurgu: Renk("#83A6FF"),
        Giris: Renk("#83A6FF"), Cikis: Renk("#39D2BE"), Ucuncu: Renk("#FFC069"),
        Pozitif: Renk("#57DDB6"), Negatif: Renk("#FF97A4"), UyariZemin: Renk("#482837"));

    /// <summary>Sol menünün renkleri iki temada da aynıdır.</summary>
    public static class Menu
    {
        public static readonly Color Zemin = Renk("#102040");
        public static readonly Color Metin = Renk("#D7E3F8");
        public static readonly Color Baslik = Renk("#94AAD0");
        public static readonly Color Uzerinde = Renk("#1D345A");
        public static readonly Color Secili = Renk("#315FED");
        public static readonly Color Ayrac = Renk("#324666");
        public static readonly Color RozetZemin = Renk("#FFDCE1");
        public static readonly Color RozetMetin = Renk("#91263A");
    }

    public static bool Koyu { get; private set; }

    /// <summary>Şu anki temanın renkleri.</summary>
    public static RenkTakimi Renkler => Koyu ? KoyuRenkler : Acik;

    /// <summary>Tema değişince tetiklenir; kendi çizdiğimiz parçalar yeniden boyanır.</summary>
    public static event Action? Degisti;

    private static string Dosya => Path.Combine(VeritabaniYolu.Klasor, "tema.txt");

    /// <summary>Program açılırken bir kez çağrılır.</summary>
    public static void Baslat()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", 9.75F);
        UserLookAndFeel.Default.SetSkinStyle(WxiTemasi);
        PaletEkle(AcikPalet, Acik);
        PaletEkle(KoyuPalet, KoyuRenkler);
        Koyu = File.Exists(Dosya) && File.ReadAllText(Dosya).Trim() == KoyuKaydi;
        Uygula();
    }

    /// <summary>Açık temadan koyuya, koyudan açığa geçer.</summary>
    public static void Degistir()
    {
        Koyu = !Koyu;
        Uygula();
        Kaydet();
    }

    private static void Uygula()
    {
        UserLookAndFeel.Default.SetSkinStyle(WxiTemasi, Koyu ? KoyuPalet : AcikPalet);
        Degisti?.Invoke();
    }

    /// <summary>WXI temasının renk adlarına bizim renklerimizi yerleştirir.</summary>
    private static void PaletEkle(string ad, RenkTakimi r)
    {
        var dugme = Renk("#315FED");
        var dugmeUzerinde = Renk("#244BC9");
        var palet = new SvgPalette();
        void Ekle(string renkAdi, Color renk) => palet.Colors.Add(new SvgColor(renkAdi, renk));

        Ekle("Background 200", r.Yuzey);
        Ekle("Background 100", r.Yuzey);
        Ekle("Background 0", r.Zemin);
        Ekle("Background -100", r.SeciliZemin);
        Ekle("Background -200", r.Kenarlik);
        Ekle("Foreground 100", r.Metin);
        Ekle("Foreground 50", r.IkincilMetin);
        Ekle("Foreground 25", r.SonukMetin);
        Ekle("Edit Background 0", r.Yuzey);
        Ekle("Edit Background -50", r.Zemin);
        Ekle("Edit Background -100", r.SeciliZemin);
        Ekle("Edit Background -200", r.SeciliZemin);
        Ekle("Edit Background -300", r.Kenarlik);
        Ekle("Edit Foreground 100", r.Metin);
        Ekle("Edit Foreground 50", r.IkincilMetin);
        Ekle("Edit Foreground 25", r.SonukMetin);
        Ekle("Line 100", r.SonukMetin);
        Ekle("Line 50", r.Kenarlik);
        Ekle("Line 25", r.Kenarlik);
        Ekle("Line Gradient 100", r.KutuKenarligi);
        Ekle("Line Gradient 50", r.KutuKenarligi);
        Ekle("Primary Background 100", r.Vurgu);
        Ekle("Primary Background 0", dugme);
        Ekle("Primary Background -100", dugmeUzerinde);
        Ekle("Primary Background -200", dugmeUzerinde);
        Ekle("Primary Foreground 100", Color.White);
        Ekle("Primary Foreground 25", r.SonukMetin);
        Ekle("Secondary Background 0", r.Yuzey);
        Ekle("Secondary Background -100", r.SeciliZemin);
        Ekle("Secondary Background -200", r.Kenarlik);
        Ekle("Secondary Foreground 100", r.Metin);
        Ekle("Secondary Foreground 25", r.SonukMetin);
        Ekle("Red", r.Negatif);
        Ekle("Green", r.Pozitif);
        Ekle("Blue", r.Vurgu);
        Ekle("Yellow", r.Ucuncu);
        Ekle("Purple", r.Vurgu);
        Ekle("Black", r.Metin);
        Ekle("Gray", r.SonukMetin);
        Ekle("White", r.Yuzey);

        var paletler = CommonSkins.GetSkin(UserLookAndFeel.Default).CustomSvgPalettes;
        paletler.Add(new SvgPaletteKey(paletler.Count + 1, ad), palet);
    }

    private static void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(VeritabaniYolu.Klasor);
            File.WriteAllText(Dosya, Koyu ? KoyuKaydi : AcikKaydi);
        }
        catch (IOException)
        {
            // Tema kaydedilemezse uygulama çalışmaya devam eder; bir sonraki açılışta açık tema gelir.
        }
    }

    private static Color Renk(string kod) => ColorTranslator.FromHtml(kod);
}
