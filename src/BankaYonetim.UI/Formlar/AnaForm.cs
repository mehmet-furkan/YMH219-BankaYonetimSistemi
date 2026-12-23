using BankaYonetim.Business.Servisler;
using BankaYonetim.Business.YapayZeka;
using BankaYonetim.Data;
using BankaYonetim.Entities;
using BankaYonetim.UI.Ekranlar;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Formlar;

/// <summary>
/// Uygulamanın ana penceresi: solda lacivert menü (AccordionControl), üstte şube ile tema ve oturum
/// düğmeleri (UstCubuk), ortada sekmeli içerik alanı (XtraTabbedMdiManager).
/// </summary>
public partial class AnaForm : XtraForm
{
    private readonly BankaDbContext _baglam;
    private readonly Personel _personel;
    private readonly RiskServisi _risk;
    private readonly MenuCizici _menu;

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

        _menu = new MenuCizici(accordion) { RozetliOge = aceSupheliIslemler };
        MenuSimgeleriniVer();
        RolaGoreMenuyuAyarla();
        KullaniciBilgileriniYaz();
        IconOptions.SvgImage = Simgeler.Amblem(Tema.Menu.Secili);
    }

    private void MenuSimgeleriniVer()
    {
        _menu.SimgeVer(acePanel, Simgeler.Panel);
        _menu.SimgeVer(aceMusteriler, Simgeler.Musteriler);
        _menu.SimgeVer(aceHesaplar, Simgeler.Banka);
        _menu.SimgeVer(aceParaIslemleri, Simgeler.ParaYatirCek);
        _menu.SimgeVer(aceHavale, Simgeler.Havale);
        _menu.SimgeVer(aceIslemGecmisi, Simgeler.Gecmis);
        _menu.SimgeVer(aceDokum, Simgeler.Belge);
        _menu.SimgeVer(aceSupheliIslemler, Simgeler.Uyari);
        _menu.SimgeVer(acePersonel, Simgeler.Personel);
        _menu.SimgeVer(aceSubeler, Simgeler.Sube);
    }

    /// <summary>Açılışta Panel'den sonra açılacak ekranın adı (yalnızca Debug "--ekran" argümanı için).</summary>
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string? AcilisEkrani { get; set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        EkranAc(acePanel);

        if (AcilisEkrani is not null && MenuOgesiBul(AcilisEkrani) is { } istenen)
            EkranAc(istenen);
    }

    private AccordionControlElement? MenuOgesiBul(string anahtar) =>
        accordion.GetElements().FirstOrDefault(o => Equals(o.Tag, anahtar));

    /// <summary>Sekme değişince menüde o ekran seçili görünür ve bekleyen şüpheli işlem sayısı tazelenir.</summary>
    protected override void OnMdiChildActivate(EventArgs e)
    {
        base.OnMdiChildActivate(e);
        if (_menu is null)
            return;
        var secili = ActiveMdiChild is IcerikFormu acik ? MenuOgesiBul(acik.Anahtar) : null;
        _menu.Guncelle(secili, new PanelServisi(_baglam).Ozet().BekleyenSupheli);
    }

    /// <summary>Yönetim menüsü (personel ve şube ekranları) yalnızca Admin rolüne görünür.</summary>
    private void RolaGoreMenuyuAyarla()
    {
        aceGrupYonetim.Visible = _personel.AdminMi;
    }

    private void KullaniciBilgileriniYaz()
    {
        if (_personel.Sube is null)
            _baglam.Entry(_personel).Reference(p => p.Sube).Load();

        kullaniciKarti.Doldur(_personel.AdSoyad, _personel.AdminMi ? "Yönetici" : "Gişe personeli");
        ustCubuk.SubeYaz(_personel.Sube?.Ad ?? "");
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

    private void ustCubuk_OturumuKapat(object? sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }

    private void ustCubuk_Cikis(object? sender, EventArgs e) => Close();
}
