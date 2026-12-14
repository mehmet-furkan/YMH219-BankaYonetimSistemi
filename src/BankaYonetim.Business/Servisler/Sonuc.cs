using BankaYonetim.Entities.Hatalar;

namespace BankaYonetim.Business.Servisler;

/// <summary>
/// Bir işlemin sonucunu taşıyan generic dönüş tipi: ya değer (Basarili) ya da kullanıcıya gösterilecek hata mesajı.
/// Servisler kural ihlalinde BankaException fırlatır; arayüz Calistir ile bunu Sonuc'a çevirip mesajı gösterir.
/// </summary>
public sealed class Sonuc<T>
{
    public bool Basarili { get; }
    public T? Deger { get; }
    public string Mesaj { get; }

    private Sonuc(bool basarili, T? deger, string mesaj)
    {
        Basarili = basarili;
        Deger = deger;
        Mesaj = mesaj;
    }

    public static Sonuc<T> Tamam(T deger, string mesaj = "İşlem başarılı.") => new(true, deger, mesaj);

    public static Sonuc<T> Hata(string mesaj) => new(false, default, mesaj);

    /// <summary>Verilen işi çalıştırır; bankacılık kuralı hatasını yakalayıp Hata sonucuna çevirir.</summary>
    public static Sonuc<T> Calistir(Func<T> is_)
    {
        try
        {
            return Tamam(is_());
        }
        catch (BankaException hata)
        {
            return Hata(hata.Message);
        }
    }
}
