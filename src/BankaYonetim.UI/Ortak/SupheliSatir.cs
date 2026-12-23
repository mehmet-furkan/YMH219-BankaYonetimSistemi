using BankaYonetim.Business.Gorunumler;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ortak;

/// <summary>İşlem tablolarında şüpheli satırların zeminini kırmızıya boyar (Panel ve İşlem Geçmişi).</summary>
public static class SupheliSatir
{
    public static void Boya(object? sender, RowStyleEventArgs e)
    {
        if (sender is not GridView gv || gv.GetRow(e.RowHandle) is not IslemSatiri { Supheli: true })
            return;
        e.Appearance.BackColor = Tema.Renkler.UyariZemin;
        e.Appearance.ForeColor = Tema.Renkler.Metin;
        e.HighPriority = true;
    }
}
