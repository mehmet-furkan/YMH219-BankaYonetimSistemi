using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Business.Servisler;

public record SubeBilgisi(string Ad, string Il, string Adres);

public interface ISubeServisi
{
    IReadOnlyList<SubeSatiri> Listele();
    Sube Ekle(SubeBilgisi bilgi);
    void Guncelle(int id, SubeBilgisi bilgi);

    /// <summary>Yalnızca personeli ve müşterisi olmayan şube silinebilir.</summary>
    void Sil(int id);
}

/// <summary>Şube yönetimi; personel yönetimi gibi yalnızca yönetici adına çalışır.</summary>
public class SubeServisi : ISubeServisi
{
    private readonly BankaDbContext _baglam;
    private readonly IDenetim? _denetim;

    public SubeServisi(BankaDbContext baglam, Personel islemYapan, IDenetim? denetim = null)
    {
        Yetki.AdminIste(islemYapan);
        _baglam = baglam;
        _denetim = denetim;
    }

    public IReadOnlyList<SubeSatiri> Listele() =>
        _baglam.Subeler
            .Select(s => new SubeSatiri
            {
                Id = s.Id,
                Ad = s.Ad,
                Il = s.Il,
                Adres = s.Adres,
                PersonelSayisi = s.Personeller.Count,
                MusteriSayisi = s.Musteriler.Count
            })
            .ToList()
            .OrderBy(s => s.Ad, StringComparer.CurrentCulture)
            .ToList();

    public Sube Ekle(SubeBilgisi bilgi)
    {
        bilgi = Dogrula(bilgi, id: null);
        var sube = new Sube { Ad = bilgi.Ad, Il = bilgi.Il, Adres = bilgi.Adres };
        _baglam.Subeler.Add(sube);
        _denetim?.Yaz("Şube eklendi", $"{sube.Ad} ({sube.Il})");
        _baglam.KaydetYaDaGeriAl();
        return sube;
    }

    public void Guncelle(int id, SubeBilgisi bilgi)
    {
        var sube = Getir(id);
        bilgi = Dogrula(bilgi, id);
        (sube.Ad, sube.Il, sube.Adres) = (bilgi.Ad, bilgi.Il, bilgi.Adres);
        _denetim?.Yaz("Şube güncellendi", $"{sube.Ad} ({sube.Il})");
        _baglam.KaydetYaDaGeriAl();
    }

    public void Sil(int id)
    {
        var sube = Getir(id);
        int personel = _baglam.Personeller.Count(p => p.SubeId == id);
        int musteri = _baglam.Musteriler.Count(m => m.SubeId == id);
        if (personel + musteri > 0)
            throw new BankaException(
                $"{sube.Ad} silinemez: şubeye bağlı {personel} personel ve {musteri} müşteri var. Önce onları başka şubeye taşıyın.");
        _baglam.Subeler.Remove(sube);
        _denetim?.Yaz("Şube silindi", $"{sube.Ad} ({sube.Il})");
        _baglam.KaydetYaDaGeriAl();
    }

    private Sube Getir(int id) =>
        _baglam.Subeler.Find(id) ?? throw new GecersizGirdiException("Şube bulunamadı.");

    private SubeBilgisi Dogrula(SubeBilgisi b, int? id)
    {
        b = new SubeBilgisi((b.Ad ?? "").Trim(), (b.Il ?? "").Trim(), (b.Adres ?? "").Trim());
        if (b.Ad.Length == 0)
            throw new GecersizGirdiException("Şube adı boş olamaz.");
        if (b.Il.Length == 0)
            throw new GecersizGirdiException("İl boş olamaz.");
        if (_baglam.Subeler.Any(s => s.Ad == b.Ad && s.Id != id))
            throw new GecersizGirdiException($"\"{b.Ad}\" adında bir şube zaten var.");
        return b;
    }
}
