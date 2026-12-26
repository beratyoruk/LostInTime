using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using LostInTime.Helpers;

namespace LostInTime.Scenes;

/// <summary>scene.json içindeki bir sprite sayfasının bilgisi. Sayfayı Blender/iso.py üretir.</summary>
public class SpriteInfo
{
    public string File { get; set; } = "";
    public int Width { get; set; } = 160;
    public int Height { get; set; } = 160;
    public int Frames { get; set; } = 1;
    public string[] Rows { get; set; } = { "default" };

    /// <summary>Karenin içinde, sahnedeki noktanın üzerine gelecek piksel.</summary>
    public int AnchorX { get; set; } = 80;
    public int AnchorY { get; set; } = 120;
    public double Fps { get; set; } = 12;
}

/// <summary>
/// Kare kare animasyon sayfası. Satırlar türleri veya yönleri, sütunlar kareleri tutar.
/// Kareler ekrandaki boyutlarına bir kez küçültülüp saklanır; oyun sırasında yalnızca kopyalanır.
/// </summary>
public class SpriteSheet : IDisposable
{
    private readonly Bitmap _sheet;
    private readonly double _pixelsPerUnit;
    private readonly Dictionary<int, Bitmap> _scaledFrames = new();
    private double _cachedScale;

    public SpriteSheet(SpriteInfo info, string folder, double pixelsPerUnit)
    {
        Info = info;
        _pixelsPerUnit = pixelsPerUnit;
        _sheet = ImageHelper.LoadBitmap(Path.Combine(folder, info.File)) ?? CreatePlaceholder(info);
    }

    public SpriteInfo Info { get; }
    public int Frames => Info.Frames;

    /// <summary>Satır adının sırası. Ad bulunamazsa ilk satır kullanılır.</summary>
    public int RowOf(string name) => Math.Max(0, Array.IndexOf(Info.Rows, name));

    /// <summary>Sürekli dönen animasyonda o andaki kare.</summary>
    public int FrameAt(double seconds) => (int)(seconds * Info.Fps) % Frames;

    /// <summary>
    /// Kareyi, çapa noktası verilen ekran noktasına gelecek biçimde çizer.
    /// cacheScale: saklanan karelerin ölçeği. scale ondan farklıysa (kamera yakınlaşırken) kare esnetilir.
    /// </summary>
    public void Draw(Graphics g, PointF anchor, double scale, double cacheScale, int row = 0, int frame = 0,
        double opacity = 1, double size = 1, bool isSmooth = false)
    {
        if (opacity <= 0.01 || size <= 0.01)
            return;
        Bitmap image = GetFrame(Math.Clamp(row, 0, Info.Rows.Length - 1), Math.Clamp(frame, 0, Frames - 1), cacheScale);
        double zoom = scale / _pixelsPerUnit * size;
        double left = anchor.X - Info.AnchorX * zoom, top = anchor.Y - Info.AnchorY * zoom;

        if (opacity >= 0.99 && size == 1 && scale == cacheScale && !isSmooth)
        {
            g.DrawImageUnscaled(image, (int)Math.Round(left), (int)Math.Round(top)); // en hızlı yol
            return;
        }

        var target = new RectangleF((float)left, (float)top, (float)(Info.Width * zoom), (float)(Info.Height * zoom));
        if (opacity >= 0.99)
        {
            g.DrawImage(image, target);
            return;
        }
        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix { Matrix33 = (float)opacity });
        var corners = new[] { target.Location, new PointF(target.Right, target.Top), new PointF(target.Left, target.Bottom) };
        g.DrawImage(image, corners, new RectangleF(0, 0, image.Width, image.Height), GraphicsUnit.Pixel, attributes);
    }

    private Bitmap GetFrame(int row, int frame, double scale)
    {
        if (scale != _cachedScale)
        {
            ClearCache();
            _cachedScale = scale;
        }
        int key = row * Frames + frame;
        if (_scaledFrames.TryGetValue(key, out Bitmap? cached))
            return cached;

        double zoom = scale / _pixelsPerUnit;
        var bitmap = new Bitmap(Math.Max(1, (int)Math.Round(Info.Width * zoom)), Math.Max(1, (int)Math.Round(Info.Height * zoom)),
            PixelFormat.Format32bppPArgb);
        using (Graphics g = Graphics.FromImage(bitmap))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(_sheet, new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                frame * Info.Width, row * Info.Height, Info.Width, Info.Height, GraphicsUnit.Pixel);
        }
        return _scaledFrames[key] = bitmap;
    }

    /// <summary>Görsel dosyası yoksa oyun durmaz; parçanın yerinde neon çerçeveli bir kutu görünür.</summary>
    private static Bitmap CreatePlaceholder(SpriteInfo info)
    {
        var sheet = new Bitmap(info.Width * info.Frames, info.Height * info.Rows.Length, PixelFormat.Format32bppPArgb);
        using Graphics g = Graphics.FromImage(sheet);
        using var fill = new SolidBrush(Color.FromArgb(190, ThemeManager.Card));
        using var border = new Pen(ThemeManager.Accent, 6);
        for (int row = 0; row < info.Rows.Length; row++)
        {
            for (int frame = 0; frame < info.Frames; frame++)
            {
                var box = new RectangleF(info.Width * (frame + 0.2f), info.Height * (row + 0.2f), info.Width * 0.6f, info.Height * 0.6f);
                g.FillRectangle(fill, box);
                g.DrawRectangle(border, box.X, box.Y, box.Width, box.Height);
            }
        }
        return sheet;
    }

    private void ClearCache()
    {
        foreach (Bitmap bitmap in _scaledFrames.Values)
            bitmap.Dispose();
        _scaledFrames.Clear();
    }

    public void Dispose()
    {
        ClearCache();
        _sheet.Dispose();
    }
}
