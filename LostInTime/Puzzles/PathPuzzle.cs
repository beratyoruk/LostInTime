namespace LostInTime.Puzzles;

/// <summary>Grid çözülmüş hâli gösterir: ─│┌┐└┘├┤┬┴┼ birer disk, # ise kapının kapladığı yerdir.</summary>
public record PathData(string[] Grid, int StartCol, int StartRow, Direction StartSide,
    int EndCol, int EndRow, Direction EndSide);

public enum DiscType { Straight, Corner, Tee, Cross }

/// <summary>
/// 2. bölüm (Zaman Küpü): diskler çevrilerek enerji, giriş kenarından çıkış kenarına ulaştırılır.
/// </summary>
public class PathPuzzle : Puzzle
{
    // Her disk türünün döndürülmemiş hâlinde açık olan yönleri
    private static readonly Dictionary<DiscType, Direction[]> BaseSides = new()
    {
        [DiscType.Straight] = new[] { Direction.Up, Direction.Down },
        [DiscType.Corner] = new[] { Direction.Up, Direction.Right },
        [DiscType.Tee] = new[] { Direction.Up, Direction.Right, Direction.Left },
        [DiscType.Cross] = new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left }
    };

    private static readonly Dictionary<char, (DiscType Type, int Turns)> Symbols = new()
    {
        ['│'] = (DiscType.Straight, 0), ['─'] = (DiscType.Straight, 1),
        ['└'] = (DiscType.Corner, 0), ['┌'] = (DiscType.Corner, 1),
        ['┐'] = (DiscType.Corner, 2), ['┘'] = (DiscType.Corner, 3),
        ['┴'] = (DiscType.Tee, 0), ['├'] = (DiscType.Tee, 1),
        ['┬'] = (DiscType.Tee, 2), ['┤'] = (DiscType.Tee, 3),
        ['┼'] = (DiscType.Cross, 0)
    };

    private readonly PathData _data;
    private readonly Dictionary<Cell, DiscType> _types = new();
    private readonly Dictionary<Cell, int> _solution = new();
    private readonly Dictionary<Cell, int> _initial;
    private Dictionary<Cell, int> _turns;
    private readonly List<Cell> _solutionPath;

    public PathPuzzle(PathData data, Random random)
    {
        _data = data;
        for (int row = 0; row < data.Grid.Length; row++)
        {
            for (int col = 0; col < data.Grid[row].Length; col++)
            {
                if (!Symbols.TryGetValue(data.Grid[row][col], out var symbol))
                    continue;
                _types[new Cell(col, row)] = symbol.Type;
                _solution[new Cell(col, row)] = symbol.Turns;
            }
        }
        _solutionPath = FindPath(_solution);
        if (_solutionPath.Count == 0)
            throw new InvalidDataException("Enerji yolu bulmacasının çözümü yok.");

        // Diskler karıştırılır. Yolun en az yarısı yanlış durana kadar yeniden denenir.
        do
        {
            _initial = _types.Keys.ToDictionary(cell => cell, _ => random.Next(4));
            _turns = new Dictionary<Cell, int>(_initial);
        } while (WrongCells().Count < _solutionPath.Count / 2);
    }

    public Cell StartCell => new(_data.StartCol, _data.StartRow);
    public Cell EndCell => new(_data.EndCol, _data.EndRow);
    public Direction StartSide => _data.StartSide;
    public Direction EndSide => _data.EndSide;
    public int Rows => _data.Grid.Length;
    public int Columns => _data.Grid[0].Length;
    public IEnumerable<Cell> Cells => _types.Keys;
    public override bool IsSolved => FindPath(_turns).Count > 0;

    public DiscType TypeAt(Cell cell) => _types[cell];

    /// <summary>Diskin saat yönünde kaç çeyrek tur döndüğü (0-3).</summary>
    public int TurnsAt(Cell cell) => _turns[cell];

    public override void Reset() => _turns = new Dictionary<Cell, int>(_initial);

    public override void Solve() => _turns = new Dictionary<Cell, int>(_solution);

    /// <summary>Diski saat yönünde çeyrek tur çevirir. O hücrede disk yoksa false döner.</summary>
    public bool Rotate(Cell cell)
    {
        if (!_turns.ContainsKey(cell))
            return false;
        _turns[cell] = (_turns[cell] + 1) % 4;
        return true;
    }

    /// <summary>Şu an enerji alan diskler.</summary>
    public HashSet<Cell> PoweredCells() => Explore(_turns).Keys.ToHashSet();

    /// <summary>Enerjinin girişten çıkışa izlediği yol. Çözülmediyse boş liste.</summary>
    public List<Cell> EnergyPath() => FindPath(_turns);

    /// <summary>İpucu: çözüm yolunda yanlış duran ilk disk.</summary>
    public Cell? NextHint()
    {
        List<Cell> wrong = WrongCells();
        return wrong.Count > 0 ? wrong[0] : null;
    }

    private bool HasSide(Dictionary<Cell, int> turns, Cell cell, Direction side) =>
        _types.TryGetValue(cell, out DiscType type) &&
        BaseSides[type].Any(s => s.Turn(turns[cell]) == side);

    /// <summary>Girişten başlayıp bağlı disklere yayılır (BFS). Sonuç: disk → enerjinin geldiği disk.</summary>
    private Dictionary<Cell, Cell> Explore(Dictionary<Cell, int> turns)
    {
        var cameFrom = new Dictionary<Cell, Cell>();
        if (!HasSide(turns, StartCell, StartSide))
            return cameFrom;

        cameFrom[StartCell] = StartCell;
        var queue = new Queue<Cell>();
        queue.Enqueue(StartCell);
        while (queue.Count > 0)
        {
            Cell cell = queue.Dequeue();
            foreach (Direction side in Enum.GetValues<Direction>())
            {
                Cell next = cell.Next(side);
                if (cameFrom.ContainsKey(next) || !HasSide(turns, cell, side) || !HasSide(turns, next, side.Opposite()))
                    continue;
                cameFrom[next] = cell;
                queue.Enqueue(next);
            }
        }
        return cameFrom;
    }

    private List<Cell> FindPath(Dictionary<Cell, int> turns)
    {
        var path = new List<Cell>();
        Dictionary<Cell, Cell> cameFrom = Explore(turns);
        if (!cameFrom.ContainsKey(EndCell) || !HasSide(turns, EndCell, EndSide))
            return path;
        for (Cell cell = EndCell; ; cell = cameFrom[cell])
        {
            path.Insert(0, cell);
            if (cell == StartCell)
                return path;
        }
    }

    /// <summary>Çözüm yolunda, enerjiyi geçirmeyen yönde duran diskler (giriş tarafından başlayarak).</summary>
    private List<Cell> WrongCells()
    {
        var wrong = new List<Cell>();
        for (int i = 0; i < _solutionPath.Count; i++)
        {
            Cell cell = _solutionPath[i];
            Direction entry = i == 0 ? StartSide : SideTowards(cell, _solutionPath[i - 1]);
            Direction exit = i == _solutionPath.Count - 1 ? EndSide : SideTowards(cell, _solutionPath[i + 1]);
            if (!HasSide(_turns, cell, entry) || !HasSide(_turns, cell, exit))
                wrong.Add(cell);
        }
        return wrong;
    }

    private static Direction SideTowards(Cell from, Cell to) =>
        Enum.GetValues<Direction>().First(side => from.Next(side) == to);
}
