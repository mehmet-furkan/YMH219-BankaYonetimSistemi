using BankaYonetim.Business.Servisler;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

/// <summary>Müşterinin hesapları, kredileri ve son işlemleri tek pencerede. Salt okunurdur.</summary>
public partial class MusteriOzetiFormu : XtraForm
{
    public MusteriOzetiFormu(MusteriOzeti o)
    {
        InitializeComponent();
        Text = $"{o.MusteriNo} - {o.Ad}";
        lblKimlik.Text = $"{o.Tur} müşteri   •   Kimlik/vergi no {o.MaskeliKimlik}   •   {o.Telefon}   •   {o.Sube}   •   {o.KayitTarihi:dd.MM.yyyy} tarihinden beri";
        serit.Doldur(
            new SeritBolumu("TL varlığı", $"{o.TlVarlik:c0}", o.DovizVarlik, Simgeler.Cuzdan),
            new SeritBolumu("Kredi borcu", $"{o.KrediBorcu:c0}", $"Aylık taksit {o.AylikTaksit:c0}", Simgeler.Kredi),
            new SeritBolumu("Geciken kredi", $"{o.GecikenKredi:n0}", o.GecikenKredi > 0 ? "Taksiti ödenmedi" : "Gecikme yok", Simgeler.Takvim, o.GecikenKredi > 0),
            new SeritBolumu("Şüpheli işlem", $"{o.BekleyenSupheli:n0}", "İnceleme bekliyor", Simgeler.Uyari, o.BekleyenSupheli > 0));
        gridHesaplar.DataSource = o.Hesaplar;
        gridKrediler.DataSource = o.Krediler;
        gridIslemler.DataSource = o.SonIslemler;
        sekmeHesaplar.Text = $"Hesaplar ({o.Hesaplar.Count})";
        sekmeKrediler.Text = $"Krediler ({o.Krediler.Count})";
        Gorunum.TablolariDuzenle(this);
    }
}
