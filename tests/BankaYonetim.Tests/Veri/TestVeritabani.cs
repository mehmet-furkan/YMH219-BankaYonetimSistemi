using BankaYonetim.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Tests.Veri;

/// <summary>
/// Her test için bellekte çalışan boş bir SQLite veritabanı.
/// Şema gerçek migration'larla kurulur, böylece migration'lar da sınanmış olur.
/// </summary>
public sealed class TestVeritabani : IDisposable
{
    private readonly SqliteConnection _baglanti;

    public TestVeritabani()
    {
        _baglanti = new SqliteConnection("DataSource=:memory:");
        _baglanti.Open();
        using var baglam = YeniBaglam();
        baglam.Database.Migrate();
    }

    public BankaDbContext YeniBaglam() =>
        new(new DbContextOptionsBuilder<BankaDbContext>().UseSqlite(_baglanti).Options);

    public void Dispose() => _baglanti.Dispose();
}
