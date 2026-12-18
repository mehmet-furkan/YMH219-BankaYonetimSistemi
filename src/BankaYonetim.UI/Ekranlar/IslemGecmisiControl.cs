using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// İşlem geçmişi ekranı: bütün hesapların işlemleri tarih, tür, tutar aralığı ve metinle süzülür.
/// Tablo para birimine göre gruplanır; her grubun altında net akış (giriş − çıkış) görünür.
/// Girişler yeşil, çıkışlar kırmızı yazılır; yapay zekânın şüpheli bulduğu satırların zemini kırmızıdır.
/// </summary>
public partial class IslemGecmisiControl : XtraUserControl, IYenilenebilir
{
    private const int TumTurler = -1;

    private readonly IIslemServisi _islemler;
    private bool _hazir;

    public IslemGecmisiControl(IIslemServisi islemler)
    {
        InitializeComponent();
        _islemler = islemler;

        cmbTur.Properties.Items.Add(new ImageComboBoxItem("Tümü", TumTurler, -1));
        foreach (var tur in Enum.GetValues<IslemTuru>())
            cmbTur.Properties.Items.Add(new ImageComboBoxItem(IslemServisi.TurAdi(tur), (int)tur, -1));
        cmbTur.EditValue = TumTurler;

        // Varsayılan: son 30 gün.
        deBitis.EditValue = DateTime.Today;
        deBaslangic.EditValue = DateTime.Today.AddDays(-30);
        spnEnAz.EditValue = null;   // boş kutu = sınır yok ("sınırsız" yazar)
        spnEnCok.EditValue = null;

        _hazir = true;
        Yenile();
    }

    private void Suzgec_Degisti(object? sender, EventArgs e) => Yenile();

    public void Yenile()
    {
        if (!_hazir)
            return;
        try
        {
            var suzgec = new IslemSuzgeci
            {
                Baslangic = deBaslangic.EditValue as DateTime?,
                Bitis = deBitis.EditValue as DateTime?,
                Tur = cmbTur.EditValue is int t && t != TumTurler ? (IslemTuru)t : null,
                EnAzTutar = spnEnAz.EditValue is null ? null : spnEnAz.Value,
                EnCokTutar = spnEnCok.EditValue is null ? null : spnEnCok.Value,
                Metin = txtAra.Text
            };
            var satirlar = _islemler.Listele(suzgec);
            grid.DataSource = satirlar;
            gvIslemler.ExpandAllGroups();
            lblOzet.Text = satirlar.Count >= suzgec.EnFazlaSatir
                ? $"En yeni {satirlar.Count} işlem gösteriliyor; daha eskiler için tarih aralığını daraltın."
                : $"{satirlar.Count} işlem";
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "İşlem geçmişi yüklenemedi:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _hazir = false;
        deBaslangic.EditValue = DateTime.Today.AddDays(-30);
        deBitis.EditValue = DateTime.Today;
        cmbTur.EditValue = TumTurler;
        spnEnAz.EditValue = null;
        spnEnCok.EditValue = null;
        txtAra.Text = "";
        _hazir = true;
        Yenile();
    }

    /// <summary>Tutar hücresi girişte yeşil, çıkışta kırmızı.</summary>
    private void gvIslemler_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(IslemSatiri.IsaretliTutar) || sender is not GridView gv)
            return;
        if (gv.GetRow(e.RowHandle) is IslemSatiri satir)
            e.Appearance.ForeColor = satir.Giris ? Color.FromArgb(0, 128, 0) : Color.FromArgb(200, 30, 30);
    }
}
