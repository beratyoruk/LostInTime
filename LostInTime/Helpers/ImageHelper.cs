using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace LostInTime.Helpers;

/// <summary>
/// Assets klasöründeki görselleri yükler. Dosya yoksa veya bozuksa hata vermek yerine
/// aynı amaca uygun bir yer tutucu çizer; bu yüzden eksik görsel oyunu asla durdurmaz.
/// </summary>
public static class ImageHelper
{
    // Aynı görsel birçok formda kullanıldığı için bir kez yüklenip bellekte tutulur.
    private static readonly Dictionary<string, Image> Cache = new();

    /// <summary>Testler eksik görsel durumunu denemek için bu klasörü değiştirir.</summary>
    public static string AssetsFolder { get; set; } = Path.Combine(AppContext.BaseDirectory, "Assets");

    /// <summary>
    /// Görseli döndürür, ör. Get("Characters/Idle.png"). Hiçbir zaman null dönmez.
    /// Dönen görsel ortak kullanıldığı için Dispose edilmemelidir.
    /// </summary>
    public static Image Get(string relativePath)
    {
        string fullPath = Path.Combine(AssetsFolder, relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (Cache.TryGetValue(fullPath, out Image? cached))
            return cached;

        Image image = LoadBitmap(fullPath) ?? CreatePlaceholder(relativePath);
        Cache[fullPath] = image;
        return image;
    }

    /// <summary>
    /// Dosyayı hızlı çizilen biçimde (önceden çarpılmış alfa) yükler. Dosya yoksa veya bozuksa null döner.
    /// Dönen görsel çağırana aittir.
    /// </summary>
    public static Bitmap? LoadBitmap(string path)
    {
        try
        {
            if (!File.Exists(path))
                return null;
            // Bellekten kopyalamak dosyayı kilitlemez; oyun açıkken görsel değiştirilebilir.
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using Image original = Image.FromStream(stream);
            var bitmap = new Bitmap(original.Width, original.Height, PixelFormat.Format32bppPArgb);
            using Graphics g = Graphics.FromImage(bitmap);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImage(original, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            return bitmap;
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException or OutOfMemoryException)
        {
            return null; // bozuk dosya: yer tutucu kullanılacak
        }
    }

    // ---------------------------------------------------------------- Yer tutucular

    private static Image CreatePlaceholder(string relativePath)
    {
        string name = Path.GetFileNameWithoutExtension(relativePath);
        if (relativePath.StartsWith("Characters"))
            return DrawRobot(name);
        if (name == "Logo")
            return DrawLogo();
        if (name is "Locked" or "Unlocked")
            return DrawLockIcon(name == "Locked");
        return DrawScene();
    }

    private static Graphics CreateGraphics(Bitmap bitmap)
    {
        Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        return g;
    }

    /// <summary>Tek gözlü basit bir robot çizer. İfade adı ağzın ve gözün biçimini belirler.</summary>
    private static Image DrawRobot(string expression)
    {
        var bitmap = new Bitmap(400, 400);
        using Graphics g = CreateGraphics(bitmap);
        using var body = new SolidBrush(ThemeManager.Primary);
        using var dark = new SolidBrush(ThemeManager.Background);
        using var eye = new SolidBrush(ThemeManager.Accent);
        using var line = new Pen(ThemeManager.Accent, 8) { StartCap = LineCap.Round, EndCap = LineCap.Round };

        g.DrawLine(line, 200, 60, 200, 25);
        g.FillEllipse(eye, 188, 10, 24, 24);
        using (GraphicsPath torso = ThemeManager.RoundedRectangle(new RectangleF(140, 255, 120, 110), 35))
            g.FillPath(body, torso);
        g.FillEllipse(body, 90, 55, 220, 215);
        g.FillEllipse(dark, 120, 85, 160, 150);
        g.FillEllipse(eye, 165, 115, 70, expression == "Sad" ? 45 : 70);

        if (expression == "Happy")
            g.DrawArc(line, 170, 185, 60, 30, 10, 160);
        else if (expression == "Sad")
            g.DrawArc(line, 170, 200, 60, 30, 190, 160);
        else
            g.DrawLine(line, 180, 210, 220, 210);
        return bitmap;
    }

    private static Image DrawLogo()
    {
        var bitmap = new Bitmap(1200, 400);
        using Graphics g = CreateGraphics(bitmap);
        using var font = new Font("Segoe UI Black", 96, FontStyle.Bold, GraphicsUnit.Pixel);
        using var brush = new LinearGradientBrush(new Rectangle(0, 0, 1200, 400),
            ThemeManager.Primary, ThemeManager.Accent, 0f);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString("LOST IN TIME", font, brush, new RectangleF(0, 0, 1200, 400), format);
        return bitmap;
    }

    private static Image DrawLockIcon(bool isLocked)
    {
        var bitmap = new Bitmap(256, 256);
        using Graphics g = CreateGraphics(bitmap);
        Color color = isLocked ? ThemeManager.TextMuted : ThemeManager.Success;
        using var brush = new SolidBrush(color);
        using var pen = new Pen(color, 20);
        g.DrawArc(pen, 80, 40, 96, 120, 180, isLocked ? 180 : 130);
        using GraphicsPath body = ThemeManager.RoundedRectangle(new RectangleF(56, 110, 144, 110), 18);
        g.FillPath(brush, body);
        return bitmap;
    }

    /// <summary>Arka plan ve bölüm görselleri için gökyüzü + ufuk çizgisi benzeri sade bir sahne.</summary>
    private static Image DrawScene()
    {
        var bitmap = new Bitmap(1280, 720);
        using Graphics g = CreateGraphics(bitmap);
        Color tint = ThemeManager.Blend(ThemeManager.Background, ThemeManager.Primary, 0.45f);
        using var gradient = new LinearGradientBrush(new Rectangle(0, 0, 1280, 720),
            ThemeManager.Background, tint, 70f);
        g.FillRectangle(gradient, 0, 0, 1280, 720);

        var random = new Random(7); // her açılışta aynı desen
        for (int i = 0; i < 60; i++)
        {
            int size = random.Next(2, 7);
            using var star = new SolidBrush(Color.FromArgb(random.Next(40, 150), ThemeManager.Accent));
            g.FillEllipse(star, random.Next(1280), random.Next(720), size, size);
        }
        return bitmap;
    }
}
