using System.Linq.Expressions;
using BankaYonetim.Entities;

namespace BankaYonetim.Data.Depolar;

/// <summary>Her varlık türü için ortak veri erişim işlemleri (generic arayüz).</summary>
public interface IRepository<T> where T : VarlikTabani
{
    T? Bul(int id);
    IReadOnlyList<T> Tumu();
    IReadOnlyList<T> Ara(Expression<Func<T, bool>> kosul);
    bool VarMi(Expression<Func<T, bool>> kosul);
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);
    int Kaydet();
}
