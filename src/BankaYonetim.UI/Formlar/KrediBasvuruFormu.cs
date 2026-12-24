using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

/// <summary>
/// İhtiyaç kredisi başvurusu. Bilgiler yazıldıkça aylık taksit, toplam ödeme ve kredi puanı nedenleriyle görünür;
/// kurala uymayan bilgi varsa kaydet düğmesi kapalı kalır.
/// </summary>
public partial class KrediBasvuruFormu : XtraForm
{
    private readonly KrediServisi _servis;
    private readonly IHesapServisi _hesaplar;
    private readonly Personel _personel;

    /// <summary>Kaydedilen başvuru.</summary>
    public Kredi? Basvuru { get; private set; }

    public KrediBasvuruFormu(KrediServisi servis, IMusteriServisi musteriler, IHesapServisi hesaplar, Personel personel)
    {
        InitializeComponent();
        _servis = servis;
        _hesaplar = hesaplar;
        _personel = personel;
        lueMusteri.Properties.DataSource = musteriler.Listele(null, MusteriTuruSecimi.Bireysel)
            .Select(m => new Secenek(m.Id, $"{m.MusteriNo} - {m.AdUnvan}")).ToList();
        spnTutar.Value = 100_000m;
        spnVade.Value = 12;
        spnFaiz.Value = 3.5m;
        Hesapla();
    }

    private void lueMusteri_EditValueChanged(object? sender, EventArgs e)
    {
        var hesaplar = lueMusteri.EditValue is int id
            ? _hesaplar.MusteriHesaplari(id).OfType<Entities.Hesaplar.VadesizHesap>().Where(h => h.AktifMi)
                .Select(h => new Secenek(h.Id, $"{Entities.Dogrulama.IbanYardimcisi.Bicimle(h.Iban)}   ({h.Bakiye:n2} TL)")).ToList()
            : [];
        lueHesap.Properties.DataSource = hesaplar;
        lueHesap.EditValue = hesaplar.Count > 0 ? hesaplar[0].Id : null;
        Hesapla();
    }

    private void Bilgi_Degisti(object? sender, EventArgs e) => Hesapla();

    private KrediBasvurusu? Bilgiler() =>
        lueMusteri.EditValue is int musteri && lueHesap.EditValue is int hesap
            ? new KrediBasvurusu(musteri, hesap, spnTutar.Value, (int)spnVade.Value, spnFaiz.Value / 100m, spnGelir.Value, spnDiger.Value)
            : null;

    private void Hesapla()
    {
        btnKaydet.Enabled = false;
        lblPuan.Text = "";
        lblSonuc.Appearance.ForeColor = Tema.Renkler.IkincilMetin;
        if (Bilgiler() is not { } b)
        {
            lblSonuc.Text = lueMusteri.EditValue is int ? "Müşterinin açık bir vadesiz TL hesabı yok; önce hesap açılmalı."
                : "Taksiti ve puanı görmek için müşteriyi seçin.";
            return;
        }
        try
        {
            var o = _servis.Onizle(b);
            lblSonuc.Appearance.ForeColor = Tema.Renkler.Metin;
            lblSonuc.Text = $"Aylık taksit: {o.AylikTaksit:n2} TL   (faiz, KKDF ve BSMV dahil)\n" +
                            $"Toplam geri ödeme: {o.ToplamOdeme:n2} TL\nFaiz ve vergi: {o.ToplamOdeme - b.Tutar:n2} TL";
            lblPuan.Text = $"Kredi puanı: {o.Puan}/100 - {KrediPuanKarti.Oneri(o.Puan)}\n" + string.Join("\n", o.Puanlar.Select(p => "• " + p));
            btnKaydet.Enabled = true;
        }
        catch (BankaException hata)
        {
            lblSonuc.Appearance.ForeColor = Tema.Renkler.Negatif;
            lblSonuc.Text = hata.Message;
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            Basvuru = _servis.Basvur(Bilgiler()!, _personel);
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Başvuru alınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private sealed record Secenek(int Id, string Gorunen);
}
