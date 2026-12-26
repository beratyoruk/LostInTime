using System.Configuration;

namespace LostInTime.Helpers;

/// <summary>App.config dosyasındaki sabit oyun ayarlarını okur. Değer yoksa varsayılanı kullanır.</summary>
public static class AppConfig
{
    public static string DatabaseFileName { get; } = ReadText("DatabaseFileName", "lostintime.db");

    /// <summary>Sahnenin saniyede en fazla kaç kez çizileceği.</summary>
    public static int FramesPerSecond { get; } = Math.Clamp(ReadNumber("FramesPerSecond", 60), 20, 60);

    private static string ReadText(string key, string defaultValue)
    {
        try
        {
            string? value = ConfigurationManager.AppSettings[key];
            return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
        }
        catch (ConfigurationErrorsException)
        {
            return defaultValue; // App.config bozuksa oyun yine de açılsın
        }
    }

    private static int ReadNumber(string key, int defaultValue) =>
        int.TryParse(ReadText(key, ""), out int number) ? number : defaultValue;
}
