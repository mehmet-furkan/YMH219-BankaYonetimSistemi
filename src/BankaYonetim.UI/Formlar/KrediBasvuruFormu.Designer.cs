#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BankaYonetim.UI.Formlar;

partial class KrediBasvuruFormu
{
    private void InitializeComponent()
    {
        grpBilgi = new GroupControl();
        lueMusteri = new LookUpEdit();
        lueHesap = new LookUpEdit();
        spnTutar = new SpinEdit();
        spnVade = new SpinEdit();
        spnFaiz = new SpinEdit();
        spnGelir = new SpinEdit();
        spnDiger = new SpinEdit();
        grpSonuc = new GroupControl();
        lblSonuc = new LabelControl();
        lblPuan = new LabelControl();
        btnKaydet = new SimpleButton();
        Gorunum.Birincil(btnKaydet);
        btnVazgec = new SimpleButton();
        SuspendLayout();
        //
        // grpBilgi
        //
        grpBilgi.Location = new Point(12, 12);
        grpBilgi.Name = "grpBilgi";
        grpBilgi.Size = new Size(540, 304);
        grpBilgi.Text = "Başvuru bilgileri";
        Duzen.Satir(grpBilgi, "Müşteri", lueMusteri, 0, 380);
        Duzen.Satir(grpBilgi, "Bağlı hesap", lueHesap, 1, 380);
        Duzen.Satir(grpBilgi, "Kredi tutarı (TL)", spnTutar, 2, 200);
        Duzen.Satir(grpBilgi, "Vade (ay)", spnVade, 3, 200);
        Duzen.Satir(grpBilgi, "Aylık faiz (%)", spnFaiz, 4, 200);
        Duzen.Satir(grpBilgi, "Aylık gelir (TL)", spnGelir, 5, 200);
        Duzen.Satir(grpBilgi, "Diğer taksitler", spnDiger, 6, 200);
        grpBilgi.Controls.Add(new LabelControl { Text = "250.000 TL'ye kadar 36, üstünde 24 ay", Location = new Point(352, 153) });
        grpBilgi.Controls.Add(new LabelControl { Text = "başka bankalardaki aylık toplam", Location = new Point(352, 261) });
        foreach (var kutu in new[] { lueMusteri, lueHesap })
        {
            kutu.Properties.DisplayMember = "Gorunen";
            kutu.Properties.ValueMember = "Id";
            kutu.Properties.ShowHeader = false;
            kutu.Properties.Columns.Add(new LookUpColumnInfo("Gorunen", ""));
        }
        lueMusteri.Properties.NullText = "Bireysel müşteri seçin (yazarak arayabilirsiniz)";
        lueMusteri.Properties.SearchMode = SearchMode.AutoFilter;
        lueMusteri.Properties.PopupFilterMode = PopupFilterMode.Contains;
        lueMusteri.Properties.TextEditStyle = TextEditStyles.Standard;
        lueMusteri.EditValueChanged += lueMusteri_EditValueChanged;
        lueHesap.Properties.NullText = "";
        lueHesap.EditValueChanged += Bilgi_Degisti;
        Duzen.Tutar(spnTutar);
        Duzen.Tutar(spnGelir);
        Duzen.Tutar(spnDiger);
        spnTutar.Properties.Increment = spnGelir.Properties.Increment = 5_000m;
        spnVade.Properties.IsFloatValue = false;
        spnVade.Properties.MinValue = 3;
        spnVade.Properties.MaxValue = 36;
        spnFaiz.Properties.MinValue = 0.01m;
        spnFaiz.Properties.MaxValue = 10m;
        spnFaiz.Properties.Increment = 0.1m;
        foreach (var kutu in new[] { spnTutar, spnVade, spnFaiz, spnGelir, spnDiger })
            kutu.EditValueChanged += Bilgi_Degisti;
        //
        // grpSonuc: taksit ve puan kartı
        //
        grpSonuc.Location = new Point(12, 326);
        grpSonuc.Name = "grpSonuc";
        grpSonuc.Size = new Size(540, 214);
        grpSonuc.Text = "Hesap ve puan";
        Duzen.BilgiEtiketi(lblSonuc, new Point(16, 36), new Size(508, 60));
        lblSonuc.Name = "lblSonuc";
        Duzen.BilgiEtiketi(lblPuan, new Point(16, 104), new Size(508, 100));
        lblPuan.Name = "lblPuan";
        grpSonuc.Controls.Add(lblSonuc);
        grpSonuc.Controls.Add(lblPuan);
        //
        // Düğmeler
        //
        btnKaydet.Location = new Point(302, 552);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(146, 30);
        btnKaydet.Text = "Başvuruyu kaydet";
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Location = new Point(456, 552);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(96, 30);
        btnVazgec.Text = "Vazgeç";
        //
        // KrediBasvuruFormu
        //
        Duzen.Pencere(this, "KrediBasvuruFormu", new Size(564, 596), btnKaydet, btnVazgec);
        Text = "Yeni kredi başvurusu";
        Controls.AddRange(new Control[] { grpBilgi, grpSonuc, btnKaydet, btnVazgec });
        ResumeLayout(false);
    }

    private GroupControl grpBilgi = null!;
    private LookUpEdit lueMusteri = null!;
    private LookUpEdit lueHesap = null!;
    private SpinEdit spnTutar = null!;
    private SpinEdit spnVade = null!;
    private SpinEdit spnFaiz = null!;
    private SpinEdit spnGelir = null!;
    private SpinEdit spnDiger = null!;
    private GroupControl grpSonuc = null!;
    private LabelControl lblSonuc = null!;
    private LabelControl lblPuan = null!;
    private SimpleButton btnKaydet = null!;
    private SimpleButton btnVazgec = null!;
}
