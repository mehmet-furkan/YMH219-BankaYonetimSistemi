using System.Globalization;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>Nakit işlem yapan servislerin kasayı güncellemek için kullandığı arayüz.</summary>
public interface IKasa
{
    /// <summary>
    /// Personelin açık kasasına nakit girişi ya da çıkışı yazar; kaydetmez. Hesap hareketiyle aynı veritabanı
    /// işleminde kaydedilir: ya ikisi birden değişir ya hiçbiri.
    /// </summary>
    /// <returns>Hareketin yazıldığı kasa oturumu.</returns>
    KasaOturumu Hareket(int personelId, ParaBirimi birim, decimal tutar, bool giris);
}

/// <summary>Kasa ekranının bir satırı: bir oturumun tek para birimindeki durumu.</summary>
public record KasaSatiri(int OturumId, DateTime IsTarihi, string Personel, string ParaBirimi, decimal Acilis, decimal Giris,
    decimal Cikis, decimal Beklenen, decimal? Sayilan, decimal? Fark, bool Acik, string Aciklama)
{
    public string Durum => Acik ? "Açık" : Fark == 0 ? "Kapandı" : Fark > 0 ? "Fazla çıktı" : "Eksik çıktı";
}

/// <summary>Personelin günlük nakit kasası: açılış, sayım ve kapanış.</summary>
public class KasaServisi : IKasa
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly BankaDbContext _baglam;
    private readonly IIsGunu _isGunu;
    private readonly IDenetim _denetim;

    public KasaServisi(BankaDbContext baglam, IIsGunu isGunu, IDenetim denetim)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _denetim = denetim;
    }

    /// <summary>Personelin açık kasası; yoksa null.</summary>
    public KasaOturumu? AcikKasa(int personelId) =>
        _baglam.KasaOturumlari.Include(k => k.Bakiyeler).Include(k => k.Personel)
            .FirstOrDefault(k => k.PersonelId == personelId && k.Acik);

    /// <summary>Kapanmayı bekleyen bütün kasalar (gün sonu ve yönetici için).</summary>
    public IReadOnlyList<KasaOturumu> AcikKasalar() =>
        _baglam.KasaOturumlari.Include(k => k.Bakiyeler).Include(k => k.Personel).Where(k => k.Acik).OrderBy(k => k.Id).ToList();

    public KasaOturumu Ac(Personel personel, IReadOnlyDictionary<ParaBirimi, decimal> acilis)
    {
        _isGunu.IslemeAcikOlmali();
        if (AcikKasa(personel.Id) is not null)
            throw new KasaException("Zaten açık bir kasanız var.");
        if (acilis.Values.Any(t => t < 0))
            throw new GecersizGirdiException("Açılış tutarı negatif olamaz.");

        var simdi = _isGunu.Simdi();
        return _baglam.TekIslemde(() =>
        {
            var kasa = new KasaOturumu
            {
                PersonelId = personel.Id, IsTarihi = simdi.Date, AcilisZamani = simdi,
                Bakiyeler = Enum.GetValues<ParaBirimi>()
                    .Select(b => new KasaBakiyesi { ParaBirimi = b, Acilis = acilis.GetValueOrDefault(b) }).ToList()
            };
            _baglam.KasaOturumlari.Add(kasa);
            _denetim.Yaz("Kasa açıldı", $"{personel.AdSoyad}: " + Yaz(kasa.Bakiyeler.Select(b => (b.ParaBirimi, b.Acilis))));
            return kasa;
        });
    }

    /// <summary>
    /// Sayımı yazıp kasayı kapatır. Personel kendi kasasını, yönetici herkesinkini kapatabilir.
    /// Eski günden açık kalan kasa da kapatılabilir; gün sonu bunu bekler.
    /// </summary>
    public KasaOturumu Kapat(int oturumId, IReadOnlyDictionary<ParaBirimi, decimal> sayilan, string aciklama, Personel kapatan)
    {
        var kasa = _baglam.KasaOturumlari.Include(k => k.Bakiyeler).Include(k => k.Personel).FirstOrDefault(k => k.Id == oturumId)
            ?? throw new GecersizGirdiException("Kasa bulunamadı.");
        if (kasa.PersonelId != kapatan.Id)
            Yetki.AdminIste(kapatan);

        return _baglam.TekIslemde(() =>
        {
            kasa.Kapat(sayilan, aciklama, kapatan, _isGunu.Simdi());
            var farklar = kasa.Bakiyeler.Where(b => b.Fark != 0).Select(b => (b.ParaBirimi, b.Fark!.Value)).ToList();
            _denetim.Yaz("Kasa kapatıldı", $"{kasa.Personel!.AdSoyad}: " +
                (farklar.Count == 0 ? "fark yok" : $"fark {Yaz(farklar)} ({kasa.FarkAciklamasi})"));
            return kasa;
        });
    }

    public KasaOturumu Hareket(int personelId, ParaBirimi birim, decimal tutar, bool giris)
    {
        var kasa = AcikKasa(personelId) ?? throw new KasaException(
            $"{_baglam.Personeller.Find(personelId)?.AdSoyad} adına açık kasa yok. Nakit işlem için önce Kasa ekranından kasa açılmalı.");
        kasa.Hareket(birim, tutar, giris);
        return kasa;
    }

    /// <summary>Son kasalar, yeniden eskiye. Yönetici herkesinkini, gişe yalnızca kendisininkini görür.</summary>
    public IReadOnlyList<KasaSatiri> Listele(Personel bakan, int enFazlaOturum = 60) =>
        _baglam.KasaOturumlari.AsNoTracking().Include(k => k.Bakiyeler).Include(k => k.Personel)
            .Where(k => bakan.Rol == RolTipi.Admin || k.PersonelId == bakan.Id)
            .OrderByDescending(k => k.Id).Take(enFazlaOturum)
            .ToList()
            .SelectMany(k => k.Bakiyeler.OrderBy(b => b.ParaBirimi).Select(b => new KasaSatiri(k.Id, k.IsTarihi, k.Personel!.AdSoyad,
                b.ParaBirimi.ToString(), b.Acilis, b.Giris, b.Cikis, b.Beklenen, b.Sayilan, b.Fark, k.Acik, k.FarkAciklamasi)))
            .ToList();

    private static string Yaz(IEnumerable<(ParaBirimi Birim, decimal Tutar)> tutarlar) =>
        string.Join(", ", tutarlar.Select(t => $"{t.Tutar.ToString("N2", Tr)} {t.Birim}"));
}
