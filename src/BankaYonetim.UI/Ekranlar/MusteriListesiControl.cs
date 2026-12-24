using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Müşteriler ekranı: üstte arama kutusu, tür seçimi ve pasif süzgeci; altta müşteri tablosu.
/// Bir müşterinin satırındaki "+" açılınca altında o müşterinin hesapları görünür (master-detail).
/// Veriyi doğrudan veritabanından değil, iş katmanındaki IMusteriServisi üzerinden alır.
/// </summary>
public partial class MusteriListesiControl : XtraUserControl
{
    private readonly IMusteriServisi _servis;
    private readonly int _varsayilanSubeId;
    private readonly Action<int, IWin32Window> _ozetAc;

    /// <param name="varsayilanSubeId">Yeni müşteri formunda seçili gelecek şube (giriş yapan personelin şubesi).</param>
    /// <param name="ozetAc">Verilen müşterinin özet penceresini açan metot (ana pencereden gelir).</param>
    public MusteriListesiControl(IMusteriServisi servis, int varsayilanSubeId, Action<int, IWin32Window> ozetAc)
    {
        InitializeComponent();
        _servis = servis;
        _varsayilanSubeId = varsayilanSubeId;
        _ozetAc = ozetAc;
        Yenile();
    }

    /// <summary>Seçili süzgeçlere göre listeyi veritabanından yeniden yükler; verilirse o müşteriyi seçer.</summary>
    public void Yenile(int? secilecekId = null)
    {
        try
        {
            var satirlar = _servis.Listele(
                txtAra.Text,
                (MusteriTuruSecimi)rgTur.EditValue,
                chkPasifler.Checked);
            grid.DataSource = satirlar;
            lblOzet.Text = $"{satirlar.Count} müşteri, {satirlar.Sum(s => s.HesapSayisi)} aktif hesap";

            if (secilecekId is int id)
            {
                int satir = gvMusteriler.LocateByValue(nameof(MusteriSatiri.Id), id);
                if (satir != GridControl.InvalidRowHandle)
                    gvMusteriler.FocusedRowHandle = satir;
            }
            DugmeleriAyarla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Müşteri listesi yüklenemedi:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Seçili satırdaki müşteri; satır yoksa null.</summary>
    public MusteriSatiri? SeciliMusteri => gvMusteriler.GetFocusedRow() as MusteriSatiri;

    private void Suzgec_Degisti(object? sender, EventArgs e) => Yenile();

    /// <summary>Seçime göre düğmeleri açar/kapatır: pasif müşteride "Aktife al", aktifte "Sil" kullanılabilir.</summary>
    private void DugmeleriAyarla()
    {
        var secili = SeciliMusteri;
        btnDuzenle.Enabled = btnOzet.Enabled = secili is not null;
        btnSil.Enabled = secili is { Aktif: true };
        btnAktifeAl.Enabled = secili is { Aktif: false };
    }

    private void gvMusteriler_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e) => DugmeleriAyarla();

    private void btnYeni_Click(object? sender, EventArgs e)
    {
        using var form = new MusteriFormu(_servis, null, _varsayilanSubeId);
        if (form.ShowDialog(this) == DialogResult.OK && form.KaydedilenMusteri is { } yeni)
        {
            Yenile(yeni.Id);
            XtraMessageBox.Show(this, $"{yeni.GorunenAd} kaydedildi. Müşteri no: {yeni.MusteriNo}", "Yeni müşteri",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void btnOzet_Click(object? sender, EventArgs e)
    {
        if (SeciliMusteri is { } secili)
            _ozetAc(secili.Id, this);
    }

    private void btnDuzenle_Click(object? sender, EventArgs e) => SeciliyiDuzenle();

    /// <summary>Satıra çift tıklamak da düzenleme penceresini açar.</summary>
    private void gvMusteriler_DoubleClick(object? sender, EventArgs e)
    {
        if (sender is GridView gv && e is DXMouseEventArgs fare && gv.CalcHitInfo(fare.Location).InRow)
            SeciliyiDuzenle();
    }

    private void SeciliyiDuzenle()
    {
        if (SeciliMusteri is not { } secili)
            return;
        var musteri = _servis.Bul(secili.Id);
        if (musteri is null)
        {
            XtraMessageBox.Show(this, "Müşteri bulunamadı; liste yenileniyor.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Yenile();
            return;
        }

        using var form = new MusteriFormu(_servis, musteri, _varsayilanSubeId);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile(musteri.Id);
    }

    /// <summary>
    /// Hesabı hiç olmayan müşteri silinir; yalnızca kapalı hesapları olan müşteri geçmiş kayıtlar korunsun diye
    /// pasife alınır; aktif hesabı olan müşteri için iş katmanı hata verir ve mesajı gösterilir.
    /// </summary>
    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (SeciliMusteri is not { } secili)
            return;
        var cevap = XtraMessageBox.Show(this,
            $"{secili.MusteriNo} - {secili.AdUnvan} silinsin mi?\n\n" +
            "Hesabı hiç yoksa kayıt silinir; kapalı hesapları varsa geçmiş korunur ve müşteri pasife alınır.",
            "Müşteriyi sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            var sonuc = _servis.Sil(secili.Id);
            Yenile();
            XtraMessageBox.Show(this,
                sonuc == SilmeSonucu.Silindi
                    ? "Müşteri silindi."
                    : "Müşterinin kapalı hesapları olduğu için kayıt silinmedi, pasife alındı. " +
                      "\"Pasif müşterileri de göster\" ile görebilirsiniz.",
                "Müşteriyi sil", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Müşteri silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void btnAktifeAl_Click(object? sender, EventArgs e)
    {
        if (SeciliMusteri is not { Aktif: false } secili)
            return;
        try
        {
            _servis.AktifeAl(secili.Id);
            Yenile(secili.Id);
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Pasif müşteriler gri görünür.</summary>
    private void gvMusteriler_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (sender is GridView gv && gv.GetRow(e.RowHandle) is MusteriSatiri { Aktif: false })
            e.Appearance.ForeColor = Tema.Renkler.SonukMetin;
    }

    /// <summary>Kapalı hesaplar gri görünür.</summary>
    private void gvHesaplar_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (sender is GridView gv && gv.GetRow(e.RowHandle) is HesapSatiri { Durum: "Kapalı" })
            e.Appearance.ForeColor = Tema.Renkler.SonukMetin;
    }
}
