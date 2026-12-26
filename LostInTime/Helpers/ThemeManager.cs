using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace LostInTime.Helpers;

/// <summary>Bir temanın renk paleti.</summary>
public record ThemePalette(string Name, Color Background, Color Surface, Color Card, Color Primary, Color Accent);

/// <summary>
/// Bütün formların ortak tasarım dili: renkler, simgeler ve standart kontrollerin görünümü.
/// Bir rengi değiştirmek için yalnızca bu dosyayı düzenlemek yeterlidir.
/// </summary>
public static class ThemeManager
{
    // Her temada aynı kalan renkler
    public static readonly Color Success = ColorTranslator.FromHtml("#22C55E");
    public static readonly Color Danger = ColorTranslator.FromHtml("#EF4444");
    public static readonly Color Warning = ColorTranslator.FromHtml("#F59E0B");
    public static readonly Color Text = ColorTranslator.FromHtml("#F8FAFC");
    public static readonly Color TextMuted = ColorTranslator.FromHtml("#94A3B8");

    public static readonly ThemePalette[] Themes =
    {
        CreatePalette("Neon Gece", "#0B1020", "#151D33", "#1C2742", "#8B5CF6", "#38BDF8"),
        CreatePalette("Zümrüt Orman", "#07140F", "#0F241C", "#163328", "#0F9D6E", "#5EEAD4"),
        CreatePalette("Antik Altın", "#15100A", "#241B10", "#33271A", "#B7791F", "#FCD34D")
    };

    public static ThemePalette Current { get; private set; } = Themes[0];

    public static Color Background => Current.Background;
    public static Color Surface => Current.Surface;
    public static Color Card => Current.Card;
    public static Color Primary => Current.Primary;
    public static Color Accent => Current.Accent;

    private static ThemePalette CreatePalette(string name, params string[] hex)
    {
        Color[] c = hex.Select(ColorTranslator.FromHtml).ToArray();
        return new ThemePalette(name, c[0], c[1], c[2], c[3], c[4]);
    }

    /// <summary>Temayı adına göre seçer. Ad tanınmazsa ilk tema kullanılır.</summary>
    public static void SetTheme(string name) =>
        Current = Themes.FirstOrDefault(t => t.Name == name) ?? Themes[0];

    /// <summary>
    /// Bir kontrolü ve içindeki bütün kontrolleri temaya uydurur.
    /// Etiketlerin rengi Tag özelliğiyle seçilir: "muted", "accent", "error", "success".
    /// </summary>
    public static void Apply(Control root)
    {
        foreach (Control control in root.Controls)
        {
            switch (control)
            {
                case MenuStrip menu:
                    StyleMenu(menu);
                    break;
                case DataGridView grid:
                    StyleGrid(grid);
                    break;
                case Label label:
                    label.ForeColor = (label.Tag as string) switch
                    {
                        "muted" => TextMuted,
                        "accent" => Accent,
                        "error" => Danger,
                        "success" => Success,
                        _ => Text
                    };
                    break;
            }
            Apply(control);
            control.Invalidate(); // özel kontroller renkleri çizim anında buradan okur
        }
    }

    // ---------------------------------------------------------------- MenuStrip

    private static void StyleMenu(MenuStrip menu)
    {
        menu.Renderer = new ToolStripProfessionalRenderer(new DarkMenuColors()) { RoundedEdges = false };
        menu.BackColor = Surface;
        menu.ForeColor = Text;
        foreach (ToolStripMenuItem item in menu.Items.OfType<ToolStripMenuItem>())
        {
            item.ForeColor = Text;
            foreach (ToolStripItem subItem in item.DropDownItems)
                subItem.ForeColor = Text;
        }
    }

    /// <summary>MenuStrip'in açık renkli varsayılan görünümünü koyu renklerle değiştirir.</summary>
    private class DarkMenuColors : ProfessionalColorTable
    {
        private static Color Highlight => Blend(Card, Primary, 0.45f);

        public override Color MenuStripGradientBegin => Surface;
        public override Color MenuStripGradientEnd => Surface;
        public override Color ToolStripDropDownBackground => Card;
        public override Color ImageMarginGradientBegin => Card;
        public override Color ImageMarginGradientMiddle => Card;
        public override Color ImageMarginGradientEnd => Card;
        public override Color MenuBorder => Primary;
        public override Color MenuItemBorder => Primary;
        public override Color MenuItemSelected => Highlight;
        public override Color MenuItemSelectedGradientBegin => Highlight;
        public override Color MenuItemSelectedGradientEnd => Highlight;
        public override Color MenuItemPressedGradientBegin => Card;
        public override Color MenuItemPressedGradientEnd => Card;
        public override Color SeparatorDark => Blend(Card, Text, 0.2f);
        public override Color SeparatorLight => Card;
    }

    // ---------------------------------------------------------------- DataGridView

    private static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Card;
        grid.GridColor = Blend(Card, Text, 0.12f);
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        grid.ColumnHeadersDefaultCellStyle.BackColor = Surface;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Surface;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;

        grid.DefaultCellStyle.BackColor = Card;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.SelectionBackColor = Blend(Card, Primary, 0.35f);
        grid.DefaultCellStyle.SelectionForeColor = Text;

        foreach (ScrollBar scrollBar in grid.Controls.OfType<ScrollBar>())
            _ = SetWindowTheme(scrollBar.Handle, "DarkMode_Explorer", null); // koyu kaydırma çubuğu
    }

    // ---------------------------------------------------------------- Çizim yardımcıları

    /// <summary>İki rengi karıştırır. amount = 0 ilk renk, 1 ikinci renk.</summary>
    public static Color Blend(Color from, Color to, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        return Color.FromArgb(
            (int)(from.R + (to.R - from.R) * amount),
            (int)(from.G + (to.G - from.G) * amount),
            (int)(from.B + (to.B - from.B) * amount));
    }

    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu oluşturur.</summary>
    public static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath();
        float diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    // ---------------------------------------------------------------- Koyu Windows parçaları

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string appName, string? idList);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    /// <summary>Windows 10/11'de pencerenin başlık çubuğunu koyu yapar. Eski sürümlerde etkisizdir.</summary>
    public static void UseDarkTitleBar(Form form)
    {
        const int immersiveDarkMode = 20;
        int enabled = 1;
        _ = DwmSetWindowAttribute(form.Handle, immersiveDarkMode, ref enabled, sizeof(int));
    }
}
