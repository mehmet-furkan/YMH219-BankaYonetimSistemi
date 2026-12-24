using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Entities;

/// <summary>
/// Bir personelin kasasını açmasından kapatmasına kadar geçen süre. Nakit her para biriminde ayrı izlenir.
/// </summary>
public class KasaOturumu : VarlikTabani
{
    public int PersonelId { get; set; }
    public Personel? Personel { get; set; }

    /// <summary>Kasanın ait olduğu iş günü.</summary>
    public DateTime IsTarihi { get; set; }
    public DateTime AcilisZamani { get; set; }

    public bool Acik { get; private set; } = true;
    public DateTime? KapanisZamani { get; private set; }
    public int? KapatanId { get; private set; }
    public Personel? Kapatan { get; private set; }

    /// <summary>Sayımda fark çıktıysa personelin yazdığı açıklama.</summary>
    public string FarkAciklamasi { get; private set; } = "";

    public List<KasaBakiyesi> Bakiyeler { get; set; } = new();

    /// <summary>Kasaya para girer ya da kasadan para çıkar. Kasada olmayan para verilemez.</summary>
    public void Hareket(ParaBirimi birim, decimal tutar, bool giris)
    {
        if (!Acik)
            throw new KasaException("Kasa kapalı; nakit işlem yapılamaz.");
        Bakiye(birim).Hareket(tutar, giris);
    }

    /// <summary>Sayılan tutarları yazar ve kasayı kapatır. Fark varsa açıklama zorunludur.</summary>
    public void Kapat(IReadOnlyDictionary<ParaBirimi, decimal> sayilan, string aciklama, Personel kapatan, DateTime zaman)
    {
        if (!Acik)
            throw new KasaException("Kasa zaten kapatılmış.");
        foreach (var b in Bakiyeler)
            if (!sayilan.TryGetValue(b.ParaBirimi, out decimal tutar) || tutar < 0)
                throw new GecersizGirdiException($"{b.ParaBirimi} için sayılan tutar girilmeli.");

        aciklama = (aciklama ?? "").Trim();
        if (aciklama.Length == 0 && Bakiyeler.Any(b => b.Beklenen != sayilan[b.ParaBirimi]))
            throw new GecersizGirdiException("Sayılan para beklenenden farklı. Farkın nedenini yazmadan kasa kapatılamaz.");

        foreach (var b in Bakiyeler)
            b.SayimYaz(sayilan[b.ParaBirimi]);
        (Acik, KapatanId, KapanisZamani, FarkAciklamasi) = (false, kapatan.Id, zaman, aciklama);
    }

    private KasaBakiyesi Bakiye(ParaBirimi birim) =>
        Bakiyeler.FirstOrDefault(b => b.ParaBirimi == birim) ?? throw new KasaException($"Kasada {birim} bölümü yok.");
}

/// <summary>Kasanın tek para birimindeki durumu.</summary>
public class KasaBakiyesi : VarlikTabani
{
    public int KasaOturumuId { get; set; }

    public ParaBirimi ParaBirimi { get; set; }
    public decimal Acilis { get; set; }
    public decimal Giris { get; private set; }
    public decimal Cikis { get; private set; }

    /// <summary>Kapanışta elle sayılan tutar; kasa açıkken boştur.</summary>
    public decimal? Sayilan { get; private set; }

    /// <summary>Kasada olması gereken para.</summary>
    public decimal Beklenen => Acilis + Giris - Cikis;

    /// <summary>Artı ise kasa fazlası, eksi ise kasa açığı.</summary>
    public decimal? Fark => Sayilan - Beklenen;

    internal void Hareket(decimal tutar, bool giris)
    {
        if (giris)
            Giris += tutar;
        else if (tutar > Beklenen)
            throw new KasaException($"Kasada yeterli {ParaBirimi} yok. Kasadaki: {Beklenen:N2}, istenen: {tutar:N2}.");
        else
            Cikis += tutar;
    }

    internal void SayimYaz(decimal sayilan) => Sayilan = sayilan;
}
