using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Musteriler;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;

namespace BankaYonetim.UI.Formlar;

/// <summary>
/// Bireysel ya da kurumsal müşteri ekleme / düzenleme penceresi.
/// Doğrulama iki aşamalıdır: önce DXValidationProvider kutuların yanında hata simgesi gösterir
/// (boş alan, hatalı TCKN gibi); sonra iş katmanı aynı kuralları ve veritabanına bağlı olanları
/// (aynı TCKN'li başka müşteri var mı) bir kez daha denetler. İş katmanının hatası XtraMessageBox ile gösterilir.
/// </summary>
public partial class MusteriFormu : XtraForm
{
    private readonly IMusteriServisi _servis;
    private readonly Musteri? _duzenlenen;

    /// <summary>Kaydedilen müşteri (yeni eklendiyse numarası verilmiş hali).</summary>
    public Musteri? KaydedilenMusteri { get; private set; }

    /// <param name="duzenlenen">null ise yeni müşteri eklenir.</param>
    /// <param name="varsayilanSubeId">Yeni müşteride seçili gelecek şube (giriş yapan personelin şubesi).</param>
    public MusteriFormu(IMusteriServisi servis, Musteri? duzenlenen, int varsayilanSubeId)
    {
        InitializeComponent();
        _servis = servis;
        _duzenlenen = duzenlenen;

        lueSube.Properties.DataSource = _servis.Subeler();
        KurallariTanimla();

        if (duzenlenen is null)
        {
            Text = "Yeni Müşteri";
            rgTur.EditValue = "Bireysel";
            lueSube.EditValue = varsayilanSubeId;
            deDogumTarihi.EditValue = null; // bugünün tarihiyle dolu gelmesin, personel seçsin
        }
        else
        {
            Text = $"Müşteri Düzenle - {duzenlenen.MusteriNo}";
            rgTur.EditValue = duzenlenen.TurAdi;
            rgTur.Enabled = false; // kayıtlı müşterinin türü değiştirilemez
            Doldur(duzenlenen);
        }
        TureGoreAlanlariGoster();
    }

    private bool BireyselMi => Equals(rgTur.EditValue, "Bireysel");

    private void Doldur(Musteri m)
    {
        switch (m)
        {
            case BireyselMusteri b:
                txtAd.Text = b.Ad;
                txtSoyad.Text = b.Soyad;
                txtTckn.Text = b.Tckn;
                deDogumTarihi.EditValue = b.DogumTarihi == default ? null : b.DogumTarihi;
                break;
            case KurumsalMusteri k:
                txtUnvan.Text = k.Unvan;
                txtVergiNo.Text = k.VergiNo;
                break;
        }
        txtTelefon.Text = m.Telefon;
        txtEposta.Text = m.Eposta;
        memoAdres.Text = m.Adres;
        lueSube.EditValue = m.SubeId;
    }

    /// <summary>
    /// Her kutuya bir kural bağlanır. Türe özgü alanların kuralı yalnızca o tür seçiliyken çalışır,
    /// böylece gizli kalan kutular kaydı engellemez.
    /// </summary>
    private void KurallariTanimla()
    {
        Kural(txtAd, () => BireyselMi, d => Dolu(d), "Ad boş bırakılamaz.");
        Kural(txtSoyad, () => BireyselMi, d => Dolu(d), "Soyad boş bırakılamaz.");
        Kural(txtTckn, () => BireyselMi, d => KimlikDogrulayici.TcknGecerliMi(Metin(d)),
            "T.C. kimlik numarası geçersiz (11 hane, son iki hane kontrol hanesi).");
        Kural(deDogumTarihi, () => BireyselMi, d => d is DateTime t && t < DateTime.Today && t.Year >= 1900,
            "Geçerli bir doğum tarihi seçin.");
        Kural(txtUnvan, () => !BireyselMi, d => Dolu(d), "Şirket unvanı boş bırakılamaz.");
        Kural(txtVergiNo, () => !BireyselMi, d => KimlikDogrulayici.VergiNoGecerliMi(Metin(d)),
            "Vergi numarası 10 haneli olmalı.");
        Kural(txtTelefon, () => true, d => KimlikDogrulayici.TelefonGecerliMi(Metin(d)),
            "Telefon 05xxxxxxxxx biçiminde, 11 hane olmalı.");
        Kural(txtEposta, () => true, d => KimlikDogrulayici.EpostaGecerliMi(Metin(d)), "E-posta adresi geçersiz.");
        Kural(lueSube, () => true, d => d is int id && id > 0, "Şube seçilmeli.");
    }

