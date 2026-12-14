using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;

namespace BankaYonetim.Business.Servisler;

public interface IHesapServisi
{
    /// <summary>TL vadesiz hesap açar. İlk yatırma 0'dan büyükse bir "Yatırma" işlemi de kaydedilir.</summary>
    VadesizHesap VadesizAc(int musteriId, Personel personel, decimal ilkYatirma = 0, decimal gunlukLimit = 50_000m);

    VadeliHesap VadeliAc(int musteriId, Personel personel, DateTime vadeBitis, decimal faizOrani, decimal ilkYatirma = 0);

    DovizHesap DovizAc(int musteriId, Personel personel, ParaBirimi paraBirimi, decimal ilkYatirma = 0);

    /// <summary>Bakiyesi sıfır olmayan hesap kapatılamaz (Hesap.Kapat reddeder).</summary>
    void Kapat(int hesapId);

    Hesap? IbanIleBul(string iban);

    IReadOnlyList<Hesap> MusteriHesaplari(int musteriId);
}
