using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;
using LostInTime.Models;

namespace LostInTime.Controls;

/// <summary>
/// Seviye seçme ekranındaki kart: görsel, ad, zorluk, açıklama, durum, en yüksek puan ve Oyna butonu.
/// </summary>
public class LevelCard : GlassPanel
{
    private readonly PictureBox _picture = new() { BackColor = Color.Transparent };
    private readonly PictureBox _lockIcon = new() { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent };
    private readonly Label _name = CreateLabel(13F, isBold: true);
    private readonly Label _difficulty = CreateLabel(9F, isBold: true);
    private readonly Label _description = CreateLabel(9.5F, isBold: false);
    private readonly Label _status = CreateLabel(9.5F, isBold: true);
    private readonly Label _bestScore = CreateLabel(9F, isBold: false);
    private readonly NeonButton _playButton = new() { Text = "Oyna", Glyph = Icons.Play };
    private Bitmap? _scaledPicture; // görsel yalnızca kartın boyutu değişince yeniden ölçeklenir

    /// <summary>Oyna butonuna basılınca, kartın bölümüyle birlikte tetiklenir.</summary>
    public event EventHandler<Level>? PlayClicked;

    public LevelCard()
    {
        _description.Tag = "muted";
        _bestScore.Tag = "muted";
        _picture.Controls.Add(_lockIcon); // kilit simgesi görselin üzerinde saydam dursun
        Controls.AddRange(new Control[] { _picture, _name, _difficulty, _description, _status, _bestScore, _playButton });
        _picture.Paint += Picture_Paint;
        _playButton.Click += (_, _) =>
        {
            if (Level is not null)
                PlayClicked?.Invoke(this, Level);
        };
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Level? Level { get; private set; }

    [Browsable(false)]
    public bool IsUnlocked { get; private set; }

    [Browsable(false)]
    public NeonButton PlayButton => _playButton;

    private static Label CreateLabel(float size, bool isBold) => new()
    {
        AutoSize = false,
        BackColor = Color.Transparent,
        Font = new Font(isBold ? "Segoe UI Semibold" : "Segoe UI", size),
        AutoEllipsis = true,
        UseMnemonic = false
    };

    /// <summary>Kartı bölüm bilgisi ve oyuncunun ilerlemesiyle doldurur.</summary>
    public void Bind(Level level, UserProgress? progress)
    {
        Level = level;
        IsUnlocked = progress?.IsUnlocked ?? false;
        bool isCompleted = progress?.IsCompleted ?? false;

        _name.Text = $"{level.LevelId}. {level.LevelName}";
        _difficulty.Text = $"{level.Difficulty}  ·  Pil {TimerRing.FormatTime(level.TimeLimitSeconds)}";
        _difficulty.Tag = "accent";
        _description.Text = level.Description;
        _status.Text = isCompleted ? "Tamamlandı" : IsUnlocked ? "Oynamaya hazır" : "Kilitli";
        _status.Tag = isCompleted ? "success" : IsUnlocked ? "accent" : "muted";
        _bestScore.Text = IsUnlocked
            ? $"En iyi: {progress!.BestScore:N0}  ·  Hedef: {level.RequiredScore:N0}"
            : "Önceki bölümü bitir";

        _lockIcon.Image = ImageHelper.Get(IsUnlocked ? "Icons/Unlocked.png" : "Icons/Locked.png");
        _lockIcon.Visible = !isCompleted;
        _playButton.Enabled = IsUnlocked;
        _playButton.Text = !IsUnlocked ? "Kilitli" : isCompleted ? "Tekrar Oyna" : "Oyna";
        _playButton.Glyph = IsUnlocked ? Icons.Play : Icons.Lock;
        Highlighted = IsUnlocked && !isCompleted;
        PerformLayout();
    }

    /// <summary>İçerik kartın o anki boyutuna göre yerleşir; pencere büyüyünce görsel de büyür.</summary>
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        int S(int value) => LogicalToDeviceUnits(value);
        int padding = S(12), width = Width - 2 * padding;
        if (width <= 0)
            return;

        int y = Height - S(10) - S(50);
        _playButton.SetBounds(padding - S(4), y, width + S(8), S(50));
        y -= S(24);
        _bestScore.SetBounds(padding, y, width, S(20));
        y -= S(23);
        _status.SetBounds(padding, y, width, S(22));
        y -= S(86);
        _description.SetBounds(padding, y, width, S(82));
        y -= S(23);
        _difficulty.SetBounds(padding, y, width, S(20));
        y -= S(54);
        _name.SetBounds(padding, y, width, S(52)); // uzun adlar iki satıra bölünür
        _picture.SetBounds(padding, padding, width, Math.Max(10, y - padding - S(8)));

        if (IsUnlocked)
        {
            _lockIcon.SetBounds(_picture.Width - S(40), S(6), S(34), S(34)); // köşede küçük
        }
        else
        {
            int size = Math.Min(S(84), _picture.Height - S(16));
            _lockIcon.SetBounds((_picture.Width - size) / 2, (_picture.Height - size) / 2, size, size);
        }
    }

    /// <summary>Görseli köşeleri yuvarlatılmış ve oranı bozulmadan (taşan kısmı kırparak) çizer.</summary>
    private void Picture_Paint(object? sender, PaintEventArgs e)
    {
        if (Level is null || _picture.Width < 2 || _picture.Height < 2)
            return;
        if (_scaledPicture?.Size != _picture.Size)
            ScalePicture(ImageHelper.Get(Level.CardImagePath));

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using GraphicsPath path = ThemeManager.RoundedRectangle(
            new RectangleF(0, 0, _picture.Width - 1, _picture.Height - 1), LogicalToDeviceUnits(12));
        using (var brush = new TextureBrush(_scaledPicture!))
            g.FillPath(brush, path);
        if (!IsUnlocked)
        {
            using var shade = new SolidBrush(Color.FromArgb(175, ThemeManager.Background));
            g.FillPath(shade, path);
        }
    }

    private void ScalePicture(Image image)
    {
        _scaledPicture?.Dispose();
        _scaledPicture = new Bitmap(_picture.Width, _picture.Height);
        float scale = Math.Max((float)_picture.Width / image.Width, (float)_picture.Height / image.Height);
        using Graphics g = Graphics.FromImage(_scaledPicture);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(image, (_picture.Width - image.Width * scale) / 2, (_picture.Height - image.Height * scale) / 2,
            image.Width * scale, image.Height * scale);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _scaledPicture?.Dispose();
        base.Dispose(disposing);
    }
}
