using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Business.Servisler;

public enum SilmeSonucu { Silindi, PasifeAlindi }

public interface IMusteriServisi
{
    /// <summary>Doğrular, müşteri numarası verir ve kaydeder. Bireysel ya da kurumsal olabilir.</summary>
    Musteri Ekle(Musteri musteri);

    /// <summary>Doğrular ve kaydeder. Doğrulama başarısız olursa müşterinin alanları eski değerlerine döner.</summary>
    void Guncelle(Musteri musteri);

    /// <summary>Pasif müşteriyi yeniden aktif yapar.</summary>
    void AktifeAl(int id);

    /// <summary>Müşteri formundaki şube seçimi için şubeler (ada göre sıralı).</summary>
    IReadOnlyList<Sube> Subeler();

    Musteri? Bul(int id);

    /// <summary>Müşteri no, ad, soyad, unvan, TCKN ya da vergi numarasında arar. Boş metin hepsini getirir.</summary>
    IReadOnlyList<Musteri> Ara(string? metin, bool pasifleriDeGetir = false);

    /// <summary>
    /// Müşteri listesi ekranı için arama ve tür süzgecini uygular; her satıra şube adını ve
    /// müşterinin hesaplarını (master-detail için) ekler.
    /// </summary>
    IReadOnlyList<MusteriSatiri> Listele(string? metin, MusteriTuruSecimi tur = MusteriTuruSecimi.Tumu, bool pasifleriDeGetir = false);

    /// <summary>
    /// Aktif hesabı olan müşteri silinemez (BankaException). Hiç hesabı yoksa silinir;
    /// yalnızca kapalı hesapları varsa geçmiş kayıtlar korunsun diye pasife alınır.
    /// </summary>
    SilmeSonucu Sil(int id);
}
