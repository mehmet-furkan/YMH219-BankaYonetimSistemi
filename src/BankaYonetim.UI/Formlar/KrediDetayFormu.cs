using BankaYonetim.Entities;
using BankaYonetim.Entities.Dogrulama;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Formlar;

/// <summary>Kredinin ödeme planı ve puan ayrıntısı. Karar bekleyen başvuruda taslak plan gösterilir.</summary>
public partial class KrediDetayFormu : XtraForm
{
    public KrediDetayFormu(Kredi k)
    {
        InitializeComponent();
        Text = $"{k.KrediNo} - {k.Musteri?.GorunenAd}";
        bool taslak = k.Taksitler.Count == 0;
        var bugun = Takvim.Bugun;
        var plan = taslak ? KrediHesaplayici.OdemePlani(k.Tutar, k.VadeAy, k.AylikFaiz, bugun) : k.Taksitler;

        serit.Doldur(
            new SeritBolumu("Kredi tutarı", $"{k.Tutar:c0}", $"{k.VadeAy} ay, aylık %{k.AylikFaiz * 100:n2}", Simgeler.Kredi),
            new SeritBolumu("Kalan anapara", $"{(taslak ? k.Tutar : k.KalanAnapara):c0}", $"Toplam geri ödeme {plan.Sum(t => t.Tutar):c0}", Simgeler.Cuzdan),
            new SeritBolumu("Ödenen taksit", $"{plan.Count(t => t.Odendi)}/{k.VadeAy}", $"Aylık {plan[0].Tutar:c2}", Simgeler.Takvim),
            new SeritBolumu("Kredi puanı", $"{k.Puan}", KrediPuanKarti.Oneri(k.Puan), Simgeler.Onay, k.Puan < 50));
        lblPuan.Text = $"Bağlı hesap: {IbanYardimcisi.Bicimle(k.Hesap!.Iban)}\n" + string.Join("   •   ", k.PuanAyrintisi.Split('\n')) +
            (k.Durum == KrediDurumu.Reddedildi ? $"\nReddedildi: {k.KararNotu}" : taslak ? "\nKredi henüz onaylanmadı; aşağıdaki plan taslaktır." : "");

        gridPlan.DataSource = plan.Select(t => new PlanSatiri(t.Sira, t.VadeTarihi, t.Anapara, t.Faiz, t.Kkdf, t.Bsmv, t.Tutar,
            taslak ? 0m : t.GecikmeBedeli(bugun, k.AylikFaiz), t.KalanAnapara, t.OdemeTarihi,
            t.Odendi ? "Ödendi" : !taslak && t.GecikenGun(bugun) > 0 ? $"{t.GecikenGun(bugun)} gün gecikti" : "Bekliyor")).ToList();
        Gorunum.TablolariDuzenle(this);
        gvPlan.RowHeight = 28;
    }

    private void gvPlan_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(PlanSatiri.Durum) || sender is not GridView gv || gv.GetRow(e.RowHandle) is not PlanSatiri s)
            return;
        e.Appearance.ForeColor = s.OdemeTarihi is not null ? Tema.Renkler.Pozitif
            : s.Durum == "Bekliyor" ? Tema.Renkler.IkincilMetin : Tema.Renkler.Negatif;
    }

    private sealed record PlanSatiri(int Sira, DateTime Vade, decimal Anapara, decimal Faiz, decimal Kkdf, decimal Bsmv, decimal Taksit,
        decimal Gecikme, decimal KalanAnapara, DateTime? OdemeTarihi, string Durum);
}
