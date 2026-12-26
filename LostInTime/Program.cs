using System.Globalization;
using LostInTime.Database;
using LostInTime.Forms;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;
using Microsoft.Data.Sqlite;

namespace LostInTime;

internal static class Program
{
    /// <summary>Programın başlangıç noktası: hazırlıkları yapar ve giriş ekranını açar.</summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Sayı ve tarihler, Windows hangi dilde olursa olsun Türkçe biçimde görünsün (5.380 gibi).
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");

        // Bir formda yakalanmayan hata olursa program aniden kapanmak yerine mesaj gösterir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => ShowError(e.Exception);

        try
        {
            DatabaseManager.Initialize();
            AppSettings settings = FileService.LoadSettings();
            ThemeManager.SetTheme(settings.Theme);
            SoundService.ApplySettings(settings);

            new LoginForm().Show();
            Application.Run(); // son form kapanınca BaseForm, Application.Exit() çağırır
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            SoundService.Close();
            SqliteConnection.ClearAllPools(); // veritabanı dosyası serbest kalsın
        }
    }

    private static void ShowError(Exception exception) =>
        MessageBox.Show("Beklenmeyen bir hata oluştu:\n\n" + exception.Message,
            "LOST IN TIME", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
