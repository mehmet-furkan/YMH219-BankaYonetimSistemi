using BankaYonetim.Business.GunSonu;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Tests.Servisler;

/// <summary>Kasa, hesap, iptal ve kredi servisleri gerçekteki gibi birlikte kurulur.</summary>
public abstract class SubeTestTabani : ServisTestTabani
{
    protected readonly IsGunuServisi IsGunu;
    protected readonly DenetimServisi Denetim;
    protected readonly KasaServisi Kasa;
    protected readonly HesapServisi Hesaplar;
    protected readonly IslemServisi Islemler;
    protected readonly GunSonuServisi GunSonu;
    protected readonly KasaOturumu GiseKasasi;
    protected readonly int Musteri;

    protected SubeTestTabani()
    {
        IsGunuServisi.IlkGunuAc(Baglam, Simdi);
        IsGunu = new IsGunuServisi(Baglam, Saat);
        Denetim = new DenetimServisi(Baglam, IsGunu, Saat) { Kullanici = Admin };
        Kasa = new KasaServisi(Baglam, IsGunu, Denetim);
        Hesaplar = new HesapServisi(Baglam, isGunu: IsGunu, denetim: Denetim, kasa: Kasa);
        Islemler = new IslemServisi(Baglam, isGunu: IsGunu, denetim: Denetim, kasa: Kasa);
        GunSonu = new GunSonuServisi(Baglam, IsGunu, Denetim, gercekSaat: Saat);
        Musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
        GiseKasasi = KasaAc();
    }

    protected KasaOturumu KasaAc() =>
        Kasa.Ac(Gise, new Dictionary<ParaBirimi, decimal> { [ParaBirimi.TRY] = 1_000_000m });

    protected void KasaKapat()
    {
        if (Kasa.AcikKasa(Gise.Id) is { } k)
            Kasa.Kapat(k.Id, k.Bakiyeler.ToDictionary(b => b.ParaBirimi, b => b.Beklenen), "", Gise);
    }

    /// <summary>Kasayı kapatıp gün sonlarını çalıştırarak verilen tarihe gelir.</summary>
    protected void GunuGetir(DateTime tarih)
    {
        KasaKapat();
        Simdi = tarih.Date.AddHours(10);
        GunSonu.BuguneKadar(Admin);
    }

    protected decimal Bakiye(int hesapId)
    {
        using var b = Vt.YeniBaglam();
        return b.Hesaplar.Single(h => h.Id == hesapId).Bakiye;
    }

    protected decimal KasaTl()
    {
        using var b = Vt.YeniBaglam();
        return b.KasaOturumlari.Include(k => k.Bakiyeler).Single(k => k.Id == GiseKasasi.Id)
            .Bakiyeler.Single(x => x.ParaBirimi == ParaBirimi.TRY).Beklenen;
    }

    /// <summary>Her hesabın bakiyesi, işlemlerinin toplamına eşit olmalı.</summary>
    protected void BakiyelerTutmali()
    {
        using var b = Vt.YeniBaglam();
        foreach (var h in b.Hesaplar.Include(h => h.Islemler).ToList())
            Assert.Equal(h.Bakiye, h.Islemler.Sum(i => i.GirisMi ? i.Tutar : -i.Tutar));
    }
}

public class IptalServisiTestleri : SubeTestTabani
{
    private readonly IptalServisi _iptal;
    private readonly VadesizHesap _a, _b;

    public IptalServisiTestleri()
    {
        _iptal = new IptalServisi(Baglam, IsGunu, Denetim);
        _a = Hesaplar.VadesizAc(Musteri, Gise, 10_000m, gunlukLimit: 5_000m);
        _b = Hesaplar.VadesizAc(Musteri, Gise);
    }

