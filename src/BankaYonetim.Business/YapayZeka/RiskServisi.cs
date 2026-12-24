using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.YapayZeka;

/// <summary>
/// Yapay zekâ modelini veritabanına bağlar: modeli yükler ya da eğitir, yeni işlemleri
/// kaydedilirken puanlar ve geçmiş işlemlerin puanlarını yazar.
/// </summary>
public class RiskServisi
{
    private const int NedenUzunlugu = 200; // Islem.RiskNedeni sütununun sınırı

    private readonly BankaDbContext _baglam;
    private readonly string _modelYolu;
    private IRiskAnalizcisi? _analizci;

    public RiskServisi(BankaDbContext baglam, string modelYolu)
    {
        _baglam = baglam;
        _modelYolu = modelYolu;
    }

    /// <summary>Hazır bir analizciyle çalışır (testlerde sahte analizci vermek için).</summary>
    public RiskServisi(BankaDbContext baglam, IRiskAnalizcisi analizci) : this(baglam, "") => _analizci = analizci;

    /// <summary>
    /// Uygulama açılışında çağrılır. Kayıtlı model varsa yükler; dosya yoksa ya da bozuksa yeniden eğitir.
    /// Geçmiş işlemler henüz puanlanmamışsa puanlar. Yeni model eğitildiyse true döner.
    /// </summary>
    public bool Hazirla()
    {
        if (ModeliYukle())
        {
            if (!_baglam.Islemler.Any(i => i.RiskPuani > 0))
                GecmisiPuanla(TumOzellikler());
            return false;
        }
        YenidenEgit();
        return true;
    }

    /// <summary>
    /// Modeli etiketli örnek veri ve personelin inceleme kararlarıyla baştan eğitir, dosyaya kaydeder
    /// ve geçmişi yeniden puanlar. Personel bir işlemi "temiz" işaretlediyse model bunu öğrenir.
    /// </summary>
    public EgitimSonucu YenidenEgit()
    {
        var islemler = TumOzellikler();
        var ornekler = islemler
            .Select(i => (i.Islem, i.Ozellikler, Etiket: DogruCevap(i.Islem)))
            .Where(i => i.Etiket is not null) // incelenmemiş yeni işlemlerin doğru cevabı bilinmez
            .Select(i => new EgitimOrnegi(i.Ozellikler, i.Etiket!.Value, i.Islem.Hesap!.MusteriId))
            .ToList();

        var (analizci, sonuc) = MlNetRiskAnalizcisi.Egit(ornekler);
        analizci.Kaydet(_modelYolu);
        _analizci = analizci;
        GecmisiPuanla(islemler);
        return sonuc;
    }

    /// <summary>Henüz kaydedilmemiş yeni işlemin puanını ve nedenini yazar. Puanlanamazsa puan 0 kalır ve false döner.</summary>
    public bool Puanla(Islem islem, Hesap hesap)
    {
        if (_analizci is null)
            return false;
        try
        {
            var gecmis = _baglam.Islemler.AsNoTracking()
                .Where(i => i.Hesap!.MusteriId == hesap.MusteriId && i.Hesap.ParaBirimi == hesap.ParaBirimi)
                .ToList();
            SonucuYaz(islem, _analizci.Analiz(OzellikCikarici.Cikar(islem, gecmis, hesap.AcilisTarihi)));
            return true;
        }
        catch (Exception hata)
        {
            // Program durmaz; puansız kalan gişe işlemi yönetici onayına yönlendirilir (IslemServisi).
            System.Diagnostics.Trace.TraceWarning($"İşlem puanlanamadı: {hata.Message}");
            return false;
        }
    }

    /// <summary>Personelin kararı varsa o, yoksa örnek verideki etiket; ikisi de yoksa null.</summary>
    private static bool? DogruCevap(Islem islem) => islem.IncelemeDurumu switch
    {
        IncelemeDurumu.Temiz => false,
        IncelemeDurumu.Supheli => true,
        _ => islem.EgitimEtiketi
    };

    private bool ModeliYukle()
    {
        if (!File.Exists(_modelYolu))
            return false;
        try
        {
            _analizci = MlNetRiskAnalizcisi.Yukle(_modelYolu);
            return true;
        }
        catch (Exception)
        {
            return false; // bozuk ya da eski sürüm model dosyası: yeniden eğitilir
        }
    }

    private IReadOnlyList<(Islem Islem, RiskOzellikleri Ozellikler)> TumOzellikler() =>
        OzellikCikarici.TopluCikar(_baglam.Islemler.Include(i => i.Hesap).ToList());

    private void GecmisiPuanla(IReadOnlyList<(Islem Islem, RiskOzellikleri Ozellikler)> islemler)
    {
        foreach (var (islem, ozellikler) in islemler.Where(i => !i.Islem.Otomatik))
            SonucuYaz(islem, _analizci!.Analiz(ozellikler));
        _baglam.SaveChanges();
    }

    private static void SonucuYaz(Islem islem, RiskSonucu sonuc)
    {
        islem.RiskPuani = sonuc.Puan;
        string neden = string.Join("; ", sonuc.Nedenler);
        islem.RiskNedeni = neden.Length <= NedenUzunlugu ? neden : neden[..NedenUzunlugu];
    }
}
