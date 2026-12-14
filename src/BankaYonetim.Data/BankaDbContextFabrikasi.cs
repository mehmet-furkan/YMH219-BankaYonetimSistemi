using Microsoft.EntityFrameworkCore.Design;

namespace BankaYonetim.Data;

/// <summary>"dotnet ef migrations" komutunun tasarım zamanında bağlam oluşturabilmesi için.</summary>
public class BankaDbContextFabrikasi : IDesignTimeDbContextFactory<BankaDbContext>
{
    public BankaDbContext CreateDbContext(string[] args) =>
        BankaDbContext.Olustur(Path.Combine(Path.GetTempPath(), "banka-tasarim.db"));
}
