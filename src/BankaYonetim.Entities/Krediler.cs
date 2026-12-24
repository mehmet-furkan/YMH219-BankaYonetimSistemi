using BankaYonetim.Entities.Hatalar;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Entities;

public enum KrediDurumu { Basvuru, Aktif, Reddedildi, Kapandi }

/// <summary>
/// İhtiyaç kredisi: başvuru olarak başlar, yönetici onaylayınca para müşterinin hesabına geçer ve
/// ödeme planı oluşur. Bütün taksitler ödenince kapanır.
/// </summary>
public class Kredi : VarlikTabani
{
    public string KrediNo { get; set; } = "";

    public int MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    /// <summary>Paranın yatacağı ve taksitlerin çekileceği vadesiz hesap.</summary>
    public int HesapId { get; set; }
    public Hesap? Hesap { get; set; }

    public decimal Tutar { get; set; }
    public int VadeAy { get; set; }

    /// <summary>Aylık sözleşme faizi, vergiler hariç. 0,035 = %3,5.</summary>
    public decimal AylikFaiz { get; set; }

    // Başvuru anında alınan bilgiler ve puan; sonradan değişmez, kararın neye göre verildiği bellidir.
    public decimal AylikGelir { get; set; }
    public decimal DigerTaksitler { get; set; }
    public int Puan { get; set; }
    public string PuanAyrintisi { get; set; } = "";

    public int BasvuranId { get; set; }
    public Personel? Basvuran { get; set; }
    public DateTime BasvuruZamani { get; set; }

    public KrediDurumu Durum { get; private set; } = KrediDurumu.Basvuru;
    public int? KararVerenId { get; private set; }
    public Personel? KararVeren { get; private set; }
    public DateTime? KararZamani { get; private set; }
    public string KararNotu { get; private set; } = "";

    public List<KrediTaksiti> Taksitler { get; private set; } = new();

    public decimal KalanAnapara => Durum == KrediDurumu.Aktif ? Taksitler.Where(t => !t.Odendi).Sum(t => t.Anapara) : 0m;

    public KrediTaksiti? SiradakiTaksit => Taksitler.Where(t => !t.Odendi).MinBy(t => t.Sira);

    /// <summary>Başvuruyu onaylar ve ödeme planını oluşturur. İlk taksit bir ay sonradır.</summary>
    public void Onayla(Personel yonetici, DateTime zaman)
    {
        BasvuruOlmali();
        Taksitler = KrediHesaplayici.OdemePlani(Tutar, VadeAy, AylikFaiz, zaman.Date);
        (Durum, KararVerenId, KararZamani) = (KrediDurumu.Aktif, yonetici.Id, zaman);
        if (yonetici.Id == 0) KararVeren = yonetici; // örnek veride personel henüz kaydedilmemiştir
    }

    public void Reddet(Personel yonetici, DateTime zaman, string gerekce)
    {
        BasvuruOlmali();
        (Durum, KararVerenId, KararZamani, KararNotu) = (KrediDurumu.Reddedildi, yonetici.Id, zaman, gerekce);
    }

    /// <summary>
    /// Sıradaki taksiti ödenmiş sayar; son taksitse krediyi kapatır. Paranın hesaptan çekilmesini servis yapar.
    /// </summary>
    /// <returns>Taksit ile varsa gecikme bedelinin toplamı.</returns>
    public decimal SiradakiniOde(DateTime tarih)
    {
        if (Durum != KrediDurumu.Aktif || SiradakiTaksit is not { } taksit)
            throw new BankaException("Kredinin ödenecek taksiti yok.");
        decimal toplam = taksit.Ode(tarih, AylikFaiz);
        if (SiradakiTaksit is null)
            Durum = KrediDurumu.Kapandi;
        return toplam;
    }

    private void BasvuruOlmali()
    {
        if (Durum != KrediDurumu.Basvuru)
            throw new BankaException("Bu başvuru daha önce karara bağlanmış.");
    }
}

/// <summary>Ödeme planının bir satırı.</summary>
public class KrediTaksiti : VarlikTabani
{
    public int KrediId { get; set; }
    public Kredi? Kredi { get; set; }

    public int Sira { get; set; }
    public DateTime VadeTarihi { get; set; }
    public decimal Anapara { get; set; }
    public decimal Faiz { get; set; }
    public decimal Kkdf { get; set; }
    public decimal Bsmv { get; set; }

    /// <summary>Bu taksit ödendikten sonra kalan anapara.</summary>
    public decimal KalanAnapara { get; set; }

    public DateTime? OdemeTarihi { get; private set; }

    /// <summary>Geç ödendiyse alınan gecikme faizi ve vergileri.</summary>
    public decimal OdenenGecikme { get; private set; }

    public bool Odendi => OdemeTarihi is not null;
    public decimal Tutar => Anapara + Faiz + Kkdf + Bsmv;

    public int GecikenGun(DateTime tarih) => Math.Max(0, ((OdemeTarihi ?? tarih).Date - VadeTarihi.Date).Days);

