#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BankaYonetim.UI.Formlar;

partial class PersonelFormu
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
        txtAdSoyad = new TextEdit();
        txtKullaniciAdi = new TextEdit();
        cmbRol = new ImageComboBoxEdit();
        lueSube = new LookUpEdit();
        txtParola = new TextEdit();
        txtParolaTekrar = new TextEdit();
        btnKaydet = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnKaydet);
        btnVazgec = new SimpleButton();
        SuspendLayout();
        //
        // grpBilgi
        //
        grpBilgi.Location = new Point(12, 12);
        grpBilgi.Name = "grpBilgi";
        grpBilgi.Size = new Size(480, 264);
        grpBilgi.Text = "Personel bilgileri";
        grpBilgi.TabIndex = 0;
        Duzen.Satir(grpBilgi, "Ad soyad", txtAdSoyad, 0);
        Duzen.Satir(grpBilgi, "Kullanıcı adı", txtKullaniciAdi, 1);
        Duzen.Satir(grpBilgi, "Rol", cmbRol, 2);
        Duzen.Satir(grpBilgi, "Şube", lueSube, 3);
        Duzen.Satir(grpBilgi, "Parola", txtParola, 4);
        Duzen.Satir(grpBilgi, "Parola (tekrar)", txtParolaTekrar, 5);
        txtAdSoyad.Properties.MaxLength = 100;
        txtKullaniciAdi.Properties.MaxLength = 40;
        txtKullaniciAdi.Properties.NullValuePrompt = "küçük harf, rakam, nokta, alt çizgi";
        cmbRol.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        lueSube.Properties.DisplayMember = "Ad";
        lueSube.Properties.ValueMember = "Id";
        lueSube.Properties.NullText = "Şube seçin";
        lueSube.Properties.Columns.AddRange(new LookUpColumnInfo[] { new("Ad", "Şube"), new("Il", "İl") });
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParolaTekrar.Properties.UseSystemPasswordChar = true;
        //
        // Düğmeler
        //
        btnKaydet.Location = new Point(292, 288);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 30);
        btnKaydet.TabIndex = 1;
        btnKaydet.Text = "Kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Location = new Point(396, 288);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(96, 30);
        btnVazgec.TabIndex = 2;
        btnVazgec.Text = "Vazgeç";
        //
        // PersonelFormu
        //
        AcceptButton = btnKaydet;
        CancelButton = btnVazgec;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(504, 332);
        Controls.Add(grpBilgi);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PersonelFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
    }

    private GroupControl grpBilgi = null!;
    private TextEdit txtAdSoyad = null!;
    private TextEdit txtKullaniciAdi = null!;
    private ImageComboBoxEdit cmbRol = null!;
    private LookUpEdit lueSube = null!;
    private TextEdit txtParola = null!;
    private TextEdit txtParolaTekrar = null!;
    private SimpleButton btnKaydet = null!;
    private SimpleButton btnVazgec = null!;
}
