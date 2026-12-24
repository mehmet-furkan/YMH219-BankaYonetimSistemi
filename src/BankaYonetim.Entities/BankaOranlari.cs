namespace BankaYonetim.Entities;

/// <summary>
/// Bankanın kullandığı yasal oranlar tek yerde durur; oran değişirse yalnızca burası güncellenir.
/// Örnek uygulamadır, güncel oranlar için resmî kaynağa bakılmalıdır.
/// </summary>
public static class BankaOranlari
{
    /// <summary>
    /// TL mevduat faizinden kesilen gelir vergisi (stopaj), vadenin uzunluğuna göre:
    /// 6 aya kadar %17,5, 1 yıla kadar %15, daha uzunsa %10 (Aralık 2026'da kontrol edildi).
    /// </summary>
    public static decimal StopajOrani(DateTime baslangic, DateTime bitis) =>
        bitis.Date <= baslangic.Date.AddMonths(6) ? 0.175m
        : bitis.Date <= baslangic.Date.AddYears(1) ? 0.15m
        : 0.10m;

    /// <summary>Tüketici kredisi faizinden alınan fon kesintisi.</summary>
    public const decimal Kkdf = 0.15m;

    /// <summary>Tüketici kredisi faizinden alınan banka ve sigorta muameleleri vergisi.</summary>
    public const decimal Bsmv = 0.15m;

    /// <summary>Gecikme faizi sözleşme faizinin en fazla %30 üstünde olabilir.</summary>
    public const decimal GecikmeCarpani = 1.30m;

    /// <summary>
    /// İhtiyaç kredisinde en uzun vade: 250.000 TL'ye kadar 36 ay, üstünde 24 ay (BDDK, 17 Aralık 2026 tarihli 11620 sayılı karar).
    /// </summary>
    public static int AzamiKrediVadesi(decimal tutar) => tutar <= 250_000m ? 36 : 24;
}

/// <summary>Vade sonunda ödenecek faizin dökümü: brüt faiz, kesilen stopaj ve müşteriye kalan.</summary>
public record FaizSonucu(decimal Brut, decimal Stopaj)
{
    public decimal Net => Brut - Stopaj;
}
