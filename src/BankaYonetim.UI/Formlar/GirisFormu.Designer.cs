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
        amblem = new DevExpress.XtraEditors.PictureEdit();
        lblBaslik = new DevExpress.XtraEditors.LabelControl();
        lblAltBaslik = new DevExpress.XtraEditors.LabelControl();
        lblKullaniciAdi = new DevExpress.XtraEditors.LabelControl();
        txtKullaniciAdi = new DevExpress.XtraEditors.TextEdit();
        lblParola = new DevExpress.XtraEditors.LabelControl();
        txtParola = new DevExpress.XtraEditors.TextEdit();
        btnGiris = new DevExpress.XtraEditors.SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnGiris);
        btnIptal = new DevExpress.XtraEditors.SimpleButton();
        ((System.ComponentModel.ISupportInitialize)amblem.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).BeginInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).BeginInit();
        SuspendLayout();
        //
        // amblem
        //
        amblem.Location = new Point(186, 32);
        amblem.Name = "amblem";
        amblem.Properties.AllowFocused = false;
        amblem.Properties.Appearance.BackColor = Color.Transparent;
        amblem.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        amblem.Properties.ShowMenu = false;
        amblem.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Squeeze;
        amblem.Properties.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;
        amblem.Size = new Size(48, 48);
        amblem.TabStop = false;
        //
        // lblBaslik
        //
        lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 16F);
        lblBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblBaslik.Location = new Point(32, 90);
        lblBaslik.Name = "lblBaslik";
        lblBaslik.Size = new Size(356, 34);
        lblBaslik.Text = "Banka Yönetim Sistemi";
        //
        // lblAltBaslik
        //
        lblAltBaslik.Appearance.ForeColor = Color.Gray;
        lblAltBaslik.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        lblAltBaslik.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
        lblAltBaslik.Location = new Point(32, 126);
        lblAltBaslik.Name = "lblAltBaslik";
        lblAltBaslik.Size = new Size(356, 22);
        lblAltBaslik.Text = "Personel girişi";
        //
        // lblKullaniciAdi
        //
        lblKullaniciAdi.Location = new Point(32, 172);
        lblKullaniciAdi.Name = "lblKullaniciAdi";
        lblKullaniciAdi.Text = "Kullanıcı adı";
        //
        // txtKullaniciAdi
        //
        txtKullaniciAdi.Location = new Point(32, 194);
        txtKullaniciAdi.Name = "txtKullaniciAdi";
        txtKullaniciAdi.Properties.AutoHeight = false;
        txtKullaniciAdi.Size = new Size(356, 38);
        txtKullaniciAdi.TabIndex = 0;
        //
        // lblParola
        //
        lblParola.Location = new Point(32, 248);
        lblParola.Name = "lblParola";
        lblParola.Text = "Parola";
        //
        // txtParola
        //
        txtParola.Location = new Point(32, 270);
        txtParola.Name = "txtParola";
        txtParola.Properties.AutoHeight = false;
        txtParola.Properties.UseSystemPasswordChar = true;
        txtParola.Size = new Size(356, 38);
        txtParola.TabIndex = 1;
        //
        // btnGiris
        //
        btnGiris.Location = new Point(164, 336);
        btnGiris.Name = "btnGiris";
        btnGiris.Size = new Size(224, 40);
        btnGiris.TabIndex = 2;
        btnGiris.Text = "Giriş yap";
        btnGiris.Click += btnGiris_Click;
        //
        // btnIptal
        //
        btnIptal.DialogResult = DialogResult.Cancel;
        btnIptal.Location = new Point(32, 336);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(120, 40);
        btnIptal.TabIndex = 3;
        btnIptal.Text = "Vazgeç";
        //
        // GirisFormu
        //
        AcceptButton = btnGiris;
        CancelButton = btnIptal;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(420, 408);
        Controls.Add(amblem);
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
        ((System.ComponentModel.ISupportInitialize)amblem.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtKullaniciAdi.Properties).EndInit();
        ((System.ComponentModel.ISupportInitialize)txtParola.Properties).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DevExpress.XtraEditors.PictureEdit amblem = null!;
    private DevExpress.XtraEditors.LabelControl lblBaslik = null!;
    private DevExpress.XtraEditors.LabelControl lblAltBaslik = null!;
    private DevExpress.XtraEditors.LabelControl lblKullaniciAdi = null!;
    private DevExpress.XtraEditors.TextEdit txtKullaniciAdi = null!;
    private DevExpress.XtraEditors.LabelControl lblParola = null!;
    private DevExpress.XtraEditors.TextEdit txtParola = null!;
    private DevExpress.XtraEditors.SimpleButton btnGiris = null!;
    private DevExpress.XtraEditors.SimpleButton btnIptal = null!;
}
