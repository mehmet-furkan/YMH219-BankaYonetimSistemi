using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Entities.Musteriler;

namespace BankaYonetim.Business.Servisler;

public enum SilmeSonucu { Silindi, PasifeAlindi }

public interface IMusteriServisi
{
    /// <summary>Doğrular, müşteri numarası verir ve kaydeder. Bireysel ya da kurumsal olabilir.</summary>
    Musteri Ekle(Musteri musteri);

    void Guncelle(Musteri musteri);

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
