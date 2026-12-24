using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Data.OrnekVeri;

/// <summary>
/// Boş veritabanına sentetik (uydurma) örnek veri yükler: 3 şube, 6 personel, 40 müşteri,
/// yaklaşık 70 hesap ve son 6 aya yayılmış yaklaşık 3.000 işlem.
/// Sabit tohumlu Random(2026) kullanıldığı için her yüklemede aynı veri oluşur.
///
/// Olağan işlemlerin arasına bilinen şüpheli kalıplar eklenir ve bunlar EgitimEtiketi = true ile işaretlenir.
/// Yapay zekâ modeli bu etiketlerle eğitilecek. Veri tamamen uydurmadır; gerçek kişi, gerçek TCKN yoktur.
/// </summary>
public class OrnekVeriYukleyici
{
    public const int Tohum = 2026;

    /// <summary>Hayali bankanın banka kodu; HesapServisi.BankaKodu ile aynı olmalı.</summary>
    public const string BankaKodu = "00999";

    // YALNIZCA DEMO: Gerçek bir sırra karşılık gelmez, README'de de "yalnızca demo" notuyla yazılıdır.
    // Veritabanına parolanın kendisi değil, PBKDF2 özeti kaydedilir.
    public const string DemoAdminParolasi = "Admin2026";
    public const string DemoGiseParolasi = "Gise2026";

    private readonly Random _rnd = new(Tohum);
    private readonly DateTime _bugun;
    private readonly List<Personel> _personeller = new();
    private readonly List<Musteri> _musteriler = new();
    private readonly List<Hesap> _hesaplar = new();
    private readonly HashSet<string> _kullanilanKimlikler = new();
    private long _sonHesapNo;
    private int _sonMusteriNo;

    private OrnekVeriYukleyici(DateTime bugun) => _bugun = bugun.Date;

    /// <summary>Veritabanında hiç şube yoksa boş kabul edilir.</summary>
    public static bool BosMu(BankaDbContext baglam) => !baglam.Subeler.Any();

    /// <param name="parolaBelirle">
    /// Personelin parolasını özetleyip yazan metot (Business katmanındaki KimlikServisi.ParolaBelirle).
    /// Veri katmanı iş katmanını tanımadığı için dışarıdan verilir.
    /// </param>
    /// <param name="bugun">İşlemler bu tarihten önceki 6 aya yayılır.</param>
    public static void Yukle(BankaDbContext baglam, Action<Personel, string> parolaBelirle, DateTime bugun)
    {
        if (!BosMu(baglam))
            throw new InvalidOperationException("Örnek veri yalnızca boş veritabanına yüklenebilir.");

        var yukleyici = new OrnekVeriYukleyici(bugun);
        var subeler = yukleyici.SubeVePersonelOlustur(parolaBelirle);
        yukleyici.MusteriVeHesapOlustur(subeler);
        yukleyici.IslemleriOlustur();
        var krediler = yukleyici.KredileriOlustur();

        baglam.Subeler.AddRange(subeler);   // personel, müşteri, hesap ve işlemler ilişkiler üzerinden eklenir
        baglam.Krediler.AddRange(krediler);
        baglam.SaveChanges();
    }

    // ---------------------------------------------------------------- şube ve personel

    private List<Sube> SubeVePersonelOlustur(Action<Personel, string> parolaBelirle)
    {
        var subeler = new List<Sube>
        {
            new() { Ad = "Merkez Şube", Il = "Ankara", Adres = "Örnek Mah. Banka Cad. No:1 Çankaya" },
            new() { Ad = "Kadıköy Şube", Il = "İstanbul", Adres = "Örnek Mah. Deniz Sok. No:12 Kadıköy" },
            new() { Ad = "Alsancak Şube", Il = "İzmir", Adres = "Örnek Mah. Kordon Cad. No:7 Konak" }
        };

        PersonelEkle(subeler[0], "admin", "Yönetici Hesabı", RolTipi.Admin, DemoAdminParolasi, parolaBelirle);
        // gise1-2 Merkez, gise3-4 Kadıköy, gise5 Alsancak
        int[] subeSirasi = { 0, 0, 1, 1, 2 };
        for (int i = 0; i < subeSirasi.Length; i++)
        {
            string adSoyad = $"{Sec(OrnekIsimler.Adlar)} {Sec(OrnekIsimler.Soyadlar)}";
            PersonelEkle(subeler[subeSirasi[i]], $"gise{i + 1}", adSoyad, RolTipi.Gise, DemoGiseParolasi, parolaBelirle);
        }
        return subeler;
    }

