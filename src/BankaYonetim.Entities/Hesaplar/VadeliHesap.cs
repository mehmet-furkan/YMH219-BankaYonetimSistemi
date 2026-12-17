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
        return BasitFaiz(Bakiye, FaizOrani, AcilisTarihi, bitis);
    }

    /// <summary>
    /// Basit faiz: anapara × yıllık oran × gün / 365, kuruşa yuvarlanır.
    /// Hesap açılmadan önce "vade sonunda ne kadar faiz alırım?" önizlemesi için de kullanılır.
    /// </summary>
    public static decimal BasitFaiz(decimal anapara, decimal yillikOran, DateTime baslangic, DateTime bitis)
    {
        var gun = Math.Max(0, (bitis.Date - baslangic.Date).Days);
        return decimal.Round(anapara * yillikOran * gun / 365m, 2, MidpointRounding.AwayFromZero);
    }

    protected override BankaException? CekimEngeli(decimal tutar, DateTime tarih) =>
        VadeDolduMu(tarih) ? base.CekimEngeli(tutar, tarih) : new VadeDolmadiException(VadeBitis);
}
