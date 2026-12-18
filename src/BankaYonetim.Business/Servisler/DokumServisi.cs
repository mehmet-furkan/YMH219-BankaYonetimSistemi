using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public interface IDokumServisi
{
    /// <summary>Hesabın iki tarih arasındaki (iki gün de dahil) dökümü; işlemler eskiden yeniye.</summary>
    HesapDokumu Olustur(int hesapId, DateTime baslangic, DateTime bitis);
}

public class DokumServisi(BankaDbContext baglam) : IDokumServisi
{
    public HesapDokumu Olustur(int hesapId, DateTime baslangic, DateTime bitis)
    {
        (baslangic, bitis) = (baslangic.Date, bitis.Date);
        if (baslangic > bitis)
            throw new GecersizGirdiException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");

        var hesap = baglam.Hesaplar.Include(h => h.Musteri!).ThenInclude(m => m.Sube)
                        .FirstOrDefault(h => h.Id == hesapId)
                    ?? throw new GecersizGirdiException("Hesap bulunamadı.");

        var ertesiGun = bitis.AddDays(1);
        var islemler = baglam.Islemler.AsNoTracking()
            .Include(i => i.KarsiHesap)
            .Where(i => i.HesapId == hesapId && i.Tarih < ertesiGun)
            .OrderBy(i => i.Tarih).ThenBy(i => i.Id)
            .ToList();

        // Dönem başı bakiye: başlangıçtan önceki bütün giriş ve çıkışların farkı.
        decimal donemBasi = islemler.Where(i => i.Tarih < baslangic).Sum(i => i.GirisMi ? i.Tutar : -i.Tutar);

        decimal bakiye = donemBasi;
        var satirlar = new List<DokumSatiri>();
        foreach (var i in islemler.Where(i => i.Tarih >= baslangic))
        {
            bakiye += i.GirisMi ? i.Tutar : -i.Tutar; // her satırda o işlemden sonraki bakiye
            string karsi = i.KarsiHesap is null ? "" : IbanYardimcisi.Bicimle(i.KarsiHesap.Iban);
            satirlar.Add(new DokumSatiri(i.Tarih, IslemServisi.TurAdi(i.Tur),
                string.Join(" - ", new[] { i.Aciklama, karsi }.Where(m => m.Length > 0)),
                i.GirisMi ? i.Tutar : null, i.GirisMi ? null : i.Tutar, bakiye));
        }

        return new HesapDokumu
        {
            Iban = IbanYardimcisi.Bicimle(hesap.Iban),
            MusteriNo = hesap.Musteri?.MusteriNo ?? "",
            MusteriAdi = hesap.Musteri?.GorunenAd ?? "",
            HesapTuru = hesap.TurAdi,
            ParaBirimi = hesap.ParaBirimi.ToString(),
            Sube = hesap.Musteri?.Sube?.Ad ?? "",
            Baslangic = baslangic,
            Bitis = bitis,
            DonemBasiBakiye = donemBasi,
            Satirlar = satirlar
        };
    }
}
