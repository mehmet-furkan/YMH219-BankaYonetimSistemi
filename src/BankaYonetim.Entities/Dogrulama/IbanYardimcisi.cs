namespace BankaYonetim.Entities.Dogrulama;

/// <summary>
/// TR IBAN üretme ve doğrulama (ISO 13616, mod-97).
/// Biçim: TR + 2 kontrol hanesi + 5 haneli banka kodu + 1 rezerv hane (0) + 16 haneli hesap no = 26 karakter.
/// </summary>
public static class IbanYardimcisi
{
    public const int Uzunluk = 26;

    public static string Uret(string bankaKodu, long hesapNo)
    {
        if (bankaKodu.Length != 5 || !bankaKodu.All(char.IsAsciiDigit))
            throw new ArgumentException("Banka kodu 5 haneli olmalı.", nameof(bankaKodu));
        if (hesapNo < 0)
            throw new ArgumentOutOfRangeException(nameof(hesapNo));

        string bban = bankaKodu + "0" + hesapNo.ToString("D16");
        int kontrol = 98 - Mod97(bban + "TR00");
        return $"TR{kontrol:D2}{bban}";
    }

    public static bool GecerliMi(string? iban)
    {
        if (string.IsNullOrWhiteSpace(iban)) return false;
        iban = iban.Replace(" ", "").ToUpperInvariant();
        if (iban.Length != Uzunluk || !iban.StartsWith("TR") || !iban[2..].All(char.IsAsciiDigit))
            return false;
        return Mod97(iban[4..] + iban[..4]) == 1;
    }

    /// <summary>IBAN'ı dörder karakterlik gruplara böler: TR12 0006 2000 ...</summary>
    public static string Bicimle(string iban) =>
        string.Join(' ', Enumerable.Range(0, (iban.Length + 3) / 4)
            .Select(i => iban.Substring(i * 4, Math.Min(4, iban.Length - i * 4))));

    /// <summary>Harfleri sayıya çevirip (A=10 ... Z=35) uzun sayının 97'ye bölümünden kalanı hesaplar.</summary>
    private static int Mod97(string metin)
    {
        int kalan = 0;
        foreach (char c in metin)
        {
            int deger = char.IsAsciiDigit(c) ? c - '0' : c - 'A' + 10;
            kalan = deger >= 10 ? (kalan * 100 + deger) % 97 : (kalan * 10 + deger) % 97;
        }
        return kalan;
    }
}
