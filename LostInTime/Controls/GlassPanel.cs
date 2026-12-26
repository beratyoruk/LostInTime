using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>Arka plan görselini hafifçe gösteren, yuvarlatılmış köşeli "cam" kart.</summary>
public class GlassPanel : Panel
{
    public GlassPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    /// <summary>Kartın saydamlığı: 0 görünmez, 255 tamamen dolu.</summary>
    [Category("Lost In Time"), DefaultValue(225)]
    public int FillOpacity { get; set; } = 225;

    /// <summary>true ise kart vurgulu (parlak) çerçeveyle çizilir.</summary>
    [Category("Lost In Time"), DefaultValue(false)]
    public bool Highlighted { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new RectangleF(1, 1, Width - 3, Height - 3);
        using GraphicsPath path = ThemeManager.RoundedRectangle(bounds, LogicalToDeviceUnits(18));
        using (var fill = new SolidBrush(Color.FromArgb(FillOpacity, ThemeManager.Card)))
            g.FillPath(fill, path);
        Color borderColor = Highlighted ? ThemeManager.Accent : ThemeManager.Primary;
        using (var border = new Pen(Color.FromArgb(Highlighted ? 230 : 110, borderColor), Highlighted ? 2.2f : 1.4f))
            g.DrawPath(border, path);
        base.OnPaint(e);
    }
}
