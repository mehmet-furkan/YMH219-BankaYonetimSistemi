using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Tests.Varliklar;

public class HesapTestleri
{
    private static readonly DateTime Bugun = new(2026, 12, 14);

    private static VadesizHesap BakiyeliVadesiz(decimal bakiye)
    {
        var h = new VadesizHesap { Iban = "TR00TEST" };
        if (bakiye > 0) h.ParaYatir(bakiye);
        return h;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void ParaYatir_SifirVeyaNegatif_Reddeder(decimal tutar)
    {
        var h = BakiyeliVadesiz(0);
        Assert.Throws<GecersizGirdiException>(() => h.ParaYatir(tutar));
        Assert.Equal(0m, h.Bakiye);
    }

    [Fact]
    public void ParaYatir_UcOndalik_Reddeder()
    {
        var h = BakiyeliVadesiz(0);
        Assert.Throws<GecersizGirdiException>(() => h.ParaYatir(10.555m));
    }

    [Fact]
    public void ParaYatirVeCek_BakiyeyiDogruGunceller()
    {
        var h = BakiyeliVadesiz(1000m);
        h.ParaCek(250.50m, Bugun);
        Assert.Equal(749.50m, h.Bakiye);
    }

    [Fact]
    public void ParaCek_YetersizBakiye_ReddederVeBakiyeDegismez()
    {
        var h = BakiyeliVadesiz(100m);
        var hata = Assert.Throws<YetersizBakiyeException>(() => h.ParaCek(100.01m, Bugun));
        Assert.Equal(100m, hata.Bakiye);
        Assert.Equal(100m, h.Bakiye);
        Assert.False(h.CekilebilirMi(100.01m, Bugun));
    }

    [Fact]
    public void KapaliHesap_YatirmaVeCekme_Reddeder()
    {
        var h = BakiyeliVadesiz(0);
        h.Kapat(Bugun);
        Assert.Throws<HesapKapaliException>(() => h.ParaYatir(10m));
        Assert.Throws<HesapKapaliException>(() => h.ParaCek(10m, Bugun));
        Assert.Equal(Bugun, h.KapanisTarihi);
    }

    [Fact]
    public void Kapat_BakiyeVarken_Reddeder()
    {
        var h = BakiyeliVadesiz(5m);
        Assert.Throws<GecersizGirdiException>(() => h.Kapat(Bugun));
        Assert.True(h.AktifMi);
    }

    [Fact]
    public void Vadeli_VadeDolmadan_Cekilemez_DolunccaCekilir()
    {
        var h = new VadeliHesap { Iban = "TR00V", AcilisTarihi = Bugun, VadeBitis = Bugun.AddDays(32), FaizOrani = 0.40m };
        h.ParaYatir(5000m);
        Assert.Throws<VadeDolmadiException>(() => h.ParaCek(100m, Bugun.AddDays(10)));
        h.ParaCek(100m, Bugun.AddDays(32));
        Assert.Equal(4900m, h.Bakiye);
    }

    [Fact]
    public void Vadeli_FaizHesabi_VadeyeKadarIsler()
    {
        var h = new VadeliHesap { AcilisTarihi = Bugun, VadeBitis = Bugun.AddDays(73), FaizOrani = 0.40m };
        h.ParaYatir(10_000m);
        Assert.Equal(800.00m, h.FaizHesapla(Bugun.AddDays(73)));
        // Vade geçtikten sonra faiz artmaya devam etmez
        Assert.Equal(800.00m, h.FaizHesapla(Bugun.AddDays(200)));
    }

    [Fact]
    public void Vadesiz_VeDoviz_FaizIslemez()
    {
        Assert.Equal(0m, BakiyeliVadesiz(1000m).FaizHesapla(Bugun.AddYears(1)));
        var d = new DovizHesap();
        d.ParaYatir(1000m);
        Assert.Equal(0m, d.FaizHesapla(Bugun.AddYears(1)));
    }

    [Fact]
    public void Doviz_TlOlamaz()
    {
        Assert.Throws<GecersizGirdiException>(() => DovizHesap.ParaBirimiDogrula(Entities.ParaBirimi.TRY));
    }
}
