#nullable enable
namespace BankaYonetim.UI.Formlar;

partial class AnaForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlMenu = new Panel();
        markaAlani = new BankaYonetim.UI.Ortak.MarkaAlani();
        kullaniciKarti = new BankaYonetim.UI.Ortak.KullaniciKarti();
        ustCubuk = new BankaYonetim.UI.Ortak.UstCubuk();
        accordion = new DevExpress.XtraBars.Navigation.AccordionControl();
        aceGrupGenel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        acePanel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceMusteriler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupMusteri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupGise = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceKasa = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceKrediler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceHesaplar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceParaIslemleri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceHavale = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceIslemGecmisi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceDokum = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupKontrol = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceOnayMerkezi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGunSonu = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceDenetim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceSupheliIslemler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupYonetim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        acePersonel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceSubeler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        sekmeYoneticisi = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
        ((System.ComponentModel.ISupportInitialize)accordion).BeginInit();
        ((System.ComponentModel.ISupportInitialize)sekmeYoneticisi).BeginInit();
        SuspendLayout();
        //
        // pnlMenu: solda amblem, menü ve kullanıcı kartı
        //
        pnlMenu.BackColor = BankaYonetim.UI.Ortak.Tema.Menu.Zemin;
        pnlMenu.Dock = DockStyle.Left;
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Width = 260;
        pnlMenu.Controls.Add(accordion);
        pnlMenu.Controls.Add(markaAlani);
        pnlMenu.Controls.Add(kullaniciKarti);
        markaAlani.Dock = DockStyle.Top;
        markaAlani.Height = 96;
        markaAlani.Name = "markaAlani";
        kullaniciKarti.Dock = DockStyle.Bottom;
        kullaniciKarti.Height = 92;
        kullaniciKarti.Name = "kullaniciKarti";
        //
        // accordion: menü öğeleri (çizimi MenuCizici yapar)
        //
        accordion.Appearance.AccordionControl.BackColor = BankaYonetim.UI.Ortak.Tema.Menu.Zemin;
        accordion.Appearance.AccordionControl.Options.UseBackColor = true;
        accordion.Dock = DockStyle.Fill;
        accordion.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            aceGrupGenel, aceGrupMusteri, aceGrupGise, aceGrupKontrol, aceGrupYonetim });
        accordion.ExpandElementMode = DevExpress.XtraBars.Navigation.ExpandElementMode.Multiple;
        accordion.ExpandGroupOnHeaderClick = false;
        accordion.GroupHeight = 34;
        accordion.ItemHeight = 38;
        accordion.Name = "accordion";
        accordion.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
        accordion.ShowGroupExpandButtons = false;
        accordion.ElementClick += accordion_ElementClick;
        Grup(aceGrupGenel, "Genel", acePanel);
        Oge(acePanel, "Panel");
        Grup(aceGrupMusteri, "Müşteriler", aceMusteriler, aceHesaplar, aceDokum);
        Oge(aceMusteriler, "Müşteriler");
        Oge(aceHesaplar, "Hesaplar");
        Oge(aceDokum, "Hesap Dökümü");
        Grup(aceGrupGise, "Gişe", aceKasa, aceParaIslemleri, aceHavale, aceKrediler, aceIslemGecmisi);
        Oge(aceKasa, "Kasa");
        Oge(aceKrediler, "Krediler");
        Oge(aceParaIslemleri, "Para Yatır / Çek");
        Oge(aceHavale, "Havale");
        Oge(aceIslemGecmisi, "İşlem Geçmişi");
        Grup(aceGrupKontrol, "Kontrol", aceOnayMerkezi, aceSupheliIslemler, aceGunSonu);
        Oge(aceOnayMerkezi, "Onay Merkezi");
        Oge(aceSupheliIslemler, "Şüpheli İşlemler");
        Oge(aceGunSonu, "Gün Sonu");
        Grup(aceGrupYonetim, "Yönetim", acePersonel, aceSubeler, aceDenetim);
        Oge(acePersonel, "Personel");
        Oge(aceSubeler, "Şubeler");
        Oge(aceDenetim, "Denetim Kaydı");
        //
        // ustCubuk: şube, tema, oturumu kapat, çıkış
        //
        ustCubuk.Dock = DockStyle.Top;
        ustCubuk.Height = 64;
        ustCubuk.Name = "ustCubuk";
        ustCubuk.OturumuKapatTiklandi += ustCubuk_OturumuKapat;
        ustCubuk.CikisTiklandi += ustCubuk_Cikis;
        //
        // sekmeYoneticisi: MDI alt formlarını sekme olarak gösterir
        //
        sekmeYoneticisi.MdiParent = this;
        sekmeYoneticisi.ClosePageButtonShowMode = DevExpress.XtraTab.ClosePageButtonShowMode.InAllTabPageHeaders;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 800);
        Controls.Add(ustCubuk);
        Controls.Add(pnlMenu);
        IsMdiContainer = true;
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Banka Yönetim Sistemi";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)accordion).EndInit();
        ((System.ComponentModel.ISupportInitialize)sekmeYoneticisi).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void Grup(DevExpress.XtraBars.Navigation.AccordionControlElement grup, string metin,
        params DevExpress.XtraBars.Navigation.AccordionControlElement[] ogeler)
    {
        grup.Text = metin;
        grup.Expanded = true;
        grup.Style = DevExpress.XtraBars.Navigation.ElementStyle.Group;
        grup.Elements.AddRange(ogeler);
    }

    private static void Oge(DevExpress.XtraBars.Navigation.AccordionControlElement oge, string metin)
    {
        oge.Text = metin;
        oge.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
    }

    private Panel pnlMenu = null!;
    private BankaYonetim.UI.Ortak.MarkaAlani markaAlani = null!;
    private BankaYonetim.UI.Ortak.KullaniciKarti kullaniciKarti = null!;
    private BankaYonetim.UI.Ortak.UstCubuk ustCubuk = null!;
    private DevExpress.XtraBars.Navigation.AccordionControl accordion = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupGenel = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement acePanel = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceMusteriler = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupMusteri = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupGise = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceKasa = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceKrediler = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceHesaplar = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceParaIslemleri = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceHavale = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceIslemGecmisi = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceDokum = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupKontrol = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceOnayMerkezi = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGunSonu = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceDenetim = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceSupheliIslemler = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupYonetim = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement acePersonel = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceSubeler = null!;
    private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager sekmeYoneticisi = null!;
}
