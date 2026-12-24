#nullable enable
using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Entities;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;

namespace BankaYonetim.UI.Formlar;

partial class HesapAcFormu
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
        lblMusteri = new LabelControl();
        lueMusteri = new LookUpEdit();
        lblTur = new LabelControl();
        rgTur = new RadioGroup();
        grpVadesiz = new GroupControl();
        spnGunlukLimit = new SpinEdit();
        grpVadeli = new GroupControl();
        deVadeBitis = new DateEdit();
        spnFaiz = new SpinEdit();
        rgTalimat = new RadioGroup();
        lblOnizleme = new LabelControl();
        grpDoviz = new GroupControl();
        rgBirim = new RadioGroup();
        grpIlkYatirma = new GroupControl();
        spnIlkYatirma = new SpinEdit();
        lblBirim = new LabelControl();
        btnAc = new SimpleButton();
        BankaYonetim.UI.Ortak.Gorunum.Birincil(btnAc);
        btnVazgec = new SimpleButton();
        SuspendLayout();
        //
        // dogrulayici
        //
        dogrulayici.ValidationMode = ValidationMode.Auto;
        //
        // lblMusteri / lueMusteri: yazdıkça süzülen müşteri listesi
        //
        lblMusteri.Location = new Point(16, 20);
        lblMusteri.Name = "lblMusteri";
        lblMusteri.Text = "Müşteri";
        lueMusteri.Location = new Point(130, 16);
        lueMusteri.Name = "lueMusteri";
        lueMusteri.Size = new Size(362, 24);
        lueMusteri.TabIndex = 0;
        lueMusteri.Properties.DisplayMember = "Gorunen";
        lueMusteri.Properties.ValueMember = "Id";
        lueMusteri.Properties.NullText = "Müşteri seçin (no ya da ad yazarak arayabilirsiniz)";
        lueMusteri.Properties.SearchMode = SearchMode.AutoFilter;
        lueMusteri.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
        lueMusteri.Properties.PopupWidth = 420;
        lueMusteri.Properties.Columns.AddRange(new LookUpColumnInfo[]
        {
            new("MusteriNo", "Müşteri No", 80), new("Ad", "Ad Soyad / Unvan", 220), new("Tur", "Tür", 70)
        });
        //
        // lblTur / rgTur: hesap türü
        //
        lblTur.Location = new Point(16, 58);
        lblTur.Name = "lblTur";
        lblTur.Text = "Hesap türü";
        rgTur.Location = new Point(130, 50);
        rgTur.Name = "rgTur";
        rgTur.Properties.Columns = 3;
        rgTur.Properties.Items.AddRange(new RadioGroupItem[]
        {
            new(HesapTuruSecimi.Vadesiz, "Vadesiz"), new(HesapTuruSecimi.Vadeli, "Vadeli"), new(HesapTuruSecimi.Doviz, "Döviz")
        });
        rgTur.Size = new Size(300, 30);
        rgTur.TabIndex = 1;
        rgTur.EditValueChanged += rgTur_EditValueChanged;
        //
        // grpVadesiz / grpVadeli / grpDoviz: aynı yerde durur, türe göre biri görünür
        //
        Grup(grpVadesiz, "Vadesiz hesap", 2);
        Satir(grpVadesiz, "Günlük limit (₺)", spnGunlukLimit, 0);
        Tutar(spnGunlukLimit, enAz: 1_000m, artis: 5_000m);
        spnGunlukLimit.Value = 50_000m;

        Grup(grpVadeli, "Vadeli hesap", 3);
        Satir(grpVadeli, "Vade bitiş tarihi", deVadeBitis, 0);
        Satir(grpVadeli, "Yıllık faiz (%)", spnFaiz, 1);
        spnFaiz.Properties.IsFloatValue = true;
        spnFaiz.Properties.MinValue = 1m;
        spnFaiz.Properties.MaxValue = 99m;
        spnFaiz.Properties.Increment = 0.5m;
        spnFaiz.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        spnFaiz.Properties.DisplayFormat.FormatString = "n2";
        spnFaiz.Value = 40m;
        spnFaiz.EditValueChanged += Onizleme_Degisti;
        deVadeBitis.EditValueChanged += Onizleme_Degisti;
        Satir(grpVadeli, "Vade sonunda", rgTalimat, 2);
        rgTalimat.Name = "rgTalimat";
        rgTalimat.Properties.Columns = 2;
        rgTalimat.Properties.Items.AddRange(new RadioGroupItem[]
        {
            new(VadeTalimati.Yenile, "Faiziyle yenile"), new(VadeTalimati.VadesizeAktar, "Vadesize aktar")
        });
        rgTalimat.Size = new Size(320, 30);
        lblOnizleme.Appearance.ForeColor = Color.SeaGreen;
        lblOnizleme.AutoSizeMode = LabelAutoSizeMode.None;
        lblOnizleme.Location = new Point(12, 146);
        lblOnizleme.Name = "lblOnizleme";
        lblOnizleme.Size = new Size(456, 36);
        lblOnizleme.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        grpVadeli.Controls.Add(lblOnizleme);

        Grup(grpDoviz, "Döviz hesabı", 4);
        var lblBirimSecimi = new LabelControl { Text = "Para birimi", Location = new Point(12, 44) };
        grpDoviz.Controls.Add(lblBirimSecimi);
        rgBirim.Location = new Point(140, 36);
        rgBirim.Name = "rgBirim";
        rgBirim.Properties.Columns = 2;
        rgBirim.Properties.Items.AddRange(new RadioGroupItem[] { new(ParaBirimi.USD, "USD"), new(ParaBirimi.EUR, "EUR") });
        rgBirim.Size = new Size(200, 30);
        rgBirim.EditValueChanged += rgBirim_EditValueChanged;
        grpDoviz.Controls.Add(rgBirim);
        var lblKurNotu = new LabelControl
        {
            Text = "Gerçek kur verisi olmadığı için döviz hesabından TL hesaba havale yapılamaz.",
            Location = new Point(12, 80),
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(456, 44)
        };
        lblKurNotu.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        lblKurNotu.Appearance.ForeColor = Color.Gray;
        grpDoviz.Controls.Add(lblKurNotu);
        //
        // grpIlkYatirma: her tür için ortak
        //
        grpIlkYatirma.Location = new Point(12, 290);
        grpIlkYatirma.Name = "grpIlkYatirma";
        grpIlkYatirma.Size = new Size(480, 72);
        grpIlkYatirma.Text = "Açılış";
        grpIlkYatirma.TabIndex = 5;
        Satir(grpIlkYatirma, "İlk yatırma", spnIlkYatirma, 0);
        spnIlkYatirma.Size = new Size(240, 24);
        Tutar(spnIlkYatirma, enAz: 0m, artis: 1_000m);
        spnIlkYatirma.EditValueChanged += Onizleme_Degisti;
        lblBirim.Location = new Point(390, 40);
        lblBirim.Name = "lblBirim";
        lblBirim.Text = "TRY";
        grpIlkYatirma.Controls.Add(lblBirim);
        //
        // Düğmeler
        //
        btnAc.Location = new Point(292, 376);
        btnAc.Name = "btnAc";
        btnAc.Size = new Size(96, 30);
        btnAc.Text = "Hesabı aç";
        btnAc.TabIndex = 6;
        btnAc.Click += btnAc_Click;
        btnVazgec.CausesValidation = false;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Location = new Point(396, 376);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(96, 30);
        btnVazgec.Text = "Vazgeç";
        btnVazgec.TabIndex = 7;
        //
        // HesapAcFormu
        //
        AcceptButton = btnAc;
        CancelButton = btnVazgec;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(504, 420);
        Controls.Add(lblMusteri);
        Controls.Add(lueMusteri);
        Controls.Add(lblTur);
        Controls.Add(rgTur);
        Controls.Add(grpVadesiz);
        Controls.Add(grpVadeli);
        Controls.Add(grpDoviz);
        Controls.Add(grpIlkYatirma);
        Controls.Add(btnAc);
        Controls.Add(btnVazgec);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "HesapAcFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Yeni Hesap";
        ResumeLayout(false);
        PerformLayout();
    }

    /// <summary>Türe özgü grupların ortak yeri ve boyutu (üst üste durur, biri görünür).</summary>
    private static void Grup(GroupControl grup, string baslik, int sira)
    {
        grup.Location = new Point(12, 92);
        grup.Size = new Size(480, 190);
        grup.Text = baslik;
        grup.TabIndex = sira;
    }

    /// <summary>Gruba bir etiket + kutu satırı ekler (satır yüksekliği 36 piksel).</summary>
    private static void Satir(GroupControl grup, string etiket, BaseEdit kutu, int sira)
    {
        int y = 36 + sira * 36;
        var lbl = new LabelControl { Text = etiket, Location = new Point(12, y + 4) };
        kutu.Location = new Point(140, y);
        kutu.Size = new Size(200, 24);
        kutu.TabIndex = sira;
        grup.Controls.Add(lbl);
        grup.Controls.Add(kutu);
    }

    /// <summary>Para tutarı kutusu: kuruşlu, binlik ayraçlı ("50.000,00"), negatif girilemez.</summary>
    private static void Tutar(SpinEdit kutu, decimal enAz, decimal artis)
    {
        kutu.Properties.IsFloatValue = true;
        kutu.Properties.MinValue = enAz;
        kutu.Properties.MaxValue = 10_000_000m;
        kutu.Properties.Increment = artis;
        kutu.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        kutu.Properties.DisplayFormat.FormatString = "n2";
        kutu.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        kutu.Properties.EditFormat.FormatString = "n2";
    }

    private DXValidationProvider dogrulayici = null!;
    private LabelControl lblMusteri = null!;
    private LookUpEdit lueMusteri = null!;
    private LabelControl lblTur = null!;
    private RadioGroup rgTur = null!;
    private GroupControl grpVadesiz = null!;
    private SpinEdit spnGunlukLimit = null!;
    private GroupControl grpVadeli = null!;
    private DateEdit deVadeBitis = null!;
    private SpinEdit spnFaiz = null!;
    private RadioGroup rgTalimat = null!;
    private LabelControl lblOnizleme = null!;
    private GroupControl grpDoviz = null!;
    private RadioGroup rgBirim = null!;
    private GroupControl grpIlkYatirma = null!;
    private SpinEdit spnIlkYatirma = null!;
    private LabelControl lblBirim = null!;
    private SimpleButton btnAc = null!;
    private SimpleButton btnVazgec = null!;
}
