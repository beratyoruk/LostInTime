using LostInTime.Database;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;
using Microsoft.Data.Sqlite;

namespace LostInTime.Tests;

/// <summary>Kayıt, giriş ve şifre güvenliği.</summary>
public class AuthenticationTests : TestBase
{
    [Fact]
    public void Yeni_kullanici_kaydolup_giris_yapabilir()
    {
        Assert.Null(Authentication.Register("Berat", "berat@test.com", Password, Password));
        User? user = Authentication.Login("Berat", Password);
        Assert.NotNull(user);
        Assert.Equal("berat@test.com", user.Email);
    }

    [Fact]
    public void Ayni_kullanici_adi_ikinci_kez_alinamaz()
    {
        CreateUser("tekrar");
        Assert.Equal("Bu kullanıcı adı zaten alınmış.", Authentication.Register("tekrar", "x@test.com", Password, Password));
        Assert.Equal("Bu kullanıcı adı zaten alınmış.", Authentication.Register("TEKRAR", "x@test.com", Password, Password));
    }

    [Theory]
    [InlineData("Ömer", "ömer")]
    [InlineData("ŞULE", "şule")]
    [InlineData("Çağla", "ÇAĞLA")]
    [InlineData("Işıl", "IŞIL")]
    [InlineData("İrem", "irem")]
    [InlineData("Berat", "BERAT")]
    [InlineData("Ali", "ALI")] // İngilizce klavyeyle yazılan büyük I da kabul edilir
    public void Kullanici_adinda_buyuk_kucuk_harf_farki_yoktur(string name, string otherCase)
    {
        User user = CreateUser(name);
        Assert.Equal(user.UserId, Authentication.Login(otherCase, Password)?.UserId);
        Assert.Equal("Bu kullanıcı adı zaten alınmış.", Authentication.Register(otherCase, "x@test.com", Password, Password));
    }

    [Fact]
    public void Farkli_adlar_ayni_sayilmaz()
    {
        CreateUser("Nazlı");
        Assert.Null(Authentication.Login("Nazli", Password));
        Assert.NotEqual(CreateUser("Nazli").UserId, Authentication.Login("nazlı", Password)!.UserId);
    }

    [Fact]
    public void Onceden_ayri_acilmis_benzer_adli_hesaplara_girilebilir()
    {
        const string otherPassword = "Baska1234!";
        User first = CreateUser("Ömer");
        using (SqliteConnection connection = DatabaseManager.OpenConnection())
            DatabaseManager.Execute(connection, null,
                "INSERT INTO Users (Username, Email, PasswordHash, CreatedAt) VALUES ('ömer', 'x@test.com', @hash, '')",
                ("@hash", PasswordHelper.HashPassword(otherPassword)));

        Assert.Equal(first.UserId, Authentication.Login("Ömer", Password)!.UserId);
        User second = Authentication.Login("ömer", otherPassword)!;
        Assert.Equal("ömer", second.Username);
        Assert.NotEqual(first.UserId, second.UserId);
        Assert.Null(Authentication.Login("ömer", "yanlisSifre"));
    }

    [Fact]
    public void Yanlis_sifre_ve_olmayan_kullanici_reddedilir()
    {
        CreateUser();
        Assert.Null(Authentication.Login("oyuncu", "yanlisSifre"));
        Assert.Null(Authentication.Login("kimse", Password));
    }

    [Theory]
    [InlineData("", "a@b.com", Password, Password)]                 // boş alan
    [InlineData("ab", "a@b.com", Password, Password)]               // kısa kullanıcı adı
    [InlineData("kötü ad!", "a@b.com", Password, Password)]         // geçersiz karakter
    [InlineData("gecerli", "a@b", Password, Password)]              // hatalı e-posta
    [InlineData("gecerli", "a b@c.com", Password, Password)]
    [InlineData("gecerli", "a@b.com", "kisa", "kisa")]              // kısa şifre
    [InlineData("gecerli", "a@b.com", Password, "BaskaSifre1")]     // eşleşmeyen şifre
    public void Hatali_kayit_bilgileri_reddedilir(string name, string email, string password, string repeat)
    {
        Assert.NotNull(Authentication.Register(name, email, password, repeat));
        Assert.Null(Authentication.Login(name, password));
    }

