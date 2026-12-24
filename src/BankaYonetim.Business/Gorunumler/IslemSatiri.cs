using BankaYonetim.Entities;

namespace BankaYonetim.Business.Gorunumler;

/// <summary>
/// İşlem geçmişi ekranının süzgeçleri. Boş (null) bırakılan süzgeç uygulanmaz.
/// Metin; IBAN (boşluklu ya da boşluksuz), müşteri no, müşteri adı ya da açıklamada aranır.
/// </summary>
public record IslemSuzgeci
{
    public DateTime? Baslangic { get; init; }
    public DateTime? Bitis { get; init; }
    /// <summary>Verilirse yalnızca bu müşterinin hesaplarındaki işlemler gelir.</summary>
    public int? MusteriId { get; init; }
    public IslemTuru? Tur { get; init; }
    public decimal? EnAzTutar { get; init; }
    public decimal? EnCokTutar { get; init; }
    public string? Metin { get; init; }

    /// <summary>Tablonun şişmemesi için en fazla bu kadar satır (en yeniler) getirilir.</summary>
    public int EnFazlaSatir { get; init; } = 2_000;
}

/// <summary>İşlem geçmişi ekranındaki bir satır (varlık yerine düz görünüm sınıfı).</summary>
public class IslemSatiri
{
    public int Id { get; init; }
    public DateTime Tarih { get; init; }
    public string Iban { get; init; } = "";
    public string MusteriNo { get; init; } = "";
    public string MusteriAdi { get; init; } = "";
    public string Tur { get; init; } = "";

    /// <summary>Bakiyeyi artıran işlem mi (yatırma, gelen havale, faiz)?</summary>
    public bool Giris { get; init; }
    public decimal Tutar { get; init; }

    /// <summary>Girişte artı, çıkışta eksi tutar: tabloda toplamı alınınca net akışı verir.</summary>
    public decimal IsaretliTutar => Giris ? Tutar : -Tutar;
    public string ParaBirimi { get; init; } = "";

    /// <summary>Havalede karşı hesabın IBAN'ı; diğer işlemlerde boş.</summary>
    public string KarsiIban { get; init; } = "";
    public string Aciklama { get; init; } = "";
    /// <summary>İşlem sonradan iptal edildiyse tabloda üstü çizili görünür.</summary>
    public bool IptalEdildi { get; init; }

    public string Personel { get; init; } = "";
    public int RiskPuani { get; init; }

    /// <summary>Tabloda kırmızı gösterilir: puanı yüksek ve temiz denmemiş ya da personel şüpheli bulmuş.</summary>
    public bool Supheli { get; init; }
}

/// <summary>
/// Havale formundaki alıcı önizlemesi: IBAN girilince hesabın kime ait olduğu gösterilir.
/// Gerçek bankalardaki gibi ad maskelenir (ör. "Ay*** Yı****"); personel yine de yanlış hesabı fark eder.
/// </summary>
public record HesapOnizleme(string Iban, string MaskeliAd, string Tur, ParaBirimi ParaBirimi, bool Aktif, decimal Bakiye, bool ParaGirebilir);
