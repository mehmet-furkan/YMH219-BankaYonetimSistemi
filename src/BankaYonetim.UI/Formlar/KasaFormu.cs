using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

/// <summary>
/// Kasa açma ve kapatma penceresi. Açarken kasadaki para, kapatırken sayılan para yazılır;
/// kapatırken olması gereken tutar ve fark anında görünür.
/// </summary>
public partial class KasaFormu : XtraForm
{
    private readonly KasaServisi _servis;
    private readonly Personel _personel;
    private readonly KasaOturumu? _kapatilan;

    /// <param name="kapatilan">null ise yeni kasa açılır, verilirse o kasa sayılıp kapatılır.</param>
    public KasaFormu(KasaServisi servis, Personel personel, KasaOturumu? kapatilan)
    {
        InitializeComponent();
        _servis = servis;
        _personel = personel;
        _kapatilan = kapatilan;

        bool kapatma = kapatilan is not null;
        Text = kapatma ? $"Kasayı say ve kapat - {kapatilan!.Personel?.AdSoyad}" : "Kasa aç";
        grpTutarlar.Text = kapatma ? "Kasadan sayılan para" : "Kasaya konan para";
        btnKaydet.Text = kapatma ? "Kasayı kapat" : "Kasayı aç";
        lblAciklama.Visible = txtAciklama.Visible = kapatma;
        if (!kapatma)
        {
            spnTry.Value = 250_000m;
            spnUsd.Value = spnEur.Value = 5_000m;
        }
        FarkiYaz();
    }

    private Dictionary<ParaBirimi, decimal> Tutarlar() => new()
    {
        [ParaBirimi.TRY] = spnTry.Value, [ParaBirimi.USD] = spnUsd.Value, [ParaBirimi.EUR] = spnEur.Value
    };

    private void Tutar_Degisti(object? sender, EventArgs e) => FarkiYaz();

    private void FarkiYaz()
    {
        if (_kapatilan is null)
        {
            lblFark.Text = "Bu tutarlar kasanın gün başındaki parasıdır.";
            return;
        }
        var sayilan = Tutarlar();
        var satirlar = _kapatilan.Bakiyeler.OrderBy(b => b.ParaBirimi).Select(b =>
        {
            decimal fark = sayilan[b.ParaBirimi] - b.Beklenen;
            string sonuc = fark == 0 ? "tamam" : fark > 0 ? $"{fark:n2} fazla" : $"{-fark:n2} eksik";
            return $"{b.ParaBirimi}: olması gereken {b.Beklenen:n2}, {sonuc}";
        });
        lblFark.Text = string.Join("\n", satirlar);
        bool farkVar = _kapatilan.Bakiyeler.Any(b => sayilan[b.ParaBirimi] != b.Beklenen);
        lblFark.Appearance.ForeColor = farkVar ? Tema.Renkler.Negatif : Tema.Renkler.Pozitif;
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_kapatilan is null)
                _servis.Ac(_personel, Tutarlar());
            else
                _servis.Kapat(_kapatilan.Id, Tutarlar(), txtAciklama.Text, _personel);
            DialogResult = DialogResult.OK;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, _kapatilan is null ? "Kasa açılamadı" : "Kasa kapatılamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
