#nullable enable
using DevExpress.XtraGrid.Columns;

namespace BankaYonetim.UI.Ekranlar;

partial class MusteriListesiControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlUst = new DevExpress.XtraEditors.PanelControl();
        lblAra = new DevExpress.XtraEditors.LabelControl();
        txtAra = new DevExpress.XtraEditors.TextEdit();
        rgTur = new DevExpress.XtraEditors.RadioGroup();
        chkPasifler = new DevExpress.XtraEditors.CheckEdit();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        grid = new DevExpress.XtraGrid.GridControl();
        gvMusteriler = new DevExpress.XtraGrid.Views.Grid.GridView();
        gvHesaplar = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        btnYeni = new DevExpress.XtraEditors.SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnYeni);
        btnDuzenle = new DevExpress.XtraEditors.SimpleButton();
        btnOzet = new DevExpress.XtraEditors.SimpleButton();
        btnSil = new DevExpress.XtraEditors.SimpleButton();
        btnAktifeAl = new DevExpress.XtraEditors.SimpleButton();
        lblIpucu = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlAlt.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAra.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rgTur.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkPasifler.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvMusteriler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvHesaplar).BeginInit();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblAra);
        pnlUst.Controls.Add(txtAra);
        pnlUst.Controls.Add(rgTur);
        pnlUst.Controls.Add(chkPasifler);
        pnlUst.Controls.Add(lblOzet);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(8);
        pnlUst.Size = new Size(1000, 52);
        //
        // lblAra
        //
        lblAra.Location = new Point(12, 18);
        lblAra.Name = "lblAra";
        lblAra.Text = "Ara";
        //
        // txtAra
        //
        txtAra.Location = new Point(40, 13);
        txtAra.Name = "txtAra";
        txtAra.Properties.NullValuePrompt = "Müşteri no, ad, unvan, TCKN, vergi no ya da telefon";
        // Her tuşta değil, yazma bitince (kısa gecikmeyle) arama yapılır.
        txtAra.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
        txtAra.Properties.EditValueChangedDelay = 300;
        txtAra.Size = new Size(330, 26);
        txtAra.TabIndex = 0;
        txtAra.EditValueChanged += Suzgec_Degisti;
        //
        // rgTur
        //
        rgTur.Location = new Point(386, 10);
        rgTur.Name = "rgTur";
        rgTur.Properties.Columns = 3;
        rgTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new(Business.Gorunumler.MusteriTuruSecimi.Tumu, "Tümü"),
            new(Business.Gorunumler.MusteriTuruSecimi.Bireysel, "Bireysel"),
            new(Business.Gorunumler.MusteriTuruSecimi.Kurumsal, "Kurumsal") });
        rgTur.EditValue = Business.Gorunumler.MusteriTuruSecimi.Tumu;
        rgTur.Size = new Size(270, 32);
        rgTur.TabIndex = 1;
        rgTur.EditValueChanged += Suzgec_Degisti;
        //
        // chkPasifler
        //
        chkPasifler.Location = new Point(672, 15);
        chkPasifler.Name = "chkPasifler";
        chkPasifler.Properties.Caption = "Pasif müşterileri de göster";
        chkPasifler.Size = new Size(200, 22);
        chkPasifler.TabIndex = 2;
        chkPasifler.CheckedChanged += Suzgec_Degisti;
        //
        // lblOzet
        //
        lblOzet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblOzet.Appearance.ForeColor = Color.Gray;
        lblOzet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblOzet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblOzet.Location = new Point(780, 18);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(210, 18);
        //
        // grid
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvMusteriler;
        grid.Name = "grid";
        grid.TabIndex = 3;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvMusteriler, gvHesaplar });
        // MusteriSatiri.Hesaplar listesi "Hesaplar" ilişkisi olarak görünür; onu gvHesaplar gösterir.
        grid.LevelTree.Nodes.Add("Hesaplar", gvHesaplar);
        //
        // gvMusteriler (ana tablo)
        //
        gvMusteriler.GridControl = grid;
        gvMusteriler.Name = "gvMusteriler";
        gvMusteriler.OptionsBehavior.Editable = false;
        gvMusteriler.OptionsDetail.ShowDetailTabs = false;
        gvMusteriler.OptionsView.ShowAutoFilterRow = true;
        gvMusteriler.OptionsView.ShowFooter = true;
        gvMusteriler.OptionsView.ShowIndicator = false;
        gvMusteriler.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvMusteriler.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin (ör. Tür ya da Şube)";
        gvMusteriler.Columns.AddRange(new[]
        {
            Sutun("MusteriNo", "Müşteri No", 90),
            Sutun("Tur", "Tür", 80),
            Sutun("AdUnvan", "Ad Soyad / Unvan", 200),
            Sutun("KimlikNo", "TCKN / Vergi No", 110),
            Sutun("Telefon", "Telefon", 100),
            Sutun("Eposta", "E-posta", 170),
            Sutun("Sube", "Şube", 100),
            Sutun("HesapSayisi", "Aktif Hesap", 75),
            ParaSutunu(Sutun("ToplamTlBakiye", "TL Bakiye", 110)),
            TarihSutunu(Sutun("KayitTarihi", "Kayıt Tarihi", 90)),
        });
        gvMusteriler.Columns["MusteriNo"].Summary.Add(DevExpress.Data.SummaryItemType.Count, "MusteriNo", "{0} müşteri");
        gvMusteriler.Columns["ToplamTlBakiye"].Summary.Add(DevExpress.Data.SummaryItemType.Sum, "ToplamTlBakiye", "Toplam {0:c2}");
        gvMusteriler.RowStyle += gvMusteriler_RowStyle;
        gvMusteriler.FocusedRowChanged += gvMusteriler_FocusedRowChanged;
        gvMusteriler.DoubleClick += gvMusteriler_DoubleClick;
        //
        // gvHesaplar (ayrıntı tablosu: müşterinin hesapları)
        //
        gvHesaplar.GridControl = grid;
        gvHesaplar.Name = "gvHesaplar";
        gvHesaplar.OptionsBehavior.Editable = false;
        gvHesaplar.OptionsView.ShowGroupPanel = false;
        gvHesaplar.OptionsView.ShowIndicator = false;
        gvHesaplar.ViewCaption = "Hesaplar";
        gvHesaplar.OptionsView.ShowViewCaption = true;
        gvHesaplar.Columns.AddRange(new[]
        {
            Sutun("Iban", "IBAN", 230),
            Sutun("Tur", "Hesap Türü", 90),
            Sutun("ParaBirimi", "Birim", 60),
            ParaSutunu(Sutun("Bakiye", "Bakiye", 110), "n2"),
            TarihSutunu(Sutun("AcilisTarihi", "Açılış", 90)),
            Sutun("Durum", "Durum", 70),
        });
        gvHesaplar.RowStyle += gvHesaplar_RowStyle;
        //
        // pnlAlt (müşteri işlemleri düğmeleri)
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(btnYeni);
        pnlAlt.Controls.Add(btnDuzenle);
        pnlAlt.Controls.Add(btnSil);
        pnlAlt.Controls.Add(btnAktifeAl);
        pnlAlt.Controls.Add(btnOzet);
        pnlAlt.Controls.Add(lblIpucu);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Dugme(btnYeni, "Yeni müşteri", 12, 4);
        btnYeni.Click += btnYeni_Click;
        Dugme(btnDuzenle, "Düzenle", 144, 5);
        btnDuzenle.Click += btnDuzenle_Click;
        Dugme(btnSil, "Sil / pasife al", 276, 6);
        btnSil.Click += btnSil_Click;
        Dugme(btnAktifeAl, "Aktife al", 408, 7);
        btnAktifeAl.Click += btnAktifeAl_Click;
        Dugme(btnOzet, "Müşteri özeti", 540, 8);
        btnOzet.Click += btnOzet_Click;
        lblIpucu.Appearance.ForeColor = Color.Gray;
        lblIpucu.Location = new Point(684, 18);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Text = "İpucu: satıra çift tıklayınca düzenleme penceresi açılır.";
        //
        // MusteriListesiControl
        //
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "MusteriListesiControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtAra.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)rgTur.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkPasifler.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvMusteriler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvHesaplar).EndInit();
        ResumeLayout(false);
    }

    private static void Dugme(DevExpress.XtraEditors.SimpleButton dugme, string metin, int x, int sira)
    {
        dugme.Location = new Point(x, 9);
        dugme.Size = new Size(124, 30);
        dugme.TabIndex = sira;
        dugme.Text = metin;
    }

    private static GridColumn Sutun(string alan, string baslik, int genislik) => new()
    {
        FieldName = alan,
        Caption = baslik,
        Name = "col" + alan,
        Visible = true,
        Width = genislik
    };

    private static GridColumn ParaSutunu(GridColumn sutun, string bicim = "c2")
    {
        sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        sutun.DisplayFormat.FormatString = bicim;
        return sutun;
    }

    private static GridColumn TarihSutunu(GridColumn sutun)
    {
        sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
        return sutun;
    }

    private DevExpress.XtraEditors.PanelControl pnlUst = null!;
    private DevExpress.XtraEditors.LabelControl lblAra = null!;
    private DevExpress.XtraEditors.TextEdit txtAra = null!;
    private DevExpress.XtraEditors.RadioGroup rgTur = null!;
    private DevExpress.XtraEditors.CheckEdit chkPasifler = null!;
    private DevExpress.XtraEditors.LabelControl lblOzet = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvMusteriler = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvHesaplar = null!;
    private DevExpress.XtraEditors.PanelControl pnlAlt = null!;
    private DevExpress.XtraEditors.SimpleButton btnYeni = null!;
    private DevExpress.XtraEditors.SimpleButton btnDuzenle = null!;
    private DevExpress.XtraEditors.SimpleButton btnOzet = null!;
    private DevExpress.XtraEditors.SimpleButton btnSil = null!;
    private DevExpress.XtraEditors.SimpleButton btnAktifeAl = null!;
    private DevExpress.XtraEditors.LabelControl lblIpucu = null!;
}
