#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.Data;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;

namespace BankaYonetim.UI.Ekranlar;

partial class IslemGecmisiControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlUst = new PanelControl();
        pnlAlt = new PanelControl();
        btnIptal = new SimpleButton();
        deBaslangic = new DateEdit();
        deBitis = new DateEdit();
        cmbTur = new ImageComboBoxEdit();
        spnEnAz = new SpinEdit();
        spnEnCok = new SpinEdit();
        txtAra = new TextEdit();
        btnTemizle = new SimpleButton();
        lblOzet = new LabelControl();
        grid = new DevExpress.XtraGrid.GridControl();
        gvIslemler = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)deBaslangic.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)deBitis.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnEnAz.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnEnCok.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAra.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvIslemler).BeginInit();
        SuspendLayout();
        //
        // pnlUst: iki satır süzgeç
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 84);
        // 1. satır: tarih aralığı ve tür
        Etiket("Tarih", 12, 14);
        Kutu(deBaslangic, 70, 10, 120, 0);
        Etiket("–", 196, 14);
        Kutu(deBitis, 210, 10, 120, 1);
        Etiket("Tür", 352, 14);
        Kutu(cmbTur, 384, 10, 160, 2);
        btnTemizle.Location = new Point(564, 8);
        btnTemizle.Size = new Size(130, 28);
        btnTemizle.TabIndex = 6;
        btnTemizle.Text = "Süzgeçleri temizle";
        btnTemizle.Click += btnTemizle_Click;
        pnlUst.Controls.Add(btnTemizle);
        // 2. satır: tutar aralığı ve metin araması
        Etiket("Tutar", 12, 50);
        Kutu(spnEnAz, 70, 46, 120, 3);
        Etiket("–", 196, 50);
        Kutu(spnEnCok, 210, 46, 120, 4);
        Etiket("Ara", 352, 50);
        Kutu(txtAra, 384, 46, 310, 5);
        txtAra.Properties.NullValuePrompt = "IBAN, müşteri no, müşteri adı ya da açıklama";
        txtAra.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
        txtAra.Properties.EditValueChangedDelay = 400;
        foreach (var spn in new[] { spnEnAz, spnEnCok })
        {
            Duzen.Tutar(spn);
            spn.Properties.NullValuePrompt = "sınırsız";
            spn.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
            spn.Properties.EditValueChangedDelay = 400;
        }
        deBaslangic.Properties.NullValuePrompt = "başlangıç yok";
        deBitis.Properties.NullValuePrompt = "bitiş yok";
        cmbTur.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        foreach (BaseEdit kutu in new BaseEdit[] { deBaslangic, deBitis, cmbTur, spnEnAz, spnEnCok, txtAra })
            kutu.EditValueChanged += Suzgec_Degisti;
        lblOzet.Appearance.ForeColor = Color.Gray;
        lblOzet.Location = new Point(712, 50);
        lblOzet.Name = "lblOzet";
        pnlUst.Controls.Add(lblOzet);
        //
        // grid / gvIslemler: para birimine göre gruplu, grup altında net akış
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvIslemler;
        grid.Name = "grid";
        grid.TabIndex = 7;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvIslemler });
        gvIslemler.GridControl = grid;
        gvIslemler.Name = "gvIslemler";
        gvIslemler.OptionsBehavior.Editable = false;
        gvIslemler.OptionsView.ShowFooter = true;
        gvIslemler.OptionsView.ShowIndicator = false;
        gvIslemler.OptionsView.GroupFooterShowMode = DevExpress.XtraGrid.Views.Grid.GroupFooterShowMode.VisibleAlways;
        gvIslemler.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvIslemler.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin (ör. Tür ya da Müşteri)";
        var colBirim = Sutun("ParaBirimi", "Birim", 50);
        var colTutar = Sutun("IsaretliTutar", "Tutar", 110);
        colTutar.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        colTutar.DisplayFormat.FormatString = "+#,##0.00;-#,##0.00";
        var colTarih = Sutun("Tarih", "Tarih", 120);
        colTarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        colTarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        gvIslemler.Columns.AddRange(new[]
        {
            colTarih,
            Sutun("Iban", "IBAN", 230),
            Sutun("MusteriNo", "Müşteri No", 80),
            Sutun("MusteriAdi", "Müşteri", 160),
            Sutun("Tur", "Tür", 100),
            colTutar,
            colBirim,
            Sutun("KarsiIban", "Karşı IBAN", 230),
            Sutun("Aciklama", "Açıklama", 150),
            Sutun("Personel", "Personel", 120),
            Sutun("RiskPuani", "Risk", 50),
        });
        colBirim.GroupIndex = 0; // TRY, USD ve EUR tutarları birbirine karışmasın
        colTarih.Summary.Add(SummaryItemType.Count, "Tarih", "{0} işlem");
        gvIslemler.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Sum, "IsaretliTutar",
            colTutar, "Net: {0:+#,##0.00;-#,##0.00}"));
        gvIslemler.GroupSummary.Add(new GridGroupSummaryItem(SummaryItemType.Count, "Tarih", null, "({0} işlem)"));
        gvIslemler.RowStyle += SupheliSatir.Boya;
        gvIslemler.RowStyle += gvIslemler_RowStyle;
        gvIslemler.RowCellStyle += gvIslemler_RowCellStyle;
        //
        // IslemGecmisiControl
        //
        Duzen.Panel(pnlAlt, "pnlAlt", DockStyle.Bottom, 48);
        Duzen.Dugme(pnlAlt, btnIptal, "Seçili işlemi iptal et", 12, 180, btnIptal_Click);
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "IslemGecmisiControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)deBaslangic.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)deBitis.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)cmbTur.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnEnAz.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnEnCok.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAra.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvIslemler).EndInit();
        ResumeLayout(false);
    }

    private void Etiket(string metin, int x, int y) =>
        pnlUst.Controls.Add(new LabelControl { Text = metin, Location = new Point(x, y) });

    private void Kutu(BaseEdit kutu, int x, int y, int genislik, int sira)
    {
        kutu.Location = new Point(x, y);
        kutu.Size = new Size(genislik, 24);
        kutu.TabIndex = sira;
        pnlUst.Controls.Add(kutu);
    }

    private static GridColumn Sutun(string alan, string baslik, int genislik) => new()
    {
        FieldName = alan,
        Caption = baslik,
        Name = "col" + alan,
        Visible = true,
        Width = genislik
    };

    private PanelControl pnlUst = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnIptal = null!;
    private DateEdit deBaslangic = null!;
    private DateEdit deBitis = null!;
    private ImageComboBoxEdit cmbTur = null!;
    private SpinEdit spnEnAz = null!;
    private SpinEdit spnEnCok = null!;
    private TextEdit txtAra = null!;
    private SimpleButton btnTemizle = null!;
    private LabelControl lblOzet = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvIslemler = null!;
}
