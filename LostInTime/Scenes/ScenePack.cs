using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Text.Json;
using LostInTime.Helpers;

namespace LostInTime.Scenes;

/// <summary>Arka planın sürekli hareket eden bir bölgesi (şelale, reaktör, saat kadranı).</summary>
public class LoopInfo
{
    public string File { get; set; } = "";

    /// <summary>Bölgenin 4K arka plandaki sol üst köşesi (piksel).</summary>
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int Frames { get; set; } = 1;
    public int Columns { get; set; } = 1;
    public double Fps { get; set; } = 12;
}

/// <summary>Boşlukta süzülen süs parçası (kitap, küp, uçan robot, alev).</summary>
public class DecorInfo
{
    public string Sprite { get; set; } = "";
    public int Row { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Z { get; set; }

    /// <summary>Yukarı-aşağı salınımın yüksekliği (birim) ve süresi (saniye).</summary>
    public double Bob { get; set; }
    public double Period { get; set; } = 6;
}

public class BackgroundInfo
{
    public double CenterX { get; set; }
    public double CenterY { get; set; } = 2.7;
}

/// <summary>
/// Bir klasördeki sprite sayfaları, döngüler ve yerleşim bilgisi. Blender betikleri görsellerle birlikte
/// scene.json dosyasını yazar; oyun hangi parçanın nerede duracağını buradan öğrenir.
/// </summary>
public class ScenePack : IDisposable
{
    private class SceneFile
    {
        public double PixelsPerUnit { get; set; } = 160;
        public Dictionary<string, SpriteInfo> Sprites { get; set; } = new();
        public Dictionary<string, LoopInfo> Loops { get; set; } = new();
        public List<DecorInfo> Decor { get; set; } = new();
        public BackgroundInfo Background { get; set; } = new();
    }

    private readonly SceneFile _file = new();
    private readonly Dictionary<string, SpriteSheet> _sheets = new();
    private readonly Dictionary<string, LoopRegion> _loops = new();

    /// <param name="folder">Assets klasörüne göre yol, ör. "Scenes/Library"</param>
    public ScenePack(string folder, string jsonName = "scene.json")
    {
        string path = Path.Combine(ImageHelper.AssetsFolder, folder.Replace('/', Path.DirectorySeparatorChar));
        try
        {
            string json = File.ReadAllText(Path.Combine(path, jsonName));
            _file = JsonSerializer.Deserialize<SceneFile>(json) ?? new SceneFile();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Dosya yok veya bozuk: parçalar yer tutucu kutularla gösterilir, oyun yine oynanır.
        }
        foreach (var (name, info) in _file.Sprites)
            _sheets[name] = new SpriteSheet(info, path, _file.PixelsPerUnit);
        foreach (var (name, info) in _file.Loops)
        {
            if (LoopRegion.Load(info, path, _file.PixelsPerUnit) is LoopRegion loop)
                _loops[name] = loop;
        }
    }

    public BackgroundInfo Background => _file.Background;
    public IReadOnlyList<DecorInfo> Decor => _file.Decor;
    public IReadOnlyDictionary<string, LoopRegion> Loops => _loops;
    public bool Has(string name) => _sheets.ContainsKey(name);

    public SpriteSheet Sprite(string name)
    {
        if (!_sheets.TryGetValue(name, out SpriteSheet? sheet))
            _sheets[name] = sheet = new SpriteSheet(new SpriteInfo { File = name + ".png" }, "", _file.PixelsPerUnit);
        return sheet;
    }

    public void Dispose()
    {
        foreach (SpriteSheet sheet in _sheets.Values)
            sheet.Dispose();
        foreach (LoopRegion loop in _loops.Values)
            loop.Dispose();
    }
}

/// <summary>Döngü bölgesinin kareleri. Kenarları yumuşatılır; arka planla arasında çizgi görünmez.</summary>
public class LoopRegion : IDisposable
{
    private const int Feather = 14; // yumuşatılan kenarın genişliği (4K piksel)

    private readonly Bitmap _sheet;
    private readonly double _pixelsPerUnit;
    private readonly Bitmap?[] _frames;
    private double _cachedScale;

