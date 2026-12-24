using BankaYonetim.Entities;
using BankaYonetim.Entities.Hatalar;
using DevExpress.XtraEditors;

namespace BankaYonetim.UI.Ortak;

/// <summary>Gişenin tek başına yapamadığı işlemi yönetici onayına göndermeyi önerir.</summary>
public static class OnayaGonder
{
    /// <summary>Personel kabul ederse talebi oluşturur. Talep oluştuysa true döner.</summary>
    public static bool Sor(IWin32Window sahip, OnayGerekliException neden, Func<OnayTalebi> talepOlustur)
    {
        string gerekce = neden.RiskNedeni.Length == 0 ? "" : $"\n\nYapay zekânın gerekçesi: {neden.RiskNedeni}";
        var cevap = XtraMessageBox.Show(sahip,
            $"{neden.Message}{gerekce}\n\nBu işlem için yönetici onayı gerekiyor. Onaya gönderilsin mi?",
            "Yönetici onayı gerekiyor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
        if (cevap != DialogResult.Yes)
            return false;

        try
        {
            var talep = talepOlustur();
            XtraMessageBox.Show(sahip,
                $"{talep.Id} numaralı talep yöneticiye gönderildi.\n\nOnaylanana kadar hiçbir hesabın bakiyesi değişmez. " +
                "Sonucu Onay Merkezi ekranından izleyebilirsiniz.",
                "Onaya gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }
        catch (BankaException hata)
        {
            XtraMessageBox.Show(sahip, hata.Message, "Onaya gönderilemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
