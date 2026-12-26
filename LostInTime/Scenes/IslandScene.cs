using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>
/// Üç adadan oluşan sahnelerin ortak atası. Tik portaldan çıkar, her adada bir bulmaca çözer,
/// açılan köprülerden geçer ve son adadaki portaldan kaçar.
/// </summary>
public abstract class IslandScene : GameScene
{
    /// <summary>Adaların ortaları. Her ada 6x6 karedir (Blender/iso.py ile aynı).</summary>
    protected static readonly Point3[] Islands = { new(-9, 0), new(0, 0), new(0, 9) };

    private const double TravelSpeed = 3.0;
    private static readonly Point3 EntryPortal = new(-11.9, -2.5), ExitPortal = new(2.5, 11.9);

    private class BridgePiece
    {
        public Point3 Position;
        public required string Row;
        public int Variant;
        public double Opacity = 1;
    }

    private readonly List<BridgePiece> _bridge = new();
    private double _entryOpacity, _exitOpacity;

    protected IslandScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random)
        : base(level, definitions, stage, random) { }

    protected override double ViewHeight => 7.5;

    protected override (double X, double Y) FocusOf(int stage)
    {
        var (right, up) = IsoCamera.Project(Islands[stage]);
        return (right, up + 0.3);
    }

    /// <summary>Tik'in bulmaca çözülürken durduğu yer.</summary>
    protected virtual Point3 StagePoint(int stage) => Islands[stage] + new Point3(2.5, -2.5);

    /// <summary>Köprü parçasının uçmaya başladığı yer. Varsayılan: boşluktan yükselir.</summary>
    protected virtual Point3 BridgeStart(int stage, int piece, Point3 target) => target - new Point3(0, 0, 1.6);

    protected virtual double BridgeArc => 0;

    /// <summary>Köprüden önce Tik'in adanın çıkışına yürümesi gerekiyorsa (Tapınak) burada yapılır.</summary>
    protected virtual Task WalkToExit(int stage) => Task.CompletedTask;

    // ---------------------------------------------------------------- Tik'in yolculuğu

    protected override void PlaceTik()
    {
        for (int stage = 0; stage < Math.Min(Stage, Islands.Length - 1); stage++) // kaldığı yerden devam: köprüler kurulu
        {
            for (int i = 0; i < 3; i++)
                _bridge.Add(CreatePiece(stage, i));
        }
        if (Stage == 0)
        {
            Tik.Position = EntryPortal;
            Tik.Opacity = 0;
        }
        else
        {
            // Son köprünün bittiği kare
            Tik.Position = Stage == 1 ? Islands[1] + new Point3(-2.5, -2.5) : Islands[2] + new Point3(2.5, -2.5);
        }
    }

    protected override async Task Arrive()
    {
        if (Stage == 0)
        {
            SoundService.Play(Sound.Portal);
            await Animator.Run(0.5, t => _entryOpacity = t);
            _ = Animator.Run(0.4, t => Tik.Opacity = t);
        }
        await Tik.WalkTo(StagePoint(Math.Min(Stage, Islands.Length - 1)));
        if (Stage == 0)
            _ = Animator.Run(0.6, t => _entryOpacity = 1 - t);
    }

    protected override async Task MoveToNextStage(int stage)
    {
        await BuildBridge(stage);
        await WalkToExit(stage);
        _ = MoveCamera(FocusOf(stage + 1), 3.0);
        await Tik.WalkTo(StagePoint(stage + 1), TravelSpeed);
    }

    protected override async Task Escape()
    {
        SoundService.Play(Sound.Portal);
        await Animator.Run(0.7, t => _exitOpacity = t);
        Effects.Sparkle(ExitPortal + new Point3(0, 0, 1), Color.FromArgb(125, 211, 252), 30, 2);
        await WalkToExit(Stage);
        await Tik.WalkTo(ExitPortal - new Point3(0, 0.25), TravelSpeed);
        await Animator.Run(0.35, t => Tik.Opacity = 1 - t);
        await Animator.Wait(0.4);
    }

    // ---------------------------------------------------------------- Köprü

    private BridgePiece CreatePiece(int stage, int index) => new()
    {
        Position = stage == 0 ? new Point3(-5.5 + index, -2.5) : new Point3(2.5, 3.5 + index),
        Row = stage == 0 ? "x" : "y",
        Variant = index
    };

    private async Task BuildBridge(int stage)
    {
        var moves = new List<Task>();
        for (int i = 0; i < 3; i++)
        {
            BridgePiece piece = CreatePiece(stage, i);
            Point3 target = piece.Position, start = BridgeStart(stage, i, target);
            piece.Opacity = 0;
            _bridge.Add(piece);
            moves.Add(Animator.Run(0.75, t =>
            {
                Point3 position = Point3.Lerp(start, target, Ease.InOut(t));
                piece.Position = position + new Point3(0, 0, BridgeArc * 4 * t * (1 - t));
                piece.Opacity = Math.Min(1, t * 3);
            }));
            SoundService.Play(Sound.Place);
            await Animator.Wait(0.28);
        }
        await Task.WhenAll(moves);
    }

    // ---------------------------------------------------------------- Çizim

    protected override void AddItems()
    {
        SpriteSheet bridge = Pack.Sprite("bridge"), portal = Shared.Sprite("portal");
        foreach (BridgePiece piece in _bridge)
            AddSprite(bridge, piece.Position, bridge.RowOf(piece.Row), piece.Variant % bridge.Frames, piece.Opacity, depthOffset: 0.6);
        if (_entryOpacity > 0)
            AddSprite(portal, EntryPortal, portal.RowOf("x"), portal.FrameAt(Time), _entryOpacity, depthOffset: 0.4);
        if (_exitOpacity > 0)
            AddSprite(portal, ExitPortal, portal.RowOf("y"), portal.FrameAt(Time), _exitOpacity, depthOffset: 0.2);
    }
}
