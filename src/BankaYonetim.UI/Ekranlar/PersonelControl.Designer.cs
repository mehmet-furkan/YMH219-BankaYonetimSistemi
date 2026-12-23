#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class PersonelControl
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
        chkPasifler = new CheckEdit();
        grid = new DevExpress.XtraGrid.GridControl();
        gvPersonel = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnYeni = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnYeni);
        btnDuzenle = new SimpleButton();
        btnAktiflik = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvPersonel).BeginInit();
        SuspendLayout();
        //
        // pnlUst / chkPasifler
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 44);
        pnlUst.Controls.Add(chkPasifler);
        chkPasifler.Location = new Point(12, 11);
        chkPasifler.Name = "chkPasifler";
        chkPasifler.Properties.Caption = "Pasif personeli de göster";
        chkPasifler.Size = new Size(220, 22);
        chkPasifler.CheckedChanged += chkPasifler_CheckedChanged;
        //
        // grid / gvPersonel
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvPersonel;
        grid.Name = "grid";
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvPersonel });
        gvPersonel.GridControl = grid;
        gvPersonel.Name = "gvPersonel";
        gvPersonel.OptionsBehavior.Editable = false;
        gvPersonel.OptionsView.ShowGroupPanel = false;
        gvPersonel.OptionsView.ShowIndicator = false;
        gvPersonel.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvPersonel.Columns.AddRange(new[]
        {
            Duzen.Sutun("AdSoyad", "Ad Soyad", 200),
            Duzen.Sutun("KullaniciAdi", "Kullanıcı Adı", 130),
            Duzen.Sutun("Rol", "Rol", 90),
            Duzen.Sutun("Sube", "Şube", 160),
            Duzen.Sutun("IslemSayisi", "Yaptığı İşlem", 100),
            Duzen.Sutun("Durum", "Durum", 80),
        });
        gvPersonel.FocusedRowChanged += gvPersonel_FocusedRowChanged;
        gvPersonel.DoubleClick += btnDuzenle_Click;
        gvPersonel.RowStyle += gvPersonel_RowStyle;
        //
        // pnlAlt: düğmeler
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Duzen.Dugme(pnlAlt, btnYeni, "Yeni personel", 12, 124, btnYeni_Click);
        Duzen.Dugme(pnlAlt, btnDuzenle, "Düzenle", 144, 100, btnDuzenle_Click);
        Duzen.Dugme(pnlAlt, btnAktiflik, "Pasife al", 252, 110, btnAktiflik_Click);
        //
        // PersonelControl
        //
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "PersonelControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvPersonel).EndInit();
        ResumeLayout(false);
    }

    private PanelControl pnlUst = null!;
    private CheckEdit chkPasifler = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvPersonel = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnYeni = null!;
    private SimpleButton btnDuzenle = null!;
    private SimpleButton btnAktiflik = null!;
}
