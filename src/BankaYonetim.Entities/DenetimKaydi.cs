namespace BankaYonetim.Entities;

/// <summary>Kim, ne zaman, ne yaptı. Yazıldıktan sonra değiştirilemez ve silinemez (BankaDbContext denetler).</summary>
public class DenetimKaydi : VarlikTabani
{
    /// <summary>Bilgisayarın gerçek saati.</summary>
    public DateTime Zaman { get; set; }

    /// <summary>Kaydın düştüğü bankacılık günü; gün sonu geç çalıştırıldıysa gerçek tarihten farklı olabilir.</summary>
    public DateTime IsTarihi { get; set; }

    /// <summary>Giriş yapılmadan önceki olaylarda (ör. hatalı parola) boştur.</summary>
    public int? PersonelId { get; set; }
    public Personel? Personel { get; set; }

    public string Olay { get; set; } = "";
    public string Aciklama { get; set; } = "";
}
