using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

/// <summary>Şube ekleme / düzenleme penceresi.</summary>
public partial class SubeFormu : XtraForm
{
    private readonly ISubeServisi _servis;
    private readonly int? _duzenlenenId;

    /// <param name="duzenlenen">null ise yeni şube eklenir.</param>
    public SubeFormu(ISubeServisi servis, SubeSatiri? duzenlenen)
    {
        InitializeComponent();
        _servis = servis;
        _duzenlenenId = duzenlenen?.Id;
        Text = duzenlenen is null ? "Yeni Şube" : $"Şube Düzenle - {duzenlenen.Ad}";
        txtAd.Text = duzenlenen?.Ad ?? "";
        txtIl.Text = duzenlenen?.Il ?? "";
        txtAdres.Text = duzenlenen?.Adres ?? "";
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            var bilgi = new SubeBilgisi(txtAd.Text, txtIl.Text, txtAdres.Text);
            if (_duzenlenenId is int id)
                _servis.Guncelle(id, bilgi);
            else
                _servis.Ekle(bilgi);
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Şube kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
