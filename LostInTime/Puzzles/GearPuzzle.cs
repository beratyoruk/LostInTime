namespace LostInTime.Puzzles;

public enum GearSize { S, M, L }

public record GearPoint(double X, double Y);
public record FixedGear(double X, double Y, GearSize Size) : GearPoint(X, Y);
public record GearData(FixedGear Motor, FixedGear Target, GearPoint[] Pegs, GearSize[] Gears);

/// <summary>Dönen bir dişli. Speed: motora göre hız ve yön (eksi değer ters yön). Phase: diş hizası.</summary>
public readonly record struct GearMotion(double Speed, double Phase);

/// <summary>
/// 5. bölüm: dişliler pimlere takılarak motorun hareketi saatin dişlisine iletilir.
/// İki dişli, merkezleri arasındaki uzaklık yarıçaplarının toplamına eşitse birbirini döndürür.
/// </summary>
public class GearPuzzle : Puzzle
{
    private const double Tolerance = 0.06;
    private readonly GearData _data;
    private readonly Dictionary<int, GearSize> _placed = new(); // pim numarası → dişli

    public GearPuzzle(GearData data)
    {
        _data = data;
        if (FindSolution() is null)
            throw new InvalidDataException("Dişli bulmacasının çözümü yok.");
    }

    public FixedGear Motor => _data.Motor;
    public FixedGear Target => _data.Target;
    public IReadOnlyList<GearPoint> Pegs => _data.Pegs;
    public IReadOnlyDictionary<int, GearSize> Placed => _placed;
    public override bool IsSolved => Check(_placed) == State.Running;
    public bool IsJammed => Check(_placed) == State.Jammed;

    public static double Radius(GearSize size) => size switch { GearSize.S => 0.5, GearSize.M => 1.0, _ => 1.5 };
    public static int Teeth(GearSize size) => size switch { GearSize.S => 8, GearSize.M => 16, _ => 24 };

    /// <summary>Çantada kalan (henüz takılmamış) dişliler.</summary>
    public int Remaining(GearSize size) =>
        _data.Gears.Count(g => g == size) - _placed.Values.Count(g => g == size);

    public override void Reset() => _placed.Clear();

    public override void Solve()
    {
        Dictionary<int, GearSize> solution = FindSolution()!; // kurucu metot çözümün var olduğunu denetledi
        _placed.Clear();
        foreach (var (peg, size) in solution)
            _placed[peg] = size;
    }

    /// <summary>Dişli o pime sığıyor mu? (Çantada var mı, komşularıyla üst üste biniyor mu?)</summary>
    public bool CanPlace(int peg, GearSize size) =>
        Remaining(size) > 0 && !_placed.ContainsKey(peg) && Fits(_placed, peg, size);

    public bool Place(int peg, GearSize size)
    {
        if (!CanPlace(peg, size))
            return false;
        _placed[peg] = size;
        return true;
    }

    public bool Remove(int peg) => _placed.Remove(peg);

    /// <summary>İpucu: takılması gereken pim ve dişli. Size null ise o pimdeki dişli çıkarılmalı.</summary>
    public (int Peg, GearSize? Size)? NextHint()
    {
        Dictionary<int, GearSize>? solution = FindSolution();
        if (IsSolved || solution is null)
            return null;
        foreach (var (peg, size) in _placed)
        {
            if (!solution.TryGetValue(peg, out GearSize correct) || correct != size)
                return (peg, null);
        }
        var next = solution.First(p => !_placed.ContainsKey(p.Key));
        return (next.Key, next.Value);
    }

