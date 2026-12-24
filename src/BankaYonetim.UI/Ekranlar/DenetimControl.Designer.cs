#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class DenetimControl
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
        deBaslangic = new DateEdit();
        deBitis = new DateEdit();
        lblOzet = new LabelControl();
        grid = new DevExpress.XtraGrid.GridControl();
        gvKayitlar = new DevExpress.XtraGrid.Views.Grid.GridView();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)deBaslangic.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)deBitis.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvKayitlar).BeginInit();
        SuspendLayout();
        //
        // pnlUst: iş tarihi aralığı
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 48);
        pnlUst.Controls.Add(new LabelControl { Text = "İş tarihi", Location = new Point(12, 14) });
        deBaslangic.Location = new Point(70, 10);
        deBaslangic.Name = "deBaslangic";
        deBaslangic.Size = new Size(120, 24);
        deBaslangic.TabIndex = 0;
        deBaslangic.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        deBaslangic.EditValueChanged += Suzgec_Degisti;
        pnlUst.Controls.Add(deBaslangic);
        pnlUst.Controls.Add(new LabelControl { Text = "–", Location = new Point(196, 14) });
        deBitis.Location = new Point(210, 10);
        deBitis.Name = "deBitis";
        deBitis.Size = new Size(120, 24);
        deBitis.TabIndex = 1;
        deBitis.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        deBitis.EditValueChanged += Suzgec_Degisti;
        pnlUst.Controls.Add(deBitis);
        lblOzet.Appearance.ForeColor = Color.Gray;
        lblOzet.Location = new Point(350, 14);
        lblOzet.Name = "lblOzet";
        pnlUst.Controls.Add(lblOzet);
        //
        // grid / gvKayitlar: üstte arama kutusu, başlık sürükleyerek gruplama
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvKayitlar;
        grid.Name = "grid";
        grid.TabIndex = 2;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvKayitlar });
        gvKayitlar.GridControl = grid;
        gvKayitlar.Name = "gvKayitlar";
        gvKayitlar.OptionsBehavior.Editable = false;
        gvKayitlar.OptionsView.ShowIndicator = false;
        gvKayitlar.OptionsFind.AlwaysVisible = true;
        gvKayitlar.OptionsFind.ShowFindButton = false;
        gvKayitlar.OptionsFind.FindNullPrompt = "Kullanıcı, olay ya da açıklamada ara";
        gvKayitlar.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvKayitlar.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin (ör. Kullanıcı ya da Olay)";
        gvKayitlar.Columns.AddRange(new[]
        {
            Duzen.Sutun("Zaman", "Gerçek zaman", 120, "dd.MM.yyyy HH:mm:ss"),
            Duzen.Sutun("IsTarihi", "İş tarihi", 80, "dd.MM.yyyy"),
            Duzen.Sutun("Kullanici", "Kullanıcı", 130),
            Duzen.Sutun("Rol", "Rol", 70),
            Duzen.Sutun("Olay", "Olay", 150),
            Duzen.Sutun("Aciklama", "Açıklama", 520),
        });
        BosTablo.Yaz(gvKayitlar, "Bu tarihlerde kayıt yok.");
        //
        // DenetimControl
        //
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Name = "DenetimControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)deBaslangic.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)deBitis.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvKayitlar).EndInit();
        ResumeLayout(false);
    }

    private PanelControl pnlUst = null!;
    private DateEdit deBaslangic = null!;
    private DateEdit deBitis = null!;
    private LabelControl lblOzet = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvKayitlar = null!;
}
