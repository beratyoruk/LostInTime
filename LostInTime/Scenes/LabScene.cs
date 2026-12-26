using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>3. bölüm, Geleceğin Laboratuvarı: aynalar çevrilir, lazer enerji kürelerini yakar.</summary>
public class LabScene : IslandScene
{
    private const double BeamHeight = 0.5;
    private const double TurnSpeed = 5; // saniyede çeyrek tur

    private static readonly Color BeamColor = ColorTranslator.FromHtml("#22F0C8");

    private readonly Dictionary<Cell, double>[] _shownTurns;    // aynanın ekrandaki dönüşü (çeyrek tur)
    private readonly Dictionary<Cell, int>[] _targetTurns;
    private readonly HashSet<BeamPart>[] _beams;                // yalnızca ayna dönünce yeniden hesaplanır
    private readonly HashSet<Cell>[] _litOrbs;
    private Cell? _hoverCell, _hintCell;

    public LabScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random = null)
        : base(level, definitions, stage, random)
    {
        for (int i = 0; i < stage; i++)
            Puzzles[i].Solve();
        _targetTurns = Puzzles.Select(puzzle => TurnsOf((LaserPuzzle)puzzle)).ToArray();
        _shownTurns = _targetTurns.Select(turns => turns.ToDictionary(t => t.Key, t => (double)t.Value)).ToArray();
        _beams = Puzzles.Select(puzzle => ((LaserPuzzle)puzzle).Trace()).ToArray();
        _litOrbs = Puzzles.Select(puzzle => ((LaserPuzzle)puzzle).LitOrbs()).ToArray();
    }

    private LaserPuzzle Current => (LaserPuzzle)CurrentPuzzle;

    private static Dictionary<Cell, int> TurnsOf(LaserPuzzle puzzle) => puzzle.Pieces
        .Where(p => p.Value is LaserPiece.Mirror or LaserPiece.Splitter)
        .ToDictionary(p => p.Key, p => puzzle.IsSlash(p.Key) ? 0 : 1);

    public static Point3 CellPoint(int stage, Cell cell) => Islands[stage] + new Point3(-2.5 + cell.Col, 2.5 - cell.Row);

    private static Point3 Step(Direction side) => side switch
    {
        Direction.Up => new Point3(0, 0.5),
        Direction.Right => new Point3(0.5, 0),
        Direction.Down => new Point3(0, -0.5),
        _ => new Point3(-0.5, 0)
    };

    // ---------------------------------------------------------------- Oynanış

    protected override void OnPuzzleStarted() => ShowProgress();

    private void ShowProgress()
    {
        int total = Current.Pieces.Values.Count(piece => piece == LaserPiece.Orb);
        Prompt = $"Enerji küreleri: {_litOrbs[Stage].Count} / {total}";
    }

    public override void MouseMove(PointF location)
    {
        _hoverCell = IsPlaying ? MirrorAt(location) : null;
        IsHandCursor = _hoverCell is not null;
    }

    public override void MouseDown(PointF location)
    {
        if (IsPlaying && MirrorAt(location) is Cell cell)
            RotateMirror(cell);
    }

    private Cell? MirrorAt(PointF location)
    {
        Cell? nearest = null;
        double best = 0.62 * Camera.Scale;
        foreach (Cell cell in _targetTurns[Stage].Keys)
        {
            PointF center = Camera.ToScreen(CellPoint(Stage, cell) + new Point3(0, 0, 0.4));
            double distance = Math.Sqrt(Math.Pow(location.X - center.X, 2) + Math.Pow(location.Y - center.Y, 2));
            if (distance < best)
                (nearest, best) = (cell, distance);
        }
        return nearest;
    }

    public void RotateMirror(Cell cell)
    {
        if (!IsPlaying || !Current.Rotate(cell))
            return;
        _targetTurns[Stage][cell]++;
        SoundService.Play(Sound.Rotate);
        int litBefore = _litOrbs[Stage].Count;
        TraceBeams();
        if (_litOrbs[Stage].Count > litBefore)
        {
            SoundService.Play(Sound.Power);
            foreach (Cell orb in _litOrbs[Stage])
                Effects.Sparkle(CellPoint(Stage, orb) + new Point3(0, 0, 0.7), BeamColor);
        }
        if (Current.IsSolved)
            FinishPuzzle();
    }

    private void TraceBeams()
    {
        _beams[Stage] = Current.Trace();
        _litOrbs[Stage] = Current.LitOrbs();
        if (_hintCell is not null && Current.NextHint() != _hintCell)
            _hintCell = null;
        ShowProgress();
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
        foreach (var (cell, turn) in TurnsOf(Current)) // farklı duran aynalar geri döner
        {
            if (_targetTurns[Stage][cell] % 2 != turn)
                _targetTurns[Stage][cell]++;
        }
        TraceBeams();
    }

    protected override void OnUpdate(double seconds)
    {
        for (int stage = 0; stage < _shownTurns.Length; stage++)
        {
            foreach (var (cell, target) in _targetTurns[stage])
                _shownTurns[stage][cell] = Math.Min(target, _shownTurns[stage][cell] + TurnSpeed * seconds);
        }
    }

    // ---------------------------------------------------------------- Çizim

    protected override void AddItems()
    {
        base.AddItems();
        for (int stage = 0; stage < Puzzles.Length; stage++)
            AddBoard(stage, (LaserPuzzle)Puzzles[stage]);

        if (_hoverCell is Cell hover && IsPlaying)
            AddItem(CellPoint(Stage, hover), g => DrawOutline(g, FloorSquare(CellPoint(Stage, hover)), ThemeManager.Accent, 0.8), 0.5);
        if (_hintCell is Cell hint && IsPlaying)
            AddItem(CellPoint(Stage, hint), g => DrawOutline(g, FloorSquare(CellPoint(Stage, hint)), ThemeManager.Warning, 0.4 + 0.6 * Pulse()), 0.5);
    }

    private void AddBoard(int stage, LaserPuzzle puzzle)
    {
        foreach (var (cell, piece) in puzzle.Pieces)
        {
            Point3 position = CellPoint(stage, cell);
            switch (piece)
            {
                case LaserPiece.Emitter:
                    SpriteSheet emitter = Pack.Sprite("emitter");
                    AddSprite(emitter, position, emitter.RowOf(puzzle.EmitterDirection.ToString()));
                    break;
                case LaserPiece.Crystal:
                    AddSprite(Pack.Sprite("crystal"), position);
                    break;
                case LaserPiece.Orb:
                    SpriteSheet orb = Pack.Sprite("orb");
                    AddSprite(orb, position, _litOrbs[stage].Contains(cell) ? 1 : 0, orb.FrameAt(Time));
                    break;
                default:
                    SpriteSheet mirror = Pack.Sprite(piece == LaserPiece.Mirror ? "mirror" : "splitter");
                    int frame = (int)Math.Round(_shownTurns[stage][cell] * mirror.Frames / 2) % mirror.Frames; // 180° bir tam tur
                    AddSprite(mirror, position, 0, frame);
                    break;
            }
        }

        // Işın yarım kare yarım kare çizilir; böylece öndeki aynanın arkasından geçer.
        double strength = 0.82 + 0.18 * Math.Sin(Time * 22);
        foreach (BeamPart part in _beams[stage])
        {
            Point3 center = CellPoint(stage, part.Cell) + new Point3(0, 0, BeamHeight), edge = center + Step(part.Side);
            AddItem(Point3.Lerp(center, edge, 0.5), g => DrawGlowLine(g, center, edge, BeamColor, 0.045, strength), -0.05);
        }
    }
}
