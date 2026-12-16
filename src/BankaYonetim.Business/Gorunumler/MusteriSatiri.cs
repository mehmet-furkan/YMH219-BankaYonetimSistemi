namespace BankaYonetim.Business.Gorunumler;

/// <summary>Müşteri listesinde hangi türlerin gösterileceği.</summary>
public enum MusteriTuruSecimi { Tumu, Bireysel, Kurumsal }

/// <summary>
/// Müşteri listesi ekranındaki bir satır. Varlık sınıfının kendisi yerine bu düz sınıf gösterilir:
/// tablo yalnızca ihtiyaç duyduğu alanları görür ve veritabanı nesnesi yanlışlıkla değiştirilemez.
/// "Hesaplar" listesi sayesinde tabloda satır açılınca müşterinin hesapları görünür (master-detail).
/// </summary>
public class MusteriSatiri
{
    public int Id { get; init; }
    public string MusteriNo { get; init; } = "";
    public string Tur { get; init; } = "";
    public string AdUnvan { get; init; } = "";
    public string KimlikNo { get; init; } = "";
    public string Telefon { get; init; } = "";
    public string Eposta { get; init; } = "";
    public string Sube { get; init; } = "";
    public DateTime KayitTarihi { get; init; }
    public bool Aktif { get; init; }
    public int HesapSayisi { get; init; }

    /// <summary>Aktif TL hesaplarının bakiye toplamı (döviz hesapları kur olmadığı için eklenmez).</summary>
    public decimal ToplamTlBakiye { get; init; }

    public List<HesapSatiri> Hesaplar { get; init; } = new();
}

/// <summary>Müşteri satırı açıldığında altında görünen hesap satırı.</summary>
public class HesapSatiri
{
    public int Id { get; init; }
    public string Iban { get; init; } = "";
    public string Tur { get; init; } = "";
    public string ParaBirimi { get; init; } = "";
    public decimal Bakiye { get; init; }
    public DateTime AcilisTarihi { get; init; }
    public string Durum { get; init; } = "";
}
