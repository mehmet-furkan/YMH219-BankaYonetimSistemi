namespace BankaYonetim.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form { Text = "Banka Yönetim Sistemi", Width = 1280, Height = 800, StartPosition = FormStartPosition.CenterScreen });
    }
}