    private void Kural(BaseEdit kutu, Func<bool> etkinMi, Func<object?, bool> gecerliMi, string hataMetni) =>
        dogrulayici.SetValidationRule(kutu, new KosulluKural(etkinMi, gecerliMi) { ErrorText = hataMetni });

    private static string Metin(object? deger) => deger?.ToString()?.Trim() ?? "";
    private static bool Dolu(object? deger) => Metin(deger).Length > 0;

    private void rgTur_EditValueChanged(object? sender, EventArgs e) => TureGoreAlanlariGoster();

    private void TureGoreAlanlariGoster()
    {
        grpBireysel.Visible = BireyselMi;
        grpKurumsal.Visible = !BireyselMi;
        // Tür değişince önceki türün hata simgeleri kalmasın.
        foreach (var kutu in new BaseEdit[] { txtAd, txtSoyad, txtTckn, deDogumTarihi, txtUnvan, txtVergiNo })
            dogrulayici.RemoveControlError(kutu);
    }

    /// <summary>TCKN, vergi no ve telefon kutularına yalnızca rakam yazılabilir.</summary>
    private void YalnizcaRakam_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (!dogrulayici.Validate())
        {
            XtraMessageBox.Show(this, "Kırmızı işaretli alanları düzeltin (simgenin üzerine gelince açıklama görünür).",
                "Eksik ya da hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (_duzenlenen is null)
            {
                Musteri yeni = BireyselMi ? new BireyselMusteri() : new KurumsalMusteri();
                AlanlariAktar(yeni);
                KaydedilenMusteri = _servis.Ekle(yeni);
            }
            else
            {
                AlanlariAktar(_duzenlenen);
                _servis.Guncelle(_duzenlenen); // hata olursa servis değerleri eski haline döndürür
                KaydedilenMusteri = _duzenlenen;
            }
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Müşteri kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Formdaki değerleri müşteri nesnesine yazar (çok biçimlilik: türüne göre farklı alanlar).</summary>
    private void AlanlariAktar(Musteri m)
    {
        switch (m)
        {
            case BireyselMusteri b:
                b.Ad = txtAd.Text.Trim();
                b.Soyad = txtSoyad.Text.Trim();
                b.Tckn = txtTckn.Text.Trim();
                b.DogumTarihi = (DateTime)deDogumTarihi.EditValue;
                break;
            case KurumsalMusteri k:
                k.Unvan = txtUnvan.Text.Trim();
                k.VergiNo = txtVergiNo.Text.Trim();
                break;
        }
        m.Telefon = txtTelefon.Text.Trim();
        m.Eposta = txtEposta.Text.Trim();
        m.Adres = memoAdres.Text.Trim();
        m.SubeId = (int)lueSube.EditValue;
    }

    /// <summary>
    /// Yalnızca etkinMi() true iken denetleyen doğrulama kuralı. DevExpress'in ValidationRule sınıfından
    /// kalıtılır ve Validate metodu ezilir (override).
    /// </summary>
    private sealed class KosulluKural(Func<bool> etkinMi, Func<object?, bool> gecerliMi) : ValidationRule
    {
        public override bool Validate(Control control, object value) => !etkinMi() || gecerliMi(value);
    }
}
