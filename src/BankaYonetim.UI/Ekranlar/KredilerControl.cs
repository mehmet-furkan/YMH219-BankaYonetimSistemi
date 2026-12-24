using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Krediler ekranı: başvurular ve verilmiş krediler tek tabloda. Gişe başvuru alır ve taksit tahsil eder;
/// başvuruya yalnızca yönetici karar verir.
/// </summary>
public partial class KredilerControl : XtraUserControl, IYenilenebilir
{
    private readonly KrediServisi _servis;
    private readonly IMusteriServisi _musteriler;
    private readonly IHesapServisi _hesaplar;
    private readonly Personel _personel;
    private readonly Action<int, IWin32Window> _ozetAc;
    private readonly Action _durumDegisti;

    public KredilerControl(KrediServisi servis, IMusteriServisi musteriler, IHesapServisi hesaplar, Personel personel,
        Action<int, IWin32Window> ozetAc, Action durumDegisti)
    {
        InitializeComponent();
        _servis = servis;
        _musteriler = musteriler;
        _hesaplar = hesaplar;
        _personel = personel;
        _ozetAc = ozetAc;
        _durumDegisti = durumDegisti;
        btnOnayla.Visible = btnReddet.Visible = personel.AdminMi;
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            var hepsi = _servis.Listele(KrediSuzgeci.Tumu);
            var aktif = hepsi.Where(k => k.Durum == KrediDurumu.Aktif).ToList();
            int bekleyen = hepsi.Count(k => k.Durum == KrediDurumu.Basvuru), geciken = aktif.Count(k => k.GecikenGun > 0);
            serit.Doldur(
                new SeritBolumu("Bekleyen başvuru", $"{bekleyen:n0}", "Yönetici kararı bekliyor", Simgeler.Onay),
                new SeritBolumu("Aktif kredi", $"{aktif.Count:n0}", $"Aylık taksit {aktif.Sum(k => k.AylikTaksit):c0}", Simgeler.Kredi),
                new SeritBolumu("Kalan anapara", $"{aktif.Sum(k => k.KalanAnapara):c0}", "Müşterilerin borcu", Simgeler.Cuzdan),
                new SeritBolumu("Geciken kredi", $"{geciken:n0}", geciken > 0 ? "Taksiti ödenmedi" : "Gecikme yok", Simgeler.Uyari, geciken > 0));

            gridKrediler.DataSource = (KrediSuzgeci)rgDurum.EditValue switch
            {
                KrediSuzgeci.Basvurular => hepsi.Where(k => k.Durum == KrediDurumu.Basvuru).ToList(),
                KrediSuzgeci.Aktif => aktif,
                KrediSuzgeci.Geciken => aktif.Where(k => k.GecikenGun > 0).ToList(),
                _ => hepsi
            };
            DugmeleriAyarla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Krediler yüklenemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private KrediSatiri? Secili => gvKrediler.GetFocusedRow() as KrediSatiri;

    private void DugmeleriAyarla()
    {
        var s = Secili;
        btnOnayla.Enabled = btnReddet.Enabled = s is { Durum: KrediDurumu.Basvuru };
        btnTaksit.Enabled = s is { Durum: KrediDurumu.Aktif };
        btnPlan.Enabled = btnOzet.Enabled = s is not null;
    }

    private void rgDurum_EditValueChanged(object? sender, EventArgs e) => Yenile();
    private void gvKrediler_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) => DugmeleriAyarla();
    private void gvKrediler_DoubleClick(object? sender, EventArgs e) => PlaniAc();
    private void btnPlan_Click(object? sender, EventArgs e) => PlaniAc();

    private void btnOzet_Click(object? sender, EventArgs e)
    {
        if (Secili is { } s)
            _ozetAc(s.MusteriId, this);
    }

    private void PlaniAc()
    {
        if (Secili is not { } s)
            return;
        using var form = new KrediDetayFormu(_servis.Detay(s.Id));
        form.ShowDialog(this);
    }

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        using var form = new KrediBasvuruFormu(_servis, _musteriler, _hesaplar, _personel);
        if (form.ShowDialog(this) != DialogResult.OK || form.Basvuru is not { } b)
            return;
        Tazele();
        XtraMessageBox.Show(this, $"{b.KrediNo} numaralı başvuru alındı. Puan: {b.Puan}/100\n\nYönetici onaylayınca para müşterinin hesabına geçer.",
            "Kredi başvurusu", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnOnayla_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } s)
            return;
        var detay = _servis.Detay(s.Id);
        var cevap = XtraMessageBox.Show(this,
            $"{s.KrediNo} - {s.Musteri}\n{s.Tutar:n2} TL, {s.VadeAy} ay, aylık %{s.FaizYuzdesi:n2}\nAylık taksit: {s.AylikTaksit:n2} TL\n\n" +
            $"Kredi puanı {s.Puan}/100: {KrediPuanKarti.Oneri(s.Puan)}\n{detay.PuanAyrintisi}\n\n" +
            "Onaylarsanız para hemen müşterinin hesabına geçer. Onaylıyor musunuz?",
            "Kredi onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap == DialogResult.Yes)
            Yap(() => _servis.Onayla(s.Id, _personel), "Kredi onaylanamadı", $"{s.KrediNo} onaylandı, {s.Tutar:n2} TL hesaba geçti.");
    }

    private void btnReddet_Click(object? sender, EventArgs e)
    {
        if (Secili is { } s && XtraInputBox.Show(this, "Ret gerekçesi:", $"{s.KrediNo} başvurusunu reddet", "") is { } gerekce)
            Yap(() => _servis.Reddet(s.Id, gerekce, _personel), "Başvuru reddedilemedi", null);
    }

    private void btnTaksit_Click(object? sender, EventArgs e)
    {
        if (Secili is not { SonrakiVade: DateTime vade } s)
            return;
        string gecikme = s.GecikenGun > 0 ? $"\n{s.GecikenGun} gün geciktiği için gecikme bedeli eklendi." : "";
        var cevap = XtraMessageBox.Show(this,
            $"{s.KrediNo} - {s.Musteri}\nVadesi {vade:dd.MM.yyyy} olan taksit: {s.SonrakiOdeme:n2} TL{gecikme}\n\n" +
            $"Tutar {s.Iban} hesabından çekilecek. Devam edilsin mi?",
            "Taksit tahsilatı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.Yes)
            Yap(() => _servis.TaksitOde(s.Id, s.SonrakiSira, _personel), "Taksit tahsil edilemedi", "Taksit tahsil edildi.");
    }

    private void Yap(Action islem, string hataBasligi, string? basari)
    {
        try
        {
            islem();
            if (basari is not null)
                XtraMessageBox.Show(this, basari, "Krediler", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, hataBasligi, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Tazele();
    }

    private void Tazele()
    {
        Yenile();
        _durumDegisti();
    }

    /// <summary>Geciken ve reddedilen kırmızı, ödenen yeşil, bekleyen mavi yazılır.</summary>
    private void gvKrediler_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(KrediSatiri.DurumAdi) || sender is not GridView gv || gv.GetRow(e.RowHandle) is not KrediSatiri s)
            return;
        e.Appearance.ForeColor = s.Durum == KrediDurumu.Basvuru ? Tema.Renkler.Vurgu
            : s.Durum == KrediDurumu.Reddedildi || s.GecikenGun > 0 ? Tema.Renkler.Negatif : Tema.Renkler.Pozitif;
    }
}
