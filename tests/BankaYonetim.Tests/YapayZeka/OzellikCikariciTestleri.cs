using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Tests.YapayZeka;

public class OzellikCikariciTestleri
{
    private static readonly DateTime Acilis = new(2026, 12, 1, 9, 0, 0);
    private static readonly DateTime Zaman = new(2026, 12, 15, 14, 30, 0); // salı

    private static Islem Yap(IslemTuru tur, decimal tutar, DateTime tarih, int hesapId = 1, int? karsi = null) =>
        new() { Tur = tur, Tutar = tutar, Tarih = tarih, HesapId = hesapId, KarsiHesapId = karsi };

    [Fact]
    public void Gecmissiz_IlkIslem_OranBirdir()
    {
        var o = OzellikCikarici.Cikar(Yap(IslemTuru.Yatirma, 500m, Zaman), [], Acilis);

        Assert.Equal(500f, o.Tutar);
        Assert.Equal(1f, o.OrtalamaOrani);
        Assert.Equal(0f, o.BakiyeOrani);
        Assert.Equal(14.5f, o.Saat);
        Assert.Equal(0f, o.HaftaSonu);
        Assert.Equal(0f, o.CikisMi);
    }

    [Fact]
    public void OrtalamaVeBakiyeOrani_GecmisteHesaplanir()
    {
        Islem[] gecmis =
        [
            Yap(IslemTuru.Yatirma, 1_500m, Zaman.AddDays(-5)),
            Yap(IslemTuru.Cekme, 500m, Zaman.AddDays(-3))
        ];
        var o = OzellikCikarici.Cikar(Yap(IslemTuru.Cekme, 900m, Zaman), gecmis, Acilis);

        Assert.Equal(0.9f, o.OrtalamaOrani, 3); // ortalama 1.000
        Assert.Equal(0.9f, o.BakiyeOrani, 3);   // önceki bakiye 1.000
        Assert.Equal(1f, o.CikisMi);
    }

    [Fact]
    public void SonSaatVeSonGunCikislari_YalnizcaAyniHesaptanSayilir()
    {
        Islem[] gecmis =
        [
            Yap(IslemTuru.Yatirma, 50_000m, Zaman.AddMinutes(-40)),            // giriş sayılmaz
            Yap(IslemTuru.Cekme, 100m, Zaman.AddHours(-30)),                   // 24 saatten eski
            Yap(IslemTuru.Cekme, 100m, Zaman.AddHours(-5)),
            Yap(IslemTuru.GidenHavale, 100m, Zaman.AddMinutes(-10), karsi: 9),
            Yap(IslemTuru.Cekme, 100m, Zaman.AddMinutes(-5), hesapId: 2)       // başka hesap
        ];
        var o = OzellikCikarici.Cikar(Yap(IslemTuru.Cekme, 100m, Zaman), gecmis, Acilis);

        Assert.Equal(1f, o.Son1SaatCikis);
        Assert.Equal(2f, o.Son24SaatCikis);
    }

    [Fact]
    public void IlkKezAlici_OncekiHavaleyeBakar()
    {
        Islem[] gecmis = [Yap(IslemTuru.GidenHavale, 100m, Zaman.AddDays(-5), karsi: 9)];

        Assert.Equal(0f, OzellikCikarici.Cikar(Yap(IslemTuru.GidenHavale, 50m, Zaman, karsi: 9), gecmis, Acilis).IlkKezAlici);
        Assert.Equal(1f, OzellikCikarici.Cikar(Yap(IslemTuru.GidenHavale, 50m, Zaman, karsi: 8), gecmis, Acilis).IlkKezAlici);
        Assert.Equal(0f, OzellikCikarici.Cikar(Yap(IslemTuru.Cekme, 50m, Zaman), gecmis, Acilis).IlkKezAlici);
    }

    [Fact]
    public void HesapYasiVeHaftaSonu()
    {
        var cumartesi = new DateTime(2026, 12, 19, 9, 0, 0);
        var o = OzellikCikarici.Cikar(Yap(IslemTuru.Cekme, 50m, cumartesi), [], Acilis);
        Assert.Equal(18f, o.HesapYasi);
        Assert.Equal(1f, o.HaftaSonu);
    }

    [Fact]
    public void TopluCikar_IslemiYalnizcaOncekilerleKarsilastirir()
    {
        var hesap = new VadesizHesap { Id = 1, MusteriId = 7, AcilisTarihi = Acilis };
        var ilk = Yap(IslemTuru.Yatirma, 1_000m, Zaman.AddDays(-2));
        var ikinci = Yap(IslemTuru.Cekme, 500m, Zaman);
        ilk.Hesap = ikinci.Hesap = hesap;

        var sonuc = OzellikCikarici.TopluCikar([ikinci, ilk]).ToDictionary(s => s.Islem, s => s.Ozellikler);

        Assert.Equal(1f, sonuc[ilk].OrtalamaOrani);      // sonraki işlemi görmez
        Assert.Equal(0.5f, sonuc[ikinci].OrtalamaOrani);
        Assert.Equal(0.5f, sonuc[ikinci].BakiyeOrani);
    }
}
