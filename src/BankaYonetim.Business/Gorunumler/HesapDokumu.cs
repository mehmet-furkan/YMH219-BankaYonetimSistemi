namespace BankaYonetim.Business.Gorunumler;

/// <summary>Bir hesabın iki tarih arasındaki dökümü (ekstre): başlık bilgileri, bakiyeler ve işlemler.</summary>
public class HesapDokumu
{
    public string Iban { get; init; } = "";
    public string MusteriNo { get; init; } = "";
    public string MusteriAdi { get; init; } = "";
    public string HesapTuru { get; init; } = "";
    public string ParaBirimi { get; init; } = "";
    public string Sube { get; init; } = "";
    public DateTime Baslangic { get; init; }
    public DateTime Bitis { get; init; }

    /// <summary>Başlangıç gününden önceki son bakiye.</summary>
    public decimal DonemBasiBakiye { get; init; }
    public IReadOnlyList<DokumSatiri> Satirlar { get; init; } = [];

    public decimal ToplamGiris => Satirlar.Sum(s => s.Giris ?? 0);
    public decimal ToplamCikis => Satirlar.Sum(s => s.Cikis ?? 0);
    public decimal DonemSonuBakiye => DonemBasiBakiye + ToplamGiris - ToplamCikis;
}

/// <summary>Dökümdeki bir işlem. Giriş ya da çıkış sütunlarından yalnızca biri doludur.</summary>
public record DokumSatiri(DateTime Tarih, string Tur, string Aciklama, decimal? Giris, decimal? Cikis, decimal Bakiye);
