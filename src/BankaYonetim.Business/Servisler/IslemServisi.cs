using System.Globalization;
using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Data;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public class IslemServisi : IIslemServisi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _saat;
    private readonly RiskServisi? _risk;
    private readonly IIsGunu? _isGunu;
    private readonly IDenetim? _denetim;

    /// <param name="saat">Şimdiki zamanı veren fonksiyon. Testlerde sabit bir tarih verilebilsin diye dışarıdan alınır.</param>
    /// <param name="risk">Yeni işlemleri puanlayan yapay zekâ servisi. Verilmezse işlemler puansız (0) kaydedilir.</param>
    /// <param name="isGunu">Verilirse işlemler açık iş gününe yazılır ve eski gün kapatılmadan işlem yapılamaz.</param>
    public IslemServisi(BankaDbContext baglam, Func<DateTime>? saat = null, RiskServisi? risk = null,
        IIsGunu? isGunu = null, IDenetim? denetim = null)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _saat = saat ?? (isGunu is null ? () => DateTime.Now : isGunu.Simdi);
        _risk = risk;
        _denetim = denetim;
    }

    public Islem ParaYatir(string iban, decimal tutar, string aciklama, Personel personel)
    {
        _isGunu?.IslemeAcikOlmali();
        var hesap = HesapGetir(iban);
        hesap.ParaYatir(tutar);
        var islem = YeniIslem(hesap, IslemTuru.Yatirma, tutar, aciklama, personel);
        Kaydet();
        return islem;
    }

    public Islem ParaCek(string iban, decimal tutar, string aciklama, Personel personel)
    {
        _isGunu?.IslemeAcikOlmali();
        var hesap = HesapGetir(iban);
        var simdi = _saat();
        Hesap.TutarDogrula(tutar);
        GunlukLimitDenetle(hesap, tutar, simdi, personel);
        hesap.ParaCek(tutar, simdi);
        var islem = YeniIslem(hesap, IslemTuru.Cekme, tutar, aciklama, personel);
        Kaydet();
        return islem;
    }

    public (Islem Giden, Islem Gelen) Havale(string gonderenIban, string aliciIban, decimal tutar, string aciklama, Personel personel)
    {
        _isGunu?.IslemeAcikOlmali();
        var gonderen = HesapGetir(gonderenIban);
        var alici = HesapGetir(aliciIban);
        if (gonderen.Id == alici.Id)
            throw new GecersizGirdiException("Gönderen ve alıcı hesap aynı olamaz.");
        if (gonderen.ParaBirimi != alici.ParaBirimi)
            throw new GecersizGirdiException(
                $"Farklı para birimli hesaplar arasında havale yapılamaz ({gonderen.ParaBirimi} → {alici.ParaBirimi}).");

        var simdi = _saat();
        Hesap.TutarDogrula(tutar);
        GunlukLimitDenetle(gonderen, tutar, simdi, personel);

        using var vtIslemi = _baglam.Database.BeginTransaction();
        try
        {
            gonderen.ParaCek(tutar, simdi);   // önce gönderenden düşülür
            alici.ParaYatir(tutar);           // alıcı kapalıysa burada hata çıkar; geri alma aşağıda

            var giden = YeniIslem(gonderen, IslemTuru.GidenHavale, tutar, aciklama, personel, alici);
            var gelen = YeniIslem(alici, IslemTuru.GelenHavale, tutar, aciklama, personel, gonderen);

            _baglam.SaveChanges();
            vtIslemi.Commit();
            return (giden, gelen);
        }
        catch
        {
            vtIslemi.Rollback();
            _baglam.BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }

    public IReadOnlyList<Islem> HesapDokumu(int hesapId) =>
        _baglam.Islemler.Where(i => i.HesapId == hesapId)
            .OrderByDescending(i => i.Tarih).ThenByDescending(i => i.Id)
            .ToList();

    public IReadOnlyList<IslemSatiri> Listele(IslemSuzgeci suzgec)
    {
        IQueryable<Islem> sorgu = _baglam.Islemler
            .Include(i => i.Hesap!).ThenInclude(h => h.Musteri)
            .Include(i => i.KarsiHesap)
            .Include(i => i.Personel);

        // Tarih ve tür süzgeçleri veritabanında uygulanır.
        if (suzgec.Baslangic is DateTime bas)
            sorgu = sorgu.Where(i => i.Tarih >= bas.Date);
        if (suzgec.Bitis is DateTime bit)
        {
            var ertesiGun = bit.Date.AddDays(1); // bitiş günü de dahil
            sorgu = sorgu.Where(i => i.Tarih < ertesiGun);
        }
        if (suzgec.Tur is IslemTuru tur)
            sorgu = sorgu.Where(i => i.Tur == tur);

        // SQLite decimal'i metin olarak sakladığı için tutar süzgeci ve Türkçe harf duyarlı arama bellekte yapılır.
        IEnumerable<Islem> islemler = sorgu.ToList();
        if (suzgec.EnAzTutar is decimal enAz)
            islemler = islemler.Where(i => i.Tutar >= enAz);
        if (suzgec.EnCokTutar is decimal enCok)
            islemler = islemler.Where(i => i.Tutar <= enCok);
        if (!string.IsNullOrWhiteSpace(suzgec.Metin))
        {
            string aranan = suzgec.Metin.Trim().ToLower(Tr);
            string ibanAranan = aranan.Replace(" ", "");
            islemler = islemler.Where(i =>
                i.Hesap!.Iban.ToLower(Tr).Contains(ibanAranan) ||
                (i.KarsiHesap?.Iban.ToLower(Tr).Contains(ibanAranan) ?? false) ||
                (i.Hesap.Musteri?.MusteriNo.ToLower(Tr).Contains(aranan) ?? false) ||
                (i.Hesap.Musteri?.GorunenAd.ToLower(Tr).Contains(aranan) ?? false) ||
                i.Aciklama.ToLower(Tr).Contains(aranan));
        }

        return islemler
            .OrderByDescending(i => i.Tarih).ThenByDescending(i => i.Id)
            .Take(suzgec.EnFazlaSatir)
            .Select(i => new IslemSatiri
            {
                Id = i.Id,
                Tarih = i.Tarih,
                Iban = IbanYardimcisi.Bicimle(i.Hesap!.Iban),
                MusteriNo = i.Hesap.Musteri?.MusteriNo ?? "",
                MusteriAdi = i.Hesap.Musteri?.GorunenAd ?? "",
                Tur = TurAdi(i.Tur),
                Giris = i.GirisMi,
                Tutar = i.Tutar,
                ParaBirimi = i.Hesap.ParaBirimi.ToString(),
                KarsiIban = i.KarsiHesap is null ? "" : IbanYardimcisi.Bicimle(i.KarsiHesap.Iban),
                Aciklama = i.Aciklama,
                Personel = i.Personel?.AdSoyad ?? "",
                RiskPuani = i.RiskPuani,
                Supheli = i.IncelemeDurumu == IncelemeDurumu.Supheli ||
                          (i.SupheliMi && i.IncelemeDurumu == IncelemeDurumu.Bekliyor)
            })
            .ToList();
    }

    public HesapOnizleme? HesapOnizle(string? iban)
    {
        if (!IbanYardimcisi.GecerliMi(iban))
            return null;
        string temiz = iban!.Replace(" ", "").ToUpperInvariant();
        var hesap = _baglam.Hesaplar.Include(h => h.Musteri).FirstOrDefault(h => h.Iban == temiz);
        if (hesap is null)
            return null;
        return new HesapOnizleme(IbanYardimcisi.Bicimle(hesap.Iban), AdiMaskele(hesap.Musteri?.GorunenAd ?? ""),
            hesap.TurAdi, hesap.ParaBirimi, hesap.AktifMi, hesap.Bakiye);
    }

    /// <summary>İşlem türünün ekranda görünen Türkçe adı.</summary>
    public static string TurAdi(IslemTuru tur) => tur switch
    {
        IslemTuru.Yatirma => "Para yatırma",
        IslemTuru.Cekme => "Para çekme",
        IslemTuru.GidenHavale => "Giden havale",
        IslemTuru.GelenHavale => "Gelen havale",
        IslemTuru.Faiz => "Faiz",
        _ => tur.ToString()
    };

    /// <summary>Her kelimenin ilk iki harfi kalır, gerisi yıldız olur: "Deniz Yılmaz" → "De*** Yı****".</summary>
    public static string AdiMaskele(string ad) =>
        string.Join(' ', ad.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(k => k.Length <= 2 ? k : k[..2] + new string('*', k.Length - 2)));

    /// <summary>
    /// Vadesiz hesapta bugün yapılan çekme + giden havale toplamı ile yeni tutar günlük limiti aşamaz.
    /// Admin (şube müdürü) yetkisiyle yapılan işlemlerde limit uygulanmaz.
    /// </summary>
    private void GunlukLimitDenetle(Hesap hesap, decimal tutar, DateTime simdi, Personel personel)
    {
        if (hesap is not VadesizHesap vadesiz || personel.AdminMi)
            return;

        var gunBasi = simdi.Date;
        var gunSonu = gunBasi.AddDays(1);
        // SQLite decimal'i metin olarak sakladığı için toplamı SQL'de değil bellekte alıyoruz.
        decimal bugunku = _baglam.Islemler
            .Where(i => i.HesapId == hesap.Id
                        && (i.Tur == IslemTuru.Cekme || i.Tur == IslemTuru.GidenHavale)
                        && i.Tarih >= gunBasi && i.Tarih < gunSonu)
            .Select(i => i.Tutar)
            .ToList()
            .Sum();

        if (bugunku + tutar > vadesiz.GunlukLimit)
            throw new LimitAsildiException(vadesiz.GunlukLimit, Math.Max(0, vadesiz.GunlukLimit - bugunku));
    }

    private Hesap HesapGetir(string iban)
    {
        string temiz = (iban ?? "").Replace(" ", "").ToUpperInvariant();
        return _baglam.Hesaplar.FirstOrDefault(h => h.Iban == temiz)
               ?? throw new GecersizGirdiException($"{iban} numaralı hesap bulunamadı.");
    }

    private Islem YeniIslem(Hesap hesap, IslemTuru tur, decimal tutar, string aciklama, Personel personel, Hesap? karsi = null)
    {
        var islem = new Islem
        {
            Tur = tur,
            Tutar = tutar,
            Tarih = _saat(),
            Aciklama = aciklama ?? "",
            HesapId = hesap.Id,
            KarsiHesapId = karsi?.Id,
            PersonelId = personel.Id
        };
        _risk?.Puanla(islem, hesap);
        _baglam.Islemler.Add(islem);
        // Havalenin iki kaydı vardır; denetime tek satır, gönderen tarafı yazılır.
        if (tur != IslemTuru.GelenHavale)
            _denetim?.Yaz(TurAdi(tur), $"{IbanYardimcisi.Bicimle(hesap.Iban)}" +
                (karsi is null ? "" : $" → {IbanYardimcisi.Bicimle(karsi.Iban)}") + $", {tutar.ToString("N2", Tr)} {hesap.ParaBirimi}");
        return islem;
    }

    private void Kaydet()
    {
        try
        {
            _baglam.SaveChanges();
        }
        catch
        {
            _baglam.BellektekiDegisiklikleriGeriAl();
            throw;
        }
    }
}
