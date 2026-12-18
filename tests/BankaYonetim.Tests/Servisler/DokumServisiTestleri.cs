using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class DokumServisiTestleri : ServisTestTabani
{
    private readonly DokumServisi _servis;
    private readonly int _hesapId, _digerId;
    private readonly DateTime _ilkGun;

    public DokumServisiTestleri()
    {
        _servis = new DokumServisi(Baglam);
        _ilkGun = Simdi.Date;
        int musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        var hesaplar = new HesapServisi(Baglam, Saat);
        var islemler = new IslemServisi(Baglam, Saat);
        var a = hesaplar.VadesizAc(musteri, Gise, 1_000m);          // 1. gün: +1.000
        var b = hesaplar.VadesizAc(musteri, Gise);
        (_hesapId, _digerId) = (a.Id, b.Id);
        Simdi = _ilkGun.AddDays(1).AddHours(23).AddMinutes(59);     // 2. gün, gece yarısına bir dakika kala
        islemler.ParaCek(a.Iban, 300m, "ATM", Gise);
        Simdi = _ilkGun.AddDays(2).AddHours(10);                    // 3. gün
        islemler.Havale(a.Iban, b.Iban, 200m, "Kira", Gise);
    }

    [Fact]
    public void TumDonem_BakiyeSatirSatirYurur()
    {
        var d = _servis.Olustur(_hesapId, _ilkGun, _ilkGun.AddDays(2));

        Assert.Equal(0m, d.DonemBasiBakiye);
        Assert.Equal([1_000m, 700m, 500m], d.Satirlar.Select(s => s.Bakiye));
        Assert.Equal((1_000m, 500m, 500m), (d.ToplamGiris, d.ToplamCikis, d.DonemSonuBakiye));
        Assert.Equal(Baglam.Hesaplar.Find(_hesapId)!.Bakiye, d.DonemSonuBakiye);
        Assert.Equal((null, 200m), (d.Satirlar[2].Giris, d.Satirlar[2].Cikis));
        Assert.StartsWith("Kira - TR", d.Satirlar[2].Aciklama);
    }

    [Fact]
    public void AraDonem_OncekiIslemlerDonemBasinaGirer_BitisGunuDahildir()
    {
        var d = _servis.Olustur(_hesapId, _ilkGun.AddDays(1), _ilkGun.AddDays(1));
        Assert.Equal(1_000m, d.DonemBasiBakiye);
        Assert.Equal(700m, Assert.Single(d.Satirlar).Bakiye);
        Assert.Equal(700m, d.DonemSonuBakiye);
    }

    [Fact]
    public void IslemsizDonem_BakiyeyiKorur()
    {
        var d = _servis.Olustur(_hesapId, _ilkGun.AddDays(10), _ilkGun.AddDays(20));
        Assert.Empty(d.Satirlar);
        Assert.Equal((500m, 500m), (d.DonemBasiBakiye, d.DonemSonuBakiye));
    }

    [Fact]
    public void YalnizcaSecilenHesabinIslemleriGelir() =>
        Assert.Equal(200m, Assert.Single(_servis.Olustur(_digerId, _ilkGun, _ilkGun.AddDays(5)).Satirlar).Giris);

    [Fact]
    public void TersTarih_VeOlmayanHesap_Reddedilir()
    {
        Assert.Throws<GecersizGirdiException>(() => _servis.Olustur(_hesapId, _ilkGun.AddDays(1), _ilkGun));
        Assert.Throws<GecersizGirdiException>(() => _servis.Olustur(999_999, _ilkGun, _ilkGun));
    }
}
