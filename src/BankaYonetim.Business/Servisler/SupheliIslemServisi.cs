using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

public interface ISupheliIslemServisi
{
    /// <summary>Yapay zekânın şüpheli bulduğu ve personelin incelediği işlemler; en riskli en üstte.</summary>
    IReadOnlyList<SupheliIslemSatiri> Listele(IncelemeSuzgeci suzgec);

    /// <summary>Personelin inceleme kararını kaydeder. Karar, model yeniden eğitilirken doğru cevap sayılır.</summary>
    void Isaretle(IReadOnlyCollection<int> islemIdleri, IncelemeDurumu durum);
}

public class SupheliIslemServisi(BankaDbContext baglam, IDenetim? denetim = null) : ISupheliIslemServisi
{
    public IReadOnlyList<SupheliIslemSatiri> Listele(IncelemeSuzgeci suzgec)
    {
        IQueryable<Islem> sorgu = baglam.Islemler
            .Include(i => i.Hesap!).ThenInclude(h => h.Musteri)
            .Include(i => i.Personel);

        sorgu = suzgec switch
        {
            IncelemeSuzgeci.Bekleyen => sorgu.Where(i =>
                i.RiskPuani >= Islem.SupheliEsigi && i.IncelemeDurumu == IncelemeDurumu.Bekliyor),
            IncelemeSuzgeci.SupheliOnayli => sorgu.Where(i => i.IncelemeDurumu == IncelemeDurumu.Supheli),
            IncelemeSuzgeci.Temiz => sorgu.Where(i => i.IncelemeDurumu == IncelemeDurumu.Temiz),
            // İncelenmiş işlem, model yeniden eğitilince puanı düşse bile listede kalır.
            _ => sorgu.Where(i => i.RiskPuani >= Islem.SupheliEsigi || i.IncelemeDurumu != IncelemeDurumu.Bekliyor)
        };

        return sorgu
            .OrderByDescending(i => i.RiskPuani).ThenByDescending(i => i.Tarih).ThenByDescending(i => i.Id)
            .ToList()
            .Select(i => new SupheliIslemSatiri
            {
                Id = i.Id,
                RiskPuani = i.RiskPuani,
                Tarih = i.Tarih,
                MusteriNo = i.Hesap!.Musteri?.MusteriNo ?? "",
                MusteriAdi = i.Hesap.Musteri?.GorunenAd ?? "",
                Iban = IbanYardimcisi.Bicimle(i.Hesap.Iban),
                Tur = IslemServisi.TurAdi(i.Tur),
                Tutar = i.Tutar,
                ParaBirimi = i.Hesap.ParaBirimi.ToString(),
                Personel = i.Personel?.AdSoyad ?? "",
                Durum = i.IncelemeDurumu,
                Nedenler = i.RiskNedeni
            })
            .ToList();
    }

    public void Isaretle(IReadOnlyCollection<int> islemIdleri, IncelemeDurumu durum)
    {
        var islemler = baglam.Islemler.Where(i => islemIdleri.Contains(i.Id)).ToList();
        if (islemler.Count == 0)
            throw new GecersizGirdiException("İşaretlenecek işlem bulunamadı.");
        foreach (var islem in islemler)
            islem.IncelemeDurumu = durum;
        denetim?.Yaz("Şüpheli işlem incelendi", $"{islemler.Count} işlem \"{DurumAdi(durum)}\" olarak işaretlendi: " +
            string.Join(", ", islemler.Select(i => $"#{i.Id}")));
        baglam.KaydetYaDaGeriAl();
    }

    private static string DurumAdi(IncelemeDurumu durum) => durum switch
    {
        IncelemeDurumu.Temiz => "temiz",
        IncelemeDurumu.Supheli => "şüpheli",
        _ => "bekliyor"
    };
}
