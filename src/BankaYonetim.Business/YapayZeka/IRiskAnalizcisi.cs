namespace BankaYonetim.Business.YapayZeka;

/// <summary>
/// Bir işlemin ne kadar şüpheli olduğunu puanlayan bileşen. Servisler yalnızca bu arayüzü bilir;
/// testlerde ML.NET yerine sabit puan veren sahte bir sınıf kullanılabilir.
/// </summary>
public interface IRiskAnalizcisi
{
    RiskSonucu Analiz(RiskOzellikleri ozellikler);
}

/// <param name="Puan">0 (olağan) ile 100 (çok şüpheli) arası risk puanı.</param>
/// <param name="Nedenler">Şüpheli işlemde puanı en çok yükselten özelliklerin Türkçe açıklaması (en etkili önce).</param>
public record RiskSonucu(int Puan, IReadOnlyList<string> Nedenler);

/// <summary>
/// Eğitimin özeti. Yakalama ve Kesinlik, modelin eğitimde görmediği müşterilerin işlemleriyle ölçülür.
/// </summary>
/// <param name="Yakalama">Gerçekten şüpheli işlemlerin ne kadarı yakalandı (0-1).</param>
/// <param name="Kesinlik">"Şüpheli" denilenlerin ne kadarı gerçekten şüpheliydi (0-1).</param>
public record EgitimSonucu(int IslemSayisi, int SupheliSayisi, double Yakalama, double Kesinlik);
