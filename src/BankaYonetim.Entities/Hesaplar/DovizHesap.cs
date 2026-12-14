using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Entities.Hesaplar;

/// <summary>USD ya da EUR tutulan hesap. Faiz işlemez.</summary>
public class DovizHesap : Hesap
{
    public DovizHesap()
    {
        ParaBirimi = ParaBirimi.USD;
    }

    public override string TurAdi => "Döviz";

    public override decimal FaizHesapla(DateTime tarih) => 0m;

    /// <summary>Döviz hesabı TL olamaz.</summary>
    public static void ParaBirimiDogrula(ParaBirimi birim)
    {
        if (birim == ParaBirimi.TRY)
            throw new GecersizGirdiException("Döviz hesabı için USD ya da EUR seçilmelidir.");
    }
}
