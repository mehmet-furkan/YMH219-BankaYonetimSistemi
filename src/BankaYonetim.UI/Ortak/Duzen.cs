#nullable enable
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>Elle yazılan Designer dosyalarında tekrar eden yerleşim işleri.</summary>
public static class Duzen
{
    /// <summary>Gruba bir "etiket + kutu" satırı ekler (satır yüksekliği 36 piksel).</summary>
    public static void Satir(GroupControl grup, string etiket, Control kutu, int sira, int genislik = 320)
    {
        int y = 38 + sira * 36;
        grup.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 4) });
        kutu.Location = new Point(140, y);
        kutu.Size = new Size(genislik, 24);
        kutu.TabIndex = sira;
        grup.Controls.Add(kutu);
    }

    /// <summary>Para tutarı kutusu: kuruşlu, binlik ayraçlı ("50.000,00"), negatif girilemez.</summary>
    public static void Tutar(SpinEdit kutu)
    {
        kutu.Properties.IsFloatValue = true;
        kutu.Properties.MinValue = 0m;
        kutu.Properties.MaxValue = 10_000_000m;
        kutu.Properties.Increment = 100m;
        kutu.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        kutu.Properties.DisplayFormat.FormatString = "n2";
        kutu.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        kutu.Properties.EditFormat.FormatString = "n2";
    }

    /// <summary>Birden çok satıra yayılan, gri renkli bilgi etiketi.</summary>
    public static void BilgiEtiketi(LabelControl etiket, Point konum, Size boyut)
    {
        etiket.AutoSizeMode = LabelAutoSizeMode.None;
        etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        etiket.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
        etiket.Location = konum;
        etiket.Size = boyut;
    }
}
