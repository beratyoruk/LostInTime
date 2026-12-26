namespace LostInTime.Models;

/// <summary>Biten oyunun özeti. GameForm bu nesneyi ResultForm'a aktarır.</summary>
public class GameResult
{
    public required User User { get; init; }
    public required Level Level { get; init; }
    public int TotalScore { get; init; }

    /// <summary>Hız bonusları + bölüm tamamlama bonusu (TotalScore'a dâhildir).</summary>
    public int BonusScore { get; init; }
    public int SolvedCount { get; init; }
    public int PuzzleCount { get; init; }
    public int HintCount { get; init; }
    public int DurationSeconds { get; init; }

    /// <summary>Bütün bulmacalar çözüldüyse true; pil bittiyse false.</summary>
    public bool IsPassed { get; init; }

    /// <summary>Sıradaki bölüm. Son bölümdeysek veya bölüm geçilemediyse null olur.</summary>
    public Level? NextLevel { get; init; }
    public List<Achievement> NewAchievements { get; init; } = new();
}
