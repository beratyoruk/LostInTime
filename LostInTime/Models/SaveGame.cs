namespace LostInTime.Models;

/// <summary>
/// SaveGame.json içindeki bir kayıt: yarım kalan oyun.
/// Dosyada her oyuncu için en fazla bir kayıt bulunur, böylece kayıtlar birbirine karışmaz.
/// </summary>
public class SaveGame
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public int LevelId { get; set; }

    /// <summary>Kaldığı bulmaca (0'dan başlar). Devam edince bu bulmaca baştan kurulur.</summary>
    public int StageIndex { get; set; }
    public int Score { get; set; }
    public int BonusScore { get; set; }
    public int FastSolveCount { get; set; }
    public int HintCount { get; set; }
    public int MistakeCount { get; set; }
    public double RemainingSeconds { get; set; }
    public double StageSeconds { get; set; }
    public double PlayedSeconds { get; set; }
    public DateTime SavedAt { get; set; }
}
