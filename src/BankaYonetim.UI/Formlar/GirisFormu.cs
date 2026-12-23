using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

/// <summary>Personel giriş penceresi. Giriş başarılıysa DialogResult.OK ile kapanır.</summary>
public partial class GirisFormu : XtraForm
{
    private readonly IKimlikServisi _kimlik;

    /// <summary>Giriş yapan personel; giriş başarısızsa null.</summary>
    public Personel? GirisYapan { get; private set; }

    public GirisFormu(IKimlikServisi kimlik)
    {
        InitializeComponent();
        _kimlik = kimlik;
        amblem.SvgImage = Simgeler.Amblem(Tema.Renkler.Metin);
        IconOptions.SvgImage = Simgeler.Amblem(Tema.Menu.Secili);
    }

    private void btnGiris_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) || string.IsNullOrEmpty(txtParola.Text))
        {
            XtraMessageBox.Show(this, "Kullanıcı adı ve parola boş bırakılamaz.", "Giriş",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            GirisYapan = _kimlik.GirisYap(txtKullaniciAdi.Text, txtParola.Text);
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Giriş yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtParola.Text = "";
            txtParola.Focus();
        }
    }
}
