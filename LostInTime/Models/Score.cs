namespace LostInTime.Models;

/// <summary>Oynanıp bitirilen bir oyunun Scores tablosundaki kaydı.</summary>
public class Score
{
    public int ScoreId { get; set; }
    public int UserId { get; set; }
    public int LevelId { get; set; }

    /// <summary>Levels tablosundan gelen bölüm adı (geçmiş listesinde gösterilir).</summary>
    public string LevelName { get; set; } = "";
    public int Points { get; set; }
    public int SolvedCount { get; set; }
    public int HintCount { get; set; }
    public int DurationSeconds { get; set; }
    public DateTime PlayedAt { get; set; }
    public bool IsCompleted { get; set; }
}
