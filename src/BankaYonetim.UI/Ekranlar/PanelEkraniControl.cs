using BankaYonetim.Business.Gorunumler;
using BankaYonetim.Business.Servisler;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace BankaYonetim.UI.Ekranlar;

/// <summary>
/// Panel (ana sayfa): üstte dört özet sayı, ortada son 30 günün TL giriş-çıkış alan grafiği ile
/// şubelere göre TL mevduat halkası (DevExpress ChartControl), altta son işlemler tablosu.
/// Sekmeye her dönüldüğünde veriler tazelenir.
/// </summary>
public partial class PanelEkraniControl : XtraUserControl, IYenilenebilir
{
    private const int SonIslemSayisi = 15;
    private const int EnFazlaDilim = 4;
    private const int EnAzHalka = 150;

    private readonly IPanelServisi _panel;
    private readonly IIslemServisi _islemler;
    private int _dilimSayisi;

    public PanelEkraniControl(IPanelServisi panel, IIslemServisi islemler)
    {
        InitializeComponent();
        pastaGrafik.SizeChanged += (_, _) => HalkaYazisiniAyarla();
        kartPasta.SizeChanged += (_, _) => HalkayiYerlestir();
        _panel = panel;
        _islemler = islemler;
        Tema.Degisti += GrafikleriBoya;
        Disposed += (_, _) => Tema.Degisti -= GrafikleriBoya;
        Yenile();
    }

