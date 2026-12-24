using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Tests.Servisler;

public class IslemServisiTestleri : ServisTestTabani
{
    private readonly HesapServisi _hesaplar;
    private readonly IslemServisi _islemler;
    private readonly int _musteriId;

    public IslemServisiTestleri()
    {
        _hesaplar = new HesapServisi(Baglam, Saat);
        _islemler = new IslemServisi(Baglam, Saat);
        _musteriId = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
    }

    /// <summary>Veritabanından taze okunan bakiye (bellekteki nesneye güvenmeden).</summary>
    private decimal DbBakiye(int hesapId)
    {
        using var b = Vt.YeniBaglam();
        return b.Hesaplar.Find(hesapId)!.Bakiye;
    }

    private int DbIslemSayisi()
    {
        using var b = Vt.YeniBaglam();
        return b.Islemler.Count();
    }

    [Fact]
    public void Havale_Basarili_IkiBakiyeVeIkiIslemKaydi()
    {
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 1_000m);
        var b = _hesaplar.VadesizAc(_musteriId, Gise, 200m);
        int once = DbIslemSayisi();

        var (giden, gelen) = _islemler.Havale(a.Iban, b.Iban, 300m, "Kira", Gise);

        Assert.Equal(700m, DbBakiye(a.Id));
        Assert.Equal(500m, DbBakiye(b.Id));
        Assert.Equal(once + 2, DbIslemSayisi());
        Assert.Equal(IslemTuru.GidenHavale, giden.Tur);
        Assert.Equal(IslemTuru.GelenHavale, gelen.Tur);
        Assert.Equal(b.Id, giden.KarsiHesapId);
        Assert.Equal(a.Id, gelen.KarsiHesapId);
    }

    [Fact]
    public void Havale_YetersizBakiye_IkiBakiyeDeDegismez()
    {
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 100m);
        var b = _hesaplar.VadesizAc(_musteriId, Gise, 50m);
        int once = DbIslemSayisi();

        Assert.Throws<YetersizBakiyeException>(() => _islemler.Havale(a.Iban, b.Iban, 500m, "", Gise));

        Assert.Equal(100m, DbBakiye(a.Id));
        Assert.Equal(50m, DbBakiye(b.Id));
        Assert.Equal(once, DbIslemSayisi());
    }

    [Fact]
    public void Havale_YaridaHata_GondereninBakiyesiGeriAlinir()
    {
        // Gönderenden para düşüldükten sonra alıcı kapalı olduğu için hata çıkar: işlem geri alınmalı.
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 1_000m);
        var kapali = _hesaplar.VadesizAc(_musteriId, Gise);
        _hesaplar.Kapat(kapali.Id);
        int once = DbIslemSayisi();

        Assert.Throws<HesapKapaliException>(() => _islemler.Havale(a.Iban, kapali.Iban, 400m, "", Gise));

        Assert.Equal(1_000m, DbBakiye(a.Id));
        Assert.Equal(1_000m, a.Bakiye); // bellekteki nesne de eski haline döndü
        Assert.Equal(once, DbIslemSayisi());

        // Sonraki bir işlem yarım kalan düşüşü yanlışlıkla kaydetmemeli.
        _islemler.ParaYatir(a.Iban, 1m, "", Gise);
        Assert.Equal(1_001m, DbBakiye(a.Id));
    }

    [Fact]
    public void Havale_FarkliParaBirimi_Reddedilir()
    {
        var tl = _hesaplar.VadesizAc(_musteriId, Gise, 1_000m);
        var usd = _hesaplar.DovizAc(_musteriId, Gise, ParaBirimi.USD, 10m);

        Assert.Throws<GecersizGirdiException>(() => _islemler.Havale(tl.Iban, usd.Iban, 100m, "", Gise));
        Assert.Equal(1_000m, DbBakiye(tl.Id));
        Assert.Equal(10m, DbBakiye(usd.Id));
    }

    [Fact]
    public void Havale_AyniHesap_Reddedilir()
    {
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 1_000m);
        Assert.Throws<GecersizGirdiException>(() => _islemler.Havale(a.Iban, a.Iban, 10m, "", Gise));
    }

    [Fact]
    public void GunlukLimit_GiseReddedilir_AdminGecer()
    {
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 100_000m, gunlukLimit: 10_000m);
        var b = _hesaplar.VadesizAc(_musteriId, Gise);

        _islemler.ParaCek(a.Iban, 6_000m, "", Gise);
        _islemler.Havale(a.Iban, b.Iban, 3_000m, "", Gise);  // bugün toplam 9.000

        var hata = Assert.Throws<LimitAsildiException>(() => _islemler.ParaCek(a.Iban, 1_500m, "", Gise));
        Assert.Contains((1_000m).ToString("N2"), hata.Message); // kalan limit (biçim makinenin kültürüne göre)
        Assert.Throws<LimitAsildiException>(() => _islemler.Havale(a.Iban, b.Iban, 1_500m, "", Gise));
        Assert.Equal(91_000m, DbBakiye(a.Id));

        _islemler.ParaCek(a.Iban, 1_500m, "Müdür onaylı", Admin);
        Assert.Equal(89_500m, DbBakiye(a.Id));
    }

    [Fact]
    public void GunlukLimit_ErtesiGunSifirlanir()
    {
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 100_000m, gunlukLimit: 10_000m);
        _islemler.ParaCek(a.Iban, 10_000m, "", Gise);
        Assert.Throws<LimitAsildiException>(() => _islemler.ParaCek(a.Iban, 1m, "", Gise));

        Simdi = Simdi.AddDays(1);
        _islemler.ParaCek(a.Iban, 10_000m, "", Gise);
        Assert.Equal(80_000m, DbBakiye(a.Id));
    }

    [Fact]
    public void VadeliHesap_LimitYerineVadeKuraliIsler()
    {
        var v = _hesaplar.VadeliAc(_musteriId, Gise, Simdi.AddMonths(1), 0.40m, 5_000m);
        Assert.Throws<VadeDolmadiException>(() => _islemler.ParaCek(v.Iban, 100m, "", Gise));
        Assert.IsType<VadeliHesap>(Baglam.Hesaplar.Find(v.Id));

        // Vadeli hesaba havale de yapılamaz; ekran bunu IBAN yazılırken gösterir.
        var a = _hesaplar.VadesizAc(_musteriId, Gise, 1_000m);
        Assert.False(_islemler.HesapOnizle(v.Iban)!.ParaGirebilir);
        Assert.Throws<BankaException>(() => _islemler.Havale(a.Iban, v.Iban, 100m, "", Gise));
        Assert.Equal((1_000m, 5_000m), (DbBakiye(a.Id), DbBakiye(v.Id)));
    }

    [Fact]
    public void YatirmaVeCekme_IslemKaydiOlusturur_DokumdeGorunur()
    {
        var a = _hesaplar.VadesizAc(_musteriId, Gise);
        _islemler.ParaYatir(a.Iban, 250m, "Maaş", Gise);
        Simdi = Simdi.AddHours(1);
        var cekme = _islemler.ParaCek(a.Iban, 100m, "ATM", Gise);

        var dokum = _islemler.HesapDokumu(a.Id);
        Assert.Equal(2, dokum.Count);
        Assert.Equal(cekme.Id, dokum[0].Id);  // en yeni en üstte
        Assert.Equal(150m, DbBakiye(a.Id));
        Assert.All(dokum, i => Assert.Equal(0, i.RiskPuani));
    }
}
