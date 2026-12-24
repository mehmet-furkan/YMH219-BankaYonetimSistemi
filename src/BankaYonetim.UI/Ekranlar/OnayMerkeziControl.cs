using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Onay Merkezi: gişenin limiti aşan ya da şüpheli bulunan işlemleri. Yönetici onaylar ya da gerekçe yazarak
/// reddeder; gişe yalnızca kendi taleplerinin durumunu izler.
/// </summary>
public partial class OnayMerkeziControl : XtraUserControl, IYenilenebilir
{
    private readonly OnayServisi _servis;
    private readonly Personel _personel;
    private readonly Action _durumDegisti;

    /// <param name="durumDegisti">Karardan sonra çağrılır; ana pencere menüdeki sayıyı tazeler.</param>
    public OnayMerkeziControl(OnayServisi servis, Personel personel, Action durumDegisti)
    {
        InitializeComponent();
        _servis = servis;
        _personel = personel;
        _durumDegisti = durumDegisti;
        pnlAlt.Visible = personel.AdminMi; // kararı yalnızca yönetici verir
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            var satirlar = _servis.Listele(_personel, rgDurum.EditValue is TalepDurumu.Bekliyor ? TalepDurumu.Bekliyor : null);
            grid.DataSource = satirlar;
            lblOzet.Text = $"{satirlar.Count} talep";
            DugmeleriAyarla();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Onay talepleri yüklenemedi:\n" + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private TalepSatiri? Secili => gvTalepler.GetFocusedRow() as TalepSatiri;

    private void rgDurum_EditValueChanged(object? sender, EventArgs e) => Yenile();

    private void gvTalepler_FocusedRowChanged(object? sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) => DugmeleriAyarla();

    private void DugmeleriAyarla() =>
        btnOnayla.Enabled = btnReddet.Enabled = Secili is { Durum: TalepDurumu.Bekliyor };

    private void btnOnayla_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } t)
            return;
        string alici = t.KarsiIban.Length == 0 ? "" : $"\nAlıcı: {t.KarsiIban}";
        string risk = t.RiskNedeni.Length == 0 ? "" : $"\nRisk puanı {t.RiskPuani}/100: {t.RiskNedeni}";
        var cevap = XtraMessageBox.Show(this,
            $"{t.Tur}: {t.Tutar:n2} {t.ParaBirimi}\n{t.Musteri}\n{t.Iban}{alici}\n\n" +
            $"İsteyen: {t.Isteyen}\nOnay nedeni: {t.Neden}{risk}\n\nOnaylarsanız işlem hemen yapılır. Onaylıyor musunuz?",
            $"{t.Id} numaralı talep", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (cevap != DialogResult.Yes)
            return;

        KararVer(() =>
        {
            if (_servis.Onayla(t.Id, _personel) == TalepDurumu.Onaylandi)
                XtraMessageBox.Show(this, "Talep onaylandı, işlem yapıldı.", "Onaylandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                XtraMessageBox.Show(this, "Koşullar talep beklerken değiştiği için işlem yapılamadı; hiçbir bakiye değişmedi.\n\n" +
                    "Neden: " + _servis.Listele(_personel).First(x => x.Id == t.Id).KararNotu,
                    "Talep geçersiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        });
    }

    private void btnReddet_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } t)
            return;
        // Vazgeçilirse null döner; boş gerekçeyi iş katmanı geri çevirir.
        if (XtraInputBox.Show(this, "Ret gerekçesi (gişe personeli görecek):", $"{t.Id} numaralı talebi reddet", "") is not { } gerekce)
            return;
        KararVer(() => _servis.Reddet(t.Id, _personel, gerekce));
    }

    private void KararVer(Action karar)
    {
        try
        {
            karar();
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(this, hata.Message, "Karar kaydedilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        Yenile();
        _durumDegisti();
    }

    /// <summary>Durum sütunu renklidir: onaylanan yeşil, bekleyen mavi, diğerleri kırmızı.</summary>
    private void gvTalepler_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(TalepSatiri.DurumAdi) ||
            sender is not GridView gv || gv.GetRow(e.RowHandle) is not TalepSatiri satir)
            return;
        e.Appearance.ForeColor = satir.Durum switch
        {
            TalepDurumu.Bekliyor => Tema.Renkler.Vurgu,
            TalepDurumu.Onaylandi => Tema.Renkler.Pozitif,
            _ => Tema.Renkler.Negatif
        };
    }
}
