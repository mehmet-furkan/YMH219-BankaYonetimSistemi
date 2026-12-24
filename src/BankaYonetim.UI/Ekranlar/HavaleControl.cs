using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Havale ekranı. Gönderen hesap listeden seçilir, alıcı IBAN'ı yazılır.
/// IBAN yazıldıkça kontrol hanesi (mod-97) denetlenir ve hesabın sahibi maskeli adla gösterilir,
/// böylece personel parayı yanlış kişiye göndermeden önce fark eder.
/// Havalenin kendisi iş katmanında tek veritabanı işlemiyle (transaction) yapılır.
/// </summary>
public partial class HavaleControl : XtraUserControl, IYenilenebilir
{
    private static Color Yesil => Tema.Renkler.Pozitif;
    private static Color Kirmizi => Tema.Renkler.Negatif;

    private readonly IHesapServisi _hesaplar;
    private readonly IIslemServisi _islemler;
    private readonly OnayServisi _onaylar;
    private readonly Personel _personel;

    /// <summary>Alıcı IBAN'ı geçerli ve havaleye uygunsa onun bilgisi, değilse null.</summary>
    private HesapOnizleme? _alici;

    public HavaleControl(IHesapServisi hesaplar, IIslemServisi islemler, OnayServisi onaylar, Personel personel)
    {
        InitializeComponent();
        _hesaplar = hesaplar;
        _islemler = islemler;
        _onaylar = onaylar;
        _personel = personel;
        HesapSecici.Ayarla(lueGonderen);
        Yenile();
    }

    public void Yenile()
    {
        HesapSecici.Doldur(lueGonderen, _hesaplar);
        GondereniYaz();
        AliciyiDenetle();
    }

    private void lueGonderen_EditValueChanged(object? sender, EventArgs e)
    {
        GondereniYaz();
        AliciyiDenetle(); // para birimi uyumu gönderene bağlı
    }

    private void GondereniYaz()
    {
        var g = HesapSecici.Secili(lueGonderen);
        lblGonderen.Text = g is null
            ? "Parayı gönderecek hesabı seçin."
            : $"{g.MusteriNo} - {g.MusteriAdi}   •   {g.Tur}\nBakiye: {g.Bakiye:n2} {g.ParaBirimi}";
        lblBirim.Text = g?.ParaBirimi ?? "";
    }

    private void txtAlici_EditValueChanged(object? sender, EventArgs e) => AliciyiDenetle();

    /// <summary>Alıcı IBAN'ını adım adım denetler ve sonucu yeşil (uygun) ya da kırmızı (sorunlu) yazar.</summary>
    private void AliciyiDenetle()
    {
        _alici = null;
        string iban = (txtAlici.Text ?? "").Replace(" ", "").ToUpperInvariant();
        if (iban.Length == 0)
        {
            Yaz("Alıcının IBAN'ını yazın (TR ile başlayan 26 karakter).", Tema.Renkler.IkincilMetin);
            return;
        }
        if (iban.Length < IbanYardimcisi.Uzunluk)
        {
            Yaz($"{iban.Length}/{IbanYardimcisi.Uzunluk} karakter", Tema.Renkler.IkincilMetin);
            return;
        }
        if (!IbanYardimcisi.GecerliMi(iban))
        {
            Yaz("IBAN geçersiz: kontrol haneleri tutmuyor, yazımı kontrol edin.", Kirmizi);
            return;
        }

        var onizleme = _islemler.HesapOnizle(iban);
        var gonderen = HesapSecici.Secili(lueGonderen);
        if (onizleme is null)
            Yaz("IBAN geçerli ama bankamızda böyle bir hesap yok.", Kirmizi);
        else if (!onizleme.Aktif)
            Yaz($"{onizleme.MaskeliAd} - bu hesap kapalı, havale yapılamaz.", Kirmizi);
        else if (!onizleme.ParaGirebilir)
            Yaz($"{onizleme.MaskeliAd} - vadeli hesaba havale yapılamaz.", Kirmizi);
        else if (gonderen is not null && gonderen.Iban == onizleme.Iban)
            Yaz("Gönderen ve alıcı hesap aynı olamaz.", Kirmizi);
        else if (gonderen is not null && gonderen.ParaBirimi != onizleme.ParaBirimi.ToString())
            Yaz($"{onizleme.MaskeliAd} - {onizleme.ParaBirimi} hesabı. Gönderen {gonderen.ParaBirimi}; " +
                "farklı para birimleri arasında havale yapılamaz.", Kirmizi);
        else
        {
            _alici = onizleme;
            Yaz($"✓ {onizleme.MaskeliAd}   •   {onizleme.Tur} hesap, {onizleme.ParaBirimi}", Yesil);
        }
    }

    private void Yaz(string metin, Color renk)
    {
        lblAlici.Text = metin;
        lblAlici.Appearance.ForeColor = renk;
    }

    private void btnGonder_Click(object? sender, EventArgs e)
    {
        var gonderen = HesapSecici.Secili(lueGonderen);
        string? eksik = gonderen is null ? "Gönderen hesabı seçin."
            : _alici is null ? "Alıcı IBAN'ı geçerli değil; kutunun altındaki uyarıya bakın."
            : spnTutar.Value <= 0 ? "Tutar sıfırdan büyük olmalı."
            : null;
        if (eksik is not null)
        {
            XtraMessageBox.Show(this, eksik, "Eksik bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal tutar = spnTutar.Value;
        var cevap = XtraMessageBox.Show(this,
            $"Gönderen: {gonderen!.Iban}\n{gonderen.MusteriAdi}\n\n" +
            $"Alıcı: {_alici!.Iban}\n{_alici.MaskeliAd}\n\n" +
            $"Tutar: {tutar:n2} {gonderen.ParaBirimi}\n\nHavale yapılsın mı?",
            "Havale onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        Islem giden;
        try
        {
            (giden, _) = _islemler.Havale(gonderen.Iban, _alici.Iban, tutar, txtAciklama.Text.Trim(), _personel);
        }
        catch (OnayGerekliException hata)
        {
            if (OnayaGonder.Sor(this, hata,
                    () => _onaylar.HavaleIste(gonderen.Iban, _alici.Iban, tutar, txtAciklama.Text.Trim(), _personel, hata)))
                Temizle();
            return;
        }
        catch (BankaException hata)
        {
            // Hata olursa iki hesabın bakiyesi de değişmeden kalır (transaction geri alınır).
            XtraMessageBox.Show(this, hata.Message + "\n\nHiçbir hesabın bakiyesi değişmedi.", "Havale yapılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Yenile();
        decimal yeniBakiye = HesapSecici.Secili(lueGonderen)?.Bakiye ?? 0;
        XtraMessageBox.Show(this, $"Havale tamamlandı.\n\nGönderenin yeni bakiyesi: {yeniBakiye:n2} {gonderen.ParaBirimi}",
            "Havale", MessageBoxButtons.OK, MessageBoxIcon.Information);
        RiskUyarisi.GerekirseGoster(this, giden);
        Temizle();
    }

    private void Temizle()
    {
        txtAlici.Text = "";
        spnTutar.Value = 0;
        txtAciklama.Text = "";
    }
}
