using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class KimlikServisiTestleri : ServisTestTabani
{
    // Yalnızca bellek içi test veritabanında kullanılan deneme parolası.
    private const string Parola = "deneme-parola-1";

    private readonly KimlikServisi _kimlik;

    public KimlikServisiTestleri()
    {
        _kimlik = new KimlikServisi(Baglam, Saat);
        _kimlik.ParolaBelirle(Gise, Parola);
        _kimlik.ParolaBelirle(Admin, Parola);
    }

    [Fact]
    public void ParolaDuzMetinSaklanmaz_TuzlarFarkli()
    {
        using var b = Vt.YeniBaglam();
        var gise = b.Personeller.Find(Gise.Id)!;
        var admin = b.Personeller.Find(Admin.Id)!;

        Assert.DoesNotContain(Parola, gise.ParolaOzeti);
        Assert.Equal(32, Convert.FromBase64String(gise.ParolaOzeti).Length);
        Assert.Equal(16, Convert.FromBase64String(gise.Tuz).Length);
        Assert.NotEqual(gise.Tuz, admin.Tuz);
        Assert.NotEqual(gise.ParolaOzeti, admin.ParolaOzeti); // aynı parola, farklı özet
    }

    [Fact]
    public void DogruParolayla_GirisYapilir()
    {
        var p = _kimlik.GirisYap("gise", Parola);
        Assert.Equal(Gise.Id, p.Id);
    }

    [Fact]
    public void YanlisParola_VeOlmayanKullanici_AyniMesaj()
    {
        var yanlis = Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", "yanlis-parola"));
        var yok = Assert.Throws<BankaException>(() => _kimlik.GirisYap("boyle-biri-yok", Parola));
        Assert.Equal(yanlis.Message, yok.Message);
    }

    [Fact]
    public void UcHatadanSonra_Kilitlenir_30SaniyeSonraAcilir()
    {
        for (int i = 0; i < 3; i++)
            Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", "yanlis"));

        // Kilitliyken doğru parola da kabul edilmez.
        var kilit = Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", Parola));
        Assert.Contains("saniye", kilit.Message);

        Simdi = Simdi.AddSeconds(29);
        Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", Parola));

        Simdi = Simdi.AddSeconds(1);
        Assert.Equal(Gise.Id, _kimlik.GirisYap("gise", Parola).Id);
    }

    [Fact]
    public void BasariliGiris_HataSayaciniSifirlar()
    {
        Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", "yanlis"));
        Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", "yanlis"));
        _kimlik.GirisYap("gise", Parola);
        Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", "yanlis"));
        // Sayaç sıfırlandığı için tek hata kilit açmaz.
        Assert.Equal(Gise.Id, _kimlik.GirisYap("gise", Parola).Id);
    }

    [Fact]
    public void Kilit_SadeceO_KullaniciyiEtkiler()
    {
        for (int i = 0; i < 3; i++)
            Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", "yanlis"));
        Assert.Equal(Admin.Id, _kimlik.GirisYap("admin", Parola).Id);
    }

    [Fact]
    public void PasifPersonel_GirisYapamaz()
    {
        Gise.Aktif = false;
        Baglam.SaveChanges();
        var hata = Assert.Throws<BankaException>(() => _kimlik.GirisYap("gise", Parola));
        Assert.Contains("pasif", hata.Message);
    }

    [Fact]
    public void KisaParola_Reddedilir()
    {
        Assert.Throws<GecersizGirdiException>(() => _kimlik.ParolaBelirle(Gise, "123"));
    }
}