    private void PersonelEkle(Sube sube, string kullaniciAdi, string adSoyad, RolTipi rol, string parola,
        Action<Personel, string> parolaBelirle)
    {
        var p = new Personel { KullaniciAdi = kullaniciAdi, AdSoyad = adSoyad, Rol = rol, Sube = sube };
        parolaBelirle(p, parola);
        sube.Personeller.Add(p);
        _personeller.Add(p);
    }

    // ---------------------------------------------------------------- müşteri ve hesap

    private void MusteriVeHesapOlustur(List<Sube> subeler)
    {
        for (int i = 0; i < 40; i++)
        {
            var sube = subeler[i % subeler.Count];
            Musteri musteri = i % 5 == 4 ? YeniKurumsal() : YeniBireysel();
            musteri.MusteriNo = $"M{++_sonMusteriNo:D6}";
            musteri.Telefon = $"05{_rnd.Next(30, 56)}{_rnd.Next(0, 10_000_000):D7}";
            musteri.Adres = $"Örnek Mah. {_rnd.Next(1, 120)}. Sok. No:{_rnd.Next(1, 60)} {sube.Il}";
            musteri.Sube = sube;
            musteri.KayitTarihi = _bugun.AddDays(-_rnd.Next(420, 1500));
            sube.Musteriler.Add(musteri);
            _musteriler.Add(musteri);

            bool kurumsal = musteri is KurumsalMusteri;
            decimal carpan = kurumsal ? 5m : 1m;
            var acilis = musteri.KayitTarihi.AddDays(_rnd.Next(0, 30)).AddHours(_rnd.Next(9, 17));

            HesapAc(musteri, new VadesizHesap { GunlukLimit = kurumsal ? 250_000m : 50_000m },
                acilis, Yuvarla(TutarSec(5_000, 80_000) * carpan, 100));

            if (_rnd.NextDouble() < 0.35)
            {
                var vadeAcilis = _bugun.AddDays(-_rnd.Next(30, 400)).AddHours(_rnd.Next(9, 17));
                var vadeli = new VadeliHesap
                {
                    VadeBitis = vadeAcilis.Date.AddMonths(new[] { 3, 6, 12 }[_rnd.Next(3)]),
                    FaizOrani = _rnd.Next(35, 46) / 100m,
                    Talimat = i % 3 == 0 ? VadeTalimati.VadesizeAktar : VadeTalimati.Yenile
                };
                HesapAc(musteri, vadeli, vadeAcilis, Yuvarla(TutarSec(20_000, 300_000) * carpan, 1_000));
            }

            if (_rnd.NextDouble() < 0.25)
            {
                var doviz = new DovizHesap { ParaBirimi = _rnd.Next(2) == 0 ? ParaBirimi.USD : ParaBirimi.EUR };
                HesapAc(musteri, doviz, acilis.AddDays(_rnd.Next(1, 60)), Yuvarla(TutarSec(500, 10_000) * carpan, 10));
            }
        }
    }

    private BireyselMusteri YeniBireysel()
    {
        string ad = Sec(OrnekIsimler.Adlar), soyad = Sec(OrnekIsimler.Soyadlar);
        return new BireyselMusteri
        {
            Ad = ad,
            Soyad = soyad,
            Tckn = BenzersizUret(SahteTckn),
            DogumTarihi = new DateTime(_rnd.Next(1955, 2005), _rnd.Next(1, 13), _rnd.Next(1, 29)),
            Eposta = $"{AsciiYap(ad)}.{AsciiYap(soyad)}{_sonMusteriNo + 1}@example.com"
        };
    }

