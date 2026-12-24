using BankaYonetim.Business.GunSonu;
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

    private readonly IsGunuServisi _isGunu;
    private readonly DenetimServisi _denetim;

    public AnaForm(BankaDbContext baglam, Personel personel, RiskServisi risk, IsGunuServisi isGunu, DenetimServisi denetim)
    {
        InitializeComponent();
        _baglam = baglam;
        _personel = personel;
        _risk = risk;
        _isGunu = isGunu;
        _denetim = denetim;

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
        aceOnayMerkezi.Tag = "Onay Merkezi";
        aceGunSonu.Tag = "Gün Sonu";
        aceDenetim.Tag = "Denetim Kaydı";
        aceKasa.Tag = "Kasa";
        aceKrediler.Tag = "Krediler";

        _menu = new MenuCizici(accordion);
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
        _menu.SimgeVer(aceOnayMerkezi, Simgeler.Onay);
        _menu.SimgeVer(aceGunSonu, Simgeler.GunSonu);
        _menu.SimgeVer(aceDenetim, Simgeler.Denetim);
        _menu.SimgeVer(aceKasa, Simgeler.Kasa);
        _menu.SimgeVer(aceKrediler, Simgeler.Kredi);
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
        else
            GerideKalanGunuBildir();
    }

    /// <summary>Program birkaç gün açılmadıysa para işlemi yapılamaz; ne yapılacağı girişte söylenir.</summary>
    private void GerideKalanGunuBildir()
    {
        int geride = _isGunu.GeridekiGun;
        if (geride == 0)
            return;
        string durum = $"{_isGunu.Bugun:dd.MM.yyyy} iş günü henüz kapatılmamış ({geride} gün geride). " +
                       "Bu günler kapatılmadan para işlemi yapılamaz.\n\n";
        if (!_personel.AdminMi)
            XtraMessageBox.Show(this, durum + "Yöneticinin gün sonunu çalıştırması gerekiyor.", "Gün sonu bekleniyor",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        else if (XtraMessageBox.Show(this, durum + "Gün Sonu ekranı açılsın mı?", "Gün sonu bekleniyor",
                     MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            EkranAc(aceGunSonu);
    }

    private AccordionControlElement? MenuOgesiBul(string anahtar) =>
        accordion.GetElements().FirstOrDefault(o => Equals(o.Tag, anahtar));

    /// <summary>Sekme değişince menüde o ekran seçili görünür ve bekleyen iş sayıları tazelenir.</summary>
    protected override void OnMdiChildActivate(EventArgs e)
    {
        base.OnMdiChildActivate(e);
        if (_menu is not null)
            DurumuTazele();
    }

    /// <summary>Menüdeki sayıları ve üst çubuktaki iş gününü yeniler (sekme değişince, onay ve gün sonundan sonra).</summary>
    private void DurumuTazele()
    {
        var secili = ActiveMdiChild is IcerikFormu acik ? MenuOgesiBul(acik.Anahtar) : null;
        _menu.Guncelle(secili,
            (aceSupheliIslemler, new PanelServisi(_baglam, _isGunu.Simdi).Ozet().BekleyenSupheli),
            (aceOnayMerkezi, OnayServisi().BekleyenSayisi(_personel)),
            (aceKrediler, KrediServisi().BekleyenBasvuru()));
        ustCubuk.GunYaz(_isGunu.Bugun, _isGunu.GeridekiGun, _isGunu.DemoTarihiMi);
    }

    /// <summary>Yönetim menüsü ve gün sonu yalnızca Admin rolüne görünür.</summary>
    private void RolaGoreMenuyuAyarla()
    {
        aceGrupYonetim.Visible = _personel.AdminMi;
        aceGunSonu.Visible = _personel.AdminMi;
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

    // Servisler ortak iş gününü ve denetim kaydını kullanacak şekilde tek yerde kurulur.
    private HesapServisi HesapServisi() => new(_baglam, isGunu: _isGunu, denetim: _denetim, kasa: KasaServisi());
    private IslemServisi IslemServisi() => new(_baglam, risk: _risk, isGunu: _isGunu, denetim: _denetim, kasa: KasaServisi());
    private MusteriServisi MusteriServisi() => new(_baglam, _isGunu.Simdi, _denetim);
    private OnayServisi OnayServisi() => new(_baglam, IslemServisi(), _isGunu, _denetim);
    private KasaServisi KasaServisi() => new(_baglam, _isGunu, _denetim);
    private KrediServisi KrediServisi() => new(_baglam, _isGunu, _denetim);
    private SubeServisi SubeServisi() => new(_baglam, _personel, _denetim);

    /// <summary>Anahtara karşılık gelen ekranı oluşturur. Ekranlar yazıldıkça buraya eklenecek.</summary>
    private Control EkranOlustur(string anahtar) => anahtar switch
    {
        "Panel" => new PanelEkraniControl(new PanelServisi(_baglam, _isGunu.Simdi), IslemServisi()),
        "Müşteriler" => new MusteriListesiControl(MusteriServisi(), _personel.SubeId, MusteriOzetiAc),
        "Hesaplar" => new HesapListesiControl(HesapServisi(), MusteriServisi(), _personel),
        "Para Yatır / Çek" => new ParaIslemControl(HesapServisi(), IslemServisi(), OnayServisi(), _personel),
        "Havale" => new HavaleControl(HesapServisi(), IslemServisi(), OnayServisi(), _personel),
        "İşlem Geçmişi" => new IslemGecmisiControl(IslemServisi(), new IptalServisi(_baglam, _isGunu, _denetim), _personel),
        "Hesap Dökümü" => new HesapDokumuControl(HesapServisi(), new DokumServisi(_baglam)),
        "Kasa" => new KasaControl(KasaServisi(), _isGunu, _personel),
        "Krediler" => new KredilerControl(KrediServisi(), MusteriServisi(), HesapServisi(), _personel, MusteriOzetiAc, DurumuTazele),
        "Onay Merkezi" => new OnayMerkeziControl(OnayServisi(), _personel, DurumuTazele),
        "Şüpheli İşlemler" => new SupheliIslemlerControl(new SupheliIslemServisi(_baglam, _denetim), _risk, _personel),
        "Gün Sonu" => new GunSonuControl(new GunSonuServisi(_baglam, _isGunu, _denetim), _isGunu, OnayServisi(), KasaServisi(), _personel, DurumuTazele),
        "Personel" => new PersonelControl(
            new PersonelServisi(_baglam, new KimlikServisi(_baglam), _personel, _denetim), SubeServisi()),
        "Şubeler" => new SubeControl(SubeServisi()),
        "Denetim Kaydı" => new DenetimControl(_denetim),
        _ => new HazirlaniyorControl(anahtar)
    };

    private void MusteriOzetiAc(int musteriId, IWin32Window sahip)
    {
        using var form = new MusteriOzetiFormu(new MusteriOzetServisi(_baglam, HesapServisi(), IslemServisi(), KrediServisi()).Getir(musteriId));
        form.ShowDialog(sahip);
    }

    private void ustCubuk_OturumuKapat(object? sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }

    private void ustCubuk_Cikis(object? sender, EventArgs e) => Close();
}
