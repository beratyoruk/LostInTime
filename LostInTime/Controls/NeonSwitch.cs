using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>Aç/kapat anahtarı görünümünde CheckBox (Ayarlar ekranında kullanılır).</summary>
public class NeonSwitch : CheckBox
{
    public NeonSwitch()
    {
        SetStyle(ControlStyles.Opaque, false);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        AutoSize = false;
        Font = new Font("Segoe UI", 10.5F);
        Size = new Size(320, 36);
        Cursor = Cursors.Hand;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float trackWidth = LogicalToDeviceUnits(46), trackHeight = LogicalToDeviceUnits(24);
        var track = new RectangleF(Width - trackWidth - 2, (Height - trackHeight) / 2, trackWidth, trackHeight);
        using (GraphicsPath path = ThemeManager.RoundedRectangle(track, trackHeight / 2))
        {
            Color color = Checked ? ThemeManager.Primary : ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.35f);
            using var brush = new SolidBrush(color);
            g.FillPath(brush, path);
            if (Focused && ShowFocusCues)
            {
                using var focus = new Pen(ThemeManager.Text, 2f);
                g.DrawPath(focus, path);
            }
        }

        float knobSize = trackHeight - LogicalToDeviceUnits(6);
        float knobLeft = Checked ? track.Right - knobSize - LogicalToDeviceUnits(3) : track.X + LogicalToDeviceUnits(3);
        using (var knob = new SolidBrush(ThemeManager.Text))
            g.FillEllipse(knob, knobLeft, track.Y + LogicalToDeviceUnits(3), knobSize, knobSize);

        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, (int)track.X - 8, Height), ThemeManager.Text,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }
}
