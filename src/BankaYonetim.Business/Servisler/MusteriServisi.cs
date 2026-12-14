using System.Globalization;
using BankaYonetim.Data;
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

    public MusteriServisi(BankaDbContext baglam, Func<DateTime>? saat = null)
    {
        _baglam = baglam;
        _depo = new Repository<Musteri>(baglam);
        _saat = saat ?? (() => DateTime.Now);
    }

    public Musteri Ekle(Musteri musteri)
    {
        Dogrula(musteri);
        musteri.MusteriNo = YeniMusteriNo();
        musteri.KayitTarihi = _saat();
        musteri.Aktif = true;
        _depo.Ekle(musteri);
        _depo.Kaydet();
        return musteri;
    }

    public void Guncelle(Musteri musteri)
    {
        if (musteri.Id == 0)
            throw new GecersizGirdiException("Güncellenecek müşteri kayıtlı değil.");
        Dogrula(musteri);
        if (_baglam.Entry(musteri).State == EntityState.Detached)
            _depo.Guncelle(musteri);
        _depo.Kaydet();
    }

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

    public SilmeSonucu Sil(int id)
    {
        var musteri = _depo.Bul(id) ?? throw new GecersizGirdiException("Müşteri bulunamadı.");
        var hesaplar = _baglam.Hesaplar.Where(h => h.MusteriId == id).ToList();

        if (hesaplar.Any(h => h.AktifMi))
            throw new BankaException("Aktif hesabı olan müşteri silinemez. Önce hesaplarını kapatın.");

        if (hesaplar.Count == 0)
        {
            _depo.Sil(musteri);
            _depo.Kaydet();
            return SilmeSonucu.Silindi;
        }

        // Kapalı hesapların işlem geçmişi korunmalı; bu yüzden müşteri silinmez, pasife alınır.
        musteri.Aktif = false;
        _depo.Kaydet();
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