    private LoopRegion(LoopInfo info, Bitmap sheet, double pixelsPerUnit)
    {
        Info = info;
        _sheet = sheet;
        _pixelsPerUnit = pixelsPerUnit;
        _frames = new Bitmap?[info.Frames];
    }

    public LoopInfo Info { get; }

    /// <summary>Dosya yoksa null döner: o bölge yalnızca hareketsiz kalır.</summary>
    public static LoopRegion? Load(LoopInfo info, string folder, double pixelsPerUnit) =>
        ImageHelper.LoadBitmap(Path.Combine(folder, info.File)) is Bitmap sheet ? new LoopRegion(info, sheet, pixelsPerUnit) : null;

    /// <param name="origin">Arka planın sol üst köşesinin ekrandaki yeri</param>
    public void Draw(Graphics g, PointF origin, double scale, double cacheScale, double seconds)
    {
        Bitmap image = GetFrame((int)(seconds * Info.Fps) % Info.Frames, cacheScale);
        double zoom = scale / _pixelsPerUnit;
        if (scale == cacheScale)
            g.DrawImageUnscaled(image, (int)Math.Round(origin.X + Info.X * zoom), (int)Math.Round(origin.Y + Info.Y * zoom));
        else
            g.DrawImage(image, (float)(origin.X + Info.X * zoom), (float)(origin.Y + Info.Y * zoom),
                (float)(Info.Width * zoom), (float)(Info.Height * zoom));
    }

    private Bitmap GetFrame(int frame, double scale)
    {
        if (scale != _cachedScale)
        {
            ClearCache();
            _cachedScale = scale;
        }
        if (_frames[frame] is Bitmap cached)
            return cached;

        double zoom = scale / _pixelsPerUnit;
        var bitmap = new Bitmap(Math.Max(1, (int)Math.Round(Info.Width * zoom)), Math.Max(1, (int)Math.Round(Info.Height * zoom)),
            PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using var attributes = new ImageAttributes();
            attributes.SetWrapMode(WrapMode.TileFlipXY);
            g.DrawImage(_sheet, new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                frame % Info.Columns * Info.Width, frame / Info.Columns * Info.Height, Info.Width, Info.Height,
                GraphicsUnit.Pixel, attributes);
        }
        SoftenEdges(bitmap, Math.Max(2, (int)(Feather * zoom)));
        return _frames[frame] = bitmap;
    }

    /// <summary>Kenardaki piksellerin saydamlığını dışa doğru azaltır.</summary>
    private static void SoftenEdges(Bitmap bitmap, int feather)
    {
        var area = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
        BitmapData data = bitmap.LockBits(area, ImageLockMode.ReadWrite, PixelFormat.Format32bppPArgb);
        var row = new byte[bitmap.Width * 4];
        for (int y = 0; y < bitmap.Height; y++)
        {
            IntPtr address = data.Scan0 + y * data.Stride;
            System.Runtime.InteropServices.Marshal.Copy(address, row, 0, row.Length);
            double vertical = Math.Min(1.0, (Math.Min(y, bitmap.Height - 1 - y) + 0.5) / feather);
            for (int x = 0; x < bitmap.Width; x++)
            {
                double alpha = vertical * Math.Min(1.0, (Math.Min(x, bitmap.Width - 1 - x) + 0.5) / feather);
                if (alpha >= 1)
                    continue;
                for (int channel = 0; channel < 4; channel++) // önceden çarpılmış biçimde renk de alfa ile çarpılır
                    row[x * 4 + channel] = (byte)(row[x * 4 + channel] * alpha);
            }
            System.Runtime.InteropServices.Marshal.Copy(row, 0, address, row.Length);
        }
        bitmap.UnlockBits(data);
    }

    private void ClearCache()
    {
        for (int i = 0; i < _frames.Length; i++)
        {
            _frames[i]?.Dispose();
            _frames[i] = null;
        }
    }

    public void Dispose()
    {
        ClearCache();
        _sheet.Dispose();
    }
}
