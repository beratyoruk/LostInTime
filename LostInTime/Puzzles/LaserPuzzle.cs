namespace LostInTime.Puzzles;

/// <summary>
/// Grid çözülmüş hâli gösterir: &gt; &lt; ^ v lazer kaynağı, / \ ayna, S (/) ve Z (\) ışını ikiye
/// bölen ayna, O enerji küresi, # kristal engel, nokta boş kare.
/// </summary>
public record LaserData(string[] Grid);

public enum LaserPiece { Emitter, Mirror, Splitter, Orb, Crystal }

/// <summary>Işının, bir hücrenin ortası ile kenarı arasındaki parçası.</summary>
public readonly record struct BeamPart(Cell Cell, Direction Side);

/// <summary>3. bölüm: aynalar çevrilerek lazer bütün enerji kürelerine ulaştırılır.</summary>
public class LaserPuzzle : Puzzle
{
    private readonly Dictionary<Cell, LaserPiece> _pieces = new();
    private readonly Dictionary<Cell, bool> _solution = new(); // true: "/"  false: "\"
    private readonly Dictionary<Cell, bool> _initial;
    private readonly HashSet<Cell> _usedMirrors = new();       // çözümde ışının değdiği aynalar
    private Dictionary<Cell, bool> _mirrors;
    private Cell _emitter;
    private Direction _emitterDirection;

    public LaserPuzzle(LaserData data, Random random)
    {
        Rows = data.Grid.Length;
        Columns = data.Grid[0].Length;
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
                ReadSymbol(new Cell(col, row), data.Grid[row][col]);
        }

        _mirrors = new Dictionary<Cell, bool>(_solution);
        foreach (BeamPart part in Trace())
        {
            if (_mirrors.ContainsKey(part.Cell))
                _usedMirrors.Add(part.Cell);
        }
        if (!IsSolved)
            throw new InvalidDataException("Lazer bulmacasının çözümü yok.");

        do
        {
            _initial = _solution.Keys.ToDictionary(cell => cell, _ => random.Next(2) == 0);
            _mirrors = new Dictionary<Cell, bool>(_initial);
        } while (IsSolved || WrongMirrors().Count * 2 < _usedMirrors.Count);
    }

    public int Rows { get; }
    public int Columns { get; }
    public Cell Emitter => _emitter;
    public Direction EmitterDirection => _emitterDirection;
    public IReadOnlyDictionary<Cell, LaserPiece> Pieces => _pieces;

    public override bool IsSolved
    {
        get
        {
            HashSet<Cell> lit = LitOrbs();
            return _pieces.Where(p => p.Value == LaserPiece.Orb).All(p => lit.Contains(p.Key));
        }
    }

    /// <summary>true: ayna "/" yönünde, false: "\" yönünde.</summary>
    public bool IsSlash(Cell cell) => _mirrors[cell];

    public override void Reset() => _mirrors = new Dictionary<Cell, bool>(_initial);

    public override void Solve() => _mirrors = new Dictionary<Cell, bool>(_solution);

    public bool Rotate(Cell cell)
    {
        if (!_mirrors.ContainsKey(cell))
            return false;
        _mirrors[cell] = !_mirrors[cell];
        return true;
    }

    public HashSet<Cell> LitOrbs() => Trace()
        .Where(part => _pieces.TryGetValue(part.Cell, out LaserPiece piece) && piece == LaserPiece.Orb)
        .Select(part => part.Cell).ToHashSet();

    /// <summary>İpucu: çözümde kullanılan ama yanlış yönde duran bir ayna.</summary>
    public Cell? NextHint()
    {
        List<Cell> wrong = WrongMirrors();
        return wrong.Count > 0 ? wrong[0] : null;
    }

    private List<Cell> WrongMirrors() => _usedMirrors.Where(cell => _mirrors[cell] != _solution[cell]).ToList();

    /// <summary>Lazeri kaynaktan itibaren izler ve geçtiği bütün yarım kareleri döndürür.</summary>
    public HashSet<BeamPart> Trace()
    {
        var parts = new HashSet<BeamPart>();
        var visited = new HashSet<(Cell, Direction)>(); // aynalar arasında sonsuz döngüyü önler
        var beams = new Queue<(Cell Cell, Direction Direction)>();
        parts.Add(new BeamPart(_emitter, _emitterDirection));
        beams.Enqueue((_emitter.Next(_emitterDirection), _emitterDirection));

        while (beams.Count > 0)
        {
            var (cell, direction) = beams.Dequeue();
            bool isInside = cell.Col >= 0 && cell.Col < Columns && cell.Row >= 0 && cell.Row < Rows;
            if (!isInside || !visited.Add((cell, direction)))
                continue;

            bool hasPiece = _pieces.TryGetValue(cell, out LaserPiece piece);
            if (hasPiece && piece is LaserPiece.Crystal or LaserPiece.Emitter)
                continue; // ışın burada kesilir

            parts.Add(new BeamPart(cell, direction.Opposite())); // kareye giriş
            if (hasPiece && piece == LaserPiece.Orb)
                continue;

            if (!hasPiece || piece == LaserPiece.Splitter)
                Leave(cell, direction);
            if (hasPiece)
                Leave(cell, Reflect(direction, _mirrors[cell]));
        }
        return parts;

        void Leave(Cell cell, Direction direction)
        {
            parts.Add(new BeamPart(cell, direction));
            beams.Enqueue((cell.Next(direction), direction));
        }
    }

    private static Direction Reflect(Direction direction, bool isSlash) => direction switch
    {
        Direction.Up => isSlash ? Direction.Right : Direction.Left,
        Direction.Right => isSlash ? Direction.Up : Direction.Down,
        Direction.Down => isSlash ? Direction.Left : Direction.Right,
        _ => isSlash ? Direction.Down : Direction.Up
    };

    private void ReadSymbol(Cell cell, char symbol)
    {
        switch (symbol)
        {
            case '^': SetEmitter(cell, Direction.Up); break;
            case '>': SetEmitter(cell, Direction.Right); break;
            case 'v': SetEmitter(cell, Direction.Down); break;
            case '<': SetEmitter(cell, Direction.Left); break;
            case 'O': _pieces[cell] = LaserPiece.Orb; break;
            case '#': _pieces[cell] = LaserPiece.Crystal; break;
            case '/' or '\\':
                _pieces[cell] = LaserPiece.Mirror;
                _solution[cell] = symbol == '/';
                break;
            case 'S' or 'Z':
                _pieces[cell] = LaserPiece.Splitter;
                _solution[cell] = symbol == 'S';
                break;
        }
    }

    private void SetEmitter(Cell cell, Direction direction)
    {
        _pieces[cell] = LaserPiece.Emitter;
        _emitter = cell;
        _emitterDirection = direction;
    }
}
