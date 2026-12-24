using System.Collections.Concurrent;
using System.IO;
using System.Text;
using DevExpress.Utils.Svg;

namespace BankaYonetim.UI.Ortak;

/// <summary>Uygulamanın tek renkli çizgi simgeleri ve amblemi (SVG). Renk istenirken verilir.</summary>
public static class Simgeler
{
    public const string Panel = "<rect x='3' y='3' width='7' height='7' rx='1.3'/><rect x='14' y='3' width='7' height='7' rx='1.3'/><rect x='3' y='14' width='7' height='7' rx='1.3'/><rect x='14' y='14' width='7' height='7' rx='1.3'/>";
    public const string Musteriler = "<circle cx='9' cy='7' r='4'/><path d='M2.5 21v-2a6.5 5 0 0 1 13 0v2'/><path d='M16 3.5a4 4 0 0 1 0 7.5'/><path d='M18 14.5a5 5 0 0 1 3.5 4.5v2'/>";
    public const string Banka = "<path d='M2 9L12 3L22 9z'/><path d='M5 12v6M12 12v6M19 12v6'/><path d='M2 21h20'/>";
    public const string ParaYatirCek = "<path d='M7 3v18M3 17l4 4l4 -4'/><path d='M17 21V3M13 7l4 -4l4 4'/>";
    public const string Havale = "<path d='M2 7h19M17 3l4 4l-4 4'/><path d='M22 17H3M7 13l-4 4l4 4'/>";
    public const string Gecmis = "<path d='M3 10a9 9 0 1 1 1 7'/><path d='M2 5v6h6'/><path d='M12 7v6l4 2'/>";
    public const string Belge = "<path d='M5 2h10l4 4v16H5z'/><path d='M15 2v5h4'/><path d='M9 11h6M9 15h6M9 19h4'/>";
    public const string Uyari = "<path d='M12 2L21 6v6c0 5 -4 8 -9 10c-5 -2 -9 -5 -9 -10V6z'/><path d='M12 7v5M12 15.5v1'/>";
    public const string Personel = "<circle cx='8' cy='7' r='4'/><path d='M2 21v-2a6 5 0 0 1 12 0v2'/><path d='M15 13l2 2l5 -6'/>";
    public const string Sube = "<path d='M3 21V3h12v18'/><path d='M15 10h6v11H2'/><path d='M7 7h4M7 11h4M7 15h4'/>";
    public const string OturumuKapat = "<path d='M10 4H4a1 1 0 0 0 -1 1v14a1 1 0 0 0 1 1h6'/><path d='M8 12h14M17 7l5 5l-5 5'/>";
    public const string Cikis = "<path d='M12 2v10'/><path d='M6 5a9 9 0 1 0 12 0'/>";
    public const string Ay = "<path d='M21 14A9 9 0 0 1 10 3a9 9 0 1 0 11 11z'/>";
    public const string Gunes = "<circle cx='12' cy='12' r='5'/><path d='M12 1v2M12 21v2M1 12h2M21 12h2'/><path d='M4 4l2 2M18 18l2 2M4 20l2 -2M18 6l2 -2'/>";
    public const string Takvim = "<rect x='3' y='5' width='18' height='16' rx='2'/><path d='M7 3v4M17 3v4M3 10h18'/>";
    public const string Cuzdan = "<path d='M20 8V6a2 2 0 0 0 -2 -2H5a3 3 0 0 0 0 6h16v10H5a3 3 0 0 1 -3 -3V7'/><path d='M21 13h-5a2 2 0 0 0 0 4h5'/>";

    public const string Onay = "<path d='M21 11v8a2 2 0 0 1 -2 2H5a2 2 0 0 1 -2 -2V5a2 2 0 0 1 2 -2h10'/><path d='M8 11l4 4L22 5'/>";
    public const string GunSonu = "<rect x='3' y='5' width='18' height='16' rx='2'/><path d='M7 3v4M17 3v4M3 10h18'/><path d='M9 15.5l2 2l4 -4'/>";
    public const string Denetim = "<circle cx='10' cy='10' r='7'/><path d='M15.2 15.2L21 21'/><path d='M7 8.5h6M7 11.5h4'/>";

    public const string Kasa = "<rect x='3' y='4' width='18' height='15' rx='2'/><circle cx='12' cy='11.5' r='3.5'/><path d='M12 8v1.5M12 13.5v1.5M6 19v2M18 19v2'/>";
    public const string Kredi = "<circle cx='7' cy='7' r='3'/><circle cx='17' cy='17' r='3'/><path d='M19 5L5 19'/>";

    private static readonly ConcurrentDictionary<(string, int), SvgImage> Svgler = new();
    private static readonly ConcurrentDictionary<(string, int, int), Image> Resimler = new();

    /// <summary>Simgeyi verilen renkte SVG olarak döndürür (DevExpress düğmeleri ve menüsü için).</summary>
    public static SvgImage Svg(string cizim, Color renk) => Svgler.GetOrAdd((cizim, renk.ToArgb()), _ => Oku(
        "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'>" +
        $"<g fill='none' stroke='{ColorTranslator.ToHtml(Color.FromArgb(renk.ToArgb()))}' stroke-width='1.8' stroke-linecap='round' stroke-linejoin='round'>{cizim}</g></svg>"));

    /// <summary>Simgeyi verilen renk ve boyutta resim olarak döndürür (kendi çizdiğimiz parçalar için).</summary>
    public static Image Resim(string cizim, Color renk, int boyut) => Resimler.GetOrAdd((cizim, renk.ToArgb(), boyut),
        _ => Ciz(Svg(cizim, renk), boyut));

    /// <summary>Banka amblemi: turkuaz çatı, altında üç sütun.</summary>
    public static SvgImage Amblem(Color sutunRengi) => Svgler.GetOrAdd(("amblem", sutunRengi.ToArgb()), _ =>
    {
        string renk = ColorTranslator.ToHtml(Color.FromArgb(sutunRengi.ToArgb()));
        return Oku("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 42 42'>" +
            "<path d='M2 12L21 2L40 12V18L21 9L2 18z' fill='#3CC9BA'/>" +
            $"<path d='M5 21L12 17.5V33H5zM17 15H25V33H17zM30 17.5L37 21V33H30z' fill='{renk}'/>" +
            $"<rect x='3' y='36' width='36' height='3' rx='1' fill='{renk}'/></svg>");
    });

    public static Image AmblemResmi(Color sutunRengi, int boyut) =>
        Resimler.GetOrAdd(("amblem", sutunRengi.ToArgb(), boyut), _ => Ciz(Amblem(sutunRengi), boyut));

    private static Image Ciz(SvgImage svg, int boyut) =>
        SvgBitmap.Create(svg).Render(new Size(boyut, boyut), null, DevExpress.Utils.DefaultBoolean.True, DevExpress.Utils.DefaultBoolean.True);

    private static SvgImage Oku(string svg)
    {
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        return SvgImage.FromStream(akis);
    }
}
