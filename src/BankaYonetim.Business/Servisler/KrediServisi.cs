using System.Globalization;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.Entities.Musteriler;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <param name="DigerTaksitler">Müşterinin beyan ettiği, başka bankalardaki aylık taksitleri.</param>
public record KrediBasvurusu(int MusteriId, int HesapId, decimal Tutar, int VadeAy, decimal AylikFaiz, decimal AylikGelir, decimal DigerTaksitler);

/// <summary>Başvuru kaydedilmeden önce ekranda gösterilen hesap.</summary>
public record KrediOnizleme(IReadOnlyList<KrediTaksiti> Plan, IReadOnlyList<PuanSatiri> Puanlar)
{
    public decimal AylikTaksit => Plan[0].Tutar;
    public decimal ToplamOdeme => Plan.Sum(t => t.Tutar);
    public int Puan => Puanlar.Sum(p => p.Puan);
}

public enum KrediSuzgeci { Basvurular, Aktif, Geciken, Tumu }

/// <summary>Krediler ekranının bir satırı.</summary>
public record KrediSatiri(int Id, string KrediNo, int MusteriId, string Musteri, string Iban, DateTime BasvuruZamani, decimal Tutar, int VadeAy,
    decimal FaizYuzdesi, decimal AylikTaksit, decimal KalanAnapara, string Odenen, int SonrakiSira, DateTime? SonrakiVade, decimal SonrakiOdeme, int GecikenGun,
    int Puan, string Basvuran, KrediDurumu Durum, string KararNotu)
{
    public string DurumAdi => Durum switch
    {
        KrediDurumu.Basvuru => "Onay bekliyor",
        KrediDurumu.Aktif => GecikenGun > 0 ? $"{GecikenGun} gün gecikti" : "Ödeniyor",
        KrediDurumu.Reddedildi => "Reddedildi",
        _ => "Kapandı"
    };
}

/// <summary>İhtiyaç kredisi: başvuru, yönetici kararı ve taksit tahsilatı.</summary>
public class KrediServisi
{
    public const decimal EnAzTutar = 5_000m;
    public const decimal EnCokTutar = 1_000_000m;
    public const int EnAzVade = 3;

    /// <summary>Vadesine bundan çok kalan taksit önceden alınmaz (erken ödeme indirimi hesaplanmadığı için).</summary>
    private const int ErkenOdemeGunu = 31;

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly BankaDbContext _baglam;
    private readonly IIsGunu _isGunu;
    private readonly IDenetim _denetim;

