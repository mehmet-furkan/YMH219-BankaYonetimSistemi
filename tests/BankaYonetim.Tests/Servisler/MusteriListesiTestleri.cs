using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Tests.Servisler;

/// <summary>Müşteri listesi ekranının kullandığı MusteriServisi.Listele testleri.</summary>
public class MusteriListesiTestleri : ServisTestTabani
{
    private readonly MusteriServisi _musteriler;
    private readonly HesapServisi _hesaplar;

    public MusteriListesiTestleri()
    {
        _musteriler = new MusteriServisi(Baglam, Saat);
        _hesaplar = new HesapServisi(Baglam, Saat);
    }

    private KurumsalMusteri YeniKurumsal() => new()
    {
        Unvan = "Deneme Yazılım A.Ş.", VergiNo = "1234567890", Telefon = "05321112233",
        Eposta = "bilgi@ornek.com", SubeId = Sube.Id
    };

    [Fact]
    public void Listele_TurSuzgeci_YalnizcaSecilenTuruGetirir()
    {
        _musteriler.Ekle(YeniBireysel(1));
        _musteriler.Ekle(YeniBireysel(2));
        _musteriler.Ekle(YeniKurumsal());

        Assert.Equal(3, _musteriler.Listele(null).Count);
        Assert.Equal(2, _musteriler.Listele(null, MusteriTuruSecimi.Bireysel).Count);
        var kurumsal = Assert.Single(_musteriler.Listele(null, MusteriTuruSecimi.Kurumsal));
        Assert.Equal("Kurumsal", kurumsal.Tur);
        Assert.Equal("Deneme Yazılım A.Ş.", kurumsal.AdUnvan);
    }

    [Fact]
    public void Listele_AramaMetni_TurkceHarfDuyarsizBulur()
    {
        _musteriler.Ekle(YeniKurumsal());
        _musteriler.Ekle(YeniBireysel(1));

        // "YAZILIM" büyük harfle yazılsa da Türkçe kurallarla "yazılım" ile eşleşmeli.
        var satir = Assert.Single(_musteriler.Listele("YAZILIM"));
        Assert.Equal("1234567890", satir.KimlikNo);
    }

    [Fact]
    public void Listele_SatirdaSubeVeHesaplarGorunur()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        _hesaplar.VadesizAc(m.Id, Gise, ilkYatirma: 1_500m);
        _hesaplar.DovizAc(m.Id, Gise, ParaBirimi.USD, ilkYatirma: 200m);

        var satir = Assert.Single(_musteriler.Listele(null));
        Assert.Equal("Merkez", satir.Sube);
        Assert.Equal(2, satir.HesapSayisi);
        Assert.Equal(2, satir.Hesaplar.Count);
        // Döviz bakiyesi kur olmadığı için TL toplamına eklenmez.
        Assert.Equal(1_500m, satir.ToplamTlBakiye);
        // IBAN dörtlü gruplar hâlinde gösterilir: "TRxx xxxx ...".
        Assert.Equal(' ', satir.Hesaplar[0].Iban[4]);
        Assert.Equal("Aktif", satir.Hesaplar[0].Durum);
    }

    [Fact]
    public void Listele_KapaliHesapSayilmazAmaListedeGorunur()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        _hesaplar.VadesizAc(m.Id, Gise, ilkYatirma: 100m);
        var bos = _hesaplar.VadesizAc(m.Id, Gise);
        _hesaplar.Kapat(bos.Id);

        var satir = Assert.Single(_musteriler.Listele(null));
        Assert.Equal(1, satir.HesapSayisi);
        Assert.Equal(2, satir.Hesaplar.Count);
        Assert.Contains(satir.Hesaplar, h => h.Durum == "Kapalı");
    }

    [Fact]
    public void Listele_PasifMusteri_IstenmedikceGelmez()
    {
        var m = _musteriler.Ekle(YeniBireysel(1));
        _musteriler.Sil(m.Id); // hesabı yok, silinir
        var p = _musteriler.Ekle(YeniBireysel(2));
        p.Aktif = false;
        _musteriler.Guncelle(p);

        Assert.Empty(_musteriler.Listele(null));
        var satir = Assert.Single(_musteriler.Listele(null, pasifleriDeGetir: true));
        Assert.False(satir.Aktif);
    }
}
