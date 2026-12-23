#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class ParaIslemControl
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grp = new GroupControl();
        lueHesap = new LookUpEdit();
        lblBilgi = new LabelControl();
        rgIslem = new RadioGroup();
        spnTutar = new SpinEdit();
        lblBirim = new LabelControl();
        txtAciklama = new TextEdit();
        btnUygula = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnUygula);
        ((System.ComponentModel.ISupportInitialize)grp).BeginInit();
        grp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)lueHesap.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)rgIslem.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
        SuspendLayout();
        //
        // grp: bütün alanlar tek bir çerçeve içinde
        //
        grp.Location = new Point(16, 16);
        grp.Name = "grp";
        grp.Size = new Size(640, 330);
        grp.Text = "Para yatır / çek";
        //
        // lueHesap + lblBilgi (seçili hesabın sahibi, bakiyesi, kuralı)
        //
        lueHesap.Name = "lueHesap";
        lueHesap.EditValueChanged += Secim_Degisti;
        Duzen.Satir(grp, "Hesap", lueHesap, 0, 480);
        lblBilgi.Name = "lblBilgi";
        Duzen.BilgiEtiketi(lblBilgi, new Point(140, 70), new Size(480, 56));
        grp.Controls.Add(lblBilgi);
        //
        // rgIslem: yatır / çek
        //
        rgIslem.Name = "rgIslem";
        rgIslem.Properties.Columns = 2;
        rgIslem.EditValueChanged += Secim_Degisti;
        Duzen.Satir(grp, "İşlem", rgIslem, 3, 240);
        rgIslem.Size = new Size(240, 28);
        //
        // spnTutar + lblBirim
        //
        spnTutar.Name = "spnTutar";
        Duzen.Tutar(spnTutar);
        Duzen.Satir(grp, "Tutar", spnTutar, 4, 200);
        lblBirim.Name = "lblBirim";
        lblBirim.Location = new Point(348, spnTutar.Top + 4);
        grp.Controls.Add(lblBirim);
        //
        // txtAciklama
        //
        txtAciklama.Name = "txtAciklama";
        txtAciklama.Properties.MaxLength = 200;
        txtAciklama.Properties.NullValuePrompt = "İsteğe bağlı (ör. maaş, kira, ATM)";
        Duzen.Satir(grp, "Açıklama", txtAciklama, 5, 480);
        //
        // btnUygula
        //
        btnUygula.Name = "btnUygula";
        btnUygula.Location = new Point(140, 280);
        btnUygula.Size = new Size(160, 32);
        btnUygula.TabIndex = 6;
        btnUygula.Text = "Para yatır";
        btnUygula.Click += btnUygula_Click;
        grp.Controls.Add(btnUygula);
        //
        // ParaIslemControl
        //
        Controls.Add(grp);
        Name = "ParaIslemControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)grp).EndInit();
        grp.ResumeLayout(false);
        grp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)lueHesap.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)rgIslem.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
        ResumeLayout(false);
    }

    private GroupControl grp = null!;
    private LookUpEdit lueHesap = null!;
    private LabelControl lblBilgi = null!;
    private RadioGroup rgIslem = null!;
    private SpinEdit spnTutar = null!;
    private LabelControl lblBirim = null!;
    private TextEdit txtAciklama = null!;
    private SimpleButton btnUygula = null!;
}
