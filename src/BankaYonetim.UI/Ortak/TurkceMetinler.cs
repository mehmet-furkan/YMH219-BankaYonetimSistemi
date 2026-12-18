using DevExpress.XtraEditors.Controls;

namespace BankaYonetim.UI.Ortak;

/// <summary>DevExpress mesaj kutularındaki İngilizce düğme yazılarını Türkçeye çevirir.</summary>
public class TurkceMetinler : Localizer
{
    public override string Language => "Türkçe";

    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        _ => base.GetLocalizedString(id)
    };
}
