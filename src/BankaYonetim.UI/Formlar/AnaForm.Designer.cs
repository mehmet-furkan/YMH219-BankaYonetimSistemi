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
        ribbon = new DevExpress.XtraBars.Ribbon.RibbonControl();
        skinGaleri = new DevExpress.XtraBars.SkinRibbonGalleryBarItem();
        bbiOturumuKapat = new DevExpress.XtraBars.BarButtonItem();
        bbiCikis = new DevExpress.XtraBars.BarButtonItem();
        bsiKullanici = new DevExpress.XtraBars.BarStaticItem();
        bsiSube = new DevExpress.XtraBars.BarStaticItem();
        bsiTarih = new DevExpress.XtraBars.BarStaticItem();
        rpGiris = new DevExpress.XtraBars.Ribbon.RibbonPage();
        rpgTema = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        rpgOturum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
        durumCubugu = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
        accordion = new DevExpress.XtraBars.Navigation.AccordionControl();
        aceGrupGenel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        acePanel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupMusteri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceMusteriler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupHesap = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceHesaplar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceParaIslemleri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceHavale = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceIslemGecmisi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceDokum = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupYapayZeka = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceSupheliIslemler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceGrupYonetim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        acePersonel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        aceSubeler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
        sekmeYoneticisi = new DevExpress.XtraTabbedMdi.XtraTabbedMdiManager(components);
        ((System.ComponentModel.ISupportInitialize)ribbon).BeginInit();
        ((System.ComponentModel.ISupportInitialize)accordion).BeginInit();
        ((System.ComponentModel.ISupportInitialize)sekmeYoneticisi).BeginInit();
        SuspendLayout();
        //
        // ribbon
        //
        ribbon.ExpandCollapseItem.Id = 0;
        ribbon.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            ribbon.ExpandCollapseItem, skinGaleri, bbiOturumuKapat, bbiCikis, bsiKullanici, bsiSube, bsiTarih });
        ribbon.Location = new Point(0, 0);
        ribbon.MaxItemId = 7;
        ribbon.Name = "ribbon";
        ribbon.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { rpGiris });
        ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        ribbon.StatusBar = durumCubugu;
        //
        // skinGaleri: hazır DevExpress temalarını listeleyen galeri
        //
        skinGaleri.Caption = "Tema";
        skinGaleri.Id = 1;
        skinGaleri.Name = "skinGaleri";
        //
        // bbiOturumuKapat
        //
        bbiOturumuKapat.Caption = "Oturumu kapat";
        bbiOturumuKapat.Id = 2;
        bbiOturumuKapat.ImageOptions.SvgImage = Simge("svgimages/outlook%20inspired/undo.svg");
        bbiOturumuKapat.Name = "bbiOturumuKapat";
        bbiOturumuKapat.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        bbiOturumuKapat.ItemClick += bbiOturumuKapat_ItemClick;
        //
        // bbiCikis
        //
        bbiCikis.Caption = "Çıkış";
        bbiCikis.Id = 3;
        bbiCikis.ImageOptions.SvgImage = Simge("svgimages/outlook%20inspired/close.svg");
        bbiCikis.Name = "bbiCikis";
        bbiCikis.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
        bbiCikis.ItemClick += bbiCikis_ItemClick;
        //
        // durum çubuğu öğeleri
        //
        bsiKullanici.Id = 4;
        bsiKullanici.Name = "bsiKullanici";
        bsiSube.Id = 5;
        bsiSube.Name = "bsiSube";
        bsiTarih.Id = 6;
        bsiTarih.Name = "bsiTarih";
        //
        // rpGiris
        //
        rpGiris.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { rpgTema, rpgOturum });
        rpGiris.Name = "rpGiris";
        rpGiris.Text = "Giriş";
        rpgTema.ItemLinks.Add(skinGaleri);
        rpgTema.Name = "rpgTema";
        rpgTema.Text = "Görünüm";
        rpgOturum.ItemLinks.Add(bbiOturumuKapat);
        rpgOturum.ItemLinks.Add(bbiCikis);
        rpgOturum.Name = "rpgOturum";
        rpgOturum.Text = "Oturum";
        //
        // durumCubugu
        //
        durumCubugu.ItemLinks.Add(bsiKullanici);
        durumCubugu.ItemLinks.Add(bsiSube);
        durumCubugu.ItemLinks.Add(bsiTarih, true);
        durumCubugu.Name = "durumCubugu";
        durumCubugu.Ribbon = ribbon;
        //
        // accordion: soldaki menü
        //
        accordion.Dock = DockStyle.Left;
        accordion.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] {
            aceGrupGenel, aceGrupMusteri, aceGrupHesap, aceGrupYapayZeka, aceGrupYonetim });
        accordion.ExpandElementMode = DevExpress.XtraBars.Navigation.ExpandElementMode.Multiple;
        accordion.Name = "accordion";
        accordion.Width = 240;
        accordion.ElementClick += accordion_ElementClick;
        Grup(aceGrupGenel, "Genel", acePanel);
        Oge(acePanel, "Panel", "svgimages/business%20objects/bo_kpi_scorecard.svg");
        Grup(aceGrupMusteri, "Müşteri İşlemleri", aceMusteriler);
        Oge(aceMusteriler, "Müşteriler", "svgimages/outlook%20inspired/customers.svg");
        Grup(aceGrupHesap, "Hesap İşlemleri", aceHesaplar, aceParaIslemleri, aceHavale, aceIslemGecmisi, aceDokum);
        Oge(aceHesaplar, "Hesaplar", "svgimages/icon%20builder/business_bank.svg");
        Oge(aceParaIslemleri, "Para Yatır / Çek", "svgimages/icon%20builder/business_money.svg");
        Oge(aceHavale, "Havale", "svgimages/icon%20builder/business_creditcard.svg");
        Oge(aceIslemGecmisi, "İşlem Geçmişi", "svgimages/business%20objects/bo_audit_changehistory.svg");
        Oge(aceDokum, "Hesap Dökümü", "svgimages/business%20objects/bo_report.svg");
        Grup(aceGrupYapayZeka, "Yapay Zekâ", aceSupheliIslemler);
        Oge(aceSupheliIslemler, "Şüpheli İşlemler", "svgimages/icon%20builder/security_warningcircled2.svg");
        Grup(aceGrupYonetim, "Yönetim", acePersonel, aceSubeler);
        Oge(acePersonel, "Personel", "svgimages/icon%20builder/actions_user.svg");
        Oge(aceSubeler, "Şubeler", "svgimages/icon%20builder/actions_home.svg");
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
        Controls.Add(accordion);
        Controls.Add(durumCubugu);
        Controls.Add(ribbon);
        IsMdiContainer = true;
        Name = "AnaForm";
        Ribbon = ribbon;
        StartPosition = FormStartPosition.CenterScreen;
        StatusBar = durumCubugu;
        Text = "Banka Yönetim Sistemi";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)ribbon).EndInit();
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

    private static void Oge(DevExpress.XtraBars.Navigation.AccordionControlElement oge, string metin, string svgResim)
    {
        oge.Text = metin;
        oge.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
        oge.ImageOptions.SvgImage = Simge(svgResim);
        oge.ImageOptions.SvgImageSize = new Size(18, 18);
    }

    /// <summary>DevExpress resim galerisinden (DevExpress.Images) SVG simge yükler.</summary>
    private static DevExpress.Utils.Svg.SvgImage Simge(string yol) =>
        DevExpress.Images.ImageResourceCache.Default.GetSvgImage(yol);

    private DevExpress.XtraBars.Ribbon.RibbonControl ribbon = null!;
    private DevExpress.XtraBars.SkinRibbonGalleryBarItem skinGaleri = null!;
    private DevExpress.XtraBars.BarButtonItem bbiOturumuKapat = null!;
    private DevExpress.XtraBars.BarButtonItem bbiCikis = null!;
    private DevExpress.XtraBars.BarStaticItem bsiKullanici = null!;
    private DevExpress.XtraBars.BarStaticItem bsiSube = null!;
    private DevExpress.XtraBars.BarStaticItem bsiTarih = null!;
    private DevExpress.XtraBars.Ribbon.RibbonPage rpGiris = null!;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgTema = null!;
    private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgOturum = null!;
    private DevExpress.XtraBars.Ribbon.RibbonStatusBar durumCubugu = null!;
    private DevExpress.XtraBars.Navigation.AccordionControl accordion = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupGenel = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement acePanel = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupMusteri = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceMusteriler = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupHesap = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceHesaplar = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceParaIslemleri = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceHavale = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceIslemGecmisi = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceDokum = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupYapayZeka = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceSupheliIslemler = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceGrupYonetim = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement acePersonel = null!;
    private DevExpress.XtraBars.Navigation.AccordionControlElement aceSubeler = null!;
    private DevExpress.XtraTabbedMdi.XtraTabbedMdiManager sekmeYoneticisi = null!;
}
