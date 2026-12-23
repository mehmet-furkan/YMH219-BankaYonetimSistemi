using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace BankaYonetim.UI.Ortak;

/// <summary>Kendi çizdiğimiz parçaların ortak temeli: titremeden çizer, tema değişince yeniden boyanır.</summary>
public abstract class TemaliKontrol : Panel
{
    protected TemaliKontrol()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Tema.Degisti += YenidenBoya;
    }

    private void YenidenBoya() => Invalidate(true);

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Tema.Degisti -= YenidenBoya;
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        Ciz(e.Graphics);
    }

    protected abstract void Ciz(Graphics g);
}

/// <summary>Kendi çizdiğimiz parçaların ortak yazı tipleri ve çizim yardımcıları.</summary>
public static class Cizim
{
    private const string Yazi = "Segoe UI", YariKalin = "Segoe UI Semibold";
    public static readonly Font SayfaBasligi = new(Yazi, 20F, FontStyle.Bold);
    public static readonly Font BuyukSayi = new(Yazi, 22F, FontStyle.Bold);
    public static readonly Font OrtaSayi = new(Yazi, 17F, FontStyle.Bold);
    public static readonly Font UygulamaAdi = new(YariKalin, 13.5F);
    public static readonly Font KartBasligi = new(YariKalin, 12.5F);
    public static readonly Font MenuOgesi = new(Yazi, 11F);
    public static readonly Font MenuSecili = new(YariKalin, 11F);
    public static readonly Font Normal = new(Yazi, 10F);
    public static readonly Font NormalKalin = new(YariKalin, 10F);
    public static readonly Font Kucuk = new(YariKalin, 9.5F);

    public static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
    {
        float cap = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    public static void Doldur(Graphics g, RectangleF r, float yaricap, Color renk)
    {
        using var yol = Yuvarlak(r, yaricap);
        using var firca = new SolidBrush(renk);
        g.FillPath(firca, yol);
    }

    /// <summary>Zemin üstünde ince kenarlıklı, köşeleri yuvarlak kart çizer.</summary>
    public static void Kart(Graphics g, Size boyut)
    {
        g.Clear(Tema.Renkler.Zemin);
        using var yol = Yuvarlak(new RectangleF(0.5F, 0.5F, boyut.Width - 1.5F, boyut.Height - 1.5F), 11);
        using var firca = new SolidBrush(Tema.Renkler.Yuzey);
        using var kalem = new Pen(Tema.Renkler.Kenarlik);
        g.FillPath(firca, yol);
        g.DrawPath(kalem, yol);
    }

    /// <summary>Metni sol (ya da istenirse sağ) kenara, dikeyde ortalayarak yazar; sığmazsa "…" koyar.</summary>
    public static void Metin(Graphics g, string metin, Font yazi, Color renk, Rectangle alan, bool saga = false, bool ortala = false)
    {
        var bicim = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix |
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        bicim |= ortala ? TextFormatFlags.HorizontalCenter : saga ? TextFormatFlags.Right : TextFormatFlags.Left;
        TextRenderer.DrawText(g, metin, yazi, alan, renk, bicim);
    }

    /// <summary>Metin verilen genişliğe sığıyorsa büyük, sığmıyorsa küçük yazı tipini seçer.</summary>
    public static Font Sigan(string metin, Font buyuk, Font kucuk, int genislik) =>
        Genislik(metin, buyuk) <= genislik ? buyuk : kucuk;

    public static int Genislik(string metin, Font yazi) =>
        TextRenderer.MeasureText(metin, yazi, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
}
