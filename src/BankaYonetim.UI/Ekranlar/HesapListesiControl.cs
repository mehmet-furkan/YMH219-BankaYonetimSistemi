using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Hesaplar ekranı: bütün müşterilerin hesapları tek tabloda. IBAN, müşteri no ya da adla aranır,
/// hesap türüne göre süzülür. Alttaki düğmelerle yeni hesap açılır ya da bakiyesi sıfır olan hesap kapatılır.
/// Veriyi iş katmanındaki IHesapServisi üzerinden alır.
/// </summary>
public partial class HesapListesiControl : XtraUserControl
{
    private readonly IHesapServisi _hesaplar;
    private readonly IMusteriServisi _musteriler;
    private readonly Personel _personel;

    public HesapListesiControl(IHesapServisi hesaplar, IMusteriServisi musteriler, Personel personel)
    {
        InitializeComponent();
        _hesaplar = hesaplar;
        _musteriler = musteriler;
        _personel = personel;
        Yenile();
    }

    /// <summary>Seçili süzgeçlere göre listeyi yeniden yükler; verilirse o hesabı seçer.</summary>
    public void Yenile(int? secilecekId = null)
    {
        try
        {
            var satirlar = _hesaplar.Listele(txtAra.Text, (HesapTuruSecimi)rgTur.EditValue, chkKapalilar.Checked);
            grid.DataSource = satirlar;
            lblOzet.Text = $"{satirlar.Count} hesap, {satirlar.Count(s => s.Aktif)} aktif";

            if (secilecekId is int id)
            {
                int satir = gvHesaplar.LocateByValue(nameof(HesapListesiSatiri.Id), id);
                if (satir != GridControl.InvalidRowHandle)
                    gvHesaplar.FocusedRowHandle = satir;
            }
            DugmeleriAyarla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Hesap listesi yüklenemedi:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public HesapListesiSatiri? SeciliHesap => gvHesaplar.GetFocusedRow() as HesapListesiSatiri;

    private void Suzgec_Degisti(object? sender, EventArgs e) => Yenile();

    private void gvHesaplar_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e) => DugmeleriAyarla();

    /// <summary>Yalnızca aktif hesap kapatılabilir; bakiye kuralını iş katmanı denetler.</summary>
    private void DugmeleriAyarla() => (btnKapat.Enabled, btnTalimat.Enabled) = (SeciliHesap is { Aktif: true }, SeciliHesap is { TalimatDegisebilir: true });

    /// <summary>Yeni hesap penceresinde, listede seçili hesabın sahibi hazır seçili gelir.</summary>
    private void btnYeni_Click(object? sender, EventArgs e)
    {
        using var form = new HesapAcFormu(_hesaplar, _musteriler, _personel, SeciliHesap?.MusteriId);
        if (form.ShowDialog(this) == DialogResult.OK && form.AcilanHesap is { } hesap)
        {
            Yenile(hesap.Id);
            XtraMessageBox.Show(this, HesapAcFormu.Ozet(hesap), "Yeni hesap",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>Vadeli hesabın vade sonu talimatını diğer seçeneğe çevirir.</summary>
    private void btnTalimat_Click(object? sender, EventArgs e)
    {
        if (SeciliHesap is not { TalimatDegisebilir: true } secili)
            return;
        var yeni = secili.Talimat == HesapServisi.TalimatAdi(VadeTalimati.Yenile) ? VadeTalimati.VadesizeAktar : VadeTalimati.Yenile;
        var cevap = XtraMessageBox.Show(this,
            $"{secili.Iban}\n{secili.MusteriNo} - {secili.MusteriAdi}\n\nVade sonu talimatı \"{secili.Talimat}\" yerine " +
            $"\"{HesapServisi.TalimatAdi(yeni)}\" olsun mu?",
            "Vade talimatı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;
        try
        {
            _hesaplar.TalimatDegistir(secili.Id, yeni);
            Yenile(secili.Id);
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Talimat değiştirilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnKapat_Click(object? sender, EventArgs e)
    {
        if (SeciliHesap is not { Aktif: true } secili)
            return;
        var cevap = XtraMessageBox.Show(this,
            $"{secili.Iban}\n{secili.MusteriNo} - {secili.MusteriAdi}\n\nBu hesap kapatılsın mı? " +
            "Kapalı hesaba para yatırılamaz ve hesaptan para çekilemez; işlem geçmişi saklanır.",
            "Hesabı kapat", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            _hesaplar.Kapat(secili.Id);
            Yenile(secili.Id);
        }
        catch (BankaException hata)
        {
            // Örneğin bakiyesi sıfır olmayan hesap kapatılamaz.
            XtraMessageBox.Show(this, hata.Message, "Hesap kapatılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Kapalı hesaplar gri görünür.</summary>
    private void gvHesaplar_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (sender is GridView gv && gv.GetRow(e.RowHandle) is HesapListesiSatiri { Aktif: false })
            e.Appearance.ForeColor = Tema.Renkler.SonukMetin;
    }
}
