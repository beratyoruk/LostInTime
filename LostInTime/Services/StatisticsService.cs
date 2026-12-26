using LostInTime.Database;
using LostInTime.Models;

namespace LostInTime.Services;

/// <summary>İstatistik ekranının ve grafiklerin verilerini SQLite'tan hesaplar.</summary>
public class StatisticsService
{
    public PlayerStatistics GetStatistics(int userId)
    {
        var statistics = DatabaseManager.Query(@"
            SELECT COUNT(*), COALESCE(SUM(Score), 0), COALESCE(MAX(Score), 0),
                   COALESCE(SUM(SolvedCount), 0), COALESCE(SUM(HintCount), 0),
                   COALESCE(SUM(DurationSeconds), 0), COALESCE(SUM(IsCompleted), 0)
            FROM Scores WHERE UserId = @user",
            reader => new PlayerStatistics
            {
                TotalGames = reader.GetInt32(0),
                TotalScore = reader.GetInt32(1),
                BestScore = reader.GetInt32(2),
                SolvedCount = reader.GetInt32(3),
                HintCount = reader.GetInt32(4),
                PlayedSeconds = reader.GetInt32(5),
                CompletedGames = reader.GetInt32(6)
            },
            ("@user", userId)).Single();

        var progress = new LevelService().GetProgress(userId).Values;
        statistics.LevelCount = progress.Count;
        statistics.CompletedLevels = progress.Count(p => p.IsCompleted);
        return statistics;
    }

    /// <summary>1. grafik: her bölümün adı ve oyuncunun o bölümdeki en yüksek puanı.</summary>
    public List<(string LevelName, int BestScore)> GetBestScoresByLevel(int userId) =>
        DatabaseManager.Query(@"
            SELECT l.LevelName, COALESCE(MAX(s.Score), 0)
            FROM Levels l
            LEFT JOIN Scores s ON s.LevelId = l.LevelId AND s.UserId = @user
            WHERE l.IsActive = 1
            GROUP BY l.LevelId, l.LevelName
            ORDER BY l.LevelId",
            reader => (reader.GetString(0), reader.GetInt32(1)),
            ("@user", userId));

    /// <summary>2. grafik: son oyunların puanları, eskiden yeniye sıralı.</summary>
    public List<Score> GetRecentGames(int userId, int count = 15)
    {
        List<Score> games = new ScoreService().GetHistory(userId).Take(count).ToList();
        games.Reverse();
        return games;
    }
}
