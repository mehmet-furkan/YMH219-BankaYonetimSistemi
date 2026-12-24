namespace BankaYonetim.Business.Gorunumler;

/// <summary>Hesap listesinde hangi hesap türlerinin gösterileceği.</summary>
public enum HesapTuruSecimi { Tumu, Vadesiz, Vadeli, Doviz }

/// <summary>
/// Hesaplar ekranındaki bir satır. Müşteri listesindeki HesapSatiri'ndan farkı: hesabın sahibi ve
/// türe özgü bilgiler (vade, faiz oranı, günlük limit) de bulunur. Türe uymayan alanlar boş (null) kalır.
/// </summary>
public class HesapListesiSatiri
{
    public int Id { get; init; }
    public string Iban { get; init; } = "";
    public int MusteriId { get; init; }
    public string MusteriNo { get; init; } = "";
    public string MusteriAdi { get; init; } = "";
    public string Tur { get; init; } = "";
    public string ParaBirimi { get; init; } = "";
    public decimal Bakiye { get; init; }
    public DateTime AcilisTarihi { get; init; }
    public bool Aktif { get; init; }
    public string Durum => Aktif ? "Aktif" : "Kapalı";

    /// <summary>Yalnızca vadeli hesapta dolu.</summary>
    public DateTime? VadeBitis { get; init; }

    /// <summary>Vade sonu talimatı; vadeli olmayan hesapta boş.</summary>
    public string Talimat { get; init; } = "";
    public bool TalimatDegisebilir { get; init; }


    /// <summary>Yalnızca vadeli hesapta dolu; yüzde olarak (40 = %40).</summary>
    public decimal? FaizYuzdesi { get; init; }

    /// <summary>Yalnızca vadeli hesapta dolu: bugüne kadar işlemiş faiz.</summary>
    public decimal? IslemisFaiz { get; init; }

    /// <summary>Yalnızca vadesiz hesapta dolu.</summary>
    public decimal? GunlukLimit { get; init; }
}
