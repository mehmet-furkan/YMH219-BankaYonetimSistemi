using System.IO;
using BankaYonetim.Data;
using DevExpress.LookAndFeel;

namespace BankaYonetim.UI.Ortak;

/// <summary>
/// Kullanıcının seçtiği DevExpress temasını hatırlar.
/// Tema adı %LOCALAPPDATA%\BankaYonetim\tema.txt dosyasında tutulur.
/// </summary>
public static class TemaAyari
{
    private const string VarsayilanTema = "WXI";
    private static string Dosya => Path.Combine(VeritabaniYolu.Klasor, "tema.txt");

    public static void Uygula()
    {
        string tema = File.Exists(Dosya) ? File.ReadAllText(Dosya).Trim() : VarsayilanTema;
        UserLookAndFeel.Default.SetSkinStyle(string.IsNullOrEmpty(tema) ? VarsayilanTema : tema);
        UserLookAndFeel.Default.StyleChanged += (_, _) => Kaydet();
    }

    private static void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(VeritabaniYolu.Klasor);
            File.WriteAllText(Dosya, UserLookAndFeel.Default.SkinName);
        }
        catch (IOException)
        {
            // Tema kaydedilemezse uygulama çalışmaya devam eder; bir sonraki açılışta varsayılan tema gelir.
        }
    }
}
