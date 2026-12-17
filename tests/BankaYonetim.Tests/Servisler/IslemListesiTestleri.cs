using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;

namespace BankaYonetim.Tests.Servisler;

/// <summary>İşlem geçmişi süzgeçleri ve havale formundaki alıcı önizlemesi testleri.</summary>
public class IslemListesiTestleri : ServisTestTabani
{
    private readonly HesapServisi _hesaplar;
    private readonly IslemServisi _islemler;
    private readonly MusteriServisi _musteriler;

    public IslemListesiTestleri()
    {
        _hesaplar = new HesapServisi(Baglam, Saat);
        _islemler = new IslemServisi(Baglam, Saat);
        _musteriler = new MusteriServisi(Baglam, Saat);
    }

    [Fact]
    public void Listele_TarihTurVeTutarSuzgecleri()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        var hesap = _hesaplar.VadesizAc(m.Id, Gise);        // 15 Ara
        _islemler.ParaYatir(hesap.Iban, 1_000m, "Maaş", Gise);
        Simdi = Simdi.AddDays(2);                             // 17 Ara
        _islemler.ParaCek(hesap.Iban, 200m, "ATM", Gise);
        _islemler.ParaYatir(hesap.Iban, 50m, "Harçlık", Gise);

        Assert.Equal(3, _islemler.Listele(new IslemSuzgeci()).Count);

        // Bitiş günü dahil: 15 Ara saat 10.00'daki işlem gelmeli.
        var ilkGun = _islemler.Listele(new IslemSuzgeci { Baslangic = new DateTime(2026, 12, 15), Bitis = new DateTime(2026, 12, 15) });
        Assert.Equal("Maaş", Assert.Single(ilkGun).Aciklama);

        var cekme = Assert.Single(_islemler.Listele(new IslemSuzgeci { Tur = IslemTuru.Cekme }));
        Assert.Equal(-200m, cekme.IsaretliTutar);
        Assert.Equal("Para çekme", cekme.Tur);

        var arada = _islemler.Listele(new IslemSuzgeci { EnAzTutar = 100m, EnCokTutar = 500m });
        Assert.Equal(200m, Assert.Single(arada).Tutar);
    }

    [Fact]
    public void Listele_YenidenEskiye_HavaledeKarsiIbanDolu_MetinleAranir()
    {
        var m1 = _musteriler.Ekle(YeniBireysel(1));
        var m2 = _musteriler.Ekle(YeniBireysel(2));
        var a = _hesaplar.VadesizAc(m1.Id, Gise, 500m);
        var b = _hesaplar.VadesizAc(m2.Id, Gise);
        Simdi = Simdi.AddHours(1);
        _islemler.Havale(a.Iban, b.Iban, 100m, "Kira", Gise);

        var hepsi = _islemler.Listele(new IslemSuzgeci());
        Assert.True(hepsi[0].Tarih >= hepsi[^1].Tarih);

        var giden = hepsi.Single(s => s.Tur == "Giden havale");
        Assert.Equal(IbanYardimcisi.Bicimle(b.Iban), giden.KarsiIban);
        Assert.Equal("Gişe Görevlisi", giden.Personel);

        // Müşteri adıyla arama ("kişi2" yalnızca alıcıda var: gelen havale satırı)
        var alicininki = _islemler.Listele(new IslemSuzgeci { Metin = "KİŞİ2" });
        Assert.Equal("Gelen havale", Assert.Single(alicininki).Tur);
    }

    [Fact]
    public void Listele_EnFazlaSatir_EnYenileriGetirir()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        var hesap = _hesaplar.VadesizAc(m.Id, Gise);
        for (int i = 1; i <= 5; i++)
        {
            Simdi = Simdi.AddMinutes(1);
            _islemler.ParaYatir(hesap.Iban, i, $"#{i}", Gise);
        }

        var satirlar = _islemler.Listele(new IslemSuzgeci { EnFazlaSatir = 2 });
        Assert.Equal(new[] { "#5", "#4" }, satirlar.Select(s => s.Aciklama));
    }

    [Fact]
    public void HesapOnizle_AdMaskeli_GecersizVeBulunamayanNull()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        var hesap = _hesaplar.DovizAc(m.Id, Gise, ParaBirimi.EUR, 25m);

        var onizleme = _islemler.HesapOnizle(IbanYardimcisi.Bicimle(hesap.Iban));
        Assert.NotNull(onizleme);
        Assert.Equal("De**** Ki***", onizleme.MaskeliAd);
        Assert.Equal(ParaBirimi.EUR, onizleme.ParaBirimi);
        Assert.True(onizleme.Aktif);

        Assert.Null(_islemler.HesapOnizle("TR00 1234"));                     // biçim hatalı
        string baskaBanka = IbanYardimcisi.Uret("99999", 1);              // geçerli ama bankada yok
        Assert.True(IbanYardimcisi.GecerliMi(baskaBanka));
        Assert.Null(_islemler.HesapOnizle(baskaBanka));
    }
}
