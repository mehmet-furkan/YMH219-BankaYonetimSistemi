using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ortak;

/// <summary>Tabloların ve düğmelerin bütün ekranlarda aynı görünmesini sağlayan ayarlar.</summary>
public static class Gorunum
{
    /// <summary>Ekrandaki bütün tablolara ferah satır, yalnızca yatay çizgi görünümü verir.</summary>
    public static void TablolariDuzenle(Control ekran)
    {
        foreach (Control alt in ekran.Controls)
        {
            if (alt is GridControl { MainView: GridView tablo })
                TabloyuDuzenle(tablo);
            else
                TablolariDuzenle(alt);
        }
    }

    private static void TabloyuDuzenle(GridView tablo)
    {
        tablo.RowHeight = 38;
        tablo.ColumnPanelRowHeight = 38;
        tablo.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        tablo.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
        tablo.Appearance.HeaderPanel.Font = Cizim.Kucuk;
        tablo.Appearance.HeaderPanel.Options.UseFont = true;

        // Sayı sütunlarının başlığı da sayılar gibi sağa yaslanır.
        foreach (GridColumn sutun in tablo.Columns)
            if (sutun.DisplayFormat.FormatType == FormatType.Numeric || sutun.DisplayFormat.FormatString.StartsWith('n'))
                sutun.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
    }

    /// <summary>Ekranın asıl işini yapan düğme (Kaydet, Giriş yap gibi) mavi olur.</summary>
    public static void Birincil(SimpleButton dugme)
    {
        dugme.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        // Düğme kapalıyken mavi kalmasın; yoksa üstündeki soluk yazı okunmaz.
        dugme.EnabledChanged += (_, _) => dugme.Appearance.Options.UseBackColor = dugme.Enabled;
        dugme.Appearance.Options.UseBackColor = dugme.Enabled;
    }
}
