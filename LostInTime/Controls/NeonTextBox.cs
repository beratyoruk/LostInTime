using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>
/// Simgeli ve yuvarlatılmış yazı kutusu. İçinde standart bir TextBox bulunur.
/// IsPassword açıksa sağda şifreyi göster/gizle düğmesi çıkar.
/// </summary>
public class NeonTextBox : Control
{
    private readonly TextBox _textBox = new() { BorderStyle = BorderStyle.None };
    private readonly Label _toggle = new()
    {
        Cursor = Cursors.Hand,
        TextAlign = ContentAlignment.MiddleCenter,
        Visible = false
    };
    private readonly ToolTip _toolTip = new();
    private bool _isPassword;

    public NeonTextBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor |
                 ControlStyles.ContainerControl, true);
        SetStyle(ControlStyles.Selectable, false); // Tab tuşu doğrudan içteki TextBox'a gitsin
        BackColor = Color.Transparent;
        Font = new Font("Segoe UI", 11F);
        Size = new Size(320, 46);

        _textBox.GotFocus += (_, _) => Invalidate();
        _textBox.LostFocus += (_, _) => Invalidate();
        _textBox.TextChanged += (_, _) => OnTextChanged(EventArgs.Empty);
        _toggle.Click += Toggle_Click;
        Controls.Add(_textBox);
        Controls.Add(_toggle);
    }

    [AllowNull]
    public override string Text
    {
        get => _textBox.Text;
        set => _textBox.Text = value;
    }

    [Category("Lost In Time"), DefaultValue("")]
    public string Placeholder
    {
        get => _textBox.PlaceholderText;
        set
        {
            _textBox.PlaceholderText = value;
            _textBox.AccessibleName = value;
        }
    }

    [Category("Lost In Time"), DefaultValue("")]
    public string Glyph { get; set; } = "";

    [Category("Lost In Time"), DefaultValue(32767)]
    public int MaxLength
    {
        get => _textBox.MaxLength;
        set => _textBox.MaxLength = value;
    }

    [Category("Lost In Time"), DefaultValue(false)]
    public bool IsPassword
    {
        get => _isPassword;
        set
        {
            _isPassword = value;
            _toggle.Visible = value;
            SetPasswordHidden(value);
        }
    }

    public void FocusInput() => _textBox.Focus();

    private void Toggle_Click(object? sender, EventArgs e) =>
        SetPasswordHidden(!_textBox.UseSystemPasswordChar);

    private void SetPasswordHidden(bool isHidden)
    {
        _textBox.UseSystemPasswordChar = isHidden;
        _toggle.Text = isHidden ? Icons.Eye : Icons.EyeHidden;
        string description = isHidden ? "Şifreyi göster" : "Şifreyi gizle";
        _toggle.AccessibleName = description;
        _toolTip.SetToolTip(_toggle, description);
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        int left = LogicalToDeviceUnits(Glyph == "" ? 16 : 46);
        int right = LogicalToDeviceUnits(_isPassword ? 46 : 16);
        _textBox.SetBounds(left, (Height - _textBox.PreferredHeight) / 2,
            Math.Max(10, Width - left - right), _textBox.PreferredHeight);
        int toggleSize = LogicalToDeviceUnits(34);
        _toggle.SetBounds(Width - toggleSize - LogicalToDeviceUnits(7), (Height - toggleSize) / 2, toggleSize, toggleSize);
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        _toggle.Font = new Font(Icons.FontName, Font.Size);
        PerformLayout();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        _textBox.Focus(); // simgeye tıklanınca da yazmaya başlanabilsin
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        // TextBox saydam olamadığı için kutunun rengiyle aynı renge boyanır.
        _textBox.BackColor = ThemeManager.Surface;
        _textBox.ForeColor = ThemeManager.Text;
        _toggle.BackColor = ThemeManager.Surface;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new RectangleF(1, 1, Width - 3, Height - 3);
        using GraphicsPath path = ThemeManager.RoundedRectangle(bounds, LogicalToDeviceUnits(12));
        using (var fill = new SolidBrush(ThemeManager.Surface))
            g.FillPath(fill, path);

        bool isActive = _textBox.Focused;
        Color borderColor = isActive ? ThemeManager.Accent : ThemeManager.Blend(ThemeManager.Surface, ThemeManager.TextMuted, 0.45f);
        using (var border = new Pen(borderColor, isActive ? 2f : 1.2f))
            g.DrawPath(border, path);

        if (Glyph != "")
        {
            using var glyphFont = new Font(Icons.FontName, Font.Size);
            var area = new Rectangle(LogicalToDeviceUnits(8), 0, LogicalToDeviceUnits(34), Height);
            TextRenderer.DrawText(g, Glyph, glyphFont, area,
                isActive ? ThemeManager.Accent : ThemeManager.TextMuted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _toolTip.Dispose();
        base.Dispose(disposing);
    }
}
