#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

partial class MusteriOzetiFormu
{
    private void InitializeComponent()
    {
        lblKimlik = new LabelControl();
        serit = new OzetSeridi();
        sekmeler = new DevExpress.XtraTab.XtraTabControl();
        sekmeHesaplar = new DevExpress.XtraTab.XtraTabPage();
        sekmeKrediler = new DevExpress.XtraTab.XtraTabPage();
        sekmeIslemler = new DevExpress.XtraTab.XtraTabPage();
        gridHesaplar = new DevExpress.XtraGrid.GridControl();
        gvHesaplar = new DevExpress.XtraGrid.Views.Grid.GridView();
        gridKrediler = new DevExpress.XtraGrid.GridControl();
        gvKrediler = new DevExpress.XtraGrid.Views.Grid.GridView();
        gridIslemler = new DevExpress.XtraGrid.GridControl();
        gvIslemler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnKapat = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)sekmeler).BeginInit();
        SuspendLayout();
        lblKimlik.AutoSizeMode = LabelAutoSizeMode.None;
        lblKimlik.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        lblKimlik.Dock = DockStyle.Top;
        lblKimlik.Height = 34;
        lblKimlik.Name = "lblKimlik";
        serit.Dock = DockStyle.Top;
        serit.Height = 132;
        serit.Name = "serit";
        //
        // Üç sekme: hesaplar, krediler, son işlemler
        //
        Duzen.Tablo(gridHesaplar, gvHesaplar, "Hesaplar", "Müşterinin hesabı yok.",
            Duzen.Sutun("Iban", "IBAN", 230),
            Duzen.Sutun("Tur", "Tür", 70),
            Duzen.Sutun("Bakiye", "Bakiye", 110, "n2"),
            Duzen.Sutun("ParaBirimi", "Birim", 50),
            Duzen.Sutun("AcilisTarihi", "Açılış", 85, "dd.MM.yyyy"),
            Duzen.Sutun("VadeBitis", "Vade sonu", 85, "dd.MM.yyyy"),
            Duzen.Sutun("Durum", "Durum", 70));
        Duzen.Tablo(gridKrediler, gvKrediler, "Krediler", "Müşterinin kredisi ya da başvurusu yok.",
            Duzen.Sutun("KrediNo", "Kredi no", 75),
            Duzen.Sutun("Tutar", "Tutar", 100, "n2"),
            Duzen.Sutun("AylikTaksit", "Aylık taksit", 95, "n2"),
            Duzen.Sutun("KalanAnapara", "Kalan anapara", 105, "n2"),
            Duzen.Sutun("Odenen", "Ödenen", 65),
            Duzen.Sutun("SonrakiVade", "Sonraki vade", 90, "dd.MM.yyyy"),
            Duzen.Sutun("DurumAdi", "Durum", 115));
        Duzen.Tablo(gridIslemler, gvIslemler, "Islemler", "Müşterinin işlemi yok.",
            Duzen.Sutun("Tarih", "Tarih", 115, "dd.MM.yyyy HH:mm"),
            Duzen.Sutun("Iban", "IBAN", 230),
            Duzen.Sutun("Tur", "Tür", 110),
            Duzen.Sutun("IsaretliTutar", "Tutar", 105, "n2"),
            Duzen.Sutun("ParaBirimi", "Birim", 50),
            Duzen.Sutun("Aciklama", "Açıklama", 200),
            Duzen.Sutun("RiskPuani", "Risk", 50, "n0"));
        gvIslemler.RowStyle += SupheliSatir.Boya;
        sekmeHesaplar.Controls.Add(gridHesaplar);
        sekmeKrediler.Controls.Add(gridKrediler);
        sekmeIslemler.Controls.Add(gridIslemler);
        sekmeIslemler.Text = "Son işlemler";
        sekmeler.Dock = DockStyle.Fill;
        sekmeler.Name = "sekmeler";
        sekmeler.TabPages.AddRange(new[] { sekmeHesaplar, sekmeKrediler, sekmeIslemler });
        sekmeler.SelectedTabPage = sekmeHesaplar;
        Duzen.Panel(pnlAlt, "pnlAlt", DockStyle.Bottom, 48);
        btnKapat.DialogResult = DialogResult.Cancel;
        Duzen.Dugme(pnlAlt, btnKapat, "Kapat", 0, 100, (_, _) => Close());
        Duzen.Pencere(this, "MusteriOzetiFormu", new Size(1040, 700), null, btnKapat);
        Padding = new Padding(20, 12, 20, 8);
        Controls.Add(sekmeler);
        Controls.Add(serit);
        Controls.Add(lblKimlik);
        Controls.Add(pnlAlt);
        ((System.ComponentModel.ISupportInitialize)sekmeler).EndInit();
        ResumeLayout(false);
    }

    private LabelControl lblKimlik = null!;
    private OzetSeridi serit = null!;
    private DevExpress.XtraTab.XtraTabControl sekmeler = null!;
    private DevExpress.XtraTab.XtraTabPage sekmeHesaplar = null!;
    private DevExpress.XtraTab.XtraTabPage sekmeKrediler = null!;
    private DevExpress.XtraTab.XtraTabPage sekmeIslemler = null!;
    private DevExpress.XtraGrid.GridControl gridHesaplar = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvHesaplar = null!;
    private DevExpress.XtraGrid.GridControl gridKrediler = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvKrediler = null!;
    private DevExpress.XtraGrid.GridControl gridIslemler = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvIslemler = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnKapat = null!;
}
