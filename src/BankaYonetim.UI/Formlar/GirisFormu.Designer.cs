#nullable enable
namespace BankaYonetim.UI.Formlar;

partial class GirisFormu
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblParola = new DevExpress.XtraEditors.LabelControl();
        txtParola = new DevExpress.XtraEditors.TextEdit();
        btnGiris = new DevExpress.XtraEditors.SimpleButton();
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
        SuspendLayout();
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 16F);
        lblBaslik.Location = new Point(32, 24);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Text = "Banka Yönetim Sistemi";
        //
        // lblAltBaslik
        //
        lblAltBaslik.Appearance.ForeColor = Color.Gray;
        lblAltBaslik.Location = new Point(34, 62);
        lblAltBaslik.Name = "lblAltBaslik";
        lblAltBaslik.Text = "Personel girişi";
        //
        // lblKullaniciAdi
        //
        lblKullaniciAdi.Location = new Point(34, 100);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        txtKullaniciAdi.Location = new Point(34, 120);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Size = new Size(300, 28);
        txtKullaniciAdi.TabIndex = 0;
        //
        // lblParola
        //
        lblParola.Location = new Point(34, 160);
        lblParola.Name = "lblParola";
        lblParola.Text = "Parola";
        //
        // txtParola
        //
        txtParola.Location = new Point(34, 180);
        txtParola.Name = "txtParola";
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParola.Size = new Size(300, 28);
        txtParola.TabIndex = 1;
        //
        // btnGiris
        //
        btnGiris.Location = new Point(184, 230);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(150, 34);
        btnGiris.TabIndex = 2;
        btnGiris.Text = "Giriş yap";
        btnGiris.Click += btnGiris_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(34, 230);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(140, 34);
        btnIptal.TabIndex = 3;
        btnIptal.Text = "Vazgeç";
        //
        // GirisFormu
        //
        AcceptButton = btnGiris;
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(370, 296);
        Controls.Add(lblBaslik);
        Controls.Add(lblAltBaslik);
        Controls.Add(lblKullaniciAdi);
        Controls.Add(txtKullaniciAdi);
        Controls.Add(lblParola);
        Controls.Add(txtParola);
        Controls.Add(btnGiris);
        Controls.Add(btnIptal);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "GirisFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Giriş";
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.LabelControl lblBaslik = null!;
    private DevExpress.XtraEditors.LabelControl lblAltBaslik = null!;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi = null!;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi = null!;
    private DevExpress.XtraEditors.LabelControl lblParola = null!;
    private DevExpress.XtraEditors.TextEdit txtParola = null!;
    private DevExpress.XtraEditors.SimpleButton btnGiris = null!;
    private DevExpress.XtraEditors.SimpleButton btnIptal = null!;
}
