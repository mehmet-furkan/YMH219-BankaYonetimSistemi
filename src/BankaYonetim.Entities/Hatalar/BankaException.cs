namespace BankaYonetim.Entities.Hatalar;

/// <summary>
/// Bankacılık kurallarına aykırı bir durumda fırlatılan hataların atası.
/// Mesajı doğrudan kullanıcıya gösterilebilecek Türkçe bir cümledir.
/// </summary>
public class BankaException : Exception
{
    public BankaException(string mesaj) : base(mesaj) { }
}

public class GecersizGirdiException : BankaException
{
    public GecersizGirdiException(string mesaj) : base(mesaj) { }
}

public class YetersizBakiyeException : BankaException
{
    public decimal Bakiye { get; }
    public decimal IstenenTutar { get; }

    public YetersizBakiyeException(decimal bakiye, decimal istenen)
        : base($"Yetersiz bakiye. Hesaptaki tutar: {bakiye:N2}, istenen: {istenen:N2}.")
    {
        Bakiye = bakiye;
        IstenenTutar = istenen;
    }
}

/// <summary>
/// Gişenin tek başına yapamayacağı, yönetici onayı gereken işlem. Fırlatıldığında hiçbir bakiye değişmemiştir;
/// ekran bu hatayı yakalayıp işlemi onaya göndermeyi önerir.
/// </summary>
public class OnayGerekliException : BankaException
{
    public OnayNedeni Neden { get; }
    public int RiskPuani { get; }
    public string RiskNedeni { get; }

    public OnayGerekliException(string mesaj, OnayNedeni neden, int riskPuani, string riskNedeni) : base(mesaj) =>
        (Neden, RiskPuani, RiskNedeni) = (neden, riskPuani, riskNedeni);
}

public class LimitAsildiException : OnayGerekliException
{
    public LimitAsildiException(decimal limit, decimal kalan, OnayNedeni neden, int riskPuani, string riskNedeni)
        : base($"Günlük işlem limiti aşılıyor. Limit: {limit:N2}, bugün kalan: {kalan:N2}.", neden, riskPuani, riskNedeni) { }
}

public class HesapKapaliException : BankaException
{
    public HesapKapaliException(string iban)
        : base($"{iban} numaralı hesap kapalı. Kapalı hesapta işlem yapılamaz.") { }
}

public class VadeDolmadiException : BankaException
{
    public VadeDolmadiException(DateTime vadeBitis)
        : base($"Vadeli hesaptan vade dolmadan ({vadeBitis:dd.MM.yyyy}) para çekilemez.") { }
}

public class VadeIslenmediException : BankaException
{
    public VadeIslenmediException()
        : base("Hesabın vadesi doldu ama faizi henüz işlenmedi. Para, gün sonu çalıştırıldıktan sonra çekilebilir.") { }
}

/// <summary>Aynı kayıt bu sırada başka bir pencerede değiştirilmiş; eski bilgiyle işlem yapılmaz.</summary>
public class KayitDegistiException : BankaException
{
    public KayitDegistiException()
        : base("Bu kayıt başka bir pencerede değiştirilmiş. İşlem yapılmadı; ekranı yenileyip yeniden deneyin.") { }
}

/// <summary>Nakit işlemin kasa yüzünden yapılamadığı durumlar (kasa kapalı ya da kasadaki para yetmiyor).</summary>
public class KasaException : BankaException
{
    public KasaException(string mesaj) : base(mesaj) { }
}
