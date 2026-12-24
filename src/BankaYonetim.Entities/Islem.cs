using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Entities;

public class Islem : VarlikTabani
{
    /// <summary>Risk puanı bu değer ve üstündeyse işlem şüpheli sayılır.</summary>
    public const int SupheliEsigi = 70;

    public IslemTuru Tur { get; set; }
    public decimal Tutar { get; set; }
    public DateTime Tarih { get; set; }
    public string Aciklama { get; set; } = "";

    public int HesapId { get; set; }
    public Hesap? Hesap { get; set; }

    /// <summary>Havalede paranın gittiği ya da geldiği hesap.</summary>
    public int? KarsiHesapId { get; set; }
    public Hesap? KarsiHesap { get; set; }

    public int PersonelId { get; set; }
    public Personel? Personel { get; set; }

    /// <summary>Yönetici onayıyla yapıldıysa ilgili talep (havalede yalnızca giden kayıtta yazar).</summary>
    public int? OnayTalebiId { get; set; }
    public OnayTalebi? OnayTalebi { get; set; }

    /// <summary>Nakit işlemin yapıldığı kasa; havale ve faiz gibi nakitsiz işlemlerde boştur.</summary>
    public int? KasaOturumuId { get; set; }
    public KasaOturumu? KasaOturumu { get; set; }

    /// <summary>Gün sonunun kendisinin oluşturduğu kayıt (faiz, vade aktarımı). Yapay zekâ bunları puanlamaz.</summary>
    public bool Otomatik { get; set; }

    /// <summary>Yapay zekânın verdiği risk puanı (0-100).</summary>
    public int RiskPuani { get; set; }
    public string RiskNedeni { get; set; } = "";
    public IncelemeDurumu IncelemeDurumu { get; set; } = IncelemeDurumu.Bekliyor;

    /// <summary>Yalnızca örnek veride kullanılır: modelin eğitimi için işlemin bilinen etiketi.</summary>
    public bool? EgitimEtiketi { get; set; }

    public bool SupheliMi => RiskPuani >= SupheliEsigi;

    /// <summary>Hesabın bakiyesini artıran işlem mi?</summary>
    public bool GirisMi => Tur is IslemTuru.Yatirma or IslemTuru.GelenHavale or IslemTuru.Faiz;
}
