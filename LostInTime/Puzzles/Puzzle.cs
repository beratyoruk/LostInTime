using System.Text.Json;
using System.Text.Json.Serialization;
using LostInTime.Models;

namespace LostInTime.Puzzles;

/// <summary>Izgaradaki dört yön. Sıra saat yönündedir; bu yüzden döndürmek yalnızca toplama işlemidir.</summary>
public enum Direction { Up, Right, Down, Left }

public static class DirectionExtensions
{
    public static Direction Turn(this Direction direction, int quarterTurns) =>
        (Direction)(((int)direction + quarterTurns % 4 + 4) % 4);

    public static Direction Opposite(this Direction direction) => direction.Turn(2);
}

/// <summary>Izgaradaki bir hücre. Row = 0 en üst satırdır (JSON'da yazıldığı gibi).</summary>
public readonly record struct Cell(int Col, int Row)
{
    public Cell Next(Direction direction) => direction switch
    {
        Direction.Up => new Cell(Col, Row - 1),
        Direction.Right => new Cell(Col + 1, Row),
        Direction.Down => new Cell(Col, Row + 1),
        _ => new Cell(Col - 1, Row)
    };
}

/// <summary>
/// Bütün bulmacaların ortak atası. Alt sınıflar yalnızca kuralları bilir: ekran, fare veya çizim
/// kodu içermezler. Bu yüzden form açmadan test edilebilirler.
/// </summary>
public abstract class Puzzle
{
    public abstract bool IsSolved { get; }

    /// <summary>Bulmacayı başlangıç durumuna döndürür ("Baştan" düğmesi).</summary>
    public abstract void Reset();

    /// <summary>
    /// Çözülmüş hâle getirir. Kaldığı yerden devam eden oyunda önceki adalar böyle gösterilir.
    /// </summary>
    public abstract void Solve();

    /// <summary>Veritabanındaki tanıma göre doğru bulmaca sınıfını oluşturur.</summary>
    public static Puzzle Create(PuzzleDefinition definition, Random? random = null)
    {
        random ??= Random.Shared;
        return definition.Type switch
        {
            "Memory" => new MemoryPuzzle(Read<MemoryData>(definition), random),
            "Path" => new PathPuzzle(Read<PathData>(definition), random),
            "Laser" => new LaserPuzzle(Read<LaserData>(definition), random),
            "Push" => new PushPuzzle(Read<PushData>(definition)),
            "Gear" => new GearPuzzle(Read<GearData>(definition)),
            _ => throw new InvalidDataException($"Bilinmeyen bulmaca türü: {definition.Type}")
        };
    }

    // Yönler ve dişli boyları JSON'da "Right", "M" gibi yazıyla tutulur.
    private static readonly JsonSerializerOptions JsonOptions = new() { Converters = { new JsonStringEnumConverter() } };

    private static T Read<T>(PuzzleDefinition definition) =>
        definition.Data.Deserialize<T>(JsonOptions)
        ?? throw new InvalidDataException($"Bulmaca verisi okunamadı: {definition.Title}");
}
