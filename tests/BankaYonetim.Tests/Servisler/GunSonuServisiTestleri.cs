using BankaYonetim.Business.GunSonu;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Tests.Servisler;

public class GunSonuServisiTestleri : ServisTestTabani
{
    private readonly IsGunuServisi _isGunu;
    private readonly DenetimServisi _denetim;
    private readonly HesapServisi _hesaplar;
    private readonly GunSonuServisi _gunSonu;
    private readonly int _musteri;

    public GunSonuServisiTestleri()
    {
        IsGunuServisi.IlkGunuAc(Baglam, Simdi);
        _isGunu = new IsGunuServisi(Baglam, Saat);
        _denetim = new DenetimServisi(Baglam, _isGunu, Saat) { Kullanici = Admin };
        _hesaplar = new HesapServisi(Baglam, isGunu: _isGunu);
        _gunSonu = new GunSonuServisi(Baglam, _isGunu, _denetim, gercekSaat: Saat);
        _musteri = new MusteriServisi(Baglam, Saat).Ekle(YeniBireysel()).Id;
    }

    private Hesap Taze(int id)
    {
        using var b = Vt.YeniBaglam();
        return b.Hesaplar.Include(h => h.Islemler).Single(h => h.Id == id);
    }

    private VadeliHesap VadeliAc(int gun, VadeTalimati talimat) =>
        _hesaplar.VadeliAc(_musteri, Gise, Simdi.AddDays(gun), 0.40m, 10_000m, talimat);

    [Fact]
    public void VadeGununde_NetFaizBirKezYatar_HesapYenilenir()
    {
        var v = VadeliAc(73, VadeTalimati.Yenile);
        Simdi = Simdi.AddDays(72);
        _gunSonu.BuguneKadar(Admin);
        Assert.Equal(10_000m, Taze(v.Id).Bakiye); // vadeye bir gün var

        Simdi = Simdi.AddDays(1);
        _gunSonu.BuguneKadar(Admin);
        Simdi = Simdi.AddDays(5);
        _gunSonu.BuguneKadar(Admin);

        var son = Assert.IsType<VadeliHesap>(Taze(v.Id));
        Assert.Equal(10_660m, son.Bakiye);
        Assert.Equal(new DateTime(2026, 12, 15).AddDays(146), son.VadeBitis);
        var faiz = Assert.Single(son.Islemler, i => i.Tur == IslemTuru.Faiz);
        Assert.Equal((660m, true, new DateTime(2026, 12, 15).AddDays(73)), (faiz.Tutar, faiz.Otomatik, faiz.Tarih));
    }

    [Fact]
    public void VadesizeAktar_ParaVadesizeGecer_VadeliKapanir()
    {
        var vadesiz = _hesaplar.VadesizAc(_musteri, Gise, 100m);
        var v = VadeliAc(73, VadeTalimati.VadesizeAktar);
        Simdi = Simdi.AddDays(73);
        _gunSonu.BuguneKadar(Admin);
        Assert.Equal(10_760m, Taze(vadesiz.Id).Bakiye);
        Assert.Equal((0m, false), (Taze(v.Id).Bakiye, Taze(v.Id).AktifMi));
    }

    [Fact]
    public void VadesizeAktar_VadesizHesapYoksa_ParaCekilebilirKalir()
    {
        var v = VadeliAc(73, VadeTalimati.VadesizeAktar);
        Simdi = Simdi.AddDays(73);
        _gunSonu.BuguneKadar(Admin);
        new IslemServisi(Baglam, isGunu: _isGunu).ParaCek(v.Iban, 10_660m, "", Admin);
        Assert.Equal(0m, Taze(v.Id).Bakiye);
    }

    [Fact]
    public void AdimHataVerirse_HicbirSeyDegismez()
    {
        var v = VadeliAc(1, VadeTalimati.Yenile);
        Simdi = Simdi.AddDays(1);
        var bozuk = new GunSonuServisi(Baglam, _isGunu, _denetim, [new VadeAdimi(Baglam), new HataliAdim()], Saat);
        Assert.Throws<InvalidOperationException>(() => bozuk.BuguneKadar(Admin));

        Assert.Equal(10_000m, Taze(v.Id).Bakiye);
        Assert.Equal(new DateTime(2026, 12, 15), _isGunu.Bugun);

        _gunSonu.BuguneKadar(Admin); // hata giderilince aynı gün sorunsuz kapanır, faiz bir kez yatar
        Assert.Single(Taze(v.Id).Islemler, i => i.Tur == IslemTuru.Faiz);
    }

