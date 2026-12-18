using BankaYonetim.Entities;

namespace BankaYonetim.Business.YapayZeka;

/// <summary>
/// İşlemden <see cref="RiskOzellikleri"/> çıkarır. Eğitimde de yeni işlem puanlanırken de aynı metot
/// kullanılır; böylece model eğitimde ne gördüyse kullanımda da onu görür.
/// </summary>
public static class OzellikCikarici
{
    /// <param name="islem">Özellikleri çıkarılacak işlem.</param>
    /// <param name="gecmis">
    /// Müşterinin aynı para birimindeki, bu işlemden ÖNCE yapılmış işlemleri.
    /// İşlemin kendisi ya da sonrası verilmemelidir (model geleceği görmüş olur).
    /// </param>
    /// <param name="hesapAcilis">İşlemin yapıldığı hesabın açılış tarihi.</param>
    public static RiskOzellikleri Cikar(Islem islem, IReadOnlyCollection<Islem> gecmis, DateTime hesapAcilis)
    {
        bool cikis = !islem.GirisMi;
        var hesapGecmisi = gecmis.Where(g => g.HesapId == islem.HesapId).ToList();
        var cikislar = hesapGecmisi.Where(g => !g.GirisMi).ToList();

        decimal ortalama = gecmis.Count == 0 ? islem.Tutar : gecmis.Average(g => g.Tutar);
        // Bakiye her zaman işlemlerin toplamına eşittir; geçmişten hesaplanınca eski işlemler de puanlanabilir.
        decimal oncekiBakiye = hesapGecmisi.Sum(g => g.GirisMi ? g.Tutar : -g.Tutar);

        bool havale = islem.Tur == IslemTuru.GidenHavale;
        bool ilkKez = havale && !gecmis.Any(g =>
            g.Tur == IslemTuru.GidenHavale && g.KarsiHesapId == islem.KarsiHesapId);

        return new RiskOzellikleri
        {
            Tutar = (float)islem.Tutar,
            OrtalamaOrani = ortalama <= 0 ? 1 : (float)(islem.Tutar / ortalama),
            BakiyeOrani = cikis && oncekiBakiye > 0 ? (float)Math.Min(1, islem.Tutar / oncekiBakiye) : 0,
            Saat = (float)islem.Tarih.TimeOfDay.TotalHours,
            HaftaSonu = islem.Tarih.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ? 1 : 0,
            Son1SaatCikis = cikislar.Count(g => g.Tarih > islem.Tarih.AddHours(-1)),
            Son24SaatCikis = cikislar.Count(g => g.Tarih > islem.Tarih.AddHours(-24)),
            IlkKezAlici = ilkKez ? 1 : 0,
            HesapYasi = (float)Math.Max(0, (islem.Tarih - hesapAcilis).TotalDays),
            CikisMi = cikis ? 1 : 0,
            GidenHavaleMi = havale ? 1 : 0
        };
    }

    /// <summary>
    /// Çok sayıda işlemin özelliklerini birlikte çıkarır (eğitim ve geçmişi puanlama için).
    /// Her işlem yalnızca kendinden öncekilerle karşılaştırılır. İşlemlerin Hesap bilgisi yüklenmiş olmalıdır.
    /// </summary>
    public static IReadOnlyList<(Islem Islem, RiskOzellikleri Ozellikler)> TopluCikar(IEnumerable<Islem> islemler)
    {
        var sonuc = new List<(Islem, RiskOzellikleri)>();
        foreach (var grup in islemler.GroupBy(i => (i.Hesap!.MusteriId, i.Hesap.ParaBirimi)))
        {
            var gecmis = new List<Islem>();
            foreach (var islem in grup.OrderBy(i => i.Tarih).ThenBy(i => i.Id))
            {
                sonuc.Add((islem, Cikar(islem, gecmis, islem.Hesap!.AcilisTarihi)));
                gecmis.Add(islem);
            }
        }
        return sonuc;
    }
}
