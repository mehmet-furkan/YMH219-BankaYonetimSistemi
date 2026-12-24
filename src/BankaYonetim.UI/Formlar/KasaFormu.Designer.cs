#nullable enable
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

partial class KasaFormu
{
    private void InitializeComponent()
    {
        grpTutarlar = new GroupControl();
        spnTry = new SpinEdit();
        spnUsd = new SpinEdit();
        spnEur = new SpinEdit();
        lblFark = new LabelControl();
        lblAciklama = new LabelControl();
        txtAciklama = new TextEdit();
        btnKaydet = new SimpleButton();
        Gorunum.Birincil(btnKaydet);
        btnVazgec = new SimpleButton();
        SuspendLayout();
        //
        // grpTutarlar: üç para birimi ve altında fark
        //
        grpTutarlar.Location = new Point(12, 12);
        grpTutarlar.Name = "grpTutarlar";
        grpTutarlar.Size = new Size(480, 232);
        Duzen.Satir(grpTutarlar, "TRY", spnTry, 0, 220);
        Duzen.Satir(grpTutarlar, "USD", spnUsd, 1, 220);
        Duzen.Satir(grpTutarlar, "EUR", spnEur, 2, 220);
        foreach (var kutu in new[] { spnTry, spnUsd, spnEur })
        {
            Duzen.Tutar(kutu);
            kutu.EditValueChanged += Tutar_Degisti;
        }
        Duzen.BilgiEtiketi(lblFark, new Point(16, 156), new Size(448, 66));
        lblFark.Name = "lblFark";
        grpTutarlar.Controls.Add(lblFark);
        lblAciklama.Location = new Point(28, 262);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.Text = "Fark açıklaması";
        txtAciklama.Location = new Point(152, 256);
        txtAciklama.Name = "txtAciklama";
        txtAciklama.Size = new Size(340, 24);
        txtAciklama.TabIndex = 1;
        txtAciklama.Properties.MaxLength = 200;
        txtAciklama.Properties.NullValuePrompt = "Fark varsa nedeni";
        //
        // Düğmeler
        //
        btnKaydet.Location = new Point(262, 302);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(126, 30);
        btnKaydet.TabIndex = 2;
        btnKaydet.Click += btnKaydet_Click;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Location = new Point(396, 302);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.Size = new Size(96, 30);
        btnVazgec.TabIndex = 3;
        btnVazgec.Text = "Vazgeç";
        //
        // KasaFormu
        //
        Duzen.Pencere(this, "KasaFormu", new Size(504, 346), btnKaydet, btnVazgec);
        Controls.AddRange(new Control[] { grpTutarlar, lblAciklama, txtAciklama, btnKaydet, btnVazgec });
        ResumeLayout(false);
    }

    private GroupControl grpTutarlar = null!;
    private SpinEdit spnTry = null!;
    private SpinEdit spnUsd = null!;
    private SpinEdit spnEur = null!;
    private LabelControl lblFark = null!;
    private LabelControl lblAciklama = null!;
    private TextEdit txtAciklama = null!;
    private SimpleButton btnKaydet = null!;
    private SimpleButton btnVazgec = null!;
}