    private KurumsalMusteri YeniKurumsal()
    {
        string unvan = $"{Sec(OrnekIsimler.SirketOnEkleri)} {Sec(OrnekIsimler.SirketAlanlari)} {Sec(OrnekIsimler.SirketTurleri)}";
        return new KurumsalMusteri
        {
            Unvan = unvan,
            VergiNo = BenzersizUret(() => $"{_rnd.Next(1, 10)}{_rnd.Next(0, 1_000_000_000):D9}"),
            Eposta = $"muhasebe{_sonMusteriNo + 1}@example.com"
        };
    }

    private Hesap HesapAc(Musteri musteri, Hesap hesap, DateTime acilis, decimal ilkYatirma)
    {
        hesap.Musteri = musteri;
        hesap.AcilisTarihi = acilis;
        hesap.Iban = IbanYardimcisi.Uret(BankaKodu, ++_sonHesapNo);
        musteri.Hesaplar.Add(hesap);
        _hesaplar.Add(hesap);
        IslemYap(hesap, IslemTuru.Yatirma, ilkYatirma, acilis, "Hesap açılışı", supheli: false);
        return hesap;
    }

    // ---------------------------------------------------------------- işlemler

    private void IslemleriOlustur()
    {
        var baslangic = _bugun.AddMonths(-6);
        int gunSayisi = (_bugun - baslangic).Days;

        // Şüpheli kalıpların hangi günlere düşeceği baştan seçilir.
        var geceGunleri = GunSec(gunSayisi, 12);
        var zincirGunleri = GunSec(gunSayisi, 8);
        var parcaliGunler = GunSec(gunSayisi, 8);
        var yeniHesapGunleri = GunSec(gunSayisi - 3, 6);

        for (int g = 0; g < gunSayisi; g++)
        {
            var gun = baslangic.AddDays(g);
            bool haftaSonu = gun.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            int adet = haftaSonu ? _rnd.Next(3, 8) : _rnd.Next(11, 21);
            for (int i = 0; i < adet; i++)
                OlaganIslem(gun.AddMinutes(_rnd.Next(9 * 60, 18 * 60)));

            if (geceGunleri.Contains(g)) GeceBuyukCekim(gun);
            if (zincirGunleri.Contains(g)) HizliHavaleZinciri(gun);
            if (parcaliGunler.Contains(g)) ParcaliCekim(gun);
            if (yeniHesapGunleri.Contains(g)) YeniHesaptanBuyukCikis(gun);
        }
    }

    private void OlaganIslem(DateTime zaman)
    {
        var hesap = RastgeleHesap(zaman, h => h is not VadeliHesap);
        if (hesap is null) return;

        decimal tutar = OlaganTutar(hesap);
        double zar = _rnd.NextDouble();

        if (zar < 0.25 && hesap.CekilebilirMi(tutar, zaman))
        {
            var alici = RastgeleHesap(zaman, h => h is not VadeliHesap && h != hesap && h.ParaBirimi == hesap.ParaBirimi);
            if (alici is not null)
            {
                Havale(hesap, alici, tutar, zaman, Sec(OrnekIsimler.HavaleAciklamalari), supheli: false);
                return;
            }
        }
        if (zar < 0.60 && hesap.CekilebilirMi(tutar, zaman))
            IslemYap(hesap, IslemTuru.Cekme, tutar, zaman, "Gişeden para çekme", supheli: false);
        else
            IslemYap(hesap, IslemTuru.Yatirma, tutar, zaman, "Gişeden para yatırma", supheli: false);
    }

