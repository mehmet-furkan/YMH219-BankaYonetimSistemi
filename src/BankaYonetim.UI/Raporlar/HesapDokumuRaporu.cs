using System.Drawing;
using BankaYonetim.Business.Gorunumler;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace BankaYonetim.UI.Raporlar;

/// <summary>
/// Hesap dökümü (ekstre) raporu; DevExpress XtraReport sınıfından kalıtılır ve tasarımı kodla kurulur.
/// Rapor "bant"lardan oluşur: ReportHeader bir kez en başta, PageHeader her sayfanın üstünde,
/// Detail her işlem için bir kez, ReportFooter en sonda, BottomMargin her sayfanın altında basılır.
/// </summary>
public class HesapDokumuRaporu : XtraReport
{
    private const float Genislik = 727F; // A4 (827) - iki yanda 50'şer boşluk; birim 1/100 inç
    private static readonly Color Lacivert = Color.FromArgb(0, 84, 147);
    private static readonly Color AcikGri = Color.FromArgb(242, 245, 248);

    /// <summary>Sütunlar: başlık, veri alanı, biçim, genişlik, sağa yaslı mı.</summary>
    private static readonly (string Baslik, string Alan, string Bicim, float En, bool Sag)[] Sutunlar =
    [
        ("Tarih", nameof(DokumSatiri.Tarih), "{0:dd.MM.yyyy HH:mm}", 100, false),
        ("İşlem", nameof(DokumSatiri.Tur), "", 82, false),
        ("Açıklama", nameof(DokumSatiri.Aciklama), "", 290, false),
        ("Giriş", nameof(DokumSatiri.Giris), "{0:n2}", 80, true),
        ("Çıkış", nameof(DokumSatiri.Cikis), "{0:n2}", 80, true),
        ("Bakiye", nameof(DokumSatiri.Bakiye), "{0:n2}", 95, true)
    ];

    public HesapDokumuRaporu(HesapDokumu dokum)
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(50, 50, 50, 50);
        Font = new DXFont("Segoe UI", 8.5F);
        DisplayName = $"Hesap dökümü {dokum.Iban}";

        Bands.Add(new TopMarginBand { HeightF = 50 });
        Bands.Add(Baslik(dokum));
        Bands.Add(SutunBasliklari());
        Bands.Add(IslemSatiri());
        Bands.Add(Toplamlar(dokum));
        Bands.Add(SayfaAlti());

