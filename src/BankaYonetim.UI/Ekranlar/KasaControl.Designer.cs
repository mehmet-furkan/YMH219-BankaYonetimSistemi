#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class KasaControl
{
    private void InitializeComponent()
    {
        serit = new OzetSeridi();
        lblBaslik = new LabelControl();
        gridKasalar = new DevExpress.XtraGrid.GridControl();
        gvKasalar = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnAc = new SimpleButton();
        Gorunum.Birincil(btnAc);
        btnKapat = new SimpleButton();
        btnBaskasininki = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)gridKasalar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvKasalar).BeginInit();
        SuspendLayout();
        //
        // serit: kasanın durumu ve üç para birimi
        //
        serit.Dock = DockStyle.Top;
        serit.Height = 132;
        serit.Name = "serit";
        lblBaslik.Appearance.Font = Cizim.KartBasligi;
        lblBaslik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblBaslik.AutoSizeMode = LabelAutoSizeMode.None;
        lblBaslik.Dock = DockStyle.Top;
        lblBaslik.Height = 44;
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Son kasalar";
        //
        // gvKasalar
        //
        Duzen.Tablo(gridKasalar, gvKasalar, "Kasalar", "Henüz kasa açılmadı.",
            Duzen.Sutun("IsTarihi", "İş günü", 85, "dd.MM.yyyy"),
            Duzen.Sutun("Personel", "Personel", 140),
            Duzen.Sutun("ParaBirimi", "Birim", 50),
            Duzen.Sutun("Acilis", "Açılış", 100, "n2"),
            Duzen.Sutun("Giris", "Giriş", 100, "n2"),
            Duzen.Sutun("Cikis", "Çıkış", 100, "n2"),
            Duzen.Sutun("Beklenen", "Olması gereken", 115, "n2"),
            Duzen.Sutun("Sayilan", "Sayılan", 100, "n2"),
            Duzen.Sutun("Fark", "Fark", 90, "n2"),
            Duzen.Sutun("Durum", "Durum", 85),
            Duzen.Sutun("Aciklama", "Fark açıklaması", 200));
        gvKasalar.FocusedRowChanged += gvKasalar_FocusedRowChanged;
        gvKasalar.RowCellStyle += gvKasalar_RowCellStyle;
        //
        // pnlAlt
        //
        Duzen.Panel(pnlAlt, "pnlAlt", DockStyle.Bottom, 48);
        Duzen.Dugme(pnlAlt, btnAc, "Kasamı aç", 0, 130, btnAc_Click);
        Duzen.Dugme(pnlAlt, btnKapat, "Say ve kapat", 138, 130, btnKapat_Click);
        Duzen.Dugme(pnlAlt, btnBaskasininki, "Seçili kasayı kapat", 276, 170, btnBaskasininki_Click);
        //
        // KasaControl
        //
        Controls.Add(gridKasalar);
        Controls.Add(lblBaslik);
        Controls.Add(serit);
        Controls.Add(pnlAlt);
        Name = "KasaControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)gridKasalar).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvKasalar).EndInit();
        ResumeLayout(false);
    }

    private OzetSeridi serit = null!;
    private LabelControl lblBaslik = null!;
    private DevExpress.XtraGrid.GridControl gridKasalar = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvKasalar = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnAc = null!;
    private SimpleButton btnKapat = null!;
    private SimpleButton btnBaskasininki = null!;
}