    public void Yenile()
    {
        try
        {
            ozetSeridi.Doldur(_panel.Ozet());
            AkisGrafiginiDoldur(_panel.GunlukAkislar(30));
            HalkayiDoldur(_panel.SubeMevduatlari());
            gridSon.DataSource = _islemler.Listele(new IslemSuzgeci { EnFazlaSatir = SonIslemSayisi });
            GrafikleriBoya();
        }
        catch (Exception hata)
        {
            XtraMessageBox.Show(this, "Panel verileri yüklenemedi:\n" + hata.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AkisGrafiginiDoldur(IReadOnlyList<GunlukAkis> akislar)
    {
        foreach (Series seri in akisGrafik.Series)
            seri.DataSource = akislar;
        kartAkis.AciklamaYaz(altAlta: false,
            (() => Tema.Renkler.Giris, "Giriş", $"{akislar.Sum(a => a.Giris):c0}"),
            (() => Tema.Renkler.Cikis, "Çıkış", $"{akislar.Sum(a => a.Cikis):c0}"));
    }

    /// <summary>Halkanın ortasındaki toplam, küçük ekranda sığmadığı için gizlenir.</summary>
    private void HalkaYazisiniAyarla()
    {
        if (pastaGrafik.Series[0].View is DoughnutSeriesView halka)
            halka.TotalLabel.Visible = Math.Min(pastaGrafik.Width, pastaGrafik.Height) >= EnAzHalka;
    }

    /// <summary>
    /// Açıklama normalde halkanın altındadır. Kart kısa kalınca (küçük ekran) halka küçülmesin diye sağına geçer.
    /// </summary>
    private void HalkayiYerlestir()
    {
        const int ust = 50, alt = 14;
        int altta = 28 + _dilimSayisi * 28;
        int halka = kartPasta.Height - ust - alt;
        bool yanda = kartPasta.Height - ust - altta < EnAzHalka && kartPasta.Width >= halka + 230;
        kartPasta.Padding = yanda
            ? new Padding(16, ust, kartPasta.Width - 16 - halka, alt)
            : new Padding(16, ust, 16, altta);
        kartPasta.AciklamaSolunuAyarla(yanda ? 16 + halka + 16 : 0);
    }

    /// <summary>Şube sayısı dörtten fazlaysa küçük şubeler "Diğer şubeler" diliminde toplanır.</summary>

    private void HalkayiDoldur(IReadOnlyList<SubeMevduati> subeler)
    {
        var dilimler = subeler.Count <= EnFazlaDilim
            ? subeler.ToList()
            : [.. subeler.Take(EnFazlaDilim - 1),
               new SubeMevduati("Diğer şubeler", subeler.Skip(EnFazlaDilim - 1).Sum(s => s.TlMevduat))];
        pastaGrafik.Series[0].DataSource = dilimler;
        _dilimSayisi = dilimler.Count;
        HalkayiYerlestir();
        kartPasta.AciklamaYaz(altAlta: true, dilimler
            .Select((d, i) => ((Func<Color>)(() => DilimRengi(i)), d.Sube, $"{d.TlMevduat:c0}")).ToArray());
    }

    private static Color DilimRengi(int sira) => sira switch
    {
        0 => Tema.Renkler.Giris,
        1 => Tema.Renkler.Cikis,
        2 => Tema.Renkler.Ucuncu,
        _ => Tema.Renkler.SonukMetin
    };

    private void pastaGrafik_CustomDrawSeriesPoint(object? sender, CustomDrawSeriesPointEventArgs e)
    {
        int sira = e.Series.Points.IndexOf(e.SeriesPoint);
        if (sira >= 0)
            e.SeriesDrawOptions.Color = DilimRengi(sira);
    }

    /// <summary>Grafikleri o anki temanın renklerine boyar. XYDiagram, seriler veriye bağlandıktan sonra oluşur.</summary>
    private void GrafikleriBoya()
    {
        var r = Tema.Renkler;
        akisGrafik.BackColor = pastaGrafik.BackColor = r.Yuzey;
        AlaniBoya(akisGrafik.Series[0], r.Giris);
        AlaniBoya(akisGrafik.Series[1], r.Cikis);
        if (pastaGrafik.Series[0].View is DoughnutSeriesView halka)
            halka.TotalLabel.TextColor = r.Metin;
        HalkaYazisiniAyarla();

        if (akisGrafik.Diagram is not XYDiagram xy)
            return;
        xy.DefaultPane.BackColor = r.Yuzey;
        xy.DefaultPane.BorderVisible = false;
        xy.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        xy.AxisX.Label.TextPattern = "{A:d MMM}";
        xy.AxisY.Label.TextPattern = "{V:#,##0}";
        xy.AxisX.WholeRange.SideMarginsValue = 0;
        xy.AxisX.GridLines.Visible = false;
        xy.AxisY.GridLines.Color = r.Kenarlik;
        xy.AxisY.GridLines.LineStyle.DashStyle = DashStyle.Dash;
        xy.AxisY.Interlaced = false;
        foreach (Axis eksen in new Axis[] { xy.AxisX, xy.AxisY })
        {
            eksen.Color = r.Kenarlik;
            eksen.Tickmarks.Visible = eksen.Tickmarks.MinorVisible = false;
            eksen.Label.TextColor = r.IkincilMetin;
            eksen.Label.Font = Cizim.Normal;
        }
    }

    private static void AlaniBoya(Series seri, Color renk)
    {
        if (seri.View is not AreaSeriesView alan)
            return;
        alan.Color = renk;
        alan.Transparency = 225; // 0 opak, 255 tamamen saydam: dolgu hafif, çizgi belirgin
        alan.FillStyle.FillMode = FillMode.Solid;
        alan.Border.Visibility = DevExpress.Utils.DefaultBoolean.True;
        alan.Border.Color = renk;
        alan.Border.Thickness = 3;
        alan.MarkerVisibility = DevExpress.Utils.DefaultBoolean.False;
    }

    /// <summary>Tutar sütunu girişte yeşil, çıkışta kırmızı.</summary>
    private void gvSon_RowCellStyle(object? sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName == nameof(IslemSatiri.IsaretliTutar) &&
            sender is GridView gv && gv.GetRow(e.RowHandle) is IslemSatiri satir)
            e.Appearance.ForeColor = satir.Giris ? Tema.Renkler.Pozitif : Tema.Renkler.Negatif;
    }
}
