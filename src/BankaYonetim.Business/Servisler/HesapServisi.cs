using System.Globalization;
using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public class HesapServisi : IHesapServisi
{
    /// <summary>Projedeki hayali bankanın 5 haneli banka kodu (IBAN'ın 5-9. haneleri).</summary>
    public const string BankaKodu = "00999";

    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly BankaDbContext _baglam;
    private readonly Func<DateTime> _saat;
    private readonly IIsGunu? _isGunu;
    private readonly IDenetim? _denetim;
    private readonly IKasa? _kasa;

    /// <param name="isGunu">Verilirse işlemler açık iş gününe yazılır ve eski gün kapatılmadan hesap açılamaz.</param>
    /// <param name="kasa">Verilirse açılışta yatırılan nakit, personelin kasasına da yazılır.</param>
    public HesapServisi(BankaDbContext baglam, Func<DateTime>? saat = null, IIsGunu? isGunu = null, IDenetim? denetim = null,
        IKasa? kasa = null)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _saat = saat ?? (isGunu is null ? () => DateTime.Now : isGunu.Simdi);
        _denetim = denetim;
        _kasa = kasa;
    }

    public VadesizHesap VadesizAc(int musteriId, Personel personel, decimal ilkYatirma = 0, decimal gunlukLimit = 50_000m)
    {
        if (gunlukLimit <= 0)
            throw new GecersizGirdiException("Günlük limit sıfırdan büyük olmalı.");
        return Ac(new VadesizHesap { GunlukLimit = gunlukLimit }, musteriId, personel, ilkYatirma);
    }

    public VadeliHesap VadeliAc(int musteriId, Personel personel, DateTime vadeBitis, decimal faizOrani, decimal ilkYatirma,
        VadeTalimati talimat = VadeTalimati.Yenile)
    {
        if (vadeBitis.Date <= _saat().Date)
            throw new GecersizGirdiException("Vade bitiş tarihi bugünden sonra olmalı.");
        if (faizOrani <= 0 || faizOrani >= 1)
            throw new GecersizGirdiException("Faiz oranı 0 ile 1 arasında olmalı (ör. 0,40 = %40).");
        if (ilkYatirma <= 0)
            throw new GecersizGirdiException("Vadeli hesap için ilk yatırma tutarı girilmeli; hesaba sonradan para eklenemez.");
        return Ac(new VadeliHesap { VadeBitis = vadeBitis.Date, FaizOrani = faizOrani, Talimat = talimat }, musteriId, personel, ilkYatirma);
    }

    public DovizHesap DovizAc(int musteriId, Personel personel, ParaBirimi paraBirimi, decimal ilkYatirma = 0)
    {
        DovizHesap.ParaBirimiDogrula(paraBirimi);
        return Ac(new DovizHesap { ParaBirimi = paraBirimi }, musteriId, personel, ilkYatirma);
    }

    public void Kapat(int hesapId)
    {
        var hesap = _baglam.Hesaplar.Find(hesapId) ?? throw new GecersizGirdiException("Hesap bulunamadı.");
        if (_baglam.Krediler.Any(k => k.HesapId == hesapId && (k.Durum == KrediDurumu.Aktif || k.Durum == KrediDurumu.Basvuru)))
            throw new BankaException("Bu hesaba bağlı bir kredi ya da kredi başvurusu var. O kapanmadan hesap kapatılamaz.");
        _baglam.TekIslemde(() =>
        {
            hesap.Kapat(_saat());
            _denetim?.Yaz("Hesap kapatıldı", $"{IbanYardimcisi.Bicimle(hesap.Iban)} ({hesap.TurAdi})");
            return hesap;
        });
    }

    public void TalimatDegistir(int hesapId, VadeTalimati talimat)
    {
        var hesap = _baglam.Hesaplar.Find(hesapId) as VadeliHesap ?? throw new GecersizGirdiException("Vadeli hesap bulunamadı.");
        if (!hesap.AktifMi || hesap.VadeIslendi)
            throw new BankaException("Vadesi işlenmiş ya da kapalı hesabın talimatı değiştirilemez.");
        _baglam.TekIslemde(() =>
        {
            hesap.Talimat = talimat;
            _denetim?.Yaz("Vade talimatı değişti", $"{IbanYardimcisi.Bicimle(hesap.Iban)}: {TalimatAdi(talimat)}");
            return hesap;
        });
    }

    public static string TalimatAdi(VadeTalimati talimat) =>
        talimat == VadeTalimati.Yenile ? "Faiziyle yenile" : "Vadesize aktar";

    public Hesap? IbanIleBul(string iban)
    {
        string temiz = iban.Replace(" ", "").ToUpperInvariant();
        return _baglam.Hesaplar.FirstOrDefault(h => h.Iban == temiz);
    }

    public IReadOnlyList<Hesap> MusteriHesaplari(int musteriId) =>
        _baglam.Hesaplar.Where(h => h.MusteriId == musteriId).OrderBy(h => h.Id).ToList();

    public IReadOnlyList<HesapListesiSatiri> Listele(string? metin, HesapTuruSecimi tur = HesapTuruSecimi.Tumu, bool kapalilariDeGetir = false)
    {
        IQueryable<Hesap> sorgu = _baglam.Hesaplar.Include(h => h.Musteri);
        if (!kapalilariDeGetir)
            sorgu = sorgu.Where(h => h.Durum == HesapDurumu.Aktif);
        // TPH: OfType sorgusu veritabanında "Tip" sütununa göre süzülür.
        sorgu = tur switch
        {
            HesapTuruSecimi.Vadesiz => sorgu.OfType<VadesizHesap>(),
            HesapTuruSecimi.Vadeli => sorgu.OfType<VadeliHesap>(),
            HesapTuruSecimi.Doviz => sorgu.OfType<DovizHesap>(),
            _ => sorgu
        };

        // Hesap sayısı küçük; Türkçe harf duyarlı arama (İ/ı) için belleğe alıp süzüyoruz.
        IEnumerable<Hesap> hesaplar = sorgu.ToList();
        if (!string.IsNullOrWhiteSpace(metin))
        {
            string aranan = metin.Trim().ToLower(Tr);
            string ibanAranan = aranan.Replace(" ", "");
            hesaplar = hesaplar.Where(h =>
                h.Iban.ToLower(Tr).Contains(ibanAranan) ||
                (h.Musteri?.MusteriNo.ToLower(Tr).Contains(aranan) ?? false) ||
                (h.Musteri?.GorunenAd.ToLower(Tr).Contains(aranan) ?? false));
        }

        var simdi = _saat();
        return hesaplar
            .OrderBy(h => h.Musteri?.MusteriNo).ThenBy(h => h.AcilisTarihi)
            .Select(h => new HesapListesiSatiri
            {
                Id = h.Id,
                Iban = IbanYardimcisi.Bicimle(h.Iban),
                MusteriId = h.MusteriId,
                MusteriNo = h.Musteri?.MusteriNo ?? "",
                MusteriAdi = h.Musteri?.GorunenAd ?? "",
                Tur = h.TurAdi,
                ParaBirimi = h.ParaBirimi.ToString(),
                Bakiye = h.Bakiye,
                AcilisTarihi = h.AcilisTarihi,
                Aktif = h.AktifMi,
                VadeBitis = (h as VadeliHesap)?.VadeBitis,
                FaizYuzdesi = (h as VadeliHesap)?.FaizOrani * 100m,
                IslemisFaiz = (h as VadeliHesap)?.FaizHesapla(simdi),
                Talimat = h is VadeliHesap v ? TalimatAdi(v.Talimat) : "",
                TalimatDegisebilir = h is VadeliHesap { AktifMi: true, VadeIslendi: false },
                GunlukLimit = (h as VadesizHesap)?.GunlukLimit
            })
            .ToList();
    }

    public FaizSonucu VadeSonuFaizi(decimal anapara, decimal faizOrani, DateTime vadeBitis) =>
        anapara <= 0 || faizOrani <= 0 ? new FaizSonucu(0m, 0m) : VadeliHesap.FaizOnizle(anapara, faizOrani, _saat(), vadeBitis);

    /// <summary>Bütün hesap türleri için ortak açılış adımları (generic: T hangi hesap türüyse o döner).</summary>
    private T Ac<T>(T hesap, int musteriId, Personel personel, decimal ilkYatirma) where T : Hesap
    {
        _isGunu?.IslemeAcikOlmali();
        var musteri = _baglam.Musteriler.Find(musteriId) ?? throw new GecersizGirdiException("Müşteri bulunamadı.");
        if (!musteri.Aktif)
            throw new BankaException("Pasif müşteriye hesap açılamaz.");
        if (ilkYatirma < 0)
            throw new GecersizGirdiException("İlk yatırma tutarı negatif olamaz.");

        var simdi = _saat();
        hesap.MusteriId = musteri.Id;
        hesap.AcilisTarihi = simdi;
        hesap.Iban = IbanYardimcisi.Uret(BankaKodu, YeniHesapNo());

        return _baglam.TekIslemde(() =>
        {
            if (ilkYatirma > 0)
            {
                hesap.ParaYatir(ilkYatirma);
                hesap.Islemler.Add(new Islem
                {
                    Tur = IslemTuru.Yatirma, Tutar = ilkYatirma, Tarih = simdi,
                    Aciklama = "Hesap açılışı", PersonelId = personel.Id,
                    KasaOturumuId = _kasa?.Hareket(personel.Id, hesap.ParaBirimi, ilkYatirma, giris: true).Id
                });
            }
            _baglam.Hesaplar.Add(hesap);
            _denetim?.Yaz("Hesap açıldı", $"{IbanYardimcisi.Bicimle(hesap.Iban)} ({hesap.TurAdi}), {musteri}, " +
                $"ilk yatırma {ilkYatirma.ToString("N2", Tr)} {hesap.ParaBirimi}");
            return hesap;
        });
    }

    /// <summary>Bankamızın IBAN'larındaki 16 haneli hesap numaralarının en büyüğünün bir fazlası.</summary>
    private long YeniHesapNo()
    {
        // IBAN: TR + 2 kontrol + 5 banka kodu + 1 rezerv + 16 hesap no
        return _baglam.Hesaplar.Select(h => h.Iban).ToList()
            .Where(iban => iban.Length == IbanYardimcisi.Uzunluk && iban.Substring(4, 5) == BankaKodu)
            .Select(iban => long.Parse(iban[10..]))
            .DefaultIfEmpty(0)
            .Max() + 1;
    }
}