    /// <summary>Kalıp 1: gece yarısı ile sabah 5 arasında bakiyenin büyük kısmının çekilmesi.</summary>
    private void GeceBuyukCekim(DateTime gun)
    {
        var zaman = gun.AddHours(_rnd.Next(0, 5)).AddMinutes(_rnd.Next(60));
        var hesap = RastgeleHesap(zaman, h => h is VadesizHesap && h.Bakiye >= 25_000m);
        if (hesap is null) return;
        decimal tutar = Math.Max(20_000m, Yuvarla(hesap.Bakiye * (decimal)(0.6 + _rnd.NextDouble() * 0.3), 1_000));
        if (hesap.CekilebilirMi(tutar, zaman))
            IslemYap(hesap, IslemTuru.Cekme, tutar, zaman, "Para çekme", supheli: true);
    }

    /// <summary>Kalıp 2: 20 dakika içinde aynı hesaptan farklı hesaplara 5-8 havale.</summary>
    private void HizliHavaleZinciri(DateTime gun)
    {
        var zaman = gun.AddHours(_rnd.Next(10, 22)).AddMinutes(_rnd.Next(60));
        var gonderen = RastgeleHesap(zaman, h => h is VadesizHesap && h.ParaBirimi == ParaBirimi.TRY && h.Bakiye >= 20_000m);
        if (gonderen is null) return;

        int adet = _rnd.Next(5, 9);
        for (int i = 0; i < adet; i++)
        {
            zaman = zaman.AddMinutes(_rnd.Next(1, 4));
            var alici = RastgeleHesap(zaman, h => h is VadesizHesap && h != gonderen && h.ParaBirimi == ParaBirimi.TRY);
            decimal tutar = Yuvarla(gonderen.Bakiye * (decimal)(0.05 + _rnd.NextDouble() * 0.10), 10);
            if (alici is null || !gonderen.CekilebilirMi(tutar, zaman)) break;
            Havale(gonderen, alici, tutar, zaman, "Ödeme", supheli: true);
        }
    }

    /// <summary>Kalıp 3: aynı gün, 10.000 TL'nin hemen altında tutarlarla parça parça çekim.</summary>
    private void ParcaliCekim(DateTime gun)
    {
        var zaman = gun.AddHours(9).AddMinutes(_rnd.Next(30));
        var hesap = RastgeleHesap(zaman, h => h is VadesizHesap && h.ParaBirimi == ParaBirimi.TRY && h.Bakiye >= 40_000m);
        if (hesap is null) return;

        int adet = _rnd.Next(3, 5);
        for (int i = 0; i < adet; i++)
        {
            zaman = zaman.AddMinutes(_rnd.Next(40, 120));
            decimal tutar = _rnd.Next(9_500, 10_000) / 10 * 10m;
            if (!hesap.CekilebilirMi(tutar, zaman)) break;
            IslemYap(hesap, IslemTuru.Cekme, tutar, zaman, "Para çekme", supheli: true);
        }
    }

    /// <summary>Kalıp 4: yeni açılan hesaba büyük para girer, 1-2 gün içinde neredeyse tamamı havale edilir.</summary>
    private void YeniHesaptanBuyukCikis(DateTime gun)
    {
        var musteri = _musteriler[_rnd.Next(_musteriler.Count)];
        var acilis = gun.AddHours(_rnd.Next(9, 17)).AddMinutes(_rnd.Next(60));
        var hesap = HesapAc(musteri, new VadesizHesap(), acilis, Yuvarla(TutarSec(80_000, 200_000), 1_000));

        var zaman = acilis.AddDays(_rnd.Next(1, 3)).AddHours(_rnd.Next(-2, 3));
        var alici = RastgeleHesap(zaman, h => h is VadesizHesap && h != hesap && h.Musteri != musteri && h.ParaBirimi == ParaBirimi.TRY);
        if (alici is null) return;
        decimal tutar = Yuvarla(hesap.Bakiye * 0.95m, 100);
        Havale(hesap, alici, tutar, zaman, "Ödeme", supheli: true);
    }

    // ---------------------------------------------------------------- krediler

