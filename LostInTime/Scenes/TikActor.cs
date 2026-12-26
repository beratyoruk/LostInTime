namespace LostInTime.Scenes;

/// <summary>Tik'in bastığı yüzey. Zaman Küpü'nde duvarlar da zemin olur.</summary>
public enum TikSurface { Floor, LeftWall, RightWall }

/// <summary>
/// Sahnedeki robot Tik: konumunu ve hangi animasyonun oynadığını bilir, yürüme ve itme hareketlerini yapar.
/// </summary>
public class TikActor
{
    public const double WalkSpeed = 2.5;            // saniyede kare
    private const double StrideLength = 1.25;       // bir yürüme döngüsünde alınan yol (kare)

    private readonly ScenePack _floorSprites;
    private readonly ScenePack _wallSprites;
    private readonly Animator _animator;
    private string _pose = "idle";
    private string _direction = "+x";
    private double _poseTime;
    private double _walkedDistance;

    public TikActor(ScenePack floorSprites, ScenePack wallSprites, Animator animator)
    {
        _floorSprites = floorSprites;
        _wallSprites = wallSprites;
        _animator = animator;
    }

    public Point3 Position { get; set; }
    public TikSurface Surface { get; set; }
    public double Opacity { get; set; } = 1;
    public double Size { get; set; } = 1;
    public bool IsMoving => _pose is "walk" or "push";

    public void Update(double seconds) => _poseTime += seconds;

    public void Stand() => SetPose("idle");
    public void Cheer() => SetPose("happy");
    public void BeSad() => SetPose("sad");

    private void SetPose(string pose)
    {
        if (_pose != pose)
            _poseTime = 0;
        _pose = pose;
    }

    /// <summary>Düz bir çizgide hedefe yürür. Yüzünü gittiği yöne döner.</summary>
    public Task WalkTo(Point3 target, double speed = WalkSpeed) => Move("walk", target, speed);

    /// <summary>Önündeki taşı iterek ilerler.</summary>
    public Task PushTo(Point3 target, double speed) => Move("push", target, speed);

    private async Task Move(string pose, Point3 target, double speed)
    {
        Point3 start = Position;
        double distance = start.DistanceTo(target);
        if (distance < 0.01)
            return;
        _direction = DirectionName(target - start);
        SetPose(pose);
        double walkedBefore = _walkedDistance;
        await _animator.Run(distance / speed, t =>
        {
            Position = Point3.Lerp(start, target, t);
            _walkedDistance = walkedBefore + distance * t;
        });
        Stand();
    }

    /// <summary>En çok değişen eksene göre "+x", "-y", "+z" gibi yön adı.</summary>
    private static string DirectionName(Point3 d)
    {
        double x = Math.Abs(d.X), y = Math.Abs(d.Y), z = Math.Abs(d.Z);
        if (x >= y && x >= z)
            return d.X >= 0 ? "+x" : "-x";
        if (y >= z)
            return d.Y >= 0 ? "+y" : "-y";
        return d.Z >= 0 ? "+z" : "-z";
    }

    public void Draw(Graphics g, IsoCamera camera, double cacheScale)
    {
        SpriteSheet sheet = CurrentSheet();
        int frame = IsMoving
            ? (int)(_walkedDistance / StrideLength * sheet.Frames) % sheet.Frames // adım, alınan yolla uyumlu
            : _pose == "sad" ? Math.Min(sheet.Frames - 1, (int)(_poseTime * sheet.Info.Fps)) // üzgün: son karede kal
            : sheet.FrameAt(_poseTime);
        int row = IsMoving ? sheet.RowOf(_direction) : 0;
        sheet.Draw(g, camera.ToScreen(Position), camera.Scale, cacheScale, row, frame, Opacity, Size);
    }

    private SpriteSheet CurrentSheet()
    {
        if (Surface == TikSurface.Floor)
            return _floorSprites.Sprite(_pose);
        string wall = Surface == TikSurface.LeftWall ? "wallx" : "wally";
        return _wallSprites.Sprite((IsMoving ? "walk_" : "idle_") + wall);
    }
}
