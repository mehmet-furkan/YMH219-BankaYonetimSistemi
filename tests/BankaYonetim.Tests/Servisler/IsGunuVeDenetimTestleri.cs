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

    /// <summary>Denetim kaydı yazılamazsa para hareketi de yapılmamış olmalı.</summary>
    private sealed class BozukDenetim : IDenetim
    {
        public void Yaz(string olay, string aciklama) => throw new InvalidOperationException("denetim yazılamadı");
    }

    [Fact]
    public void DenetimYazilamazsa_ParaHareketiVeHesapAcilisiGeriAlinir()
    {
        var bozuk = new IslemServisi(Baglam, isGunu: _isGunu, denetim: new BozukDenetim());
        Assert.Throws<InvalidOperationException>(() => bozuk.ParaYatir(_iban, 500m, "", Gise));
        Assert.Throws<InvalidOperationException>(() => bozuk.ParaCek(_iban, 500m, "", Gise));
        int musteri = Baglam.Musteriler.Single().Id;
        Assert.Throws<InvalidOperationException>(() =>
            new HesapServisi(Baglam, isGunu: _isGunu, denetim: new BozukDenetim()).VadesizAc(musteri, Gise, 700m));

        _islemler.ParaYatir(_iban, 1m, "", Gise); // sonraki kayıt yarım kalanları taşımamalı
        using var b = Vt.YeniBaglam();
        Assert.Equal(1_001m, b.Hesaplar.Single().Bakiye);
        Assert.Equal(2, b.Islemler.Count()); // açılış + son yatırma
    }

    [Fact]
    public void VadeTalimati_Degistirilebilir()
    {
        var hesaplar = new HesapServisi(Baglam, isGunu: _isGunu, denetim: _denetim);
        var v = hesaplar.VadeliAc(Baglam.Musteriler.Single().Id, Gise, Simdi.AddDays(30), 0.4m, 1_000m);
        hesaplar.TalimatDegistir(v.Id, Entities.VadeTalimati.VadesizeAktar);
        using var b = Vt.YeniBaglam();
        Assert.Equal(Entities.VadeTalimati.VadesizeAktar, b.Hesaplar.OfType<Entities.Hesaplar.VadeliHesap>().Single().Talimat);
        Assert.Contains(Kayitlar(), k => k.Olay == "Vade talimatı değişti");
    }
}
