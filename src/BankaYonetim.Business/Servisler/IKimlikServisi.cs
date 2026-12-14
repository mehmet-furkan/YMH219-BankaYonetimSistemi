using BankaYonetim.Entities;

namespace BankaYonetim.Business.Servisler;

public interface IKimlikServisi
{
    /// <summary>Parolayı tuzlayıp özetler ve personele yazar. Parolanın kendisi saklanmaz.</summary>
    void ParolaBelirle(Personel personel, string parola);

    /// <summary>
    /// Kullanıcı adı ve parolayı denetler, doğruysa personeli döndürür.
    /// Hatalıysa BankaException fırlatır; 3 hatalı denemeden sonra kullanıcı adı 30 saniye kilitlenir.
    /// </summary>
    Personel GirisYap(string kullaniciAdi, string parola);
}
