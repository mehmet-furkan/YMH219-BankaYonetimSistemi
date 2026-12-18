namespace BankaYonetim.Business.Gorunumler;

/// <summary>Personel ekranındaki bir satır. Parola özeti bilerek yer almaz.</summary>
public class PersonelSatiri
{
    public int Id { get; init; }
    public string AdSoyad { get; init; } = "";
    public string KullaniciAdi { get; init; } = "";
    public string Rol { get; init; } = "";
    public string Sube { get; init; } = "";
    public bool Aktif { get; init; }
    public string Durum => Aktif ? "Aktif" : "Pasif";
    public int IslemSayisi { get; init; }
}

/// <summary>Şubeler ekranındaki bir satır.</summary>
public class SubeSatiri
{
    public int Id { get; init; }
    public string Ad { get; init; } = "";
    public string Il { get; init; } = "";
    public string Adres { get; init; } = "";
    public int PersonelSayisi { get; init; }
    public int MusteriSayisi { get; init; }
}
