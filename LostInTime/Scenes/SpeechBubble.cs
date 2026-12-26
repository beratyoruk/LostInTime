using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using LostInTime.Helpers;

namespace LostInTime.Scenes;

/// <summary>
/// Tik'in konuşma balonu. Balon ya Tik'in yanında durur ya da (Tik bulmacanın içindeyse) ekranın sol üst
/// köşesinde, Tik'in resmiyle birlikte. Bir kez resme çizilir, sonraki karelerde yalnızca kopyalanır.
/// </summary>
public class SpeechBubble : IDisposable
{
    private const double FadeSeconds = 0.25;

    private Bitmap? _image;
    private float _imageScale;
    private string _text = "";
    private double _age, _life;

    /// <summary>true: köşede, Tik'in resmiyle. false: Tik'in yanında.</summary>
    public bool IsInCorner { get; init; }

    public bool IsVisible => _text != "" && _age < _life;

    public void Show(string text, double seconds)
    {
        _text = text;
        _age = 0;
        _life = seconds;
        ClearImage();
    }

    public void Hide() => _life = Math.Min(_life, _age + FadeSeconds);

    public void Update(double seconds) => _age += seconds;

    /// <param name="feet">Tik'in ayaklarının ekrandaki yeri</param>
    public void Draw(Graphics g, PointF feet, double sceneScale, Size view, float uiScale)
    {
        if (!IsVisible)
            return;
        if (_image is null || _imageScale != uiScale)
        {
            ClearImage();
            _image = CreateImage(uiScale);
            _imageScale = uiScale;
        }
        double opacity = Math.Clamp(Math.Min(_age, _life - _age) / FadeSeconds, 0, 1);
        float margin = 14 * uiScale;
        float x = margin, y = margin;
        if (!IsInCorner) // Tik'in sağ altı; ekrandan taşmaz
        {
            x = Math.Clamp(feet.X + (float)(0.42 * sceneScale), margin, Math.Max(margin, view.Width - _image.Width - margin));
            y = Math.Clamp(feet.Y + (float)(0.02 * sceneScale), margin, Math.Max(margin, view.Height - _image.Height - margin));
        }

        if (opacity >= 1)
        {
            g.DrawImageUnscaled(_image, (int)x, (int)y);
            return;
        }
        using var attributes = new ImageAttributes();
        attributes.SetColorMatrix(new ColorMatrix { Matrix33 = (float)opacity });
        g.DrawImage(_image, new Rectangle((int)x, (int)y, _image.Width, _image.Height),
            0, 0, _image.Width, _image.Height, GraphicsUnit.Pixel, attributes);
    }

    private Bitmap CreateImage(float scale)
    {
        float maxWidth = (IsInCorner ? 290 : 330) * scale, paddingX = 18 * scale, paddingY = 12 * scale;
        float left = (IsInCorner ? 74 : 14) * scale; // soldaki resmin veya okun payı
        using var font = new Font("Segoe UI Semibold", 11.5f * scale * 96 / 72, GraphicsUnit.Pixel);
        SizeF size;
        using (var probe = new Bitmap(1, 1))
        using (Graphics measure = Graphics.FromImage(probe))
            size = measure.MeasureString(_text, font, (int)maxWidth);

        float boxHeight = Math.Max(size.Height + 2 * paddingY, IsInCorner ? 62 * scale : 0);
        var box = new RectangleF(left + 1, 1, size.Width + 2 * paddingX, boxHeight);
        var bitmap = new Bitmap((int)(box.Right + 3), (int)(box.Bottom + 3), PixelFormat.Format32bppPArgb);
        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using var fill = new SolidBrush(ThemeManager.Text);
        using var brush = new SolidBrush(ThemeManager.Background);

        using GraphicsPath path = ThemeManager.RoundedRectangle(box, 14 * scale);
        g.FillPath(fill, path);
        float middle = IsInCorner ? box.Top + box.Height / 2 : box.Top + 20 * scale;
        g.FillPolygon(fill, new[] // Tik'i gösteren sivri uç
        {
            new PointF(IsInCorner ? box.Left - 10 * scale : 1, IsInCorner ? middle : box.Top + 6 * scale),
            new PointF(box.Left + 3 * scale, middle - 8 * scale), new PointF(box.Left + 3 * scale, middle + 10 * scale)
        });
        if (IsInCorner)
            DrawPortrait(g, new RectangleF(1, middle - 30 * scale, 60 * scale, 60 * scale), scale);

        using var format = new StringFormat { LineAlignment = StringAlignment.Center };
        g.DrawString(_text, font, brush, new RectangleF(box.X + paddingX, box.Y, size.Width + 2, box.Height), format);
        return bitmap;
    }

    /// <summary>Yuvarlak çerçeve içinde Tik'in yüzü.</summary>
    private static void DrawPortrait(Graphics g, RectangleF bounds, float scale)
    {
        using var circle = new GraphicsPath();
        circle.AddEllipse(bounds);
        using var back = new SolidBrush(ThemeManager.Card);
        using var border = new Pen(ThemeManager.Accent, 2 * scale);
        g.FillPath(back, circle);
        Image tik = ImageHelper.Get("Characters/Idle.png");
        GraphicsState state = g.Save();
        g.SetClip(circle);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        // Resmin yalnızca baş kısmı (1000 pikselde 170-800 arası)
        float unit = tik.Width / 1000f;
        g.DrawImage(tik, bounds, new RectangleF(165 * unit, 60 * unit, 640 * unit, 640 * unit), GraphicsUnit.Pixel);
        g.Restore(state);
        g.DrawEllipse(border, bounds.X + scale, bounds.Y + scale, bounds.Width - 2 * scale, bounds.Height - 2 * scale);
    }

    private void ClearImage()
    {
        _image?.Dispose();
        _image = null;
    }

    public void Dispose() => ClearImage();
}
