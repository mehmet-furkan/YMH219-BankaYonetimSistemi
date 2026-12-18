using DevExpress.Utils.Menu;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ortak;

/// <summary>Tabloların sağ tık menüsündeki "Excel'e aktar" seçeneği.</summary>
public static class ExcelMenusu
{
    /// <summary>Ekrandaki bütün tabloların sağ tık menüsüne "Excel'e aktar" ekler.</summary>
    public static void Ekle(Control ekran, string ekranAdi)
    {
        foreach (Control alt in ekran.Controls)
        {
            if (alt is GridControl { MainView: GridView tablo })
                tablo.PopupMenuShowing += (_, e) => MenuyeEkle(tablo, e, ekranAdi);
            else
                Ekle(alt, ekranAdi);
        }
    }

    private static void MenuyeEkle(GridView tablo, PopupMenuShowingEventArgs e, string ekranAdi)
    {
        if (e.MenuType != GridMenuType.Row || e.Menu is null)
            return;
        e.Menu.Items.Add(new DXMenuItem("Excel'e aktar", (_, _) =>
            DosyaAktarim.Kaydet(tablo.GridControl, DosyaAktarim.ExcelSuzgeci, $"{ekranAdi} {DateTime.Now:yyyy-MM-dd}", dosya => tablo.ExportToXlsx(dosya))));
    }
}
