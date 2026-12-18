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
        kartMusteri = new OzetKarti("Müşteriler", Color.FromArgb(0, 114, 198));
        kartSupheli = new OzetKarti("Şüpheli İşlemler", Color.FromArgb(200, 30, 30));
        kartMevduat = new OzetKarti("TL Mevduat", Color.FromArgb(16, 124, 16));
        kartIslem = new OzetKarti("İşlemler", Color.FromArgb(202, 80, 16));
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
        // tablo: 4 sütun; 1. satır kartlar, 2. satır grafikler, 3. satır son işlemler
        //
        tablo.Dock = DockStyle.Fill;
        tablo.Padding = new Padding(8);
        tablo.ColumnCount = 4;
        for (int i = 0; i < 4; i++)
            tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tablo.RowCount = 3;
        tablo.RowStyles.Add(new RowStyle(SizeType.Absolute, 116F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        int sutun = 0;
        foreach (var kart in new[] { kartMusteri, kartSupheli, kartMevduat, kartIslem })
        {
            kart.Dock = DockStyle.Fill;
            kart.Margin = new Padding(6);
            tablo.Controls.Add(kart, sutun++, 0);
        }
        akisGrafik.Dock = DockStyle.Fill;
        akisGrafik.Margin = new Padding(6);
        tablo.Controls.Add(akisGrafik, 0, 1);
        tablo.SetColumnSpan(akisGrafik, 3);
        pastaGrafik.Dock = DockStyle.Fill;
        pastaGrafik.Margin = new Padding(6);
        tablo.Controls.Add(pastaGrafik, 3, 1);
        gridSon.Dock = DockStyle.Fill;
        gridSon.Margin = new Padding(6);
        tablo.Controls.Add(gridSon, 0, 2);
        tablo.SetColumnSpan(gridSon, 4);
        //
        // akisGrafik: giriş ve çıkış iki yarı saydam alan serisi
        //
        akisGrafik.Name = "akisGrafik";
        akisGrafik.Titles.Add(new ChartTitle { Text = "Son 30 gün TL para akışı", Font = new Font("Segoe UI Semibold", 11F) });
        akisGrafik.Series.Add(AlanSerisi("Giriş", nameof(Business.Gorunumler.GunlukAkis.Giris), Color.FromArgb(16, 124, 16)));
        akisGrafik.Series.Add(AlanSerisi("Çıkış", nameof(Business.Gorunumler.GunlukAkis.Cikis), Color.FromArgb(200, 30, 30)));
        akisGrafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right;
        akisGrafik.Legend.AlignmentVertical = LegendAlignmentVertical.Top;
        akisGrafik.CrosshairOptions.ShowArgumentLabels = true;
        //
        // pastaGrafik: şubelere göre TL mevduat
        //
        pastaGrafik.Name = "pastaGrafik";
        pastaGrafik.Titles.Add(new ChartTitle { Text = "Şubelere göre TL mevduat", Font = new Font("Segoe UI Semibold", 11F) });
        var pasta = new Series("Mevduat", ViewType.Doughnut)
        {
            ArgumentDataMember = nameof(Business.Gorunumler.SubeMevduati.Sube),
            ArgumentScaleType = ScaleType.Qualitative
        };
        pasta.ValueDataMembers.AddRange(nameof(Business.Gorunumler.SubeMevduati.TlMevduat));
        pasta.Label.TextPattern = "{VP:p0}";
        pasta.LegendTextPattern = "{A}: {V:c0}";
        pastaGrafik.Series.Add(pasta);
        pastaGrafik.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        pastaGrafik.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
        //
        // gridSon / gvSon: son işlemler
        //
        gridSon.MainView = gvSon;
        gridSon.Name = "gridSon";
        gridSon.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSon });
        gvSon.GridControl = gridSon;
        gvSon.Name = "gvSon";
        gvSon.OptionsBehavior.Editable = false;
        gvSon.OptionsView.ShowGroupPanel = false;
        gvSon.OptionsView.ShowIndicator = false;
        gvSon.OptionsView.ShowViewCaption = true;
        gvSon.ViewCaption = "Son işlemler";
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

    /// <summary>Tarih eksenli, yarı saydam alan serisi.</summary>
    private static Series AlanSerisi(string ad, string degerAlani, Color renk)
    {
        var seri = new Series(ad, ViewType.Area)
        {
            ArgumentDataMember = nameof(Business.Gorunumler.GunlukAkis.Gun),
            ArgumentScaleType = ScaleType.DateTime
        };
        seri.ValueDataMembers.AddRange(degerAlani);
        if (seri.View is AreaSeriesView alan)
        {
            alan.Color = renk;
            alan.Transparency = 110; // 0 opak, 255 tamamen saydam: iki alan üst üste görünsün
        }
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
    private OzetKarti kartMusteri = null!;
    private OzetKarti kartSupheli = null!;
    private OzetKarti kartMevduat = null!;
    private OzetKarti kartIslem = null!;
    private ChartControl akisGrafik = null!;
    private ChartControl pastaGrafik = null!;
    private DevExpress.XtraGrid.GridControl gridSon = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvSon = null!;
}
