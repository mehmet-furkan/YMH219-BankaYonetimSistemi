#nullable enable
using BankaYonetim.Business.Servisler;
using BankaYonetim.UI.Ortak;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ekranlar;

partial class KredilerControl
{
    private void InitializeComponent()
    {
        serit = new OzetSeridi();
        pnlUst = new PanelControl();
        rgDurum = new RadioGroup();
        gridKrediler = new DevExpress.XtraGrid.GridControl();
        gvKrediler = new DevExpress.XtraGrid.Views.Grid.GridView();
        pnlAlt = new PanelControl();
        btnYeni = new SimpleButton();
        Gorunum.Birincil(btnYeni);
        btnTaksit = new SimpleButton();
        btnPlan = new SimpleButton();
        btnOzet = new SimpleButton();
        btnOnayla = new SimpleButton();
        btnReddet = new SimpleButton();
        ((System.ComponentModel.ISupportInitialize)gridKrediler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gvKrediler).BeginInit();
        SuspendLayout();
        //
        // serit ve süzgeç
        //
        serit.Dock = DockStyle.Top;
        serit.Height = 132;
        serit.Name = "serit";
        Duzen.Panel(pnlUst, "pnlUst", DockStyle.Top, 56);
        rgDurum.Location = new Point(0, 12);
        rgDurum.Name = "rgDurum";
        rgDurum.Properties.Columns = 4;
        rgDurum.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new(KrediSuzgeci.Tumu, "Tümü"), new(KrediSuzgeci.Basvurular, "Başvurular"),
            new(KrediSuzgeci.Aktif, "Aktif"), new(KrediSuzgeci.Geciken, "Geciken") });
        rgDurum.EditValue = KrediSuzgeci.Tumu;
        rgDurum.Size = new Size(460, 32);
        rgDurum.EditValueChanged += rgDurum_EditValueChanged;
        pnlUst.Controls.Add(rgDurum);
        //
        // gvKrediler
        //
        Duzen.Tablo(gridKrediler, gvKrediler, "Krediler", "Bu filtreye uyan kredi ya da başvuru yok.",
            Duzen.Sutun("KrediNo", "Kredi no", 75),
            Duzen.Sutun("Musteri", "Müşteri", 160),
            Duzen.Sutun("BasvuruZamani", "Başvuru", 85, "dd.MM.yyyy"),
            Duzen.Sutun("Tutar", "Tutar", 100, "n2"),
            Duzen.Sutun("VadeAy", "Vade (ay)", 70, "n0"),
            Duzen.Sutun("FaizYuzdesi", "Aylık faiz %", 85, "n2"),
            Duzen.Sutun("AylikTaksit", "Aylık taksit", 95, "n2"),
            Duzen.Sutun("KalanAnapara", "Kalan anapara", 105, "n2"),
            Duzen.Sutun("Odenen", "Ödenen", 65),
            Duzen.Sutun("SonrakiVade", "Sonraki vade", 90, "dd.MM.yyyy"),
            Duzen.Sutun("Puan", "Puan", 50, "n0"),
            Duzen.Sutun("DurumAdi", "Durum", 115));
        gvKrediler.FocusedRowChanged += gvKrediler_FocusedRowChanged;
        gvKrediler.DoubleClick += gvKrediler_DoubleClick;
        gvKrediler.RowCellStyle += gvKrediler_RowCellStyle;
        //
        // pnlAlt: gişenin düğmeleri solda, yöneticinin kararı sağda
        //
        Duzen.Panel(pnlAlt, "pnlAlt", DockStyle.Bottom, 48);
        Duzen.Dugme(pnlAlt, btnYeni, "Yeni başvuru", 0, 130, btnYeni_Click);
        Duzen.Dugme(pnlAlt, btnTaksit, "Taksit tahsil et", 138, 130, btnTaksit_Click);
        Duzen.Dugme(pnlAlt, btnPlan, "Ödeme planı", 276, 120, btnPlan_Click);
        Duzen.Dugme(pnlAlt, btnOzet, "Müşteri özeti", 404, 120, btnOzet_Click);
        Duzen.Dugme(pnlAlt, btnOnayla, "Başvuruyu onayla", 556, 140, btnOnayla_Click);
        Duzen.Dugme(pnlAlt, btnReddet, "Reddet", 704, 100, btnReddet_Click);
        //
        // KredilerControl
        //
        Controls.Add(gridKrediler);
        Controls.Add(pnlUst);
        Controls.Add(serit);
        Controls.Add(pnlAlt);
        Name = "KredilerControl";
        Size = new Size(1000, 600);
        ((System.ComponentModel.ISupportInitialize)gridKrediler).EndInit();
        ((System.ComponentModel.ISupportInitialize)gvKrediler).EndInit();
        ResumeLayout(false);
    }

    private OzetSeridi serit = null!;
    private PanelControl pnlUst = null!;
    private RadioGroup rgDurum = null!;
    private DevExpress.XtraGrid.GridControl gridKrediler = null!;
    private DevExpress.XtraGrid.Views.Grid.GridView gvKrediler = null!;
    private PanelControl pnlAlt = null!;
    private SimpleButton btnYeni = null!;
    private SimpleButton btnTaksit = null!;
    private SimpleButton btnPlan = null!;
    private SimpleButton btnOzet = null!;
    private SimpleButton btnOnayla = null!;
    private SimpleButton btnReddet = null!;
}
