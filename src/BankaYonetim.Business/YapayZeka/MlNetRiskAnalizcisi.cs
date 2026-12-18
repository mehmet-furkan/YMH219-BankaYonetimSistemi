using System.Globalization;
using BankaYonetim.Entities;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.FastTree;

namespace BankaYonetim.Business.YapayZeka;

/// <summary>
/// ML.NET ile çalışan risk analizcisi. FastTree algoritması çok sayıda küçük karar ağacı kurar
/// ("saat 5'ten küçük mü?", "bakiyenin yarısından fazlası mı?") ve sonuçlarını birleştirip
/// işlemin şüpheli olma olasılığını verir. Olasılık x 100 = risk puanı. İnternet gerektirmez.
/// </summary>
public sealed class MlNetRiskAnalizcisi : IRiskAnalizcisi
{
    private const int Tohum = 2026;
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private static readonly string[] OzellikAdlari =
    [
        nameof(RiskOzellikleri.Tutar), nameof(RiskOzellikleri.OrtalamaOrani), nameof(RiskOzellikleri.BakiyeOrani),
        nameof(RiskOzellikleri.Saat), nameof(RiskOzellikleri.HaftaSonu), nameof(RiskOzellikleri.Son1SaatCikis),
        nameof(RiskOzellikleri.Son24SaatCikis), nameof(RiskOzellikleri.IlkKezAlici), nameof(RiskOzellikleri.HesapYasi),
        nameof(RiskOzellikleri.CikisMi), nameof(RiskOzellikleri.GidenHavaleMi)
    ];

    private readonly MLContext _ml;
    private readonly ITransformer _model;
    private readonly DataViewSchema _sema;
    private readonly PredictionEngine<RiskOzellikleri, Tahmin> _tahminci;

    private MlNetRiskAnalizcisi(MLContext ml, ITransformer model, DataViewSchema sema)
    {
        _ml = ml;
        _model = model;
        _sema = sema;
        _tahminci = ml.Model.CreatePredictionEngine<RiskOzellikleri, Tahmin>(model);
    }

    /// <summary>Modelin çıktısı: ham skor (sınırsız) ve 0-1 arası olasılık.</summary>
    private sealed class Tahmin
    {
        public float Score { get; set; }
        public float Probability { get; set; }
    }

    private sealed class SinamaSatiri
    {
        public bool Supheli { get; set; }
        public float Probability { get; set; }
    }

    // ---------------------------------------------------------------- eğitim, kaydetme, yükleme

    public static (MlNetRiskAnalizcisi Analizci, EgitimSonucu Sonuc) Egit(IReadOnlyCollection<EgitimOrnegi> ornekler)
    {
        int supheli = ornekler.Count(o => o.Supheli);
        if (supheli == 0 || supheli == ornekler.Count)
            throw new InvalidOperationException("Model eğitimi için hem olağan hem şüpheli örnek gerekir.");

        var ml = new MLContext(Tohum);
        var veri = ml.Data.LoadFromEnumerable(ornekler);
        var egitici = ml.Transforms.Concatenate("Features", OzellikAdlari)
            .Append(ml.BinaryClassification.Trainers.FastTree(new FastTreeBinaryTrainer.Options
            {
                LabelColumnName = nameof(EgitimOrnegi.Supheli),
                NumberOfTrees = 60,
                NumberOfLeaves = 8,
                MinimumExampleCountPerLeaf = 5
            }));

        var (yakalama, kesinlik) = Sina(ml, veri, egitici);
        var model = egitici.Fit(veri); // son model bütün veriyle eğitilir
        return (new MlNetRiskAnalizcisi(ml, model, veri.Schema),
            new EgitimSonucu(ornekler.Count, supheli, yakalama, kesinlik));
    }

