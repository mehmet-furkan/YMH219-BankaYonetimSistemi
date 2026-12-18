using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Panel (ana sayfa): üstte dört özet kart, ortada son 30 günün TL giriş-çıkış alan grafiği ile
/// şubelere göre TL mevduat pastası (DevExpress ChartControl), altta son işlemler tablosu.
/// Sekmeye her dönüldüğünde veriler tazelenir.
/// </summary>
public partial class PanelEkraniControl : XtraUserControl, IYenilenebilir
{
    private const int SonIslemSayisi = 15;

    private readonly IPanelServisi _panel;
    private readonly IIslemServisi _islemler;

    public PanelEkraniControl(IPanelServisi panel, IIslemServisi islemler)
    {
        InitializeComponent();
        _panel = panel;
        _islemler = islemler;
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            KartlariDoldur(_panel.Ozet());
            AkisGrafiginiDoldur(_panel.GunlukAkislar(30));
            pastaGrafik.Series[0].DataSource = _panel.SubeMevduatlari();
            gridSon.DataSource = _islemler.Listele(new IslemSuzgeci { EnFazlaSatir = SonIslemSayisi });
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Panel verileri yüklenemedi:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void KartlariDoldur(PanelOzeti o)
    {
        kartMusteri.Doldur($"{o.AktifMusteri:n0}", $"aktif müşteri, {o.AktifHesap:n0} aktif hesap");
        kartSupheli.Doldur($"{o.BekleyenSupheli:n0}", "inceleme bekliyor (yapay zekâ)");
        kartMevduat.Doldur($"{o.TlMevduat:c0}", "TL hesaplardaki toplam (döviz hariç)");
        kartIslem.Doldur($"{o.Son30GunIslem:n0}", $"son 30 günde işlem, bugün {o.BugunkuIslem:n0}");
    }

    private void AkisGrafiginiDoldur(IReadOnlyList<GunlukAkis> akislar)
    {
        foreach (Series seri in akisGrafik.Series)
            seri.DataSource = akislar;
        decimal giris = akislar.Sum(a => a.Giris), cikis = akislar.Sum(a => a.Cikis);
        akisGrafik.Titles[0].Text = $"Son 30 gün TL para akışı   (giriş {giris:c0}, çıkış {cikis:c0})";
        EksenleriAyarla();
    }

    /// <summary>XYDiagram, seriler veriye bağlandıktan sonra oluştuğu için eksen biçimi burada verilir.</summary>
    private void EksenleriAyarla()
    {
        if (akisGrafik.Diagram is not XYDiagram xy)
            return;
        xy.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        xy.AxisX.Label.TextPattern = "{A:dd.MM}";
        xy.AxisY.Label.TextPattern = "{V:#,##0}";
    }

    /// <summary>Tutar sütunu girişte yeşil, çıkışta kırmızı.</summary>
    private void gvSon_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName == nameof(IslemSatiri.IsaretliTutar) &&
            sender is GridView gv && gv.GetRow(e.RowHandle) is IslemSatiri satir)
            e.Appearance.ForeColor = satir.Giris ? Color.FromArgb(0, 128, 0) : Color.FromArgb(200, 30, 30);
    }
}

/// <summary>Panelin üstündeki özet kartı: küçük başlık, büyük sayı, gri açıklama.</summary>
public class OzetKarti : PanelControl
{
    private readonly LabelControl _deger = new();
    private readonly LabelControl _aciklama = new();

    public OzetKarti(string baslik, Color vurgu)
    {
        Padding = new Padding(0, 10, 12, 8);
        // Yazılar, soldaki renkli şeritten biraz içeride duran bir iç panelde
        var ic = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 0, 0, 0), BackColor = Color.Transparent };
        var lblBaslik = new LabelControl { Text = baslik, Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 10F);
        lblBaslik.Appearance.ForeColor = vurgu;

        _deger.Dock = DockStyle.Top;
        _deger.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _deger.Appearance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

        _aciklama.Dock = DockStyle.Top;
        _aciklama.AutoSizeMode = LabelAutoSizeMode.Vertical;
        _aciklama.Appearance.ForeColor = Color.Gray;

        // Dock = Top: en son eklenen en üste yerleşir.
        ic.Controls.Add(_aciklama);
        ic.Controls.Add(_deger);
        ic.Controls.Add(lblBaslik);

        Controls.Add(ic);
        // Kartın solunda renkli şerit (Fill'den sonra eklenen Left önce yerleşir)
        Controls.Add(new Panel { Dock = DockStyle.Left, Width = 4, BackColor = vurgu });
    }

    public void Doldur(string deger, string aciklama)
    {
        _deger.Text = deger;
        _aciklama.Text = aciklama;
    }
}
