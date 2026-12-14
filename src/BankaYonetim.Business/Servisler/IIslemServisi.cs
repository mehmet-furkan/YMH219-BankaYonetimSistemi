using BankaYonetim.Entities;

namespace BankaYonetim.Business.Servisler;

public interface IIslemServisi
{
    Islem ParaYatir(string iban, decimal tutar, string aciklama, Personel personel);

    /// <summary>Vadesiz hesapta günlük limit denetlenir (Admin personel için uygulanmaz).</summary>
    Islem ParaCek(string iban, decimal tutar, string aciklama, Personel personel);

    /// <summary>
    /// İki hesap arasında para aktarır. Tek veritabanı işlemi (transaction) içinde yapılır:
    /// ya iki bakiye birden değişir ya hiçbiri. Giden ve gelen olmak üzere iki işlem kaydı döner.
    /// </summary>
    (Islem Giden, Islem Gelen) Havale(string gonderenIban, string aliciIban, decimal tutar, string aciklama, Personel personel);

    /// <summary>Hesabın işlem dökümü, yeniden eskiye.</summary>
    IReadOnlyList<Islem> HesapDokumu(int hesapId);
}
