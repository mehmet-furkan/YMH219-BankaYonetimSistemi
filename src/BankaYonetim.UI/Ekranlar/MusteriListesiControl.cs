using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using DevExpress.XtraEditors;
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

    public MusteriListesiControl(IMusteriServisi servis)
    {
        InitializeComponent();
        _servis = servis;
        Yenile();
    }

    /// <summary>Seçili süzgeçlere göre listeyi veritabanından yeniden yükler.</summary>
    public void Yenile()
    {
        try
        {
            var satirlar = _servis.Listele(
                txtAra.Text,
                (MusteriTuruSecimi)rgTur.EditValue,
                chkPasifler.Checked);
            grid.DataSource = satirlar;
            lblOzet.Text = $"{satirlar.Count} müşteri, {satirlar.Sum(s => s.HesapSayisi)} aktif hesap";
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

    /// <summary>Pasif müşteriler gri görünür.</summary>
    private void gvMusteriler_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (sender is GridView gv && gv.GetRow(e.RowHandle) is MusteriSatiri { Aktif: false })
            e.Appearance.ForeColor = Color.Gray;
    }

    /// <summary>Kapalı hesaplar gri görünür.</summary>
    private void gvHesaplar_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (sender is GridView gv && gv.GetRow(e.RowHandle) is HesapSatiri { Durum: "Kapalı" })
            e.Appearance.ForeColor = Color.Gray;
    }
}
