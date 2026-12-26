namespace LostInTime.Models;

/// <summary>Çözülen bir bulmacanın puanı. Sahne üzerinde "+150" gibi gösterilir.</summary>
public class StageResult
{
    public int EarnedPoints { get; init; }
    public int FastBonus { get; init; }

    /// <summary>İlerleme SaveGame.json dosyasına yazılabildi mi?</summary>
    public bool IsSaved { get; init; }
}
