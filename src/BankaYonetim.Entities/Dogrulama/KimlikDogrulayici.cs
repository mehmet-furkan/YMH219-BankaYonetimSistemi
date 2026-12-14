using System.Text.RegularExpressions;

namespace BankaYonetim.Entities.Dogrulama;

/// <summary>Müşteri bilgilerinin biçim kontrolleri.</summary>
public static partial class KimlikDogrulayici
{
    /// <summary>
    /// T.C. kimlik numarası algoritması:
    /// 11 hane, ilk hane 0 olamaz,
    /// 10. hane = ((1,3,5,7,9. hanelerin toplamı) x 7 - (2,4,6,8. hanelerin toplamı)) mod 10,
    /// 11. hane = ilk 10 hanenin toplamı mod 10.
    /// </summary>
    public static bool TcknGecerliMi(string? tckn)
    {
        if (tckn is null || tckn.Length != 11 || !tckn.All(char.IsAsciiDigit) || tckn[0] == '0')
            return false;

        int[] h = tckn.Select(c => c - '0').ToArray();
        int tekler = h[0] + h[2] + h[4] + h[6] + h[8];
        int ciftler = h[1] + h[3] + h[5] + h[7];
        int onuncu = ((tekler * 7 - ciftler) % 10 + 10) % 10;
        int onbirinci = h.Take(10).Sum() % 10;
        return h[9] == onuncu && h[10] == onbirinci;
    }

    public static bool VergiNoGecerliMi(string? vergiNo) =>
        vergiNo is { Length: 10 } && vergiNo.All(char.IsAsciiDigit);

    public static bool EpostaGecerliMi(string? eposta) =>
        !string.IsNullOrWhiteSpace(eposta) && EpostaDeseni().IsMatch(eposta.Trim());

    /// <summary>05xx xxx xx xx biçimindeki cep telefonu; boşluklar yok sayılır.</summary>
    public static bool TelefonGecerliMi(string? telefon) =>
        !string.IsNullOrWhiteSpace(telefon) && TelefonDeseni().IsMatch(telefon.Replace(" ", ""));

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EpostaDeseni();

    [GeneratedRegex(@"^05\d{9}$")]
    private static partial Regex TelefonDeseni();
}
