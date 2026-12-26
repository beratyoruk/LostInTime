using System.Globalization;
using LostInTime.Database;
using LostInTime.Models;
using LostInTime.Services;
using Microsoft.Data.Sqlite;

// Bütün testler aynı FileService.DataFolder ayarını kullandığı için sırayla çalışır.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace LostInTime.Tests;

/// <summary>
/// Her test için geçici ve boş bir veri klasörü hazırlar; gerçek oyun verilerine dokunulmaz.
/// </summary>
public abstract class TestBase : IDisposable
{
    protected const string Password = "Test1234!";

    protected readonly string DataFolder =
        Path.Combine(Path.GetTempPath(), "LostInTimeTests", Guid.NewGuid().ToString("N"));

    protected readonly AuthenticationService Authentication = new();
    protected readonly GameService Game = new();
    protected readonly LevelService Levels = new();
    protected readonly ScoreService Scores = new();
    protected readonly StatisticsService Statistics = new();

    protected TestBase()
    {
        // Programdaki gibi: Türkçe kültür (ör. "i" ve "I" harfleri) hiçbir kuralı bozmamalı.
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
        FileService.DataFolder = DataFolder;
        DatabaseManager.Initialize();
    }

    /// <summary>Programı kapatıp yeniden açmanın karşılığı: bağlantılar kapanır, hazırlık tekrar çalışır.</summary>
    protected static void RestartApplication()
    {
        SqliteConnection.ClearAllPools();
        DatabaseManager.Initialize();
    }

    protected User CreateUser(string name = "oyuncu")
    {
        Assert.Null(Authentication.Register(name, name + "@test.com", Password, Password));
        return Authentication.Login(name, Password)!;
    }

    protected GameSession Start(User user, int levelId) => Game.StartGame(user, Levels.GetLevel(levelId)!);

    /// <summary>
    /// Bölümü oynar: ilk "solved" bulmacayı verilen sürede çözer. Hepsi çözülmezse pil biter.
    /// </summary>
    protected GameResult Play(User user, int levelId, int solved = 3, double secondsPerPuzzle = 90, int hints = 0)
    {
        GameSession session = Start(user, levelId);
        for (int i = 0; i < hints; i++)
            Assert.True(Game.UseHint(session));
        for (int i = 0; i < solved; i++)
        {
            Game.SpendTime(session, secondsPerPuzzle);
            Game.SolveStage(session);
        }
        if (!session.IsFinished)
            Game.SpendTime(session, session.RemainingSeconds + 1);
        return Game.FinishGame(session);
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(DataFolder, recursive: true); }
        catch (IOException) { /* geçici klasör; Windows sonra temizler */ }
        GC.SuppressFinalize(this);
    }
}
