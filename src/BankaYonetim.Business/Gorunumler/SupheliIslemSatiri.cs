using BankaYonetim.Entities;

namespace BankaYonetim.Business.Gorunumler;

/// <summary>Şüpheli İşlemler ekranının süzgeci.</summary>
public enum IncelemeSuzgeci { Bekleyen, SupheliOnayli, Temiz, Tumu }

/// <summary>Şüpheli İşlemler ekranındaki bir satır.</summary>
public class SupheliIslemSatiri
{
    public int Id { get; init; }
    public int RiskPuani { get; init; }
    public DateTime Tarih { get; init; }
    public string MusteriNo { get; init; } = "";
    public string MusteriAdi { get; init; } = "";
    public string Iban { get; init; } = "";
    public string Tur { get; init; } = "";
    public decimal Tutar { get; init; }
    public string ParaBirimi { get; init; } = "";
    public string Personel { get; init; } = "";
    public IncelemeDurumu Durum { get; init; }

    public string DurumAdi => Durum switch
    {
        IncelemeDurumu.Temiz => "İncelendi: temiz",
        IncelemeDurumu.Supheli => "İncelendi: şüpheli",
        _ => "Bekliyor"
    };

    /// <summary>Yapay zekânın gerekçesi; satırın altında gösterilir.</summary>
    public string Nedenler { get; init; } = "";
}
