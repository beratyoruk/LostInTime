using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>0-100 arası değer seçilen kaydırma çubuğu (ses seviyesi). Fare ve ok tuşlarıyla çalışır.</summary>
public class NeonSlider : Control
{
    private int _value = 50;

    public event EventHandler? ValueChanged;

    public NeonSlider()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                 ControlStyles.Selectable, true);
        BackColor = Color.Transparent;
        Size = new Size(320, 32);
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    [Category("Lost In Time"), DefaultValue(50)]
    public int Value
    {
        get => _value;
        set
        {
            int newValue = Math.Clamp(value, 0, 100);
            if (newValue == _value)
                return;
            _value = newValue;
            Invalidate();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private float KnobRadius => LogicalToDeviceUnits(10);

    private void SetValueFromMouse(int x)
    {
        float usable = Width - 2 * KnobRadius - 2;
        Value = (int)Math.Round((x - KnobRadius - 1) / usable * 100);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (e.Button == MouseButtons.Left)
            SetValueFromMouse(e.X);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (e.Button == MouseButtons.Left)
            SetValueFromMouse(e.X);
    }

    // Ok tuşları normalde odağı taşır; bu kontrolde değeri değiştirmeleri için "girdi tuşu" sayılır.
    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Left or Keys.Right || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Left) Value -= 5;
        if (e.KeyCode == Keys.Right) Value += 5;
    }

    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float radius = KnobRadius, thickness = LogicalToDeviceUnits(6), middle = Height / 2f;
        float left = radius + 1, usable = Width - 2 * radius - 2;
        float knobX = left + usable * _value / 100f;

        using (GraphicsPath path = ThemeManager.RoundedRectangle(new RectangleF(left, middle - thickness / 2, usable, thickness), thickness / 2))
        using (var brush = new SolidBrush(ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.35f)))
            g.FillPath(brush, path);
        if (_value > 0)
        {
            using GraphicsPath path = ThemeManager.RoundedRectangle(new RectangleF(left, middle - thickness / 2, knobX - left, thickness), thickness / 2);
            using var brush = new SolidBrush(ThemeManager.Accent);
            g.FillPath(brush, path);
        }
        using (var knob = new SolidBrush(Focused ? ThemeManager.Accent : ThemeManager.Text))
            g.FillEllipse(knob, knobX - radius, middle - radius, radius * 2, radius * 2);
    }
}
