#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

partial class SubeFormu
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpBilgi = new GroupControl();
        txtAd = new TextEdit();
        txtIl = new TextEdit();
        txtAdres = new TextEdit();
        btnKaydet = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnKaydet);
        btnVazgec = new SimpleButton();
        SuspendLayout();
        //
        // grpBilgi
        //
        grpBilgi.Location = new Point(12, 12);
        grpBilgi.Name = "grpBilgi";
        grpBilgi.Size = new Size(480, 156);
        grpBilgi.Text = "Şube bilgileri";
        grpBilgi.TabIndex = 0;
        Duzen.Satir(grpBilgi, "Şube adı", txtAd, 0);
        Duzen.Satir(grpBilgi, "İl", txtIl, 1);
        Duzen.Satir(grpBilgi, "Adres", txtAdres, 2);
        //
        // Düğmeler
        //
        btnKaydet.Location = new Point(292, 180);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 30);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Location = new Point(396, 180);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(96, 30);
        btnVazgec.TabIndex = 2;
        btnVazgec.Text = "Vazgeç";
        //
        // SubeFormu
        //
        AcceptButton = btnKaydet;
        CancelButton = btnVazgec;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(504, 224);
        Controls.Add(grpBilgi);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SubeFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
    }

    private GroupControl grpBilgi = null!;
    private TextEdit txtAd = null!;
    private TextEdit txtIl = null!;
    private TextEdit txtAdres = null!;
    private SimpleButton btnKaydet = null!;
    private SimpleButton btnVazgec = null!;
}
