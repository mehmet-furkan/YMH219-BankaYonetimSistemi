using BankaYonetim.Business;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Entities;
using BankaYonetim.Tests.OrnekVeri;
using BankaYonetim.Tests.Servisler;
using BankaYonetim.Tests.Veri;

namespace BankaYonetim.Tests.YapayZeka;

/// <summary>İşlem servisi ile puanlamanın bağlantısı; ML.NET yerine sahte analizci kullanılır.</summary>
public class IslemPuanlamaTestleri : ServisTestTabani
{
    private sealed class SahteAnalizci : IRiskAnalizcisi
    {
        public List<RiskOzellikleri> Gelenler { get; } = [];
        public RiskSonucu Analiz(RiskOzellikleri o)
        {
            Gelenler.Add(o);
            return o.Tutar >= 10_000 ? new(90, ["Tutar yüksek", "İkinci neden"]) : new(5, []);
        }
    }

    [Fact]
    public void YeniIslemler_PuanlanarakKaydedilir()
    {
        var sahte = new SahteAnalizci();
        var hesaplar = new HesapServisi(Baglam, Saat);
        var islemler = new IslemServisi(Baglam, Saat, new RiskServisi(Baglam, sahte));
        int musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        var a = hesaplar.VadesizAc(musteri, Gise, 40_000m);
        var b = hesaplar.VadesizAc(musteri, Gise);

        Simdi = Simdi.AddMinutes(10);
        var cekme = islemler.ParaCek(a.Iban, 1_000m, "", Gise);
        Simdi = Simdi.AddMinutes(10);
        var (giden, _) = islemler.Havale(a.Iban, b.Iban, 20_000m, "", Admin); // şüpheli işlemi gişe onaysız yapamaz

        using var taze = Vt.YeniBaglam();
        Assert.Equal(5, taze.Islemler.Find(cekme.Id)!.RiskPuani);
        var kayit = taze.Islemler.Find(giden.Id)!;
        Assert.True(kayit.SupheliMi);
        Assert.Equal("Tutar yüksek; İkinci neden", kayit.RiskNedeni);

        // Havale puanlanırken önceki çekim görülmeli, havalenin kendisi geçmişe karışmamalı.
        var havaleOzellikleri = sahte.Gelenler.Single(o => o.GidenHavaleMi == 1);
        Assert.Equal(1f, havaleOzellikleri.Son1SaatCikis);
        Assert.Equal(1f, havaleOzellikleri.IlkKezAlici);
        Assert.Equal(20_000f / 39_000f, havaleOzellikleri.BakiyeOrani, 3);
    }
}

/// <summary>Puanlama hata verirse program durmaz: yönetici işlemi yapabilir (gişeninki onaya düşer, bkz. OnayServisiTestleri).</summary>
public class PuanlamaHatasiTestleri : ServisTestTabani
{
    private sealed class BozukAnalizci : IRiskAnalizcisi
    {
        public RiskSonucu Analiz(RiskOzellikleri o) => throw new InvalidOperationException("model hatası");
    }

    [Fact]
    public void PuanlamaHataVerirse_IslemYineKaydedilir()
    {
        var hesaplar = new HesapServisi(Baglam, Saat);
        int musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        var a = hesaplar.VadesizAc(musteri, Gise, 1_000m);

        var islem = new IslemServisi(Baglam, Saat, new RiskServisi(Baglam, new BozukAnalizci())).ParaCek(a.Iban, 400m, "", Admin);

        using var taze = Vt.YeniBaglam();
        Assert.Equal(600m, taze.Hesaplar.Find(a.Id)!.Bakiye);
        Assert.Equal(0, taze.Islemler.Find(islem.Id)!.RiskPuani);
    }
}

/// <summary>Gerçek modelle uçtan uca: örnek veri → eğitim → kayıt → geçmişin puanlanması.</summary>
public class RiskServisiTestleri
{
    [Fact]
    public void Hazirla_ModeliEgitirGecmisiPuanlar_SonraDosyadanYukler()
    {
        string yol = Path.Combine(Path.GetTempPath(), $"risk-{Guid.NewGuid():N}.zip");
        try
        {
            using var vt = new TestVeritabani();
            using var baglam = vt.YeniBaglam();
            VeritabaniHazirlayici.Hazirla(baglam, OrnekVeriOrtami.Bugun);

            Assert.True(new RiskServisi(baglam, yol).Hazirla());
            Assert.True(File.Exists(yol));

            using (var taze = vt.YeniBaglam())
            {
                var supheliler = taze.Islemler.Where(i => i.RiskPuani >= Islem.SupheliEsigi).ToList();
                Assert.InRange(supheliler.Count, 50, 200);
                Assert.All(supheliler, i => Assert.NotEqual("", i.RiskNedeni));
            }

            Assert.False(new RiskServisi(baglam, yol).Hazirla()); // ikinci açılış: yalnızca yüklenir

            File.WriteAllText(yol, "bozuk dosya");
            Assert.True(new RiskServisi(baglam, yol).Hazirla());  // bozuk model yeniden eğitilir
        }
        finally
        {
            File.Delete(yol);
        }
    }

    [Fact]
    public void YenidenEgit_PersonelKararlariniDogruCevapSayar()
    {
        string yol = Path.Combine(Path.GetTempPath(), $"risk-{Guid.NewGuid():N}.zip");
        try
        {
            using var vt = new TestVeritabani();
            using var baglam = vt.YeniBaglam();
            VeritabaniHazirlayici.Hazirla(baglam, OrnekVeriOrtami.Bugun);

            int etiketli = baglam.Islemler.Count(i => i.EgitimEtiketi == true);
            baglam.Islemler.First(i => i.EgitimEtiketi == true).IncelemeDurumu = IncelemeDurumu.Temiz;
            var etiketsiz = baglam.Islemler.Where(i => i.EgitimEtiketi == false).Take(3).ToList();
            etiketsiz[0].EgitimEtiketi = null;                                  // incelenmemiş yeni işlem: eğitime girmez
            (etiketsiz[1].EgitimEtiketi, etiketsiz[1].IncelemeDurumu) = (null, IncelemeDurumu.Supheli);
            (etiketsiz[2].EgitimEtiketi, etiketsiz[2].IncelemeDurumu) = (null, IncelemeDurumu.Supheli);
            baglam.SaveChanges();

            var sonuc = new RiskServisi(baglam, yol).YenidenEgit();

            Assert.Equal(baglam.Islemler.Count(i => !i.Otomatik) - 1, sonuc.IslemSayisi); // programın kendi kayıtları eğitime girmez
            Assert.Equal(etiketli - 1 + 2, sonuc.SupheliSayisi);
        }
        finally
        {
            File.Delete(yol);
        }
    }
}
