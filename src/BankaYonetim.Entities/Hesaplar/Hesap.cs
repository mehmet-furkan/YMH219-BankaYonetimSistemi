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

    public virtual void ParaYatir(decimal tutar)
    {
        YatirmaDenetle(tutar);
        Bakiye += tutar;
    }

    public void ParaCek(decimal tutar, DateTime tarih)
    {
        CekimDenetle(tutar, tarih);
        Bakiye -= tutar;
    }

    /// <summary>Yatırma kurallarını bakiyeyi değiştirmeden denetler; uygun değilse hata fırlatır.</summary>
    public void YatirmaDenetle(decimal tutar)
    {
        AktifOldugunuDenetle();
        TutarDogrula(tutar);
        if (YatirmaEngeli() is { } engel) throw engel;
    }

    /// <summary>Çekim kurallarını bakiyeyi değiştirmeden denetler; uygun değilse hata fırlatır.</summary>
    public void CekimDenetle(decimal tutar, DateTime tarih)
    {
        AktifOldugunuDenetle();
        TutarDogrula(tutar);
        if (CekimEngeli(tutar, tarih) is { } engel) throw engel;
    }

    public bool CekilebilirMi(decimal tutar, DateTime tarih) =>
        AktifMi && tutar > 0 && CekimEngeli(tutar, tarih) is null;

    /// <summary>
    /// Çekimi engelleyen bir kural varsa onu anlatan hatayı döndürür, yoksa null.
    /// Alt sınıflar kendi kurallarını ekler (ör. vadeli hesapta vade kontrolü).
    /// </summary>
    protected virtual BankaException? CekimEngeli(decimal tutar, DateTime tarih) =>
        tutar > Bakiye ? new YetersizBakiyeException(Bakiye, tutar) : null;

    /// <summary>Para girişini engelleyen bir kural varsa onu anlatan hata, yoksa null.</summary>
    protected virtual BankaException? YatirmaEngeli() => null;

    /// <summary>Gün sonunda hesaplanan faizi bakiyeye ekler; yalnızca hesap türünün kendisi çağırabilir.</summary>
    protected void FaizEkle(decimal netFaiz) => Bakiye += netFaiz;

    /// <summary>Hesap şu an para girişine açık mı? (Kapalı ve vadeli hesaplara para eklenemez.)</summary>
    public bool ParaGirebilirMi => AktifMi && YatirmaEngeli() is null;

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
