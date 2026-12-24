using BankaYonetim.Entities;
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
    public void Vadeli_VadeDolmadan_Cekilemez_FaizIslenince_Cekilir()
    {
        var h = new VadeliHesap { Iban = "TR00V", AcilisTarihi = Bugun, VadeBitis = Bugun.AddDays(32), FaizOrani = 0.40m,
            Talimat = VadeTalimati.VadesizeAktar };
        h.ParaYatir(5000m);
        Assert.Throws<VadeDolmadiException>(() => h.ParaCek(100m, Bugun.AddDays(10)));
        Assert.Throws<VadeIslenmediException>(() => h.ParaCek(100m, Bugun.AddDays(32)));

        var faiz = h.VadeyiIsle(Bugun.AddDays(32)); // 5000 × 0,40 × 32 / 365 = 175,34; stopaj %17,5 = 30,68
        Assert.Equal((175.34m, 30.68m), (faiz.Brut, faiz.Stopaj));
        h.ParaCek(100m, Bugun.AddDays(32));
        Assert.Equal(5044.66m, h.Bakiye);
        Assert.Throws<BankaException>(() => h.VadeyiIsle(Bugun.AddDays(33))); // ikinci kez faiz yok
    }

    [Fact]
    public void Vadeli_DonemOrtasindaParaEklenemez()
    {
        var h = new VadeliHesap { AcilisTarihi = Bugun, VadeBitis = Bugun.AddDays(73), FaizOrani = 0.40m };
        h.ParaYatir(10_000m);
        Assert.Throws<BankaException>(() => h.ParaYatir(90_000m));
        Assert.Equal(10_000m, h.Bakiye);
    }

    [Fact]
    public void Vadeli_Yenilenince_YeniDonemYeniAnaparaylaBaslar()
    {
        var h = new VadeliHesap { AcilisTarihi = Bugun, VadeBitis = Bugun.AddDays(73), FaizOrani = 0.40m };
        h.ParaYatir(10_000m);

        // Vade çoktan dolmuş olsa da yalnızca tek dönemin faizi ödenir, yeni dönem bugünden başlar.
        var gun = Bugun.AddDays(300);
        Assert.Equal(660m, h.VadeyiIsle(gun).Net);
        Assert.Equal(10_660m, h.DonemAnaparasi);
        Assert.Equal(gun.AddDays(73), h.VadeBitis);
        Assert.Equal(0m, h.FaizHesapla(gun)); // eski dönem yeniden faiz üretmez
        Assert.Throws<BankaException>(() => h.VadeyiIsle(gun));
        Assert.Throws<VadeDolmadiException>(() => h.ParaCek(1m, gun));
    }

    [Theory]
    [InlineData(6, 0.175)]
    [InlineData(12, 0.15)]
    [InlineData(13, 0.10)]
    public void Stopaj_VadeyeGoreDegisir(int ay, double oran) =>
        Assert.Equal((decimal)oran, BankaOranlari.StopajOrani(Bugun, Bugun.AddMonths(ay)));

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
