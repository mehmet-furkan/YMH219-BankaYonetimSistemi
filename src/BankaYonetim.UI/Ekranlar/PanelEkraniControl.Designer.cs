#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraCharts;
using DevExpress.XtraGrid.Columns;

namespace BankaYonetim.UI.Ekranlar;

partial class PanelEkraniControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tablo = new TableLayoutPanel();
        ozetSeridi = new OzetSeridi();
        kartAkis = new KartPaneli("TL para akışı");
        kartPasta = new KartPaneli("Şubelere göre TL mevduat");
        kartSon = new KartPaneli("Son işlemler");
        akisGrafik = new ChartControl();
        pastaGrafik = new ChartControl();
        gridSon = new DevExpress.XtraGrid.GridControl();
        gvSon = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)akisGrafik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pastaGrafik).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridSon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvSon).BeginInit();
        tablo.SuspendLayout();
        SuspendLayout();
        //
        // tablo: 1. satır özet sayılar, 2. satır grafikler, 3. satır son işlemler
        //
        tablo.Dock = DockStyle.Fill;
        tablo.ColumnCount = 2;
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
        tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tablo.RowCount = 3;
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 154F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
        ozetSeridi.Dock = DockStyle.Fill;
        ozetSeridi.Margin = new Padding(0, 0, 0, 18);
        ozetSeridi.Name = "ozetSeridi";
        tablo.Controls.Add(ozetSeridi, 0, 0);
        tablo.SetColumnSpan(ozetSeridi, 2);
        kartAkis.Dock = DockStyle.Fill;
        kartAkis.Margin = new Padding(0, 0, 18, 18);
        kartAkis.Name = "kartAkis";
        kartAkis.Padding = new Padding(16, 80, 20, 12);
        kartAkis.NotYaz("Son 30 gün");
        kartAkis.Controls.Add(akisGrafik);
        tablo.Controls.Add(kartAkis, 0, 1);
        kartPasta.Dock = DockStyle.Fill;
        kartPasta.Margin = new Padding(0, 0, 0, 18);
        kartPasta.Name = "kartPasta";
        kartPasta.Controls.Add(pastaGrafik);
        tablo.Controls.Add(kartPasta, 1, 1);
        kartSon.Dock = DockStyle.Fill;
        kartSon.Name = "kartSon";
        kartSon.Padding = new Padding(8, 54, 8, 10);
        kartSon.Controls.Add(gridSon);
        tablo.Controls.Add(kartSon, 0, 2);
        tablo.SetColumnSpan(kartSon, 2);
        //
        // akisGrafik: giriş ve çıkış iki yarı saydam alan serisi
        //
        akisGrafik.Dock = DockStyle.Fill;
        akisGrafik.Name = "akisGrafik";
        akisGrafik.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
        akisGrafik.Series.Add(AlanSerisi("Giriş", nameof(Business.Gorunumler.GunlukAkis.Giris)));
        akisGrafik.Series.Add(AlanSerisi("Çıkış", nameof(Business.Gorunumler.GunlukAkis.Cikis)));
        akisGrafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        akisGrafik.CrosshairOptions.ShowArgumentLabels = true;
        //
        // pastaGrafik: şubelere göre TL mevduat, ortasında toplam
        //
        pastaGrafik.Dock = DockStyle.Fill;
        pastaGrafik.Name = "pastaGrafik";
        pastaGrafik.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
        pastaGrafik.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        pastaGrafik.CustomDrawSeriesPoint += pastaGrafik_CustomDrawSeriesPoint;
        var pasta = new Series("Mevduat", ViewType.Doughnut)
        {
            ArgumentDataMember = nameof(Business.Gorunumler.SubeMevduati.Sube),
            ArgumentScaleType = ScaleType.Qualitative,
            LabelsVisibility = DevExpress.Utils.DefaultBoolean.False,
            ToolTipPointPattern = "{A}: {V:c0} ({VP:p0})"
        };
        pasta.ValueDataMembers.AddRange(nameof(Business.Gorunumler.SubeMevduati.TlMevduat));
        if (pasta.View is DoughnutSeriesView halka)
        {
            halka.HoleRadiusPercent = 74;
            halka.TotalLabel.Visible = true;
            halka.TotalLabel.TextPattern = "Toplam\n{TV:c0}";
            halka.TotalLabel.Font = new Font("Segoe UI Semibold", 13F);
        }
        pastaGrafik.ToolTipEnabled = DevExpress.Utils.DefaultBoolean.True;
        pastaGrafik.Series.Add(pasta);
        //
        // gridSon / gvSon: son işlemler
        //
        gridSon.Dock = DockStyle.Fill;
        gridSon.MainView = gvSon;
        gridSon.Name = "gridSon";
        gridSon.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSon });
        gvSon.GridControl = gridSon;
        gvSon.Name = "gvSon";
        gvSon.OptionsBehavior.Editable = false;
        gvSon.OptionsView.ShowGroupPanel = false;
        gvSon.OptionsView.ShowIndicator = false;
        gvSon.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        gvSon.OptionsSelection.EnableAppearanceFocusedCell = false;
        var colTarih = Sutun("Tarih", "Tarih", 110);
        colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        var colTutar = Sutun("IsaretliTutar", "Tutar", 100);
        colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colTutar.DisplayFormat.FormatString = "+#,##0.00;-#,##0.00";
        gvSon.Columns.AddRange(new[]
        {
            colTarih,
            Sutun("MusteriAdi", "Müşteri", 170),
            Sutun("Iban", "IBAN", 230),
            Sutun("Tur", "Tür", 100),
            colTutar,
            Sutun("ParaBirimi", "Birim", 50),
            Sutun("Aciklama", "Açıklama", 150),
            Sutun("Personel", "Personel", 120),
        });
        gvSon.RowStyle += SupheliSatir.Boya;
        gvSon.RowCellStyle += gvSon_RowCellStyle;
        //
        // PanelEkraniControl
        //
        Controls.Add(tablo);
        Name = "PanelEkraniControl";
        Size = new Size(1200, 760);
        ((System.ComponentModel.ISupportInitialize)akisGrafik).EndInit();
        ((System.ComponentModel.ISupportInitialize)pastaGrafik).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSon).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvSon).EndInit();
        tablo.ResumeLayout(false);
        ResumeLayout(false);
    }

    /// <summary>Tarih eksenli alan serisi (rengi temadan gelir).</summary>
    private static Series AlanSerisi(string ad, string degerAlani)
    {
        var seri = new Series(ad, ViewType.Area)
        {
            ArgumentDataMember = nameof(Business.Gorunumler.GunlukAkis.Gun),
            ArgumentScaleType = ScaleType.DateTime
        };
        seri.ValueDataMembers.AddRange(degerAlani);
        return seri;
    }

    private static GridColumn Sutun(string alan, string baslik, int genislik) => new()
    {
        FieldName = alan,
        Caption = baslik,
        Name = "col" + alan,
        Visible = true,
        Width = genislik
    };

    private TableLayoutPanel tablo = null!;
    private OzetSeridi ozetSeridi = null!;
    private KartPaneli kartAkis = null!;
    private KartPaneli kartPasta = null!;
    private KartPaneli kartSon = null!;
    private ChartControl akisGrafik = null!;
    private ChartControl pastaGrafik = null!;
    private DevExpress.XtraGrid.GridControl gridSon = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvSon = null!;
}
