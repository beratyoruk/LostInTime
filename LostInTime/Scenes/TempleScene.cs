using System.Drawing.Drawing2D;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>
/// 4. bölüm, Unutulmuş Tapınak: oyuncu Tik'i ok tuşlarıyla (veya fareyle) yürütür ve taş blokları
/// mühürlerin üzerine iter.
/// </summary>
public class TempleScene : IslandScene
{
    private const double StepSpeed = 3.6, PushSpeed = 2.6;

    private readonly Point3[][] _blockPositions;    // taşların ekrandaki yerleri (iterken kayar)
    private readonly double[] _sinking;             // çözülen adada taşların yere gömülmesi (0-1)
    private readonly Queue<Direction> _path = new();
    private Direction? _hintDirection;
    private double _hintUntil;
    private bool _isMoving;
    private int _moveCount;
    private Cell? _hoverCell;

    public TempleScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random = null)
        : base(level, definitions, stage, random)
    {
        for (int i = 0; i < stage; i++)
            Puzzles[i].Solve();
        _sinking = Puzzles.Select((_, i) => i < stage ? 1.0 : 0.0).ToArray();
        _blockPositions = Puzzles.Select((puzzle, i) =>
            ((PushPuzzle)puzzle).Blocks.Select(cell => CellPoint(i, cell)).ToArray()).ToArray();
    }

    private PushPuzzle Current => (PushPuzzle)CurrentPuzzle;

    public static Point3 CellPoint(int stage, Cell cell) => Islands[stage] + new Point3(-2.5 + cell.Col, 2.5 - cell.Row);

    /// <summary>Tik bulmacaya @ işaretli kareden başlar.</summary>
    protected override Point3 StagePoint(int stage) => CellPoint(stage, ((PushPuzzle)Puzzles[stage]).Player);

    protected override bool IsBubbleInCorner => true;

    // ---------------------------------------------------------------- Yürüme ve itme

    protected override void OnPuzzleStarted()
    {
        _moveCount = 0;
        ShowProgress();
    }

    private void ShowProgress()
    {
        int placed = Current.Blocks.Count(Current.Seals.Contains);
        Prompt = $"Mühürler: {placed} / {Current.Seals.Count}";
    }

    public override bool KeyDown(Keys key)
    {
        Direction? direction = key switch
        {
            Keys.Up or Keys.W => Direction.Up,
            Keys.Right or Keys.D => Direction.Right,
            Keys.Down or Keys.S => Direction.Down,
            Keys.Left or Keys.A => Direction.Left,
            _ => null
        };
        if (direction is null)
            return false;
        _path.Clear();
        _path.Enqueue(direction.Value); // Tik adımını bitirirken basılan tuş kaybolmaz
        _ = FollowPath();
        return true;
    }

    public override void MouseMove(PointF location)
    {
        Cell? cell = IsPlaying ? CellAt(location) : null;
        _hoverCell = cell is Cell c && PathTo(c) is not null ? cell : null;
        IsHandCursor = _hoverCell is not null;
    }

    public override void MouseDown(PointF location)
    {
        if (!IsPlaying || CellAt(location) is not Cell cell || PathTo(cell) is not List<Direction> path)
            return;
        _path.Clear();
        foreach (Direction direction in path)
            _path.Enqueue(direction);
        _ = FollowPath();
    }

    private Cell? CellAt(PointF location)
    {
        Point3 local = Camera.ToFloor(location) - Islands[Math.Min(Stage, Islands.Length - 1)];
        var cell = new Cell((int)Math.Floor(local.X + 3), (int)Math.Floor(3 - local.Y));
        return IsOnBoard(cell) ? cell : null;
    }

    /// <summary>Tıklanan kareye giden yol. Yandaki taşa tıklanırsa Tik onu iter.</summary>
    private List<Direction>? PathTo(Cell cell)
    {
        if (Current.Blocks.Contains(cell))
        {
            foreach (Direction direction in Enum.GetValues<Direction>())
            {
                if (Current.Player.Next(direction) == cell)
                    return new List<Direction> { direction };
            }
            return null;
        }
        return cell == Current.Player ? null : Current.FindWalk(cell);
    }

    private async Task FollowPath()
    {
        if (_isMoving)
            return;
        _isMoving = true;
        while (IsPlaying && _path.TryDequeue(out Direction direction))
            await Step(direction);
        _isMoving = false;
    }

    private async Task Step(Direction direction)
    {
        List<Cell> before = Current.Blocks.ToList();
        MoveResult result = Current.Move(direction);
        if (result == MoveResult.Blocked)
        {
            _path.Clear();
            SoundService.Play(Sound.Blocked);
            return;
        }

        _moveCount++;
        _hintDirection = null;
        int stage = Stage;
        Point3 target = CellPoint(stage, Current.Player);
        if (result == MoveResult.Walked)
        {
            SoundService.Play(Sound.Step);
            await Tik.WalkTo(target, StepSpeed);
        }
        else
        {
            SoundService.Play(Sound.Push);
            int block = Enumerable.Range(0, before.Count).First(i => before[i] != Current.Blocks[i]);
            Point3 from = CellPoint(stage, before[block]), to = CellPoint(stage, Current.Blocks[block]);
            _ = Animator.Run(1 / PushSpeed, t => _blockPositions[stage][block] = Point3.Lerp(from, to, t));
            await Tik.PushTo(target, PushSpeed);
            if (Current.Seals.Contains(Current.Blocks[block]))
            {
                SoundService.Play(Sound.Power);
                Effects.Sparkle(to + new Point3(0, 0, 0.9), ColorTranslator.FromHtml("#2DD4BF"));
            }
        }

        ShowProgress();
        if (Current.IsSolved)
        {
            _path.Clear();
            FinishPuzzle();
        }
    }

    // ---------------------------------------------------------------- Geri al, baştan, ipucu

    public override bool HasUndo => true;
    public override bool CanUndo => IsPlaying && !_isMoving && Current.CanUndo;

    public override void Undo()
    {
        if (CanUndo && Current.Undo())
            ShowPuzzleState();
    }

    public override void Restart()
    {
        if (!IsPlaying || _isMoving)
            return;
        base.Restart();
        ShowPuzzleState();
    }

    /// <summary>Tik'i ve taşları bulmacadaki yerlerine koyar.</summary>
    private void ShowPuzzleState()
    {
        _path.Clear();
        _hintDirection = null;
        SoundService.Play(Sound.Step);
        Tik.Position = CellPoint(Stage, Current.Player);
        for (int i = 0; i < Current.Blocks.Count; i++)
            _blockPositions[Stage][i] = CellPoint(Stage, Current.Blocks[i]);
        ShowProgress();
    }

    public override bool ShowHint()
    {
        if (!IsPlaying || _isMoving)
            return false;
        if (Current.FindSolution() is not { Count: > 0 } solution)
        {
            Say("Bir taş sıkıştı, buradan çözülmez. \"Geri Al\" ile dönelim.", 6);
            return false;
        }
        _hintDirection = solution[0];
        _hintUntil = Time + 5;
        return true;
    }

    // ---------------------------------------------------------------- Çözülünce

    /// <summary>Taşlar mühürlere gömülür; böylece Tik'in yolu açılır.</summary>
    protected override async Task Celebrate(int stage)
    {
        SoundService.Play(Sound.Gear);
        await Animator.Run(0.9, t => _sinking[stage] = t);
        await base.Celebrate(stage);
    }

    protected override async Task WalkToExit(int stage)
    {
        var puzzle = (PushPuzzle)Puzzles[stage];
        Cell cell = puzzle.Player;
        foreach (Direction direction in puzzle.FindWalk(puzzle.Exit, ignoreBlocks: true) ?? new List<Direction>())
        {
            cell = cell.Next(direction);
            await Tik.WalkTo(CellPoint(stage, cell), StepSpeed);
        }
    }

    // ---------------------------------------------------------------- Çizim

    protected override void AddItems()
    {
        base.AddItems();
        SpriteSheet seal = Pack.Sprite("seal"), pillar = Pack.Sprite("pillar"), block = Pack.Sprite("block"), sink = Pack.Sprite("block_sink");
        for (int stage = 0; stage < Puzzles.Length; stage++)
        {
            var puzzle = (PushPuzzle)Puzzles[stage];
            foreach (Cell cell in puzzle.Seals)
                AddSprite(seal, CellPoint(stage, cell), 0, seal.FrameAt(Time + cell.Col), depthOffset: 5);
            foreach (Cell cell in puzzle.Pillars)
                AddSprite(pillar, CellPoint(stage, cell), 0, (cell.Col * 2 + cell.Row) % pillar.Frames);
            for (int i = 0; i < puzzle.Blocks.Count; i++)
            {
                if (_sinking[stage] > 0)
                    AddSprite(sink, _blockPositions[stage][i], 0, (int)(_sinking[stage] * (sink.Frames - 1)), depthOffset: 4 * _sinking[stage]);
                else
                    AddSprite(block, _blockPositions[stage][i], puzzle.Seals.Contains(puzzle.Blocks[i]) ? 1 : 0);
            }
        }

        if (!IsPlaying)
            return;
        if (_hoverCell is Cell hover && !_isMoving)
            AddItem(CellPoint(Stage, hover), g => DrawOutline(g, FloorSquare(CellPoint(Stage, hover)), ThemeManager.Accent, 0.6), 4);
        if (_moveCount < 3 && !_isMoving) // ilk adımlarda hangi tuşun nereye götürdüğü görünsün
        {
            foreach (Direction direction in Enum.GetValues<Direction>())
                AddKey(direction);
        }
        if (_hintDirection is Direction hint && Time < _hintUntil)
            AddArrow(hint, ThemeManager.Warning, 0.5 + 0.5 * Pulse());
    }

    /// <summary>Tik'in yanındaki kareye, onu oraya götüren tuşu çizer.</summary>
    private void AddKey(Direction direction)
    {
        Cell target = Current.Player.Next(direction);
        if (Current.Blocks.Contains(target) || Current.Pillars.Contains(target) || !IsOnBoard(target))
            return;
        string key = direction switch { Direction.Up => "↑", Direction.Right => "→", Direction.Down => "↓", _ => "←" };
        Point3 center = CellPoint(Stage, target);
        AddItem(center, g => DrawKeyCap(g, Camera.ToScreen(center), key), -20); // her şeyin önünde
    }

    private void DrawKeyCap(Graphics g, PointF center, string text)
    {
        float size = 30 * UiScale;
        var box = new RectangleF(center.X - size / 2, center.Y - size / 2, size, size);
        using GraphicsPath path = ThemeManager.RoundedRectangle(box, 7 * UiScale);
        using var fill = new SolidBrush(Color.FromArgb(235, ThemeManager.Background));
        using var border = new Pen(ThemeManager.Accent, 1.6f * UiScale);
        using var brush = new SolidBrush(ThemeManager.Text);
        using var font = new Font("Segoe UI Semibold", 13f * UiScale * 96 / 72, GraphicsUnit.Pixel);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.FillPath(fill, path);
        g.DrawPath(border, path);
        g.DrawString(text, font, brush, box, format);
    }

    private bool IsOnBoard(Cell cell) => cell.Col >= 0 && cell.Col < Current.Columns && cell.Row >= 0 && cell.Row < Current.Rows;

    /// <summary>Tik'in yanındaki kareye yere yatık bir ok çizer.</summary>
    private void AddArrow(Direction direction, Color color, double strength)
    {
        Cell target = Current.Player.Next(direction);
        if (!IsOnBoard(target))
            return;
        Point3 center = CellPoint(Stage, target);
        Point3 forward = direction switch
        {
            Direction.Up => new Point3(0, 1), Direction.Right => new Point3(1, 0),
            Direction.Down => new Point3(0, -1), _ => new Point3(-1, 0)
        };
        Point3 At(double along, double side) =>
            center + new Point3(forward.X * along - forward.Y * side, forward.Y * along + forward.X * side);
        Point3[] arrow = { At(0.34, 0), At(0, 0.3), At(0, 0.12), At(-0.3, 0.12), At(-0.3, -0.12), At(0, -0.12), At(0, -0.3) };
        AddItem(center, g => DrawOutline(g, arrow, color, strength), 3);
    }
}
