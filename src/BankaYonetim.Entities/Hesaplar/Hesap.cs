using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Entities.Hesaplar;

/// <summary>
/// Bütün hesap türlerinin soyut atası. Bakiye dışarıdan doğrudan değiştirilemez;
/// yalnızca ParaYatir ve ParaCek metotlarıyla, kurallar denetlenerek değişir.
/// </summary>
public abstract class Hesap : VarlikTabani
{
    public const decimal EnYuksekTekIslem = 10_000_000m;

    public string Iban { get; set; } = "";
    public decimal Bakiye { get; private set; }
    public ParaBirimi ParaBirimi { get; set; } = ParaBirimi.TRY;
    public DateTime AcilisTarihi { get; set; } = DateTime.Now;
    public HesapDurumu Durum { get; private set; } = HesapDurumu.Aktif;
    public DateTime? KapanisTarihi { get; private set; }

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    public List<Islem> Islemler { get; set; } = new();

    public bool AktifMi => Durum == HesapDurumu.Aktif;

    /// <summary>Hesap türünün kullanıcıya gösterilen adı.</summary>
    public abstract string TurAdi { get; }

    /// <summary>Verilen tarihe kadar işlemiş faiz. Her hesap türü kendine göre hesaplar.</summary>
    public abstract decimal FaizHesapla(DateTime tarih);

    public void ParaYatir(decimal tutar)
    {
        AktifOldugunuDenetle();
        TutarDogrula(tutar);
        Bakiye += tutar;
    }

    public void ParaCek(decimal tutar, DateTime tarih)
    {
        AktifOldugunuDenetle();
        TutarDogrula(tutar);
        var engel = CekimEngeli(tutar, tarih);
        if (engel is not null) throw engel;
        Bakiye -= tutar;
    }

    public bool CekilebilirMi(decimal tutar, DateTime tarih) =>
        AktifMi && tutar > 0 && CekimEngeli(tutar, tarih) is null;

    /// <summary>
    /// Çekimi engelleyen bir kural varsa onu anlatan hatayı döndürür, yoksa null.
    /// Alt sınıflar kendi kurallarını ekler (ör. vadeli hesapta vade kontrolü).
    /// </summary>
    protected virtual BankaException? CekimEngeli(decimal tutar, DateTime tarih) =>
        tutar > Bakiye ? new YetersizBakiyeException(Bakiye, tutar) : null;

    public void Kapat(DateTime tarih)
    {
        AktifOldugunuDenetle();
        if (Bakiye != 0)
            throw new GecersizGirdiException("Bakiyesi sıfır olmayan hesap kapatılamaz. Önce bakiyeyi çekin ya da havale edin.");
        Durum = HesapDurumu.Kapali;
        KapanisTarihi = tarih;
    }

    public static void TutarDogrula(decimal tutar)
    {
        if (tutar <= 0)
            throw new GecersizGirdiException("Tutar sıfırdan büyük olmalı.");
        if (decimal.Round(tutar, 2) != tutar)
            throw new GecersizGirdiException("Tutar en fazla 2 ondalık basamak içerebilir.");
        if (tutar > EnYuksekTekIslem)
            throw new GecersizGirdiException($"Tek işlemde en fazla {EnYuksekTekIslem:N0} tutarında işlem yapılabilir.");
    }

    private void AktifOldugunuDenetle()
    {
        if (!AktifMi) throw new HesapKapaliException(Iban);
    }

    public override string ToString() => $"{Iban} ({TurAdi}, {ParaBirimi})";
}
