using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>
/// Bir bölümün yaşayan sahnesi. Ortak işler buradadır: arka plan, kamera, Tik, konuşma balonu, efektler ve
/// "bulmaca çözülünce yol açılır, Tik ilerler" akışı. Alt sınıflar kendi bulmacasını çizer ve yönetir.
/// Puanı ve pili bilmez; olan biteni PuzzleSolved ve MistakeMade olaylarıyla GameForm'a bildirir.
/// </summary>
public abstract class GameScene : IDisposable
{
    private readonly Level _level;
    private readonly IReadOnlyList<PuzzleDefinition> _definitions;
    private readonly List<(double Depth, Action<Graphics> Draw)> _items = new();
    private Bitmap? _playBackground;        // oyun ölçeğinde hazır arka plan
    private Bitmap? _overviewBackground;    // bütün sahne görünürken kullanılan arka plan
    private double _overviewScale;
    private double _zoom;                   // 0: bütün sahne, 1: bulmacaya yakın
    private double _focusX, _focusY;
    private double _flash, _shake;

    protected GameScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random = null)
    {
        _level = level;
        _definitions = definitions;
        Stage = stage;
        Puzzles = definitions.Select(definition => Puzzle.Create(definition, random)).ToArray();
        Bubble = new SpeechBubble { IsInCorner = IsBubbleInCorner };
    }

    // ---------------------------------------------------------------- Formun kullandığı bölüm

    /// <summary>Bölümün bulmaca türüne göre doğru sahneyi oluşturur.</summary>
    public static GameScene Create(GameSession session, Random? random = null) => session.Level.SceneName switch
    {
        "Library" => new LibraryScene(session.Level, session.Puzzles, session.StageIndex, random),
        "Cube" => new CubeScene(session.Level, session.Puzzles, session.StageIndex, random),
        "Lab" => new LabScene(session.Level, session.Puzzles, session.StageIndex, random),
        "Temple" => new TempleScene(session.Level, session.Puzzles, session.StageIndex, random),
        "Tower" => new TowerScene(session.Level, session.Puzzles, session.StageIndex, random),
        _ => throw new InvalidDataException($"Bilinmeyen sahne: {session.Level.SceneName}")
    };

    public event EventHandler? PuzzleSolved;
    public event EventHandler? MistakeMade;

    /// <summary>Üzerinde bulunulan bulmaca (0'dan başlar). Hepsi bitince bulmaca sayısına eşit olur.</summary>
    public int Stage { get; private set; }
    public Puzzle[] Puzzles { get; }
    public Puzzle CurrentPuzzle => Puzzles[Math.Min(Stage, Puzzles.Length - 1)];

    /// <summary>Bulmaca oyuncunun elinde mi? Pil yalnızca bu sırada azalır.</summary>
    public bool IsPlaying { get; private set; }
    public bool IsLoaded { get; private set; }

    /// <summary>Sahnenin üst ortasındaki kısa bilgi, ör. "Sıra sende: 2 / 4".</summary>
    public string Prompt { get; protected set; } = "";

    /// <summary>Fare tıklanabilir bir şeyin üzerindeyse true (el imleci gösterilir).</summary>
    public bool IsHandCursor { get; protected set; }

    /// <summary>"Geri Al" düğmesi bu bölümde var mı, şu an kullanılabilir mi?</summary>
    public virtual bool HasUndo => false;
    public virtual bool CanUndo => false;

    /// <summary>Ekran ölçeği: 1.0 = %100, 1.25 = %125.</summary>
    public float UiScale { get; set; } = 1;

    /// <summary>
    /// Sprite sayfalarını diskten okur. Birkaç yüz milisaniye sürebildiği için form bunu arka planda çağırır.
    /// </summary>
    public void Load()
    {
        Pack = new ScenePack("Scenes/" + _level.SceneName);
        Shared = new ScenePack("Scenes/Shared");
        _robotFloor = new ScenePack("Robot", "floor.json");
        _robotWalls = new ScenePack("Robot", "walls.json");
        Tik = new TikActor(_robotFloor, _robotWalls, Animator);
        PlaceTik();
        (_focusX, _focusY) = FocusOf(Math.Min(Stage, Puzzles.Length - 1));
        IsLoaded = true;
    }

    /// <summary>Kamera bulmacaya yaklaşır, Tik sahneye girer ve bulmaca başlar.</summary>
    public async Task Begin()
    {
        Task zoom = Animator.Run(1.5, t => _zoom = Ease.InOut(t));
        await Animator.Wait(0.5);
        await Arrive();
        await zoom;
        StartPuzzle();
    }

    /// <summary>Çözülen bulmacadan sonra: Tik sevinir, yol açılır ve sıradaki bulmacaya yürür.</summary>
    public async Task Advance()
    {
        await Celebrate(Stage);
        bool isLast = Stage == Puzzles.Length - 1;
        if (isLast)
            await Escape();
        else
            await MoveToNextStage(Stage);
        Stage++;
        if (!isLast)
            StartPuzzle();
    }

    /// <summary>Pil bitti: Tik üzülür ve kapanır.</summary>
    public async Task ShutDown()
    {
        IsPlaying = false;
        Prompt = "";
        Tik.BeSad();
        Say("Pilim... bitti. Tekrar deneyelim mi?", 10);
        await Animator.Wait(2.4);
    }

    /// <summary>İpucu gösterir. Gösterecek ipucu yoksa false döner ve pil harcanmaz.</summary>
    public abstract bool ShowHint();

    /// <summary>Bulmacayı baştan kurar.</summary>
    public virtual void Restart() => CurrentPuzzle.Reset();

    public virtual void Undo() { }

    public virtual void MouseMove(PointF location) { }
    public virtual void MouseDown(PointF location) { }
    public virtual void MouseUp(PointF location) { }

    /// <summary>Tuş kullanıldıysa true döner.</summary>
    public virtual bool KeyDown(Keys key) => false;

    /// <summary>Kazanılan puanı Tik'in üzerinde gösterir.</summary>
    public void ShowPoints(StageResult result)
    {
        Effects.ShowText($"+{result.EarnedPoints}", TikHead, ThemeManager.Success);
        if (result.FastBonus > 0)
            Effects.ShowText($"Hız bonusu +{result.FastBonus}", TikHead + new Point3(0, 0, 0.55), ThemeManager.Warning);
    }

    public void ShowMistake(int lostSeconds) =>
        Effects.ShowText($"-{lostSeconds} sn", TikHead, ThemeManager.Danger);

    // ---------------------------------------------------------------- Alt sınıfların kullandığı bölüm

    protected ScenePack Pack { get; private set; } = null!;
    protected ScenePack Shared { get; private set; } = null!;
    protected TikActor Tik { get; private set; } = null!;
    protected Animator Animator { get; } = new();
    protected SceneEffects Effects { get; } = new();
    public IsoCamera Camera { get; } = new();
    protected SpeechBubble Bubble { get; }

    /// <summary>Tik bulmacanın içinde duruyorsa balon onun yanında değil, ekranın köşesinde gösterilir.</summary>
    protected virtual bool IsBubbleInCorner => false;

    private ScenePack _robotFloor = null!, _robotWalls = null!;

    /// <summary>Sahne açıldığından beri geçen süre (saniye). Sürekli dönen animasyonlar bunu kullanır.</summary>
    protected double Time { get; private set; }

    /// <summary>Saklanan karelerin ölçeği (oyun sırasındaki kamera ölçeği).</summary>
    protected double CacheScale { get; private set; }

    /// <summary>Bulmaca sırasında ekrana sığacak yükseklik (birim).</summary>
    protected abstract double ViewHeight { get; }

    /// <summary>Kameranın o bulmacada baktığı nokta (ekran düzlemi, birim).</summary>
    protected abstract (double X, double Y) FocusOf(int stage);

    /// <summary>Tik'i, oyun başlamadan önceki yerine koyar.</summary>
    protected abstract void PlaceTik();

    /// <summary>Tik sahneye girer ve ilk bulmacanın yanına gelir.</summary>
    protected abstract Task Arrive();

    /// <summary>Yolu açar ve Tik'i sıradaki bulmacaya götürür.</summary>
    protected abstract Task MoveToNextStage(int stage);

    /// <summary>Son bulmacadan sonra Tik sahneden çıkar.</summary>
    protected abstract Task Escape();

    /// <summary>Sahnenin parçalarını AddItem / AddSprite ile çizim listesine ekler.</summary>
    protected abstract void AddItems();

    /// <summary>Bulmaca başladığında (Tik yerine gelince) çağrılır.</summary>
    protected virtual void OnPuzzleStarted() { }

    protected virtual void OnUpdate(double seconds) { }

    /// <summary>Çözülen bulmacanın parçalarına özel kısa kutlama.</summary>
    protected virtual Task Celebrate(int stage)
    {
        Tik.Cheer();
        SoundService.Play(Sound.Correct);
        Effects.Sparkle(TikHead, ThemeManager.Accent, 30, 2.2);
        return Animator.Wait(1.3);
    }

    /// <summary>Oyuncuya sırayı bırakmadan önce arayüz öğelerini (dişli çantası gibi) çizer.</summary>
    protected virtual void DrawOverlay(Graphics g) { }

    protected Point3 TikHead => Tik.Position + new Point3(0, 0, 1.45);

    private void StartPuzzle()
    {
        Say(_definitions[Stage].Instruction, 9);
        IsPlaying = true;
        OnPuzzleStarted();
    }

    /// <summary>Alt sınıf bulmaca çözülünce çağırır.</summary>
    protected void FinishPuzzle()
    {
        if (!IsPlaying)
            return;
        IsPlaying = false;
        IsHandCursor = false;
        Prompt = "";
        Bubble.Hide();
        PuzzleSolved?.Invoke(this, EventArgs.Empty);
    }

    protected void ReportMistake() => MistakeMade?.Invoke(this, EventArgs.Empty);

    protected void Say(string text, double seconds = 5) => Bubble.Show(text, seconds);

    /// <summary>Kamerayı başka bir noktaya kaydırır.</summary>
    protected Task MoveCamera((double X, double Y) target, double seconds)
    {
        double startX = _focusX, startY = _focusY;
        return Animator.Run(seconds, t =>
        {
            _focusX = startX + (target.X - startX) * Ease.InOut(t);
            _focusY = startY + (target.Y - startY) * Ease.InOut(t);
        });
    }

    /// <summary>Beyaz bir parlama ve kısa sarsıntı (yerçekimi değişirken).</summary>
    protected void Flash(double strength = 1)
    {
        _flash = 0.75 * strength;
        _shake = 0.12 * strength;
    }

    // ---------------------------------------------------------------- Oyun döngüsü

    public void Update(double seconds)
    {
        Time += seconds;
        _flash = Math.Max(0, _flash - 1.6 * seconds);
        _shake = Math.Max(0, _shake - 0.25 * seconds);
        if (!IsLoaded)
            return;
        Animator.Update(seconds);
        Tik.Update(seconds);
        Effects.Update(seconds);
        Bubble.Update(seconds);
        OnUpdate(seconds);
    }

    public void Resize(Size size)
    {
        if (size.Width < 1 || size.Height < 1)
            return;
        Camera.View = size;
        _overviewScale = Math.Max(size.Width / IsoCamera.SceneWidth, size.Height / IsoCamera.SceneHeight);
        CacheScale = Math.Max(_overviewScale, size.Height / ViewHeight);
        _playBackground?.Dispose();
        _overviewBackground?.Dispose();
        _playBackground = _overviewBackground = null;
        AimCamera();
    }

    /// <summary>Kameranın yerini yakınlaşmaya göre hesaplar; görüntü arka planın dışına taşmaz.</summary>
    private void AimCamera()
    {
        double centerX = Pack?.Background.CenterX ?? 0, centerY = Pack?.Background.CenterY ?? 2.7;
        Camera.Scale = _zoom <= 0 ? _overviewScale : _zoom >= 1 ? CacheScale : _overviewScale + (CacheScale - _overviewScale) * _zoom;

        double marginX = IsoCamera.SceneWidth / 2 - Camera.View.Width / 2.0 / Camera.Scale;
        double marginY = IsoCamera.SceneHeight / 2 - Camera.View.Height / 2.0 / Camera.Scale;
        double x = centerX + (_focusX - centerX) * _zoom, y = centerY + (_focusY - centerY) * _zoom;
        Camera.CenterX = Math.Clamp(x, centerX - Math.Max(0, marginX), centerX + Math.Max(0, marginX));
        Camera.CenterY = Math.Clamp(y, centerY - Math.Max(0, marginY), centerY + Math.Max(0, marginY))
                         + _shake * Math.Sin(Time * 70) * 0.5;
    }

    // ---------------------------------------------------------------- Çizim

    public void Draw(Graphics g)
    {
        AimCamera();
        PointF origin = DrawBackground(g);
        if (!IsLoaded)
            return;

        g.CompositingQuality = CompositingQuality.HighSpeed;
        g.InterpolationMode = InterpolationMode.Bilinear;
        g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        foreach (var (name, loop) in Pack.Loops)
        {
            if (LoopTime(name) is double time)
                loop.Draw(g, origin, Camera.Scale, CacheScale, time);
        }

        // Uzaktaki parçalar önce çizilir; yakındakiler onların üzerini örter.
        _items.Clear();
        AddDecor();
        AddItems();
        if (Tik.Opacity > 0)
            AddItem(Tik.Position, graphics => Tik.Draw(graphics, Camera, CacheScale));
        foreach (var item in _items.OrderByDescending(item => item.Depth))
            item.Draw(g);

        Effects.Draw(g, Camera, UiScale);
        if (_zoom >= 1)
        {
            DrawOverlay(g);
            DrawPrompt(g);
        }
        Bubble.Draw(g, Camera.ToScreen(Tik.Position), Camera.Scale, Camera.View, UiScale);
        if (_flash > 0)
        {
            using var white = new SolidBrush(Color.FromArgb((int)(255 * _flash), Color.White));
            g.FillRectangle(white, 0, 0, Camera.View.Width, Camera.View.Height);
        }
    }

    /// <summary>Döngünün o andaki süresi. null ise döngü henüz çalışmıyordur (büyük saat gibi).</summary>
    protected virtual double? LoopTime(string name) => Time;

    /// <returns>Arka planın sol üst köşesinin ekrandaki yeri</returns>
    private PointF DrawBackground(Graphics g)
    {
        double centerX = Pack?.Background.CenterX ?? 0, centerY = Pack?.Background.CenterY ?? 2.7;
        PointF origin = Camera.ToScreen(centerX - IsoCamera.SceneWidth / 2, centerY + IsoCamera.SceneHeight / 2);
        bool isOverview = _zoom <= 0;
        Bitmap image = isOverview
            ? _overviewBackground ??= ScaleBackground(_overviewScale)
            : _playBackground ??= ScaleBackground(CacheScale);

        g.CompositingMode = CompositingMode.SourceCopy;
        if (isOverview || _zoom >= 1)
        {
            g.DrawImageUnscaled(image, (int)Math.Round(origin.X), (int)Math.Round(origin.Y));
        }
        else
        {
            g.InterpolationMode = InterpolationMode.Bilinear;
            g.DrawImage(image, origin.X, origin.Y,
                (float)(IsoCamera.SceneWidth * Camera.Scale) + 1, (float)(IsoCamera.SceneHeight * Camera.Scale) + 1);
        }
        g.CompositingMode = CompositingMode.SourceOver;
        return origin;
    }

    private Bitmap ScaleBackground(double scale)
    {
        Image source = ImageHelper.Get(_level.BackgroundPath);
        // Kenarda boşluk kalmasın diye bir piksel fazlasıyla
        var bitmap = new Bitmap((int)Math.Ceiling(IsoCamera.SceneWidth * scale) + 1, (int)Math.Ceiling(IsoCamera.SceneHeight * scale) + 1,
            PixelFormat.Format32bppPArgb);
        using Graphics g = Graphics.FromImage(bitmap);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.CompositingMode = CompositingMode.SourceCopy;
        using var attributes = new ImageAttributes();
        attributes.SetWrapMode(WrapMode.TileFlipXY);
        g.DrawImage(source, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
        return bitmap;
    }

    private void AddDecor()
    {
        foreach (DecorInfo decor in Pack.Decor)
        {
            SpriteSheet sheet = Pack.Has(decor.Sprite) ? Pack.Sprite(decor.Sprite) : Shared.Sprite(decor.Sprite);
            double phase = decor.X * 1.7 + decor.Y; // her parça farklı anda hareket etsin
            double lift = decor.Bob * Math.Sin(2 * Math.PI * Time / decor.Period + phase);
            var position = new Point3(decor.X, decor.Y, decor.Z + lift);
            AddSprite(sheet, position, decor.Row, sheet.FrameAt(Time + phase + 100), isSmooth: decor.Bob > 0);
        }
    }

    protected void AddItem(Point3 position, Action<Graphics> draw, double depthOffset = 0) =>
        _items.Add((position.Depth + depthOffset, draw));

    /// <param name="depthOffset">Eksi değer parçayı öne, artı değer arkaya alır.</param>
    /// <param name="isSmooth">Yavaş hareket eden parçalar tam piksele yuvarlanmadan çizilir.</param>
    protected void AddSprite(SpriteSheet sheet, Point3 position, int row = 0, int frame = 0, double opacity = 1,
        double size = 1, double depthOffset = 0, bool isSmooth = false) =>
        AddItem(position, g => sheet.Draw(g, Camera.ToScreen(position), Camera.Scale, CacheScale, row, frame, opacity, size, isSmooth), depthOffset);

    // ---------------------------------------------------------------- Çizim yardımcıları

    /// <summary>Neon ışın: genişten inceye üst üste çizilen saydam çizgiler.</summary>
    protected void DrawGlowLine(Graphics g, Point3 from, Point3 to, Color color, double width, double strength = 1)
    {
        PointF a = Camera.ToScreen(from), b = Camera.ToScreen(to);
        for (int i = 4; i >= 1; i--)
        {
            using var glow = new Pen(Color.FromArgb((int)(34 * strength), color), (float)(width * Camera.Scale * i * 1.35))
            { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(glow, a, b);
        }
        using var core = new Pen(Color.FromArgb((int)(255 * strength), ThemeManager.Blend(color, Color.White, 0.65f)), (float)(width * Camera.Scale))
        { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLine(core, a, b);
    }

    /// <summary>Verilen köşelerden oluşan ışıklı çerçeve (seçili kare, ipucu).</summary>
    protected void DrawOutline(Graphics g, IEnumerable<Point3> corners, Color color, double strength = 1)
    {
        PointF[] points = corners.Select(Camera.ToScreen).ToArray();
        using var fill = new SolidBrush(Color.FromArgb((int)(46 * strength), color));
        using var glow = new Pen(Color.FromArgb((int)(70 * strength), color), 8 * UiScale) { LineJoin = LineJoin.Round };
        using var line = new Pen(Color.FromArgb((int)(235 * strength), color), 2.4f * UiScale) { LineJoin = LineJoin.Round };
        g.FillPolygon(fill, points);
        g.DrawPolygon(glow, points);
        g.DrawPolygon(line, points);
    }

    /// <summary>Zemindeki bir karenin köşeleri.</summary>
    protected static Point3[] FloorSquare(Point3 center, double half = 0.46) => new[]
    {
        center + new Point3(-half, -half), center + new Point3(half, -half),
        center + new Point3(half, half), center + new Point3(-half, half)
    };

    /// <summary>0 ile 1 arasında gidip gelen değer; dikkat çeken parçalar için.</summary>
    protected double Pulse(double speed = 1.2) => 0.5 + 0.5 * Math.Sin(Time * speed * 2 * Math.PI);

    private void DrawPrompt(Graphics g)
    {
        if (Prompt == "")
            return;
        using var font = new Font("Segoe UI Semibold", 12.5f * UiScale * 96 / 72, GraphicsUnit.Pixel);
        SizeF text = g.MeasureString(Prompt, font);
        float width = text.Width + 36 * UiScale, height = text.Height + 14 * UiScale;
        var box = new RectangleF((Camera.View.Width - width) / 2, 14 * UiScale, width, height);
        using GraphicsPath path = ThemeManager.RoundedRectangle(box, height / 2);
        using var fill = new SolidBrush(Color.FromArgb(215, ThemeManager.Background));
        using var border = new Pen(Color.FromArgb(170, ThemeManager.Accent), 1.5f * UiScale);
        using var brush = new SolidBrush(ThemeManager.Text);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.FillPath(fill, path);
        g.DrawPath(border, path);
        g.DrawString(Prompt, font, brush, box, format);
    }

    public virtual void Dispose()
    {
        Animator.Clear();
        _playBackground?.Dispose();
        _overviewBackground?.Dispose();
        Bubble.Dispose();
        Pack?.Dispose();
        Shared?.Dispose();
        _robotFloor?.Dispose();
        _robotWalls?.Dispose();
        GC.SuppressFinalize(this);
    }
}