    /// <summary>
    /// Motora bağlı dişlilerin hızları. Anahtar: pim numarası, -1 motor, -2 saatin dişlisi.
    /// </summary>
    public Dictionary<int, GearMotion> Motions()
    {
        var motions = new Dictionary<int, GearMotion> { [-1] = new(1, 0) };
        var all = AllGears(_placed);
        var queue = new Queue<int>();
        queue.Enqueue(-1);
        while (queue.Count > 0)
        {
            int key = queue.Dequeue();
            FixedGear gear = all[key];
            foreach (var (otherKey, other) in all)
            {
                if (motions.ContainsKey(otherKey) || !AreMeshed(gear, other))
                    continue;
                // Küçük dişli büyüğü yavaş, büyük dişli küçüğü hızlı ve hep ters yönde döndürür.
                double ratio = (double)Teeth(gear.Size) / Teeth(other.Size);
                // Birinin dişi, diğerinin boşluğuna denk gelsin diye başlangıç açısı ayarlanır.
                double angle = Math.Atan2(other.Y - gear.Y, other.X - gear.X);
                double phase = angle + Math.PI + Math.PI / Teeth(other.Size) + (angle - motions[key].Phase) * ratio;
                motions[otherKey] = new GearMotion(-motions[key].Speed * ratio, phase);
                queue.Enqueue(otherKey);
            }
        }
        return motions;
    }

    // ---------------------------------------------------------------- Kurallar

    private enum State { Open, Running, Jammed }

    private Dictionary<int, FixedGear> AllGears(Dictionary<int, GearSize> placed)
    {
        var all = new Dictionary<int, FixedGear> { [-1] = Motor, [-2] = Target };
        foreach (var (peg, size) in placed)
            all[peg] = new FixedGear(Pegs[peg].X, Pegs[peg].Y, size);
        return all;
    }

    private static double Distance(GearPoint a, GearPoint b) =>
        Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    private static bool AreMeshed(FixedGear a, FixedGear b) =>
        a != b && Math.Abs(Distance(a, b) - Radius(a.Size) - Radius(b.Size)) <= Tolerance;

    private bool Fits(Dictionary<int, GearSize> placed, int peg, GearSize size) =>
        AllGears(placed).Values.All(gear =>
            Distance(gear, Pegs[peg]) >= Radius(gear.Size) + Radius(size) - Tolerance);

    /// <summary>Hareket saate ulaşıyor mu? Tek sayıda dişli halka oluşturursa mekanizma kilitlenir.</summary>
    private State Check(Dictionary<int, GearSize> placed)
    {
        Dictionary<int, FixedGear> all = AllGears(placed);
        var directions = new Dictionary<int, int> { [-1] = 1 };
        var queue = new Queue<int>();
        queue.Enqueue(-1);
        while (queue.Count > 0)
        {
            int key = queue.Dequeue();
            foreach (var (otherKey, other) in all)
            {
                if (!AreMeshed(all[key], other))
                    continue;
                if (!directions.TryGetValue(otherKey, out int direction))
                {
                    directions[otherKey] = -directions[key];
                    queue.Enqueue(otherKey);
                }
                else if (direction == directions[key])
                {
                    return State.Jammed;
                }
            }
        }
        return directions.ContainsKey(-2) ? State.Running : State.Open;
    }

    /// <summary>En az dişliyle kurulan çözümü bulur. Şu an takılı dişlilere en çok uyan çözüm seçilir.</summary>
    public Dictionary<int, GearSize>? FindSolution()
    {
        var solutions = new List<Dictionary<int, GearSize>>();
        Search(new Dictionary<int, GearSize>(), 0);
        return solutions
            .OrderByDescending(s => _placed.Count(p => s.TryGetValue(p.Key, out GearSize size) && size == p.Value))
            .ThenBy(s => s.Count)
            .FirstOrDefault();

        // Her pim için sırayla: boş bırak veya elde kalan dişlilerden sığanı tak
        void Search(Dictionary<int, GearSize> placed, int peg)
        {
            if (placed.Count > 0 && Check(placed) == State.Running)
            {
                solutions.Add(new Dictionary<int, GearSize>(placed));
                return;
            }
            if (peg == Pegs.Count)
                return;
            Search(placed, peg + 1);
            foreach (GearSize size in Enum.GetValues<GearSize>())
            {
                if (placed.Values.Count(g => g == size) >= _data.Gears.Count(g => g == size) || !Fits(placed, peg, size))
                    continue;
                placed[peg] = size;
                Search(placed, peg + 1);
                placed.Remove(peg);
            }
        }
    }
}