    [Fact]
    public void Sifre_duz_metin_saklanmaz_ve_her_ozet_farklidir()
    {
        CreateUser("bir");
        CreateUser("iki");
        List<string> hashes = DatabaseManager.Query("SELECT PasswordHash FROM Users", r => r.GetString(0));
        Assert.All(hashes, hash => Assert.StartsWith("PBKDF2$", hash));
        Assert.All(hashes, hash => Assert.DoesNotContain(Password, hash));
        Assert.Equal(2, hashes.Distinct().Count());
        Assert.False(PasswordHelper.VerifyPassword(Password, "bozuk-kayit"));
    }

    [Fact]
    public void Sql_injection_denemesi_giris_yaptirmaz()
    {
        CreateUser();
        Assert.Null(Authentication.Login("' OR '1'='1", "' OR '1'='1"));
        Assert.Null(Authentication.Login("oyuncu'; DROP TABLE Users; --", Password));
        Assert.NotNull(Authentication.Login("oyuncu", Password));
    }
}

/// <summary>Başlangıç verileri, dosyalar ve eski sürümden geçiş.</summary>
public class DataTests : TestBase
{
    [Fact]
    public void Ilk_acilista_dosyalar_ve_baslangic_verileri_olusur()
    {
        foreach (string name in new[] { "lostintime.db", "Settings.txt", "GameLog.txt", "Puzzles.json", "SaveGame.json" })
            Assert.True(File.Exists(Path.Combine(DataFolder, name)), name);
        Assert.Equal(new[] { "Kayıp Kütüphane", "Zaman Küpü", "Geleceğin Laboratuvarı", "Unutulmuş Tapınak", "Saat Kulesi" },
            Levels.GetLevels().Select(l => l.LevelName));
        Assert.All(Levels.GetLevels(), level =>
        {
            List<PuzzleDefinition> puzzles = GameService.LoadPuzzles(level.LevelId);
            Assert.Equal(new[] { 1, 2, 3 }, puzzles.Select(p => p.StageNumber));
            Assert.Equal(new[] { 100, 150, 200 }, puzzles.Select(p => p.Point));
            Assert.True(puzzles.Sum(p => p.FastSeconds) < level.TimeLimitSeconds);
        });
    }

    [Fact]
    public void Yeniden_acilista_veriler_tekrar_eklenmez()
    {
        long Count(string table) => DatabaseManager.Query($"SELECT COUNT(*) FROM {table}", r => r.GetInt64(0)).Single();
        RestartApplication();
        RestartApplication();
        Assert.Equal(5, Count("Levels"));
        Assert.Equal(15, Count("Puzzles"));
    }

    [Fact]
    public void Bozuk_veya_silinmis_dosyalar_oyunu_durdurmaz()
    {
        User user = CreateUser();
        File.WriteAllText(FileService.PuzzlesPath, "{ bozuk json");
        File.WriteAllText(FileService.SaveGamePath, "bozuk");
        File.WriteAllText(FileService.SettingsPath, "SesSeviyesi=abc\n???\nTema");
        RestartApplication();
        Assert.Equal(60, FileService.LoadSettings().Volume);
        Assert.Null(Game.ResumeGame(user));
        Assert.Equal(3, Start(user, 1).Puzzles.Count);

        foreach (string path in new[] { FileService.PuzzlesPath, FileService.SaveGamePath, FileService.SettingsPath, FileService.GameLogPath })
            File.Delete(path);
        RestartApplication();
        Assert.True(File.Exists(FileService.PuzzlesPath));
        Assert.Equal(15, FileService.LoadPuzzles().Count);
    }

    [Fact]
    public void Ayarlar_kaydedilip_ayni_sekilde_okunur()
    {
        FileService.SaveSettings(new AppSettings { Volume = 25, MusicEnabled = false, NotificationsEnabled = false, Theme = "Antik Altın" });
        AppSettings loaded = FileService.LoadSettings();
        Assert.Equal((25, false, false, "Antik Altın"),
            (loaded.Volume, loaded.MusicEnabled, loaded.NotificationsEnabled, loaded.Theme));
    }

