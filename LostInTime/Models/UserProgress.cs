namespace LostInTime.Models;

/// <summary>Bir oyuncunun bir bölümdeki ilerlemesi (kilit, tamamlanma, en yüksek puan).</summary>
public class UserProgress
{
    public int ProgressId { get; set; }
    public int UserId { get; set; }
    public int LevelId { get; set; }
    public bool IsUnlocked { get; set; }
    public bool IsCompleted { get; set; }
    public int BestScore { get; set; }
    public DateTime? LastPlayedAt { get; set; }
}
