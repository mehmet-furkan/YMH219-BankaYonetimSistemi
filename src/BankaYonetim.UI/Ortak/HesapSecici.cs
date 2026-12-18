using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace BankaYonetim.UI.Ortak;

/// <summary>
/// Para işlemleri ve havale ekranlarındaki "hesap seç" kutusunun ortak ayarları.
/// Kutu yazdıkça süzülür: IBAN'ın bir parçası, müşteri no ya da müşteri adı yazılabilir.
/// </summary>
public static class HesapSecici
{
    public static void Ayarla(LookUpEdit kutu)
    {
        kutu.Properties.DisplayMember = nameof(HesapListesiSatiri.Iban);
        kutu.Properties.ValueMember = nameof(HesapListesiSatiri.Id);
        kutu.Properties.NullText = "Hesap seçin (IBAN, müşteri no ya da ad yazarak arayabilirsiniz)";
        kutu.Properties.SearchMode = SearchMode.AutoFilter;
        kutu.Properties.TextEditStyle = TextEditStyles.Standard;
        kutu.Properties.PopupFilterMode = DevExpress.XtraEditors.PopupFilterMode.Contains;
        kutu.Properties.PopupWidth = 720;
        kutu.Properties.DropDownRows = 12;
        kutu.Properties.Columns.AddRange(new LookUpColumnInfo[]
        {
            new(nameof(HesapListesiSatiri.Iban), "IBAN", 230),
            new(nameof(HesapListesiSatiri.MusteriNo), "Müşteri No", 80),
            new(nameof(HesapListesiSatiri.MusteriAdi), "Müşteri", 170),
            new(nameof(HesapListesiSatiri.Tur), "Tür", 60),
            new(nameof(HesapListesiSatiri.ParaBirimi), "Birim", 45),
            new(nameof(HesapListesiSatiri.Bakiye), "Bakiye", 100)
                { FormatType = DevExpress.Utils.FormatType.Numeric, FormatString = "n2" },
        });
    }

    /// <summary>Hesapları yükler (kapalılar yalnızca istenirse); seçili hesap hâlâ listedeyse seçili kalır.</summary>
    public static void Doldur(LookUpEdit kutu, IHesapServisi hesaplar, bool kapalilarDahil = false)
    {
        object? secili = kutu.EditValue;
        kutu.Properties.DataSource = hesaplar.Listele(null, kapalilariDeGetir: kapalilarDahil);
        kutu.EditValue = secili;
    }

    public static HesapListesiSatiri? Secili(LookUpEdit kutu) =>
        kutu.GetSelectedDataRow() as HesapListesiSatiri;
}

/// <summary>Sekmesine dönülünce verisini tazeleyen ekranlar (başka sekmede açılan hesap hemen görünsün diye).</summary>
public interface IYenilenebilir
{
    void Yenile();
}