    [Fact]
    public void Soru_cevapli_eski_surumden_hesaplar_korunarak_gecilir()
    {
        User user = CreateUser("eskiOyuncu");
        // Birinci sürümün tablolarını taklit et
        using (SqliteConnection connection = DatabaseManager.OpenConnection())
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText = @"
                PRAGMA foreign_keys = OFF;
                DROP TABLE UserAchievements; DROP TABLE UserProgress; DROP TABLE Scores; DROP TABLE Puzzles; DROP TABLE Levels;
                CREATE TABLE Levels (LevelId INTEGER PRIMARY KEY, LevelName TEXT, BackgroundImage TEXT);
                CREATE TABLE Questions (QuestionId INTEGER PRIMARY KEY, LevelId INTEGER, QuestionText TEXT);
                CREATE TABLE Scores (ScoreId INTEGER PRIMARY KEY, UserId INTEGER, Score INTEGER, CorrectCount INTEGER, WrongCount INTEGER);
                CREATE TABLE UserProgress (ProgressId INTEGER PRIMARY KEY, UserId INTEGER, LevelId INTEGER, IsUnlocked INTEGER);
                CREATE TABLE UserAchievements (UserId INTEGER, AchievementCode TEXT);
                INSERT INTO Levels VALUES (1, 'Kayıp Kütüphane', 'x.png');
                INSERT INTO Scores VALUES (1, 1, 640, 5, 3);
                PRAGMA user_version = 0;";
            command.ExecuteNonQuery();
        }
        File.WriteAllText(FileService.SaveGamePath, "[{\"UserId\":1,\"Username\":\"eskiOyuncu\",\"LevelId\":1,\"CurrentIndex\":2}]");
        RestartApplication();

        User? again = Authentication.Login("eskiOyuncu", Password);
        Assert.Equal(user.UserId, again!.UserId);
        Assert.True(Levels.IsUnlocked(user.UserId, 1));
        Assert.Equal(5, Levels.GetProgress(user.UserId).Count);
        Assert.Empty(Scores.GetHistory(user.UserId));
        Assert.Null(Game.ResumeGame(again));
        Assert.True(Play(again, 1).IsPassed);

        // Eski puanlar silinmedi, yedekte duruyor
        Assert.True(File.Exists(Path.Combine(DataFolder, "SaveGame_surum1_yedek.json")));
        using var backup = new SqliteConnection($"Data Source={DatabaseManager.BackupPath};Pooling=False");
        backup.Open();
        using SqliteCommand query = backup.CreateCommand();
        query.CommandText = "SELECT Score FROM Scores";
        Assert.Equal(640L, query.ExecuteScalar());
    }
}

/// <summary>Puan, pil, seviye kilidi ve kayıtlı oyun kuralları.</summary>
public class GameTests : TestBase
{
    [Theory]
    [InlineData(34, 150)]   // hedef süreden hızlı: +50
    [InlineData(35, 150)]   // tam sınırda: bonus var
    [InlineData(35.1, 100)] // geç: yalnızca bulmacanın puanı
    public void Hiz_bonusu_hedef_sureden_once_cozunce_verilir(double seconds, int expectedScore)
    {
        GameSession session = Start(CreateUser(), 1);
        Game.SpendTime(session, seconds);
        StageResult result = Game.SolveStage(session);
        Assert.Equal((expectedScore, 1, 0.0), (session.Score, session.StageIndex, session.StageSeconds));
        Assert.Equal(100, result.EarnedPoints);
        Assert.True(result.IsSaved);
    }

    [Fact]
    public void Ipucu_ve_hata_puan_degil_pil_goturur()
    {
        GameSession session = Start(CreateUser(), 1);
        Assert.Equal(240, session.RemainingSeconds);
        Assert.True(Game.UseHint(session));
        Game.AddMistake(session);
        Assert.Equal((210.0, 1, 1, 0), (session.RemainingSeconds, session.HintCount, session.MistakeCount, session.Score));

        // Pil ipucuna yetmiyorsa ipucu verilmez
        Game.SpendTime(session, 195);
        Assert.False(Game.CanUseHint(session));
        Assert.False(Game.UseHint(session));
        Assert.Equal(15, session.RemainingSeconds);
        Game.AddMistake(session);
        Game.AddMistake(session);
        Assert.True(session.IsBatteryEmpty);
    }

