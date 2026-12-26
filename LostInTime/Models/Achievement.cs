namespace LostInTime.Models;

/// <summary>Oyuncunun kazanabileceği bir başarım (rozet).</summary>
public class Achievement
{
    public string Code { get; init; } = "";
    public string Title { get; init; } = "";
    public string Description { get; init; } = "";

    /// <summary>Kazanıldıysa tarihi, kazanılmadıysa null.</summary>
    public DateTime? EarnedAt { get; set; }

    public bool IsEarned => EarnedAt.HasValue;
}
