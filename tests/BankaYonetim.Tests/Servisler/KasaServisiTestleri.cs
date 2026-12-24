using BankaYonetim.Business.GunSonu;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Tests.Servisler;

public class KasaServisiTestleri : ServisTestTabani
{
    private readonly IsGunuServisi _isGunu;
    private readonly DenetimServisi _denetim;
    private readonly KasaServisi _kasa;
    private readonly HesapServisi _hesaplar;
    private readonly IslemServisi _islemler;
    private readonly int _musteri;

    public KasaServisiTestleri()
    {
        IsGunuServisi.IlkGunuAc(Baglam, Simdi);
        _isGunu = new IsGunuServisi(Baglam, Saat);
        _denetim = new DenetimServisi(Baglam, _isGunu, Saat) { Kullanici = Admin };
        _kasa = new KasaServisi(Baglam, _isGunu, _denetim);
        _hesaplar = new HesapServisi(Baglam, isGunu: _isGunu, denetim: _denetim, kasa: _kasa);
        _islemler = new IslemServisi(Baglam, isGunu: _isGunu, denetim: _denetim, kasa: _kasa);
        _musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
    }

    private static Dictionary<ParaBirimi, decimal> Tutar(decimal tl, decimal usd = 0, decimal eur = 0) =>
        new() { [ParaBirimi.TRY] = tl, [ParaBirimi.USD] = usd, [ParaBirimi.EUR] = eur };

    private KasaBakiyesi Bakiye(int oturum, ParaBirimi birim)
    {
        using var b = Vt.YeniBaglam();
        return b.KasaOturumlari.Include(k => k.Bakiyeler).Single(k => k.Id == oturum).Bakiyeler.Single(x => x.ParaBirimi == birim);
    }

    [Fact]
    public void NakitIslemler_KasayiDegistirir_HavaleDegistirmez()
    {
        var kasa = _kasa.Ac(Gise, Tutar(1_000m, usd: 50m));
        var a = _hesaplar.VadesizAc(_musteri, Gise, 100m);     // +100
        var b = _hesaplar.VadesizAc(_musteri, Gise);
        _islemler.Havale(a.Iban, b.Iban, 30m, "", Gise);       // kasa değişmez
        var cekme = _islemler.ParaCek(a.Iban, 20m, "", Gise);  // -20
        var usd = _hesaplar.DovizAc(_musteri, Gise, ParaBirimi.USD, 10m);
        _islemler.ParaCek(usd.Iban, 4m, "", Gise);

        Assert.Equal(1_080m, Bakiye(kasa.Id, ParaBirimi.TRY).Beklenen);
        Assert.Equal(56m, Bakiye(kasa.Id, ParaBirimi.USD).Beklenen);
        Assert.Equal(0m, Bakiye(kasa.Id, ParaBirimi.EUR).Beklenen);
        Assert.Equal(kasa.Id, cekme.KasaOturumuId);
    }

    [Fact]
    public void KasaKapaliyken_NakitIslemYapilamaz_HesapDegismez()
    {
        var hata = Assert.Throws<KasaException>(() => _hesaplar.VadesizAc(_musteri, Gise, 100m));
        Assert.Contains(Gise.AdSoyad, hata.Message);
        var a = _hesaplar.VadesizAc(_musteri, Gise); // parasız açılış nakit değildir
        Assert.Throws<KasaException>(() => _islemler.ParaYatir(a.Iban, 100m, "", Gise));
        using var b = Vt.YeniBaglam();
        Assert.Equal(0m, b.Hesaplar.Single().Bakiye);
        Assert.Empty(b.Islemler);
    }

    [Fact]
    public void KasadaParaYetmezse_CekmeYapilamaz()
    {
        var kasa = _kasa.Ac(Gise, Tutar(0m));
        var a = _hesaplar.VadesizAc(_musteri, Gise, 500m);
        _kasa.Kapat(kasa.Id, Tutar(500m), "", Gise);
        var yeni = _kasa.Ac(Gise, Tutar(100m));
        Assert.Throws<KasaException>(() => _islemler.ParaCek(a.Iban, 200m, "", Gise));
        using var b = Vt.YeniBaglam();
        Assert.Equal(500m, b.Hesaplar.Single().Bakiye);
        Assert.Equal(100m, Bakiye(yeni.Id, ParaBirimi.TRY).Beklenen);
    }

