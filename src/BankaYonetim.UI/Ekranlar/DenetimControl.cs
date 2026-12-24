using BankaYonetim.Business.Servisler;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Denetim Kaydı ekranı (yalnızca yönetici): kim, ne zaman, ne yaptı. Salt okunurdur; kayıtlar
/// değiştirilemez ve silinemez. Sütun başlığına sürüklenerek kullanıcıya ya da olaya göre gruplanabilir.
/// </summary>
public partial class DenetimControl : XtraUserControl, IYenilenebilir
{
    private readonly DenetimServisi _denetim;
    private readonly bool _hazir;

    public DenetimControl(DenetimServisi denetim)
    {
        InitializeComponent();
        _denetim = denetim;
        deBitis.DateTime = Takvim.Bugun;
        deBaslangic.DateTime = Takvim.Bugun.AddDays(-7);
        _hazir = true;
        Yenile();
    }

    private void Suzgec_Degisti(object? sender, EventArgs e) => Yenile();

    public void Yenile()
    {
        if (!_hazir)
            return;
        try
        {
            var satirlar = _denetim.Listele(deBaslangic.DateTime, deBitis.DateTime);
            grid.DataSource = satirlar;
            lblOzet.Text = $"{satirlar.Count} kayıt";
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Denetim kaydı yüklenemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
