using System.Linq.Expressions;
using BankaYonetim.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaYonetim.Data.Depolar;

/// <summary>IRepository&lt;T&gt; arayüzünün EF Core ile yazılmış genel uygulaması.</summary>
public class Repository<T> : IRepository<T> where T : VarlikTabani
{
    protected readonly BankaDbContext Baglam;
    protected readonly DbSet<T> Kume;

    public Repository(BankaDbContext baglam)
    {
        Baglam = baglam;
        Kume = baglam.Set<T>();
    }

    public virtual T? Bul(int id) => Kume.Find(id);

    public virtual IReadOnlyList<T> Tumu() => Kume.ToList();

    public virtual IReadOnlyList<T> Ara(Expression<Func<T, bool>> kosul) => Kume.Where(kosul).ToList();

    public bool VarMi(Expression<Func<T, bool>> kosul) => Kume.Any(kosul);

    public void Ekle(T varlik) => Kume.Add(varlik);

    public void Guncelle(T varlik) => Kume.Update(varlik);

    public void Sil(T varlik) => Kume.Remove(varlik);

    public int Kaydet() => Baglam.SaveChanges();
}
