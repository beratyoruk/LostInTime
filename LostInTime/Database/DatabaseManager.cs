using System.Globalization;
using System.Text.Json;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;
using Microsoft.Data.Sqlite;

namespace LostInTime.Database;

/// <summary>
/// SQLite bağlantısının tek merkezi. Veritabanı dosyasını ve tabloları oluşturur,
/// başlangıç verilerini ekler ve servislere kısa sorgu metotları sunar.
/// Formlar bu sınıfı doğrudan kullanmaz; her zaman bir servis üzerinden geçer.
/// </summary>
public static class DatabaseManager
{
    // SQLite'ta tarih türü olmadığı için tarihler bu biçimde metin olarak saklanır.
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    // Tabloların sürümü. 1: soru-cevaplı ilk oyun, 2: bulmacalı oyun.
    private const long SchemaVersion = 2;

    public static string DatabasePath => Path.Combine(FileService.DataFolder, AppConfig.DatabaseFileName);

    /// <summary>1. sürümden geçerken eski veritabanının kopyalandığı dosya.</summary>
    public static string BackupPath => Path.ChangeExtension(DatabasePath, null) + "_surum1_yedek.db";

    /// <summary>Yeni bir bağlantı açar. Çağıran yer "using" ile kapatmalıdır.</summary>
    public static SqliteConnection OpenConnection() => OpenConnection(DatabasePath);

