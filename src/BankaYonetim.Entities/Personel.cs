namespace BankaYonetim.Entities;

public class Personel : VarlikTabani
{
    public string AdSoyad { get; set; } = "";
    public string KullaniciAdi { get; set; } = "";

    /// <summary>Parolanın PBKDF2 özeti (Base64). Parolanın kendisi hiçbir yerde saklanmaz.</summary>
    public string ParolaOzeti { get; set; } = "";
    public string Tuz { get; set; } = "";

    public RolTipi Rol { get; set; } = RolTipi.Gise;
    public bool Aktif { get; set; } = true;

    public int SubeId { get; set; }
    public Sube? Sube { get; set; }

    public bool AdminMi => Rol == RolTipi.Admin;

    public override string ToString() => $"{AdSoyad} ({Rol})";
}