    [Fact]
    public void Baslangicta_yalnizca_birinci_bolum_aciktir()
    {
        User user = CreateUser();
        Assert.Equal(new[] { true, false, false, false, false }, Enumerable.Range(1, 5).Select(i => Levels.IsUnlocked(user.UserId, i)));
        Assert.Throws<InvalidOperationException>(() => Start(user, 2));
    }

    [Fact]
    public void Pil_biterse_kilit_acilmaz_ama_bolum_tekrar_oynanabilir()
    {
        User user = CreateUser();
        GameResult result = Play(user, 1, solved: 2);
        Assert.False(result.IsPassed);
        Assert.Null(result.NextLevel);
        Assert.Equal((250, 2, 3), (result.TotalScore, result.SolvedCount, result.PuzzleCount)); // tamamlama bonusu yok
        Assert.False(Levels.IsUnlocked(user.UserId, 2));
        Assert.True(Play(user, 1).IsPassed);
    }

    [Fact]
    public void Bolumler_sirayla_acilir_ve_bonus_eklenir()
    {
        User user = CreateUser();
        GameResult first = Play(user, 1, secondsPerPuzzle: 70);
        Assert.Equal((650, 200, 3, 210), (first.TotalScore, first.BonusScore, first.SolvedCount, first.DurationSeconds));
        for (int level = 2; level <= 5; level++)
        {
            Assert.True(Levels.IsUnlocked(user.UserId, level));
            GameResult result = Play(user, level, secondsPerPuzzle: 10); // üçü de hızlı
            Assert.Equal((800, 350), (result.TotalScore, result.BonusScore));
            Assert.Equal(level == 5 ? null : level + 1, result.NextLevel?.LevelId);
        }
        Assert.Equal(100, Statistics.GetStatistics(user.UserId).ProgressPercent);
    }

    [Fact]
    public void Kotu_tekrar_oyunu_rekoru_ve_tamamlanmayi_silmez()
    {
        User user = CreateUser();
        Play(user, 1, secondsPerPuzzle: 10);
        Play(user, 1, solved: 1);
        UserProgress progress = Levels.GetProgress(user.UserId)[1];
        Assert.True(progress.IsCompleted);
        Assert.Equal(800, progress.BestScore);
        Assert.True(Levels.IsUnlocked(user.UserId, 2));
    }

    [Fact]
    public void Yarim_kalan_oyun_yeniden_acilista_kaldigi_yerden_surer()
    {
        User user = CreateUser();
        GameSession session = Start(user, 1);
        Game.SpendTime(session, 20);
        Game.UseHint(session);
        Game.SolveStage(session);
        Game.SpendTime(session, 12.3);
        Game.SaveSession(session);
        RestartApplication();

        GameSession resumed = Game.ResumeGame(Authentication.Login("oyuncu", Password)!)!;
        Assert.Equal((1, 150, 50, 1, 1), (resumed.StageIndex, resumed.Score, resumed.BonusScore, resumed.FastSolveCount, resumed.HintCount));
        Assert.Equal(187.7, resumed.RemainingSeconds, 1);
        Assert.Equal((12.3, 32.3), (resumed.StageSeconds, resumed.PlayedSeconds));
    }

    [Fact]
    public void Biten_oyun_kaydi_silinir_ve_gunluge_yazilir()
    {
        User user = CreateUser();
        Play(user, 1, secondsPerPuzzle: 60, hints: 1);
        Assert.Null(FileService.LoadSave(user));
        Assert.Contains("oyuncu | Kayıp Kütüphane | 650 puan | 3/3 bulmaca | 1 ipucu | 180 sn | Tamamlandı",
            File.ReadAllText(FileService.GameLogPath));
    }

