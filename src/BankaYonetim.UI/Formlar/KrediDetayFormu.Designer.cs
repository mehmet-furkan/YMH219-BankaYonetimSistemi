#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

partial class KrediDetayFormu
{
    private void InitializeComponent()
    {
        serit = new OzetSeridi();
        lblPuan = new LabelControl();
        gridPlan = new DevExpress.XtraGrid.GridControl();
        gvPlan = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnKapat = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)gridPlan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvPlan).BeginInit();
        SuspendLayout();
        serit.Dock = DockStyle.Top;
        serit.Height = 132;
        serit.Name = "serit";
        lblPuan.AutoSizeMode = LabelAutoSizeMode.None;
        lblPuan.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblPuan.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblPuan.Dock = DockStyle.Top;
        lblPuan.Height = 84;
        lblPuan.Name = "lblPuan";
        Duzen.Tablo(gridPlan, gvPlan, "Plan", "Ödeme planı yok.",
            Duzen.Sutun("Sira", "No", 40, "n0"),
            Duzen.Sutun("Vade", "Vade", 85, "dd.MM.yyyy"),
            Duzen.Sutun("Anapara", "Anapara", 90, "n2"),
            Duzen.Sutun("Faiz", "Faiz", 80, "n2"),
            Duzen.Sutun("Kkdf", "KKDF", 70, "n2"),
            Duzen.Sutun("Bsmv", "BSMV", 70, "n2"),
            Duzen.Sutun("Taksit", "Taksit", 90, "n2"),
            Duzen.Sutun("Gecikme", "Gecikme", 80, "n2"),
            Duzen.Sutun("KalanAnapara", "Kalan anapara", 100, "n2"),
            Duzen.Sutun("OdemeTarihi", "Ödendi", 85, "dd.MM.yyyy"),
            Duzen.Sutun("Durum", "Durum", 110));
        gvPlan.RowCellStyle += gvPlan_RowCellStyle;
        Duzen.Panel(pnlAlt, "pnlAlt", DockStyle.Bottom, 48);
        btnKapat.DialogResult = DialogResult.Cancel;
        Duzen.Dugme(pnlAlt, btnKapat, "Kapat", 0, 100, (_, _) => Close());
        Duzen.Pencere(this, "KrediDetayFormu", new Size(1040, 720), null, btnKapat);
        Padding = new Padding(20, 16, 20, 8);
        Controls.Add(gridPlan);
        Controls.Add(lblPuan);
        Controls.Add(serit);
        Controls.Add(pnlAlt);
        ((System.ComponentModel.ISupportInitialize)gridPlan).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvPlan).EndInit();
        ResumeLayout(false);
    }

    private OzetSeridi serit = null!;
    private LabelControl lblPuan = null!;
    private DevExpress.XtraGrid.GridControl gridPlan = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvPlan = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnKapat = null!;
}
