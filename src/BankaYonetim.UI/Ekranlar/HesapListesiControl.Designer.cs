#nullable enable
using BankaYonetim.Business.Gorunumler;
using DevExpress.XtraGrid.Columns;

namespace BankaYonetim.UI.Ekranlar;

partial class HesapListesiControl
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
        chkKapalilar = new DevExpress.XtraEditors.CheckEdit();
        lblOzet = new DevExpress.XtraEditors.LabelControl();
        grid = new DevExpress.XtraGrid.GridControl();
        gvHesaplar = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new DevExpress.XtraEditors.PanelControl();
        btnYeni = new DevExpress.XtraEditors.SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnYeni);
        btnKapat = new DevExpress.XtraEditors.SimpleButton();
        btnTalimat = new DevExpress.XtraEditors.SimpleButton();
        lblIpucu = new DevExpress.XtraEditors.LabelControl();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        pnlUst.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        pnlAlt.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)txtAra.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rgTur.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chkKapalilar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvHesaplar).BeginInit();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Controls.Add(lblAra);
        pnlUst.Controls.Add(txtAra);
        pnlUst.Controls.Add(rgTur);
        pnlUst.Controls.Add(chkKapalilar);
        pnlUst.Controls.Add(lblOzet);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(8);
        pnlUst.Size = new Size(1000, 52);
        //
        // lblAra / txtAra
        //
        lblAra.Location = new Point(12, 18);
        lblAra.Name = "lblAra";
        lblAra.Text = "Ara";
        txtAra.Location = new Point(40, 13);
        txtAra.Name = "txtAra";
        txtAra.Properties.NullValuePrompt = "IBAN, müşteri no ya da müşteri adı";
        txtAra.Properties.EditValueChangedFiringMode = DevExpress.XtraEditors.Controls.EditValueChangedFiringMode.Buffered;
        txtAra.Properties.EditValueChangedDelay = 300;
        txtAra.Size = new Size(300, 26);
        txtAra.TabIndex = 0;
        txtAra.EditValueChanged += Suzgec_Degisti;
        //
        // rgTur
        //
        rgTur.Location = new Point(356, 10);
        rgTur.Name = "rgTur";
        rgTur.Properties.Columns = 4;
        rgTur.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new(HesapTuruSecimi.Tumu, "Tümü"),
            new(HesapTuruSecimi.Vadesiz, "Vadesiz"),
            new(HesapTuruSecimi.Vadeli, "Vadeli"),
            new(HesapTuruSecimi.Doviz, "Döviz") });
        rgTur.EditValue = HesapTuruSecimi.Tumu;
        rgTur.Size = new Size(320, 32);
        rgTur.TabIndex = 1;
        rgTur.EditValueChanged += Suzgec_Degisti;
        //
        // chkKapalilar
        //
        chkKapalilar.Location = new Point(692, 15);
        chkKapalilar.Name = "chkKapalilar";
        chkKapalilar.Properties.Caption = "Kapalı hesapları da göster";
        chkKapalilar.Size = new Size(200, 22);
        chkKapalilar.TabIndex = 2;
        chkKapalilar.CheckedChanged += Suzgec_Degisti;
        //
        // lblOzet
        //
        lblOzet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblOzet.Appearance.ForeColor = Color.Gray;
        lblOzet.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
        lblOzet.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblOzet.Location = new Point(840, 18);
        lblOzet.Name = "lblOzet";
        lblOzet.Size = new Size(150, 18);
        //
        // grid / gvHesaplar
        //
        grid.Dock = DockStyle.Fill;
        grid.MainView = gvHesaplar;
        grid.Name = "grid";
        grid.TabIndex = 3;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gvHesaplar });
        gvHesaplar.GridControl = grid;
        gvHesaplar.Name = "gvHesaplar";
        gvHesaplar.OptionsBehavior.Editable = false;
        gvHesaplar.OptionsView.ShowAutoFilterRow = true;
        gvHesaplar.OptionsView.ShowFooter = true;
        gvHesaplar.OptionsView.ShowIndicator = false;
        gvHesaplar.OptionsSelection.EnableAppearanceFocusedCell = false;
        gvHesaplar.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin (ör. Tür ya da Birim)";
        gvHesaplar.Columns.AddRange(new[]
        {
            Sutun("Iban", "IBAN", 230),
            Sutun("MusteriNo", "Müşteri No", 80),
            Sutun("MusteriAdi", "Müşteri", 170),
            Sutun("Tur", "Tür", 65),
            Sutun("ParaBirimi", "Birim", 50),
            SayiSutunu(Sutun("Bakiye", "Bakiye", 110)),
            TarihSutunu(Sutun("AcilisTarihi", "Açılış", 85)),
            TarihSutunu(Sutun("VadeBitis", "Vade Sonu", 85)),
            SayiSutunu(Sutun("FaizYuzdesi", "Faiz %", 60)),
            SayiSutunu(Sutun("IslemisFaiz", "İşlemiş Faiz", 95)),
            Sutun("Talimat", "Vade Talimatı", 100),
            SayiSutunu(Sutun("GunlukLimit", "Günlük Limit", 95)),
            Sutun("Durum", "Durum", 60),
        });
        gvHesaplar.Columns["Iban"].Summary.Add(DevExpress.Data.SummaryItemType.Count, "Iban", "{0} hesap");
        gvHesaplar.RowStyle += gvHesaplar_RowStyle;
        gvHesaplar.FocusedRowChanged += gvHesaplar_FocusedRowChanged;
        //
        // pnlAlt (hesap işlemleri düğmeleri)
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Controls.Add(btnYeni);
        pnlAlt.Controls.Add(btnKapat);
        pnlAlt.Controls.Add(btnTalimat);
        pnlAlt.Controls.Add(lblIpucu);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Dugme(btnYeni, "Yeni hesap", 12, 4);
        btnYeni.Click += btnYeni_Click;
        Dugme(btnKapat, "Hesabı kapat", 144, 5);
        btnKapat.Click += btnKapat_Click;
        Dugme(btnTalimat, "Vade talimatını değiştir", 276, 6);
        btnTalimat.Width = 170;
        btnTalimat.Click += btnTalimat_Click;
        lblIpucu.Appearance.ForeColor = Color.Gray;
        lblIpucu.Location = new Point(460, 18);
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Text = "Bakiyesi sıfır olmayan hesap kapatılamaz. Yeni hesap, seçili satırın müşterisi için açılır.";
        //
        // HesapListesiControl
        //
        Controls.Add(grid);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "HesapListesiControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)txtAra.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)rgTur.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)chkKapalilar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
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

    /// <summary>Hesaplar farklı para birimlerinde olduğu için ₺ simgesi yerine "n2" (1.234,56) biçimi kullanılır.</summary>
    private static GridColumn SayiSutunu(GridColumn sutun)
    {
        sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "n2";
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
    private DevExpress.XtraEditors.CheckEdit chkKapalilar = null!;
    private DevExpress.XtraEditors.LabelControl lblOzet = null!;
    private DevExpress.XtraGrid.GridControl grid = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvHesaplar = null!;
    private DevExpress.XtraEditors.PanelControl pnlAlt = null!;
    private DevExpress.XtraEditors.SimpleButton btnYeni = null!;
    private DevExpress.XtraEditors.SimpleButton btnKapat = null!;
    private DevExpress.XtraEditors.SimpleButton btnTalimat = null!;
    private DevExpress.XtraEditors.LabelControl lblIpucu = null!;
}
