using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;

namespace BankaYonetim.Tests.Servisler;

/// <summary>Hesaplar ekranının kullandığı HesapServisi.Listele ve faiz önizlemesi testleri.</summary>
public class HesapListesiTestleri : ServisTestTabani
{
    private readonly MusteriServisi _musteriler;
    private readonly HesapServisi _hesaplar;

    public HesapListesiTestleri()
    {
        _musteriler = new MusteriServisi(Baglam, Saat);
        _hesaplar = new HesapServisi(Baglam, Saat);
    }

    [Fact]
    public void Listele_TurSuzgeci_YalnizcaSecilenTuruGetirir()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        _hesaplar.VadesizAc(m.Id, Gise, 100m);
        _hesaplar.VadeliAc(m.Id, Gise, Simdi.AddDays(90), 0.40m, 10_000m);
        _hesaplar.DovizAc(m.Id, Gise, ParaBirimi.EUR, 50m);

        Assert.Equal(3, _hesaplar.Listele(null).Count);
        var vadeli = Assert.Single(_hesaplar.Listele(null, HesapTuruSecimi.Vadeli));
        Assert.Equal("Vadeli", vadeli.Tur);
        var doviz = Assert.Single(_hesaplar.Listele(null, HesapTuruSecimi.Doviz));
        Assert.Equal("EUR", doviz.ParaBirimi);
    }

    [Fact]
    public void Listele_TureOzguAlanlarDoluDigerleriBos()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        _hesaplar.VadesizAc(m.Id, Gise, gunlukLimit: 20_000m);
        _hesaplar.VadeliAc(m.Id, Gise, Simdi.AddDays(73), 0.40m, 10_000m);
        Simdi = Simdi.AddDays(73); // vade doldu

        var satirlar = _hesaplar.Listele(null);
        var vadesiz = satirlar.Single(s => s.Tur == "Vadesiz");
        var vadeli = satirlar.Single(s => s.Tur == "Vadeli");

        Assert.Equal(20_000m, vadesiz.GunlukLimit);
        Assert.Null(vadesiz.VadeBitis);
        Assert.Null(vadeli.GunlukLimit);
        Assert.Equal(40m, vadeli.FaizYuzdesi);
        // 10.000 × 0,40 × 73 / 365 = 800,00
        Assert.Equal(800m, vadeli.IslemisFaiz);
    }

    [Fact]
    public void Listele_IbanBosluklaYazilsaDaBulunur_MusteriAdiylaDaBulunur()
    {
        var m1 = _musteriler.Ekle(YeniBireysel(1));
        var m2 = _musteriler.Ekle(YeniBireysel(2));
        var hesap = _hesaplar.VadesizAc(m1.Id, Gise);
        _hesaplar.VadesizAc(m2.Id, Gise);

        // Ekranda IBAN "TRxx xxxx ..." diye görünür; personel öyle kopyalayıp aratabilir.
        string sonOnHane = hesap.Iban[^10..];
        string bosluklu = sonOnHane[..5] + " " + sonOnHane[5..];
        var bulunan = Assert.Single(_hesaplar.Listele(bosluklu));
        Assert.Equal(hesap.Id, bulunan.Id);

        // "KİŞİ2" büyük İ ile yazılsa da Türkçe kurallarla "Kişi2" ile eşleşmeli.
        var ikinci = Assert.Single(_hesaplar.Listele("KİŞİ2"));
        Assert.Equal(m2.MusteriNo, ikinci.MusteriNo);
    }

    [Fact]
    public void Listele_KapaliHesap_IstenmedikceGelmez()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        _hesaplar.VadesizAc(m.Id, Gise, 100m);
        var bos = _hesaplar.VadesizAc(m.Id, Gise);
        _hesaplar.Kapat(bos.Id);

        Assert.Single(_hesaplar.Listele(null));
        var hepsi = _hesaplar.Listele(null, kapalilariDeGetir: true);
        Assert.Equal(2, hepsi.Count);
        Assert.Equal("Kapalı", hepsi.Single(s => s.Id == bos.Id).Durum);
    }

    [Fact]
    public void VadeSonuFaizi_BugundenVadeyeKadarHesaplar()
    {
        // 10.000 × 0,40 × 73 / 365 = 800,00
        var faiz = _hesaplar.VadeSonuFaizi(10_000m, 0.40m, Simdi.AddDays(73));
        Assert.Equal((800m, 140m, 660m), (faiz.Brut, faiz.Stopaj, faiz.Net));
        // Tutar ya da oran girilmemişse önizleme 0 gösterir, hata vermez.
        Assert.Equal(0m, _hesaplar.VadeSonuFaizi(0m, 0.40m, Simdi.AddDays(73)).Brut);
        Assert.Equal(0m, _hesaplar.VadeSonuFaizi(10_000m, 0m, Simdi.AddDays(73)).Brut);
    }
}
