namespace BankaYonetim.Data.OrnekVeri;

/// <summary>
/// Örnek veride kullanılan uydurma ad, soyad ve şirket adı parçaları.
/// Ad ve soyadlar rastgele eşleştirilir; hiçbiri gerçek bir kişiyi ya da şirketi temsil etmez.
/// </summary>
internal static class OrnekIsimler
{
    public static readonly string[] Adlar =
    {
        "Ahmet", "Ayşe", "Mehmet", "Fatma", "Mustafa", "Zeynep", "Emre", "Elif", "Can", "Merve",
        "Burak", "Selin", "Murat", "Esra", "Kerem", "Derya", "Onur", "Gizem", "Serkan", "Büşra",
        "Hakan", "İrem", "Okan", "Ceren", "Tolga", "Damla", "Volkan", "Ebru", "Cem", "Nazlı"
    };

    public static readonly string[] Soyadlar =
    {
        "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Aydın", "Öztürk", "Arslan", "Doğan",
        "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özdemir", "Polat", "Erdem", "Güneş"
    };

    public static readonly string[] SirketOnEkleri =
    {
        "Akdeniz", "Yeşilvadi", "Kuzeyrüzgârı", "Mavikum", "Altınbaşak", "Gökkuşağı", "Çınaraltı", "Dörtyol"
    };

    public static readonly string[] SirketAlanlari =
    {
        "Gıda", "Lojistik", "Yazılım", "Tekstil", "İnşaat", "Turizm", "Mobilya", "Tarım"
    };

    public static readonly string[] SirketTurleri = { "A.Ş.", "Ltd. Şti." };

    public static readonly string[] HavaleAciklamalari =
    {
        "Kira ödemesi", "Fatura", "Borç ödemesi", "Aidat", "Alışveriş", "Maaş", "Hediye", "Tedarikçi ödemesi"
    };
}
