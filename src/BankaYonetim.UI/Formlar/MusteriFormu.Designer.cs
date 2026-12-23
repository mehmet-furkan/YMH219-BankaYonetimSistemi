#nullable enable
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;

namespace BankaYonetim.UI.Formlar;

partial class MusteriFormu
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        dogrulayici = new DXValidationProvider(components);
        lblTur = new LabelControl();
        rgTur = new RadioGroup();
        grpBireysel = new GroupControl();
        txtAd = new TextEdit();
        txtSoyad = new TextEdit();
        txtTckn = new TextEdit();
        deDogumTarihi = new DateEdit();
        grpKurumsal = new GroupControl();
        txtUnvan = new TextEdit();
        txtVergiNo = new TextEdit();
        grpIletisim = new GroupControl();
        txtTelefon = new TextEdit();
        txtEposta = new TextEdit();
        memoAdres = new MemoEdit();
        lueSube = new LookUpEdit();
        btnKaydet = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnKaydet);
        btnVazgec = new SimpleButton();
        SuspendLayout();
        //
        // dogrulayici: hatalar kutudan çıkınca (odak kaybında) ve Kaydet'te gösterilir
        //
        dogrulayici.ValidationMode = ValidationMode.Auto;
        //
        // lblTur / rgTur
        //
        lblTur.Location = new Point(16, 20);
        lblTur.Name = "lblTur";
        lblTur.Text = "Müşteri türü";
        rgTur.Location = new Point(130, 12);
        rgTur.Name = "rgTur";
        rgTur.Properties.Columns = 2;
        rgTur.Properties.Items.AddRange(new RadioGroupItem[] { new("Bireysel", "Bireysel"), new("Kurumsal", "Kurumsal") });
        rgTur.Size = new Size(220, 30);
        rgTur.TabIndex = 0;
        rgTur.EditValueChanged += rgTur_EditValueChanged;
        //
        // grpBireysel (kişi bilgileri)
        //
        grpBireysel.Location = new Point(12, 52);
        grpBireysel.Name = "grpBireysel";
        grpBireysel.Size = new Size(480, 194);
        grpBireysel.Text = "Kişi bilgileri";
        grpBireysel.TabIndex = 1;
        Satir(grpBireysel, "Ad", txtAd, 0);
        Satir(grpBireysel, "Soyad", txtSoyad, 1);
        Satir(grpBireysel, "T.C. kimlik no", txtTckn, 2);
        Satir(grpBireysel, "Doğum tarihi", deDogumTarihi, 3);
        txtTckn.Properties.MaxLength = 11;
        txtTckn.KeyPress += YalnizcaRakam_KeyPress;
        deDogumTarihi.Properties.MaxValue = DateTime.Today;
        deDogumTarihi.Properties.NullValuePrompt = "gg.aa.yyyy";
        //
        // grpKurumsal (şirket bilgileri) — bireysel grubunun yerinde, tür seçimine göre biri görünür
        //
        grpKurumsal.Location = new Point(12, 52);
        grpKurumsal.Name = "grpKurumsal";
        grpKurumsal.Size = new Size(480, 194);
        grpKurumsal.Text = "Şirket bilgileri";
        grpKurumsal.TabIndex = 2;
        Satir(grpKurumsal, "Unvan", txtUnvan, 0);
        Satir(grpKurumsal, "Vergi no", txtVergiNo, 1);
        txtVergiNo.Properties.MaxLength = 10;
        txtVergiNo.KeyPress += YalnizcaRakam_KeyPress;
        //
        // grpIletisim (her iki tür için ortak alanlar)
        //
        grpIletisim.Location = new Point(12, 254);
        grpIletisim.Name = "grpIletisim";
        grpIletisim.Size = new Size(480, 222);
        grpIletisim.Text = "İletişim ve şube";
        grpIletisim.TabIndex = 3;
        Satir(grpIletisim, "Telefon", txtTelefon, 0);
        Satir(grpIletisim, "E-posta", txtEposta, 1);
        Satir(grpIletisim, "Adres", memoAdres, 2);
        memoAdres.Size = new Size(320, 52);
        Satir(grpIletisim, "Şube", lueSube, 3, ekBosluk: 26);
        txtTelefon.Properties.MaxLength = 11;
        txtTelefon.Properties.NullValuePrompt = "05xxxxxxxxx";
        txtTelefon.KeyPress += YalnizcaRakam_KeyPress;
        lueSube.Properties.DisplayMember = "Ad";
        lueSube.Properties.ValueMember = "Id";
        lueSube.Properties.NullText = "Şube seçin";
        lueSube.Properties.Columns.AddRange(new LookUpColumnInfo[] { new("Ad", "Şube"), new("Il", "İl") });
        //
        // Düğmeler
        //
        btnKaydet.Location = new Point(292, 490);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(96, 30);
        btnKaydet.Text = "Kaydet";
        btnKaydet.TabIndex = 4;
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.CausesValidation = false; // Vazgeç'e basınca doğrulama çalışmasın
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Location = new Point(396, 490);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(96, 30);
        btnVazgec.Text = "Vazgeç";
        btnVazgec.TabIndex = 5;
        //
        // MusteriFormu
        //
        AcceptButton = btnKaydet;
        CancelButton = btnVazgec;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(504, 534);
        Controls.Add(lblTur);
        Controls.Add(rgTur);
        Controls.Add(grpBireysel);
        Controls.Add(grpKurumsal);
        Controls.Add(grpIletisim);
        Controls.Add(btnKaydet);
        Controls.Add(btnVazgec);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MusteriFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Müşteri";
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Gruba bir etiket + kutu satırı ekler (satır yüksekliği 38 piksel; ekBosluk çok satırlı kutudan sonrası için).</summary>
    private static void Satir(GroupControl grup, string etiket, BaseEdit kutu, int sira, int ekBosluk = 0)
    {
        int y = 36 + sira * 38 + ekBosluk;
        var lbl = new LabelControl { Text = etiket, Location = new Point(12, y + 7) };
        kutu.Location = new Point(140, y);
        kutu.Size = new Size(320, 24);
        kutu.TabIndex = sira;
        grup.Controls.Add(lbl);
        grup.Controls.Add(kutu);
    }

    private DXValidationProvider dogrulayici = null!;
    private LabelControl lblTur = null!;
    private RadioGroup rgTur = null!;
    private GroupControl grpBireysel = null!;
    private TextEdit txtAd = null!;
    private TextEdit txtSoyad = null!;
    private TextEdit txtTckn = null!;
    private DateEdit deDogumTarihi = null!;
    private GroupControl grpKurumsal = null!;
    private TextEdit txtUnvan = null!;
    private TextEdit txtVergiNo = null!;
    private GroupControl grpIletisim = null!;
    private TextEdit txtTelefon = null!;
    private TextEdit txtEposta = null!;
    private MemoEdit memoAdres = null!;
    private LookUpEdit lueSube = null!;
    private SimpleButton btnKaydet = null!;
    private SimpleButton btnVazgec = null!;
}
