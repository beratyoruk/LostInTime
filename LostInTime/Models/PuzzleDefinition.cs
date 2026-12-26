using System.Text.Json;

namespace LostInTime.Models;

/// <summary>
/// Bir bulmacanın tanımı. Puzzles.json dosyasından okunur ve SQLite'taki Puzzles tablosunda tutulur.
/// Kuralları Puzzles klasöründeki sınıflar uygular; Data alanı o sınıfın ihtiyaç duyduğu bilgidir.
/// </summary>
public class PuzzleDefinition
{
    public int PuzzleId { get; set; }
    public int LevelId { get; set; }

    /// <summary>Bölüm içindeki sırası (1, 2, 3).</summary>
    public int StageNumber { get; set; }

    /// <summary>Memory, Path, Laser, Push veya Gear.</summary>
    public string Type { get; set; } = "";
    public string Title { get; set; } = "";

    /// <summary>Tik'in konuşma balonunda söylediği açıklama.</summary>
    public string Instruction { get; set; } = "";
    public int Point { get; set; } = 100;

    /// <summary>Bu süreden (saniye) hızlı çözülürse hız bonusu verilir.</summary>
    public int FastSeconds { get; set; }

    /// <summary>Bulmacanın düzeni (ızgara, pimler, dişliler...).</summary>
    public JsonElement Data { get; set; }

    public bool IsValid() =>
        LevelId > 0 && StageNumber > 0 && Point > 0 &&
        !string.IsNullOrWhiteSpace(Type) && !string.IsNullOrWhiteSpace(Title) &&
        Data.ValueKind == JsonValueKind.Object;
}
