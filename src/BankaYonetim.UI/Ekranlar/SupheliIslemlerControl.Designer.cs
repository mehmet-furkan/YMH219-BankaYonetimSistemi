#nullable enable
using BankaYonetim.Business.Gorunumler;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class SupheliIslemlerControl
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
        gvSupheli = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnSupheli = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnSupheli);
        btnTemiz = new SimpleButton();
        btnGeriAl = new SimpleButton();
        btnEgit = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rgDurum.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvSupheli).BeginInit();
        SuspendLayout();
        //
        // pnlUst: inceleme durumuna göre süzgeç
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 52);
        pnlUst.Controls.Add(rgDurum);
        pnlUst.Controls.Add(lblOzet);
        rgDurum.Location = new Point(12, 10);
        rgDurum.Name = "rgDurum";
        rgDurum.Properties.Columns = 4;
        rgDurum.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new(IncelemeSuzgeci.Bekleyen, "Bekleyen"),
            new(IncelemeSuzgeci.SupheliOnayli, "Şüpheli onaylı"),
            new(IncelemeSuzgeci.Temiz, "Temiz"),
            new(IncelemeSuzgeci.Tumu, "Tümü") });
        rgDurum.EditValue = IncelemeSuzgeci.Bekleyen;
        rgDurum.Size = new Size(480, 32);
        rgDurum.TabIndex = 0;
        rgDurum.EditValueChanged += rgDurum_EditValueChanged;
        lblOzet.Appearance.ForeColor = Color.Gray;
        lblOzet.Location = new Point(508, 18);
        lblOzet.Name = "lblOzet";
        //
        // grid / gvSupheli: her satırın altında yapay zekânın gerekçesi (preview satırı)
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvSupheli;
        grid.Name = "grid";
        grid.TabIndex = 1;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSupheli });
        gvSupheli.GridControl = grid;
        gvSupheli.Name = "gvSupheli";
        gvSupheli.OptionsBehavior.Editable = false;
        gvSupheli.OptionsView.ShowGroupPanel = false;
        gvSupheli.OptionsView.ShowIndicator = false;
        gvSupheli.OptionsView.ShowPreview = true;
        gvSupheli.OptionsView.AutoCalcPreviewLineCount = true;
        gvSupheli.PreviewFieldName = "Nedenler";
        gvSupheli.OptionsSelection.MultiSelect = true;
        gvSupheli.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvSupheli.Columns.AddRange(new[]
        {
            Duzen.Sutun("RiskPuani", "Risk", 50),
            Duzen.Sutun("Tarih", "Tarih", 115, "dd.MM.yyyy HH:mm"),
            Duzen.Sutun("MusteriNo", "Müşteri No", 80),
            Duzen.Sutun("MusteriAdi", "Müşteri", 170),
            Duzen.Sutun("Iban", "IBAN", 230),
            Duzen.Sutun("Tur", "Tür", 95),
            Duzen.Sutun("Tutar", "Tutar", 100, "n2"),
            Duzen.Sutun("ParaBirimi", "Birim", 50),
            Duzen.Sutun("Personel", "Personel", 120),
            Duzen.Sutun("DurumAdi", "İnceleme", 120),
        });
        gvSupheli.RowCellStyle += gvSupheli_RowCellStyle;
        gvSupheli.SelectionChanged += gvSupheli_SelectionChanged;
        //
        // pnlAlt: inceleme kararı düğmeleri
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Duzen.Dugme(pnlAlt, btnSupheli, "Şüpheli olarak onayla", 12, 160, btnSupheli_Click);
        Duzen.Dugme(pnlAlt, btnTemiz, "Temiz", 180, 100, btnTemiz_Click);
        Duzen.Dugme(pnlAlt, btnGeriAl, "Beklemeye al", 288, 110, btnGeriAl_Click);
        Duzen.Dugme(pnlAlt, btnEgit, "Modeli yeniden eğit", 430, 150, btnEgit_Click);
        //
        // SupheliIslemlerControl
        //
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "SupheliIslemlerControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)rgDurum.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvSupheli).EndInit();
        ResumeLayout(false);
    }

    private PanelControl pnlUst = null!;
    private RadioGroup rgDurum = null!;
    private LabelControl lblOzet = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvSupheli = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnSupheli = null!;
    private SimpleButton btnTemiz = null!;
    private SimpleButton btnGeriAl = null!;
    private SimpleButton btnEgit = null!;
}
