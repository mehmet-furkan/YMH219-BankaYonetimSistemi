namespace BankaYonetim.Entities.Musteriler;

public class BireyselMusteri : Musteri
{
    public string Ad { get; set; } = "";
    public string Soyad { get; set; } = "";
    public string Tckn { get; set; } = "";
    public DateTime DogumTarihi { get; set; }

    public override string GorunenAd => $"{Ad} {Soyad}";
    public override string KimlikNo => Tckn;
    public override string TurAdi => "Bireysel";
}
