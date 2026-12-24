using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Tests.Servisler;

public class HesapServisiTestleri : ServisTestTabani
{
    private readonly HesapServisi _hesaplar;
    private readonly int _musteriId;

    public HesapServisiTestleri()
    {
        _hesaplar = new HesapServisi(Baglam, Saat);
        _musteriId = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
    }

    [Fact]
    public void HesapAc_GecerliVeArtanIbanUretir()
    {
        var h1 = _hesaplar.VadesizAc(_musteriId, Gise);
        var h2 = _hesaplar.DovizAc(_musteriId, Gise, ParaBirimi.EUR);

        Assert.True(IbanYardimcisi.GecerliMi(h1.Iban));
        Assert.True(IbanYardimcisi.GecerliMi(h2.Iban));
        Assert.EndsWith("0000000000000001", h1.Iban);
        Assert.EndsWith("0000000000000002", h2.Iban);
        Assert.Equal("00999", h1.Iban.Substring(4, 5));
    }

    [Fact]
    public void IlkYatirma_BakiyeyeVeIslemKaydinaYansir()
    {
        var h = _hesaplar.VadesizAc(_musteriId, Gise, ilkYatirma: 1_500m);

        using var b = Vt.YeniBaglam();
        Assert.Equal(1_500m, b.Hesaplar.Single().Bakiye);
        var islem = b.Islemler.Single();
        Assert.Equal(IslemTuru.Yatirma, islem.Tur);
        Assert.Equal(h.Id, islem.HesapId);
        Assert.Equal(Gise.Id, islem.PersonelId);
    }

    [Fact]
    public void DovizHesabi_TlOlamaz()
    {
        Assert.Throws<GecersizGirdiException>(() => _hesaplar.DovizAc(_musteriId, Gise, ParaBirimi.TRY));
    }

    [Fact]
    public void VadeliHesap_GecmisVadeyleAcilamaz()
    {
        Assert.Throws<GecersizGirdiException>(() => _hesaplar.VadeliAc(_musteriId, Gise, Simdi.AddDays(-1), 0.40m, 10_000m));
        Assert.Throws<GecersizGirdiException>(() => _hesaplar.VadeliAc(_musteriId, Gise, Simdi.AddMonths(3), 0.40m, 0m));
        var h = _hesaplar.VadeliAc(_musteriId, Gise, Simdi.AddMonths(3), 0.40m, 10_000m);
        Assert.Equal(10_000m, h.Bakiye);
    }

    [Fact]
    public void BakiyesiOlanHesap_Kapatilamaz_SifirsaKapanir()
    {
        var dolu = _hesaplar.VadesizAc(_musteriId, Gise, ilkYatirma: 100m);
        var bos = _hesaplar.VadesizAc(_musteriId, Gise);

        Assert.Throws<GecersizGirdiException>(() => _hesaplar.Kapat(dolu.Id));
        _hesaplar.Kapat(bos.Id);

        using var b = Vt.YeniBaglam();
        Assert.Equal(HesapDurumu.Aktif, b.Hesaplar.Find(dolu.Id)!.Durum);
        Assert.Equal(HesapDurumu.Kapali, b.Hesaplar.Find(bos.Id)!.Durum);
    }

    [Fact]
    public void PasifMusteriye_HesapAcilamaz()
    {
        Baglam.Musteriler.Find(_musteriId)!.Aktif = false;
        Baglam.SaveChanges();
        Assert.Throws<BankaException>(() => _hesaplar.VadesizAc(_musteriId, Gise));
    }

    [Fact]
    public void MusteriHesaplari_VeIbanIleBul()
    {
        var h = _hesaplar.VadesizAc(_musteriId, Gise);
        _hesaplar.DovizAc(_musteriId, Gise, ParaBirimi.USD);

        Assert.Equal(2, _hesaplar.MusteriHesaplari(_musteriId).Count);
        Assert.Equal(h.Id, _hesaplar.IbanIleBul(IbanYardimcisi.Bicimle(h.Iban))!.Id);
    }
}
