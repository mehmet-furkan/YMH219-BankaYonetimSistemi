using System.Globalization;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.GunSonu;

/// <summary>
/// Kapanan güne kadar vadesi gelmiş taksitleri, kredinin bağlı olduğu hesaptan tahsil eder. Hesaptaki para
/// taksite yetmiyorsa hiç çekilmez; taksit gecikmede kalır ve ertesi gün sonunda yeniden denenir.
/// </summary>
public class TaksitAdimi(BankaDbContext baglam) : IGunSonuAdimi
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public string Calistir(GunSonuBilgisi bilgi)
    {
        var ertesi = bilgi.KapananGun.Date.AddDays(1);
        var zaman = ertesi.AddMinutes(-1); // günün son işlemi olarak yazılır
        var krediler = baglam.Krediler.Include(k => k.Hesap).Include(k => k.Taksitler)
            .Where(k => k.Durum == KrediDurumu.Aktif && k.Taksitler.Any(t => t.OdemeTarihi == null && t.VadeTarihi < ertesi))
            .OrderBy(k => k.Id).ToList();

        int odenen = 0, geciken = 0;
        decimal toplam = 0;
        foreach (var kredi in krediler)
        {
            while (kredi.SiradakiTaksit is { } taksit && taksit.VadeTarihi < ertesi)
            {
                decimal borc = taksit.Tutar + taksit.GecikmeBedeli(zaman, kredi.AylikFaiz);
                if (!kredi.Hesap!.CekilebilirMi(borc, zaman))
                {
                    geciken++;
                    break;
                }
                toplam += KrediServisi.Tahsil(baglam, kredi, zaman, bilgi.Yonetici, otomatik: true);
                odenen++;
            }
        }

        if (krediler.Count == 0)
            return "Vadesi gelen taksit yok.";
        string tahsilat = odenen == 0 ? "Taksit tahsil edilemedi" : $"{odenen} taksit tahsil edildi ({toplam.ToString("N2", Tr)} TL)";
        return tahsilat + (geciken > 0 ? $", {geciken} kredide taksit gecikmede." : ".");
    }
}