    /// <summary>
    /// Gecikme bedeli: anapara × gecikme faizi × gün / 30, üstüne KKDF ve BSMV. Ödenmiş taksitte alınan tutardır.
    /// </summary>
    public decimal GecikmeBedeli(DateTime tarih, decimal aylikFaiz)
    {
        if (Odendi) return OdenenGecikme;
        decimal faiz = KrediHesaplayici.Yuvarla(Anapara * aylikFaiz * BankaOranlari.GecikmeCarpani * GecikenGun(tarih) / 30m);
        return faiz + KrediHesaplayici.Yuvarla(faiz * BankaOranlari.Kkdf) + KrediHesaplayici.Yuvarla(faiz * BankaOranlari.Bsmv);
    }

    internal decimal Ode(DateTime tarih, decimal aylikFaiz)
    {
        OdenenGecikme = GecikmeBedeli(tarih, aylikFaiz);
        OdemeTarihi = tarih;
        return Tutar + OdenenGecikme;
    }
}

/// <summary>Eşit taksitli (annüite) kredi hesabı.</summary>
public static class KrediHesaplayici
{
    /// <summary>
    /// Aylık eşit taksit = P × r × (1 + r)^n / ((1 + r)^n − 1).
    /// r, vergiler dahil aylık orandır; vergisiz hesap için <paramref name="vergiOrani"/> 0 verilir.
    /// </summary>
    public static decimal AylikTaksit(decimal tutar, int ay, decimal aylikFaiz, decimal vergiOrani)
    {
        decimal r = aylikFaiz * (1 + vergiOrani);
        if (r == 0) return Yuvarla(tutar / ay);
        decimal us = 1;
        for (int i = 0; i < ay; i++) us *= 1 + r;
        return Yuvarla(tutar * r * us / (us - 1));
    }

    /// <summary>
    /// Ödeme planı. Her ay önce o ayın faizi ve vergileri ayrılır, taksitin kalanı anaparadan düşer.
    /// Kuruş yuvarlamalarından doğan fark son taksite eklenir; anaparaların toplamı her zaman kredi tutarıdır.
    /// </summary>
    public static List<KrediTaksiti> OdemePlani(decimal tutar, int ay, decimal aylikFaiz, DateTime baslangic)
    {
        decimal taksit = AylikTaksit(tutar, ay, aylikFaiz, BankaOranlari.Kkdf + BankaOranlari.Bsmv);
        decimal kalan = tutar;
        var plan = new List<KrediTaksiti>();
        for (int i = 1; i <= ay; i++)
        {
            decimal faiz = Yuvarla(kalan * aylikFaiz);
            decimal kkdf = Yuvarla(faiz * BankaOranlari.Kkdf), bsmv = Yuvarla(faiz * BankaOranlari.Bsmv);
            decimal anapara = i == ay ? kalan : taksit - faiz - kkdf - bsmv;
            kalan -= anapara;
            plan.Add(new KrediTaksiti
            {
                Sira = i, VadeTarihi = baslangic.Date.AddMonths(i),
                Anapara = anapara, Faiz = faiz, Kkdf = kkdf, Bsmv = bsmv, KalanAnapara = kalan
            });
        }
        return plan;
    }

    public static decimal Yuvarla(decimal tutar) => decimal.Round(tutar, 2, MidpointRounding.AwayFromZero);
}

/// <summary>Puan kartının bir satırı: hangi ölçütten kaç puan alındı.</summary>
public record PuanSatiri(string Olcut, int Puan, int EnFazla, string Aciklama)
{
    public override string ToString() => $"{Olcut}: {Puan}/{EnFazla} ({Aciklama})";
}

/// <summary>
/// Kredi başvurusunun 0–100 arası puanı. Yapay zekâ değildir: dört ölçütün sabit kurallarla verdiği puanların
/// toplamıdır ve her puanın nedeni görünür. Eğitim amaçlı örnek bir karttır; kararı yönetici verir.
/// </summary>
public static class KrediPuanKarti
{
    public static IReadOnlyList<PuanSatiri> Hesapla(decimal gelir, decimal mevcutTaksitler, decimal yeniTaksit, int gecikmeSayisi)
    {
        if (gelir <= 0)
            throw new GecersizGirdiException("Aylık gelir sıfırdan büyük olmalı.");
        decimal mevcutOran = mevcutTaksitler / gelir, toplamOran = (mevcutTaksitler + yeniTaksit) / gelir;
        return
        [
            new("Gelir", gelir >= 100_000 ? 20 : gelir >= 60_000 ? 15 : gelir >= 35_000 ? 10 : 5, 20, $"{gelir:N0} TL"),
            new("Mevcut taksitler", mevcutOran == 0 ? 20 : mevcutOran <= 0.20m ? 15 : mevcutOran <= 0.40m ? 8 : 0, 20, $"gelirin %{mevcutOran * 100:N0} kadarı"),
            new("Toplam taksit yükü", toplamOran <= 0.30m ? 40 : toplamOran <= 0.40m ? 30 : toplamOran <= 0.50m ? 18 : toplamOran <= 0.70m ? 6 : 0, 40, $"yeni taksitle gelirin %{toplamOran * 100:N0} kadarı"),
            new("Ödeme geçmişi", gecikmeSayisi == 0 ? 20 : gecikmeSayisi == 1 ? 8 : 0, 20, gecikmeSayisi == 0 ? "geciken taksit yok" : $"{gecikmeSayisi} geciken taksit")
        ];
    }

    public static string Oneri(int puan) => puan >= 70 ? "Uygun görünüyor" : puan >= 50 ? "Dikkatle incelenmeli" : "Riskli";
}
