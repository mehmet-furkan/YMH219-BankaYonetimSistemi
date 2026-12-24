using System.Text.RegularExpressions;
using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Business.Servisler;

/// <summary>Formdan gelen personel bilgileri (parola hariç).</summary>
public record PersonelBilgisi(string AdSoyad, string KullaniciAdi, RolTipi Rol, int SubeId);

public interface IPersonelServisi
{
    IReadOnlyList<PersonelSatiri> Listele(bool pasiflerDahil);
    Personel Getir(int id);
    Personel Ekle(PersonelBilgisi bilgi, string parola);

    /// <param name="yeniParola">Boş ya da null ise parola değişmez.</param>
    void Guncelle(int id, PersonelBilgisi bilgi, string? yeniParola = null);

    /// <summary>Personel silinmez, pasife alınır: yaptığı işlemlerin kaydı bozulmasın. Pasif personel giriş yapamaz.</summary>
    void AktiflikDegistir(int id, bool aktif);
}

/// <summary>
/// Personel yönetimi. Arayüz menüyü zaten gizler ama yetki burada da denetlenir:
/// servis yalnızca yönetici (Admin) adına çalışır.
/// </summary>
public partial class PersonelServisi : IPersonelServisi
{
    private readonly BankaDbContext _baglam;
    private readonly IKimlikServisi _kimlik;
    private readonly Personel _islemYapan;
    private readonly IDenetim? _denetim;

    public PersonelServisi(BankaDbContext baglam, IKimlikServisi kimlik, Personel islemYapan, IDenetim? denetim = null)
    {
        Yetki.AdminIste(islemYapan);
        _baglam = baglam;
        _kimlik = kimlik;
        _islemYapan = islemYapan;
        _denetim = denetim;
    }

    public IReadOnlyList<PersonelSatiri> Listele(bool pasiflerDahil) =>
        _baglam.Personeller
            .Where(p => pasiflerDahil || p.Aktif)
            .Select(p => new PersonelSatiri
            {
                Id = p.Id,
                AdSoyad = p.AdSoyad,
                KullaniciAdi = p.KullaniciAdi,
                Rol = p.Rol == RolTipi.Admin ? "Yönetici" : "Gişe",
                Sube = p.Sube!.Ad,
                Aktif = p.Aktif,
                IslemSayisi = _baglam.Islemler.Count(i => i.PersonelId == p.Id)
            })
            .ToList()
            .OrderByDescending(p => p.Aktif).ThenBy(p => p.AdSoyad, StringComparer.CurrentCulture)
            .ToList();

    public Personel Getir(int id) =>
        _baglam.Personeller.Find(id) ?? throw new GecersizGirdiException("Personel bulunamadı.");

    public Personel Ekle(PersonelBilgisi bilgi, string parola)
    {
        bilgi = Dogrula(bilgi, id: null);
        var personel = new Personel();
        Aktar(bilgi, personel);
        _kimlik.ParolaBelirle(personel, parola); // kısa parolada hata verir, henüz bir şey eklenmemiştir
        _baglam.Personeller.Add(personel);
        _denetim?.Yaz("Personel eklendi", $"{personel.AdSoyad} ({personel.KullaniciAdi})");
        _baglam.KaydetYaDaGeriAl();
        return personel;
    }

    public void Guncelle(int id, PersonelBilgisi bilgi, string? yeniParola = null)
    {
        var personel = Getir(id);
        bilgi = Dogrula(bilgi, id);
        if (personel.AdminMi && bilgi.Rol != RolTipi.Admin)
            SonYoneticiyiKoru(personel, "yetkisi alınamaz");
        if (!string.IsNullOrEmpty(yeniParola))
            _kimlik.ParolaBelirle(personel, yeniParola);

        Aktar(bilgi, personel);
        _denetim?.Yaz("Personel güncellendi", $"{personel.AdSoyad} ({personel.KullaniciAdi})" +
            (string.IsNullOrEmpty(yeniParola) ? "" : ", parola yenilendi"));
        _baglam.KaydetYaDaGeriAl();
    }

    public void AktiflikDegistir(int id, bool aktif)
    {
        var personel = Getir(id);
        if (!aktif)
        {
            if (personel.Id == _islemYapan.Id)
                throw new BankaException("Kendi hesabınızı pasife alamazsınız.");
            SonYoneticiyiKoru(personel, "pasife alınamaz");
        }
        personel.Aktif = aktif;
        _denetim?.Yaz(aktif ? "Personel aktife alındı" : "Personel pasife alındı", $"{personel.AdSoyad} ({personel.KullaniciAdi})");
        _baglam.KaydetYaDaGeriAl();
    }

    /// <summary>En az bir aktif yönetici kalmalı; yoksa kimse personel ekleyemez.</summary>
    private void SonYoneticiyiKoru(Personel personel, string engel)
    {
        bool baskaVar = _baglam.Personeller.Any(p => p.Id != personel.Id && p.Aktif && p.Rol == RolTipi.Admin);
        if (personel is { AdminMi: true, Aktif: true } && !baskaVar)
            throw new BankaException($"{personel.AdSoyad} tek aktif yönetici olduğu için {engel}.");
    }

    /// <summary>Bilgileri temizleyip denetler. Varlığa ancak bu geçtikten sonra yazılır.</summary>
    private PersonelBilgisi Dogrula(PersonelBilgisi b, int? id)
    {
        b = b with { AdSoyad = (b.AdSoyad ?? "").Trim(), KullaniciAdi = (b.KullaniciAdi ?? "").Trim() };
        if (b.AdSoyad.Length is 0 or > 100)
            throw new GecersizGirdiException("Ad soyad boş olamaz ve 100 karakteri geçemez.");
        if (!KullaniciAdiKurali().IsMatch(b.KullaniciAdi))
            throw new GecersizGirdiException("Kullanıcı adı 3-40 karakter olmalı; yalnızca küçük harf (a-z), rakam, nokta ve alt çizgi içerebilir.");
        if (!_baglam.Subeler.Any(s => s.Id == b.SubeId))
            throw new GecersizGirdiException("Şube seçilmeli.");
        if (_baglam.Personeller.Any(p => p.KullaniciAdi == b.KullaniciAdi && p.Id != id))
            throw new GecersizGirdiException($"\"{b.KullaniciAdi}\" kullanıcı adı zaten kullanılıyor.");
        return b;
    }

    private static void Aktar(PersonelBilgisi b, Personel p)
    {
        p.AdSoyad = b.AdSoyad;
        p.KullaniciAdi = b.KullaniciAdi;
        p.Rol = b.Rol;
        p.SubeId = b.SubeId;
    }

    [GeneratedRegex(@"\A[a-z0-9._]{3,40}\z")]
    private static partial Regex KullaniciAdiKurali();
}

/// <summary>Yönetim servislerinin ortak yetki denetimi.</summary>
internal static class Yetki
{
    public static void AdminIste(Personel? personel)
    {
        if (personel is not { AdminMi: true, Aktif: true })
            throw new BankaException("Bu işlem için yönetici yetkisi gerekir.");
    }
}
