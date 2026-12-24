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

public class LimitAsildiException : BankaException
{
    public LimitAsildiException(decimal limit, decimal kalan)
        : base($"Günlük işlem limiti aşılıyor. Limit: {limit:N2}, bugün kalan: {kalan:N2}.") { }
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
