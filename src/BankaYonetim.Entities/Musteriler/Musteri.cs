using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Entities.Musteriler;

/// <summary>Bireysel ve kurumsal müşterilerin ortak atası.</summary>
public abstract class Musteri : VarlikTabani
{
    public string MusteriNo { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";
    public string Adres { get; set; } = "";
    public DateTime KayitTarihi { get; set; } = DateTime.Now;
    public bool Aktif { get; set; } = true;

    public int SubeId { get; set; }
    public Sube? Sube { get; set; }

    public List<Hesap> Hesaplar { get; set; } = new();

    /// <summary>Listelerde gösterilen ad: kişi adı ya da şirket unvanı.</summary>
    public abstract string GorunenAd { get; }

    /// <summary>TCKN ya da vergi numarası.</summary>
    public abstract string KimlikNo { get; }

    public abstract string TurAdi { get; }

    public override string ToString() => $"{MusteriNo} - {GorunenAd}";
}
