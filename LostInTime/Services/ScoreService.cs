using LostInTime.Database;
using LostInTime.Models;
using Microsoft.Data.Sqlite;

namespace LostInTime.Services;

/// <summary>
/// Puan ve pil kurallarının tek merkezi: bulmacanın puanı (100/150/200), hızlı çözüm +50,
/// bölüm tamamlama +200. İpucu ve hatalar puan değil pil götürür.
/// </summary>
public class ScoreService
{
    public const int FastSolvePoints = 50;
    public const int LevelCompletionPoints = 200;
    public const int HintCostSeconds = 20;
    public const int MistakeCostSeconds = 10;

    /// <summary>Hız bonusu, bulmaca kendi hedef süresinden (FastSeconds) önce çözülürse verilir.</summary>
    public int CalculateFastBonus(double stageSeconds, int fastSeconds) =>
        stageSeconds <= fastSeconds ? FastSolvePoints : 0;

    public void SaveScore(SqliteConnection connection, SqliteTransaction transaction, Score score) =>
        DatabaseManager.Execute(connection, transaction, @"
            INSERT INTO Scores (UserId, LevelId, Score, SolvedCount, HintCount, DurationSeconds, PlayedAt, IsCompleted)
            VALUES (@user, @level, @score, @solved, @hints, @duration, @date, @completed)",
            ("@user", score.UserId), ("@level", score.LevelId), ("@score", score.Points),
            ("@solved", score.SolvedCount), ("@hints", score.HintCount), ("@duration", score.DurationSeconds),
            ("@date", DatabaseManager.ToDbDate(score.PlayedAt)),
            ("@completed", score.IsCompleted ? 1 : 0));

    /// <summary>Oyuncunun oyun geçmişi, en yeni oyun en üstte.</summary>
    public List<Score> GetHistory(int userId) =>
        DatabaseManager.Query(@"
            SELECT s.ScoreId, s.UserId, s.LevelId, l.LevelName, s.Score,
                   s.SolvedCount, s.HintCount, s.DurationSeconds, s.PlayedAt, s.IsCompleted
            FROM Scores s JOIN Levels l ON l.LevelId = s.LevelId
            WHERE s.UserId = @user
            ORDER BY s.ScoreId DESC",
            reader => new Score
            {
                ScoreId = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                LevelId = reader.GetInt32(2),
                LevelName = reader.GetString(3),
                Points = reader.GetInt32(4),
                SolvedCount = reader.GetInt32(5),
                HintCount = reader.GetInt32(6),
                DurationSeconds = reader.GetInt32(7),
                PlayedAt = DatabaseManager.FromDbDate(reader.GetString(8)),
                IsCompleted = reader.GetInt32(9) == 1
            },
            ("@user", userId));
}
