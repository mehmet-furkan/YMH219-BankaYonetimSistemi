using BankaYonetim.Entities.Dogrulama;

namespace BankaYonetim.Tests.Varliklar;

public class DogrulamaTestleri
{
    [Theory]
    [InlineData("10000000146", true)]
    [InlineData("12345678901", false)]
    [InlineData("01234567890", false)]
    [InlineData("1000000014", false)]
    [InlineData("1000000014a", false)]
    [InlineData(null, false)]
    public void Tckn_AlgoritmayaGoreDenetlenir(string? tckn, bool beklenen)
    {
        Assert.Equal(beklenen, KimlikDogrulayici.TcknGecerliMi(tckn));
    }

    [Theory]
    [InlineData("ornek@banka.com", true)]
    [InlineData("ornek@banka", false)]
    [InlineData("", false)]
    public void Eposta_BicimDenetlenir(string eposta, bool beklenen)
    {
        Assert.Equal(beklenen, KimlikDogrulayici.EpostaGecerliMi(eposta));
    }

    [Theory]
    [InlineData("0532 123 45 67", true)]
    [InlineData("05321234567", true)]
    [InlineData("5321234567", false)]
    public void Telefon_BicimDenetlenir(string telefon, bool beklenen)
    {
        Assert.Equal(beklenen, KimlikDogrulayici.TelefonGecerliMi(telefon));
    }

    [Fact]
    public void Iban_GercekOrnekGecerlidir()
    {
        // Yayımlanmış örnek TR IBAN (ECBS IBAN kayıt örneği)
        Assert.True(IbanYardimcisi.GecerliMi("TR33 0006 1005 1978 6457 8413 26"));
    }

    [Fact]
    public void Iban_UretilenGecerliVe26Karakterdir()
    {
        var iban = IbanYardimcisi.Uret("00061", 123456);
        Assert.Equal(26, iban.Length);
        Assert.StartsWith("TR", iban);
        Assert.True(IbanYardimcisi.GecerliMi(iban));
    }

    [Fact]
    public void Iban_TekHaneDegisinceGecersizOlur()
    {
        var iban = IbanYardimcisi.Uret("00061", 123456);
        var bozuk = iban[..^1] + (iban[^1] == '9' ? '0' : (char)(iban[^1] + 1));
        Assert.False(IbanYardimcisi.GecerliMi(bozuk));
    }

    [Fact]
    public void Iban_DortluGruplaraBolunur()
    {
        Assert.Equal("TR33 0006 1005 1978 6457 8413 26", IbanYardimcisi.Bicimle("TR330006100519786457841326"));
    }
}
