using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>Mor-mavi geçişli ilerleme çubuğu.</summary>
public class NeonProgressBar : Control
{
    private int _value;
    private int _maximum = 100;

    public NeonProgressBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(300, 12);
        TabStop = false;
    }

    [Category("Lost In Time"), DefaultValue(0)]
    public int Value
    {
        get => _value;
        set
        {
            _value = Math.Clamp(value, 0, _maximum);
            Invalidate();
        }
    }

    [Category("Lost In Time"), DefaultValue(100)]
    public int Maximum
    {
        get => _maximum;
        set
        {
            _maximum = Math.Max(1, value);
            _value = Math.Min(_value, _maximum);
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var track = new RectangleF(0, 0, Width - 1, Height - 1);
        using (GraphicsPath path = ThemeManager.RoundedRectangle(track, Height / 2f))
        using (var brush = new SolidBrush(ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.25f)))
            g.FillPath(brush, path);

        if (_value == 0)
            return;
        float width = Math.Max(Height, track.Width * _value / _maximum);
        var filled = new RectangleF(0, 0, width, track.Height);
        using GraphicsPath filledPath = ThemeManager.RoundedRectangle(filled, Height / 2f);
        using var gradient = new LinearGradientBrush(RectangleF.Inflate(track, 1, 1),
            ThemeManager.Primary, ThemeManager.Accent, 0f);
        g.FillPath(gradient, filledPath);
    }
}
