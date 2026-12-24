using BankaYonetim.Entities;
using BankaYonetim.Entities.Hesaplar;
using BankaYonetim.Entities.Musteriler;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Data;

public class BankaDbContext : DbContext
{
    public BankaDbContext(DbContextOptions<BankaDbContext> secenekler) : base(secenekler) { }

    public DbSet<Sube> Subeler => Set<Sube>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Hesap> Hesaplar => Set<Hesap>();
    public DbSet<Islem> Islemler => Set<Islem>();
    public DbSet<Kredi> Krediler => Set<Kredi>();
    public DbSet<KasaOturumu> KasaOturumlari => Set<KasaOturumu>();
    public DbSet<OnayTalebi> OnayTalepleri => Set<OnayTalebi>();
    public DbSet<IsGunu> IsGunleri => Set<IsGunu>();
    public DbSet<DenetimKaydi> DenetimKayitlari => Set<DenetimKaydi>();

    /// <summary>Denetim kaydı yalnızca eklenebilir: değiştirme ya da silme girişimi kaydedilmeden reddedilir.</summary>
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        if (ChangeTracker.Entries<DenetimKaydi>().Any(k => k.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Denetim kaydı değiştirilemez ve silinemez.");
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    /// <summary>Verilen SQLite dosyasına bağlanan bir bağlam oluşturur.</summary>
    public static BankaDbContext Olustur(string? dosyaYolu = null)
    {
        dosyaYolu ??= VeritabaniYolu.Varsayilan();
        Directory.CreateDirectory(Path.GetDirectoryName(dosyaYolu)!);
        var secenekler = new DbContextOptionsBuilder<BankaDbContext>()
            .UseSqlite(VeritabaniYolu.BaglantiDizesi(dosyaYolu))
            .Options;
        return new BankaDbContext(secenekler);
    }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Sube>(e =>
        {
            e.ToTable("Subeler");
            e.Property(s => s.Ad).HasMaxLength(80).IsRequired();
            e.Property(s => s.Il).HasMaxLength(40).IsRequired();
            e.Property(s => s.Adres).HasMaxLength(250);
        });

        mb.Entity<Personel>(e =>
        {
            e.ToTable("Personeller");
            e.Property(p => p.AdSoyad).HasMaxLength(100).IsRequired();
            e.Property(p => p.KullaniciAdi).HasMaxLength(40).IsRequired();
            e.HasIndex(p => p.KullaniciAdi).IsUnique();
            e.Property(p => p.Rol).HasConversion<string>().HasMaxLength(10);
            e.HasOne(p => p.Sube).WithMany(s => s.Personeller)
                .HasForeignKey(p => p.SubeId).OnDelete(DeleteBehavior.Restrict);
        });

        // Tablo başına hiyerarşi (TPH): bireysel ve kurumsal müşteriler tek tabloda, "Tip" sütunuyla ayrılır.
        mb.Entity<Musteri>(e =>
        {
            e.ToTable("Musteriler");
            e.HasDiscriminator<string>("Tip")
                .HasValue<BireyselMusteri>("Bireysel")
                .HasValue<KurumsalMusteri>("Kurumsal");
            e.Property<string>("Tip").HasMaxLength(10);
            e.Property(m => m.MusteriNo).HasMaxLength(12).IsRequired();
            e.HasIndex(m => m.MusteriNo).IsUnique();
            e.Property(m => m.Telefon).HasMaxLength(15);
            e.Property(m => m.Eposta).HasMaxLength(120);
            e.Property(m => m.Adres).HasMaxLength(250);
            e.HasOne(m => m.Sube).WithMany(s => s.Musteriler)
                .HasForeignKey(m => m.SubeId).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<BireyselMusteri>(e =>
        {
            e.Property(m => m.Ad).HasMaxLength(50);
            e.Property(m => m.Soyad).HasMaxLength(50);
            e.Property(m => m.Tckn).HasMaxLength(11);
            e.HasIndex(m => m.Tckn).IsUnique();
        });
        mb.Entity<KurumsalMusteri>(e =>
        {
            e.Property(m => m.Unvan).HasMaxLength(150);
            e.Property(m => m.VergiNo).HasMaxLength(10);
            e.HasIndex(m => m.VergiNo).IsUnique();
        });

        mb.Entity<Hesap>(e =>
        {
            e.ToTable("Hesaplar");
            e.HasDiscriminator<string>("Tip")
                .HasValue<VadesizHesap>("Vadesiz")
                .HasValue<VadeliHesap>("Vadeli")
                .HasValue<DovizHesap>("Doviz");
            e.Property<string>("Tip").HasMaxLength(10);
            e.Property(h => h.Iban).HasMaxLength(26).IsRequired();
            e.HasIndex(h => h.Iban).IsUnique();
            e.Property(h => h.Bakiye).HasPrecision(18, 2)
                .IsConcurrencyToken(); // bakiye başka pencerede değiştiyse eski bakiyenin üstüne yazılmaz
            e.Property(h => h.ParaBirimi).HasConversion<string>().HasMaxLength(3);
            e.Property(h => h.Durum).HasConversion<string>().HasMaxLength(10);
            e.HasOne(h => h.Musteri).WithMany(m => m.Hesaplar)
                .HasForeignKey(h => h.MusteriId).OnDelete(DeleteBehavior.Restrict);
        });
        mb.Entity<VadesizHesap>().Property(h => h.GunlukLimit).HasPrecision(18, 2);
        mb.Entity<VadeliHesap>(e =>
        {
            e.Property(h => h.FaizOrani).HasPrecision(6, 4);
            e.Property(h => h.DonemAnaparasi).HasPrecision(18, 2);
            e.Property(h => h.Talimat).HasColumnName("VadeTalimati").HasConversion<string>().HasMaxLength(15);
        });

        mb.Entity<Islem>(e =>
        {
            e.ToTable("Islemler");
            e.Property(i => i.Tur).HasConversion<string>().HasMaxLength(12);
            e.Property(i => i.Tutar).HasPrecision(18, 2);
            e.Property(i => i.Aciklama).HasMaxLength(200);
            e.Property(i => i.RiskNedeni).HasMaxLength(200);
            e.Property(i => i.IncelemeDurumu).HasConversion<string>().HasMaxLength(10);
            e.HasIndex(i => i.Tarih);
            e.HasIndex(i => i.RiskPuani);
            e.HasOne(i => i.Hesap).WithMany(h => h.Islemler)
                .HasForeignKey(i => i.HesapId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.KarsiHesap).WithMany()
                .HasForeignKey(i => i.KarsiHesapId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(i => i.Personel).WithMany()
                .HasForeignKey(i => i.PersonelId).OnDelete(DeleteBehavior.Restrict);
        });

        // Bir talep en fazla bir para hareketi doğurabilir; bunu veritabanı da garanti eder.
        mb.Entity<Islem>().HasIndex(i => i.OnayTalebiId).IsUnique();
        mb.Entity<Islem>().HasOne(i => i.OnayTalebi).WithMany()
            .HasForeignKey(i => i.OnayTalebiId).OnDelete(DeleteBehavior.Restrict);

        mb.Entity<Islem>().HasOne(i => i.KasaOturumu).WithMany()
            .HasForeignKey(i => i.KasaOturumuId).OnDelete(DeleteBehavior.Restrict);

        // Bir işlem en fazla bir kez iptal edilebilir; bunu veritabanı da garanti eder.
        mb.Entity<Islem>().HasIndex(i => i.IptalEdilenId).IsUnique();
        mb.Entity<Islem>().HasOne(i => i.IptalEdilen).WithMany()
            .HasForeignKey(i => i.IptalEdilenId).OnDelete(DeleteBehavior.Restrict);
        mb.Entity<Islem>().Property(i => i.IptalEdildi).IsConcurrencyToken();
        mb.Entity<Islem>().Property(i => i.GrupNo).HasMaxLength(32);
        mb.Entity<Islem>().HasIndex(i => i.GrupNo);

        mb.Entity<Kredi>(e =>
        {
            e.ToTable("Krediler");
            e.Property(k => k.KrediNo).HasMaxLength(12).IsRequired();
            e.HasIndex(k => k.KrediNo).IsUnique();
            e.Property(k => k.Tutar).HasPrecision(18, 2);
            e.Property(k => k.AylikFaiz).HasPrecision(6, 4);
            e.Property(k => k.AylikGelir).HasPrecision(18, 2);
            e.Property(k => k.DigerTaksitler).HasPrecision(18, 2);
            e.Property(k => k.PuanAyrintisi).HasMaxLength(500);
            e.Property(k => k.KararNotu).HasMaxLength(200);
            e.Property(k => k.Durum).HasConversion<string>().HasMaxLength(12).IsConcurrencyToken();
            e.HasOne(k => k.Musteri).WithMany().HasForeignKey(k => k.MusteriId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.Hesap).WithMany().HasForeignKey(k => k.HesapId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.Basvuran).WithMany().HasForeignKey(k => k.BasvuranId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.KararVeren).WithMany().HasForeignKey(k => k.KararVerenId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(k => k.Taksitler).WithOne(t => t.Kredi).HasForeignKey(t => t.KrediId).OnDelete(DeleteBehavior.Cascade);
        });
        mb.Entity<KrediTaksiti>(e =>
        {
            e.ToTable("KrediTaksitleri");
            e.HasIndex(t => new { t.KrediId, t.Sira }).IsUnique();
            e.Property(t => t.OdemeTarihi).IsConcurrencyToken(); // aynı taksit iki pencereden iki kez ödenemez
            foreach (var alan in new[] { nameof(KrediTaksiti.Anapara), nameof(KrediTaksiti.Faiz), nameof(KrediTaksiti.Kkdf),
                         nameof(KrediTaksiti.Bsmv), nameof(KrediTaksiti.KalanAnapara), nameof(KrediTaksiti.OdenenGecikme) })
                e.Property(alan).HasPrecision(18, 2);
        });

        mb.Entity<KasaOturumu>(e =>
        {
            e.ToTable("KasaOturumlari");
            e.Property(k => k.Acik).IsConcurrencyToken();
            e.Property(k => k.FarkAciklamasi).HasMaxLength(200);
            e.HasIndex(k => k.IsTarihi);
            // Bir personelin aynı anda yalnızca bir açık kasası olabilir.
            e.HasIndex(k => k.PersonelId).IsUnique().HasFilter("\"Acik\" = 1");
            e.HasOne(k => k.Personel).WithMany().HasForeignKey(k => k.PersonelId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(k => k.Kapatan).WithMany().HasForeignKey(k => k.KapatanId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(k => k.Bakiyeler).WithOne().HasForeignKey(b => b.KasaOturumuId).OnDelete(DeleteBehavior.Cascade);
        });
        mb.Entity<KasaBakiyesi>(e =>
        {
            e.ToTable("KasaBakiyeleri");
            e.Property(b => b.ParaBirimi).HasConversion<string>().HasMaxLength(3);
            e.HasIndex(b => new { b.KasaOturumuId, b.ParaBirimi }).IsUnique();
            e.Property(b => b.Acilis).HasPrecision(18, 2);
            e.Property(b => b.Giris).HasPrecision(18, 2).IsConcurrencyToken();
            e.Property(b => b.Cikis).HasPrecision(18, 2).IsConcurrencyToken();
            e.Property(b => b.Sayilan).HasPrecision(18, 2);
        });

        mb.Entity<OnayTalebi>(e =>
        {
            e.ToTable("OnayTalepleri");
            e.Property(t => t.Tur).HasConversion<string>().HasMaxLength(10);
            e.Property(t => t.Tutar).HasPrecision(18, 2);
            e.Property(t => t.Aciklama).HasMaxLength(200);
            e.Property(t => t.RiskNedeni).HasMaxLength(200);
            e.Property(t => t.KararNotu).HasMaxLength(200);
            e.Property(t => t.Durum).HasConversion<string>().HasMaxLength(12).IsConcurrencyToken();
            e.HasIndex(t => t.Durum);
            e.HasOne(t => t.Hesap).WithMany().HasForeignKey(t => t.HesapId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.KarsiHesap).WithMany().HasForeignKey(t => t.KarsiHesapId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.Isteyen).WithMany().HasForeignKey(t => t.IsteyenId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.KararVeren).WithMany().HasForeignKey(t => t.KararVerenId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<IsGunu>(e =>
        {
            e.ToTable("IsGunleri");
            e.HasIndex(g => g.Tarih).IsUnique(); // aynı gün iki kez açılamaz, dolayısıyla iki kez kapatılamaz
            e.Property(g => g.Acik).IsConcurrencyToken();
            e.Property(g => g.Ozet).HasMaxLength(500);
            e.HasOne(g => g.Kapatan).WithMany()
                .HasForeignKey(g => g.KapatanId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<DenetimKaydi>(e =>
        {
            e.ToTable("DenetimKayitlari");
            e.Property(k => k.Olay).HasMaxLength(60).IsRequired();
            e.Property(k => k.Aciklama).HasMaxLength(300);
            e.HasIndex(k => k.IsTarihi);
            e.HasOne(k => k.Personel).WithMany()
                .HasForeignKey(k => k.PersonelId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
