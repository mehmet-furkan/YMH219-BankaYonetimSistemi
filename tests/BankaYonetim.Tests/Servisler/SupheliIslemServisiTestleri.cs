using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class SupheliIslemServisiTestleri : ServisTestTabani
{
    private readonly SupheliIslemServisi _servis;
    private readonly int _orta, _enRiskli, _olagan;

    public SupheliIslemServisiTestleri()
    {
        _servis = new SupheliIslemServisi(Baglam);
        int musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        var hesap = new HesapServisi(Baglam, Saat).VadesizAc(musteri, Gise);
        var islemler = new IslemServisi(Baglam, Saat);

        _orta = Puanli(75);
        _enRiskli = Puanli(98);
        _olagan = Puanli(69); // eşiğin hemen altı

        int Puanli(int puan)
        {
            var i = islemler.ParaYatir(hesap.Iban, 100m, "", Gise);
            i.RiskPuani = puan;
            Baglam.SaveChanges();
            return i.Id;
        }
    }

    [Fact]
    public void Bekleyenler_EsikVeUstu_EnRiskliOnce()
    {
        Assert.Equal([_enRiskli, _orta], _servis.Listele(IncelemeSuzgeci.Bekleyen).Select(s => s.Id));
    }

    [Fact]
    public void Isaretlenen_BekleyenlerdenCikar_KendiListesineGirer()
    {
        _servis.Isaretle([_orta], IncelemeDurumu.Temiz);
        _servis.Isaretle([_enRiskli], IncelemeDurumu.Supheli);

        Assert.Empty(_servis.Listele(IncelemeSuzgeci.Bekleyen));
        Assert.Equal(_orta, Assert.Single(_servis.Listele(IncelemeSuzgeci.Temiz)).Id);
        Assert.Equal(_enRiskli, Assert.Single(_servis.Listele(IncelemeSuzgeci.SupheliOnayli)).Id);
        Assert.Equal(2, _servis.Listele(IncelemeSuzgeci.Tumu).Count);
        Assert.Equal(0, new PanelServisi(Baglam, Saat).Ozet().BekleyenSupheli);

        using var taze = Vt.YeniBaglam();
        Assert.Equal(IncelemeDurumu.Temiz, taze.Islemler.Find(_orta)!.IncelemeDurumu);
    }

    [Fact]
    public void IslemGecmisi_YalnizcaTemizOlmayanSupheliyiKirmiziGosterir()
    {
        _servis.Isaretle([_orta], IncelemeDurumu.Temiz);
        var satirlar = new IslemServisi(Baglam, Saat).Listele(new IslemSuzgeci()).ToDictionary(s => s.Id, s => s.Supheli);
        Assert.False(satirlar[_orta]);
        Assert.True(satirlar[_enRiskli]);
        Assert.False(satirlar[_olagan]);
    }

    [Fact]
    public void Panel_BekleyenSupheliSayisiniVerir() =>
        Assert.Equal(2, new PanelServisi(Baglam, Saat).Ozet().BekleyenSupheli);

    [Fact]
    public void OlmayanIslem_Reddedilir() =>
        Assert.Throws<GecersizGirdiException>(() => _servis.Isaretle([999_999], IncelemeDurumu.Temiz));
}