    [Fact]
    public void Oyuncularin_verileri_birbirine_karismaz()
    {
        User first = CreateUser("birinci");
        User second = CreateUser("ikinci");
        Play(first, 1);
        Start(first, 2);

        Assert.False(Levels.IsUnlocked(second.UserId, 2));
        Assert.Empty(Scores.GetHistory(second.UserId));
        Assert.Equal(0, Statistics.GetStatistics(second.UserId).TotalScore);
        Assert.Null(Game.ResumeGame(second));
        Assert.All(new AchievementService().GetAchievements(second.UserId), a => Assert.False(a.IsEarned));

        Start(second, 1); // ikinci oyuncunun kaydı birincininkini ezmemeli
        Assert.Equal(2, Game.ResumeGame(first)!.Level.LevelId);
    }

    [Fact]
    public void Istatistikler_ve_grafik_verileri_dogrudur()
    {
        User user = CreateUser();
        Assert.All(Statistics.GetBestScoresByLevel(user.UserId), row => Assert.Equal(0, row.BestScore));
        Assert.Empty(Statistics.GetRecentGames(user.UserId));

        Play(user, 1, solved: 1, secondsPerPuzzle: 50);
        Play(user, 1, secondsPerPuzzle: 10);
        PlayerStatistics statistics = Statistics.GetStatistics(user.UserId);
        Assert.Equal((2, 900, 800, 1, 4), (statistics.TotalGames, statistics.TotalScore, statistics.BestScore,
            statistics.CompletedLevels, statistics.SolvedCount));
        Assert.Equal((50, 20), (statistics.SuccessPercent, statistics.ProgressPercent)); // 1/2 oyun, 1/5 bölüm
        Assert.Equal(new[] { 800, 0, 0, 0, 0 }, Statistics.GetBestScoresByLevel(user.UserId).Select(r => r.BestScore));
        Assert.Equal(new[] { 100, 800 }, Statistics.GetRecentGames(user.UserId).Select(g => g.Points));
    }

    [Fact]
    public void Basarimlar_bir_kez_kazanilir()
    {
        User user = CreateUser();
        Assert.Equal(new[] { "first_step" }, Play(user, 1, solved: 1).NewAchievements.Select(a => a.Code));
        Assert.Equal(new[] { "level_1", "no_hint", "fast" }, Play(user, 1, secondsPerPuzzle: 10).NewAchievements.Select(a => a.Code));
        Assert.Empty(Play(user, 1, secondsPerPuzzle: 10).NewAchievements);
        Assert.Equal(new[] { "level_2" }, Play(user, 2, hints: 1, secondsPerPuzzle: 80).NewAchievements.Select(a => a.Code));
    }

    /// <summary>Başka bir programın (OneDrive, antivirüs, Not Defteri) dosyayı kilitlemesini taklit eder.</summary>
    private static FileStream Lock(string path) => new(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

    [Fact]
    public void Kayit_dosyasi_kilitliyken_oyun_surer_ve_diger_kayitlar_silinmez()
    {
        User first = CreateUser("birinci");
        User second = CreateUser("ikinci");
        Start(first, 1);
        GameSession session = Start(second, 1);

        using (Lock(FileService.SaveGamePath))
        {
            Assert.False(Game.SolveStage(session).IsSaved);
            Assert.Null(Game.ResumeGame(first));
        }
        Assert.Equal(150, session.Score);
        Assert.True(Game.SolveStage(session).IsSaved);
        Assert.Equal(2, Game.ResumeGame(second)!.StageIndex);
        Assert.NotNull(Game.ResumeGame(first));
    }

    [Fact]
    public void Dosya_hatasi_skorun_iki_kez_yazilmasina_yol_acmaz()
    {
        User user = CreateUser();
        GameSession session = Start(user, 1);
        while (!session.IsFinished)
            Game.SolveStage(session);

        // Kayıt silinemezse hiçbir şey yazılmaz; tekrar denenince tek skor oluşur.
        using (Lock(FileService.SaveGamePath))
            Assert.ThrowsAny<Exception>(() => Game.FinishGame(session));
        Assert.Empty(Scores.GetHistory(user.UserId));
        Assert.False(Levels.IsUnlocked(user.UserId, 2));

        // Günlük dosyası kilitliyse sonuç yine de kaydedilir.
        using (Lock(FileService.GameLogPath))
            Assert.True(Game.FinishGame(session).IsPassed);
        Assert.Single(Scores.GetHistory(user.UserId));
        Assert.Null(Game.ResumeGame(user));
    }
}
