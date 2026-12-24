using BankaYonetim.Business.Servisler;

namespace BankaYonetim.UI.Ortak;

/// <summary>Ekranların varsayılan tarihleri bilgisayarın saatinden değil, bankanın açık iş gününden gelir.</summary>
public static class Takvim
{
    private static IIsGunu? _isGunu;

    public static void Baslat(IIsGunu isGunu) => _isGunu = isGunu;

    public static DateTime Bugun => _isGunu?.Bugun ?? DateTime.Today;
}