    /// <summary>
    /// 5 parçalı çapraz doğrulama: müşteriler 5 gruba ayrılır; her seferinde 4 grupla eğitilip
    /// görülmemiş 5. grupla sınanır. Böylece başarı, ezberlenmiş veriyle değil yeni veriyle ölçülür.
    /// </summary>
    private static (double Yakalama, double Kesinlik) Sina(MLContext ml, IDataView veri, IEstimator<ITransformer> egitici)
    {
        int dogruAlarm = 0, yanlisAlarm = 0, kacan = 0;
        foreach (var parca in ml.Data.CrossValidationSplit(veri, numberOfFolds: 5,
                     samplingKeyColumnName: nameof(EgitimOrnegi.MusteriId)))
        {
            var tahminler = egitici.Fit(parca.TrainSet).Transform(parca.TestSet);
            foreach (var t in ml.Data.CreateEnumerable<SinamaSatiri>(tahminler, reuseRowObject: true))
            {
                bool alarm = PuanaCevir(t.Probability) >= Islem.SupheliEsigi;
                if (alarm && t.Supheli) dogruAlarm++;
                else if (alarm) yanlisAlarm++;
                else if (t.Supheli) kacan++;
            }
        }
        return (Oran(dogruAlarm, dogruAlarm + kacan), Oran(dogruAlarm, dogruAlarm + yanlisAlarm));

        static double Oran(int pay, int payda) => payda == 0 ? 0 : (double)pay / payda;
    }

    public void Kaydet(string dosyaYolu)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dosyaYolu))!);
        _ml.Model.Save(_model, _sema, dosyaYolu);
    }

    public static MlNetRiskAnalizcisi Yukle(string dosyaYolu)
    {
        var ml = new MLContext(Tohum);
        var model = ml.Model.Load(dosyaYolu, out var sema);
        return new MlNetRiskAnalizcisi(ml, model, sema);
    }

    // ---------------------------------------------------------------- puanlama ve açıklama

    public RiskSonucu Analiz(RiskOzellikleri ozellikler)
    {
        var tahmin = _tahminci.Predict(ozellikler);
        int puan = PuanaCevir(tahmin.Probability);
        return new RiskSonucu(puan, puan >= Islem.SupheliEsigi ? NedenleriBul(ozellikler, tahmin.Score) : []);
    }

    private static int PuanaCevir(float olasilik) => (int)Math.Round(Math.Clamp(olasilik, 0f, 1f) * 100);

    /// <summary>
    /// Puanın nedenini modele sorarak bulur: her özellik sırayla olağan bir değerle değiştirilir ve
    /// skor yeniden hesaplanır. Skor en çok hangisinde düşüyorsa puanı en çok yükselten odur.
    /// Değeri zaten olağan görünen özellikler (ör. öğlen yapılan işlemin saati) neden olarak yazılmaz.
    /// </summary>
    private List<string> NedenleriBul(RiskOzellikleri o, float skor)
    {
        (bool Dikkat, string Metin, RiskOzellikleri Olagan)[] adaylar =
        [
            (o.Tutar >= 10_000, $"Tutar yüksek: {o.Tutar.ToString("N0", Tr)}", o with { Tutar = 1_500 }),
            (o.OrtalamaOrani >= 2, $"Tutar müşteri ortalamasının {o.OrtalamaOrani.ToString("0.#", Tr)} katı", o with { OrtalamaOrani = 1 }),
            (o.BakiyeOrani >= 0.3f, $"Bakiyenin %{o.BakiyeOrani * 100:0} kadarı çıkıyor", o with { BakiyeOrani = 0.05f }),
            (o.Saat is < 8 or >= 19, $"Olağan dışı saat: {TimeSpan.FromMinutes(Math.Round(o.Saat * 60)):hh\\:mm}", o with { Saat = 13 }),
            (o.HaftaSonu == 1, "Hafta sonu yapıldı", o with { HaftaSonu = 0 }),
            (o.Son1SaatCikis >= 1, $"Aynı hesaptan son 1 saatte {o.Son1SaatCikis:0} çıkış daha var", o with { Son1SaatCikis = 0 }),
            (o.Son24SaatCikis > o.Son1SaatCikis, $"Aynı hesaptan son 24 saatte {o.Son24SaatCikis:0} çıkış daha var", o with { Son24SaatCikis = 0 }),
            (o.IlkKezAlici == 1, "Bu alıcıya ilk kez havale gönderiliyor", o with { IlkKezAlici = 0 }),
            (o.HesapYasi < 60, $"Hesap çok yeni: {o.HesapYasi:0} günlük", o with { HesapYasi = 600 })
        ];

        var nedenler = adaylar
            .Where(a => a.Dikkat)
            .Select(a => (a.Metin, Etki: skor - _tahminci.Predict(a.Olagan).Score))
            .Where(a => a.Etki > 0.25f) // çok küçük etkiler neden sayılmaz
            .OrderByDescending(a => a.Etki)
            .Take(3)
            .Select(a => a.Metin)
            .ToList();
        return nedenler.Count > 0 ? nedenler : ["Özelliklerin birlikte oluşturduğu örüntü olağan dışı"];
    }
}
