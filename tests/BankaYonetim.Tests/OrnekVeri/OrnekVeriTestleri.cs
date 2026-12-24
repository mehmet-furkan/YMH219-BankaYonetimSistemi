using BankaYonetim.Business;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Data;
using BankaYonetim.Data.OrnekVeri;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Musteriler;
using BankaYonetim.Tests.Veri;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Tests.OrnekVeri;

/// <summary>
/// Örnek veri bir kez yüklenip bütün testlerde paylaşılır (PBKDF2 ve 3.000 işlem zaman aldığı için).
/// Testler yalnızca okur, veriyi değiştirmez.
/// </summary>
public sealed class OrnekVeriOrtami : IDisposable
{
    public static readonly DateTime Bugun = new(2026, 12, 15);
    public readonly TestVeritabani Vt = new();
    public readonly bool Yuklendi;

    public OrnekVeriOrtami()
    {
        using var baglam = Vt.YeniBaglam();
        Yuklendi = VeritabaniHazirlayici.Hazirla(baglam, Bugun);
    }

    public void Dispose() => Vt.Dispose();
}

public class OrnekVeriTestleri : IClassFixture<OrnekVeriOrtami>
{
    private readonly OrnekVeriOrtami _ortam;
    private readonly BankaDbContext _baglam;

    public OrnekVeriTestleri(OrnekVeriOrtami ortam)
    {
        _ortam = ortam;
        _baglam = ortam.Vt.YeniBaglam();
    }

    [Fact]
    public void Hazirla_BosVeritabanina_BeklenenMiktardaVeriYukler()
    {
        Assert.True(_ortam.Yuklendi);
        Assert.Equal(3, _baglam.Subeler.Count());
        Assert.Equal(6, _baglam.Personeller.Count());
        Assert.Equal(1, _baglam.Personeller.Count(p => p.Rol == RolTipi.Admin));
        Assert.Equal(40, _baglam.Musteriler.Count());
        Assert.InRange(_baglam.Hesaplar.Count(), 60, 80);
        Assert.InRange(_baglam.Islemler.Count(), 2_500, 3_500);
    }

    [Fact]
    public void Hazirla_DoluVeritabaninaIkinciKezYuklemez()
    {
        int once = _baglam.Islemler.Count();
        bool yuklendi = VeritabaniHazirlayici.Hazirla(_baglam, OrnekVeriOrtami.Bugun);
        Assert.False(yuklendi);
        Assert.Equal(once, _baglam.Islemler.Count());
    }

    [Fact]
    public void TcknVeIbanlarGecerliVeBenzersiz()
    {
        var tcknler = _baglam.Musteriler.OfType<BireyselMusteri>().Select(m => m.Tckn).ToList();
        Assert.All(tcknler, t => Assert.True(KimlikDogrulayici.TcknGecerliMi(t), t));
        Assert.Equal(tcknler.Count, tcknler.Distinct().Count());

        var ibanlar = _baglam.Hesaplar.Select(h => h.Iban).ToList();
        Assert.All(ibanlar, i => Assert.True(IbanYardimcisi.GecerliMi(i), i));
        Assert.All(ibanlar, i => Assert.Equal(HesapServisi.BankaKodu, i.Substring(4, 5)));
        Assert.Equal(ibanlar.Count, ibanlar.Distinct().Count());
    }

    [Fact]
    public void HerHesabinBakiyesi_IslemlerininToplaminaEsittir()
    {
        var hesaplar = _baglam.Hesaplar.Include(h => h.Islemler).ToList();
        foreach (var h in hesaplar)
        {
            decimal toplam = h.Islemler.Sum(i => i.GirisMi ? i.Tutar : -i.Tutar);
            Assert.Equal(h.Bakiye, toplam);
            Assert.True(h.Bakiye >= 0, h.Iban);
        }
    }

    [Fact]
    public void IslemlerSonAltiAydaVeBugundenOnce()
    {
        var tarihler = _baglam.Islemler.Where(i => i.Aciklama != "Hesap açılışı").Select(i => i.Tarih).ToList();
        Assert.All(tarihler, t => Assert.InRange(t, OrnekVeriOrtami.Bugun.AddMonths(-6), OrnekVeriOrtami.Bugun));
    }

    [Fact]
    public void SupheliKaliplarEtiketlidirVeAzinliktadir()
    {
        var etiketler = _baglam.Islemler.Where(i => !i.Otomatik).Select(i => i.EgitimEtiketi).ToList();
        Assert.All(etiketler, e => Assert.NotNull(e));
        int supheli = etiketler.Count(e => e == true);
        double oran = (double)supheli / etiketler.Count;
        Assert.InRange(oran, 0.01, 0.10);

        // Gece yarısı kalıbı da veride bulunmalı.
        Assert.Contains(_baglam.Islemler.Where(i => i.EgitimEtiketi == true).ToList(), i => i.Tarih.Hour < 5);
    }

    [Fact]
    public void AyniTohumAyniVeriyiUretir()
    {
        using var ikinci = new TestVeritabani();
        using var baglam2 = ikinci.YeniBaglam();
        VeritabaniHazirlayici.Hazirla(baglam2, OrnekVeriOrtami.Bugun);

        Assert.Equal(Ozet(_baglam), Ozet(baglam2));
    }

    [Fact]
    public void DemoKullanicilariGirisYapabilir()
    {
        var kimlik = new KimlikServisi(_baglam);
        Assert.True(kimlik.GirisYap("admin", OrnekVeriYukleyici.DemoAdminParolasi).AdminMi);
        Assert.False(kimlik.GirisYap("gise1", OrnekVeriYukleyici.DemoGiseParolasi).AdminMi);
    }

    private static string Ozet(BankaDbContext b) =>
        string.Join("|", b.Hesaplar.OrderBy(h => h.Iban).ToList().Select(h => $"{h.Iban}:{h.Bakiye:F2}"))
        + "#" + b.Islemler.Count();
}
