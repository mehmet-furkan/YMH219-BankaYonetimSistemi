using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Entities.Hesaplar;

/// <summary>Vade sonuna kadar para çekilemeyen, yıllık faiz işleyen hesap.</summary>
public class VadeliHesap : Hesap
{
    public DateTime VadeBitis { get; set; }

    /// <summary>Yıllık faiz oranı. 0,40 = %40.</summary>
    public decimal FaizOrani { get; set; }

    public override string TurAdi => "Vadeli";

    public bool VadeDolduMu(DateTime tarih) => tarih.Date >= VadeBitis.Date;

    public override decimal FaizHesapla(DateTime tarih)
    {
        var bitis = tarih < VadeBitis ? tarih : VadeBitis;
        var gun = Math.Max(0, (bitis.Date - AcilisTarihi.Date).Days);
        return decimal.Round(Bakiye * FaizOrani * gun / 365m, 2, MidpointRounding.AwayFromZero);
    }

    protected override BankaException? CekimEngeli(decimal tutar, DateTime tarih) =>
        VadeDolduMu(tarih) ? base.CekimEngeli(tutar, tarih) : new VadeDolmadiException(VadeBitis);
}
