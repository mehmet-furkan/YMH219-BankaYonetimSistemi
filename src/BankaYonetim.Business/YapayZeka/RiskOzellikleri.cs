namespace BankaYonetim.Business.YapayZeka;

/// <summary>
/// Bir işlemin yapay zekâ modeline verilen sayısal özeti ("özellikler").
/// Model işlemin kendisini değil yalnızca bu sayıları görür. ML.NET float beklediği için hepsi float'tır.
/// </summary>
public record RiskOzellikleri
{
    /// <summary>İşlem tutarı (hesabın para biriminde).</summary>
    public float Tutar { get; init; }

    /// <summary>Tutarın, müşterinin aynı para birimindeki önceki işlemlerinin ortalamasına oranı. Geçmiş yoksa 1.</summary>
    public float OrtalamaOrani { get; init; }

    /// <summary>Çıkışlarda tutarın işlemden önceki bakiyeye oranı (0-1). Girişlerde 0.</summary>
    public float BakiyeOrani { get; init; }

    /// <summary>Günün saati, dakika ondalıklı: 14.30 → 14,5.</summary>
    public float Saat { get; init; }

    /// <summary>Hafta sonuysa 1, değilse 0.</summary>
    public float HaftaSonu { get; init; }

    /// <summary>Aynı hesaptan son 1 saatte yapılan çıkış (çekme + giden havale) sayısı.</summary>
    public float Son1SaatCikis { get; init; }

    /// <summary>Aynı hesaptan son 24 saatte yapılan çıkış sayısı.</summary>
    public float Son24SaatCikis { get; init; }

    /// <summary>Müşteri bu alıcı hesaba ilk kez mi havale gönderiyor? (1/0)</summary>
    public float IlkKezAlici { get; init; }

    /// <summary>Hesabın işlem anındaki yaşı (gün).</summary>
    public float HesapYasi { get; init; }

    /// <summary>Para hesaptan çıkıyorsa 1, giriyorsa 0.</summary>
    public float CikisMi { get; init; }

    /// <summary>Giden havaleyse 1, değilse 0.</summary>
    public float GidenHavaleMi { get; init; }
}
