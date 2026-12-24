using BankaYonetim.Entities;

namespace BankaYonetim.Business.GunSonu;

/// <param name="KapananGun">Kapatılan iş günü.</param>
/// <param name="YeniGun">Açılacak iş günü.</param>
/// <param name="Yonetici">Gün sonunu çalıştıran yönetici.</param>
public record GunSonuBilgisi(DateTime KapananGun, DateTime YeniGun, Personel Yonetici);

/// <summary>
/// Gün sonunda yapılan işlerden biri. GunSonuServisi adımların ne yaptığını bilmez, sırayla çalıştırır;
/// yeni bir iş eklemek için bu arayüzü uygulayan bir sınıf yazmak yeterlidir.
/// </summary>
public interface IGunSonuAdimi
{
    /// <summary>
    /// Adımı uygular ve sonucu tek cümleyle anlatır. Kaydetmez: bütün adımlar tek veritabanı işleminde yazılır.
    /// </summary>
    string Calistir(GunSonuBilgisi bilgi);
}
