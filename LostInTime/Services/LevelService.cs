using LostInTime.Database;
using LostInTime.Models;
using Microsoft.Data.Sqlite;

namespace LostInTime.Services;

/// <summary>Bölümler, bölüm kilitleri ve oyuncunun ilerlemesi.</summary>
public class LevelService
{
    public List<Level> GetLevels() =>
        DatabaseManager.Query(@"
            SELECT LevelId, LevelName, Description, Difficulty, RequiredScore, IsActive,
                   TimeLimitSeconds, PartName, StoryIntro, StoryOutro, SceneName
            FROM Levels WHERE IsActive = 1 ORDER BY LevelId",
            reader => new Level
            {
                LevelId = reader.GetInt32(0),
                LevelName = reader.GetString(1),
                Description = reader.GetString(2),
                Difficulty = reader.GetString(3),
                RequiredScore = reader.GetInt32(4),
                IsActive = reader.GetInt32(5) == 1,
                TimeLimitSeconds = reader.GetInt32(6),
                PartName = reader.GetString(7),
                StoryIntro = reader.GetString(8),
                StoryOutro = reader.GetString(9),
                SceneName = reader.GetString(10)
            });

    public Level? GetLevel(int levelId) => GetLevels().FirstOrDefault(l => l.LevelId == levelId);

    /// <summary>Verilen bölümden sonraki bölüm; son bölümdeysek null.</summary>
    public Level? GetNextLevel(int levelId) => GetLevels().FirstOrDefault(l => l.LevelId > levelId);

    /// <summary>Oyuncunun ilerlemesi. Anahtar bölüm numarasıdır: progress[2].IsUnlocked gibi.</summary>
    public Dictionary<int, UserProgress> GetProgress(int userId) =>
        DatabaseManager.Query(@"
            SELECT ProgressId, UserId, LevelId, IsUnlocked, IsCompleted, BestScore, LastPlayedAt
            FROM UserProgress WHERE UserId = @user",
            reader => new UserProgress
            {
                ProgressId = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                LevelId = reader.GetInt32(2),
                IsUnlocked = reader.GetInt32(3) == 1,
                IsCompleted = reader.GetInt32(4) == 1,
                BestScore = reader.GetInt32(5),
                LastPlayedAt = reader.IsDBNull(6) ? null : DatabaseManager.FromDbDate(reader.GetString(6))
            },
            ("@user", userId)).ToDictionary(p => p.LevelId);

    public bool IsUnlocked(int userId, int levelId) =>
        GetProgress(userId).TryGetValue(levelId, out UserProgress? progress) && progress.IsUnlocked;

    /// <summary>
    /// Oyun bitince ilerlemeyi günceller; bölüm geçildiyse sıradaki bölümün kilidini açar.
    /// GameService'in transaction'ı içinde çalışır.
    /// </summary>
    public void SaveProgress(SqliteConnection connection, SqliteTransaction transaction,
        int userId, int levelId, int score, bool isPassed)
    {
        // MAX(...) sayesinde kötü bir tekrar oyunu eski rekoru veya "tamamlandı" bilgisini silmez.
        DatabaseManager.Execute(connection, transaction, @"
            UPDATE UserProgress
            SET BestScore    = MAX(BestScore, @score),
                IsCompleted  = MAX(IsCompleted, @passed),
                LastPlayedAt = @date
            WHERE UserId = @user AND LevelId = @level",
            ("@score", score), ("@passed", isPassed ? 1 : 0),
            ("@date", DatabaseManager.ToDbDate(DateTime.Now)),
            ("@user", userId), ("@level", levelId));

        if (isPassed)
        {
            DatabaseManager.Execute(connection, transaction, @"
                UPDATE UserProgress SET IsUnlocked = 1
                WHERE UserId = @user
                  AND LevelId = (SELECT MIN(LevelId) FROM Levels WHERE LevelId > @level AND IsActive = 1)",
                ("@user", userId), ("@level", levelId));
        }
    }
}
