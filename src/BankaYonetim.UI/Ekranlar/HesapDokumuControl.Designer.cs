#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class HesapDokumuControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _rapor?.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlUst = new PanelControl();
        lblHesap = new LabelControl();
        lueHesap = new LookUpEdit();
        lblTarih = new LabelControl();
        deBaslangic = new DateEdit();
        deBitis = new DateEdit();
        lblBilgi = new LabelControl();
        onizleme = new DevExpress.XtraPrinting.Preview.DocumentViewer();
        pnlAlt = new PanelControl();
        btnPdf = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnPdf);
        btnExcel = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)pnlUst).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).BeginInit();
        ((System.ComponentModel.ISupportInitialize)lueHesap.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)deBaslangic.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)deBitis.Properties).BeginInit();
        SuspendLayout();
        //
        // pnlUst: hesap ve dönem seçimi
        //
        pnlUst.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new Size(1000, 76);
        pnlUst.Controls.AddRange(new Control[] { lblHesap, lueHesap, lblTarih, deBaslangic, deBitis, lblBilgi });
        lblHesap.Location = new Point(12, 18);
        lblHesap.Text = "Hesap";
        lueHesap.Location = new Point(60, 13);
        lueHesap.Name = "lueHesap";
        lueHesap.Size = new Size(420, 26);
        lueHesap.TabIndex = 0;
        lueHesap.EditValueChanged += Secim_Degisti;
        lblTarih.Location = new Point(504, 18);
        lblTarih.Text = "Dönem";
        deBaslangic.Location = new Point(556, 13);
        deBaslangic.Name = "deBaslangic";
        deBaslangic.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        deBaslangic.Size = new Size(120, 26);
        deBaslangic.TabIndex = 1;
        deBaslangic.EditValueChanged += Secim_Degisti;
        deBitis.Location = new Point(688, 13);
        deBitis.Name = "deBitis";
        deBitis.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
        deBitis.Size = new Size(120, 26);
        deBitis.TabIndex = 2;
        deBitis.EditValueChanged += Secim_Degisti;
        lblBilgi.Appearance.ForeColor = Color.Gray;
        lblBilgi.Location = new Point(60, 50);
        lblBilgi.Name = "lblBilgi";
        //
        // onizleme: raporun sayfaları
        //
        onizleme.Dock = DockStyle.Fill;
        onizleme.IsMetric = true;
        onizleme.ShowPageMargins = false;
        onizleme.Name = "onizleme";
        onizleme.TabIndex = 3;
        //
        // pnlAlt: dışa aktarma
        //
        pnlAlt.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Size = new Size(1000, 48);
        Duzen.Dugme(pnlAlt, btnPdf, "PDF olarak kaydet", 12, 150, btnPdf_Click);
        Duzen.Dugme(pnlAlt, btnExcel, "Excel olarak kaydet", 170, 150, btnExcel_Click);
        //
        // HesapDokumuControl
        //
        Controls.Add(onizleme);
        Controls.Add(pnlUst);
        Controls.Add(pnlAlt);
        Name = "HesapDokumuControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)pnlUst).EndInit();
        ((System.ComponentModel.ISupportInitialize)pnlAlt).EndInit();
        ((System.ComponentModel.ISupportInitialize)lueHesap.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)deBaslangic.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)deBitis.Properties).EndInit();
        ResumeLayout(false);
    }

    private PanelControl pnlUst = null!;
    private LabelControl lblHesap = null!;
    private LookUpEdit lueHesap = null!;
    private LabelControl lblTarih = null!;
    private DateEdit deBaslangic = null!;
    private DateEdit deBitis = null!;
    private LabelControl lblBilgi = null!;
    private DevExpress.XtraPrinting.Preview.DocumentViewer onizleme = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnPdf = null!;
    private SimpleButton btnExcel = null!;
}
