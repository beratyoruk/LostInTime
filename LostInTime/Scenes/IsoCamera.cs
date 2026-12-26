namespace LostInTime.Scenes;

/// <summary>
/// Sahnedeki bir nokta. X ekranda sağ-aşağı, Y sağ-yukarı, Z yukarı gider. 1 birim = 1 zemin karesi.
/// </summary>
public readonly record struct Point3(double X, double Y, double Z = 0)
{
    public static Point3 operator +(Point3 a, Point3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static Point3 operator -(Point3 a, Point3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public double DistanceTo(Point3 other)
    {
        Point3 d = this - other;
        return Math.Sqrt(d.X * d.X + d.Y * d.Y + d.Z * d.Z);
    }

    public static Point3 Lerp(Point3 from, Point3 to, double t) =>
        new(from.X + (to.X - from.X) * t, from.Y + (to.Y - from.Y) * t, from.Z + (to.Z - from.Z) * t);

    /// <summary>Kameraya uzaklık. Büyük olan daha arkadadır ve önce çizilir.</summary>
    public double Depth => -0.6124 * X + 0.6124 * Y - 0.5 * Z;
}

/// <summary>
/// Blender'daki izometrik kameranın oyundaki karşılığı. Aynı matematiği kullandığı için ayrı ayrı
/// render edilen parçalar arka planın üzerine tam oturur.
/// </summary>
public class IsoCamera
{
    /// <summary>Arka plan görselinin kapladığı alan (birim).</summary>
    public const double SceneWidth = 24, SceneHeight = 13.5;

    private const double Cos45 = 0.70710678, UpX = 0.35355339, UpZ = 0.8660254;

    /// <summary>Çizim alanının boyutu (piksel).</summary>
    public Size View { get; set; } = new(1280, 720);

    /// <summary>Bakılan noktanın ekran düzlemindeki yeri (birim).</summary>
    public double CenterX { get; set; }
    public double CenterY { get; set; }

    /// <summary>1 birimin ekrandaki piksel karşılığı.</summary>
    public double Scale { get; set; } = 80;

    /// <summary>Kamera kaydığında bütün parçalar birlikte, tam piksel adımlarla kayar; titreme olmaz.</summary>
    private double OffsetX => Math.Round(View.Width / 2.0 - CenterX * Scale);
    private double OffsetY => Math.Round(View.Height / 2.0 + CenterY * Scale);

    /// <summary>Dünya noktasını ekran düzlemine (birim cinsinden sağ, yukarı) çevirir.</summary>
    public static (double Right, double Up) Project(Point3 p) =>
        (Cos45 * (p.X + p.Y), UpX * (p.Y - p.X) + UpZ * p.Z);

    public PointF ToScreen(Point3 p)
    {
        var (right, up) = Project(p);
        return ToScreen(right, up);
    }

    public PointF ToScreen(double right, double up) =>
        new((float)(OffsetX + right * Scale), (float)(OffsetY - up * Scale));

    // Aşağıdaki üç metot farenin gösterdiği yeri bulur: ekran noktası → zemin veya duvar üzerindeki nokta

    public Point3 ToFloor(PointF screen, double z = 0)
    {
        var (right, up) = ToPlane(screen);
        double sum = right / Cos45;                 // x + y
        double difference = (up - UpZ * z) / UpX;   // y - x
        return new Point3((sum - difference) / 2, (sum + difference) / 2, z);
    }

    /// <summary>x = 0 duvarı (ekranda soldaki duvar).</summary>
    public Point3 ToLeftWall(PointF screen)
    {
        var (right, up) = ToPlane(screen);
        double y = right / Cos45;
        return new Point3(0, y, (up - UpX * y) / UpZ);
    }

    /// <summary>y = wallY duvarı (ekranda sağdaki duvar).</summary>
    public Point3 ToRightWall(PointF screen, double wallY)
    {
        var (right, up) = ToPlane(screen);
        double x = right / Cos45 - wallY;
        return new Point3(x, wallY, (up - UpX * (wallY - x)) / UpZ);
    }

    private (double Right, double Up) ToPlane(PointF screen) =>
        ((screen.X - OffsetX) / Scale, (OffsetY - screen.Y) / Scale);
}
