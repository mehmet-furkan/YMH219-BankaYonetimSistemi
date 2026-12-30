#nullable enable
using BankaYonetim.Entities;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class OnayMerkeziControl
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
        rgDurum = new RadioGroup();
        lblOzet = new LabelControl();
        grid = new DevExpress.XtraGrid.GridControl();
        gvTalepler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnOnayla = new SimpleButton();
        Gorunum.Birincil(btnOnayla);
        btnReddet = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rgDurum.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvTalepler).BeginInit();
        SuspendLayout();
        //
        // pnlUst: durum süzgeci
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 52);
        pnlUst.Controls.Add(rgDurum);
        pnlUst.Controls.Add(lblOzet);
        rgDurum.Location = new Point(12, 10);
        rgDurum.Name = "rgDurum";
        rgDurum.Properties.Columns = 2;
        rgDurum.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new(TalepDurumu.Bekliyor, "Bekleyen"), new("tumu", "Tümü") });
        rgDurum.EditValue = TalepDurumu.Bekliyor;
        rgDurum.Size = new Size(240, 32);
        rgDurum.TabIndex = 0;
        rgDurum.EditValueChanged += rgDurum_EditValueChanged;
        lblOzet.Appearance.ForeColor = Color.Gray;
        lblOzet.Location = new Point(268, 18);
        lblOzet.Name = "lblOzet";
        //
        // grid / gvTalepler: her satırın altında onay nedeni ve karar notu
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvTalepler;
        grid.Name = "grid";
        grid.TabIndex = 1;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvTalepler });
        gvTalepler.GridControl = grid;
        gvTalepler.Name = "gvTalepler";
        gvTalepler.OptionsBehavior.Editable = false;
        gvTalepler.OptionsView.ShowGroupPanel = false;
        gvTalepler.OptionsView.ShowIndicator = false;
        gvTalepler.OptionsView.ShowPreview = true;
        gvTalepler.OptionsView.AutoCalcPreviewLineCount = true;
        gvTalepler.PreviewFieldName = "Ayrinti";
        gvTalepler.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvTalepler.Columns.AddRange(new[]
        {
            Duzen.Sutun("Id", "No", 45),
            Duzen.Sutun("IstekZamani", "Talep zamanı", 115, "dd.MM.yyyy HH:mm"),
            Duzen.Sutun("Isteyen", "İsteyen", 120),
            Duzen.Sutun("Tur", "İşlem", 90),
            Duzen.Sutun("Musteri", "Müşteri", 160),
            Duzen.Sutun("Iban", "IBAN", 230),
            Duzen.Sutun("Tutar", "Tutar", 100, "n2"),
            Duzen.Sutun("ParaBirimi", "Birim", 50),
            Duzen.Sutun("RiskPuani", "Risk", 50),
            Duzen.Sutun("DurumAdi", "Durum", 90),
            Duzen.Sutun("KararVeren", "Karar veren", 120),
        });
        gvTalepler.FocusedRowChanged += gvTalepler_FocusedRowChanged;
        gvTalepler.RowCellStyle += gvTalepler_RowCellStyle;
        BosTablo.Yaz(gvTalepler, "Bu filtreye uyan onay talebi yok.");
        //
        // pnlAlt: yöneticinin karar düğmeleri
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Duzen.Dugme(pnlAlt, btnOnayla, "Onayla", 12, 120, btnOnayla_Click);
        Duzen.Dugme(pnlAlt, btnReddet, "Reddet", 140, 120, btnReddet_Click);
        //
        // OnayMerkeziControl
        //
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "OnayMerkeziControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)rgDurum.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvTalepler).EndInit();
        ResumeLayout(false);
    }

    private PanelControl pnlUst = null!;
    private RadioGroup rgDurum = null!;
    private LabelControl lblOzet = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvTalepler = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnOnayla = null!;
    private SimpleButton btnReddet = null!;
}
