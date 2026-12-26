using LostInTime.Helpers;
using LostInTime.Models;

namespace LostInTime.Controls;

/// <summary>Profil ekranındaki başarım rozeti. Kazanılmamışsa soluk ve kilitli görünür.</summary>
public class AchievementCard : GlassPanel
{
    private readonly Achievement _achievement;

    public AchievementCard(Achievement achievement)
    {
        _achievement = achievement;
        Highlighted = achievement.IsEarned;
        FillOpacity = achievement.IsEarned ? 235 : 150;
        string status = achievement.IsEarned ? $"kazanıldı, {achievement.EarnedAt:dd.MM.yyyy}" : "henüz kazanılmadı";
        AccessibleName = $"{achievement.Title}: {achievement.Description} ({status})";
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        int padding = LogicalToDeviceUnits(12), glyphWidth = LogicalToDeviceUnits(30);
        Color titleColor = _achievement.IsEarned ? ThemeManager.Text : ThemeManager.TextMuted;
        Color glyphColor = _achievement.IsEarned ? ThemeManager.Warning : ThemeManager.TextMuted;

        using var glyphFont = new Font(Icons.FontName, 14F);
        using var titleFont = new Font("Segoe UI Semibold", 10F);
        using var textFont = new Font("Segoe UI", 8.5F);

        TextRenderer.DrawText(g, _achievement.IsEarned ? Icons.Star : Icons.Lock, glyphFont,
            new Rectangle(padding, 0, glyphWidth, Height), glyphColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int left = padding + glyphWidth;
        int width = Width - left - LogicalToDeviceUnits(8);
        const TextFormatFlags wrap = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis;
        int textHeight = TextRenderer.MeasureText(g, _achievement.Description, textFont, new Size(width, 0), wrap).Height;
        textHeight = Math.Min(textHeight, textFont.Height * 2 + 2);
        int top = (Height - titleFont.Height - textHeight) / 2;

        TextRenderer.DrawText(g, _achievement.Title, titleFont,
            new Rectangle(left, top, width, titleFont.Height), titleColor,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(g, _achievement.Description, textFont,
            new Rectangle(left, top + titleFont.Height, width, textHeight), ThemeManager.TextMuted, wrap);
    }
}
