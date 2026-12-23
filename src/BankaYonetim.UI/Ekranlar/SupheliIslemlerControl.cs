using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Şüpheli İşlemler ekranı: yapay zekânın 70 ve üstü puan verdiği işlemler, en riskli en üstte.
/// Her satırın altında puanın nedenleri yazar. Personel seçtiği işlemleri "temiz" ya da "şüpheli"
/// olarak işaretler; yönetici bu kararlarla modeli yeniden eğitebilir.
/// </summary>
public partial class SupheliIslemlerControl : XtraUserControl, IYenilenebilir
{
    private readonly ISupheliIslemServisi _servis;
    private readonly RiskServisi _risk;

    public SupheliIslemlerControl(ISupheliIslemServisi servis, RiskServisi risk, Personel personel)
    {
        InitializeComponent();
        _servis = servis;
        _risk = risk;
        btnEgit.Visible = personel.AdminMi; // modeli yalnızca yönetici değiştirebilir
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            var satirlar = _servis.Listele((IncelemeSuzgeci)rgDurum.EditValue);
            grid.DataSource = satirlar;
            lblOzet.Text = $"{satirlar.Count} işlem";
            DugmeleriAyarla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Şüpheli işlemler yüklenemedi:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void rgDurum_EditValueChanged(object? sender, EventArgs e) => Yenile();

    private void gvSupheli_SelectionChanged(object? sender, DevExpress.Data.SelectionChangedEventArgs e) => DugmeleriAyarla();

    private List<SupheliIslemSatiri> Secililer() =>
        gvSupheli.GetSelectedRows().Select(h => gvSupheli.GetRow(h)).OfType<SupheliIslemSatiri>().ToList();

    /// <summary>Düğme, seçimde durumu gerçekten değişecek en az bir işlem varsa açılır.</summary>
    private void DugmeleriAyarla()
    {
        var secili = Secililer();
        btnTemiz.Enabled = secili.Any(s => s.Durum != IncelemeDurumu.Temiz);
        btnSupheli.Enabled = secili.Any(s => s.Durum != IncelemeDurumu.Supheli);
        btnGeriAl.Enabled = secili.Any(s => s.Durum != IncelemeDurumu.Bekliyor);
    }

    private void btnTemiz_Click(object? sender, EventArgs e) => Isaretle(IncelemeDurumu.Temiz);
    private void btnSupheli_Click(object? sender, EventArgs e) => Isaretle(IncelemeDurumu.Supheli);
    private void btnGeriAl_Click(object? sender, EventArgs e) => Isaretle(IncelemeDurumu.Bekliyor);

    private void Isaretle(IncelemeDurumu durum)
    {
        var idler = Secililer().Select(s => s.Id).ToList();
        if (idler.Count == 0)
            return;
        try
        {
            _servis.Isaretle(idler, durum);
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "İşaretlenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Yenile();
    }

    private void btnEgit_Click(object? sender, EventArgs e)
    {
        var cevap = XtraMessageBox.Show(this,
            "Model, örnek veri ve personelin inceleme kararlarıyla baştan eğitilecek; bütün işlemler yeniden " +
            "puanlanacak. Birkaç saniye sürer. Devam edilsin mi?",
            "Modeli yeniden eğit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        EgitimSonucu sonuc;
        try
        {
            Cursor = Cursors.WaitCursor;
            sonuc = _risk.YenidenEgit();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Model eğitilemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        Yenile();
        XtraMessageBox.Show(this,
            $"Model {sonuc.IslemSayisi:n0} işlemle eğitildi ({sonuc.SupheliSayisi:n0} tanesi şüpheli örnek).\n\n" +
            "Modelin hiç görmediği müşterilerle sınama:\n" +
            $"• Şüpheli işlemlerin %{sonuc.Yakalama * 100:0} kadarı yakalandı.\n" +
            $"• \"Şüpheli\" uyarılarının %{sonuc.Kesinlik * 100:0} kadarı doğruydu.",
            "Model hazır", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Risk puanı uyarı renginde yazılır; 90 ve üstü ayrıca kalındır.</summary>
    private void gvSupheli_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(SupheliIslemSatiri.RiskPuani) ||
            sender is not GridView gv || gv.GetRow(e.RowHandle) is not SupheliIslemSatiri satir)
            return;
        e.Appearance.BackColor = Tema.Renkler.UyariZemin;
        e.Appearance.ForeColor = Tema.Renkler.Negatif;
        e.Appearance.FontStyleDelta = satir.RiskPuani >= 90 ? FontStyle.Bold : FontStyle.Regular;
    }
}
