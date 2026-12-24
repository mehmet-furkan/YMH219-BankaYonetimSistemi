using BankaYonetim.Business;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BankaYonetim.Tests.Veri;

/// <summary>v1 veritabanı yeni sürüme taşınınca bakiyeler korunmalı, vadeli hesapların dönemi doğru kurulmalı.</summary>
public sealed class V1GecisTestleri : IDisposable
{
    private readonly string _klasor = Directory.CreateTempSubdirectory("banka-gecis-").FullName;
    private string Dosya => Path.Combine(_klasor, "banka.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.Delete(_klasor, recursive: true);
    }

    private void V1VeritabaniOlustur()
    {
        using var b = BankaDbContext.Olustur(Dosya);
        b.GetService<IMigrator>().Migrate("20261214090838_IlkSema");
        b.Database.ExecuteSqlRaw("""
            INSERT INTO Subeler (Id, Ad, Il, Adres) VALUES (1, 'Merkez', 'Ankara', '');
            INSERT INTO Personeller (Id, AdSoyad, KullaniciAdi, ParolaOzeti, Tuz, Rol, Aktif, SubeId)
                VALUES (1, 'Yönetici', 'admin', '', '', 'Admin', 1, 1);
            INSERT INTO Musteriler (Id, MusteriNo, Telefon, Eposta, Adres, KayitTarihi, Aktif, SubeId, Tip, Ad, Soyad, Tckn, DogumTarihi)
                VALUES (1, 'M000001', '', '', '', '2026-01-01 00:00:00', 1, 1, 'Bireysel', 'Deneme', 'Kişi', '10000000146', '1990-01-01 00:00:00');
            INSERT INTO Hesaplar (Id, Iban, Bakiye, ParaBirimi, AcilisTarihi, Durum, MusteriId, Tip, VadeBitis, FaizOrani) VALUES
                (1, 'V1', '10000.0', 'TRY', '2026-12-01 10:00:00', 'Aktif', 1, 'Vadeli', '2027-03-01 00:00:00', '0.4'),
                (2, 'V2', '100000.0', 'TRY', '2026-12-01 10:00:00', 'Aktif', 1, 'Vadeli', '2027-03-01 00:00:00', '0.4'),
                (3, 'V3', '5000.0', 'TRY', '2026-12-01 10:00:00', 'Aktif', 1, 'Vadeli', '2027-03-01 00:00:00', '0.4'),
                (4, 'V4', '700.0', 'TRY', '2026-11-01 10:00:00', 'Aktif', 1, 'Vadeli', '2026-12-10 00:00:00', '0.4');
            INSERT INTO Islemler (Id, Tur, Tutar, Tarih, Aciklama, HesapId, PersonelId, RiskPuani, RiskNedeni, IncelemeDurumu) VALUES
                (1, 'Yatirma', '10000.0', '2026-12-01 10:00:00', 'Hesap açılışı', 1, 1, 0, '', 'Bekliyor'),
                (2, 'Yatirma', '10000.0', '2026-12-01 10:00:00', 'Hesap açılışı', 2, 1, 0, '', 'Bekliyor'),
                (3, 'Yatirma', '90000.0', '2026-12-20 10:00:00', 'Ek para', 2, 1, 0, '', 'Bekliyor'),
                (4, 'Yatirma', '5000.0', '2026-12-10 11:00:00', 'Sonradan', 3, 1, 0, '', 'Bekliyor'),
                (5, 'Yatirma', '700.0', '2026-12-10 11:00:00', 'Vade günü', 4, 1, 0, '', 'Bekliyor');
            """);
    }

    [Fact]
    public void V1Veritabani_YedeklenirVeDogruTasinir()
    {
        V1VeritabaniOlustur();
        using (var b = BankaDbContext.Olustur(Dosya))
            Assert.False(VeritabaniHazirlayici.Hazirla(b, new DateTime(2026, 12, 24)));

        using var yeni = BankaDbContext.Olustur(Dosya);
        var h = yeni.Hesaplar.OfType<VadeliHesap>().OrderBy(x => x.Id).ToList();
        Assert.Equal([10_000m, 100_000m, 5_000m, 700m], h.Select(x => x.Bakiye));
        Assert.Equal([10_000m, 10_000m, 5_000m, 700m], h.Select(x => x.DonemAnaparasi));
        Assert.Equal([false, true, false, true], h.Select(x => x.IncelemeGerekli)); // ek para ya da vadeden sonra giren para
        Assert.All(h, x => Assert.Equal(VadeTalimati.VadesizeAktar, x.Talimat)); // müşteri istemeden yeniden vadeye bağlanmaz

        // Dönemi sıfır gün olan hesap incelendikten sonra faizsiz biçimde çekime açılır, sonsuz döngüye girmez.
        h[3].IncelemeyiKapat();
        h[3].Talimat = VadeTalimati.Yenile;
        Assert.Equal(0m, h[3].VadeyiIsle(new DateTime(2026, 12, 25)).Net);
        Assert.True(h[3].VadeIslendi);
        Assert.Null(h[0].DonemBaslangici);
        Assert.Equal(new DateTime(2026, 12, 10), h[2].DonemBaslangici!.Value.Date); // faiz paranın yattığı günden başlar
        Assert.Equal(new DateTime(2026, 12, 24), yeni.IsGunleri.Single().Tarih);

        string yedek = Assert.Single(Directory.GetFiles(_klasor, "banka-yedek-*.db"));
        using var eski = new SqliteConnection($"Data Source={yedek}");
        eski.Open();
        using var komut = eski.CreateCommand();
        komut.CommandText = "SELECT COUNT(*) FROM Islemler";
        Assert.Equal(5L, komut.ExecuteScalar());
    }

    [Fact]
    public void GuncelVeritabani_YenidenYedeklenmez()
    {
        for (int i = 0; i < 2; i++)
            using (var b = BankaDbContext.Olustur(Dosya))
                VeritabaniHazirlayici.Hazirla(b, new DateTime(2026, 12, 24));
        Assert.Empty(Directory.GetFiles(_klasor, "banka-yedek-*.db"));
    }
}
