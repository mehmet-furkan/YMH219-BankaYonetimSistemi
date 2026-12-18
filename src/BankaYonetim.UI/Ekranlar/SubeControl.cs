using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>Şubeler ekranı (yalnızca yönetici): ekleme, düzenleme ve boş şubeyi silme.</summary>
public partial class SubeControl : XtraUserControl, IYenilenebilir
{
    private readonly ISubeServisi _servis;

    public SubeControl(ISubeServisi servis)
    {
        InitializeComponent();
        _servis = servis;
        Yenile();
    }

    private SubeSatiri? Secili => gvSubeler.GetFocusedRow() as SubeSatiri;

    public void Yenile()
    {
        grid.DataSource = _servis.Listele();
        DugmeleriAyarla();
    }

    private void gvSubeler_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e) => DugmeleriAyarla();

    private void DugmeleriAyarla() => btnDuzenle.Enabled = btnSil.Enabled = Secili is not null;

    private void btnYeni_Click(object? sender, EventArgs e) => FormuAc(null);

    private void btnDuzenle_Click(object? sender, EventArgs e)
    {
        if (Secili is { } s)
            FormuAc(s);
    }

    private void FormuAc(SubeSatiri? sube)
    {
        using var form = new SubeFormu(_servis, sube);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } s)
            return;
        if (XtraMessageBox.Show(this, $"{s.Ad} silinsin mi? Bu işlem geri alınamaz.", "Şubeyi sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        try
        {
            _servis.Sil(s.Id);
            Yenile();
        }
        catch (BankaException hata)
        {
            // Personeli ya da müşterisi olan şube silinemez.
            XtraMessageBox.Show(this, hata.Message, "Şube silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
