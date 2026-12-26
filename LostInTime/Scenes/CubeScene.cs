using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>
/// 2. bölüm, Zaman Küpü: Tik dev bir küpün içinde hapistir. Diskler çevrilip enerji bir sonraki yüzeye
/// ulaştırılınca yerçekimi döner ve o duvar zemin olur. Son duvardaki kapıdan kaçılır.
/// </summary>
public class CubeScene : GameScene
{
    private const double Pitch = 1.3, WallY = 6.4, DiscRadius = 0.6; // Blender/cube.py ile aynı ölçüler
    private const double TurnSpeed = 6; // saniyede çeyrek tur

    private static readonly Color EnergyColor = ColorTranslator.FromHtml("#38E8FF");
    private static readonly Point3 HatchCenter = new(4.1, WallY, 4.5);
    private static readonly string[] SheetNames = { "disc_floor", "disc_left", "disc_right" };

    // Tik'in her yüzeyde bulmaca çözerken durduğu yer
    private static readonly Point3[] StagePoints = { new(0.9, 0.4), new(0, 0.5, 0.8), new(5.85, WallY, 0.8) };

    private readonly Dictionary<Cell, double>[] _shownTurns;
    private readonly Dictionary<Cell, int>[] _targetTurns;
    private readonly HashSet<Cell>[] _powered;
    private Cell? _hoverCell, _hintCell;
    private double _hatchOpening; // 0 kapalı, 1 açık

