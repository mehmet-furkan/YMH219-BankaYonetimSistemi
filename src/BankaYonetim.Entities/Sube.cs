namespace BankaYonetim.Entities;

public class Sube : VarlikTabani
{
    public string Ad { get; set; } = "";
    public string Il { get; set; } = "";
    public string Adres { get; set; } = "";

    public List<Personel> Personeller { get; set; } = new();
    public List<Musteriler.Musteri> Musteriler { get; set; } = new();

    public override string ToString() => $"{Ad} ({Il})";
}
