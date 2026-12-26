namespace LostInTime.Models;

/// <summary>Bir oyuncunun özet istatistikleri. StatisticsService veritabanından hesaplar.</summary>
public class PlayerStatistics
{
    public int TotalGames { get; set; }
    public int CompletedGames { get; set; }
    public int TotalScore { get; set; }
    public int BestScore { get; set; }
    public int SolvedCount { get; set; }
    public int HintCount { get; set; }
    public int PlayedSeconds { get; set; }
    public int CompletedLevels { get; set; }
    public int LevelCount { get; set; }

    /// <summary>Tamamlanan oyunların bütün oyunlara oranı.</summary>
    public int SuccessPercent => TotalGames == 0 ? 0 : (int)Math.Round(100.0 * CompletedGames / TotalGames);

    /// <summary>Tamamlanan bölümlerin bütün bölümlere oranı.</summary>
    public int ProgressPercent => LevelCount == 0 ? 0 : (int)Math.Round(100.0 * CompletedLevels / LevelCount);
}
