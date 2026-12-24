using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>Ana pencerenin üst çubuğu: solda şube, sağda açık/koyu tema, oturumu kapatma ve çıkış düğmeleri.</summary>
public class UstCubuk : TemaliKontrol
{
    private readonly SimpleButton _tema = Dugme("btnTema");
    private readonly SimpleButton _oturum = Dugme("btnOturumuKapat");
    private readonly SimpleButton _cikis = Dugme("btnCikis");
    private string _sube = "", _gun = "";
    private bool _dikkat;

    public event EventHandler? OturumuKapatTiklandi;
    public event EventHandler? CikisTiklandi;

    public UstCubuk()
    {
        _oturum.PaintStyle = _cikis.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
        _oturum.Text = "Oturumu kapat";
        _cikis.Text = "Çıkış";
        _tema.Click += (_, _) => Tema.Degistir();
        _oturum.Click += (s, e) => OturumuKapatTiklandi?.Invoke(s, e);
        _cikis.Click += (s, e) => CikisTiklandi?.Invoke(s, e);
        Controls.AddRange([_tema, _oturum, _cikis]);
        Tema.Degisti += DugmeleriGuncelle;
        DugmeleriGuncelle();
    }

    public void SubeYaz(string sube)
    {
        _sube = sube;
        Invalidate();
    }

    /// <summary>Şubenin yanında açık iş gününü yazar. Gün geride kaldıysa ya da demo tarihindeyse kırmızı görünür.</summary>
    public void GunYaz(DateTime bugun, int geride, bool demo)
    {
        _gun = $"İş günü {bugun:dd.MM.yyyy}" + (geride > 0 ? $" ({geride} gün geride)" : demo ? " (demo tarihi)" : "");
        _dikkat = geride > 0 || demo;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            Tema.Degisti -= DugmeleriGuncelle;
        base.Dispose(disposing);
    }

    private static SimpleButton Dugme(string ad)
    {
        var dugme = new SimpleButton { Name = ad, Height = 36 };
        dugme.Appearance.Font = Cizim.NormalKalin;
        dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        dugme.ImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;
        dugme.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
        dugme.ImageOptions.ImageToTextIndent = 8;
        return dugme;
    }

    private void DugmeleriGuncelle()
    {
        var r = Tema.Renkler;
        _tema.Text = Tema.Koyu ? "Açık tema" : "Koyu tema";
        _tema.ImageOptions.SvgImage = Simgeler.Svg(Tema.Koyu ? Simgeler.Gunes : Simgeler.Ay, r.Metin);
        _oturum.ImageOptions.SvgImage = Simgeler.Svg(Simgeler.OturumuKapat, r.Metin);
        _cikis.ImageOptions.SvgImage = Simgeler.Svg(Simgeler.Cikis, r.Negatif);
        _cikis.Appearance.ForeColor = r.Negatif;
        BackColor = r.Yuzey; // düğmelerin saydam kenarları bu renge oturur
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        int x = Width - 36;
        foreach (var (dugme, genislik) in new[] { (_cikis, 96), (_oturum, 156), (_tema, 130) })
        {
            x -= genislik;
            dugme.SetBounds(x, 14, genislik, 36);
            x -= 10;
        }
    }

    protected override void Ciz(Graphics g)
    {
        var r = Tema.Renkler;
        g.Clear(r.Yuzey);
        g.DrawImage(Simgeler.Resim(Simgeler.Banka, r.Vurgu, 20), 36, 21, 20, 20);
        Cizim.Metin(g, _sube, Cizim.MenuSecili, r.Metin, new Rectangle(67, 16, 400, 32));
        int x = 67 + Cizim.Genislik(_sube, Cizim.MenuSecili) + 18;
        // Küçük ekranda düğmelerin üstüne taşmasın.
        Cizim.Metin(g, _gun, Cizim.Normal, _dikkat ? r.Negatif : r.IkincilMetin, new Rectangle(x, 16, Math.Max(0, _tema.Left - x - 8), 32));
        using var kalem = new Pen(r.Kenarlik);
        g.DrawLine(kalem, 0, Height - 1, Width, Height - 1);
    }
}

/// <summary>Her ekranın üstündeki başlık satırı: solda ekranın adı, sağda iş gününün tarihi.</summary>
public class SayfaBasligi(string baslik) : TemaliKontrol
{
    protected override void Ciz(Graphics g)
    {
        var r = Tema.Renkler;
        g.Clear(r.Zemin);
        Cizim.Metin(g, baslik, Cizim.SayfaBasligi, r.Metin, new Rectangle(0, 0, Width / 2, Height));

        string tarih = Takvim.Bugun.ToString("d MMMM yyyy, dddd");
        int genislik = Cizim.Genislik(tarih, Cizim.Normal);
        Cizim.Metin(g, tarih, Cizim.Normal, r.IkincilMetin, new Rectangle(Width - genislik - 2, 0, genislik + 2, Height));
        g.DrawImage(Simgeler.Resim(Simgeler.Takvim, r.IkincilMetin, 16), Width - genislik - 28, Height / 2 - 8, 16, 16);
    }
}
