#nullable enable
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;

namespace BankaYonetim.UI.Ortak;

/// <summary>Elle yazılan Designer dosyalarında tekrar eden yerleşim işleri.</summary>
public static class Duzen
{
    /// <summary>Gruba bir "etiket + kutu" satırı ekler (satır yüksekliği 36 piksel).</summary>
    public static void Satir(GroupControl grup, string etiket, Control kutu, int sira, int genislik = 320)
    {
        int y = 38 + sira * 36;
        grup.Controls.Add(new LabelControl { Text = etiket, Location = new Point(16, y + 7) });
        kutu.Location = new Point(140, y);
        kutu.Size = new Size(genislik, 24);
        kutu.TabIndex = sira;
        grup.Controls.Add(kutu);
    }

    /// <summary>Para tutarı kutusu: kuruşlu, binlik ayraçlı ("50.000,00"), negatif girilemez.</summary>
    public static void Tutar(SpinEdit kutu)
    {
        kutu.Properties.IsFloatValue = true;
        kutu.Properties.MinValue = 0m;
        kutu.Properties.MaxValue = 10_000_000m;
        kutu.Properties.Increment = 100m;
        kutu.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        kutu.Properties.DisplayFormat.FormatString = "n2";
        kutu.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        kutu.Properties.EditFormat.FormatString = "n2";
    }

    /// <summary>Tablo sütunu; istenirse biçim verilir (ör. sayı için "n2", tarih için "dd.MM.yyyy").</summary>
    public static GridColumn Sutun(string alan, string baslik, int genislik, string? bicim = null)
    {
        var sutun = new GridColumn { FieldName = alan, Caption = baslik, Name = "col" + alan, Visible = true, Width = genislik };
        if (bicim is not null)
        {
            sutun.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            sutun.DisplayFormat.FormatString = bicim;
        }
        return sutun;
    }

    /// <summary>Alt paneldeki düğmelerden biri.</summary>
    public static void Dugme(PanelControl panel, SimpleButton dugme, string metin, int x, int genislik, EventHandler tiklaninca)
    {
        dugme.Location = new Point(x, 9);
        dugme.Size = new Size(genislik, 30);
        dugme.Text = metin;
        dugme.TabIndex = panel.Controls.Count;
        dugme.Click += tiklaninca;
        panel.Controls.Add(dugme);
    }

    /// <summary>Birden çok satıra yayılan, gri renkli bilgi etiketi.</summary>
    public static void BilgiEtiketi(LabelControl etiket, Point konum, Size boyut)
    {
        etiket.AutoSizeMode = LabelAutoSizeMode.None;
        etiket.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        etiket.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Top;
        etiket.Location = konum;
        etiket.Size = boyut;
    }

    /// <summary>Salt okunur, sade tablo; boşken ortasında <paramref name="bosMetin"/> yazar.</summary>
    public static void Tablo(DevExpress.XtraGrid.GridControl grid, DevExpress.XtraGrid.Views.Grid.GridView gv, string ad, string bosMetin,
        params GridColumn[] sutunlar)
    {
        grid.Dock = DockStyle.Fill;
        grid.MainView = gv;
        grid.Name = "grid" + ad;
        grid.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gv });
        gv.GridControl = grid;
        gv.Name = "gv" + ad;
        gv.OptionsBehavior.Editable = false;
        gv.OptionsView.ShowGroupPanel = false;
        gv.OptionsView.ShowIndicator = false;
        gv.OptionsSelection.EnableAppearanceFocusedCell = false;
        gv.Columns.AddRange(sutunlar);
        BosTablo.Yaz(gv, bosMetin);
    }

    /// <summary>Üstte süzgeç ya da altta düğme taşıyan kenarlıksız panel.</summary>
    public static void Panel(PanelControl panel, string ad, DockStyle yer, int yukseklik)
    {
        panel.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        panel.Dock = yer;
        panel.Name = ad;
        panel.Height = yukseklik;
    }

    /// <summary>Kaydet / Vazgeç düğmeli, boyutu sabit pencerelerin ortak ayarları.</summary>
    public static void Pencere(XtraForm form, string ad, Size boyut, SimpleButton? kaydet, SimpleButton vazgec)
    {
        form.AutoScaleMode = AutoScaleMode.Font;
        form.ClientSize = boyut;
        form.AcceptButton = kaydet;
        form.CancelButton = vazgec;
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.MaximizeBox = form.MinimizeBox = form.ShowInTaskbar = false;
        form.Name = ad;
        form.StartPosition = FormStartPosition.CenterParent;
    }
}
