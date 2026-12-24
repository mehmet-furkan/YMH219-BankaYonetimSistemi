using BankaYonetim.Business.GunSonu;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class OnayServisiTestleri : ServisTestTabani
{
    /// <summary>Tutarı eşik ve üstünde olan işlemi şüpheli bulan, istenirse bozulan sahte analizci.</summary>
    private sealed class SahteAnalizci : IRiskAnalizcisi
    {
        public decimal Esik = decimal.MaxValue;
        public bool Bozuk;
        public RiskSonucu Analiz(RiskOzellikleri o) =>
            Bozuk ? throw new InvalidOperationException("model yok") : (decimal)o.Tutar >= Esik ? new(90, ["Tutar yüksek"]) : new(5, []);
    }

    private readonly SahteAnalizci _analizci = new();
    private readonly IsGunuServisi _isGunu;
    private readonly DenetimServisi _denetim;
    private readonly IslemServisi _islemler;
    private readonly OnayServisi _onaylar;
    private readonly string _a, _b;

    public OnayServisiTestleri()
    {
        IsGunuServisi.IlkGunuAc(Baglam, Simdi);
        _isGunu = new IsGunuServisi(Baglam, Saat);
        _denetim = new DenetimServisi(Baglam, _isGunu, Saat) { Kullanici = Admin };
        _islemler = new IslemServisi(Baglam, risk: new RiskServisi(Baglam, _analizci), isGunu: _isGunu, denetim: _denetim);
        _onaylar = new OnayServisi(Baglam, _islemler, _isGunu, _denetim);
        int musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        var hesaplar = new HesapServisi(Baglam, isGunu: _isGunu);
        _a = hesaplar.VadesizAc(musteri, Gise, 100_000m, gunlukLimit: 10_000m).Iban;
        _b = hesaplar.VadesizAc(musteri, Gise).Iban;
    }

    private decimal Bakiye(string iban)
    {
        using var b = Vt.YeniBaglam();
        return b.Hesaplar.Single(h => h.Iban == iban).Bakiye;
    }

    private OnayTalebi CekmeTalebi(decimal tutar)
    {
        var hata = Assert.ThrowsAny<OnayGerekliException>(() => _islemler.ParaCek(_a, tutar, "Araba", Gise));
        return _onaylar.CekmeIste(_a, tutar, "Araba", Gise, hata);
    }

    [Fact]
    public void LimitUstuCekme_OnaylanincaBirKezYapilir()
    {
        var talep = CekmeTalebi(30_000m);
        Assert.Equal(OnayNedeni.Limit, talep.Neden);
        Assert.Equal(100_000m, Bakiye(_a)); // beklerken para yerinde durur

        Assert.Equal(TalepDurumu.Onaylandi, _onaylar.Onayla(talep.Id, Admin));
        Assert.Throws<BankaException>(() => _onaylar.Onayla(talep.Id, Admin));

        Assert.Equal(70_000m, Bakiye(_a));
        var islem = Assert.Single(Baglam.Islemler.Where(i => i.OnayTalebiId == talep.Id));
        Assert.Equal(Gise.Id, islem.PersonelId); // işlemi yapan gişe, onaylayan yönetici
        Assert.Contains(_denetim.Listele(Simdi, Simdi), k => k.Olay == "Talep onaylandı");
    }

    [Fact]
    public void SupheliHavale_OnaylanincaIkiHesapBirdenDegisir()
    {
        _analizci.Esik = 5_000m;
        var hata = Assert.Throws<OnayGerekliException>(() => _islemler.Havale(_a, _b, 6_000m, "", Gise));
        Assert.Equal((OnayNedeni.Risk, 90, "Tutar yüksek"), (hata.Neden, hata.RiskPuani, hata.RiskNedeni));

        var talep = _onaylar.HavaleIste(_a, _b, 6_000m, "", Gise, hata);
        _onaylar.Onayla(talep.Id, Admin);
        Assert.Equal((94_000m, 6_000m), (Bakiye(_a), Bakiye(_b)));
    }

    [Fact]
    public void PuanlanamayanGiseIslemi_OnayaDuser()
    {
        _analizci.Bozuk = true;
        Assert.Equal(OnayNedeni.PuanYok, CekmeTalebi(100m).Neden);
        _islemler.ParaCek(_a, 100m, "", Admin); // yönetici engele takılmaz
        Assert.Equal(99_900m, Bakiye(_a));
    }

    [Fact]
    public void BeklerkenBakiyeAzalirsa_TalepGecersizOlur()
    {
        var talep = CekmeTalebi(60_000m);
        _islemler.ParaCek(_a, 50_000m, "", Admin);

        Assert.Equal(TalepDurumu.Gecersiz, _onaylar.Onayla(talep.Id, Admin));
        Assert.Equal(50_000m, Bakiye(_a));
        Assert.Contains("Yetersiz bakiye", Assert.Single(_onaylar.Listele(Admin, TalepDurumu.Gecersiz)).KararNotu);
        Assert.DoesNotContain(_denetim.Listele(Simdi, Simdi), k => k.Olay == "Talep onaylandı");
    }

    [Fact]
    public void BeklerkenYeniNedenCikarsa_YeniKararIstenir()
    {
        var talep = CekmeTalebi(30_000m); // yalnızca limit
        _analizci.Esik = 20_000m;         // artık şüpheli de bulunuyor

        Assert.Throws<BankaException>(() => _onaylar.Onayla(talep.Id, Admin));
        Assert.Equal(100_000m, Bakiye(_a));
        Assert.Equal(OnayNedeni.Limit | OnayNedeni.Risk, Baglam.OnayTalepleri.Single().Neden);

        Assert.Equal(TalepDurumu.Onaylandi, _onaylar.Onayla(talep.Id, Admin)); // yönetici yeni nedeni görerek onayladı
        Assert.Equal(70_000m, Bakiye(_a));
    }

    [Fact]
    public void Reddedilen_ParaHareketiYapmaz_GerekceZorunlu()
    {
        var talep = CekmeTalebi(30_000m);
        Assert.Throws<GecersizGirdiException>(() => _onaylar.Reddet(talep.Id, Admin, " "));
        _onaylar.Reddet(talep.Id, Admin, "Kimlik doğrulanamadı");
        Assert.Throws<BankaException>(() => _onaylar.Onayla(talep.Id, Admin));
        Assert.Equal(100_000m, Bakiye(_a));
    }

    [Fact]
    public void GiseOnaylayamaz_YalnizcaKendiTalebiniGorur()
    {
        var talep = CekmeTalebi(30_000m);
        Assert.Throws<BankaException>(() => _onaylar.Onayla(talep.Id, Gise));

        var baskaGise = new Personel { AdSoyad = "Diğer Gişe", KullaniciAdi = "gise9", SubeId = Sube.Id };
        Baglam.Add(baskaGise);
        Baglam.SaveChanges();
        Assert.Single(_onaylar.Listele(Gise));
        Assert.Empty(_onaylar.Listele(baskaGise));
        Assert.Equal((1, 0), (_onaylar.BekleyenSayisi(Admin), _onaylar.BekleyenSayisi(baskaGise)));
    }

    [Fact]
    public void GunSonunda_BekleyenTalebinSuresiDolar()
    {
        var talep = CekmeTalebi(30_000m);
        Simdi = Simdi.AddDays(1);
        Assert.Throws<BankaException>(() => _onaylar.Onayla(talep.Id, Admin)); // eski gün kapanmadan karar verilemez
        new GunSonuServisi(Baglam, _isGunu, _denetim, gercekSaat: Saat).BuguneKadar(Admin);
        Assert.Equal(TalepDurumu.SuresiDoldu, Assert.Single(_onaylar.Listele(Admin)).Durum);
        Assert.Throws<BankaException>(() => _onaylar.Onayla(talep.Id, Admin));
        Assert.Equal(100_000m, Bakiye(_a));
    }

    [Fact]
    public void AyniTalep_BeklerkenIkinciKezOlusturulamaz()
    {
        CekmeTalebi(30_000m);
        Assert.Throws<BankaException>(() => CekmeTalebi(30_000m));
        CekmeTalebi(31_000m); // farklı tutar ayrı bir istektir
        Assert.Equal(2, _onaylar.BekleyenSayisi(Admin));
    }

    [Fact]
    public void BakiyeBaskaPenceredeDegistiyse_EskiBakiyeyleOnaylanmaz()
    {
        var talep = CekmeTalebi(60_000m);
        using (var diger = Vt.YeniBaglam()) // ikinci pencere 80.000 çeker, bu pencerenin belleği 100.000 sanır
        {
            diger.Hesaplar.Single(h => h.Iban == _a).ParaCek(80_000m, Simdi);
            diger.SaveChanges();
        }

        Assert.Throws<KayitDegistiException>(() => _onaylar.Onayla(talep.Id, Admin));
        Assert.Equal(20_000m, Bakiye(_a));
        Assert.Equal(TalepDurumu.Gecersiz, _onaylar.Onayla(talep.Id, Admin)); // güncel bakiyeyle yeniden: yetersiz
        Assert.Equal(20_000m, Bakiye(_a));
    }
}
