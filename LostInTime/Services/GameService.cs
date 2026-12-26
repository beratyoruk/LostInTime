using System.Text.Json;
using LostInTime.Database;
using LostInTime.Models;
using Microsoft.Data.Sqlite;

namespace LostInTime.Services;

/// <summary>
/// Oyunun kuralları: bölümü başlatma, pil, bulmaca puanı, ipucu, kaydetme, devam etme ve bitirme.
/// Ekranla ilgili hiçbir şey bilmez; bu yüzden formlar olmadan da test edilebilir.
/// </summary>
public class GameService
{
    private readonly LevelService _levelService = new();
    private readonly ScoreService _scoreService = new();
    private readonly AchievementService _achievementService = new();

    /// <summary>Bölümün bulmacalarıyla yeni oyun başlatır.</summary>
    public GameSession StartGame(User user, Level level)
    {
        if (!_levelService.IsUnlocked(user.UserId, level.LevelId))
            throw new InvalidOperationException("Bu bölümün kilidi henüz açılmadı.");

        List<PuzzleDefinition> puzzles = LoadPuzzles(level.LevelId);
        if (puzzles.Count == 0)
            throw new InvalidOperationException("Bu bölüm için bulmaca bulunamadı. Puzzles.json dosyasını kontrol et.");

        var session = new GameSession
        {
            User = user,
            Level = level,
            Puzzles = puzzles,
            RemainingSeconds = level.TimeLimitSeconds
        };
        SaveSession(session);
        return session;
    }

    /// <summary>SaveGame.json'daki yarım kalan oyunu açar. Kayıt yoksa veya geçersizse null döner.</summary>
    public GameSession? ResumeGame(User user)
    {
        SaveGame? save = FileService.LoadSave(user);
        if (save is null)
            return null;

        Level? level = _levelService.GetLevel(save.LevelId);
        if (level is null || !_levelService.IsUnlocked(user.UserId, save.LevelId))
            return null;

        List<PuzzleDefinition> puzzles = LoadPuzzles(level.LevelId);
        if (puzzles.Count == 0 || save.StageIndex < 0 || save.StageIndex > puzzles.Count)
            return null;

        return new GameSession
        {
            User = user,
            Level = level,
            Puzzles = puzzles,
            StageIndex = save.StageIndex,
            Score = save.Score,
            BonusScore = save.BonusScore,
            FastSolveCount = save.FastSolveCount,
            HintCount = save.HintCount,
            MistakeCount = save.MistakeCount,
            RemainingSeconds = Math.Clamp(save.RemainingSeconds, 1, level.TimeLimitSeconds),
            StageSeconds = Math.Max(0, save.StageSeconds),
            PlayedSeconds = Math.Max(0, save.PlayedSeconds)
        };
    }

    // ---------------------------------------------------------------- Oyun sırasında

    /// <summary>Bulmaca çözülürken geçen süreyi pilden düşer.</summary>
    public void SpendTime(GameSession session, double seconds)
    {
        session.RemainingSeconds = Math.Max(0, session.RemainingSeconds - seconds);
        session.StageSeconds += seconds;
        session.PlayedSeconds += seconds;
    }

    /// <summary>Bulmaca çözüldü: puanı ekler, sıradaki bulmacaya geçer ve kaydeder.</summary>
    public StageResult SolveStage(GameSession session)
    {
        PuzzleDefinition puzzle = session.CurrentPuzzle;
        int bonus = _scoreService.CalculateFastBonus(session.StageSeconds, puzzle.FastSeconds);

        session.Score += puzzle.Point + bonus;
        session.BonusScore += bonus;
        if (bonus > 0)
            session.FastSolveCount++;
        session.StageIndex++;
        session.StageSeconds = 0;

        return new StageResult { EarnedPoints = puzzle.Point, FastBonus = bonus, IsSaved = SaveSession(session) };
    }

    public bool CanUseHint(GameSession session) => session.RemainingSeconds > ScoreService.HintCostSeconds;

    /// <summary>İpucunun bedelini pilden düşer. Pil yetmiyorsa false döner ve ipucu verilmez.</summary>
    public bool UseHint(GameSession session)
    {
        if (!CanUseHint(session))
            return false;
        session.RemainingSeconds -= ScoreService.HintCostSeconds;
        session.HintCount++;
        return true;
    }

    /// <summary>Yanlış hamle (ör. yanlış kitaba dokunma) pilden birkaç saniye götürür.</summary>
    public void AddMistake(GameSession session)
    {
        session.RemainingSeconds = Math.Max(0, session.RemainingSeconds - ScoreService.MistakeCostSeconds);
        session.MistakeCount++;
    }

