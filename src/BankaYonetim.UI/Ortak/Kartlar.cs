using BankaYonetim.Business.Gorunumler;

namespace BankaYonetim.UI.Ortak;

/// <summary>Grafik ya da tablo taşıyan beyaz kart: üstte başlık, istenirse sağda kısa not ve altında açıklama satırı.</summary>
public class KartPaneli : TemaliKontrol
{
    private string _not = "";
    private IReadOnlyList<(Func<Color> Renk, string Ad, string Deger)> _aciklamalar = [];
    private bool _altAlta;

    public KartPaneli(string baslik)
    {
        Text = baslik;
        Margin = new Padding(0);
    }

    /// <summary>Başlığın sağındaki küçük not (ör. "Son 30 gün").</summary>
    public void NotYaz(string not) => _not = not;

    /// <summary>
    /// Grafiğin renk açıklaması. Yan yana ise başlığın altında, alt alta ise kartın dibinde
    /// (tutar sağa yaslı) durur.
    /// </summary>
    public void AciklamaYaz(bool altAlta, params (Func<Color> Renk, string Ad, string Deger)[] aciklamalar)
    {
        (_altAlta, _aciklamalar) = (altAlta, aciklamalar);
        Invalidate();
    }

    protected override void Ciz(Graphics g)
    {
        var r = Tema.Renkler;
        Cizim.Kart(g, ClientSize);
        Cizim.Metin(g, Text, Cizim.Sigan(Text, Cizim.KartBasligi, Cizim.NormalKalin, Width - 48), r.Metin, new Rectangle(24, 18, Width - 48, 28));
        if (_not != "")
            Cizim.Metin(g, _not, Cizim.Normal, r.IkincilMetin, new Rectangle(Width / 2, 18, Width / 2 - 24, 28), saga: true);

        int x = 24, y = _altAlta ? Height - 20 - _aciklamalar.Count * 28 : 50;
        foreach (var (renk, ad, deger) in _aciklamalar)
        {
            using var nokta = new SolidBrush(renk());
            g.FillEllipse(nokta, x, y + 9, 10, 10);
            int adGenisligi = Cizim.Genislik(ad, Cizim.Normal);
            Cizim.Metin(g, ad, Cizim.Normal, _altAlta ? r.Metin : r.IkincilMetin, new Rectangle(x + 18, y, adGenisligi + 4, 28));
            if (_altAlta)
            {
                Cizim.Metin(g, deger, Cizim.NormalKalin, r.Metin, new Rectangle(Width / 2, y, Width / 2 - 24, 28), saga: true);
                y += 28;
            }
            else
            {
                int genislik = Cizim.Genislik(deger, Cizim.NormalKalin);
                Cizim.Metin(g, deger, Cizim.NormalKalin, r.Metin, new Rectangle(x + 28 + adGenisligi, y, genislik + 4, 28));
                x += 28 + adGenisligi + genislik + 32;
            }
        }
    }
}

/// <summary>Panelin üstündeki şerit: dört özet sayı tek kartta, aralarında ince çizgiyle.</summary>
public class OzetSeridi : TemaliKontrol
{
    private PanelOzeti _ozet = new(0, 0, 0, 0, 0, 0);

    public void Doldur(PanelOzeti ozet)
    {
        _ozet = ozet;
        Invalidate();
    }

    protected override void Ciz(Graphics g)
    {
        var r = Tema.Renkler;
        Cizim.Kart(g, ClientSize);
        var o = _ozet;
        Bolum(g, 0, "TL mevduat", $"{o.TlMevduat:c0}", "Döviz hariç", Simgeler.Cuzdan, r.Metin, r.Vurgu, r.SeciliZemin);
        Bolum(g, 1, "Aktif müşteri", $"{o.AktifMusteri:n0}", $"{o.AktifHesap:n0} aktif hesap", Simgeler.Musteriler, r.Metin, r.Vurgu, r.SeciliZemin);
        Bolum(g, 2, "İşlemler", $"{o.Son30GunIslem:n0}", $"Son 30 gün · Bugün {o.BugunkuIslem:n0}", Simgeler.Havale, r.Metin, r.Vurgu, r.SeciliZemin);
        Bolum(g, 3, "Şüpheli işlemler", $"{o.BekleyenSupheli:n0}", "İnceleme bekliyor", Simgeler.Uyari, r.Negatif, r.Negatif, r.UyariZemin);
    }

    private void Bolum(Graphics g, int sira, string baslik, string deger, string aciklama, string simge,
        Color degerRengi, Color simgeRengi, Color simgeZemini)
    {
        var r = Tema.Renkler;
        int genislik = Width / 4;
        bool dar = genislik < 230; // küçük ekran: simge çizilmez, yer yazıya kalır
        int x = sira * genislik + (dar ? 16 : 26), yaziGenisligi = genislik - (dar ? 24 : 94);
        if (sira > 0)
        {
            using var ayrac = new Pen(r.Kenarlik);
            g.DrawLine(ayrac, sira * genislik, 24, sira * genislik, Height - 24);
        }
        Cizim.Metin(g, baslik, Cizim.Normal, r.IkincilMetin, new Rectangle(x, 20, yaziGenisligi, 24));
        Cizim.Metin(g, deger, Cizim.Sigan(deger, Cizim.BuyukSayi, Cizim.OrtaSayi, yaziGenisligi), degerRengi, new Rectangle(x, 44, yaziGenisligi, 44));
        Cizim.Metin(g, aciklama, Cizim.Normal, r.IkincilMetin, new Rectangle(x, 90, genislik - (dar ? 24 : 40), 24));
        if (dar)
            return;
        var kutu = new Rectangle((sira + 1) * genislik - 66, 24, 42, 42);
        Cizim.Doldur(g, kutu, 9, simgeZemini);
        g.DrawImage(Simgeler.Resim(simge, simgeRengi, 22), kutu.X + 10, kutu.Y + 10, 22, 22);
    }
}