    public CubeScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random = null)
        : base(level, definitions, stage, random)
    {
        for (int i = 0; i < stage; i++)
            Puzzles[i].Solve();
        _targetTurns = Puzzles.Cast<PathPuzzle>().Select(p => p.Cells.ToDictionary(cell => cell, p.TurnsAt)).ToArray();
        _shownTurns = _targetTurns.Select(turns => turns.ToDictionary(t => t.Key, t => (double)t.Value)).ToArray();
        _powered = Puzzles.Cast<PathPuzzle>().Select((p, i) => i <= stage ? p.PoweredCells() : new HashSet<Cell>()).ToArray();
    }

    private PathPuzzle Current => (PathPuzzle)CurrentPuzzle;

    protected override double ViewHeight => 8.9;
    protected override bool IsBubbleInCorner => true;

    /// <summary>Kamera, üzerinde oynanan yüzeye yaklaşır.</summary>
    protected override (double X, double Y) FocusOf(int stage) => stage switch
    {
        0 => (4.525, 1.0),
        1 => (3.5, 3.7),
        _ => (5.5, 3.7)
    };

    /// <summary>Diskin ortası: 0 zemin, 1 sol duvar, 2 sağ duvar.</summary>
    public static Point3 CellPoint(int stage, Cell cell)
    {
        double u = (cell.Col + 0.5) * Pitch, v = (3 - cell.Row + 0.5) * Pitch;
        return stage switch
        {
            0 => new Point3(0.2 + u, 1.0 + v),
            1 => new Point3(0, 1.0 + u, 0.6 + v),
            _ => new Point3(0.2 + u, WallY, 0.6 + v)
        };
    }

    // ---------------------------------------------------------------- Oynanış

    protected override void OnPuzzleStarted()
    {
        _powered[Stage] = Current.PoweredCells();
        Prompt = Stage switch
        {
            0 => "Enerjiyi sol duvara ulaştır",
            1 => "Enerjiyi sağ duvara ulaştır",
            _ => "Enerjiyi çıkış kapısına ulaştır"
        };
    }

    public override void MouseMove(PointF location)
    {
        _hoverCell = IsPlaying ? DiscAt(location) : null;
        IsHandCursor = _hoverCell is not null;
    }

    public override void MouseDown(PointF location)
    {
        if (IsPlaying && DiscAt(location) is Cell cell)
            RotateDisc(cell);
    }

    /// <summary>Fareyi üzerinde oynanan yüzeye izdüşürür ve altındaki diski bulur.</summary>
    private Cell? DiscAt(PointF location)
    {
        Point3 point = Stage switch
        {
            0 => Camera.ToFloor(location),
            1 => Camera.ToLeftWall(location),
            _ => Camera.ToRightWall(location, WallY)
        };
        foreach (Cell cell in Current.Cells)
        {
            if (point.DistanceTo(CellPoint(Stage, cell)) <= DiscRadius)
                return cell;
        }
        return null;
    }

    public void RotateDisc(Cell cell)
    {
        if (!IsPlaying || !Current.Rotate(cell))
            return;
        _targetTurns[Stage][cell]++;
        SoundService.Play(Sound.Rotate);
        int before = _powered[Stage].Count;
        _powered[Stage] = Current.PoweredCells();
        if (_powered[Stage].Count > before)
            SoundService.Play(Sound.Power);
        if (_hintCell is not null && Current.NextHint() != _hintCell)
            _hintCell = null;
        if (Current.IsSolved)
            FinishPuzzle();
    }

    public override bool ShowHint()
    {
        _hintCell = IsPlaying ? Current.NextHint() : null;
        return _hintCell is not null;
    }

    public override void Restart()
    {
        base.Restart();
        _hintCell = null;
        foreach (Cell cell in Current.Cells)
            _targetTurns[Stage][cell] += (Current.TurnsAt(cell) - _targetTurns[Stage][cell] % 4 + 4) % 4;
        _powered[Stage] = Current.PoweredCells();
    }

    protected override void OnUpdate(double seconds)
    {
        for (int stage = 0; stage < _shownTurns.Length; stage++)
        {
            foreach (var (cell, target) in _targetTurns[stage])
                _shownTurns[stage][cell] = Math.Min(target, _shownTurns[stage][cell] + TurnSpeed * seconds);
        }
    }

    // ---------------------------------------------------------------- Tik'in kaçışı

    protected override void PlaceTik()
    {
        int stage = Math.Min(Stage, StagePoints.Length - 1);
        Tik.Position = StagePoints[stage];
        Tik.Surface = (TikSurface)stage;
        Tik.Opacity = stage == 0 ? 0 : 1;
    }

    /// <summary>İlk açılışta Tik küpün içine yukarıdan düşer.</summary>
    protected override async Task Arrive()
    {
        if (Stage > 0)
        {
            await Animator.Wait(0.6);
            return;
        }
        SoundService.Play(Sound.Portal);
        Tik.Opacity = 1;
        await Animator.Run(0.6, t => Tik.Position = StagePoints[0] + new Point3(0, 0, 6 * (1 - t * t)));
        Flash(0.35);
        Effects.Sparkle(StagePoints[0], EnergyColor, 24, 2.2);
        SoundService.Play(Sound.Push);
        await Animator.Wait(0.7);
    }

    protected override Task Celebrate(int stage)
    {
        SoundService.Play(Sound.Correct);
        foreach (Cell cell in ((PathPuzzle)Puzzles[stage]).EnergyPath())
            Effects.Sparkle(CellPoint(stage, cell), EnergyColor, 6, 1.0);
        if (stage == 0) // sevinme animasyonu yalnızca zeminde çekildi
            Tik.Cheer();
        return Animator.Wait(1.3);
    }

    protected override async Task MoveToNextStage(int stage)
    {
        if (stage == 0)
        {
            await Tik.WalkTo(new Point3(0.5, 0.5));
            TurnGravity(TikSurface.LeftWall, new Point3(0, 0.5, 0.3));
        }
        else
        {
            await Tik.WalkTo(new Point3(0, 0.5, 0.3));
            await Tik.WalkTo(new Point3(0, 5.9, 0.3));
            TurnGravity(TikSurface.RightWall, new Point3(0.5, WallY, 0.3));
            await Animator.Wait(0.5);
            await Tik.WalkTo(new Point3(StagePoints[2].X, WallY, 0.3));
        }
        await Tik.WalkTo(StagePoints[stage + 1]);
    }

    private void TurnGravity(TikSurface surface, Point3 position)
    {
        _ = MoveCamera(FocusOf((int)surface), 1.4);
        SoundService.Play(Sound.Portal);
        Flash();
        Tik.Surface = surface;
        Tik.Position = position;
        Tik.Stand();
    }

    protected override async Task Escape()
    {
        SoundService.Play(Sound.Gear);
        await Animator.Run(1.1, t => _hatchOpening = t);
        Effects.Sparkle(HatchCenter, ColorTranslator.FromHtml("#C084FC"), 40, 2.6);
        await Tik.WalkTo(new Point3(StagePoints[2].X, WallY, HatchCenter.Z), 2.8);
        await Tik.WalkTo(HatchCenter, 2.8);
        SoundService.Play(Sound.Portal);
        await Animator.Run(0.5, t =>
        {
            Tik.Size = 1 - 0.7 * t;
            Tik.Opacity = 1 - t;
        });
        Flash(0.8);
        await Animator.Wait(0.5);
    }

    // ---------------------------------------------------------------- Çizim

    protected override void AddItems()
    {
        const double behind = 20; // diskler ve kapı yüzeye gömülüdür, her şeyin arkasında kalır
        for (int stage = 0; stage < Puzzles.Length; stage++)
        {
            var puzzle = (PathPuzzle)Puzzles[stage];
            SpriteSheet sheet = Pack.Sprite(SheetNames[stage]);
            foreach (Cell cell in puzzle.Cells)
            {
                double turns = _shownTurns[stage][cell];
                bool isLit = _powered[stage].Contains(cell) && turns == _targetTurns[stage][cell] && stage <= Stage;
                int row = sheet.RowOf(puzzle.TypeAt(cell) + (isLit ? "Lit" : ""));
                AddSprite(sheet, CellPoint(stage, cell), row, (int)Math.Round(turns * sheet.Frames / 4) % sheet.Frames, depthOffset: behind);
            }
        }

        SpriteSheet hatch = Pack.Sprite("hatch"), swirl = Pack.Sprite("hatch_open");
        if (_hatchOpening >= 1)
            AddSprite(swirl, HatchCenter, 0, swirl.FrameAt(Time), depthOffset: behind);
        else
            AddSprite(hatch, HatchCenter, 0, (int)(_hatchOpening * (hatch.Frames - 1)), depthOffset: behind);

        AddItem(default, DrawConduits, behind - 1);
        if (_hoverCell is Cell hover && IsPlaying)
            AddItem(CellPoint(Stage, hover), g => DrawOutline(g, DiscCircle(hover), ThemeManager.Accent, 0.7), behind / 2);
        if (_hintCell is Cell hint && IsPlaying)
            AddItem(CellPoint(Stage, hint), g => DrawOutline(g, DiscCircle(hint), ThemeManager.Warning, 0.4 + 0.6 * Pulse()), behind / 2);
    }

    /// <summary>Yüzeyler arasındaki kablolar, enerji oraya ulaşınca parlar.</summary>
    private void DrawConduits(Graphics g)
    {
        double strength = 0.75 + 0.25 * Pulse(1.6);
        Line(new Point3(5.65, 1.65), new Point3(5.42, 1.65));
        if (IsSolved(0))
        {
            Line(new Point3(0.2, 4.25), new Point3(0.02, 4.25));
            Line(new Point3(0, 4.25, 0.02), new Point3(0, 4.25, 0.6));
        }
        if (IsSolved(1))
        {
            Line(new Point3(0, 6.2, 3.85), new Point3(0, 6.38, 3.85));
            Line(new Point3(0.02, WallY, 3.85), new Point3(0.2, WallY, 3.85));
        }
        if (IsSolved(2))
            Line(new Point3(4.75, WallY, 3.2), new Point3(4.75, WallY, 3.54));

        void Line(Point3 from, Point3 to) => DrawGlowLine(g, from, to, EnergyColor, 0.05, strength);
        bool IsSolved(int stage) => stage < Stage || (stage == Stage && Puzzles[stage].IsSolved);
    }

    private IEnumerable<Point3> DiscCircle(Cell cell)
    {
        Point3 center = CellPoint(Stage, cell);
        for (int i = 0; i < 28; i++)
        {
            double angle = i * 2 * Math.PI / 28, u = DiscRadius * Math.Cos(angle), v = DiscRadius * Math.Sin(angle);
            yield return center + (Stage == 0 ? new Point3(u, v) : Stage == 1 ? new Point3(0, u, v) : new Point3(u, 0, v));
        }
    }
}