    private static SqliteConnection OpenConnection(string path)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true // tablolar arası ilişkiler denetlensin
        };
        var connection = new SqliteConnection(builder.ConnectionString);
        connection.Open();
        // Sorgularda kullanılabilen kendi fonksiyonumuz: WHERE IsSameName(Username, @name)
        connection.CreateFunction("IsSameName", (string first, string second) => IsSameName(first, second), isDeterministic: true);
        return connection;
    }

    /// <summary>
    /// İki kullanıcı adı, büyük/küçük harf farkı sayılmazsa aynı mı? SQLite'ın NOCASE karşılaştırması yalnızca
    /// A-Z harflerini eşitler; "Ömer" ile "ömer" ayrı ad sayılırdı. Önce Türkçe kurala (I-ı, İ-i), sonra
    /// İngilizce kurala (I-i) bakılır; böylece "ALI" yazan "ali" de hesabına girebilir.
    /// </summary>
    private static bool IsSameName(string first, string second)
    {
        CultureInfo turkish = CultureInfo.GetCultureInfo("tr-TR");
        return first.ToLower(turkish) == second.ToLower(turkish)
            || string.Equals(first, second, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Program açılırken bir kez çağrılır: tabloları ve başlangıç verilerini hazırlar.</summary>
    public static void Initialize()
    {
        FileService.EnsureDataFiles();

        using var connection = OpenConnection();
        bool isOldVersion = IsOldVersion(connection);
        if (isOldVersion)
            BackupOldVersion(connection);

        using (var transaction = connection.BeginTransaction())
        {
            if (isOldVersion)
                RemoveOldGameTables(connection, transaction);
            CreateTables(connection, transaction);
            SeedLevels(connection, transaction);
            SyncPuzzles(connection, transaction);
            CreateMissingProgress(connection, transaction);
            Execute(connection, transaction, $"PRAGMA user_version = {SchemaVersion}");
            transaction.Commit();
        }
    }

    // ---------------------------------------------------------------- Eski sürümden geçiş

    private static bool IsOldVersion(SqliteConnection connection)
    {
        bool hasTables = (long)Scalar(connection, null,
            "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Users'")! > 0;
        return hasTables && (long)Scalar(connection, null, "PRAGMA user_version")! < SchemaVersion;
    }

    /// <summary>Hiçbir veri kaybolmasın diye geçişten önce veritabanının ve kayıt dosyasının kopyası alınır.</summary>
    private static void BackupOldVersion(SqliteConnection connection)
    {
        using (SqliteConnection backup = OpenConnection(BackupPath))
        {
            connection.BackupDatabase(backup);
            SqliteConnection.ClearPool(backup);
        }
        FileService.BackupAndClearSaves();
    }

    /// <summary>
    /// Soru-cevaplı oyunun tabloları kaldırılır; kullanıcı hesapları aynen kalır.
    /// Eski puanlar başka kurallarla ve başka bölümlerde kazanıldığı için yeni oyuna taşınmaz.
    /// </summary>
    private static void RemoveOldGameTables(SqliteConnection connection, SqliteTransaction transaction) =>
        Execute(connection, transaction, @"
            DROP TABLE IF EXISTS UserAchievements;
            DROP TABLE IF EXISTS UserProgress;
            DROP TABLE IF EXISTS Scores;
            DROP TABLE IF EXISTS Questions;
            DROP TABLE IF EXISTS Levels;");

    // ---------------------------------------------------------------- Tablolar ve başlangıç verileri

    private static void CreateTables(SqliteConnection connection, SqliteTransaction transaction)
    {
        const string sql = @"
            CREATE TABLE IF NOT EXISTS Users (
                UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
                Username     TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Email        TEXT NOT NULL,
                PasswordHash TEXT NOT NULL,
                CreatedAt    TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Levels (
                LevelId          INTEGER PRIMARY KEY,
                LevelName        TEXT NOT NULL,
                Description      TEXT,
                Difficulty       TEXT,
                RequiredScore    INTEGER,
                IsActive         INTEGER,
                TimeLimitSeconds INTEGER NOT NULL,
                PartName         TEXT NOT NULL,
                StoryIntro       TEXT NOT NULL,
                StoryOutro       TEXT NOT NULL,
                SceneName        TEXT NOT NULL
            );
            CREATE TABLE IF NOT EXISTS Puzzles (
                PuzzleId    INTEGER PRIMARY KEY AUTOINCREMENT,
                LevelId     INTEGER NOT NULL REFERENCES Levels(LevelId),
                StageNumber INTEGER NOT NULL,
                Type        TEXT NOT NULL,
                Title       TEXT NOT NULL,
                Instruction TEXT NOT NULL,
                Point       INTEGER NOT NULL,
                FastSeconds INTEGER NOT NULL,
                Data        TEXT NOT NULL,
                UNIQUE (LevelId, StageNumber)
            );
            CREATE TABLE IF NOT EXISTS Scores (
                ScoreId         INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId          INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
                LevelId         INTEGER NOT NULL REFERENCES Levels(LevelId),
                Score           INTEGER NOT NULL,
                SolvedCount     INTEGER NOT NULL,
                HintCount       INTEGER NOT NULL,
                DurationSeconds INTEGER NOT NULL,
                PlayedAt        TEXT NOT NULL,
                IsCompleted     INTEGER NOT NULL
            );
            CREATE TABLE IF NOT EXISTS UserProgress (
                ProgressId   INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId       INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
                LevelId      INTEGER NOT NULL REFERENCES Levels(LevelId),
                IsUnlocked   INTEGER NOT NULL,
                IsCompleted  INTEGER NOT NULL,
                BestScore    INTEGER NOT NULL,
                LastPlayedAt TEXT,
                UNIQUE (UserId, LevelId)
            );
            CREATE TABLE IF NOT EXISTS UserAchievements (
                UserId          INTEGER NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
                AchievementCode TEXT NOT NULL,
                EarnedAt        TEXT NOT NULL,
                PRIMARY KEY (UserId, AchievementCode)
            );
            CREATE INDEX IF NOT EXISTS IX_Scores_User ON Scores (UserId, PlayedAt);";
        Execute(connection, transaction, sql);
    }

    /// <summary>Beş bölümü ekler. "OR IGNORE" sayesinde sonraki açılışlarda tekrar eklenmez.</summary>
    private static void SeedLevels(SqliteConnection connection, SqliteTransaction transaction)
    {
        var levels = new[]
        {
            new Level
            {
                LevelId = 1, LevelName = "Kayıp Kütüphane", Difficulty = "Kolay",
                Description = "Boşlukta yüzen kitap adaları. Fısıldayan kitapların sırasını hatırla, köprüleri kur.",
                RequiredScore = 700, TimeLimitSeconds = 240, PartName = "Zaman Kristali", SceneName = "Library",
                StoryIntro = "Zaman makinesi parçalandı ve Tik gözlerini boşlukta yüzen bir kütüphanede açtı. " +
                             "Adaların arasında köprü yok, ama kitaplar bir melodi fısıldıyor. Melodiyi hatırlayana " +
                             "uçup yol oluyorlar.",
                StoryOutro = "Son melodi bitince raflar titredi ve portal açıldı. Eski bir kitabın sayfaları arasında " +
                             "parlayan Zaman Kristali artık Tik'in elinde!"
            },
            new Level
            {
                LevelId = 2, LevelName = "Zaman Küpü", Difficulty = "Orta",
                Description = "Tik dev bir küpün içinde hapis! Enerji yolunu kur, duvarlarda yürü, küpten kaç.",
                RequiredScore = 700, TimeLimitSeconds = 270, PartName = "Boyut Anahtarı", SceneName = "Cube",
                StoryIntro = "Kristalin ışığı Tik'i penceresi, kapısı olmayan bir küpün içine bıraktı. Burada " +
                             "yerçekimi sabit değil: enerji hangi duvara akarsa orası zemin oluyor. Çıkış kapısı " +
                             "ise en uzak duvarda.",
                StoryOutro = "Kapı son enerjiyle dönerek açıldı ve küp sustu. Tik dışarı atladığında elinde " +
                             "duvarları zemine çeviren Boyut Anahtarı vardı."
            },
            new Level
            {
                LevelId = 3, LevelName = "Geleceğin Laboratuvarı", Difficulty = "Orta",
                Description = "Neon platformlar ve bir lazer. Aynaları çevir, ışını enerji kürelerine ulaştır.",
                RequiredScore = 700, TimeLimitSeconds = 270, PartName = "Enerji Çekirdeği", SceneName = "Lab",
                StoryIntro = "Boyut Anahtarı, yüzyıllar sonrasına ait terk edilmiş bir laboratuvarın kapısını açtı. " +
                             "Reaktörü soğumuş, köprüleri sönmüş. Yalnızca bir lazer hâlâ çalışıyor. Işığı doğru " +
                             "yere gönderirsek her şey yeniden uyanabilir.",
                StoryOutro = "Küreler aynı anda parladı, reaktör uğuldayarak uyandı. Mavi ışıklar saçan Enerji " +
                             "Çekirdeği güvende."
            },
            new Level
            {
                LevelId = 4, LevelName = "Unutulmuş Tapınak", Difficulty = "Zor",
                Description = "Kumların altında mühürlü odalar. Taş blokları mühürlerin üzerine it, kapıları aç.",
                RequiredScore = 700, TimeLimitSeconds = 420, PartName = "Altın Zaman Çarkı", SceneName = "Temple",
                StoryIntro = "Çekirdeğin ısısı kumları eritti ve bin yıldır uyuyan bir tapınak ortaya çıktı. " +
                             "Kapıları güçle değil akılla açılıyor: her mührün üzerinde bir taş olmalı. " +
                             "Taşlar ağır, Tik onları çekemez, yalnızca itebilir.",
                StoryOutro = "Üçüncü mühür de yerine oturdu. Kum bir şelale gibi aktı ve tapınağın kalbindeki " +
                             "Altın Zaman Çarkı göründü. Geriye tek bir durak kaldı."
            },
            new Level
            {
                LevelId = 5, LevelName = "Saat Kulesi", Difficulty = "Zor",
                Description = "Bulutların üstünde durmuş dev bir saat. Dişlileri tak, zamanı yeniden başlat.",
                RequiredScore = 700, TimeLimitSeconds = 360, PartName = "Zamanın Kalbi", SceneName = "Tower",
                StoryIntro = "Bütün parçalar Tik'i buraya, bulutların üstündeki Saat Kulesi'ne getirdi. Zaman tam " +
                             "burada durmuş: büyük saatin dişlileri dağılmış. Mekanizmayı onarırsa zaman yeniden " +
                             "akacak ve Tik evine dönebilecek.",
                StoryOutro = "Son dişli yerine oturdu, akrep ve yelkovan yeniden dönmeye başladı. Zaman makinesi " +
                             "tamamlandı ve Tik ait olduğu zamana döndü. Yolculuk tamamlandı!"
            }
        };

        foreach (Level level in levels)
        {
            Execute(connection, transaction, @"
                INSERT OR IGNORE INTO Levels
                    (LevelId, LevelName, Description, Difficulty, RequiredScore, IsActive,
                     TimeLimitSeconds, PartName, StoryIntro, StoryOutro, SceneName)
                VALUES (@id, @name, @description, @difficulty, @required, 1,
                        @time, @part, @intro, @outro, @scene)",
                ("@id", level.LevelId), ("@name", level.LevelName), ("@description", level.Description),
                ("@difficulty", level.Difficulty), ("@required", level.RequiredScore),
                ("@time", level.TimeLimitSeconds), ("@part", level.PartName),
                ("@intro", level.StoryIntro), ("@outro", level.StoryOutro), ("@scene", level.SceneName));
        }
    }

    /// <summary>
    /// Puzzles.json içindeki bulmacaları Puzzles tablosuna aktarır. Aynı bölümün aynı sırasındaki
    /// bulmaca ikinci kez eklenmez, dosyada değiştirildiyse güncellenir.
    /// </summary>
    private static void SyncPuzzles(SqliteConnection connection, SqliteTransaction transaction)
    {
        foreach (PuzzleDefinition puzzle in FileService.LoadPuzzles())
        {
            Execute(connection, transaction, @"
                INSERT INTO Puzzles (LevelId, StageNumber, Type, Title, Instruction, Point, FastSeconds, Data)
                SELECT @level, @stage, @type, @title, @instruction, @point, @fast, @data
                WHERE EXISTS (SELECT 1 FROM Levels WHERE LevelId = @level)
                ON CONFLICT (LevelId, StageNumber) DO UPDATE SET
                    Type = excluded.Type, Title = excluded.Title, Instruction = excluded.Instruction,
                    Point = excluded.Point, FastSeconds = excluded.FastSeconds, Data = excluded.Data",
                ("@level", puzzle.LevelId), ("@stage", puzzle.StageNumber), ("@type", puzzle.Type),
                ("@title", puzzle.Title), ("@instruction", puzzle.Instruction), ("@point", puzzle.Point),
                ("@fast", puzzle.FastSeconds), ("@data", JsonSerializer.Serialize(puzzle.Data)));
        }
    }

    /// <summary>Her kullanıcının her bölüm için bir ilerleme satırı olsun; ilk bölüm açık başlar.</summary>
    private static void CreateMissingProgress(SqliteConnection connection, SqliteTransaction transaction) =>
        Execute(connection, transaction, @"
            INSERT OR IGNORE INTO UserProgress (UserId, LevelId, IsUnlocked, IsCompleted, BestScore)
            SELECT u.UserId, l.LevelId, CASE WHEN l.LevelId = 1 THEN 1 ELSE 0 END, 0, 0
            FROM Users u CROSS JOIN Levels l");

    // ---------------------------------------------------------------- Ortak sorgu metotları

    /// <summary>
    /// Parametreli komut oluşturur. Değerler SQL metnine eklenmez, parametre olarak
    /// gönderilir; SQL Injection saldırılarını önleyen kısım budur.
    /// </summary>
    private static SqliteCommand CreateCommand(SqliteConnection connection, SqliteTransaction? transaction,
        string sql, (string Name, object? Value)[] parameters)
    {
        SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return command;
    }

    /// <summary>INSERT / UPDATE / DELETE çalıştırır (açık bir bağlantı ve transaction içinde).</summary>
    public static int Execute(SqliteConnection connection, SqliteTransaction? transaction,
        string sql, params (string Name, object? Value)[] parameters)
    {
        using SqliteCommand command = CreateCommand(connection, transaction, sql, parameters);
        return command.ExecuteNonQuery();
    }

    /// <summary>Tek bir değer döndüren sorgular için (COUNT, MAX, last_insert_rowid...).</summary>
    public static object? Scalar(SqliteConnection connection, SqliteTransaction? transaction,
        string sql, params (string Name, object? Value)[] parameters)
    {
        using SqliteCommand command = CreateCommand(connection, transaction, sql, parameters);
        return command.ExecuteScalar();
    }

    /// <summary>SELECT çalıştırır; her satırı "map" fonksiyonuyla bir nesneye çevirip liste döndürür.</summary>
    public static List<T> Query<T>(string sql, Func<SqliteDataReader, T> map,
        params (string Name, object? Value)[] parameters)
    {
        using SqliteConnection connection = OpenConnection();
        using SqliteCommand command = CreateCommand(connection, null, sql, parameters);
        using SqliteDataReader reader = command.ExecuteReader();

        var rows = new List<T>();
        while (reader.Read())
            rows.Add(map(reader));
        return rows;
    }

    // ---------------------------------------------------------------- Tarih dönüşümleri

    public static string ToDbDate(DateTime date) =>
        date.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture);

    public static DateTime FromDbDate(string text) =>
        DateTime.TryParseExact(text, DateFormat, System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out DateTime date) ? date : DateTime.MinValue;
}
