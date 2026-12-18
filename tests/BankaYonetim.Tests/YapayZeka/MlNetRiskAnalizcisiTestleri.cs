using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Entities;
using BankaYonetim.Tests.OrnekVeri;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace BankaYonetim.Tests.YapayZeka;

/// <summary>Model örnek veriyle bir kez eğitilir, bütün testler aynı modeli kullanır.</summary>
public sealed class EgitilmisModelOrtami : IDisposable
{
    private readonly OrnekVeriOrtami _veri = new();
    public MlNetRiskAnalizcisi Analizci { get; }
    public EgitimSonucu Sonuc { get; }
    public IReadOnlyList<(Islem Islem, RiskOzellikleri Ozellikler)> Islemler { get; }

    public EgitilmisModelOrtami()
    {
        using var baglam = _veri.Vt.YeniBaglam();
        Islemler = OzellikCikarici.TopluCikar(baglam.Islemler.Include(i => i.Hesap).ToList());
        (Analizci, Sonuc) = MlNetRiskAnalizcisi.Egit(Islemler
            .Select(i => new EgitimOrnegi(i.Ozellikler, i.Islem.EgitimEtiketi == true, i.Islem.Hesap!.MusteriId))
            .ToList());
    }

    public void Dispose() => _veri.Dispose();
}

public class MlNetRiskAnalizcisiTestleri(EgitilmisModelOrtami ortam, ITestOutputHelper cikti)
    : IClassFixture<EgitilmisModelOrtami>
{
    private static readonly RiskOzellikleri OlaganCekim = new()
    {
        Tutar = 1_200, OrtalamaOrani = 0.4f, BakiyeOrani = 0.04f, Saat = 13.5f, HesapYasi = 700, CikisMi = 1
    };

    private static readonly RiskOzellikleri GeceBuyukCekim = OlaganCekim with
    {
        Tutar = 60_000, OrtalamaOrani = 12, BakiyeOrani = 0.8f, Saat = 3
    };

    private static readonly RiskOzellikleri ZincirHavale = OlaganCekim with
    {
        Tutar = 4_000, OrtalamaOrani = 0.8f, BakiyeOrani = 0.1f, Son1SaatCikis = 5, Son24SaatCikis = 5,
        IlkKezAlici = 1, GidenHavaleMi = 1
    };

    private static readonly RiskOzellikleri YeniHesaptanCikis = OlaganCekim with
    {
        Tutar = 130_000, OrtalamaOrani = 10, BakiyeOrani = 0.95f, HesapYasi = 1.5f, IlkKezAlici = 1, GidenHavaleMi = 1
    };

    [Fact]
    public void OlaganCekim_SupheliSayilmaz()
    {
        var sonuc = ortam.Analizci.Analiz(OlaganCekim);
        Assert.InRange(sonuc.Puan, 0, 20);
        Assert.Empty(sonuc.Nedenler);
    }

    [Fact]
    public void GeceBuyukCekim_SupheliVeNedenliDoner()
    {
        var sonuc = ortam.Analizci.Analiz(GeceBuyukCekim);
        cikti.WriteLine($"{sonuc.Puan}: {string.Join("; ", sonuc.Nedenler)}");
        Assert.InRange(sonuc.Puan, Islem.SupheliEsigi, 100);
        Assert.InRange(sonuc.Nedenler.Count, 1, 3);
        Assert.Contains("Olağan dışı saat: 03:00", sonuc.Nedenler);

        // Saat kesirli tutulur; dakika aşağı kesilip 02:04 yazılmamalı.
        var gece = ortam.Analizci.Analiz(GeceBuyukCekim with { Saat = 2 + 5 / 60f });
        Assert.Contains("Olağan dışı saat: 02:05", gece.Nedenler);
    }

    [Fact]
    public void HizliHavaleZinciri_Supheli()
    {
        var sonuc = ortam.Analizci.Analiz(ZincirHavale);
        cikti.WriteLine($"{sonuc.Puan}: {string.Join("; ", sonuc.Nedenler)}");
        Assert.InRange(sonuc.Puan, Islem.SupheliEsigi, 100);
        Assert.Contains("Aynı hesaptan son 1 saatte 5 çıkış daha var", sonuc.Nedenler);
        Assert.DoesNotContain(sonuc.Nedenler, n => n.Contains("Bakiyenin")); // %10 olağan, neden yazılmaz
    }

    [Fact]
    public void YeniHesaptanBuyukCikis_Supheli()
    {
        var sonuc = ortam.Analizci.Analiz(YeniHesaptanCikis);
        cikti.WriteLine($"{sonuc.Puan}: {string.Join("; ", sonuc.Nedenler)}");
        Assert.InRange(sonuc.Puan, Islem.SupheliEsigi, 100);
    }

    [Fact]
    public void GorulmemisMusterilerde_BasariKabulEdilebilir()
    {
        var s = ortam.Sonuc;
        cikti.WriteLine($"{s.IslemSayisi} işlem, {s.SupheliSayisi} şüpheli, yakalama {s.Yakalama:P0}, kesinlik {s.Kesinlik:P0}");
        Assert.True(s.Yakalama >= 0.5, $"Yakalama {s.Yakalama:P0}");
        Assert.True(s.Kesinlik >= 0.7, $"Kesinlik {s.Kesinlik:P0}");
    }

    [Fact]
    public void KaydedilenModel_YuklenenceAyniPuaniVerir()
    {
        string yol = Path.Combine(Path.GetTempPath(), $"risk-{Guid.NewGuid():N}.zip");
        try
        {
            ortam.Analizci.Kaydet(yol);
            var yuklenen = MlNetRiskAnalizcisi.Yukle(yol);
            Assert.Equal(ortam.Analizci.Analiz(GeceBuyukCekim).Puan, yuklenen.Analiz(GeceBuyukCekim).Puan);
            Assert.Equal(ortam.Analizci.Analiz(OlaganCekim).Puan, yuklenen.Analiz(OlaganCekim).Puan);
        }
        finally
        {
            File.Delete(yol);
        }
    }

    [Fact]
    public void TekSinifliVeriyleEgitim_Reddedilir()
    {
        var hepsiOlagan = Enumerable.Range(0, 20).Select(i => new EgitimOrnegi(OlaganCekim, false, i)).ToList();
        Assert.Throws<InvalidOperationException>(() => MlNetRiskAnalizcisi.Egit(hepsiOlagan));
    }
}
