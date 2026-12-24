using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Entities.Hesaplar;

/// <summary>
/// Vade sonuna kadar para eklenemeyen ve çekilemeyen, yıllık faiz işleyen hesap.
/// Faiz, dönemin başındaki anapara üzerinden hesaplanır ve gün sonunda bir kez yatar.
/// </summary>
public class VadeliHesap : Hesap
{
    public DateTime VadeBitis { get; set; }

    /// <summary>Yıllık faiz oranı. 0,40 = %40.</summary>
    public decimal FaizOrani { get; set; }

    public VadeTalimati Talimat { get; set; } = VadeTalimati.Yenile;

    /// <summary>Faizin hesaplandığı tutar: dönem başında hesaptaki para.</summary>
    public decimal DonemAnaparasi { get; private set; }

    /// <summary>Yenilenen hesapta son dönemin başlangıcı. İlk dönemde boştur, dönem açılışla başlar.</summary>
    public DateTime? DonemBaslangici { get; private set; }

    /// <summary>Vade doldu, faiz yattı ve hesap yenilenmedi: para artık çekilebilir.</summary>
    public bool VadeIslendi { get; private set; }

    /// <summary>
    /// v1'de vadeli hesaba sonradan para eklenebiliyordu. Böyle hesapların faizi, yönetici inceleyene kadar otomatik ödenmez.
    /// </summary>
    public bool IncelemeGerekli { get; private set; }

    public override string TurAdi => "Vadeli";

    private DateTime DonemBasi => DonemBaslangici ?? AcilisTarihi;

    public bool VadeDolduMu(DateTime tarih) => tarih.Date >= VadeBitis.Date;

    /// <summary>Hesaba para yalnızca bir kez, açılışta yatar; bu tutar ilk dönemin anaparası olur.</summary>
    public override void ParaYatir(decimal tutar)
    {
        base.ParaYatir(tutar);
        DonemAnaparasi = tutar;
    }

    protected override BankaException? YatirmaEngeli() =>
        Id != 0 || DonemAnaparasi > 0 // kaydedilmiş hesaba ya da ikinci kez para girişi yok
            ? new BankaException("Vadeli hesaba sonradan para eklenemez. Müşteri isterse yeni bir vadeli hesap açabilir.")
            : null;

    public override decimal FaizHesapla(DateTime tarih)
    {
        if (VadeIslendi) return 0m; // bu dönemin faizi zaten yattı
        var bitis = tarih < VadeBitis ? tarih : VadeBitis;
        return BasitFaiz(DonemAnaparasi, FaizOrani, DonemBasi, bitis);
    }

    /// <summary>
    /// Vadesi dolan hesabın faizini stopajı düşerek yatırır. Talimat "yenile" ise aynı gün sayısıyla
    /// yeni dönem başlatır; değilse hesabı çekime açar.
    /// </summary>
    /// <param name="gun">Faizin yattığı iş günü. Yeni dönem bu günden başlar.</param>
    public FaizSonucu VadeyiIsle(DateTime gun)
    {
        if (!AktifMi || VadeIslendi || IncelemeGerekli || !VadeDolduMu(gun))
            throw new BankaException($"{Iban} numaralı hesabın işlenecek vadesi yok.");

        var faiz = FaizOnizle(DonemAnaparasi, FaizOrani, DonemBasi, VadeBitis);
        FaizEkle(faiz.Net);

        int gunSayisi = (VadeBitis.Date - DonemBasi.Date).Days;
        if (Talimat == VadeTalimati.Yenile && Bakiye > 0 && gunSayisi > 0)
        {
            DonemAnaparasi = Bakiye;
            DonemBaslangici = gun.Date;
            VadeBitis = gun.Date.AddDays(gunSayisi);
        }
        else
        {
            VadeIslendi = true;
        }
        return faiz;
    }

    /// <summary>Yönetici hesabı inceledi: faiz yalnızca ilk yatırılan tutar üzerinden ödenecek.</summary>
    public void IncelemeyiKapat() => IncelemeGerekli = false;

    /// <summary>
    /// Basit faiz: anapara × yıllık oran × gün / 365, kuruşa yuvarlanır.
    /// </summary>
    public static decimal BasitFaiz(decimal anapara, decimal yillikOran, DateTime baslangic, DateTime bitis)
    {
        var gun = Math.Max(0, (bitis.Date - baslangic.Date).Days);
        return decimal.Round(anapara * yillikOran * gun / 365m, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Vade sonunda alınacak brüt faiz ve kesilecek stopaj. Hesap açılmadan önizleme için de kullanılır.</summary>
    public static FaizSonucu FaizOnizle(decimal anapara, decimal yillikOran, DateTime baslangic, DateTime bitis)
    {
        decimal brut = BasitFaiz(anapara, yillikOran, baslangic, bitis);
        decimal stopaj = decimal.Round(brut * BankaOranlari.StopajOrani(baslangic, bitis), 2, MidpointRounding.AwayFromZero);
        return new FaizSonucu(brut, stopaj);
    }

    protected override BankaException? CekimEngeli(decimal tutar, DateTime tarih) =>
        !VadeDolduMu(tarih) ? new VadeDolmadiException(VadeBitis)
        : !VadeIslendi ? new VadeIslenmediException()
        : base.CekimEngeli(tutar, tarih);
}