    // ---------------------------------------------------------------- Kaydetme ve bitirme

    /// <summary>
    /// Oyunun o anki durumunu SaveGame.json dosyasına yazar. Dosya kilitliyse oyun durmaz; false döner.
    /// </summary>
    public bool SaveSession(GameSession session)
    {
        try
        {
            FileService.StoreSave(session.User, new SaveGame
            {
                UserId = session.User.UserId,
                Username = session.User.Username,
                LevelId = session.Level.LevelId,
                StageIndex = session.StageIndex,
                Score = session.Score,
                BonusScore = session.BonusScore,
                FastSolveCount = session.FastSolveCount,
                HintCount = session.HintCount,
                MistakeCount = session.MistakeCount,
                RemainingSeconds = Math.Round(session.RemainingSeconds, 1),
                StageSeconds = Math.Round(session.StageSeconds, 1),
                PlayedSeconds = Math.Round(session.PlayedSeconds, 1),
                SavedAt = DateTime.Now
            });
            return true;
        }
        catch (Exception ex) when (FileService.IsFileError(ex))
        {
            return false;
        }
    }

    /// <summary>
    /// Oyunu bitirir: bonusu ekler, skoru + ilerlemeyi + başarımları tek transaction ile kaydeder,
    /// GameLog.txt'ye yazar ve yarım kalan oyun kaydını siler.
    /// </summary>
    public GameResult FinishGame(GameSession session)
    {
        bool isPassed = session.IsFinished; // bütün bulmacalar çözüldüyse bölüm tamamdır
        int completionBonus = isPassed ? ScoreService.LevelCompletionPoints : 0;
        int totalScore = session.Score + completionBonus;
        int duration = (int)Math.Round(session.PlayedSeconds);
        List<Achievement> newAchievements;

        using (SqliteConnection connection = DatabaseManager.OpenConnection())
        using (SqliteTransaction transaction = connection.BeginTransaction())
        {
            _scoreService.SaveScore(connection, transaction, new Score
            {
                UserId = session.User.UserId,
                LevelId = session.Level.LevelId,
                Points = totalScore,
                SolvedCount = session.StageIndex,
                HintCount = session.HintCount,
                DurationSeconds = duration,
                PlayedAt = DateTime.Now,
                IsCompleted = isPassed
            });
            _levelService.SaveProgress(connection, transaction,
                session.User.UserId, session.Level.LevelId, totalScore, isPassed);
            newAchievements = _achievementService.CheckAndSave(connection, transaction, session, isPassed);

            // Kayıt, onaydan önce silinir: silinemezse hiçbir şey kaydedilmez ve oyuncu tekrar deneyebilir.
            // Sonra silinseydi, aynı oyun ikinci kez bitirilip iki skor yazılabilirdi.
            FileService.DeleteSave(session.User);
            transaction.Commit();
        }

        var result = new GameResult
        {
            User = session.User,
            Level = session.Level,
            TotalScore = totalScore,
            BonusScore = session.BonusScore + completionBonus,
            SolvedCount = session.StageIndex,
            PuzzleCount = session.Puzzles.Count,
            HintCount = session.HintCount,
            DurationSeconds = duration,
            IsPassed = isPassed,
            NextLevel = isPassed ? _levelService.GetNextLevel(session.Level.LevelId) : null,
            NewAchievements = newAchievements
        };

        try
        {
            FileService.AppendGameLog(result);
        }
        catch (Exception ex) when (FileService.IsFileError(ex))
        {
            // Günlük yalnızca bilgi amaçlıdır; skor veritabanına yazıldı, oyuncu sonucunu görmeli.
        }
        return result;
    }

    public static List<PuzzleDefinition> LoadPuzzles(int levelId) =>
        DatabaseManager.Query(@"
            SELECT PuzzleId, LevelId, StageNumber, Type, Title, Instruction, Point, FastSeconds, Data
            FROM Puzzles WHERE LevelId = @level ORDER BY StageNumber",
            reader => new PuzzleDefinition
            {
                PuzzleId = reader.GetInt32(0),
                LevelId = reader.GetInt32(1),
                StageNumber = reader.GetInt32(2),
                Type = reader.GetString(3),
                Title = reader.GetString(4),
                Instruction = reader.GetString(5),
                Point = reader.GetInt32(6),
                FastSeconds = reader.GetInt32(7),
                Data = JsonSerializer.Deserialize<JsonElement>(reader.GetString(8))
            },
            ("@level", levelId));
}
