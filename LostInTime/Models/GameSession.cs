namespace LostInTime.Models;

/// <summary>
/// Oynanmakta olan oyunun bütün durumu: kim oynuyor, hangi bölüm, kaçıncı bulmaca, kaç puan.
/// GameForm yalnızca bu nesneyi ekrana yansıtır; kuralları GameService uygular.
/// </summary>
public class GameSession
{
    public required User User { get; init; }
    public required Level Level { get; init; }
    public required List<PuzzleDefinition> Puzzles { get; init; }

    /// <summary>Henüz çözülmemiş ilk bulmacanın sırası (0'dan başlar).</summary>
    public int StageIndex { get; set; }

    public int Score { get; set; }
    public int BonusScore { get; set; }
    public int FastSolveCount { get; set; }
    public int HintCount { get; set; }
    public int MistakeCount { get; set; }

    /// <summary>Tik'in kalan pili (saniye). Bölümün tamamı için ortaktır.</summary>
    public double RemainingSeconds { get; set; }

    /// <summary>Şu anki bulmacada geçen süre. Hız bonusu buna göre verilir.</summary>
    public double StageSeconds { get; set; }

    /// <summary>Oynanan toplam süre (ipucu ve hataların götürdüğü pil dâhil değildir).</summary>
    public double PlayedSeconds { get; set; }

    public bool IsFinished => StageIndex >= Puzzles.Count;
    public bool IsBatteryEmpty => RemainingSeconds <= 0;
    public PuzzleDefinition CurrentPuzzle => Puzzles[StageIndex];
}
