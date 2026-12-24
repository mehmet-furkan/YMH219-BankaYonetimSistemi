using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;

namespace BankaYonetim.UI.Formlar;

/// <summary>
/// Yeni hesap açma penceresi. Önce müşteri ve hesap türü seçilir; seçilen türe göre
/// yalnızca o türün alanları görünür (vadesizde günlük limit, vadelide vade ve faiz, dövizde para birimi).
/// Vadeli hesapta, girilen tutar ve orana göre vade sonunda alınacak faiz anında gösterilir.
/// IBAN'ı iş katmanı üretir; kurallara uymayan girişte iş katmanının hatası XtraMessageBox ile gösterilir.
/// </summary>
public partial class HesapAcFormu : XtraForm
{
    private readonly IHesapServisi _hesaplar;
    private readonly Personel _personel;

    /// <summary>Açılan hesap (IBAN'ı üretilmiş hali).</summary>
    public Hesap? AcilanHesap { get; private set; }

    /// <param name="seciliMusteriId">Verilirse o müşteri seçili gelir (ör. listede seçili satırın sahibi).</param>
    public HesapAcFormu(IHesapServisi hesaplar, IMusteriServisi musteriler, Personel personel, int? seciliMusteriId = null)
    {
        InitializeComponent();
        _hesaplar = hesaplar;
        _personel = personel;

        // Yalnızca aktif müşterilere hesap açılabilir; listede "M000001 - Ad Soyad" biçiminde görünür.
        lueMusteri.Properties.DataSource = musteriler.Ara(null)
            .Select(m => new MusteriSecenegi(m.Id, m.MusteriNo, m.GorunenAd, m.TurAdi))
            .ToList();
        if (seciliMusteriId is int id)
            lueMusteri.EditValue = id;

        rgTur.EditValue = HesapTuruSecimi.Vadesiz;
        rgBirim.EditValue = ParaBirimi.USD;
        rgTalimat.EditValue = VadeTalimati.Yenile;
        deVadeBitis.EditValue = Takvim.Bugun.AddMonths(3);
        deVadeBitis.Properties.MinValue = Takvim.Bugun.AddDays(1);

        dogrulayici.SetValidationRule(lueMusteri, new ConditionValidationRule
        {
            ConditionOperator = ConditionOperator.IsNotBlank,
            ErrorText = "Hesabın açılacağı müşteriyi seçin."
        });

        TureGoreAlanlariGoster();
    }

    private HesapTuruSecimi SeciliTur => (HesapTuruSecimi)rgTur.EditValue;

    private void rgTur_EditValueChanged(object? sender, EventArgs e) => TureGoreAlanlariGoster();

    private void TureGoreAlanlariGoster()
    {
        grpVadesiz.Visible = SeciliTur == HesapTuruSecimi.Vadesiz;
        grpVadeli.Visible = SeciliTur == HesapTuruSecimi.Vadeli;
        grpDoviz.Visible = SeciliTur == HesapTuruSecimi.Doviz;
        BirimEtiketiniYaz();
        FaizOnizlemesiniYaz();
    }

    private void rgBirim_EditValueChanged(object? sender, EventArgs e) => BirimEtiketiniYaz();

    /// <summary>İlk yatırma kutusunun yanında hangi para biriminde yatırıldığı yazar.</summary>
    private void BirimEtiketiniYaz() =>
        lblBirim.Text = SeciliTur == HesapTuruSecimi.Doviz ? rgBirim.EditValue?.ToString() ?? "" : "TRY";

    private void Onizleme_Degisti(object? sender, EventArgs e) => FaizOnizlemesiniYaz();

    /// <summary>Vadeli hesapta "vade sonunda şu kadar faiz alırsınız" bilgisini günceller.</summary>
    private void FaizOnizlemesiniYaz()
    {
        if (SeciliTur != HesapTuruSecimi.Vadeli)
            return;
        if (deVadeBitis.EditValue is not DateTime vade || vade.Date <= Takvim.Bugun)
        {
            lblOnizleme.Text = "Vade bitiş tarihi bugünden sonra olmalı.";
            return;
        }

        decimal anapara = spnIlkYatirma.Value;
        var faiz = _hesaplar.VadeSonuFaizi(anapara, spnFaiz.Value / 100m, vade);
        int gun = (vade.Date - Takvim.Bugun).Days;
        lblOnizleme.Text = anapara <= 0
            ? $"Vade {gun} gün. Faiz önizlemesi için ilk yatırma tutarını girin."
            : $"Vade {gun} gün. Faiz: {faiz.Brut:c2}, stopaj: {faiz.Stopaj:c2}\nVade sonunda ele geçen: {anapara + faiz.Net:c2}";
    }

    private void btnAc_Click(object? sender, EventArgs e)
    {
        if (!dogrulayici.Validate())
        {
            XtraMessageBox.Show(this, "Hesabın açılacağı müşteriyi seçin.", "Eksik bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int musteriId = (int)lueMusteri.EditValue;
        decimal ilkYatirma = spnIlkYatirma.Value;
        try
        {
            AcilanHesap = SeciliTur switch
            {
                HesapTuruSecimi.Vadeli => _hesaplar.VadeliAc(musteriId, _personel,
                    deVadeBitis.EditValue is DateTime vade ? vade : Takvim.Bugun,
                    spnFaiz.Value / 100m, ilkYatirma, (VadeTalimati)rgTalimat.EditValue),
                HesapTuruSecimi.Doviz => _hesaplar.DovizAc(musteriId, _personel,
                    (ParaBirimi)rgBirim.EditValue, ilkYatirma),
                _ => _hesaplar.VadesizAc(musteriId, _personel, ilkYatirma, spnGunlukLimit.Value)
            };
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Hesap açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Müşteri seçim kutusunun bir satırı.</summary>
    private sealed record MusteriSecenegi(int Id, string MusteriNo, string Ad, string Tur)
    {
        public string Gorunen => $"{MusteriNo} - {Ad}";
    }

    /// <summary>Açılan hesabın kullanıcıya gösterilecek özeti (IBAN dörtlü gruplar halinde).</summary>
    public static string Ozet(Hesap hesap) =>
        $"{hesap.TurAdi} hesap açıldı.\n\nIBAN: {IbanYardimcisi.Bicimle(hesap.Iban)}\nBakiye: {hesap.Bakiye:n2} {hesap.ParaBirimi}";
}
