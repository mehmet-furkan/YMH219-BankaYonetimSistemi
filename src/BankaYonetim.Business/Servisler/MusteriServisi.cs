using System.Globalization;
using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Data.Depolar;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Musteriler;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public class MusteriServisi : IMusteriServisi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly BankaDbContext _baglam;
    private readonly IRepository<Musteri> _depo;
    private readonly Func<DateTime> _saat;
    private readonly IDenetim? _denetim;

    public MusteriServisi(BankaDbContext baglam, Func<DateTime>? saat = null, IDenetim? denetim = null)
    {
        _baglam = baglam;
        _depo = new Repository<Musteri>(baglam);
        _saat = saat ?? (() => DateTime.Now);
        _denetim = denetim;
    }

    public Musteri Ekle(Musteri musteri)
    {
        Dogrula(musteri);
        musteri.MusteriNo = YeniMusteriNo();
        musteri.KayitTarihi = _saat();
        musteri.Aktif = true;
        _depo.Ekle(musteri);
        _denetim?.Yaz("Müşteri eklendi", musteri.ToString());
        _baglam.KaydetYaDaGeriAl();
        return musteri;
    }

    public void Guncelle(Musteri musteri)
    {
        if (musteri.Id == 0)
            throw new GecersizGirdiException("Güncellenecek müşteri kayıtlı değil.");
        var kayit = _baglam.Entry(musteri);
        try
        {
            Dogrula(musteri);
        }
        catch (BankaException) when (kayit.State != EntityState.Detached)
        {
            // Bağlam uygulama boyunca ortak kullanılıyor: hatalı değerler bellekte kalırsa
            // sonraki herhangi bir kayıtla birlikte veritabanına yazılırdı. Bu yüzden geri alıyoruz.
            kayit.CurrentValues.SetValues(kayit.OriginalValues);
            kayit.State = EntityState.Unchanged;
            throw;
        }

        if (kayit.State == EntityState.Detached)
            _depo.Guncelle(musteri);
        _denetim?.Yaz("Müşteri güncellendi", musteri.ToString());
        _baglam.KaydetYaDaGeriAl();
    }

    public void AktifeAl(int id)
    {
        var musteri = _depo.Bul(id) ?? throw new GecersizGirdiException("Müşteri bulunamadı.");
        musteri.Aktif = true;
        _denetim?.Yaz("Müşteri aktife alındı", musteri.ToString());
        _baglam.KaydetYaDaGeriAl();
    }

    public IReadOnlyList<Sube> Subeler() =>
        _baglam.Subeler.ToList().OrderBy(s => s.Ad, StringComparer.Create(Tr, false)).ToList();

    public Musteri? Bul(int id) => _depo.Bul(id);

    public IReadOnlyList<Musteri> Ara(string? metin, bool pasifleriDeGetir = false)
    {
        // Müşteri sayısı küçük; Türkçe harf duyarlı arama (İ/ı) için belleğe alıp süzüyoruz.
        var hepsi = _depo.Ara(m => pasifleriDeGetir || m.Aktif);
        if (string.IsNullOrWhiteSpace(metin))
            return hepsi.OrderBy(m => m.MusteriNo).ToList();

        string aranan = metin.Trim().ToLower(Tr);
        return hepsi
            .Where(m => AranacakMetinler(m).Any(alan => alan.ToLower(Tr).Contains(aranan)))
            .OrderBy(m => m.MusteriNo)
            .ToList();
    }

    public IReadOnlyList<MusteriSatiri> Listele(string? metin, MusteriTuruSecimi tur = MusteriTuruSecimi.Tumu, bool pasifleriDeGetir = false)
    {
        IEnumerable<Musteri> musteriler = Ara(metin, pasifleriDeGetir);
        musteriler = tur switch
        {
            MusteriTuruSecimi.Bireysel => musteriler.OfType<BireyselMusteri>(),
            MusteriTuruSecimi.Kurumsal => musteriler.OfType<KurumsalMusteri>(),
            _ => musteriler
        };
        var liste = musteriler.ToList();

        // Şube adları ve hesaplar tek sorguda alınır, sonra müşteriye göre gruplanır.
        var subeAdlari = _baglam.Subeler.ToDictionary(s => s.Id, s => s.Ad);
        var idler = liste.Select(m => m.Id).ToList();
        var hesaplar = _baglam.Hesaplar.Where(h => idler.Contains(h.MusteriId)).ToList()
            .ToLookup(h => h.MusteriId);

        return liste.Select(m =>
        {
            var musteriHesaplari = hesaplar[m.Id].OrderBy(h => h.AcilisTarihi).ToList();
            return new MusteriSatiri
            {
                Id = m.Id,
                MusteriNo = m.MusteriNo,
                Tur = m.TurAdi,
                AdUnvan = m.GorunenAd,
                KimlikNo = m.KimlikNo,
                Telefon = m.Telefon,
                Eposta = m.Eposta,
                Sube = subeAdlari.GetValueOrDefault(m.SubeId, ""),
                KayitTarihi = m.KayitTarihi,
                Aktif = m.Aktif,
                HesapSayisi = musteriHesaplari.Count(h => h.AktifMi),
                ToplamTlBakiye = musteriHesaplari
                    .Where(h => h.AktifMi && h.ParaBirimi == ParaBirimi.TRY)
                    .Sum(h => h.Bakiye),
                Hesaplar = musteriHesaplari.Select(h => new HesapSatiri
                {
                    Id = h.Id,
                    Iban = IbanYardimcisi.Bicimle(h.Iban),
                    Tur = h.TurAdi,
                    ParaBirimi = h.ParaBirimi.ToString(),
                    Bakiye = h.Bakiye,
                    AcilisTarihi = h.AcilisTarihi,
                    Durum = h.AktifMi ? "Aktif" : "Kapalı"
                }).ToList()
            };
        }).ToList();
    }

    public SilmeSonucu Sil(int id)
    {
        var musteri = _depo.Bul(id) ?? throw new GecersizGirdiException("Müşteri bulunamadı.");
        var hesaplar = _baglam.Hesaplar.Where(h => h.MusteriId == id).ToList();

        if (hesaplar.Any(h => h.AktifMi))
            throw new BankaException("Aktif hesabı olan müşteri silinemez. Önce hesaplarını kapatın.");

        if (hesaplar.Count == 0)
        {
            _depo.Sil(musteri);
            _denetim?.Yaz("Müşteri silindi", musteri.ToString());
            _baglam.KaydetYaDaGeriAl();
            return SilmeSonucu.Silindi;
        }

        // Kapalı hesapların işlem geçmişi korunmalı; bu yüzden müşteri silinmez, pasife alınır.
        musteri.Aktif = false;
        _denetim?.Yaz("Müşteri pasife alındı", musteri.ToString());
        _baglam.KaydetYaDaGeriAl();
        return SilmeSonucu.PasifeAlindi;
    }

    private void Dogrula(Musteri m)
    {
        if (!KimlikDogrulayici.TelefonGecerliMi(m.Telefon))
            throw new GecersizGirdiException("Telefon 05xx xxx xx xx biçiminde olmalı.");
        if (!KimlikDogrulayici.EpostaGecerliMi(m.Eposta))
            throw new GecersizGirdiException("E-posta adresi geçersiz.");
        if (m.SubeId == 0 && m.Sube is null)
            throw new GecersizGirdiException("Müşterinin şubesi seçilmeli.");

        switch (m)
        {
            case BireyselMusteri b:
                if (string.IsNullOrWhiteSpace(b.Ad) || string.IsNullOrWhiteSpace(b.Soyad))
                    throw new GecersizGirdiException("Ad ve soyad boş olamaz.");
                if (!KimlikDogrulayici.TcknGecerliMi(b.Tckn))
                    throw new GecersizGirdiException("T.C. kimlik numarası geçersiz.");
                if (_baglam.Musteriler.OfType<BireyselMusteri>().Any(x => x.Tckn == b.Tckn && x.Id != b.Id))
                    throw new GecersizGirdiException("Bu T.C. kimlik numarasıyla kayıtlı bir müşteri zaten var.");
                break;

            case KurumsalMusteri k:
                if (string.IsNullOrWhiteSpace(k.Unvan))
                    throw new GecersizGirdiException("Şirket unvanı boş olamaz.");
                if (!KimlikDogrulayici.VergiNoGecerliMi(k.VergiNo))
                    throw new GecersizGirdiException("Vergi numarası 10 haneli olmalı.");
                if (_baglam.Musteriler.OfType<KurumsalMusteri>().Any(x => x.VergiNo == k.VergiNo && x.Id != k.Id))
                    throw new GecersizGirdiException("Bu vergi numarasıyla kayıtlı bir müşteri zaten var.");
                break;
        }
    }

    /// <summary>"M" + 6 hane; var olan en büyük numaranın bir fazlası (M000001, M000002 ...).</summary>
    private string YeniMusteriNo()
    {
        int enBuyuk = _baglam.Musteriler.Select(m => m.MusteriNo).ToList()
            .Select(no => int.TryParse(no.AsSpan(1), out int n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return $"M{enBuyuk + 1:D6}";
    }

    private static IEnumerable<string> AranacakMetinler(Musteri m)
    {
        yield return m.MusteriNo;
        yield return m.GorunenAd;
        yield return m.KimlikNo;
        yield return m.Telefon;
    }
}
