using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Para yatırma / çekme ekranı. Hesap seçilir, işlem türü (yatır ya da çek) ve tutar girilir.
/// Onaydan sonra iş katmanındaki IIslemServisi çağrılır; kural ihlalleri (yetersiz bakiye,
/// günlük limit, vadesi dolmamış vadeli hesap, kapalı hesap) Türkçe uyarı olarak gösterilir.
/// </summary>
public partial class ParaIslemControl : XtraUserControl, IYenilenebilir
{
    private enum IslemSecimi { Yatir, Cek }

    private readonly IHesapServisi _hesaplar;
    private readonly IIslemServisi _islemler;
    private readonly OnayServisi _onaylar;
    private readonly Personel _personel;

    public ParaIslemControl(IHesapServisi hesaplar, IIslemServisi islemler, OnayServisi onaylar, Personel personel)
    {
        InitializeComponent();
        _hesaplar = hesaplar;
        _islemler = islemler;
        _onaylar = onaylar;
        _personel = personel;

        HesapSecici.Ayarla(lueHesap);
        rgIslem.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[]
        {
            new(IslemSecimi.Yatir, "Para yatır"),
            new(IslemSecimi.Cek, "Para çek")
        });
        rgIslem.EditValue = IslemSecimi.Yatir;
        Yenile();
    }

    public void Yenile()
    {
        HesapSecici.Doldur(lueHesap, _hesaplar);
        BilgiyiYaz();
    }

    private IslemSecimi Secim => rgIslem.EditValue is IslemSecimi s ? s : IslemSecimi.Yatir;

    private void Secim_Degisti(object? sender, EventArgs e) => BilgiyiYaz();

    /// <summary>Seçili hesabın sahibi, bakiyesi ve (varsa) türüne özgü kuralı yazar.</summary>
    private void BilgiyiYaz()
    {
        btnUygula.Text = Secim == IslemSecimi.Yatir ? "Para yatır" : "Para çek";
        if (HesapSecici.Secili(lueHesap) is not { } h)
        {
            lblBilgi.Text = "Önce işlem yapılacak hesabı seçin.";
            lblBirim.Text = "";
            return;
        }

        lblBirim.Text = h.ParaBirimi;
        string kural = h switch
        {
            { VadeBitis: DateTime vade } when vade.Date > Takvim.Bugun =>
                $"Vadeli hesap: vade {vade:dd.MM.yyyy} tarihinde dolar, o güne kadar para eklenemez ve çekilemez.",
            { VadeBitis: not null } =>
                "Vadesi dolan hesap: faiz gün sonunda işlenir. Vadeli hesaba para eklenemez.",
            { GunlukLimit: decimal limit } =>
                $"Günlük çekme + havale limiti: {limit:n2} {h.ParaBirimi} (gişede aşılırsa yönetici onayı istenir).",
            _ => ""
        };
        lblBilgi.Text = $"{h.MusteriNo} - {h.MusteriAdi}   •   {h.Tur} hesap\n" +
                        $"Bakiye: {h.Bakiye:n2} {h.ParaBirimi}\n{kural}";
    }

    private void btnUygula_Click(object? sender, EventArgs e)
    {
        if (HesapSecici.Secili(lueHesap) is not { } hesap)
        {
            XtraMessageBox.Show(this, "İşlem yapılacak hesabı seçin.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        decimal tutar = spnTutar.Value;
        if (tutar <= 0)
        {
            XtraMessageBox.Show(this, "Tutar sıfırdan büyük olmalı.", "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string islemAdi = Secim == IslemSecimi.Yatir ? "yatırılacak" : "çekilecek";
        var cevap = XtraMessageBox.Show(this,
            $"{hesap.Iban}\n{hesap.MusteriAdi}\n\n{tutar:n2} {hesap.ParaBirimi} {islemAdi}. Onaylıyor musunuz?",
            btnUygula.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        Islem islem;
        try
        {
            islem = Secim == IslemSecimi.Yatir
                ? _islemler.ParaYatir(hesap.Iban, tutar, txtAciklama.Text.Trim(), _personel)
                : _islemler.ParaCek(hesap.Iban, tutar, txtAciklama.Text.Trim(), _personel);
        }
        catch (OnayGerekliException hata)
        {
            if (OnayaGonder.Sor(this, hata, () => _onaylar.CekmeIste(hesap.Iban, tutar, txtAciklama.Text.Trim(), _personel, hata)))
                Temizle();
            return;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Yenile(); // yeni bakiye
        decimal yeniBakiye = HesapSecici.Secili(lueHesap)?.Bakiye ?? 0;
        XtraMessageBox.Show(this, $"İşlem tamamlandı.\n\nYeni bakiye: {yeniBakiye:n2} {hesap.ParaBirimi}",
            btnUygula.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        RiskUyarisi.GerekirseGoster(this, islem);
        Temizle();
    }

    private void Temizle()
    {
        spnTutar.Value = 0;
        txtAciklama.Text = "";
    }
}
