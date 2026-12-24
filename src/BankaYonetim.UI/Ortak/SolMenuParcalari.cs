using DevExpress.Utils.Drawing;
using DevExpress.XtraBars.Navigation;

namespace BankaYonetim.UI.Ortak;

/// <summary>Sol menünün üstü: amblem ve uygulamanın adı.</summary>
public class MarkaAlani : TemaliKontrol
{
    protected override void Ciz(Graphics g)
    {
        g.Clear(Tema.Menu.Zemin);
        g.DrawImage(Simgeler.AmblemResmi(Color.White, 42), 28, 28, 42, 42);
        Cizim.Metin(g, "Banka Yönetim", Cizim.UygulamaAdi, Color.White, new Rectangle(82, 25, Width - 86, 24));
        Cizim.Metin(g, "Sistemi", Cizim.UygulamaAdi, Color.White, new Rectangle(82, 49, Width - 86, 24));
    }
}

/// <summary>Sol menünün altı: giriş yapan personelin baş harfleri, adı ve rolü.</summary>
public class KullaniciKarti : TemaliKontrol
{
    private string _ad = "", _rol = "";

    public void Doldur(string ad, string rol)
    {
        (_ad, _rol) = (ad, rol);
        Invalidate();
    }

    protected override void Ciz(Graphics g)
    {
        g.Clear(Tema.Menu.Zemin);
        using var ayrac = new Pen(Tema.Menu.Ayrac);
        g.DrawLine(ayrac, 16, 0, Width - 16, 0);

        using var daire = new SolidBrush(Tema.Menu.Metin);
        g.FillEllipse(daire, 26, 25, 42, 42);
        Cizim.Metin(g, BasHarfler(_ad), Cizim.NormalKalin, Tema.Menu.Zemin, new Rectangle(26, 25, 42, 42), ortala: true);
        Cizim.Metin(g, _ad, Cizim.MenuSecili, Color.White, new Rectangle(80, 24, Width - 88, 22));
        Cizim.Metin(g, _rol, Cizim.Kucuk, Tema.Menu.Baslik, new Rectangle(80, 47, Width - 88, 20));
    }

    private static string BasHarfler(string ad)
    {
        var kelimeler = ad.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return kelimeler.Length == 0 ? "" : kelimeler.Length == 1 ? $"{kelimeler[0][0]}" : $"{kelimeler[0][0]}{kelimeler[^1][0]}";
    }
}

/// <summary>AccordionControl öğelerini bizim görünümümüzle çizer: seçili öğe mavi, sağda isteğe bağlı sayı rozeti.</summary>
public class MenuCizici
{
    private static readonly StringFormat SolaYasla = new(StringFormatFlags.NoWrap)
    {
        LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter
    };
    private static readonly StringFormat Ortala = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    private readonly AccordionControl _menu;
    private readonly Dictionary<AccordionControlElement, string> _simgeler = [];

    /// <summary>Açık olan ekranın menü öğesi.</summary>
    public AccordionControlElement? Secili { get; private set; }

    /// <summary>Menü öğesinin sağında gösterilecek sayılar (ör. bekleyen onaylar).</summary>
    private Dictionary<AccordionControlElement, int> _rozetler = [];

    public MenuCizici(AccordionControl menu)
    {
        _menu = menu;
        _menu.CustomDrawElement += Ciz;
    }

    public void SimgeVer(AccordionControlElement oge, string simge) => _simgeler[oge] = simge;

    public void Guncelle(AccordionControlElement? secili, params (AccordionControlElement Oge, int Sayi)[] rozetler)
    {
        Secili = secili;
        _rozetler = rozetler.ToDictionary(r => r.Oge, r => r.Sayi);
        _menu.Refresh();
    }

    private void Ciz(object? sender, CustomDrawElementEventArgs e)
    {
        var alan = e.ObjectInfo.HeaderBounds;
        e.Cache.FillRectangle(Tema.Menu.Zemin, alan);
        e.Handled = true;

        if (e.Element.Style == ElementStyle.Group)
        {
            e.Cache.DrawString(e.Element.Text, Cizim.Kucuk, Tema.Menu.Baslik,
                new Rectangle(30, alan.Bottom - 28, _menu.Width - 40, 22), SolaYasla);
            return;
        }

        bool secili = e.Element == Secili;
        bool uzerinde = (e.ObjectInfo.State & (ObjectState.Hot | ObjectState.Pressed)) != 0;
        var kutu = new Rectangle(16, alan.Y + 1, _menu.Width - 32, alan.Height - 2);
        if (secili || uzerinde)
            e.Cache.FillRoundedRectangle(secili ? Tema.Menu.Secili : Tema.Menu.Uzerinde, kutu, new CornerRadius(8));

        var renk = secili || uzerinde ? Color.White : Tema.Menu.Metin;
        if (_simgeler.TryGetValue(e.Element, out var simge))
            e.Cache.DrawImage(Simgeler.Resim(simge, renk, 20), new Point(kutu.X + 14, kutu.Y + (kutu.Height - 20) / 2));
        e.Cache.DrawString(e.Element.Text, secili ? Cizim.MenuSecili : Cizim.MenuOgesi, renk,
            new Rectangle(kutu.X + 46, kutu.Y, kutu.Width - 50, kutu.Height), SolaYasla);

        if (_rozetler.GetValueOrDefault(e.Element) is > 0 and var adet)
        {
            string sayi = adet > 999 ? "999+" : adet.ToString();
            int genislik = Cizim.Genislik(sayi, Cizim.Kucuk) + 18;
            var rozet = new Rectangle(kutu.Right - genislik - 12, kutu.Y + (kutu.Height - 24) / 2, genislik, 24);
            e.Cache.FillRoundedRectangle(Tema.Menu.RozetZemin, rozet, new CornerRadius(12));
            e.Cache.DrawString(sayi, Cizim.Kucuk, Tema.Menu.RozetMetin, rozet, Ortala);
        }
    }
}
