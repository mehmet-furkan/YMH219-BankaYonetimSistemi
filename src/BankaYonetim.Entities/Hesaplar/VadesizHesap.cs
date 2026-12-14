namespace BankaYonetim.Entities.Hesaplar;

/// <summary>Günlük kullanılan hesap. Faiz işlemez, günlük çekim/havale limiti vardır.</summary>
public class VadesizHesap : Hesap
{
    public decimal GunlukLimit { get; set; } = 50_000m;

    public override string TurAdi => "Vadesiz";

    public override decimal FaizHesapla(DateTime tarih) => 0m;
}
