using BankaYonetim.Business.GunSonu;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Gün Sonu ekranı (yalnızca yönetici): açık iş gününü kapatır, vadesi gelen hesapların faizini işletir ve
/// ertesi günü açar. Program birkaç gün açılmadıysa geride kalan günleri sırayla kapatır.
/// </summary>
public partial class GunSonuControl : XtraUserControl, IYenilenebilir
{
    private readonly GunSonuServisi _gunSonu;
    private readonly IIsGunu _isGunu;
    private readonly OnayServisi _onaylar;
    private readonly KasaServisi _kasa;
    private readonly Personel _personel;
    private readonly Action _durumDegisti;

    private int _bekleyenOnay, _vadesiGelen;

    /// <param name="durumDegisti">Gün değişince çağrılır; ana pencere üst çubuktaki tarihi tazeler.</param>
    public GunSonuControl(GunSonuServisi gunSonu, IIsGunu isGunu, OnayServisi onaylar, KasaServisi kasa, Personel personel, Action durumDegisti)
    {
        InitializeComponent();
        _gunSonu = gunSonu;
        _isGunu = isGunu;
        _onaylar = onaylar;
        _kasa = kasa;
        _personel = personel;
        _durumDegisti = durumDegisti;
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            var vadeliler = _gunSonu.VadeliHesaplar();
            _vadesiGelen = vadeliler.Count(v => !v.IncelemeGerekli);
            _bekleyenOnay = _onaylar.BekleyenSayisi(_personel);
            int geride = _isGunu.GeridekiGun, acikKasa = _kasa.AcikKasalar().Count;

            serit.Doldur(
                new SeritBolumu("Açık iş günü", $"{_isGunu.Bugun:dd.MM.yyyy}",
                    _isGunu.DemoTarihiMi ? "Gerçek tarihten ileride" : $"{_isGunu.Bugun:dddd}", Simgeler.Takvim, _isGunu.DemoTarihiMi),
                new SeritBolumu("Geride kalan", $"{geride} gün", geride > 0 ? "Kapatılmayı bekliyor" : "Takvim güncel", Simgeler.Gecmis, geride > 0),
                new SeritBolumu("Açık kasa", $"{acikKasa}", acikKasa > 0 ? "Önce kapatılmalı" : "Hepsi kapalı", Simgeler.Kasa, acikKasa > 0),
                new SeritBolumu("Bekleyen onay", $"{_bekleyenOnay:n0}", "Gün kapanınca süresi dolar", Simgeler.Onay, _bekleyenOnay > 0),
                new SeritBolumu("Vadesi gelen", $"{_vadesiGelen:n0}", "Faizi işlenecek hesap", Simgeler.Banka));

            gridVadeli.DataSource = vadeliler;
            gridGunler.DataSource = _gunSonu.KapananGunler();
            btnKapat.Text = geride > 0 ? $"Bugüne kadar kapat ({geride} gün)" : "Günü kapat";
            DugmeleriAyarla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Gün sonu bilgileri yüklenemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private VadeliHesapSatiri? SeciliHesap => gvVadeli.GetFocusedRow() as VadeliHesapSatiri;

    private void DugmeleriAyarla() => btnIncele.Enabled = SeciliHesap is { IncelemeGerekli: true };

    private void gvVadeli_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) => DugmeleriAyarla();

    private void btnKapat_Click(object? sender, EventArgs e)
    {
        int geride = _isGunu.GeridekiGun;
        var bugun = _isGunu.Bugun;
        string soru = geride > 0
            ? $"{bugun:dd.MM.yyyy} ile {bugun.AddDays(geride - 1):dd.MM.yyyy} arasındaki {geride} gün sırayla kapatılacak."
            : $"{bugun:dd.MM.yyyy} günü kapatılacak ve {bugun.AddDays(1):dd.MM.yyyy} açılacak. " +
              "Bu tarih gerçek takvimden ileride olacağı için \"demo tarihi\" olarak gösterilir.";
        var cevap = XtraMessageBox.Show(this,
            $"{soru}\n\n• {_vadesiGelen} hesabın vadesi işlenecek.\n• Vadesi gelen kredi taksitleri hesaplardan çekilecek.\n• Bekleyen {_bekleyenOnay} onay talebinin süresi dolacak.\n\n" +
            "Kapatılan gün yeniden açılamaz. Devam edilsin mi?",
            "Gün sonu", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var sonuclar = geride > 0 ? _gunSonu.BuguneKadar(_personel) : [_gunSonu.Calistir(_personel)];
            Cursor = Cursors.Default;
            string ozet = string.Join("\n", sonuclar.TakeLast(7).Select(s => $"{s.KapananGun:dd.MM.yyyy}: {s.Ozet}"));
            XtraMessageBox.Show(this, $"{sonuclar.Count} gün kapatıldı. Açık iş günü: {_isGunu.Bugun:dd.MM.yyyy}\n\n{ozet}",
                "Gün sonu tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception hata)
        {
            Cursor = Cursors.Default;
            XtraMessageBox.Show(this, $"{hata.Message}\n\n{_isGunu.Bugun:dd.MM.yyyy} günü açık kaldı; o güne ait hiçbir hesap değişmedi.",
                "Gün sonu tamamlanamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Yenile();
        _durumDegisti();
    }

    private void btnIncele_Click(object? sender, EventArgs e)
    {
        if (SeciliHesap is not { IncelemeGerekli: true } h)
            return;
        var cevap = XtraMessageBox.Show(this,
            $"{h.Iban}\n{h.Musteri}\n\nBu hesaba açıldıktan sonra para eklenmiş. İlk yatırılan: {h.Anapara:n2} TL, bakiye: {h.Bakiye:n2} TL.\n\n" +
            $"Onaylarsanız bu dönemin faizi yalnızca ilk yatırılan {h.Anapara:n2} TL üzerinden ödenir. Onaylıyor musunuz?",
            "Vadeli hesap incelemesi", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;
        try
        {
            _gunSonu.IncelemeyiKapat(h.Id, _personel);
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "İnceleme kapatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Yenile();
    }
}
