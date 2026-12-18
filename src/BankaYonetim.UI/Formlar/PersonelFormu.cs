using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BankaYonetim.UI.Formlar;

/// <summary>Personel ekleme / düzenleme penceresi. Düzenlemede parola boş bırakılırsa değişmez.</summary>
public partial class PersonelFormu : XtraForm
{
    private readonly IPersonelServisi _servis;
    private readonly int? _duzenlenenId;

    /// <param name="duzenlenen">null ise yeni personel eklenir.</param>
    public PersonelFormu(IPersonelServisi servis, ISubeServisi subeler, Personel? duzenlenen)
    {
        InitializeComponent();
        _servis = servis;
        _duzenlenenId = duzenlenen?.Id;

        cmbRol.Properties.Items.Add(new ImageComboBoxItem("Gişe", RolTipi.Gise, -1));
        cmbRol.Properties.Items.Add(new ImageComboBoxItem("Yönetici", RolTipi.Admin, -1));
        lueSube.Properties.DataSource = subeler.Listele();

        Text = duzenlenen is null ? "Yeni Personel" : $"Personel Düzenle - {duzenlenen.AdSoyad}";
        cmbRol.EditValue = duzenlenen?.Rol ?? RolTipi.Gise;
        txtParola.Properties.NullValuePrompt = duzenlenen is null ? "en az 6 karakter" : "değiştirmek istemiyorsanız boş bırakın";
        if (duzenlenen is not null)
        {
            txtAdSoyad.Text = duzenlenen.AdSoyad;
            txtKullaniciAdi.Text = duzenlenen.KullaniciAdi;
            lueSube.EditValue = duzenlenen.SubeId;
        }
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (txtParola.Text != txtParolaTekrar.Text)
                throw new GecersizGirdiException("İki parola birbirinin aynısı değil.");

            var bilgi = new PersonelBilgisi(txtAdSoyad.Text, txtKullaniciAdi.Text, (RolTipi)cmbRol.EditValue,
                lueSube.EditValue as int? ?? 0);
            if (_duzenlenenId is int id)
                _servis.Guncelle(id, bilgi, txtParola.Text);
            else
                _servis.Ekle(bilgi, txtParola.Text);
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Personel kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
