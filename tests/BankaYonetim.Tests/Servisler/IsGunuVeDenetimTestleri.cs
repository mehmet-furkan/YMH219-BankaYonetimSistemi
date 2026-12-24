using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class IsGunuVeDenetimTestleri : ServisTestTabani
{
    private readonly IsGunuServisi _isGunu;
    private readonly DenetimServisi _denetim;
    private readonly IslemServisi _islemler;
    private readonly string _iban;

    public IsGunuVeDenetimTestleri()
    {
        IsGunuServisi.IlkGunuAc(Baglam, Simdi);
        _isGunu = new IsGunuServisi(Baglam, Saat);
        _denetim = new DenetimServisi(Baglam, _isGunu, Saat) { Kullanici = Admin };
        _islemler = new IslemServisi(Baglam, isGunu: _isGunu, denetim: _denetim);
        int musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        _iban = new HesapServisi(Baglam, isGunu: _isGunu).VadesizAc(musteri, Gise, 1_000m).Iban;
    }

    private IReadOnlyList<DenetimSatiri> Kayitlar() => _denetim.Listele(Simdi.AddDays(-30), Simdi.AddDays(30));

    [Fact]
    public void Simdi_IsTarihiIleGercekSaatiBirlestirir()
    {
        Simdi = new DateTime(2026, 12, 18, 14, 30, 0); // bilgisayar 3 gün ileride, açık gün hâlâ 15 Aralık
        Assert.Equal(new DateTime(2026, 12, 15, 14, 30, 0), _isGunu.Simdi());
        Assert.Equal(3, _isGunu.GeridekiGun);
        Assert.False(_isGunu.DemoTarihiMi);
    }

    [Fact]
    public void EskiGunKapanmadan_ParaIslemiYapilamaz()
    {
        Simdi = Simdi.AddDays(1);
        Assert.Throws<BankaException>(() => _islemler.ParaYatir(_iban, 100m, "", Gise));
        Assert.Throws<BankaException>(() => _islemler.ParaCek(_iban, 100m, "", Gise));
        Assert.Throws<BankaException>(() => _islemler.Havale(_iban, _iban, 100m, "", Gise));
        using var b = Vt.YeniBaglam();
        Assert.Equal(1_000m, b.Hesaplar.Single().Bakiye);
    }

    [Fact]
    public void IslemYapilinca_DenetimKaydiDaYazilir()
    {
        _islemler.ParaCek(_iban, 250m, "", Gise);
        var kayit = Assert.Single(Kayitlar());
        Assert.Equal("Para çekme", kayit.Olay);
        Assert.Equal(Admin.AdSoyad, kayit.Kullanici); // oturumu açık olan personel
        Assert.Contains("250,00 TRY", kayit.Aciklama);
    }

    [Fact]
    public void IslemReddedilirse_DenetimKaydiKalmaz()
    {
        Assert.Throws<YetersizBakiyeException>(() => _islemler.ParaCek(_iban, 5_000m, "", Gise));
        _islemler.ParaYatir(_iban, 1m, "", Gise); // sonraki kayıt, reddedilen işlemi yanlışlıkla yazmamalı
        Assert.Equal("Para yatırma", Assert.Single(Kayitlar()).Olay);
    }

    [Fact]
    public void DenetimKaydi_DegistirilemezVeSilinemez()
    {
        _islemler.ParaYatir(_iban, 1m, "", Gise);
        using var b = Vt.YeniBaglam();
        var kayit = b.DenetimKayitlari.Single();
        kayit.Aciklama = "başka bir şey";
        Assert.Throws<InvalidOperationException>(() => b.SaveChanges());
        b.ChangeTracker.Clear();
        b.DenetimKayitlari.Remove(b.DenetimKayitlari.Single());
        Assert.Throws<InvalidOperationException>(() => b.SaveChanges());
    }

    [Fact]
    public void DenetimListesini_GiseGoremez()
    {
        _denetim.Kullanici = Gise;
        Assert.Throws<BankaException>(Kayitlar);
    }

    [Fact]
    public void HataliGiris_ParolasizKaydedilir()
    {
        _denetim.Kullanici = null;
        var kimlik = new KimlikServisi(Baglam, Saat, _denetim);
        kimlik.ParolaBelirle(Gise, "Dogru123");
        Assert.Throws<BankaException>(() => kimlik.GirisYap("gise", "Yanlis999"));
        Assert.Throws<BankaException>(() => kimlik.GirisYap("Yanlis999", "x")); // olmayan kullanıcı kayda geçmez
        _denetim.Kullanici = Admin;
        var kayit = Assert.Single(Kayitlar());
        Assert.Equal("Hatalı giriş", kayit.Olay);
        Assert.DoesNotContain("Yanlis999", kayit.Aciklama);
    }
}
