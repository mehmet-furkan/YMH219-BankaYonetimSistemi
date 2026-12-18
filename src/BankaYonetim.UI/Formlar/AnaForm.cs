using BankaYonetim.Business.Servisler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.UI.Ekranlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;

namespace BankaYonetim.UI.Formlar;

/// <summary>
/// Uygulamanın ana penceresi: üstte Ribbon, solda menü (AccordionControl),
/// ortada sekmeli içerik alanı (XtraTabbedMdiManager), altta durum çubuğu.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private readonly BankaDbContext _baglam;
    private readonly Personel _personel;
    private readonly RiskServisi _risk;

    /// <summary>Kullanıcı "Oturumu kapat"a bastıysa true; Program giriş ekranını yeniden açar.</summary>
    public bool OturumKapatildi { get; private set; }

    public AnaForm(BankaDbContext baglam, Personel personel, RiskServisi risk)
    {
        InitializeComponent();
        _baglam = baglam;
        _personel = personel;
        _risk = risk;

        // Menü öğelerine hangi ekranı açacaklarını Tag üzerinden bağlıyoruz.
        acePanel.Tag = "Panel";
        aceMusteriler.Tag = "Müşteriler";
        aceHesaplar.Tag = "Hesaplar";
        aceParaIslemleri.Tag = "Para Yatır / Çek";
        aceHavale.Tag = "Havale";
        aceIslemGecmisi.Tag = "İşlem Geçmişi";
        aceDokum.Tag = "Hesap Dökümü";
        aceSupheliIslemler.Tag = "Şüpheli İşlemler";
        acePersonel.Tag = "Personel";
        aceSubeler.Tag = "Şubeler";

        RolaGoreMenuyuAyarla();
        DurumCubugunuDoldur();
    }

    /// <summary>Açılışta Panel'den sonra açılacak ekranın adı (yalnızca Debug "--ekran" argümanı için).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string? AcilisEkrani { get; set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        EkranAc(acePanel);

        var ogeler = new[] { aceMusteriler, aceHesaplar, aceParaIslemleri, aceHavale, aceIslemGecmisi, aceDokum, aceSupheliIslemler, acePersonel, aceSubeler };
        var istenen = ogeler.FirstOrDefault(o => Equals(o.Tag, AcilisEkrani));
        if (istenen is not null)
            EkranAc(istenen);
    }

    /// <summary>Yönetim menüsü (personel ve şube ekranları) yalnızca Admin rolüne görünür.</summary>
    private void RolaGoreMenuyuAyarla()
    {
        aceGrupYonetim.Visible = _personel.AdminMi;
    }

    private void DurumCubugunuDoldur()
    {
        if (_personel.Sube is null)
            _baglam.Entry(_personel).Reference(p => p.Sube).Load();

        bsiKullanici.Caption = $"Kullanıcı: {_personel.AdSoyad} ({(_personel.AdminMi ? "Yönetici" : "Gişe")})";
        bsiSube.Caption = $"Şube: {_personel.Sube?.Ad}";
        bsiTarih.Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd");
    }

    private void accordion_ElementClick(object? sender, ElementClickEventArgs e)
    {
        if (e.Element.Style == ElementStyle.Item)
            EkranAc(e.Element);
    }

    /// <summary>Ekran zaten açıksa o sekmeye geçer, değilse yeni sekme açar.</summary>
    private void EkranAc(AccordionControlElement oge)
    {
        string anahtar = (string)oge.Tag!;
        var acik = MdiChildren.OfType<IcerikFormu>().FirstOrDefault(f => f.Anahtar == anahtar);
        if (acik is not null)
        {
            acik.Activate();
            return;
        }

        var form = new IcerikFormu(anahtar, oge.Text, EkranOlustur(anahtar)) { MdiParent = this };
        form.Show();
    }

    /// <summary>Anahtara karşılık gelen ekranı oluşturur. Ekranlar yazıldıkça buraya eklenecek.</summary>
    private Control EkranOlustur(string anahtar) => anahtar switch
    {
        "Panel" => new PanelEkraniControl(new PanelServisi(_baglam), new IslemServisi(_baglam)),
        "Müşteriler" => new MusteriListesiControl(new MusteriServisi(_baglam), _personel.SubeId),
        "Hesaplar" => new HesapListesiControl(new HesapServisi(_baglam), new MusteriServisi(_baglam), _personel),
        "Para Yatır / Çek" => new ParaIslemControl(new HesapServisi(_baglam), new IslemServisi(_baglam, risk: _risk), _personel),
        "Havale" => new HavaleControl(new HesapServisi(_baglam), new IslemServisi(_baglam, risk: _risk), _personel),
        "İşlem Geçmişi" => new IslemGecmisiControl(new IslemServisi(_baglam)),
        "Hesap Dökümü" => new HesapDokumuControl(new HesapServisi(_baglam), new DokumServisi(_baglam)),
        "Şüpheli İşlemler" => new SupheliIslemlerControl(new SupheliIslemServisi(_baglam), _risk, _personel),
        "Personel" => new PersonelControl(
            new PersonelServisi(_baglam, new KimlikServisi(_baglam), _personel), new SubeServisi(_baglam, _personel)),
        "Şubeler" => new SubeControl(new SubeServisi(_baglam, _personel)),
        _ => new HazirlaniyorControl(anahtar)
    };

    private void bbiOturumuKapat_ItemClick(object? sender, ItemClickEventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }

    private void bbiCikis_ItemClick(object? sender, ItemClickEventArgs e) => Close();
}
