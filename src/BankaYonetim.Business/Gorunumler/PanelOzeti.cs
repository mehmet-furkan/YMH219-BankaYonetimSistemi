namespace BankaYonetim.Business.Gorunumler;

/// <summary>Panel ekranının üstündeki dört özet kartın sayıları.</summary>
public record PanelOzeti(
    int AktifMusteri,
    int AktifHesap,
    decimal TlMevduat,
    int Son30GunIslem,
    int BugunkuIslem,
    int BekleyenSupheli);

/// <summary>Grafikteki bir gün: o gün TL hesaplara giren ve çıkan para.</summary>
public record GunlukAkis(DateTime Gun, decimal Giris, decimal Cikis)
{
    public decimal Net => Giris - Cikis;
}

/// <summary>Pasta grafiğindeki bir dilim: şubenin müşterilerinin aktif TL hesaplarındaki toplam para.</summary>
public record SubeMevduati(string Sube, decimal TlMevduat);
