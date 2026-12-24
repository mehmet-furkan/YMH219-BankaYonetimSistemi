using BankaYonetim.Business.Servisler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.GunSonu;

public record GunSonuSonucu(DateTime KapananGun, DateTime YeniGun, string Ozet);

/// <summary>Kapanmış bir günün Gün Sonu ekranındaki satırı.</summary>
public record KapananGunSatiri(DateTime Tarih, DateTime KapanisZamani, string Kapatan, int IslemSayisi, string Ozet);

/// <summary>Vadesi gelen ya da incelenmesi gereken bir vadeli hesap.</summary>
public record VadeliHesapSatiri(int Id, string Iban, string Musteri, decimal Anapara, decimal Bakiye, decimal FaizYuzdesi,
    DateTime VadeBitis, string Talimat, string Durum, bool IncelemeGerekli);

/// <summary>İş gününü kapatır ve ertesi günü açar. Yalnızca yönetici çalıştırabilir.</summary>
public class GunSonuServisi
{
    private readonly BankaDbContext _baglam;
    private readonly IIsGunu _isGunu;
    private readonly IDenetim _denetim;
    private readonly IReadOnlyList<IGunSonuAdimi> _adimlar;
    private readonly Func<DateTime> _gercekSaat;

    /// <param name="adimlar">Sırayla çalışacak işler. Verilmezse bankanın standart adımları kullanılır.</param>
    public GunSonuServisi(BankaDbContext baglam, IIsGunu isGunu, IDenetim denetim,
        IReadOnlyList<IGunSonuAdimi>? adimlar = null, Func<DateTime>? gercekSaat = null)
    {
        _baglam = baglam;
        _isGunu = isGunu;
        _denetim = denetim;
        _adimlar = adimlar ?? [new KasaKontrolAdimi(baglam), new BekleyenTalepAdimi(baglam), new TaksitAdimi(baglam), new VadeAdimi(baglam)];
        _gercekSaat = gercekSaat ?? (() => DateTime.Now);
    }

    /// <summary>
    /// Açık günü kapatır: adımları sırayla çalıştırır ve ertesi günü açar. Hepsi tek veritabanı işlemidir;
    /// bir adım hata verirse gün açık kalır ve hiçbir hesap değişmez.
    /// </summary>
    public GunSonuSonucu Calistir(Personel yonetici)
    {
        Yetki.AdminIste(yonetici);
        if (_isGunu.Bugun >= _gercekSaat().Date && !OrnekVeriMi())
            throw new BankaException("İleri bir tarihe yalnızca örnek veriyle çalışırken geçilebilir.");
        return GunuKapat(yonetici);
    }

    /// <summary>Program birkaç gün açılmadıysa geride kalan günleri bugüne kadar tek tek, sırayla kapatır.</summary>
    public IReadOnlyList<GunSonuSonucu> BuguneKadar(Personel yonetici)
    {
        Yetki.AdminIste(yonetici);
        var sonuclar = new List<GunSonuSonucu>();
        while (_isGunu.GeridekiGun > 0)
            sonuclar.Add(GunuKapat(yonetici));
        return sonuclar;
    }

    private GunSonuSonucu GunuKapat(Personel yonetici)
    {
        var tarih = _isGunu.Bugun;
        return _baglam.TekIslemde(() =>
        {
            var gun = _baglam.IsGunleri.Single(g => g.Tarih == tarih);
            var bilgi = new GunSonuBilgisi(tarih, tarih.AddDays(1), yonetici);
            string ozet = string.Join(" ", _adimlar.Select(a => a.Calistir(bilgi)));

            gun.Kapat(yonetici, _gercekSaat(), ozet);
            _baglam.IsGunleri.Add(new IsGunu { Tarih = bilgi.YeniGun });
            _denetim.Yaz("Gün sonu", $"{tarih:dd.MM.yyyy} kapatıldı. {ozet}");
            return new GunSonuSonucu(tarih, bilgi.YeniGun, ozet);
        });
    }

    /// <summary>Eğitim etiketli işlem yalnızca örnek veride bulunur.</summary>
    private bool OrnekVeriMi() => _baglam.Islemler.Any(i => i.EgitimEtiketi != null);

    public IReadOnlyList<KapananGunSatiri> KapananGunler() =>
        _baglam.IsGunleri.AsNoTracking().Include(g => g.Kapatan)
            .Where(g => !g.Acik)
            .OrderByDescending(g => g.Tarih)
            .ToList()
            .Select(g =>
            {
                var ertesi = g.Tarih.AddDays(1);
                int adet = _baglam.Islemler.Count(i => i.Tarih >= g.Tarih && i.Tarih < ertesi);
                return new KapananGunSatiri(g.Tarih, g.KapanisZamani!.Value, g.Kapatan?.AdSoyad ?? "", adet, g.Ozet);
            })
            .ToList();

    /// <summary>Gün kapatılınca vadesi işlenecek hesaplar ile inceleme bekleyenler; incelenecekler üstte.</summary>
    public IReadOnlyList<VadeliHesapSatiri> VadeliHesaplar()
    {
        var yeniGun = _isGunu.Bugun.AddDays(1);
        var idler = VadeAdimi.VadesiGelenler(_baglam, yeniGun).Select(h => h.Id).ToHashSet();
        return _baglam.Hesaplar.OfType<VadeliHesap>().AsNoTracking().Include(h => h.Musteri)
            .Where(h => h.Durum == HesapDurumu.Aktif && (h.IncelemeGerekli || idler.Contains(h.Id)))
            .OrderByDescending(h => h.IncelemeGerekli).ThenBy(h => h.VadeBitis)
            .ToList()
            .Select(h => new VadeliHesapSatiri(h.Id, IbanYardimcisi.Bicimle(h.Iban), h.Musteri?.GorunenAd ?? "",
                h.DonemAnaparasi, h.Bakiye, h.FaizOrani * 100m, h.VadeBitis,
                h.Talimat == VadeTalimati.Yenile ? "Yenile" : "Vadesize aktar",
                h.IncelemeGerekli ? "İncelenecek: sonradan para eklenmiş" : "Vadesi işlenecek", h.IncelemeGerekli))
            .ToList();
    }

    /// <summary>
    /// Sonradan para eklenmiş eski bir hesabı incelemeden çıkarır. Faizi, vadesi gelince ilk yatırılan
    /// tutar üzerinden ödenir.
    /// </summary>
    public void IncelemeyiKapat(int hesapId, Personel yonetici)
    {
        Yetki.AdminIste(yonetici);
        var hesap = _baglam.Hesaplar.OfType<VadeliHesap>().FirstOrDefault(h => h.Id == hesapId && h.IncelemeGerekli)
            ?? throw new GecersizGirdiException("İnceleme bekleyen hesap bulunamadı.");
        hesap.IncelemeyiKapat();
        _denetim.Yaz("Vadeli hesap incelendi",
            $"{IbanYardimcisi.Bicimle(hesap.Iban)}: faiz {hesap.DonemAnaparasi:N2} TL üzerinden ödenecek");
        _baglam.KaydetYaDaGeriAl();
    }
}
