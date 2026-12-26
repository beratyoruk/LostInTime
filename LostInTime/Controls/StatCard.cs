using System.ComponentModel;
using LostInTime.Helpers;

namespace LostInTime.Controls;

/// <summary>Simge + başlık + büyük değer gösteren küçük bilgi kartı (ör. "Toplam Puan 2.340").</summary>
public class StatCard : GlassPanel
{
    private string _title = "Başlık";
    private string _value = "0";

    public StatCard()
    {
        Size = new Size(220, 84);
        TabStop = false;
    }

    [Category("Lost In Time"), DefaultValue("Başlık")]
    public string Title
    {
        get => _title;
        set { _title = value; UpdateAccessibleText(); }
    }

    [Category("Lost In Time"), DefaultValue("0")]
    public string Value
    {
        get => _value;
        set { _value = value; UpdateAccessibleText(); }
    }

    [Category("Lost In Time"), DefaultValue("")]
    public string Glyph { get; set; } = "";

    private void UpdateAccessibleText()
    {
        AccessibleName = $"{_title}: {_value}"; // ekran okuyucular için
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPadding |
                                      TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;
        int padding = LogicalToDeviceUnits(16);
        int glyphWidth = Glyph == "" ? 0 : LogicalToDeviceUnits(40);

        if (Glyph != "")
        {
            using var glyphFont = new Font(Icons.FontName, 17F);
            TextRenderer.DrawText(g, Glyph, glyphFont, new Rectangle(padding, 0, glyphWidth, Height), ThemeManager.Accent, flags);
        }

        int left = padding + glyphWidth;
        int width = Width - left - LogicalToDeviceUnits(10);
        using var titleFont = new Font("Segoe UI", 9F);
        using var valueFont = new Font("Segoe UI Semibold", 16F);
        int titleHeight = titleFont.Height;
        int valueHeight = valueFont.Height;
        int top = (Height - titleHeight - valueHeight) / 2;
        TextRenderer.DrawText(g, _title, titleFont, new Rectangle(left, top, width, titleHeight), ThemeManager.TextMuted, flags);
        TextRenderer.DrawText(g, _value, valueFont, new Rectangle(left, top + titleHeight, width, valueHeight), ThemeManager.Text, flags);
    }
}
