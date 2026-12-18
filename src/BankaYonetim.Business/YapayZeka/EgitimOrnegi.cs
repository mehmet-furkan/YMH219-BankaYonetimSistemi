namespace BankaYonetim.Business.YapayZeka;

/// <summary>Modelin eğitiminde kullanılan bir satır: özellikler + bilinen doğru cevap.</summary>
public record EgitimOrnegi : RiskOzellikleri
{
    public EgitimOrnegi(RiskOzellikleri ozellikler, bool supheli, int musteriId) : base(ozellikler)
    {
        Supheli = supheli;
        MusteriId = musteriId;
    }

    /// <summary>Doğru cevap: işlem bilinen şüpheli kalıplardan biri mi?</summary>
    public bool Supheli { get; init; }

    /// <summary>Özellik olarak kullanılmaz; ölçümde bir müşteri hem eğitime hem sınamaya düşmesin diye gerekir.</summary>
    public float MusteriId { get; init; }
}
