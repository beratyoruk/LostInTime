using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>Tik'in kalan pilini gösteren halka. Pil azaldıkça mavi → turuncu → kırmızı olur.</summary>
public class TimerRing : Control
{
    private double _remaining = 30;
    private double _drawnRemaining = -1;

    public TimerRing()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI Semibold", 13F);
        Size = new Size(68, 68);
        TabStop = false;
    }

    /// <summary>Dolu pilin süresi (saniye).</summary>
    [Category("Lost In Time"), DefaultValue(30)]
    public int Total { get; set; } = 30;

    /// <summary>Kalan süre (saniye).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Remaining
    {
        get => _remaining;
        set
        {
            double remaining = Math.Clamp(value, 0, Total);
            bool isChanged = Math.Abs(remaining - _drawnRemaining) >= 0.25; // saniyede 60 kez çizmeye gerek yok
            _remaining = remaining;
            if (isChanged)
                Invalidate();
        }
    }

    /// <summary>Saniyeyi "4:05" biçiminde yazar.</summary>
    public static string FormatTime(double seconds)
    {
        int total = (int)Math.Ceiling(seconds);
        return $"{total / 60}:{total % 60:00}";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        _drawnRemaining = _remaining;
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float ratio = (float)(_remaining / Math.Max(1, Total));
        Color color = ratio > 0.5f ? ThemeManager.Accent : ratio > 0.2f ? ThemeManager.Warning : ThemeManager.Danger;

        float thickness = LogicalToDeviceUnits(6);
        float size = Math.Min(Width, Height) - thickness - 2;
        var circle = new RectangleF((Width - size) / 2, (Height - size) / 2, size, size);

        using (var fill = new SolidBrush(ThemeManager.Surface))
            g.FillEllipse(fill, circle);
        using (var track = new Pen(ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.3f), thickness))
            g.DrawEllipse(track, circle);
        if (ratio > 0)
        {
            using var arc = new Pen(color, thickness) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(arc, circle, -90, 360 * ratio);
        }

        TextRenderer.DrawText(g, FormatTime(_remaining), Font, ClientRectangle, ThemeManager.Text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
