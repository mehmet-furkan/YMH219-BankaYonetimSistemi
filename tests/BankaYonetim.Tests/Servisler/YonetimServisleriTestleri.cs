using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class PersonelServisiTestleri : ServisTestTabani
{
    private readonly KimlikServisi _kimlik;
    private readonly PersonelServisi _servis;

    public PersonelServisiTestleri()
    {
        _kimlik = new KimlikServisi(Baglam, Saat);
        _servis = new PersonelServisi(Baglam, _kimlik, Admin);
    }

    private PersonelBilgisi Bilgi(string kullanici = "deneme1", RolTipi rol = RolTipi.Gise) =>
        new("Deneme Personel", kullanici, rol, Sube.Id);

    [Fact]
    public void GisePersoneli_ServisiKullanamaz()
    {
        Assert.Throws<BankaException>(() => new PersonelServisi(Baglam, _kimlik, Gise));
        Assert.Throws<BankaException>(() => new SubeServisi(Baglam, Gise));
    }

    [Fact]
    public void Eklenen_GirisYapabilir_PasifeAlinincaYapamaz()
    {
        var p = _servis.Ekle(Bilgi(), "parola1");
        Assert.Equal(p.Id, _kimlik.GirisYap("deneme1", "parola1").Id);

        _servis.AktiflikDegistir(p.Id, false);
        Assert.Throws<BankaException>(() => _kimlik.GirisYap("deneme1", "parola1"));
        Assert.DoesNotContain(_servis.Listele(pasiflerDahil: false), s => s.Id == p.Id);
        Assert.Contains(_servis.Listele(pasiflerDahil: true), s => s.Id == p.Id && !s.Aktif);

        _servis.AktiflikDegistir(p.Id, true);
        Assert.Equal(p.Id, _kimlik.GirisYap("deneme1", "parola1").Id);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("Büyük Harf")]
    [InlineData("gise")] // zaten var
    [InlineData("satır\n")]
    public void HataliKullaniciAdi_Reddedilir(string kullanici)
    {
        int once = Baglam.Personeller.Count();
        Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(Bilgi(kullanici), "parola1"));
        Assert.Equal(once, Baglam.Personeller.Count());
    }

    [Fact]
    public void KisaParola_Reddedilir_KayitOlusmaz()
    {
        Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(Bilgi(), "123"));
        Baglam.SaveChanges();
        Assert.DoesNotContain(_servis.Listele(true), s => s.KullaniciAdi == "deneme1");
    }

    [Fact]
    public void Guncelle_BosParolaEskisiniKorur_YeniParolaDegistirir()
    {
        var p = _servis.Ekle(Bilgi(), "parola1");
        _servis.Guncelle(p.Id, Bilgi() with { AdSoyad = "Yeni Ad" }, "");
        Assert.Equal("Yeni Ad", _kimlik.GirisYap("deneme1", "parola1").AdSoyad);

        _servis.Guncelle(p.Id, Bilgi(), "parola2");
        Assert.Throws<BankaException>(() => _kimlik.GirisYap("deneme1", "parola1"));
        Assert.Equal(p.Id, _kimlik.GirisYap("deneme1", "parola2").Id);
    }

    [Fact]
    public void SonAktifYonetici_Korunur()
    {
        var bilgi = new PersonelBilgisi(Admin.AdSoyad, Admin.KullaniciAdi, RolTipi.Gise, Sube.Id);
        Assert.Throws<BankaException>(() => _servis.Guncelle(Admin.Id, bilgi));
        Assert.Throws<BankaException>(() => _servis.AktiflikDegistir(Admin.Id, false)); // kendisi
        Assert.True(Admin.AdminMi);

        // İkinci yönetici varken birincinin yetkisi alınabilir.
        _servis.Ekle(Bilgi("admin2", RolTipi.Admin), "parola1");
        _servis.Guncelle(Admin.Id, bilgi);
        Assert.False(Admin.AdminMi);
    }
}

public class SubeServisiTestleri : ServisTestTabani
{
    private readonly SubeServisi _servis;
    public SubeServisiTestleri() => _servis = new SubeServisi(Baglam, Admin);

    [Fact]
    public void EkleGuncelleSil()
    {
        var s = _servis.Ekle(new(" Bornova Şube ", "İzmir", ""));
        Assert.Equal("Bornova Şube", s.Ad);
        _servis.Guncelle(s.Id, new("Bornova Şube", "İzmir", "Yeni adres"));
        Assert.Equal("Yeni adres", _servis.Listele().Single(x => x.Id == s.Id).Adres);
        _servis.Sil(s.Id);
        Assert.Single(_servis.Listele());
    }

    [Fact]
    public void PersoneliOlanSube_Silinemez()
    {
        var hata = Assert.Throws<BankaException>(() => _servis.Sil(Sube.Id));
        Assert.Contains("2 personel", hata.Message);
        Assert.Single(_servis.Listele());
    }

    [Fact]
    public void BosYaDaAyniAd_Reddedilir()
    {
        Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(new("", "İzmir", "")));
        Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(new("Deneme", " ", "")));
        Assert.Throws<GecersizGirdiException>(() => _servis.Ekle(new(Sube.Ad, "İzmir", "")));
    }
}