    [Fact]
    public void Kapanista_FarkVarsaAciklamaZorunlu()
    {
        var kasa = _kasa.Ac(Gise, Tutar(1_000m));
        Assert.Throws<GecersizGirdiException>(() => _kasa.Kapat(kasa.Id, Tutar(800m), " ", Gise));
        Assert.True(_kasa.AcikKasa(Gise.Id) is { Acik: true });

        _kasa.Kapat(kasa.Id, Tutar(800m), "Bozuk para eksik", Gise);
        Assert.Equal(-200m, Bakiye(kasa.Id, ParaBirimi.TRY).Fark);
        Assert.Throws<KasaException>(() => _kasa.Kapat(kasa.Id, Tutar(1_000m), "", Gise));
        Assert.Contains(_denetim.Listele(Simdi, Simdi), k => k.Olay == "Kasa kapatıldı" && k.Aciklama.Contains("-200,00 TRY"));
    }

    [Fact]
    public void IkinciKasaAcilamaz_BaskasininKasasiniYalnizcaYoneticiKapatir()
    {
        var kasa = _kasa.Ac(Gise, Tutar(10m));
        Assert.Throws<KasaException>(() => _kasa.Ac(Gise, Tutar(10m)));

        var admininki = _kasa.Ac(Admin, Tutar(5m));
        Assert.Throws<BankaException>(() => _kasa.Kapat(admininki.Id, Tutar(5m), "", Gise));
        _kasa.Kapat(kasa.Id, Tutar(10m), "", Admin);
        Assert.Null(_kasa.AcikKasa(Gise.Id));
        Assert.Equal(3, _kasa.Listele(Gise).Count);  // kendi kasası, üç para birimi
        Assert.Equal(6, _kasa.Listele(Admin).Count);
    }

    [Fact]
    public void AcikKasaVarken_GunKapanmaz()
    {
        var kasa = _kasa.Ac(Gise, Tutar(10m));
        var gunSonu = new GunSonuServisi(Baglam, _isGunu, _denetim, gercekSaat: Saat);
        Simdi = Simdi.AddDays(1);
        var hata = Assert.Throws<BankaException>(() => gunSonu.BuguneKadar(Admin));
        Assert.Contains(Gise.AdSoyad, hata.Message);

        _kasa.Kapat(kasa.Id, Tutar(10m), "", Admin); // gün geride olsa da kasa kapatılabilir
        gunSonu.BuguneKadar(Admin);
        Assert.Equal(Simdi.Date, _isGunu.Bugun);
    }

    [Fact]
    public void OnaylananCekme_IsteyenGiseninKasasindanCikar()
    {
        _kasa.Ac(Admin, Tutar(0m));
        var kasa = _kasa.Ac(Gise, Tutar(0m));
        var a = _hesaplar.VadesizAc(_musteri, Gise, 90_000m, gunlukLimit: 1_000m);
        var onaylar = new OnayServisi(Baglam, _islemler, _isGunu, _denetim);
        var hata = Assert.ThrowsAny<OnayGerekliException>(() => _islemler.ParaCek(a.Iban, 40_000m, "", Gise));
        var talep = onaylar.CekmeIste(a.Iban, 40_000m, "", Gise, hata);
        Assert.Equal(90_000m, Bakiye(kasa.Id, ParaBirimi.TRY).Beklenen);

        _kasa.Kapat(kasa.Id, Tutar(90_000m), "", Gise);
        Assert.Throws<KasaException>(() => onaylar.Onayla(talep.Id, Admin)); // kasa kapalı: talep beklemeye devam eder
        Assert.Equal(1, onaylar.BekleyenSayisi(Admin));

        var yeni = _kasa.Ac(Gise, Tutar(90_000m));
        Assert.Equal(TalepDurumu.Onaylandi, onaylar.Onayla(talep.Id, Admin));
        Assert.Equal(50_000m, Bakiye(yeni.Id, ParaBirimi.TRY).Beklenen);
    }
}
