#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class SubeControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grid = new DevExpress.XtraGrid.GridControl();
        gvSubeler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnYeni = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnYeni);
        btnDuzenle = new SimpleButton();
        btnSil = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvSubeler).BeginInit();
        SuspendLayout();
        //
        // grid / gvSubeler
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvSubeler;
        grid.Name = "grid";
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvSubeler });
        gvSubeler.GridControl = grid;
        gvSubeler.Name = "gvSubeler";
        gvSubeler.OptionsBehavior.Editable = false;
        gvSubeler.OptionsView.ShowGroupPanel = false;
        gvSubeler.OptionsView.ShowIndicator = false;
        gvSubeler.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvSubeler.Columns.AddRange(new[]
        {
            Duzen.Sutun("Ad", "Şube", 180),
            Duzen.Sutun("Il", "İl", 110),
            Duzen.Sutun("Adres", "Adres", 320),
            Duzen.Sutun("PersonelSayisi", "Personel", 80),
            Duzen.Sutun("MusteriSayisi", "Müşteri", 80),
        });
        gvSubeler.FocusedRowChanged += gvSubeler_FocusedRowChanged;
        gvSubeler.DoubleClick += btnDuzenle_Click;
        //
        // pnlAlt: düğmeler
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Duzen.Dugme(pnlAlt, btnYeni, "Yeni şube", 12, 110, btnYeni_Click);
        Duzen.Dugme(pnlAlt, btnDuzenle, "Düzenle", 130, 100, btnDuzenle_Click);
        Duzen.Dugme(pnlAlt, btnSil, "Sil", 238, 90, btnSil_Click);
        //
        // SubeControl
        //
        Controls.Add(grid);
        Controls.Add(pnlAlt);
        Name = "SubeControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvSubeler).EndInit();
        ResumeLayout(false);
    }

    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvSubeler = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnYeni = null!;
    private SimpleButton btnDuzenle = null!;
    private SimpleButton btnSil = null!;
}
