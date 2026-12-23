#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class HavaleControl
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
        lueGonderen = new LookUpEdit();
        lblGonderen = new LabelControl();
        txtAlici = new TextEdit();
        lblAlici = new LabelControl();
        spnTutar = new SpinEdit();
        lblBirim = new LabelControl();
        txtAciklama = new TextEdit();
        btnGonder = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnGonder);
        ((System.ComponentModel.ISupportInitialize)grp).BeginInit();
        grp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)lueGonderen.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAlici.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).BeginInit();
        SuspendLayout();
        //
        // grp
        //
        grp.Location = new Point(16, 16);
        grp.Name = "grp";
        grp.Size = new Size(640, 370);
        grp.Text = "Havale";
        //
        // lueGonderen + lblGonderen
        //
        lueGonderen.Name = "lueGonderen";
        lueGonderen.EditValueChanged += lueGonderen_EditValueChanged;
        Duzen.Satir(grp, "Gönderen hesap", lueGonderen, 0, 480);
        lblGonderen.Name = "lblGonderen";
        Duzen.BilgiEtiketi(lblGonderen, new Point(140, 70), new Size(480, 40));
        grp.Controls.Add(lblGonderen);
        //
        // txtAlici + lblAlici (anında IBAN denetimi ve maskeli alıcı adı)
        //
        txtAlici.Name = "txtAlici";
        txtAlici.Properties.MaxLength = 32; // boşluklu yazılmış IBAN da sığsın
        txtAlici.Properties.CharacterCasing = CharacterCasing.Upper;
        txtAlici.Properties.NullValuePrompt = "TR00 0000 0000 0000 0000 0000 00";
        txtAlici.EditValueChanged += txtAlici_EditValueChanged;
        Duzen.Satir(grp, "Alıcı IBAN", txtAlici, 3, 300);
        lblAlici.Name = "lblAlici";
        Duzen.BilgiEtiketi(lblAlici, new Point(140, 178), new Size(480, 36));
        grp.Controls.Add(lblAlici);
        //
        // spnTutar + lblBirim
        //
        spnTutar.Name = "spnTutar";
        Duzen.Tutar(spnTutar);
        Duzen.Satir(grp, "Tutar", spnTutar, 5, 200);
        lblBirim.Name = "lblBirim";
        lblBirim.Location = new Point(348, spnTutar.Top + 4);
        grp.Controls.Add(lblBirim);
        //
        // txtAciklama
        //
        txtAciklama.Name = "txtAciklama";
        txtAciklama.Properties.MaxLength = 200;
        txtAciklama.Properties.NullValuePrompt = "İsteğe bağlı (ör. kira, aidat, borç ödemesi)";
        Duzen.Satir(grp, "Açıklama", txtAciklama, 6, 480);
        //
        // btnGonder
        //
        btnGonder.Name = "btnGonder";
        btnGonder.Location = new Point(140, 318);
        btnGonder.Size = new Size(160, 32);
        btnGonder.TabIndex = 7;
        btnGonder.Text = "Havale yap";
        btnGonder.Click += btnGonder_Click;
        grp.Controls.Add(btnGonder);
        //
        // HavaleControl
        //
        Controls.Add(grp);
        Name = "HavaleControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)grp).EndInit();
        grp.ResumeLayout(false);
        grp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)lueGonderen.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAlici.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)spnTutar.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtAciklama.Properties).EndInit();
        ResumeLayout(false);
    }

    private GroupControl grp = null!;
    private LookUpEdit lueGonderen = null!;
    private LabelControl lblGonderen = null!;
    private TextEdit txtAlici = null!;
    private LabelControl lblAlici = null!;
    private SpinEdit spnTutar = null!;
    private LabelControl lblBirim = null!;
    private TextEdit txtAciklama = null!;
    private SimpleButton btnGonder = null!;
}
