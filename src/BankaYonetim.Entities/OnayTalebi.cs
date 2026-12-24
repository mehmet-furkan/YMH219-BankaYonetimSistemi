using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Entities;

public enum TalepTuru { Cekme, Havale }

public enum TalepDurumu { Bekliyor, Onaylandi, Reddedildi, Gecersiz, SuresiDoldu }

/// <summary>İşlemin neden yönetici onayı istediği. Birden fazlası birlikte olabilir.</summary>
[Flags]
public enum OnayNedeni
{
    Yok = 0,
    /// <summary>Hesabın günlük limiti aşılıyor.</summary>
    Limit = 1,
    /// <summary>Yapay zekâ işlemi şüpheli buldu.</summary>
    Risk = 2,
    /// <summary>Yapay zekâ işlemi puanlayamadı; güvenli tarafta kalmak için yöneticiye sorulur.</summary>
    PuanYok = 4
}

/// <summary>
/// Gişenin tek başına yapamadığı çekme ya da havale. Beklerken hiçbir bakiye değişmez;
/// yönetici onaylarsa işlem o an, güncel koşullar yeniden denetlenerek yapılır.
/// </summary>
public class OnayTalebi : VarlikTabani
{
    public TalepTuru Tur { get; set; }

    public int HesapId { get; set; }
    public Hesap? Hesap { get; set; }

    /// <summary>Havalede alıcı hesap.</summary>
    public int? KarsiHesapId { get; set; }
    public Hesap? KarsiHesap { get; set; }

    public decimal Tutar { get; set; }
    public string Aciklama { get; set; } = "";

    public OnayNedeni Neden { get; private set; }
    public int RiskPuani { get; private set; }
    public string RiskNedeni { get; private set; } = "";

    public int IsteyenId { get; set; }
    public Personel? Isteyen { get; set; }
    public DateTime IstekZamani { get; set; }

    public TalepDurumu Durum { get; private set; } = TalepDurumu.Bekliyor;
    public int? KararVerenId { get; private set; }
    public Personel? KararVeren { get; private set; }
    public DateTime? KararZamani { get; private set; }
    public string KararNotu { get; private set; } = "";

    public void NedenYaz(OnayNedeni neden, int riskPuani, string riskNedeni) =>
        (Neden, RiskPuani, RiskNedeni) = (neden, riskPuani, riskNedeni);

    /// <summary>Talebi sonuçlandırır. Sonuçlanmış talep yeniden karara bağlanamaz.</summary>
    public void KararVer(TalepDurumu karar, Personel kararVeren, DateTime zaman, string not = "")
    {
        if (Durum != TalepDurumu.Bekliyor)
            throw new BankaException("Bu talep daha önce karara bağlanmış.");
        (Durum, KararVerenId, KararZamani, KararNotu) = (karar, kararVeren.Id, zaman, not);
    }
}