    /// <summary>Üç örnek kredi: düzenli ödenen, taksiti geciken ve yöneticinin kararını bekleyen başvuru.</summary>
    private List<Kredi> KredileriOlustur()
    {
        var bireyseller = _musteriler.OfType<BireyselMusteri>().ToList();

        var duzenli = KrediAc(bireyseller[0], "K000001", 120_000m, 24, 85_000m, _bugun.AddMonths(-4).AddDays(-5));
        foreach (var vade in duzenli.Taksitler.Select(t => t.VadeTarihi).Where(v => v < _bugun).ToList())
            KrediTaksitiOde(duzenli, vade);

        // Hesabında taksite yetecek para kalmadığı için son taksiti 10 gündür geciken kredi.
        var geciken = KrediAc(bireyseller[1], "K000002", 60_000m, 12, 42_000m, _bugun.AddMonths(-3).AddDays(-10));
        var baslangic = geciken.KararZamani!.Value;
        foreach (int gun in new[] { 2, 9 })
            IslemYap(geciken.Hesap!, IslemTuru.Cekme, 22_000m, baslangic.AddDays(gun), "Gişeden para çekme", supheli: false);
        KrediTaksitiOde(geciken, geciken.Taksitler[0].VadeTarihi);
        KrediTaksitiOde(geciken, geciken.Taksitler[1].VadeTarihi);

        var basvuru = YeniKredi(bireyseller[2], bireyseller[2].Hesaplar.OfType<VadesizHesap>().First(), "K000003", 200_000m, 36, 70_000m,
            _bugun.AddDays(-1).AddHours(15));
        return [duzenli, geciken, basvuru];
    }

    private Kredi KrediAc(Musteri musteri, string no, decimal tutar, int ay, decimal gelir, DateTime gun)
    {
        var hesap = HesapAc(musteri, new VadesizHesap(), gun.AddHours(10), 1_000m);
        var kredi = YeniKredi(musteri, hesap, no, tutar, ay, gelir, gun.AddHours(11));
        var yonetici = _personeller.First(p => p.AdminMi);
        kredi.Onayla(yonetici, gun.AddHours(14));
        hesap.ParaYatir(tutar);
        OtomatikIslem(hesap, IslemTuru.KrediVerildi, tutar, gun.AddHours(14), $"{no} ihtiyaç kredisi");
        return kredi;
    }

    private Kredi YeniKredi(Musteri musteri, Hesap hesap, string no, decimal tutar, int ay, decimal gelir, DateTime zaman)
    {
        const decimal aylikFaiz = 0.035m;
        var puanlar = KrediPuanKarti.Hesapla(gelir, 0m, KrediHesaplayici.OdemePlani(tutar, ay, aylikFaiz, zaman)[0].Tutar, 0);
        return new Kredi
        {
            KrediNo = no, Musteri = musteri, Hesap = hesap, Tutar = tutar, VadeAy = ay, AylikFaiz = aylikFaiz, AylikGelir = gelir,
            Puan = puanlar.Sum(p => p.Puan), PuanAyrintisi = string.Join("\n", puanlar),
            Basvuran = _personeller.First(p => !p.AdminMi && p.Sube == musteri.Sube), BasvuruZamani = zaman
        };
    }

    private void KrediTaksitiOde(Kredi kredi, DateTime vade)
    {
        var zaman = vade.Date.AddDays(1).AddMinutes(-1); // gerçek gün sonunda olduğu gibi günün son dakikası
        int sira = kredi.SiradakiTaksit!.Sira;
        decimal tutar = kredi.SiradakiniOde(zaman);
        kredi.Hesap!.ParaCek(tutar, zaman);
        OtomatikIslem(kredi.Hesap, IslemTuru.KrediTaksiti, tutar, zaman, $"{kredi.KrediNo} {sira}/{kredi.VadeAy}. taksit (otomatik)");
    }

    /// <summary>Programın kendi oluşturduğu kayıt: yapay zekâ puanlamaz, eğitimde kullanılmaz.</summary>
    private void OtomatikIslem(Hesap hesap, IslemTuru tur, decimal tutar, DateTime zaman, string aciklama) =>
        hesap.Islemler.Add(new Islem
        {
            Tur = tur, Tutar = tutar, Tarih = zaman, Aciklama = aciklama, Personel = _personeller.First(p => p.AdminMi), Otomatik = true
        });

