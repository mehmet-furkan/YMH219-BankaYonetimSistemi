using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>Henüz yazılmamış ekranlar için geçici içerik.</summary>
public class HazirlaniyorControl : XtraUserControl
{
    public HazirlaniyorControl(string ekranAdi)
    {
        var etiket = new LabelControl
        {
            Text = $"{ekranAdi} ekranı hazırlanıyor.",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        etiket.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        etiket.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        etiket.Appearance.Font = new Font("Segoe UI", 14F);
        etiket.Appearance.ForeColor = Color.Gray;
        Controls.Add(etiket);
    }
}
