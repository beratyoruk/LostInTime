using LostInTime.Database;
using LostInTime.Models;
using Microsoft.Data.Sqlite;

namespace LostInTime.Services;

/// <summary>Başarımların (rozetlerin) listesi, kazanılma koşulları ve kayıtları.</summary>
public class AchievementService
{
    /// <summary>Oyundaki bütün başarımlar; kazanılanların EarnedAt tarihi doludur.</summary>
    public List<Achievement> GetAchievements(int userId)
    {
        var earned = DatabaseManager.Query(
            "SELECT AchievementCode, EarnedAt FROM UserAchievements WHERE UserId = @user",
            reader => (Code: reader.GetString(0), Date: DatabaseManager.FromDbDate(reader.GetString(1))),
            ("@user", userId)).ToDictionary(row => row.Code, row => row.Date);

        List<Achievement> achievements = CreateDefinitions();
        foreach (Achievement achievement in achievements)
        {
            if (earned.TryGetValue(achievement.Code, out DateTime date))
                achievement.EarnedAt = date;
        }
        return achievements;
    }

    private static List<Achievement> CreateDefinitions() => new()
    {
        new() { Code = "first_step", Title = "İlk Adım", Description = "İlk bulmacanı çöz" },
        new() { Code = "level_1", Title = "Kitap Fısıldayan", Description = "Kayıp Kütüphane'yi tamamla" },
        new() { Code = "level_2", Title = "Küpten Kaçan", Description = "Zaman Küpü'nden kaç" },
        new() { Code = "level_3", Title = "Işık Ustası", Description = "Geleceğin Laboratuvarı'nı tamamla" },
        new() { Code = "level_4", Title = "Mühür Muhafızı", Description = "Unutulmuş Tapınak'ı tamamla" },
        new() { Code = "level_5", Title = "Zamanın Efendisi", Description = "Saat Kulesi'ni çalıştır" },
        new() { Code = "no_hint", Title = "Kendi Başıma", Description = "Bir bölümü ipucu almadan tamamla" },
        new() { Code = "fast", Title = "Işık Hızı", Description = "Bir bölümde üç hız bonusunu da al" }
    };

    /// <summary>
    /// Oyun bitince koşulları denetler, yeni kazanılanları kaydeder ve döndürür.
    /// Skor kaydından sonra, aynı transaction içinde çağrılmalıdır.
    /// </summary>
    public List<Achievement> CheckAndSave(SqliteConnection connection, SqliteTransaction transaction,
        GameSession session, bool isPassed)
    {
        int userId = session.User.UserId;
        var earnedCodes = new List<string>();
        if (session.StageIndex > 0) earnedCodes.Add("first_step");
        if (isPassed) earnedCodes.Add($"level_{session.Level.LevelId}");
        if (isPassed && session.HintCount == 0) earnedCodes.Add("no_hint");
        if (session.FastSolveCount >= 3) earnedCodes.Add("fast");

        var newAchievements = new List<Achievement>();
        foreach (Achievement achievement in CreateDefinitions().Where(a => earnedCodes.Contains(a.Code)))
        {
            DateTime now = DateTime.Now;
            // Daha önce kazanıldıysa "OR IGNORE" 0 satır ekler ve yeni sayılmaz.
            int added = DatabaseManager.Execute(connection, transaction, @"
                INSERT OR IGNORE INTO UserAchievements (UserId, AchievementCode, EarnedAt)
                VALUES (@user, @code, @date)",
                ("@user", userId), ("@code", achievement.Code), ("@date", DatabaseManager.ToDbDate(now)));
            if (added > 0)
            {
                achievement.EarnedAt = now;
                newAchievements.Add(achievement);
            }
        }
        return newAchievements;
    }
}
