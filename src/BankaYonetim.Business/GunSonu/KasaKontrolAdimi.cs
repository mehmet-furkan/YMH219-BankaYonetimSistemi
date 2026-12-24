using BankaYonetim.Data;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.GunSonu;

/// <summary>Açık kasa varken günün kapanmasını engeller: para sayılmadan gün bitmez.</summary>
public class KasaKontrolAdimi(BankaDbContext baglam) : IGunSonuAdimi
{
    public string Calistir(GunSonuBilgisi bilgi)
    {
        var acik = baglam.KasaOturumlari.Where(k => k.Acik).Select(k => k.Personel!.AdSoyad).ToList();
        if (acik.Count > 0)
            throw new BankaException($"Önce açık kasalar kapatılmalı: {string.Join(", ", acik)}.");
        int adet = baglam.KasaOturumlari.Count(k => k.IsTarihi == bilgi.KapananGun);
        return adet == 0 ? "Kasa açılmadı." : $"{adet} kasa sayıldı.";
    }
}
