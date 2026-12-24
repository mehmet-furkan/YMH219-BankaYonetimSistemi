namespace BankaYonetim.Entities;

/// <summary>
/// Bankanın bir iş günü. Aynı anda yalnızca bir gün açıktır; gün sonu çalışınca o gün kapanır, ertesi gün açılır.
/// </summary>
public class IsGunu : VarlikTabani
{
    public DateTime Tarih { get; set; }
    public bool Acik { get; private set; } = true;
    public DateTime? KapanisZamani { get; private set; }

    public int? KapatanId { get; private set; }
    public Personel? Kapatan { get; private set; }

    /// <summary>Gün sonunda yapılanların kısa özeti.</summary>
    public string Ozet { get; private set; } = "";

    public void Kapat(Personel kapatan, DateTime zaman, string ozet)
    {
        if (!Acik)
            throw new Hatalar.BankaException($"{Tarih:dd.MM.yyyy} günü zaten kapatılmış.");
        (Acik, KapatanId, KapanisZamani, Ozet) = (false, kapatan.Id, zaman, ozet);
    }
}
