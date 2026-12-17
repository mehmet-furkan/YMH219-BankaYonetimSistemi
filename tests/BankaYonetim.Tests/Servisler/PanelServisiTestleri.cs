using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;

namespace BankaYonetim.Tests.Servisler;

/// <summary>Panel ekranının özet kartları, günlük akış grafiği ve şube pastası testleri.</summary>
public class PanelServisiTestleri : ServisTestTabani
{
    private readonly HesapServisi _hesaplar;
    private readonly IslemServisi _islemler;
    private readonly MusteriServisi _musteriler;
    private readonly PanelServisi _panel;

    public PanelServisiTestleri()
    {
        _hesaplar = new HesapServisi(Baglam, Saat);
        _islemler = new IslemServisi(Baglam, Saat);
        _musteriler = new MusteriServisi(Baglam, Saat);
        _panel = new PanelServisi(Baglam, Saat);
    }

    [Fact]
    public void Ozet_DovizHesabiTlMevduataEklenmez_IslemSayilariDogru()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        var tl = _hesaplar.VadesizAc(m.Id, Gise, 1_000m);          // 1 işlem (ilk yatırma)
        _hesaplar.DovizAc(m.Id, Gise, ParaBirimi.USD, 500m);        // 1 işlem
        Simdi = Simdi.AddDays(1);
        _islemler.ParaYatir(tl.Iban, 250m, "", Gise);               // bugünkü tek işlem

        var ozet = _panel.Ozet();

        Assert.Equal(1, ozet.AktifMusteri);
        Assert.Equal(2, ozet.AktifHesap);
        Assert.Equal(1_250m, ozet.TlMevduat);
        Assert.Equal(3, ozet.Son30GunIslem);
        Assert.Equal(1, ozet.BugunkuIslem);
    }

    [Fact]
    public void GunlukAkislar_HerGunVar_GirisCikisAyriToplanir_DovizHaric()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        var a = _hesaplar.VadesizAc(m.Id, Gise, 1_000m);
        var b = _hesaplar.VadesizAc(m.Id, Gise);
        var usd = _hesaplar.DovizAc(m.Id, Gise, ParaBirimi.USD);
        Simdi = Simdi.AddDays(2);
        _islemler.ParaCek(a.Iban, 100m, "", Gise);
        _islemler.Havale(a.Iban, b.Iban, 300m, "", Gise);
        _islemler.ParaYatir(usd.Iban, 999m, "", Gise);

        var akislar = _panel.GunlukAkislar(30);

        Assert.Equal(30, akislar.Count);
        Assert.Equal(Simdi.Date, akislar[^1].Gun);
        var bugun = akislar[^1];
        Assert.Equal(300m, bugun.Giris);        // gelen havale (USD yatırma sayılmaz)
        Assert.Equal(400m, bugun.Cikis);        // çekme + giden havale
        Assert.Equal(1_000m, akislar[^3].Giris); // iki gün önceki ilk yatırma
        Assert.Equal(0m, akislar[^2].Giris);    // işlem olmayan gün
    }

    [Fact]
    public void SubeMevduatlari_SubeyeGoreToplar_IslemsizSubeSifir()
    {
        var bos = new Sube { Ad = "Kadıköy", Il = "İstanbul" };
        Baglam.Subeler.Add(bos);
        Baglam.SaveChanges();
        var m = _musteriler.Ekle(YeniBireysel(1));
        _hesaplar.VadesizAc(m.Id, Gise, 700m);
        _hesaplar.VadesizAc(m.Id, Gise, 300m);

        var dilimler = _panel.SubeMevduatlari();

        Assert.Equal(2, dilimler.Count);
        Assert.Equal(("Merkez", 1_000m), (dilimler[0].Sube, dilimler[0].TlMevduat));
        Assert.Equal(0m, dilimler[1].TlMevduat);
    }
}
