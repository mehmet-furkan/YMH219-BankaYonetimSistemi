using BankaYonetim.Data.Depolar;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.Entities.Musteriler;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Tests.Veri;

public class RepositoryTestleri : IDisposable
{
    private readonly TestVeritabani _vt = new();

    public void Dispose() => _vt.Dispose();

    private static BireyselMusteri OrnekMusteri(int subeId) => new()
    {
        MusteriNo = "M000001", Ad = "Deneme", Soyad = "Kişi", Tckn = "10000000146",
        Telefon = "05320000000", Eposta = "deneme@ornek.com", SubeId = subeId
    };

    private int SubeEkle()
    {
        using var b = _vt.YeniBaglam();
        var sube = new Sube { Ad = "Merkez", Il = "Ankara" };
        b.Subeler.Add(sube);
        b.SaveChanges();
        return sube.Id;
    }

    [Fact]
    public void Ekle_VeBul_TphTuruKorunur()
    {
        int subeId = SubeEkle();
        int id;
        using (var b = _vt.YeniBaglam())
        {
            var depo = new Repository<Musteri>(b);
            var m = OrnekMusteri(subeId);
            depo.Ekle(m);
            depo.Kaydet();
            id = m.Id;
        }

        using (var b = _vt.YeniBaglam())
        {
            var bulunan = new Repository<Musteri>(b).Bul(id);
            var bireysel = Assert.IsType<BireyselMusteri>(bulunan);
            Assert.Equal("Deneme Kişi", bireysel.GorunenAd);
        }
    }

    [Fact]
    public void Hesap_BakiyeVeAltTurKaydedilip_GeriOkunur()
    {
        int subeId = SubeEkle();
        using (var b = _vt.YeniBaglam())
        {
            var m = OrnekMusteri(subeId);
            var h = new VadeliHesap { Iban = "TR330006100519786457841326", VadeBitis = new(2027, 3, 1), FaizOrani = 0.42m, Musteri = m };
            h.ParaYatir(12_345.67m);
            b.Hesaplar.Add(h);
            b.SaveChanges();
        }

        using (var b = _vt.YeniBaglam())
        {
            var h = Assert.IsType<VadeliHesap>(b.Hesaplar.Single());
            Assert.Equal(12_345.67m, h.Bakiye);
            Assert.Equal(0.42m, h.FaizOrani);
            Assert.Equal(HesapDurumu.Aktif, h.Durum);
        }
    }

    [Fact]
    public void AyniIban_IkinciKezEklenemez()
    {
        int subeId = SubeEkle();
        using var b = _vt.YeniBaglam();
        var m = OrnekMusteri(subeId);
        b.Hesaplar.Add(new VadesizHesap { Iban = "TR330006100519786457841326", Musteri = m });
        b.Hesaplar.Add(new VadesizHesap { Iban = "TR330006100519786457841326", Musteri = m });
        Assert.Throws<DbUpdateException>(() => b.SaveChanges());
    }

    [Fact]
    public void HesabiOlanMusteri_Silinemez()
    {
        int subeId = SubeEkle();
        using (var b = _vt.YeniBaglam())
        {
            var m = OrnekMusteri(subeId);
            b.Hesaplar.Add(new VadesizHesap { Iban = "TR330006100519786457841326", Musteri = m });
            b.SaveChanges();
        }

        using (var b = _vt.YeniBaglam())
        {
            var depo = new Repository<Musteri>(b);
            depo.Sil(depo.Tumu().Single());
            Assert.Throws<DbUpdateException>(() => depo.Kaydet());
        }
    }

    [Fact]
    public void Ara_VeVarMi_KosulaGoreCalisir()
    {
        int subeId = SubeEkle();
        using var b = _vt.YeniBaglam();
        var depo = new Repository<Musteri>(b);
        depo.Ekle(OrnekMusteri(subeId));
        depo.Ekle(new KurumsalMusteri { MusteriNo = "M000002", Unvan = "Örnek Ltd.", VergiNo = "1234567890", SubeId = subeId });
        depo.Kaydet();

        Assert.Single(depo.Ara(m => m is KurumsalMusteri));
        Assert.True(depo.VarMi(m => m.MusteriNo == "M000002"));
        Assert.False(depo.VarMi(m => m.MusteriNo == "M999999"));
    }
}