    [Fact]
    public void Cekme_IptalEdilince_HesapKasaVeLimitEskiHalineDoner()
    {
        decimal kasaOnce = KasaTl();
        var cekme = Islemler.ParaCek(_a.Iban, 5_000m, "", Gise);
        Assert.ThrowsAny<OnayGerekliException>(() => Islemler.ParaCek(_a.Iban, 1m, "", Gise)); // limit doldu

        _iptal.IptalEt(cekme.Id, "Yanlış hesap", Admin);
        Assert.Equal((10_000m, kasaOnce), (Bakiye(_a.Id), KasaTl()));
        Islemler.ParaCek(_a.Iban, 5_000m, "", Gise); // iptal edilen tutar limitten düşüldü
        BakiyelerTutmali();
    }

    [Fact]
    public void Havale_HangiKayittanIptalEdilirseEdilsin_IkiHesapBirdenDoner()
    {
        decimal kasaOnce = KasaTl();
        var (_, gelen) = Islemler.Havale(_a.Iban, _b.Iban, 3_000m, "", Gise);
        _iptal.IptalEt(gelen.Id, "Yanlış alıcı", Admin);
        Assert.Equal((10_000m, 0m, kasaOnce), (Bakiye(_a.Id), Bakiye(_b.Id), KasaTl()));
        BakiyelerTutmali();
    }

    [Fact]
    public void ParaHarcandiysa_IptalEdilemez_HicbirHesapDegismez()
    {
        var (giden, _) = Islemler.Havale(_a.Iban, _b.Iban, 3_000m, "", Gise);
        Islemler.ParaCek(_b.Iban, 1_000m, "", Gise);
        Assert.Throws<YetersizBakiyeException>(() => _iptal.IptalEt(giden.Id, "Yanlış alıcı", Admin));

        var yatirma = Islemler.ParaYatir(_b.Iban, 500m, "", Gise);
        Islemler.ParaCek(_b.Iban, 2_400m, "", Gise);
        Assert.Throws<YetersizBakiyeException>(() => _iptal.IptalEt(yatirma.Id, "Sahte para", Admin));

        Assert.Equal((7_000m, 100m), (Bakiye(_a.Id), Bakiye(_b.Id)));
        BakiyelerTutmali();
    }

    [Fact]
    public void IkinciKezIptal_VeIptalinIptali_Reddedilir()
    {
        var cekme = Islemler.ParaCek(_a.Iban, 100m, "", Gise);
        _iptal.IptalEt(cekme.Id, "Yanlış", Admin);
        Assert.Throws<BankaException>(() => _iptal.IptalEt(cekme.Id, "Yanlış", Admin));
        int tersKayit = Baglam.Islemler.Single(i => i.IptalEdilenId == cekme.Id).Id;
        Assert.Throws<BankaException>(() => _iptal.IptalEt(tersKayit, "Yanlış", Admin));
        Assert.Equal(10_000m, Bakiye(_a.Id));
    }

    [Fact]
    public void Gise_Gerekcesiz_KapaliKasa_VeEskiGun_Reddedilir()
    {
        var cekme = Islemler.ParaCek(_a.Iban, 100m, "", Gise);
        Assert.Throws<BankaException>(() => _iptal.IptalEt(cekme.Id, "Yanlış", Gise));
        Assert.Throws<GecersizGirdiException>(() => _iptal.IptalEt(cekme.Id, " ", Admin));

        KasaKapat();
        Assert.Throws<KasaException>(() => _iptal.IptalEt(cekme.Id, "Yanlış", Admin));
        GunuGetir(Simdi.AddDays(1));
        Assert.Throws<BankaException>(() => _iptal.IptalEt(cekme.Id, "Yanlış", Admin));
        Assert.Equal(9_900m, Bakiye(_a.Id));
    }

    [Fact]
    public void VadeliAcilisi_IptalEdilemez()
    {
        var v = Hesaplar.VadeliAc(Musteri, Gise, Simdi.AddDays(30), 0.4m, 1_000m);
        int acilis = Baglam.Islemler.Single(i => i.HesapId == v.Id).Id;
        Assert.Throws<BankaException>(() => _iptal.IptalEt(acilis, "Yanlış", Admin));
    }
}

