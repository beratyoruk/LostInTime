using System.ComponentModel;
using System.Diagnostics;
using LostInTime.Helpers;
using LostInTime.Scenes;

namespace LostInTime.Controls;

/// <summary>
/// Oyun sahnesini gösteren kontrol. Zamanlayıcı her tetiklendiğinde sahneyi ilerletip yeniden çizer;
/// fare ve klavye olaylarını sahneye iletir.
/// </summary>
public class SceneView : Control
{
    // Pencere taşınırken döngü durabilir; büyük bir sıçrama yerine en fazla bu kadar ilerlenir.
    private const double MaxStep = 0.1;

    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly Stopwatch _stopwatch = new();
    private GameScene? _scene;

    public SceneView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.Opaque |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
        _timer.Tick += (_, _) => NextFrame();
    }

    /// <summary>Gösterilen sahne. Sahneyi oluşturan form, işi bitince Dispose etmelidir.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GameScene? Scene
    {
        get => _scene;
        set
        {
            _scene = value;
            if (_scene is null)
            {
                _timer.Stop();
                return;
            }
            _scene.UiScale = DeviceDpi / 96f;
            _scene.Resize(ClientSize);
            _timer.Interval = Math.Max(1, 1000 / AppConfig.FramesPerSecond - 1);
            _stopwatch.Restart();
            _timer.Start();
        }
    }

    /// <summary>true iken sahne donar (menü penceresi açıkken).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsPaused { get; set; }

    /// <summary>Her karede, geçen süreyle (saniye) birlikte tetiklenir.</summary>
    public event EventHandler<double>? FrameUpdated;

    private void NextFrame()
    {
        double seconds = Math.Min(MaxStep, _stopwatch.Elapsed.TotalSeconds);
        _stopwatch.Restart();
        if (_scene is null || IsPaused)
            return;
        _scene.Update(seconds);
        FrameUpdated?.Invoke(this, seconds);
        Invalidate();
        Update(); // hemen çiz; mesaj kuyruğunda beklemesin
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        _scene?.Resize(ClientSize);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (_scene is null)
            e.Graphics.Clear(ThemeManager.Background);
        else
            _scene.Draw(e.Graphics);
    }

    // ---------------------------------------------------------------- Fare ve klavye

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_scene is not { IsLoaded: true } || IsPaused)
            return;
        _scene.MouseMove(e.Location);
        Cursor = _scene.IsHandCursor ? Cursors.Hand : Cursors.Default;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (_scene is { IsLoaded: true } && !IsPaused && e.Button == MouseButtons.Left)
            _scene.MouseDown(e.Location);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_scene is { IsLoaded: true } && !IsPaused && e.Button == MouseButtons.Left)
            _scene.MouseUp(e.Location);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }
}
