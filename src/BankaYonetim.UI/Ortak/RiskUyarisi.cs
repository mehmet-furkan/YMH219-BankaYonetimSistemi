using BankaYonetim.Entities;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>Yapay zekâ yeni bir işlemi şüpheli bulursa personele puanı ve nedenlerini gösterir.</summary>
public static class RiskUyarisi
{
    public static void GerekirseGoster(IWin32Window sahip, Islem islem)
    {
        if (!islem.SupheliMi)
            return;
        string nedenler = string.Join("\n", islem.RiskNedeni.Split("; ").Select(n => "• " + n));
        XtraMessageBox.Show(sahip,
            $"Yapay zekâ bu işlemi şüpheli buldu. Risk puanı: {islem.RiskPuani}/100\n\n{nedenler}\n\n" +
            "İşlem kaydedildi ve incelenmek üzere işaretlendi.",
            "Şüpheli işlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
