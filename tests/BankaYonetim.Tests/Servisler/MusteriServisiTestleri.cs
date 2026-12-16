using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Tests.Servisler;

public class MusteriServisiTestleri : ServisTestTabani
{
    private readonly MusteriServisi _servis;

    public MusteriServisiTestleri()
    {
        _servis = new MusteriServisi(Baglam, Saat);
    }

    [Fact]
    public void TestTckn_Uretici_GecerliNumaraVerir()
    {
        Assert.True(KimlikDogrulayici.TcknGecerliMi(Tckn(1)));
        Assert.True(KimlikDogrulayici.TcknGecerliMi(Tckn(42)));
    }

    [Fact]
    public void Ekle_MusteriNoOtomatikVerilir()
    {
        var m1 = _servis.Ekle(YeniBireysel(1));
        var m2 = _servis.Ekle(new KurumsalMusteri
        {
            Unvan = "Örnek Ltd.", VergiNo = "1234567890", Telefon = "05321112233",
            Eposta = "bilgi@ornek.com", SubeId = Sube.Id
        });

        Assert.Equal("M000001", m1.MusteriNo);
        Assert.Equal("M000002", m2.MusteriNo);
        Assert.Equal(Simdi, m1.KayitTarihi);
    }

    [Fact]
    public void GecersizTckn_Reddedilir()
    {
        var m = YeniBireysel();
        m.Tckn = "12345678901";
        var hata = Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(m));
        Assert.Contains("kimlik", hata.Message);
    }

    [Fact]
    public void AyniTckn_IkinciKezEklenemez()
    {
        _servis.Ekle(YeniBireysel(7));
        var ikinci = YeniBireysel(7);
        ikinci.Soyad = "Başka";
        Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(ikinci));
        Assert.Single(_servis.Ara(null));
    }

    [Fact]
    public void Guncelle_KendiTcknIleCakismaSayilmaz()
    {
        var m = (BireyselMusteri)_servis.Ekle(YeniBireysel());
        m.Telefon = "05559998877";
        _servis.Guncelle(m);
        Assert.Equal("05559998877", _servis.Bul(m.Id)!.Telefon);
    }

    [Fact]
    public void Ara_TurkceHarfDuyarliCalisir()
    {
        var m = YeniBireysel(1);
        m.Ad = "İsmail";
        _servis.Ekle(m);
        _servis.Ekle(YeniBireysel(2));

        Assert.Single(_servis.Ara("ismail"));
        Assert.Equal(2, _servis.Ara("deneme").Count + _servis.Ara("ismail").Count);
    }

    [Fact]
    public void AktifHesabiOlanMusteri_Silinemez()
    {
        var m = _servis.Ekle(YeniBireysel());
        Baglam.Hesaplar.Add(new VadesizHesap { Iban = IbanYardimcisi.Uret("00999", 1), MusteriId = m.Id });
        Baglam.SaveChanges();

        Assert.Throws<BankaException>(() => _servis.Sil(m.Id));
        Assert.True(_servis.Bul(m.Id)!.Aktif);
    }

    [Fact]
    public void HesabiOlmayanMusteri_Silinir()
    {
        var m = _servis.Ekle(YeniBireysel());
        Assert.Equal(SilmeSonucu.Silindi, _servis.Sil(m.Id));
        Assert.Null(_servis.Bul(m.Id));
    }

    [Fact]
    public void SadeceKapaliHesabiOlanMusteri_PasifeAlinir()
    {
        var m = _servis.Ekle(YeniBireysel());
        var h = new VadesizHesap { Iban = IbanYardimcisi.Uret("00999", 1), MusteriId = m.Id };
        h.Kapat(Simdi);
        Baglam.Hesaplar.Add(h);
        Baglam.SaveChanges();

        Assert.Equal(SilmeSonucu.PasifeAlindi, _servis.Sil(m.Id));
        Assert.False(_servis.Bul(m.Id)!.Aktif);
        Assert.Empty(_servis.Ara(null));
        Assert.Single(_servis.Ara(null, pasifleriDeGetir: true));
    }

    [Fact]
    public void Guncelle_GecersizDegerde_EskiHalineDoner()
    {
        var m = (BireyselMusteri)_servis.Ekle(YeniBireysel());
        m.Telefon = "123";
        Assert.Throws<GecersizGirdiException>(() => _servis.Guncelle(m));

        // Bağlam uygulama boyunca ortak; hatalı değer bellekte kalırsa başka bir kayıtla birlikte yazılırdı.
        Assert.Equal("05320000000", m.Telefon);
        Baglam.SaveChanges();
        using var taze = Vt.YeniBaglam();
        Assert.Equal("05320000000", taze.Musteriler.Single().Telefon);
    }

    [Fact]
    public void PasifMusteri_AktifeAlinir()
    {
        var m = _servis.Ekle(YeniBireysel());
        m.Aktif = false;
        Baglam.SaveChanges();

        _servis.AktifeAl(m.Id);
        Assert.True(_servis.Bul(m.Id)!.Aktif);
        Assert.Single(_servis.Ara(null));
    }

    [Fact]
    public void Subeler_AdaGoreSiraliGelir()
    {
        Baglam.Subeler.Add(new BankaYonetim.Entities.Sube { Ad = "Kadıköy", Il = "İstanbul" });
        Baglam.SaveChanges();

        Assert.Equal(new[] { "Kadıköy", "Merkez" }, _servis.Subeler().Select(s => s.Ad));
    }

    [Fact]
    public void Sonuc_BankaHatasiniMesajaCevirir()
    {
        var m = YeniBireysel();
        m.Tckn = "00000000000";
        var sonuc = Sonuc<Musteri>.Calistir(() => _servis.Ekle(m));
        Assert.False(sonuc.Basarili);
        Assert.Null(sonuc.Deger);
        Assert.Contains("kimlik", sonuc.Mesaj);

        var iyi = Sonuc<Musteri>.Calistir(() => _servis.Ekle(YeniBireysel(3)));
        Assert.True(iyi.Basarili);
        Assert.Equal("M000001", iyi.Deger!.MusteriNo);
    }
}
