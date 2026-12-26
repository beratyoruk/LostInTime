namespace LostInTime.Puzzles;

/// <summary>@ Tik'in başlangıcı, $ taş blok, o mühür, # sütun, E çıkış, nokta boş kare.</summary>
public record PushData(string[] Grid);

public enum MoveResult { Blocked, Walked, Pushed }

/// <summary>
/// 4. bölüm: Tik taş blokları iter (çekemez) ve hepsini mühürlerin üzerine getirir.
/// </summary>
public class PushPuzzle : Puzzle
{
    private const int SearchLimit = 200_000; // ipucu ararken bakılacak en fazla durum sayısı

    private readonly HashSet<Cell> _pillars = new();
    private readonly HashSet<Cell> _seals = new();
    private readonly List<Cell> _startBlocks = new();
    private readonly Stack<(Cell Player, List<Cell> Blocks)> _history = new();
    private readonly Cell _startPlayer;
    private List<Cell> _blocks = new();

    public PushPuzzle(PushData data)
    {
        Rows = data.Grid.Length;
        Columns = data.Grid[0].Length;
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                var cell = new Cell(col, row);
                switch (data.Grid[row][col])
                {
                    case '#': _pillars.Add(cell); break;
                    case 'o': _seals.Add(cell); break;
                    case '$': _startBlocks.Add(cell); break;
                    case '@': _startPlayer = cell; break;
                    case 'E': Exit = cell; break;
                }
            }
        }
        if (_startBlocks.Count == 0 || _startBlocks.Count != _seals.Count)
            throw new InvalidDataException("Taş bulmacasında blok ve mühür sayısı eşit olmalı.");
        Reset();
    }

    public int Rows { get; }
    public int Columns { get; }
    public Cell Player { get; private set; }
    public Cell Exit { get; }

    /// <summary>Blokların sırası hiç değişmez; böylece ekrandaki taş ile listedeki taş hep aynıdır.</summary>
    public IReadOnlyList<Cell> Blocks => _blocks;
    public IReadOnlyCollection<Cell> Seals => _seals;
    public IReadOnlyCollection<Cell> Pillars => _pillars;
    public bool CanUndo => _history.Count > 0;
    public override bool IsSolved => _blocks.All(_seals.Contains);

    public override void Reset()
    {
        _blocks = new List<Cell>(_startBlocks);
        Player = _startPlayer;
        _history.Clear();
    }

    public override void Solve()
    {
        _blocks = _seals.ToList();
        Player = Exit;
        _history.Clear();
    }

    public MoveResult Move(Direction direction)
    {
        Cell target = Player.Next(direction);
        if (!IsFloor(target))
            return MoveResult.Blocked;

        int block = _blocks.IndexOf(target);
        if (block >= 0)
        {
            Cell behind = target.Next(direction);
            if (!IsFloor(behind) || _blocks.Contains(behind))
                return MoveResult.Blocked;
        }

        _history.Push((Player, new List<Cell>(_blocks)));
        Player = target;
        if (block < 0)
            return MoveResult.Walked;
        _blocks[block] = target.Next(direction);
        return MoveResult.Pushed;
    }

    /// <summary>Son adımı geri alır.</summary>
    public bool Undo()
    {
        if (_history.Count == 0)
            return false;
        (Player, _blocks) = _history.Pop();
        return true;
    }

    private bool IsFloor(Cell cell) =>
        cell.Col >= 0 && cell.Col < Columns && cell.Row >= 0 && cell.Row < Rows && !_pillars.Contains(cell);

    /// <summary>Tik'in hiçbir taşı itmeden hedef kareye gidebileceği en kısa yol; yoksa null.</summary>
    public List<Direction>? FindWalk(Cell target, bool ignoreBlocks = false)
    {
        var cameFrom = new Dictionary<Cell, (Cell Cell, Direction Direction)>();
        var queue = new Queue<Cell>();
        queue.Enqueue(Player);
        cameFrom[Player] = (Player, Direction.Up);
        while (queue.Count > 0)
        {
            Cell cell = queue.Dequeue();
            if (cell == target)
            {
                var path = new List<Direction>();
                for (; cell != Player; cell = cameFrom[cell].Cell)
                    path.Insert(0, cameFrom[cell].Direction);
                return path;
            }
            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                Cell next = cell.Next(direction);
                if (cameFrom.ContainsKey(next) || !IsFloor(next) || (!ignoreBlocks && _blocks.Contains(next)))
                    continue;
                cameFrom[next] = (cell, direction);
                queue.Enqueue(next);
            }
        }
        return null;
    }

    /// <summary>
    /// Bulunulan durumdan en kısa çözümü arar (BFS). Bir taş köşeye sıkıştıysa çözüm kalmaz ve null döner.
    /// </summary>
    public List<Direction>? FindSolution()
    {
        // Durum = Tik'in yeri + taşların yerleri (sıralı), tek bir metin anahtarı olarak
        var start = (Player, Blocks: _blocks.OrderBy(Order).ToArray());
        var cameFrom = new Dictionary<string, (string Previous, Direction Direction)> { [Key(start.Player, start.Blocks)] = ("", Direction.Up) };
        var queue = new Queue<(Cell Player, Cell[] Blocks)>();
        queue.Enqueue(start);

        while (queue.Count > 0 && cameFrom.Count < SearchLimit)
        {
            var (player, blocks) = queue.Dequeue();
            string key = Key(player, blocks);
            if (blocks.All(_seals.Contains))
            {
                var moves = new List<Direction>();
                for (string k = key; cameFrom[k].Previous != ""; k = cameFrom[k].Previous)
                    moves.Insert(0, cameFrom[k].Direction);
                return moves;
            }

            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                Cell target = player.Next(direction);
                if (!IsFloor(target))
                    continue;
                Cell[] nextBlocks = blocks;
                int block = Array.IndexOf(blocks, target);
                if (block >= 0)
                {
                    Cell behind = target.Next(direction);
                    if (!IsFloor(behind) || blocks.Contains(behind))
                        continue;
                    nextBlocks = blocks.ToArray();
                    nextBlocks[block] = behind;
                    nextBlocks = nextBlocks.OrderBy(Order).ToArray();
                }
                if (cameFrom.TryAdd(Key(target, nextBlocks), (key, direction)))
                    queue.Enqueue((target, nextBlocks));
            }
        }
        return null;
    }

    private int Order(Cell cell) => cell.Row * Columns + cell.Col;

    private string Key(Cell player, Cell[] blocks) =>
        new(blocks.Select(Order).Prepend(Order(player)).Select(n => (char)('0' + n)).ToArray());
}
