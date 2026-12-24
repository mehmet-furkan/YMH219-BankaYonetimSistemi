using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Business.Servisler;

public interface IHesapServisi
{
    /// <summary>TL vadesiz hesap açar. İlk yatırma 0'dan büyükse bir "Yatırma" işlemi de kaydedilir.</summary>
    VadesizHesap VadesizAc(int musteriId, Personel personel, decimal ilkYatirma = 0, decimal gunlukLimit = 50_000m);

    /// <summary>Vadeli hesaba sonradan para eklenemediği için ilk yatırma zorunludur.</summary>
    VadeliHesap VadeliAc(int musteriId, Personel personel, DateTime vadeBitis, decimal faizOrani, decimal ilkYatirma,
        VadeTalimati talimat = VadeTalimati.Yenile);

    DovizHesap DovizAc(int musteriId, Personel personel, ParaBirimi paraBirimi, decimal ilkYatirma = 0);

    /// <summary>Bakiyesi sıfır olmayan hesap kapatılamaz (Hesap.Kapat reddeder).</summary>
    void Kapat(int hesapId);

    /// <summary>Vadeli hesabın vade sonu talimatını değiştirir (yenile / vadesize aktar).</summary>
    void TalimatDegistir(int hesapId, VadeTalimati talimat);

    Hesap? IbanIleBul(string iban);

    IReadOnlyList<Hesap> MusteriHesaplari(int musteriId);

    /// <summary>
    /// Hesaplar ekranının satırları. Arama metni IBAN (boşluklu ya da boşluksuz), müşteri no ya da
    /// müşteri adında aranır. Kapalı hesaplar istenmedikçe gelmez.
    /// </summary>
    IReadOnlyList<HesapListesiSatiri> Listele(string? metin, HesapTuruSecimi tur = HesapTuruSecimi.Tumu, bool kapalilariDeGetir = false);

    /// <summary>Hesap açma formundaki önizleme: bugünden vade bitişine kadar işleyecek faiz ve kesilecek stopaj.</summary>
    FaizSonucu VadeSonuFaizi(decimal anapara, decimal faizOrani, DateTime vadeBitis);
}
