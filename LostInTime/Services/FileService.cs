using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using LostInTime.Models;

namespace LostInTime.Services;

/// <summary>
/// Bütün dosya okuma/yazma işlemlerinin merkezi: Settings.txt, GameLog.txt,
/// Puzzles.json ve SaveGame.json. Dosya yoksa veya bozuksa oyun çökmez, varsayılana döner.
/// </summary>
public static class FileService
{
    /// <summary>Oyunun veri klasörü (exe'nin yanındaki Data). Testler burayı geçici klasöre çevirir.</summary>
    public static string DataFolder { get; set; } = Path.Combine(AppContext.BaseDirectory, "Data");

    public static string SettingsPath => Path.Combine(DataFolder, "Settings.txt");
    public static string GameLogPath => Path.Combine(DataFolder, "GameLog.txt");
    public static string PuzzlesPath => Path.Combine(DataFolder, "Puzzles.json");
    public static string SaveGamePath => Path.Combine(DataFolder, "SaveGame.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        // Türkçe karakterler \u0131 gibi kodlar yerine okunabilir yazılsın
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>Data klasörünü ve eksik dosyaları oluşturur.</summary>
    public static void EnsureDataFiles()
    {
        Directory.CreateDirectory(DataFolder);

        if (!File.Exists(SettingsPath))
            SaveSettings(new AppSettings());
        if (!File.Exists(GameLogPath))
            File.WriteAllText(GameLogPath, "# Tarih | Kullanıcı | Bölüm | Puan | Çözülen bulmaca | İpucu | Süre | Sonuç" + Environment.NewLine, Encoding.UTF8);
        if (!File.Exists(SaveGamePath))
            WriteTextSafely(SaveGamePath, "[]");
        if (!File.Exists(PuzzlesPath))
            WriteTextSafely(PuzzlesPath, ReadEmbeddedPuzzles());
    }

    // ---------------------------------------------------------------- Settings.txt

    /// <summary>"Anahtar=Değer" satırlarını okur. Hatalı satırlar atlanır.</summary>
    public static AppSettings LoadSettings()
    {
        var settings = new AppSettings();
        try
        {
            if (!File.Exists(SettingsPath))
                return settings;

            foreach (string line in File.ReadAllLines(SettingsPath, Encoding.UTF8))
            {
                string[] parts = line.Split('=', 2);
                if (line.StartsWith('#') || parts.Length != 2)
                    continue;

                string value = parts[1].Trim();
                switch (parts[0].Trim())
                {
                    case "SesSeviyesi":
                        if (int.TryParse(value, out int volume))
                            settings.Volume = Math.Clamp(volume, 0, 100);
                        break;
                    case "Muzik":
                        settings.MusicEnabled = value == "Acik";
                        break;
                    case "Tema":
                        settings.Theme = value;
                        break;
                    case "Bildirimler":
                        settings.NotificationsEnabled = value == "Acik";
                        break;
                }
            }
        }
        catch (Exception ex) when (IsFileError(ex))
        {
            // Dosya o an okunamıyorsa varsayılan ayarlarla devam edilir.
        }
        return settings;
    }

    public static void SaveSettings(AppSettings settings)
    {
        string text = string.Join(Environment.NewLine,
            "# LOST IN TIME - Kullanıcı ayarları",
            $"SesSeviyesi={settings.Volume}",
            $"Muzik={(settings.MusicEnabled ? "Acik" : "Kapali")}",
            $"Tema={settings.Theme}",
            $"Bildirimler={(settings.NotificationsEnabled ? "Acik" : "Kapali")}") + Environment.NewLine;
        WriteTextSafely(SettingsPath, text);
    }

    // ---------------------------------------------------------------- GameLog.txt

    /// <summary>Biten oyunu günlük dosyasının sonuna bir satır olarak ekler.</summary>
    public static void AppendGameLog(GameResult result)
    {
        string line = string.Join(" | ",
            DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
            result.User.Username,
            result.Level.LevelName,
            $"{result.TotalScore} puan",
            $"{result.SolvedCount}/{result.PuzzleCount} bulmaca",
            $"{result.HintCount} ipucu",
            $"{result.DurationSeconds} sn",
            result.IsPassed ? "Tamamlandı" : "Başarısız");
        File.AppendAllText(GameLogPath, line + Environment.NewLine, Encoding.UTF8);
    }

    // ---------------------------------------------------------------- Puzzles.json

    /// <summary>Bulmacaları JSON dosyasından okur. Dosya bozuksa gömülü kopya kullanılır.</summary>
    public static List<PuzzleDefinition> LoadPuzzles()
    {
        try
        {
            return ParsePuzzles(File.ReadAllText(PuzzlesPath, Encoding.UTF8));
        }
        catch (Exception ex) when (ex is JsonException || IsFileError(ex))
        {
            return ParsePuzzles(ReadEmbeddedPuzzles());
        }
    }

    private static List<PuzzleDefinition> ParsePuzzles(string json)
    {
        List<PuzzleDefinition> puzzles = JsonSerializer.Deserialize<List<PuzzleDefinition>>(json, JsonOptions) ?? new();
        return puzzles.Where(p => p is not null && p.IsValid()).ToList();
    }

    /// <summary>Program dosyasının (exe) içine gömülü bulmaca dosyasını okur.</summary>
    private static string ReadEmbeddedPuzzles()
    {
        using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Puzzles.json");
        if (stream is null)
            return "[]";
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    // ---------------------------------------------------------------- SaveGame.json

    /// <summary>Oyuncunun yarım kalan oyununu getirir; yoksa null döner.</summary>
    public static SaveGame? LoadSave(User user)
    {
        try
        {
            return LoadAllSaves().FirstOrDefault(save => BelongsTo(save, user));
        }
        catch (Exception ex) when (IsFileError(ex))
        {
            return null;
        }
    }

    /// <summary>Oyuncunun kaydını yazar (varsa eskisinin yerine). Diğer oyuncuların kayıtları korunur.</summary>
    public static void StoreSave(User user, SaveGame save)
    {
        List<SaveGame> saves = LoadAllSaves();
        saves.RemoveAll(s => BelongsTo(s, user));
        saves.Add(save);
        WriteTextSafely(SaveGamePath, JsonSerializer.Serialize(saves, JsonOptions));
    }

    public static void DeleteSave(User user)
    {
        List<SaveGame> saves = LoadAllSaves();
        if (saves.RemoveAll(s => BelongsTo(s, user)) > 0)
            WriteTextSafely(SaveGamePath, JsonSerializer.Serialize(saves, JsonOptions));
    }

    /// <summary>Eski sürümün kayıtlarını yedekler ve dosyayı boşaltır (yeni kurallarla açılamazlar).</summary>
    public static void BackupAndClearSaves()
    {
        if (File.Exists(SaveGamePath))
            File.Copy(SaveGamePath, Path.Combine(DataFolder, "SaveGame_surum1_yedek.json"), overwrite: true);
        WriteTextSafely(SaveGamePath, "[]");
    }

    // Kullanıcı adı da karşılaştırılır: veritabanı silinip yeniden oluşturulursa
    // aynı UserId başka bir oyuncuya verilebilir.
    private static bool BelongsTo(SaveGame save, User user) =>
        save.UserId == user.UserId &&
        string.Equals(save.Username, user.Username, StringComparison.OrdinalIgnoreCase);

    // Dosya kilitliyse hata bilerek yukarı iletilir. Boş liste dönseydi, ardından gelen yazma
    // işlemi diğer oyuncuların kayıtlarını silerdi.
    private static List<SaveGame> LoadAllSaves()
    {
        if (!File.Exists(SaveGamePath))
            return new List<SaveGame>();
        string json = File.ReadAllText(SaveGamePath, Encoding.UTF8);
        try
        {
            var saves = JsonSerializer.Deserialize<List<SaveGame>>(json, JsonOptions) ?? new();
            saves.RemoveAll(s => s is null);
            return saves;
        }
        catch (JsonException)
        {
            return new List<SaveGame>(); // bozuk kayıt dosyası oyunu durdurmasın
        }
    }

    // ---------------------------------------------------------------- Ortak metotlar

    /// <summary>Dosya kilitli, salt okunur veya disk dolu gibi beklenebilecek dosya hataları.</summary>
    public static bool IsFileError(Exception ex) => ex is IOException or UnauthorizedAccessException;

    /// <summary>
    /// Önce geçici dosyaya yazar, sonra asıl dosyanın yerine koyar.
    /// Böylece yazma sırasında program kapanırsa eski dosya bozulmaz.
    /// </summary>
    private static void WriteTextSafely(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temporaryPath = path + ".tmp";
        File.WriteAllText(temporaryPath, text, Encoding.UTF8);
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                File.Move(temporaryPath, path, overwrite: true);
                return;
            }
            catch (Exception ex) when (IsFileError(ex) && attempt < 4)
            {
                Thread.Sleep(40); // OneDrive veya antivirüs dosyayı bir an kilitlemiş olabilir
            }
        }
    }
}