public class KrediServisiTestleri : SubeTestTabani
{
    private readonly KrediServisi _krediler;
    private readonly VadesizHesap _hesap;

    public KrediServisiTestleri()
    {
        _krediler = new KrediServisi(Baglam, IsGunu, Denetim);
        _hesap = Hesaplar.VadesizAc(Musteri, Gise, 1_000m);
    }

    private KrediBasvurusu Basvuru(decimal tutar = 100_000m, int ay = 12, decimal gelir = 90_000m) =>
        new(Musteri, _hesap.Id, tutar, ay, 0.035m, gelir, 0m);

    private Kredi OnayliKredi(decimal tutar = 100_000m, int ay = 12)
    {
        var k = _krediler.Basvur(Basvuru(tutar, ay), Gise);
        _krediler.Onayla(k.Id, Admin);
        return _krediler.Detay(k.Id);
    }

    [Theory] // vergisiz örnekler: hesap.com'un 18.12.2026 tarihli tablosu (TL'ye yuvarlı)
    [InlineData(200_000, 24, 12_455)]
    [InlineData(200_000, 36, 9_857)]
    [InlineData(300_000, 24, 18_682)]
    public void EsitTaksit_YayimlanmisOrneklerleTutar(int tutar, int ay, int beklenen) =>
        Assert.Equal(beklenen, decimal.Round(KrediHesaplayici.AylikTaksit(tutar, ay, 0.035m, vergiOrani: 0m)));

    [Fact]
    public void OdemePlani_AnaparayiKurusuKurusunaKapatir()
    {
        var plan = KrediHesaplayici.OdemePlani(123_456.78m, 24, 0.0359m, new DateTime(2026, 1, 31));
        Assert.Equal(123_456.78m, plan.Sum(t => t.Anapara));
        Assert.Equal(0m, plan[^1].KalanAnapara);
        Assert.All(plan.Take(23), t => Assert.Equal(plan[0].Tutar, t.Tutar));
        Assert.InRange(plan[23].Tutar, plan[0].Tutar - 1m, plan[0].Tutar + 1m); // yalnızca kuruş farkı
        Assert.Equal(new DateTime(2026, 2, 28), plan[0].VadeTarihi);            // ay sonu taşmaz
        Assert.Equal(new DateTime(2026, 3, 31), plan[1].VadeTarihi);
    }

    [Fact]
    public void VadeSiniri_TutaraGoreDegisir()
    {
        _krediler.Onizle(Basvuru(250_000m, 36));
        Assert.Throws<GecersizGirdiException>(() => _krediler.Onizle(Basvuru(250_000.01m, 36)));
        _krediler.Onizle(Basvuru(250_000.01m, 24));
        Assert.Throws<GecersizGirdiException>(() => _krediler.Onizle(Basvuru(gelir: 0m)));
        Assert.Throws<GecersizGirdiException>(() => _krediler.Onizle(Basvuru() with { DigerTaksitler = decimal.MaxValue }));
    }

    [Fact]
    public void Onaylaninca_ParaBirKezYatar_PlanOlusur()
    {
        decimal kasaOnce = KasaTl();
        var k = _krediler.Basvur(Basvuru(), Gise);
        Assert.Equal(1_000m, Bakiye(_hesap.Id));
        Assert.Throws<BankaException>(() => _krediler.Basvur(Basvuru(), Gise)); // bekleyen başvuru varken ikincisi alınmaz
        Assert.Throws<BankaException>(() => _krediler.Onayla(k.Id, Gise));

        _krediler.Onayla(k.Id, Admin);
        Assert.Throws<BankaException>(() => _krediler.Onayla(k.Id, Admin));
        Assert.Equal((101_000m, kasaOnce), (Bakiye(_hesap.Id), KasaTl()));
        Assert.Equal(12, _krediler.Detay(k.Id).Taksitler.Count);
        BakiyelerTutmali();
    }

