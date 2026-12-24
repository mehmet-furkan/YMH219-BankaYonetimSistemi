using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ortak;

/// <summary>Boş tablonun ortasına, neden boş olduğunu anlatan bir cümle yazar.</summary>
public static class BosTablo
{
    public static void Yaz(GridView tablo, string metin) => tablo.CustomDrawEmptyForeground += (_, e) =>
    {
        if (tablo.RowCount > 0)
            return;
        using var firca = new SolidBrush(Tema.Renkler.IkincilMetin);
        using var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Cache.DrawString(metin, Cizim.Normal, firca, e.Bounds, bicim);
        e.Handled = true;
    };
}
