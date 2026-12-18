using BankaYonetim.Business.Servisler;
using BankaYonetim.Entities.Hatalar;
using BankaYonetim.UI.Ortak;
using BankaYonetim.UI.Raporlar;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Hesap Dökümü ekranı: hesap ve tarih aralığı seçilir, rapor sayfa sayfa önizlenir,
/// PDF ya da Excel olarak kaydedilir. Kapalı hesapların dökümü de alınabilir.
/// </summary>
public partial class HesapDokumuControl : XtraUserControl, IYenilenebilir
{
    private readonly IHesapServisi _hesaplar;
    private readonly IDokumServisi _dokum;
    private HesapDokumuRaporu? _rapor;

    public HesapDokumuControl(IHesapServisi hesaplar, IDokumServisi dokum)
    {
        InitializeComponent();
        _hesaplar = hesaplar;
        _dokum = dokum;
        HesapSecici.Ayarla(lueHesap);
        deBitis.DateTime = DateTime.Today;
        deBaslangic.DateTime = DateTime.Today.AddMonths(-1);
        Yenile();
    }

    /// <summary>Sekmeye dönülünce hesap listesi ve açık döküm tazelenir (arada yeni işlem yapılmış olabilir).</summary>
    public void Yenile()
    {
        HesapSecici.Doldur(lueHesap, _hesaplar, kapalilarDahil: true);
        RaporuHazirla();
    }

    private void Secim_Degisti(object? sender, EventArgs e) => RaporuHazirla();

    private void RaporuHazirla()
    {
        // Ekran kurulurken ya da hesap seçilmeden rapor hazırlanmaz.
        if (_dokum is null)
            return;
        var hesap = HesapSecici.Secili(lueHesap);
        string? uyari = hesap is null ? "Dökümü alınacak hesabı seçin." : null;
        HesapDokumuRaporu? yeni = null;
        if (hesap is not null)
        {
            try
            {
                var dokum = _dokum.Olustur(hesap.Id, deBaslangic.DateTime, deBitis.DateTime);
                yeni = new HesapDokumuRaporu(dokum);
                yeni.CreateDocument();
                uyari = $"{hesap.MusteriAdi}   •   {dokum.Satirlar.Count} işlem, dönem sonu bakiye {dokum.DonemSonuBakiye:n2} {dokum.ParaBirimi}";
            }
            catch (BankaException hata)
            {
                uyari = hata.Message; // ör. başlangıç tarihi bitişten sonra
            }
        }

        onizleme.DocumentSource = yeni;
        _rapor?.Dispose();
        _rapor = yeni;
        lblBilgi.Text = uyari;
        btnPdf.Enabled = btnExcel.Enabled = yeni is not null;
    }

    private void btnPdf_Click(object? sender, EventArgs e) =>
        DosyaAktarim.Kaydet(this, DosyaAktarim.PdfSuzgeci, DosyaAdi(), dosya => _rapor!.ExportToPdf(dosya));

    private void btnExcel_Click(object? sender, EventArgs e) =>
        DosyaAktarim.Kaydet(this, DosyaAktarim.ExcelSuzgeci, DosyaAdi(), dosya => _rapor!.ExportToXlsx(dosya));

    private string DosyaAdi() =>
        $"Hesap dökümü {HesapSecici.Secili(lueHesap)?.MusteriNo} {deBaslangic.DateTime:yyyy-MM-dd} {deBitis.DateTime:yyyy-MM-dd}";
}
