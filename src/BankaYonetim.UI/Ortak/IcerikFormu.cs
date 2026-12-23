using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>
/// Ana formdaki her sekme bu formun bir örneğidir. Üstte ekranın başlığı, altında ilgili ekranın
/// UserControl'ü durur; XtraTabbedMdiManager bu MDI alt formlarını sekme olarak gösterir.
/// </summary>
public class IcerikFormu : XtraForm
{
    private readonly Control _icerik;

    /// <summary>Aynı ekranın ikinci kez açılmaması için kullanılan anahtar.</summary>
    public string Anahtar { get; }

    public IcerikFormu(string anahtar, string baslik, Control icerik)
    {
        Anahtar = anahtar;
        Text = baslik;
        _icerik = icerik;
        Padding = new Padding(36, 0, 36, 24);
        icerik.Dock = DockStyle.Fill;
        Controls.Add(icerik);
        Controls.Add(new SayfaBasligi(baslik) { Dock = DockStyle.Top, Height = 72 });
        Gorunum.TablolariDuzenle(icerik);
        ExcelMenusu.Ekle(icerik, baslik);
    }

    /// <summary>Sekmeye dönülünce içerik tazelenebiliyorsa tazelenir (ör. başka sekmede açılan hesap listeye gelsin).</summary>
    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (_icerik is IYenilenebilir yenilenebilir)
            yenilenebilir.Yenile();
    }
}
