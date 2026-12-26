namespace LostInTime.Models;

/// <summary>Settings.txt dosyasında saklanan ayarlar.</summary>
public class AppSettings
{
    /// <summary>Ses seviyesi, 0 - 100 arası.</summary>
    public int Volume { get; set; } = 60;

    public bool MusicEnabled { get; set; } = true;
    public string Theme { get; set; } = "Neon Gece";

    /// <summary>Başarım bildirimleri ve "süre azalıyor" uyarı sesi.</summary>
    public bool NotificationsEnabled { get; set; } = true;
}