    [Fact]
    public void OnayYaridaKalirsa_NeParaNePlanKaydedilir()
    {
        var k = _krediler.Basvur(Basvuru(), Gise);
        var bozuk = new KrediServisi(Baglam, IsGunu, new BozukDenetim());
        Assert.Throws<InvalidOperationException>(() => bozuk.Onayla(k.Id, Admin));
        Islemler.ParaYatir(_hesap.Iban, 1m, "", Gise); // sonraki kayıt yarım kalan planı taşımamalı
        using (var b = Vt.YeniBaglam())
            Assert.Empty(b.Krediler.Include(x => x.Taksitler).Single().Taksitler);
        Assert.Equal(1_001m, Bakiye(_hesap.Id));

        _krediler.Onayla(k.Id, Admin); // hata giderilince aynı başvuru sorunsuz onaylanır
        Assert.Equal(12, _krediler.Detay(k.Id).Taksitler.Count);
        Assert.Equal(101_001m, Bakiye(_hesap.Id));
    }

    private sealed class BozukDenetim : IDenetim
    {
        public void Yaz(string olay, string aciklama) => throw new InvalidOperationException("denetim yazılamadı");
    }

    [Fact]
    public void GunSonu_VadesiGelenTaksitiBirKezCeker_ElleOdeneniCekmez()
    {
        var k = OnayliKredi();
        decimal taksit = k.Taksitler[0].Tutar;
        GunuGetir(k.Taksitler[0].VadeTarihi);
        Assert.Equal(101_000m, Bakiye(_hesap.Id)); // vade günü henüz kapanmadı

        // İkinci pencere eski bilgisiyle aynı taksiti yeniden isterse sıradaki taksit çekilmez.
        Assert.Equal(taksit, _krediler.TaksitOde(k.Id, 1, Gise)); // müşteri vade günü elle ödedi, gecikme yok
        Assert.Throws<KayitDegistiException>(() => _krediler.TaksitOde(k.Id, 1, Gise));
        GunuGetir(Simdi.AddDays(3));
        Assert.Equal(101_000m - taksit, Bakiye(_hesap.Id));

        GunuGetir(k.Taksitler[1].VadeTarihi.AddDays(5));
        Assert.Equal(101_000m - 2 * taksit, Bakiye(_hesap.Id)); // ikinci taksiti gün sonu çekti
        var plan = _krediler.Detay(k.Id).Taksitler;
        Assert.Equal((2, 0m), (plan.Count(t => t.Odendi), plan[1].OdenenGecikme));
        BakiyelerTutmali();
    }

    [Fact]
    public void ParaYetmezse_TaksitGecikir_GecikmeBedeliyleOdenir()
    {
        var k = OnayliKredi();
        var baska = Hesaplar.VadesizAc(Musteri, Gise);
        Islemler.Havale(_hesap.Iban, baska.Iban, 101_000m, "", Admin); // hesapta taksite para kalmadı
        var ilk = k.Taksitler[0];
        GunuGetir(ilk.VadeTarihi.AddDays(10));
        Assert.Equal(10, Assert.Single(_krediler.Listele(KrediSuzgeci.Geciken)).GecikenGun);
        Assert.Throws<YetersizBakiyeException>(() => _krediler.TaksitOde(k.Id, 1, Gise));
        Assert.Equal(0m, Bakiye(_hesap.Id)); // yarım tahsilat yok

        KasaAc();
        Islemler.ParaYatir(_hesap.Iban, 50_000m, "", Gise);
        decimal faiz = KrediHesaplayici.Yuvarla(ilk.Anapara * 0.035m * 1.30m * 10 / 30m);
        decimal gecikme = faiz + 2 * KrediHesaplayici.Yuvarla(faiz * 0.15m);
        Assert.Equal(ilk.Tutar + gecikme, _krediler.TaksitOde(k.Id, 1, Gise));
        Assert.Empty(_krediler.Listele(KrediSuzgeci.Geciken));

        // Geç ödeme bir sonraki başvurunun puanını düşürür.
        Assert.Equal(8, _krediler.Onizle(Basvuru()).Puanlar.Single(p => p.Olcut == "Ödeme geçmişi").Puan);
        BakiyelerTutmali();
    }

