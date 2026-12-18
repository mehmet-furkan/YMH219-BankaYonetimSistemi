using BankaYonetim.Business.Gorunumler;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ortak;

/// <summary>İşlem tablolarında şüpheli satırların zeminini kırmızıya boyar (Panel ve İşlem Geçmişi).</summary>
public static class SupheliSatir
{
    private static readonly Color Zemin = Color.FromArgb(255, 222, 222);
    private static readonly Color Yazi = Color.FromArgb(70, 0, 0); // koyu temada da okunsun

    public static void Boya(object? sender, RowStyleEventArgs e)
    {
        if (sender is not GridView gv || gv.GetRow(e.RowHandle) is not IslemSatiri { Supheli: true })
            return;
        e.Appearance.BackColor = Zemin;
        e.Appearance.ForeColor = Yazi;
        e.HighPriority = true;
    }
}
