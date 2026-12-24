#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class GunSonuControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        serit = new OzetSeridi();
        tablolar = new TableLayoutPanel();
        gridVadeli = new DevExpress.XtraGrid.GridControl();
        gvVadeli = new DevExpress.XtraGrid.Views.Grid.GridView();
        gridGunler = new DevExpress.XtraGrid.GridControl();
        gvGunler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnKapat = new SimpleButton();
        Gorunum.Birincil(btnKapat);
        btnIncele = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)gridVadeli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvVadeli).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridGunler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvGunler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        SuspendLayout();
        //
        // serit: açık gün, geride kalan, bekleyen onay, vadesi gelen
        //
        serit.Dock = DockStyle.Top;
        serit.Height = 132;
        serit.Name = "serit";
        //
        // tablolar: üstte vadeli hesaplar, altta kapanmış günler
        //
        tablolar.ColumnCount = 1;
        tablolar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tablolar.Dock = DockStyle.Fill;
        tablolar.Name = "tablolar";
        tablolar.RowCount = 4;
        tablolar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        tablolar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tablolar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        tablolar.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tablolar.Controls.Add(Baslik("Gün kapanınca işlenecek vadeli hesaplar"), 0, 0);
        tablolar.Controls.Add(gridVadeli, 0, 1);
        tablolar.Controls.Add(Baslik("Kapanmış günler"), 0, 2);
        tablolar.Controls.Add(gridGunler, 0, 3);
        Tablo(gridVadeli, gvVadeli, "gridVadeli", "gvVadeli");
        gvVadeli.Columns.AddRange(new[]
        {
            Duzen.Sutun("Iban", "IBAN", 230),
            Duzen.Sutun("Musteri", "Müşteri", 180),
            Duzen.Sutun("Anapara", "Anapara", 100, "n2"),
            Duzen.Sutun("Bakiye", "Bakiye", 100, "n2"),
            Duzen.Sutun("FaizYuzdesi", "Faiz %", 60, "n2"),
            Duzen.Sutun("VadeBitis", "Vade bitişi", 90, "dd.MM.yyyy"),
            Duzen.Sutun("Talimat", "Talimat", 110),
            Duzen.Sutun("Durum", "Durum", 230),
        });
        gvVadeli.FocusedRowChanged += gvVadeli_FocusedRowChanged;
        BosTablo.Yaz(gvVadeli, "Vadesi gelen ya da incelenecek hesap yok.");
        Tablo(gridGunler, gvGunler, "gridGunler", "gvGunler");
        gvGunler.Columns.AddRange(new[]
        {
            Duzen.Sutun("Tarih", "İş günü", 90, "dd.MM.yyyy"),
            Duzen.Sutun("KapanisZamani", "Kapatıldı", 120, "dd.MM.yyyy HH:mm"),
            Duzen.Sutun("Kapatan", "Kapatan", 130),
            Duzen.Sutun("IslemSayisi", "İşlem", 60, "n0"),
            Duzen.Sutun("Ozet", "Yapılanlar", 560),
        });
        BosTablo.Yaz(gvGunler, "Henüz kapatılmış gün yok.");
        //
        // pnlAlt
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Duzen.Dugme(pnlAlt, btnKapat, "Günü kapat", 0, 220, btnKapat_Click);
        Duzen.Dugme(pnlAlt, btnIncele, "Seçili hesabı incele", 228, 170, btnIncele_Click);
        //
        // GunSonuControl
        //
        Controls.Add(tablolar);
        Controls.Add(serit);
        Controls.Add(pnlAlt);
        Name = "GunSonuControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)gridVadeli).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvVadeli).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridGunler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvGunler).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ResumeLayout(false);
    }

    private static LabelControl Baslik(string metin)
    {
        var etiket = new LabelControl { Text = metin, AutoSizeMode = LabelAutoSizeMode.None, Dock = DockStyle.Fill };
        etiket.Appearance.Font = Cizim.KartBasligi;
        etiket.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        return etiket;
    }

    private static void Tablo(DevExpress.XtraGrid.GridControl grid, DevExpress.XtraGrid.Views.Grid.GridView gv, string gridAdi, string gvAdi)
    {
        grid.Dock = DockStyle.Fill;
        grid.MainView = gv;
        grid.Name = gridAdi;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gv });
        gv.GridControl = grid;
        gv.Name = gvAdi;
        gv.OptionsBehavior.Editable = false;
        gv.OptionsView.ShowGroupPanel = false;
        gv.OptionsView.ShowIndicator = false;
        gv.OptionsSelection.EnableAppearanceFocusedCell = false;
    }

    private OzetSeridi serit = null!;
    private TableLayoutPanel tablolar = null!;
    private DevExpress.XtraGrid.GridControl gridVadeli = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvVadeli = null!;
    private DevExpress.XtraGrid.GridControl gridGunler = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvGunler = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnKapat = null!;
    private SimpleButton btnIncele = null!;
}