    // ---------------------------------------------------------------- yardımcılar

    private void IslemYap(Hesap hesap, IslemTuru tur, decimal tutar, DateTime zaman, string aciklama, bool supheli,
        Hesap? karsi = null)
    {
        if (tur is IslemTuru.Yatirma or IslemTuru.GelenHavale) hesap.ParaYatir(tutar);
        else hesap.ParaCek(tutar, zaman);

        hesap.Islemler.Add(new Islem
        {
            Tur = tur, Tutar = tutar, Tarih = zaman, Aciklama = aciklama,
            KarsiHesap = karsi, Personel = SubePersoneli(hesap.Musteri!),
            EgitimEtiketi = supheli
        });
    }

    private void Havale(Hesap gonderen, Hesap alici, decimal tutar, DateTime zaman, string aciklama, bool supheli)
    {
        IslemYap(gonderen, IslemTuru.GidenHavale, tutar, zaman, aciklama, supheli, alici);
        // Gelen taraf alıcının olağan bir girişidir; şüphe gönderen tarafın davranışındadır.
        IslemYap(alici, IslemTuru.GelenHavale, tutar, zaman, aciklama, supheli: false, gonderen);
    }

    private Hesap? RastgeleHesap(DateTime zaman, Func<Hesap, bool> kosul)
    {
        var adaylar = _hesaplar.Where(h => h.AktifMi && h.AcilisTarihi < zaman && kosul(h)).ToList();
        return adaylar.Count == 0 ? null : adaylar[_rnd.Next(adaylar.Count)];
    }

    private Personel SubePersoneli(Musteri musteri)
    {
        var subedekiler = _personeller.Where(p => p.Sube == musteri.Sube).ToList();
        return subedekiler[_rnd.Next(subedekiler.Count)];
    }

    /// <summary>Olağan işlem tutarı: çoğu küçük, azı büyük. Döviz hesabında yaklaşık 1/35'i.</summary>
    private decimal OlaganTutar(Hesap hesap)
    {
        double zar = _rnd.NextDouble();
        decimal tl = zar < 0.6 ? TutarSec(100, 2_000) : zar < 0.9 ? TutarSec(2_000, 10_000) : TutarSec(10_000, 40_000);
        return hesap.ParaBirimi == ParaBirimi.TRY ? Yuvarla(tl, 10) : Math.Max(10m, Yuvarla(tl / 35m, 10));
    }

    private decimal TutarSec(int enAz, int enCok) => _rnd.Next(enAz, enCok + 1);

    private static decimal Yuvarla(decimal tutar, int adim) => Math.Round(tutar / adim, MidpointRounding.AwayFromZero) * adim;

    private HashSet<int> GunSec(int gunSayisi, int adet)
    {
        var gunler = new HashSet<int>();
        while (gunler.Count < adet) gunler.Add(_rnd.Next(gunSayisi));
        return gunler;
    }

    private string Sec(string[] dizi) => dizi[_rnd.Next(dizi.Length)];

    private string BenzersizUret(Func<string> uret)
    {
        string deger;
        do deger = uret(); while (!_kullanilanKimlikler.Add(deger));
        return deger;
    }

    /// <summary>T.C. kimlik algoritmasına uyan rastgele (sahte) numara.</summary>
    private string SahteTckn()
    {
        int[] h = new int[11];
        h[0] = _rnd.Next(1, 10);
        for (int i = 1; i < 9; i++) h[i] = _rnd.Next(10);
        int tekler = h[0] + h[2] + h[4] + h[6] + h[8];
        int ciftler = h[1] + h[3] + h[5] + h[7];
        h[9] = ((tekler * 7 - ciftler) % 10 + 10) % 10;
        h[10] = h.Take(10).Sum() % 10;
        return string.Concat(h);
    }

    /// <summary>E-posta için Türkçe harfleri sadeleştirir: "Çağrı" → "cagri".</summary>
    private static string AsciiYap(string metin) => new(metin.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))
        .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i').Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u')
        .Where(char.IsAsciiLetter).ToArray());
}
