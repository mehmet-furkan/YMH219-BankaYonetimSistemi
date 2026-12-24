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
    private readonly IKasa? _kasa;

    /// <param name="saat">Şimdiki zamanı veren fonksiyon. Testlerde sabit bir tarih verilebilsin diye dışarıdan alınır.</param>
    /// <param name="risk">Yeni işlemleri puanlayan yapay zekâ servisi. Verilmezse işlemler puansız (0) kaydedilir.</param>
    /// <param name="isGunu">Verilirse işlemler açık iş gününe yazılır ve eski gün kapatılmadan işlem yapılamaz.</param>
    /// <param name="kasa">Verilirse yatırma ve çekme, işlemi yapan personelin açık kasasına da yazılır.</param>
    public IslemServisi(BankaDbContext baglam, Func<DateTime>? saat = null, RiskServisi? risk = null,
        IIsGunu? isGunu = null, IDenetim? denetim = null, IKasa? kasa = null)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _saat = saat ?? (isGunu is null ? () => DateTime.Now : isGunu.Simdi);
        _risk = risk;
        _denetim = denetim;
        _kasa = kasa;
    }

    public Islem ParaYatir(string iban, decimal tutar, string aciklama, Personel personel)
    {
        _isGunu?.IslemeAcikOlmali();
        var hesap = HesapGetir(iban);
        hesap.YatirmaDenetle(tutar);
        return _baglam.TekIslemde(() =>
        {
            var islem = YeniIslem(hesap, IslemTuru.Yatirma, tutar, aciklama, personel);
            hesap.ParaYatir(tutar);
            KasayaYaz(islem, hesap);
            Ekle(islem, hesap);
            return islem;
        });
    }

    public Islem ParaCek(string iban, decimal tutar, string aciklama, Personel personel)
    {
        var hesap = HesapGetir(iban);
        return _baglam.TekIslemde(() => CekmeHazirla(hesap, tutar, aciklama, personel));
    }

    public (Islem Giden, Islem Gelen) Havale(string gonderenIban, string aliciIban, decimal tutar, string aciklama, Personel personel)
    {
        var gonderen = HesapGetir(gonderenIban);
        var alici = HesapGetir(aliciIban);
        // Tek veritabanı işlemi: ya iki hesap birden güncellenir ya hiçbiri.
        return _baglam.TekIslemde(() => HavaleHazirla(gonderen, alici, tutar, aciklama, personel));
    }

    /// <summary>
    /// Onaylanan talebin işlemini hazırlar; kaydetmez. OnayServisi talebin durumuyla birlikte tek seferde kaydeder.
    /// Bütün kurallar o anki duruma göre yeniden denetlenir; yönetici yalnızca talepte yazan nedenlere izin vermiş olur.
    /// </summary>
    internal void TalebiUygula(OnayTalebi talep)
    {
        var hesap = HesapGetir(talep.HesapId);
        var isteyen = _baglam.Personeller.Find(talep.IsteyenId)!;
        if (talep.Tur == TalepTuru.Cekme)
            CekmeHazirla(hesap, talep.Tutar, talep.Aciklama, isteyen, talep);
        else
            HavaleHazirla(hesap, HesapGetir(talep.KarsiHesapId!.Value), talep.Tutar, talep.Aciklama, isteyen, talep);
    }

    private Islem CekmeHazirla(Hesap hesap, decimal tutar, string aciklama, Personel personel, OnayTalebi? talep = null)
    {
        _isGunu?.IslemeAcikOlmali();
        hesap.CekimDenetle(tutar, _saat());
        var islem = YeniIslem(hesap, IslemTuru.Cekme, tutar, aciklama, personel);
        islem.OnayTalebiId = talep?.Id;
        bool limitUstu = OnayDenetle(islem, hesap, personel, talep);

        hesap.ParaCek(tutar, islem.Tarih);
        KasayaYaz(islem, hesap);
        Ekle(islem, hesap, limitUstu: limitUstu);
        return islem;
    }

    private (Islem Giden, Islem Gelen) HavaleHazirla(Hesap gonderen, Hesap alici, decimal tutar, string aciklama,
        Personel personel, OnayTalebi? talep = null)
    {
        _isGunu?.IslemeAcikOlmali();
        if (gonderen.Id == alici.Id)
            throw new GecersizGirdiException("Gönderen ve alıcı hesap aynı olamaz.");
        if (gonderen.ParaBirimi != alici.ParaBirimi)
            throw new GecersizGirdiException(
                $"Farklı para birimli hesaplar arasında havale yapılamaz ({gonderen.ParaBirimi} → {alici.ParaBirimi}).");
        gonderen.CekimDenetle(tutar, _saat());
        alici.YatirmaDenetle(tutar);

        var giden = YeniIslem(gonderen, IslemTuru.GidenHavale, tutar, aciklama, personel, alici);
        var gelen = YeniIslem(alici, IslemTuru.GelenHavale, tutar, aciklama, personel, gonderen);
        giden.OnayTalebiId = talep?.Id;
        giden.GrupNo = gelen.GrupNo = Guid.NewGuid().ToString("N");
        bool limitUstu = OnayDenetle(giden, gonderen, personel, talep);

        gonderen.ParaCek(tutar, giden.Tarih);
        alici.ParaYatir(tutar);
        Ekle(giden, gonderen, alici, limitUstu);
        _baglam.Islemler.Add(gelen); // denetime tek satır, gönderen tarafı yazılır
        return (giden, gelen);
    }

    /// <summary>
    /// Gişe işlemi günlük limiti aşıyorsa, şüpheliyse ya da puanlanamadıysa işlemi durdurur (OnayGerekliException).
    /// Yönetici bu engellere takılmaz. Limit aşılıyorsa true döner.
    /// </summary>
    private bool OnayDenetle(Islem islem, Hesap hesap, Personel personel, OnayTalebi? talep)
    {
        var neden = OnayNedeni.Yok;
        decimal kalan = GunlukKalan(hesap, islem.Tarih);
        if (islem.Tutar > kalan)
            neden |= OnayNedeni.Limit;
        if (_risk is not null && !_risk.Puanla(islem, hesap))
            neden |= OnayNedeni.PuanYok;
        if (islem.SupheliMi)
            neden |= OnayNedeni.Risk;

        var izinVerilen = talep?.Neden ?? OnayNedeni.Yok;
        if (!personel.AdminMi && (neden & ~izinVerilen) != OnayNedeni.Yok)
        {
            if (neden.HasFlag(OnayNedeni.Limit))
                throw new LimitAsildiException(((VadesizHesap)hesap).GunlukLimit, Math.Max(0, kalan), neden, islem.RiskPuani, islem.RiskNedeni);
            throw new OnayGerekliException(neden.HasFlag(OnayNedeni.Risk)
                    ? $"Yapay zekâ bu işlemi şüpheli buldu (risk puanı {islem.RiskPuani}/100)."
                    : "Yapay zekâ bu işlemi puanlayamadı.",
                neden, islem.RiskPuani, islem.RiskNedeni);
        }
        return neden.HasFlag(OnayNedeni.Limit);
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
        if (suzgec.MusteriId is int musteriId)
            sorgu = sorgu.Where(i => i.Hesap!.MusteriId == musteriId);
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
                IptalEdildi = i.IptalEdildi,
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
            hesap.TurAdi, hesap.ParaBirimi, hesap.AktifMi, hesap.Bakiye, hesap.ParaGirebilirMi);
    }

    /// <summary>İşlem türünün ekranda görünen Türkçe adı.</summary>
    public static string TurAdi(IslemTuru tur) => tur switch
    {
        IslemTuru.Yatirma => "Para yatırma",
        IslemTuru.Cekme => "Para çekme",
        IslemTuru.GidenHavale => "Giden havale",
        IslemTuru.GelenHavale => "Gelen havale",
        IslemTuru.Faiz => "Faiz",
        IslemTuru.IptalGiris => "İptal (iade)",
        IslemTuru.IptalCikis => "İptal (geri alma)",
        IslemTuru.KrediVerildi => "Kredi",
        IslemTuru.KrediTaksiti => "Kredi taksiti",
        _ => tur.ToString()
    };

    /// <summary>Her kelimenin ilk iki harfi kalır, gerisi yıldız olur: "Deniz Yılmaz" → "De*** Yı****".</summary>
    public static string AdiMaskele(string ad) =>
        string.Join(' ', ad.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(k => k.Length <= 2 ? k : k[..2] + new string('*', k.Length - 2)));

    /// <summary>
    /// Vadesiz hesapta bugünkü çekme ve giden havalelerden sonra kalan günlük limit.
    /// Vadeli ve döviz hesaplarında limit yoktur.
    /// </summary>
    private decimal GunlukKalan(Hesap hesap, DateTime simdi)
    {
        if (hesap is not VadesizHesap vadesiz)
            return decimal.MaxValue;

        var gunBasi = simdi.Date;
        var gunSonu = gunBasi.AddDays(1);
        // SQLite decimal'i metin olarak sakladığı için toplamı SQL'de değil bellekte alıyoruz.
        decimal bugunku = _baglam.Islemler
            .Where(i => i.HesapId == hesap.Id
                        && (i.Tur == IslemTuru.Cekme || i.Tur == IslemTuru.GidenHavale)
                        && !i.IptalEdildi
                        && i.Tarih >= gunBasi && i.Tarih < gunSonu)
            .Select(i => i.Tutar)
            .ToList()
            .Sum();
        return vadesiz.GunlukLimit - bugunku;
    }

    internal Hesap HesapGetir(string iban)
    {
        string temiz = (iban ?? "").Replace(" ", "").ToUpperInvariant();
        return _baglam.Hesaplar.FirstOrDefault(h => h.Iban == temiz)
               ?? throw new GecersizGirdiException($"{iban} numaralı hesap bulunamadı.");
    }

    private Hesap HesapGetir(int id) =>
        _baglam.Hesaplar.Find(id) ?? throw new GecersizGirdiException("Hesap bulunamadı.");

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
        if (islem.GirisMi)
            _risk?.Puanla(islem, hesap); // para çıkışını OnayDenetle puanlar
        return islem;
    }

    /// <summary>Nakit işlemi personelin kasasına yazar: yatırma kasaya girer, çekme kasadan çıkar.</summary>
    private void KasayaYaz(Islem islem, Hesap hesap) =>
        islem.KasaOturumuId = _kasa?.Hareket(islem.PersonelId, hesap.ParaBirimi, islem.Tutar, islem.GirisMi).Id;

    /// <summary>İşlemi ve denetim kaydını bağlama ekler; kaydetmez.</summary>
    private void Ekle(Islem islem, Hesap hesap, Hesap? karsi = null, bool limitUstu = false)
    {
        _baglam.Islemler.Add(islem);
        _denetim?.Yaz(TurAdi(islem.Tur), IbanYardimcisi.Bicimle(hesap.Iban) +
            (karsi is null ? "" : $" → {IbanYardimcisi.Bicimle(karsi.Iban)}") +
            $", {islem.Tutar.ToString("N2", Tr)} {hesap.ParaBirimi}" +
            (limitUstu ? " (günlük limitin üstünde, yönetici yetkisiyle)" : ""));
    }
}