    public KrediServisi(BankaDbContext baglam, IIsGunu isGunu, IDenetim denetim)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _denetim = denetim;
    }

    /// <summary>Başvuruyu denetler; ödeme planını ve puanı hesaplar. Hiçbir şey kaydetmez.</summary>
    public KrediOnizleme Onizle(KrediBasvurusu b)
    {
        if (b.Tutar < EnAzTutar || b.Tutar > EnCokTutar || decimal.Round(b.Tutar, 2) != b.Tutar)
            throw new GecersizGirdiException($"Kredi tutarı {EnAzTutar.ToString("N0", Tr)} ile {EnCokTutar.ToString("N0", Tr)} TL arasında olmalı.");
        int enCokVade = BankaOranlari.AzamiKrediVadesi(b.Tutar);
        if (b.VadeAy < EnAzVade || b.VadeAy > enCokVade)
            throw new GecersizGirdiException($"Bu tutar için vade {EnAzVade} ile {enCokVade} ay arasında olmalı.");
        if (b.AylikFaiz is <= 0 or > 0.10m)
            throw new GecersizGirdiException("Aylık faiz %0 ile %10 arasında olmalı.");
        if (b.DigerTaksitler < 0 || b.DigerTaksitler > Hesap.EnYuksekTekIslem || b.AylikGelir > Hesap.EnYuksekTekIslem)
            throw new GecersizGirdiException($"Gelir ve diğer taksitler 0 ile {Hesap.EnYuksekTekIslem.ToString("N0", Tr)} TL arasında olmalı.");

        var plan = KrediHesaplayici.OdemePlani(b.Tutar, b.VadeAy, b.AylikFaiz, _isGunu.Bugun);
        var (bizdeki, gecikme) = MusteriGecmisi(b.MusteriId);
        return new KrediOnizleme(plan, KrediPuanKarti.Hesapla(b.AylikGelir, b.DigerTaksitler + bizdeki, plan[0].Tutar, gecikme));
    }

    public Kredi Basvur(KrediBasvurusu b, Personel personel)
    {
        _isGunu.IslemeAcikOlmali();
        var musteri = _baglam.Musteriler.Find(b.MusteriId) ?? throw new GecersizGirdiException("Müşteri seçilmeli.");
        if (musteri is not BireyselMusteri || !musteri.Aktif)
            throw new BankaException("İhtiyaç kredisi yalnızca aktif bireysel müşterilere verilir.");
        BagliHesap(b.HesapId, b.MusteriId);
        if (_baglam.Krediler.Any(k => k.MusteriId == b.MusteriId && k.Durum == KrediDurumu.Basvuru))
            throw new BankaException("Müşterinin karar bekleyen bir başvurusu zaten var.");
        var onizleme = Onizle(b);

        return _baglam.TekIslemde(() =>
        {
            var kredi = new Kredi
            {
                KrediNo = YeniKrediNo(), MusteriId = b.MusteriId, HesapId = b.HesapId, Tutar = b.Tutar, VadeAy = b.VadeAy,
                AylikFaiz = b.AylikFaiz, AylikGelir = b.AylikGelir, DigerTaksitler = b.DigerTaksitler,
                Puan = onizleme.Puan, PuanAyrintisi = string.Join("\n", onizleme.Puanlar),
                BasvuranId = personel.Id, BasvuruZamani = _isGunu.Simdi()
            };
            _baglam.Krediler.Add(kredi);
            _denetim.Yaz("Kredi başvurusu alındı", $"{Metin(kredi)}, {musteri}, puan {kredi.Puan}");
            return kredi;
        });
    }

    /// <summary>Başvuruyu onaylar: para bağlı hesaba geçer, ödeme planı oluşur. İkisi tek işlemde kaydedilir.</summary>
    public void Onayla(int krediId, Personel yonetici)
    {
        var kredi = KararaHazirla(krediId, yonetici);
        var hesap = BagliHesap(kredi.HesapId, kredi.MusteriId);
        _baglam.TekIslemde(() =>
        {
            var simdi = _isGunu.Simdi();
            kredi.Onayla(yonetici, simdi);
            hesap.ParaYatir(kredi.Tutar);
            _baglam.Islemler.Add(new Islem
            {
                Tur = IslemTuru.KrediVerildi, Tutar = kredi.Tutar, Tarih = simdi, Aciklama = $"{kredi.KrediNo} ihtiyaç kredisi",
                HesapId = hesap.Id, PersonelId = yonetici.Id, Otomatik = true
            });
            _denetim.Yaz("Kredi onaylandı", $"{Metin(kredi)}, {IbanYardimcisi.Bicimle(hesap.Iban)} hesabına aktarıldı");
            return 0;
        });
    }

    public void Reddet(int krediId, string gerekce, Personel yonetici)
    {
        var kredi = KararaHazirla(krediId, yonetici);
        gerekce = (gerekce ?? "").Trim();
        if (gerekce.Length is 0 or > 200)
            throw new GecersizGirdiException("Ret gerekçesi yazılmalı (en fazla 200 karakter).");
        _baglam.TekIslemde(() =>
        {
            kredi.Reddet(yonetici, _isGunu.Simdi(), gerekce);
            _denetim.Yaz("Kredi reddedildi", $"{Metin(kredi)}: {gerekce}");
            return 0;
        });
    }

    /// <summary>
    /// Sıradaki taksiti bağlı hesaptan tahsil eder; gecikmişse gecikme bedelini de alır. Yalnızca tam taksit ödenir.
    /// </summary>
    /// <param name="taksitSirasi">Ekranda görülüp onaylanan taksit. Bu arada ödendiyse sıradaki taksit yanlışlıkla çekilmez.</param>
    /// <returns>Hesaptan çekilen toplam.</returns>
    public decimal TaksitOde(int krediId, int taksitSirasi, Personel personel)
    {
        _isGunu.IslemeAcikOlmali();
        var kredi = Getir(krediId);
        if (kredi.SiradakiTaksit is { } sirada && sirada.Sira != taksitSirasi)
            throw new KayitDegistiException();
        if (kredi.Durum == KrediDurumu.Aktif && kredi.SiradakiTaksit is { } taksit &&
            taksit.VadeTarihi > _isGunu.Bugun.AddDays(ErkenOdemeGunu))
            throw new BankaException($"Sıradaki taksitin vadesi {taksit.VadeTarihi:dd.MM.yyyy}; bu kadar erken ödeme alınmıyor.");
        return _baglam.TekIslemde(() =>
        {
            decimal tutar = Tahsil(_baglam, kredi, _isGunu.Simdi(), personel, otomatik: false);
            _denetim.Yaz("Kredi taksiti ödendi", $"{kredi.KrediNo}, {tutar.ToString("N2", Tr)} TL");
            return tutar;
        });
    }

    /// <summary>Sıradaki taksiti bağlı hesaptan çeker; kaydetmez. Elle ödeme de gün sonu da bu metodu kullanır.</summary>
    internal static decimal Tahsil(BankaDbContext baglam, Kredi kredi, DateTime zaman, Personel personel, bool otomatik)
    {
        int sira = kredi.SiradakiTaksit?.Sira ?? 0;
        decimal tutar = kredi.SiradakiniOde(zaman);
        kredi.Hesap!.ParaCek(tutar, zaman);
        baglam.Islemler.Add(new Islem
        {
            Tur = IslemTuru.KrediTaksiti, Tutar = tutar, Tarih = zaman, HesapId = kredi.HesapId, PersonelId = personel.Id,
            Aciklama = $"{kredi.KrediNo} {sira}/{kredi.VadeAy}. taksit" + (otomatik ? " (otomatik)" : ""), Otomatik = true
        });
        return tutar;
    }

    public IReadOnlyList<KrediSatiri> Listele(KrediSuzgeci suzgec, int? musteriId = null)
    {
        var bugun = _isGunu.Bugun;
        IQueryable<Kredi> sorgu = _baglam.Krediler.AsNoTracking().Include(k => k.Taksitler).Include(k => k.Musteri).Include(k => k.Hesap).Include(k => k.Basvuran);
        if (musteriId is int id)
            sorgu = sorgu.Where(k => k.MusteriId == id);
        sorgu = suzgec switch
        {
            KrediSuzgeci.Basvurular => sorgu.Where(k => k.Durum == KrediDurumu.Basvuru),
            KrediSuzgeci.Aktif => sorgu.Where(k => k.Durum == KrediDurumu.Aktif),
            KrediSuzgeci.Geciken => sorgu.Where(k => k.Durum == KrediDurumu.Aktif && k.Taksitler.Any(t => t.OdemeTarihi == null && t.VadeTarihi < bugun)),
            _ => sorgu
        };
        return sorgu.OrderByDescending(k => k.Id).ToList().Select(k =>
        {
            var sonraki = k.Durum == KrediDurumu.Aktif ? k.SiradakiTaksit : null;
            decimal taksit = k.Taksitler.Count > 0 ? k.Taksitler.MinBy(t => t.Sira)!.Tutar
                : KrediHesaplayici.AylikTaksit(k.Tutar, k.VadeAy, k.AylikFaiz, BankaOranlari.Kkdf + BankaOranlari.Bsmv);
            return new KrediSatiri(k.Id, k.KrediNo, k.MusteriId, k.Musteri!.GorunenAd, IbanYardimcisi.Bicimle(k.Hesap!.Iban), k.BasvuruZamani,
                k.Tutar, k.VadeAy, k.AylikFaiz * 100m, taksit, k.KalanAnapara,
                k.Taksitler.Count == 0 ? "" : $"{k.Taksitler.Count(t => t.Odendi)}/{k.VadeAy}",
                sonraki?.Sira ?? 0, sonraki?.VadeTarihi, sonraki is null ? 0m : sonraki.Tutar + sonraki.GecikmeBedeli(bugun, k.AylikFaiz),
                sonraki?.GecikenGun(bugun) ?? 0, k.Puan, k.Basvuran!.AdSoyad, k.Durum, k.KararNotu);
        }).ToList();
    }

    /// <summary>Ödeme planı penceresi için kredinin tamamı.</summary>
    public Kredi Detay(int krediId) =>
        _baglam.Krediler.AsNoTracking().Include(k => k.Taksitler.OrderBy(t => t.Sira)).Include(k => k.Musteri).Include(k => k.Hesap)
            .Include(k => k.KararVeren).FirstOrDefault(k => k.Id == krediId) ?? throw new GecersizGirdiException("Kredi bulunamadı.");

    public int BekleyenBasvuru() => _baglam.Krediler.Count(k => k.Durum == KrediDurumu.Basvuru);

    /// <summary>Müşterinin bankamızdaki aylık taksit yükü ve bugüne kadar geciken taksit sayısı.</summary>
    private (decimal AylikTaksit, int GecikenTaksit) MusteriGecmisi(int musteriId)
    {
        var bugun = _isGunu.Bugun;
        var krediler = _baglam.Krediler.AsNoTracking().Include(k => k.Taksitler).Where(k => k.MusteriId == musteriId).ToList();
        decimal taksit = krediler.Where(k => k.Durum == KrediDurumu.Aktif).Sum(k => k.SiradakiTaksit?.Tutar ?? 0m);
        return (taksit, krediler.SelectMany(k => k.Taksitler).Count(t => t.GecikenGun(t.Odendi ? t.OdemeTarihi!.Value : bugun) > 0));
    }

    private VadesizHesap BagliHesap(int hesapId, int musteriId)
    {
        if (_baglam.Hesaplar.Find(hesapId) is not VadesizHesap hesap || hesap.MusteriId != musteriId)
            throw new GecersizGirdiException("Kredi için müşterinin kendi vadesiz TL hesabı seçilmeli.");
        return hesap.AktifMi ? hesap : throw new HesapKapaliException(hesap.Iban);
    }

    private Kredi KararaHazirla(int krediId, Personel yonetici)
    {
        Yetki.AdminIste(yonetici);
        _isGunu.IslemeAcikOlmali();
        var kredi = Getir(krediId);
        if (kredi.BasvuranId == yonetici.Id)
            throw new BankaException("Kendi aldığınız başvuruya siz karar veremezsiniz; başvuruyu gişe almalı.");
        return kredi;
    }

    private Kredi Getir(int krediId)
    {
        var kredi = _baglam.Krediler.Include(k => k.Taksitler).Include(k => k.Hesap).FirstOrDefault(k => k.Id == krediId)
            ?? throw new GecersizGirdiException("Kredi bulunamadı.");
        _baglam.Entry(kredi).Reload(); // başka pencerede karara bağlanmış ya da ödenmiş olabilir
        foreach (var taksit in kredi.Taksitler)
            _baglam.Entry(taksit).Reload();
        return kredi;
    }

    /// <summary>"K" + 6 hane; var olan en büyük numaranın bir fazlası.</summary>
    private string YeniKrediNo()
    {
        int enBuyuk = _baglam.Krediler.Select(k => k.KrediNo).ToList().Select(no => int.Parse(no.AsSpan(1))).DefaultIfEmpty(0).Max();
        return $"K{enBuyuk + 1:D6}";
    }

    private static string Metin(Kredi k) => $"{k.KrediNo}, {k.Tutar.ToString("N2", Tr)} TL, {k.VadeAy} ay";
}