        DataSource = dokum.Satirlar;
        ReportPrintOptions.DetailCountOnEmptyDataSource = 0; // işlem yoksa boş satır basılmasın
    }

    private static ReportHeaderBand Baslik(HesapDokumu d)
    {
        var bant = new ReportHeaderBand { HeightF = 178 };
        bant.Controls.Add(Etiket("BANKA YÖNETİM SİSTEMİ", 0, 0, 400, 26, 14, kalin: true, renk: Lacivert));
        bant.Controls.Add(Etiket("Hesap Dökümü", 0, 26, 400, 22, 11));
        bant.Controls.Add(Etiket($"Düzenlenme: {DateTime.Now:dd.MM.yyyy HH:mm}", 427, 4, 300, 18, 8.5F,
            hiza: TextAlignment.MiddleRight, renk: Color.Gray));
        bant.Controls.Add(new XRLine { LocationF = new PointF(0, 52), SizeF = new SizeF(Genislik, 6), ForeColor = Lacivert, LineWidth = 2 });

        (string Ad, string Deger)[] bilgiler =
        [
            ("Müşteri", $"{d.MusteriNo} - {d.MusteriAdi}"),
            ("IBAN", d.Iban),
            ("Hesap", $"{d.HesapTuru}, {d.ParaBirimi}"),
            ("Şube", d.Sube),
            ("Dönem", $"{d.Baslangic:dd.MM.yyyy} - {d.Bitis:dd.MM.yyyy}")
        ];
        for (int i = 0; i < bilgiler.Length; i++)
        {
            bant.Controls.Add(Etiket(bilgiler[i].Ad, 0, 66 + i * 19, 80, 19, 9, renk: Color.Gray));
            bant.Controls.Add(Etiket(bilgiler[i].Deger, 80, 66 + i * 19, 380, 19, 9, kalin: true));
        }
        bant.Controls.Add(Etiket("Dönem başı bakiye", 477, 66, 250, 19, 9, hiza: TextAlignment.MiddleRight, renk: Color.Gray));
        bant.Controls.Add(Etiket($"{d.DonemBasiBakiye:n2} {d.ParaBirimi}", 477, 85, 250, 26, 13, kalin: true, hiza: TextAlignment.MiddleRight));
        return bant;
    }

    private static PageHeaderBand SutunBasliklari()
    {
        var satir = new XRTableRow();
        foreach (var s in Sutunlar)
            satir.Cells.Add(new XRTableCell
            {
                Text = s.Baslik,
                WidthF = s.En,
                TextAlignment = s.Sag ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
            });
        var tablo = Tablo(satir, 24);
        tablo.BackColor = Lacivert;
        tablo.ForeColor = Color.White;
        tablo.Font = new DXFont("Segoe UI", 8.5F, DXFontStyle.Bold);
        var bant = new PageHeaderBand { HeightF = 24 };
        bant.Controls.Add(tablo);
        return bant;
    }

    /// <summary>Her hücre, veri kaynağındaki bir alana ifadeyle (ExpressionBinding) bağlanır.</summary>
    private static DetailBand IslemSatiri()
    {
        var satir = new XRTableRow();
        foreach (var s in Sutunlar)
        {
            var hucre = new XRTableCell
            {
                WidthF = s.En,
                TextFormatString = s.Bicim,
                TextAlignment = s.Sag ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft,
                Borders = BorderSide.Bottom,
                BorderColor = Color.Gainsboro
            };
            hucre.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{s.Alan}]"));
            satir.Cells.Add(hucre);
        }
        var bant = new DetailBand { HeightF = 21, KeepTogether = true };
        bant.Controls.Add(Tablo(satir, 21));
        return bant;
    }

    private static ReportFooterBand Toplamlar(HesapDokumu d)
    {
        var bant = new ReportFooterBand { HeightF = 100, KeepTogether = true };
        if (d.Satirlar.Count == 0)
            bant.Controls.Add(Etiket("Bu dönemde işlem yok.", 0, 4, 400, 20, 9, renk: Color.Gray));

        (string Ad, decimal Deger)[] satirlar =
        [
            ("Toplam giriş", d.ToplamGiris),
            ("Toplam çıkış", d.ToplamCikis),
            ("Dönem sonu bakiye", d.DonemSonuBakiye)
        ];
        for (int i = 0; i < satirlar.Length; i++)
        {
            bool son = i == satirlar.Length - 1;
            var ad = Etiket(satirlar[i].Ad, 427, 12 + i * 22, 150, 22, 9, kalin: son);
            var deger = Etiket($"{satirlar[i].Deger:n2} {d.ParaBirimi}", 577, 12 + i * 22, 150, 22, 9, kalin: son, hiza: TextAlignment.MiddleRight);
            if (son)
                ad.BackColor = deger.BackColor = AcikGri;
            bant.Controls.Add(ad);
            bant.Controls.Add(deger);
        }
        bant.Controls.Add(Etiket("Ders projesidir; gerçek bir bankaya ait belge değildir.", 0, 56, 400, 22, 7.5F, renk: Color.Gray));
        return bant;
    }

    private static BottomMarginBand SayfaAlti()
    {
        var bant = new BottomMarginBand { HeightF = 50 };
        bant.Controls.Add(new XRPageInfo
        {
            LocationF = new PointF(577, 8),
            SizeF = new SizeF(150, 18),
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight,
            ForeColor = Color.Gray
        });
        return bant;
    }

    private static XRTable Tablo(XRTableRow satir, float yukseklik)
    {
        var tablo = new XRTable
        {
            LocationF = new PointF(0, 0),
            SizeF = new SizeF(Genislik, yukseklik),
            Padding = new PaddingInfo(4, 4, 0, 0)
        };
        tablo.BeginInit();
        tablo.Rows.Add(satir);
        tablo.EndInit();
        return tablo;
    }

    private static XRLabel Etiket(string metin, float x, float y, float en, float boy, float punto,
        bool kalin = false, TextAlignment hiza = TextAlignment.MiddleLeft, Color? renk = null) => new()
    {
        Text = metin,
        LocationF = new PointF(x, y),
        SizeF = new SizeF(en, boy),
        Font = new DXFont("Segoe UI", punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
        TextAlignment = hiza,
        ForeColor = renk ?? Color.Black,
        Padding = new PaddingInfo(4, 4, 0, 0)
    };
}
