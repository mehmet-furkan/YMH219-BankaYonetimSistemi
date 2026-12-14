namespace BankaYonetim.Entities.Musteriler;

public class KurumsalMusteri : Musteri
{
    public string Unvan { get; set; } = "";
    public string VergiNo { get; set; } = "";

    public override string GorunenAd => Unvan;
    public override string KimlikNo => VergiNo;
    public override string TurAdi => "Kurumsal";
}
