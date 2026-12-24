using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.UI.Formlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Kasa ekranı: personel güne kasasını açarak başlar, akşam parayı sayıp kapatır. Program olması gereken tutarla
/// sayılanı karşılaştırır. Yönetici herkesin kasasını görür ve açık unutulanı kapatabilir.
/// </summary>
public partial class KasaControl : XtraUserControl, IYenilenebilir
{
    private readonly KasaServisi _servis;
    private readonly IIsGunu _isGunu;
    private readonly Personel _personel;

    public KasaControl(KasaServisi servis, IIsGunu isGunu, Personel personel)
    {
        InitializeComponent();
        _servis = servis;
        _isGunu = isGunu;
        _personel = personel;
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            var kasam = _servis.AcikKasa(_personel.Id);
            string Tutar(ParaBirimi b) => kasam is null ? "–" : $"{kasam.Bakiyeler.Single(x => x.ParaBirimi == b).Beklenen:n2}";
            string aciklama = kasam is null ? "Kasa kapalı" : "Kasada olması gereken";
            serit.Doldur(
                new SeritBolumu("Kasam", kasam is null ? "Kapalı" : "Açık",
                    kasam is null ? "Nakit işlem için kasa açın" : $"{kasam.AcilisZamani:dd.MM.yyyy HH:mm} açıldı", Simgeler.Kasa, kasam is null),
                new SeritBolumu("TRY", Tutar(ParaBirimi.TRY), aciklama, Simgeler.Cuzdan),
                new SeritBolumu("USD", Tutar(ParaBirimi.USD), aciklama, Simgeler.Cuzdan),
                new SeritBolumu("EUR", Tutar(ParaBirimi.EUR), aciklama, Simgeler.Cuzdan));
            gridKasalar.DataSource = _servis.Listele(_personel);
            btnAc.Enabled = kasam is null && _isGunu.GeridekiGun == 0;
            btnKapat.Enabled = kasam is not null;
            SecimDegisti();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Kasa bilgileri yüklenemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private KasaSatiri? Secili => gvKasalar.GetFocusedRow() as KasaSatiri;

    /// <summary>Yönetici, listede seçtiği başka bir personelin açık kasasını kapatabilir.</summary>
    private void SecimDegisti() =>
        btnBaskasininki.Enabled = _personel.AdminMi && Secili is { Acik: true } s && s.OturumId != _servis.AcikKasa(_personel.Id)?.Id;

    private void gvKasalar_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) => SecimDegisti();

    private void btnAc_Click(object? sender, EventArgs e)
    {
        using var form = new KasaFormu(_servis, _personel, null);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnKapat_Click(object? sender, EventArgs e) => Kapat(_servis.AcikKasa(_personel.Id));

    private void btnBaskasininki_Click(object? sender, EventArgs e) =>
        Kapat(_servis.AcikKasalar().FirstOrDefault(k => k.Id == Secili?.OturumId));

    private void Kapat(KasaOturumu? kasa)
    {
        if (kasa is null)
            return;
        using var form = new KasaFormu(_servis, _personel, kasa);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    /// <summary>Sıfırdan farklı fark kırmızı yazılır.</summary>
    private void gvKasalar_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName is nameof(KasaSatiri.Fark) or nameof(KasaSatiri.Durum) &&
            sender is GridView gv && gv.GetRow(e.RowHandle) is KasaSatiri { Fark: not null and not 0m })
            e.Appearance.ForeColor = Tema.Renkler.Negatif;
    }
}
