using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Personel ekranı (yalnızca yönetici): ekleme, düzenleme, pasife alma. Personel silinmez;
/// yaptığı işlemlerin kimin yaptığı bilgisi kaybolmasın diye pasife alınır.
/// </summary>
public partial class PersonelControl : XtraUserControl, IYenilenebilir
{
    private readonly IPersonelServisi _servis;
    private readonly ISubeServisi _subeler;

    public PersonelControl(IPersonelServisi servis, ISubeServisi subeler)
    {
        InitializeComponent();
        _servis = servis;
        _subeler = subeler;
        Yenile();
    }

    private PersonelSatiri? Secili => gvPersonel.GetFocusedRow() as PersonelSatiri;

    public void Yenile()
    {
        grid.DataSource = _servis.Listele(chkPasifler.Checked);
        DugmeleriAyarla();
    }

    private void chkPasifler_CheckedChanged(object? sender, EventArgs e) => Yenile();
    private void gvPersonel_FocusedRowChanged(object? sender, FocusedRowChangedEventArgs e) => DugmeleriAyarla();

    private void DugmeleriAyarla()
    {
        btnDuzenle.Enabled = btnAktiflik.Enabled = Secili is not null;
        btnAktiflik.Text = Secili is { Aktif: false } ? "Aktife al" : "Pasife al";
    }

    private void btnYeni_Click(object? sender, EventArgs e) => FormuAc(null);

    private void btnDuzenle_Click(object? sender, EventArgs e)
    {
        if (Secili is { } s)
            FormuAc(_servis.Getir(s.Id));
    }

    private void FormuAc(Personel? personel)
    {
        using var form = new PersonelFormu(_servis, _subeler, personel);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnAktiflik_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } s)
            return;
        if (s.Aktif && XtraMessageBox.Show(this, $"{s.AdSoyad} pasife alınsın mı? Pasif personel giriş yapamaz.",
                "Pasife al", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            _servis.AktiflikDegistir(s.Id, !s.Aktif);
            Yenile();
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    /// <summary>Pasif personel gri görünür.</summary>
    private void gvPersonel_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (gvPersonel.GetRow(e.RowHandle) is PersonelSatiri { Aktif: false })
            e.Appearance.ForeColor = Tema.Renkler.SonukMetin;
    }
}
