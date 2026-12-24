using BankaYonetim.Data;
using BankaYonetim.Entities;

namespace BankaYonetim.Business.GunSonu;

/// <summary>Karara bağlanmamış onay taleplerini kapatır: talep, istendiği gün için geçerlidir.</summary>
public class BekleyenTalepAdimi(BankaDbContext baglam) : IGunSonuAdimi
{
    public string Calistir(GunSonuBilgisi bilgi)
    {
        var bekleyenler = baglam.OnayTalepleri.Where(t => t.Durum == TalepDurumu.Bekliyor).ToList();
        foreach (var talep in bekleyenler)
            talep.KararVer(TalepDurumu.SuresiDoldu, bilgi.Yonetici, bilgi.KapananGun, "Gün sonunda karar verilmemişti.");
        return bekleyenler.Count == 0 ? "Bekleyen onay yok." : $"{bekleyenler.Count} onay talebinin süresi doldu.";
    }
}
