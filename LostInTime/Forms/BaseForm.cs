using System.ComponentModel;
using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Forms;

/// <summary>
/// Bütün formların ortak atası. Arka plan görselini çizer, temayı uygular, formu yumuşakça
/// belirtir ve formlar arası geçişi (NavigateTo) yönetir.
/// </summary>
public class BaseForm : Form
{
    // 1.0 yapılırsa Windows pencereyi yeniden oluşturup bir an titretir; 0.999 gözle ayırt edilmez.
    private const double FullOpacity = 0.999;

    private readonly System.Windows.Forms.Timer _fadeTimer = new() { Interval = 15 };
    private Bitmap? _backgroundCache;   // pencere boyutuna ölçeklenmiş arka plan
    private string _backgroundPath = "Backgrounds/GameBackground.png";
    private bool _isNavigating;
    private Action? _onFadeCompleted;

    public BaseForm()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = ThemeManager.Background;
        ForeColor = ThemeManager.Text;
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        _fadeTimer.Tick += FadeTimer_Tick;
    }

    /// <summary>Assets klasörüne göre arka plan görselinin yolu.</summary>
    [Category("Lost In Time"), DefaultValue("Backgrounds/GameBackground.png")]
    public string BackgroundPath
    {
        get => _backgroundPath;
        set
        {
            _backgroundPath = value;
            ClearBackgroundCache();
            Invalidate(true);
        }
    }

    /// <summary>Arka planın üzerine çizilen koyu katman (0-255). Yazıların okunmasını sağlar.</summary>
    [Category("Lost In Time"), DefaultValue(110)]
    public int BackgroundShade { get; set; } = 110;

    // ---------------------------------------------------------------- Formlar arası geçiş

    /// <summary>
    /// Başka forma geçiş başladı mı? Bu form yenisi görünene kadar açık kalır ve o sırada hâlâ tıklanabilir.
    /// </summary>
    protected bool IsNavigating => _isNavigating;

    /// <summary>
    /// Bu formu kapatıp yenisini aynı konum ve boyutta açar.
    /// Veriler yeni formun kurucusuna (constructor) verilir: NavigateTo(new MainMenuForm(user)).
    /// </summary>
    protected void NavigateTo(BaseForm nextForm)
    {
        if (_isNavigating) // çift tıklamada iki form açılmasın
        {
            nextForm.Dispose();
            return;
        }
        _isNavigating = true;

        nextForm.StartPosition = FormStartPosition.Manual;
        nextForm.Bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        if (WindowState == FormWindowState.Maximized)
            nextForm.WindowState = FormWindowState.Maximized;

        nextForm._onFadeCompleted = Close; // yeni form görünür olunca eskisi kapanır
        nextForm.Show();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        // Başka forma geçilmeden kapatıldıysa (X tuşu veya Çıkış) program biter.
        // Sahibi olan pencereler (Ayarlar, mesaj kutusu) bunun dışındadır. Sahibi önce kapanırsa
        // Owner null olur; bu yüzden ShowDialog ile açılıp açılmadığına da (Modal) bakılır.
        if (!_isNavigating && Owner is null && !Modal)
            Application.Exit();
    }

    // ---------------------------------------------------------------- Açılış

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode)
            return;

        ThemeManager.UseDarkTitleBar(this);
        ApplyTheme();
        FitToScreen();
        Opacity = 0;
        _fadeTimer.Start();
    }

    private void FadeTimer_Tick(object? sender, EventArgs e)
    {
        Opacity = Math.Min(FullOpacity, Opacity + 0.14);
        if (Opacity < FullOpacity - 0.005)
            return;
        _fadeTimer.Stop();
        _onFadeCompleted?.Invoke();
        _onFadeCompleted = null;
    }

    /// <summary>Tema değişince de çağrılır.</summary>
    protected void ApplyTheme()
    {
        BackColor = ThemeManager.Background;
        ThemeManager.Apply(this);
        ClearBackgroundCache();
        Invalidate(true);
    }

    /// <summary>Küçük ekranlarda pencerenin taşmasını önler.</summary>
    private void FitToScreen()
    {
        Rectangle area = Screen.FromControl(this).WorkingArea;
        if (WindowState != FormWindowState.Normal)
            return;
        MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
        if (Width > area.Width || Height > area.Height)
            Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
        if (!area.Contains(Bounds))
            Location = new Point(
                Math.Clamp(Left, area.Left, Math.Max(area.Left, area.Right - Width)),
                Math.Clamp(Top, area.Top, Math.Max(area.Top, area.Bottom - Height)));
    }

    // ---------------------------------------------------------------- Arka plan çizimi

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (ClientSize.Width < 1 || ClientSize.Height < 1)
            return;
        // Görsel her çizimde değil, yalnızca boyut değişince ölçeklenir (akıcılık için).
        if (_backgroundCache is null || _backgroundCache.Size != ClientSize)
        {
            _backgroundCache?.Dispose();
            _backgroundCache = CreateBackground();
        }
        e.Graphics.CompositingMode = CompositingMode.SourceCopy;
        e.Graphics.DrawImage(_backgroundCache, e.ClipRectangle, e.ClipRectangle, GraphicsUnit.Pixel);
        e.Graphics.CompositingMode = CompositingMode.SourceOver;
    }

    private Bitmap CreateBackground()
    {
        var bitmap = new Bitmap(ClientSize.Width, ClientSize.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        bitmap.SetResolution(DeviceDpi, DeviceDpi);
        using Graphics g = Graphics.FromImage(bitmap);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        // Oranı bozmadan pencereyi tamamen kapla; taşan kenarlar kırpılır.
        Image image = ImageHelper.Get(_backgroundPath);
        float scale = Math.Max((float)bitmap.Width / image.Width, (float)bitmap.Height / image.Height);
        float width = image.Width * scale, height = image.Height * scale;
        g.DrawImage(image, (bitmap.Width - width) / 2, (bitmap.Height - height) / 2, width, height);

        using var shade = new SolidBrush(Color.FromArgb(BackgroundShade, ThemeManager.Background));
        g.FillRectangle(shade, 0, 0, bitmap.Width, bitmap.Height);
        return bitmap;
    }

    private void ClearBackgroundCache()
    {
        _backgroundCache?.Dispose();
        _backgroundCache = null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _fadeTimer.Dispose();
            ClearBackgroundCache();
        }
        base.Dispose(disposing);
    }
}
