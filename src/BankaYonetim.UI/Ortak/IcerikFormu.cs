using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>
/// Ana formdaki her sekme bu formun bir örneğidir. İçine ilgili ekranın UserControl'ü yerleştirilir;
/// XtraTabbedMdiManager bu MDI alt formlarını sekme olarak gösterir.
/// </summary>
public class IcerikFormu : XtraForm
{
    /// <summary>Aynı ekranın ikinci kez açılmaması için kullanılan anahtar.</summary>
    public string Anahtar { get; }

    public IcerikFormu(string anahtar, string baslik, Control icerik)
    {
        Anahtar = anahtar;
        Text = baslik;
        icerik.Dock = DockStyle.Fill;
        Controls.Add(icerik);
        ExcelMenusu.Ekle(icerik, baslik);
    }

    /// <summary>Sekmeye dönülünce içerik tazelenebiliyorsa tazelenir (ör. başka sekmede açılan hesap listeye gelsin).</summary>
    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (Controls.Count > 0 && Controls[0] is IYenilenebilir yenilenebilir)
            yenilenebilir.Yenile();
    }
}