    private sealed class HataliAdim : IGunSonuAdimi
    {
        public string Calistir(GunSonuBilgisi bilgi) => throw new InvalidOperationException("adım hatası");
    }

    /// <summary>Gün başka pencereden kapatılmadan hemen önce okunmuş, artık eski olan iş günü bilgisi.</summary>
    private sealed class EskiIsGunu(DateTime tarih) : IIsGunu
    {
        public DateTime Bugun => tarih;
        public DateTime Simdi() => tarih;
        public int GeridekiGun => 1;
        public bool DemoTarihiMi => false;
        public void IslemeAcikOlmali() { }
    }

    [Fact]
    public void AyniGun_IkiPencereden_IkiKezKapatilamaz()
    {
        var v = VadeliAc(1, VadeTalimati.Yenile);
        var tarih = _isGunu.Bugun;
        Simdi = Simdi.AddDays(1);

        using var diger = Vt.YeniBaglam();
        var digerGun = new IsGunuServisi(diger, Saat);
        new GunSonuServisi(diger, digerGun, new DenetimServisi(diger, digerGun, Saat), gercekSaat: Saat).BuguneKadar(Admin);

        // Bu pencere günü hâlâ açık sanıyor (hem okuduğu tarih hem bellekteki kayıt eski).
        var gecKalan = new GunSonuServisi(Baglam, new EskiIsGunu(tarih), _denetim, gercekSaat: Saat);
        Assert.ThrowsAny<Exception>(() => gecKalan.BuguneKadar(Admin));

        Assert.Single(Taze(v.Id).Islemler, i => i.Tur == IslemTuru.Faiz);
        Assert.Equal(tarih.AddDays(1), _isGunu.Bugun);
    }

    [Fact]
    public void GeridekiGunler_TekTekKapanir_SonraIslemYapilabilir()
    {
        Simdi = Simdi.AddDays(3);
        var sonuclar = _gunSonu.BuguneKadar(Admin);
        Assert.Equal(3, sonuclar.Count);
        Assert.Equal(Simdi.Date, _isGunu.Bugun);
        Assert.Equal(3, _gunSonu.KapananGunler().Count);
        _hesaplar.VadesizAc(_musteri, Gise, 1m); // artık engel yok
    }

    [Fact]
    public void GiseGunSonuCalistiramaz()
    {
        Simdi = Simdi.AddDays(1);
        Assert.Throws<BankaException>(() => _gunSonu.BuguneKadar(Gise));
        Assert.Throws<BankaException>(() => _gunSonu.Calistir(Gise));
    }

    [Fact]
    public void IleriTarihe_YalnizcaOrnekVeriyleGecilir()
    {
        Assert.Throws<BankaException>(() => _gunSonu.Calistir(Admin));

        var h = _hesaplar.VadesizAc(_musteri, Gise, 1m);
        Baglam.Islemler.Single(i => i.HesapId == h.Id).EgitimEtiketi = false;
        Baglam.SaveChanges();
        _gunSonu.Calistir(Admin);
        Assert.True(_isGunu.DemoTarihiMi);
        Assert.Equal(0, _isGunu.GeridekiGun);
    }

    [Fact]
    public void IncelenecekHesaba_YoneticiOnaylamadanFaizOdenmez()
    {
        var v = VadeliAc(1, VadeTalimati.Yenile);
        Baglam.Database.ExecuteSql($"UPDATE Hesaplar SET IncelemeGerekli = 1 WHERE Id = {v.Id}");
        Baglam.Entry(v).Reload();
        Simdi = Simdi.AddDays(1);
        _gunSonu.BuguneKadar(Admin);
        Assert.Equal(10_000m, Taze(v.Id).Bakiye);
        Assert.True(Assert.Single(_gunSonu.VadeliHesaplar()).IncelemeGerekli);

        _gunSonu.IncelemeyiKapat(v.Id, Admin);
        Simdi = Simdi.AddDays(1);
        _gunSonu.BuguneKadar(Admin);
        Assert.True(Taze(v.Id).Bakiye > 10_000m);
    }
}