    [Fact]
    public void SonTaksit_KrediyiKapatir_HesapAncakOZamanKapanir()
    {
        var k = OnayliKredi(5_000m, 3);
        Assert.Throws<BankaException>(() => Hesaplar.Kapat(_hesap.Id));
        _krediler.TaksitOde(k.Id, 1, Gise);
        Assert.Throws<BankaException>(() => _krediler.TaksitOde(k.Id, 2, Gise)); // ikinci taksite 31 günden çok var
        GunuGetir(k.Taksitler[2].VadeTarihi.AddDays(1));

        Assert.Equal(KrediDurumu.Kapandi, _krediler.Detay(k.Id).Durum);
        Assert.Throws<BankaException>(() => _krediler.TaksitOde(k.Id, 3, Gise));
        KasaAc();
        Islemler.ParaCek(_hesap.Iban, Bakiye(_hesap.Id), "", Gise);
        Hesaplar.Kapat(_hesap.Id);
        BakiyelerTutmali();
    }

    [Fact]
    public void Reddedilen_ParaVermez_YeniBasvuruAlinabilir()
    {
        var k = _krediler.Basvur(Basvuru(), Gise);
        Assert.Throws<GecersizGirdiException>(() => _krediler.Reddet(k.Id, "", Admin));
        _krediler.Reddet(k.Id, "Gelir belgesi eksik", Admin);
        Assert.Throws<BankaException>(() => _krediler.Onayla(k.Id, Admin));
        Assert.Equal(1_000m, Bakiye(_hesap.Id));
        Assert.Equal("K000002", _krediler.Basvur(Basvuru(), Gise).KrediNo);
    }

    [Fact]
    public void PuanKarti_GelireGoreDegisir_NedenleriYazar()
    {
        var iyi = KrediPuanKarti.Hesapla(120_000m, 0m, 20_000m, 0);
        var kotu = KrediPuanKarti.Hesapla(30_000m, 15_000m, 15_000m, 2);
        Assert.Equal((100, 5), (iyi.Sum(p => p.Puan), kotu.Sum(p => p.Puan)));
        Assert.Equal(100, iyi.Sum(p => p.EnFazla));
        Assert.All(kotu, p => Assert.NotEmpty(p.Aciklama));
    }
}

public class MusteriOzetServisiTestleri : SubeTestTabani
{
    [Fact]
    public void Ozet_YalnizcaOMusterininVarligiIleBorcunuToplar()
    {
        int diger = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel(2)).Id;
        var h = Hesaplar.VadesizAc(Musteri, Gise, 1_000m);
        Hesaplar.DovizAc(Musteri, Gise, ParaBirimi.USD);
        var baska = Hesaplar.VadesizAc(diger, Gise, 9_999m);
        string no = Baglam.Musteriler.Find(Musteri)!.MusteriNo;
        Islemler.ParaYatir(baska.Iban, 1m, no + " adına", Gise); // açıklamada numarası geçse de onun işlemi değil
        var krediler = new KrediServisi(Baglam, IsGunu, Denetim);
        var k = krediler.Basvur(new KrediBasvurusu(Musteri, h.Id, 60_000m, 12, 0.035m, 90_000m, 0m), Gise);
        krediler.Onayla(k.Id, Admin);

        var o = new MusteriOzetServisi(Baglam, Hesaplar, Islemler, krediler).Getir(Musteri);
        Assert.Equal((61_000m, 60_000m, 2, 1), (o.TlVarlik, o.KrediBorcu, o.Hesaplar.Count, o.Krediler.Count));
        Assert.All(o.SonIslemler, i => Assert.Equal(o.MusteriNo, i.MusteriNo));
        Assert.Matches(@"^\d{3}\*{6}\d{2}$", o.MaskeliKimlik);
    }
}
