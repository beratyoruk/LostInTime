using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

public enum NeonButtonStyle
{
    Primary,    // mor dolgulu, ekrandaki ana işlem
    Secondary,  // koyu dolgulu, mavi çerçeveli
    Danger      // kırmızı çerçeveli (çıkış gibi)
}

/// <summary>
/// Oyunun ortak butonu: yuvarlatılmış köşeler, fare üzerine gelince yumuşak parlama
/// ve basınca hafifçe aşağı inme. Standart Button'dan türediği için Click olayı aynıdır.
/// </summary>
public class NeonButton : Button
{
    private readonly System.Windows.Forms.Timer _hoverTimer = new() { Interval = 15 };
    private bool _isMouseOver;

    /// <summary>Parlama miktarı: 0 (normal) ile 1 (tam parlak) arası.</summary>
    protected float HoverAmount { get; private set; }

    protected bool IsPressed { get; private set; }

    public NeonButton()
    {
        // Saydam arka plan + titremesiz çizim
        SetStyle(ControlStyles.Opaque, false);
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = new Font("Segoe UI Semibold", 11F);
        Size = new Size(200, 48);
        Cursor = Cursors.Hand;
        _hoverTimer.Tick += HoverTimer_Tick;
    }

    [Category("Lost In Time"), DefaultValue(NeonButtonStyle.Primary)]
    public NeonButtonStyle ButtonStyle { get; set; } = NeonButtonStyle.Primary;

    /// <summary>Yazının solundaki simge (Icons sınıfındaki kodlardan biri).</summary>
    [Category("Lost In Time"), DefaultValue("")]
    public string Glyph { get; set; } = "";

    // ---------------------------------------------------------------- Hover animasyonu

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isMouseOver = true;
        _hoverTimer.Start();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isMouseOver = false;
        _hoverTimer.Start();
    }

    private void HoverTimer_Tick(object? sender, EventArgs e)
    {
        float target = _isMouseOver && Enabled ? 1f : 0f;
        HoverAmount += (target - HoverAmount) * 0.3f; // hedefe yavaşlayarak yaklaş
        if (Math.Abs(target - HoverAmount) < 0.02f)
        {
            HoverAmount = target;
            _hoverTimer.Stop();
        }
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        IsPressed = true;
        base.OnMouseDown(e);
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        IsPressed = false;
        base.OnMouseUp(e);
        Invalidate();
    }

    // ---------------------------------------------------------------- Çizim

    /// <summary>Butonun dış kenarında parlama için boşluk bırakılmış çizim alanı.</summary>
    protected RectangleF GetButtonBounds()
    {
        float margin = LogicalToDeviceUnits(4);
        float offset = IsPressed ? LogicalToDeviceUnits(1) : 0;
        return new RectangleF(margin, margin + offset, Width - 2 * margin - 1, Height - 2 * margin - 1);
    }

    /// <summary>Butonun çevresine üst üste birkaç saydam çizgi çizerek neon parlama verir.</summary>
    protected void DrawGlow(Graphics g, GraphicsPath path, Color color, float strength)
    {
        if (strength <= 0)
            return;
        for (int i = 3; i >= 1; i--)
        {
            using var pen = new Pen(Color.FromArgb((int)(38 * strength), color), LogicalToDeviceUnits(i * 2));
            g.DrawPath(pen, path);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        RectangleF bounds = GetButtonBounds();
        using GraphicsPath path = ThemeManager.RoundedRectangle(bounds, LogicalToDeviceUnits(12));

        Color borderColor = ButtonStyle == NeonButtonStyle.Danger ? ThemeManager.Danger : ThemeManager.Accent;
        Color textColor = ThemeManager.Text;
        Color fillStart, fillEnd;

        if (!Enabled)
        {
            fillStart = fillEnd = ThemeManager.Surface;
            borderColor = ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.35f);
            textColor = ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.7f);
        }
        else if (ButtonStyle == NeonButtonStyle.Primary)
        {
            fillStart = ThemeManager.Blend(ThemeManager.Primary, Color.Black, 0.14f - 0.14f * HoverAmount);
            fillEnd = ThemeManager.Blend(ThemeManager.Primary, ThemeManager.Background, 0.38f - 0.25f * HoverAmount);
        }
        else
        {
            fillStart = fillEnd = ThemeManager.Blend(ThemeManager.Card, borderColor, 0.22f * HoverAmount);
        }

        DrawGlow(g, path, borderColor, Enabled ? HoverAmount : 0);
        using (var fill = new LinearGradientBrush(RectangleF.Inflate(bounds, 1, 1), fillStart, fillEnd, 20f))
            g.FillPath(fill, path);

        int borderAlpha = Enabled ? (int)(120 + 135 * HoverAmount) : 255;
        using (var border = new Pen(Color.FromArgb(borderAlpha, borderColor), 1.4f))
            g.DrawPath(border, path);

        // Klavye ile (Tab) gelindiğinde seçili buton belli olsun
        if (Focused && ShowFocusCues)
        {
            using var focus = new Pen(ThemeManager.Text, LogicalToDeviceUnits(2));
            g.DrawPath(focus, path);
        }

        DrawTextAndGlyph(g, Rectangle.Round(bounds), textColor);
    }

    private void DrawTextAndGlyph(Graphics g, Rectangle bounds, Color color)
    {
        const TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                                      TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
        if (Glyph == "")
        {
            TextRenderer.DrawText(g, Text, Font, bounds, color, flags | TextFormatFlags.HorizontalCenter);
            return;
        }

        // Simge ile yazıyı birlikte ortala
        using var glyphFont = new Font(Icons.FontName, Font.Size);
        int gap = Text == "" ? 0 : LogicalToDeviceUnits(10);
        int glyphWidth = TextRenderer.MeasureText(g, Glyph, glyphFont, Size.Empty, TextFormatFlags.NoPadding).Width;
        int textWidth = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
        int available = bounds.Width - LogicalToDeviceUnits(16);
        int left = bounds.X + Math.Max(LogicalToDeviceUnits(8), (bounds.Width - glyphWidth - gap - textWidth) / 2);

        TextRenderer.DrawText(g, Glyph, glyphFont,
            new Rectangle(left, bounds.Y, glyphWidth + 2, bounds.Height), color, flags | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, Text, Font,
            new Rectangle(left + glyphWidth + gap, bounds.Y, Math.Min(textWidth + 4, available - glyphWidth - gap), bounds.Height),
            color, flags | TextFormatFlags.NoPadding);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _hoverTimer.Dispose();
        base.Dispose(disposing);
    }
}
