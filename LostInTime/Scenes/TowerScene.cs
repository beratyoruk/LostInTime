using System.Drawing.Drawing2D;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>
/// 5. bölüm, Saat Kulesi: çantadaki dişliler pimlere takılır, motorun gücü altın çarka ulaşır.
/// Son bulmacadan sonra arkadaki dev saat yeniden çalışır.
/// </summary>
public class TowerScene : IslandScene
{
    private const double MotorSpeed = 0.9;      // radyan / saniye
    private const int SlotSize = 96;            // çantadaki bir gözün boyutu (%100 ölçekte piksel)

    private static readonly GearSize[] Sizes = { GearSize.S, GearSize.M, GearSize.L };
    private static readonly string[] SizeNames = { "Küçük", "Orta", "Büyük" };

    private readonly Dictionary<int, GearMotion>[] _motions;
    private readonly double[] _angles;          // her adadaki motorun döndüğü açı
    private GearSize? _held;                    // elde tutulan dişli
    private PointF _mouse, _pressPoint;
    private bool _isDragging;
    private int _hoverPeg = -1, _hintPeg = -1;
    private GearSize? _hintSize;
    private double _hintUntil, _shakeUntil;
    private double? _clockStart;

    public TowerScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random = null)
        : base(level, definitions, stage, random)
    {
        for (int i = 0; i < stage; i++)
            Puzzles[i].Solve();
        _motions = Puzzles.Select(puzzle => ((GearPuzzle)puzzle).Motions()).ToArray();
        _angles = new double[Puzzles.Length];
    }

    private GearPuzzle Current => (GearPuzzle)CurrentPuzzle;

    /// <summary>Bulmacadaki X, Y → adadaki yer (Blender/tower.py ile aynı).</summary>
    public static Point3 GearPosition(int stage, GearPoint point) => Islands[stage] + new Point3(-3 + point.X, -2 + point.Y);

    // ---------------------------------------------------------------- Oynanış

    protected override void OnPuzzleStarted() => Prompt = "Dişliyi seç, pime tak";

    /// <summary>Dişliyi pime takar. Sığmazsa Tik söyler; ceza yoktur.</summary>
    public bool PlaceGear(int peg, GearSize size)
    {
        if (!IsPlaying)
            return false;
        if (!Current.Place(peg, size))
        {
            SoundService.Play(Sound.Blocked);
            Say("Bu dişli buraya sığmıyor, komşusuna çarpıyor.", 4);
            _shakeUntil = Time + 0.4;
            return false;
        }
        SoundService.Play(Sound.Place);
        Effects.Sparkle(GearPosition(Stage, Current.Pegs[peg]) + new Point3(0, 0, 0.4), ThemeManager.Warning, 10, 1.2);
        GearsChanged();
        if (Current.IsSolved)
        {
            _held = null;
            SoundService.Play(Sound.Gear);
            FinishPuzzle();
        }
        else if (Current.IsJammed)
        {
            SoundService.Play(Sound.Wrong);
            Say("Mekanizma kilitlendi! Komşu dişliler ters yöne dönmeli.", 5);
        }
        return true;
    }

    private void GearsChanged()
    {
        _hintPeg = -1;
        _motions[Stage] = Current.Motions();
    }

    public override void MouseMove(PointF location)
    {
        _mouse = location;
        if (!IsPlaying)
        {
            IsHandCursor = false;
            return;
        }
        if (_held is not null && Distance(location, _pressPoint) > 12 * UiScale)
            _isDragging = true;
        _hoverPeg = PegAt(location);
        IsHandCursor = _held is not null || SlotAt(location) is not null || (_hoverPeg >= 0 && Current.Placed.ContainsKey(_hoverPeg));
    }

    public override void MouseDown(PointF location)
    {
        if (!IsPlaying)
            return;
        _pressPoint = _mouse = location;
        _isDragging = false;

        if (SlotAt(location) is GearSize size)
        {
            _held = _held == size || Current.Remaining(size) == 0 ? null : size;
            SoundService.Play(Sound.Step);
            return;
        }
        int peg = PegAt(location);
        if (_held is GearSize held)
        {
            if (peg >= 0)
                DropGear(peg, held);
            else
                _held = null; // boş yere tıklanınca dişli çantaya döner
        }
        else if (peg >= 0 && Current.Placed.TryGetValue(peg, out GearSize placed))
        {
            Current.Remove(peg);
            GearsChanged();
            SoundService.Play(Sound.Step);
            _held = placed; // takılı dişli ele alınır
        }
    }

    public override void MouseUp(PointF location)
    {
        // Yalnızca tıklandıysa dişli elde kalır; sürüklendiyse bırakılan yere takılır.
        if (!IsPlaying || !_isDragging || _held is not GearSize held)
            return;
        _isDragging = false;
        int peg = PegAt(location);
        if (peg >= 0)
            DropGear(peg, held);
        else
            _held = null;
    }

    private void DropGear(int peg, GearSize size)
    {
        if (Current.Placed.ContainsKey(peg))
            Current.Remove(peg); // dolu pime bırakılan dişli eskisinin yerini alır
        if (PlaceGear(peg, size) && Current.Remaining(size) == 0)
            _held = null;
        else if (_held is not null && Current.Placed.ContainsKey(peg))
            _held = null;
        GearsChanged();
    }

    private int PegAt(PointF location)
    {
        int nearest = -1;
        double best = 0.6 * Camera.Scale;
        for (int peg = 0; peg < Current.Pegs.Count; peg++)
        {
            double distance = Distance(location, Camera.ToScreen(GearPosition(Stage, Current.Pegs[peg]) + new Point3(0, 0, 0.15)));
            if (distance < best)
                (nearest, best) = (peg, distance);
        }
        return nearest;
    }

    private static double Distance(PointF a, PointF b) => Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    public override bool ShowHint()
    {
        if (!IsPlaying || Current.NextHint() is not (int peg, var size))
            return false;
        _hintPeg = peg;
        _hintSize = size;
        _hintUntil = Time + 6;
        Say(size is GearSize gear
            ? $"Parlayan pime {SizeNames[(int)gear].ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))} dişliyi tak."
            : "Parlayan pimdeki dişli yanlış, onu çıkaralım.", 6);
        return true;
    }

    public override void Restart()
    {
        base.Restart();
        _held = null;
        GearsChanged();
    }

    protected override void OnUpdate(double seconds)
    {
        for (int stage = 0; stage < _angles.Length; stage++)
        {
            bool isJammed = ((GearPuzzle)Puzzles[stage]).IsJammed;
            if (stage <= Stage && !isJammed) // sıradaki adaların motoru henüz çalışmaz
                _angles[stage] += MotorSpeed * seconds;
        }
    }

    // ---------------------------------------------------------------- Bölüm sonu: saat yeniden çalışır

    protected override async Task Celebrate(int stage)
    {
        Effects.Sparkle(GearPosition(stage, ((GearPuzzle)Puzzles[stage]).Target) + new Point3(0, 0, 0.5), ThemeManager.Warning, 30, 2);
        if (stage == Puzzles.Length - 1)
        {
            _clockStart = Time;
            SoundService.Play(Sound.Success);
            Say("Saat çalışıyor! Zaman yeniden akıyor!", 5);
        }
        await base.Celebrate(stage);
        await Animator.Wait(0.8);
    }

    protected override double? LoopTime(string name) => name != "clock" ? Time : Time - _clockStart;

    // ---------------------------------------------------------------- Çizim

    protected override void AddItems()
    {
        base.AddItems();
        for (int stage = 0; stage < Puzzles.Length; stage++)
        {
            var puzzle = (GearPuzzle)Puzzles[stage];
            AddGear(stage, puzzle.Motor, puzzle.Motor.Size, -1, "Motor");
            AddGear(stage, puzzle.Target, puzzle.Target.Size, -2, "Target");
            for (int peg = 0; peg < puzzle.Pegs.Count; peg++)
            {
                if (puzzle.Placed.TryGetValue(peg, out GearSize size))
                    AddGear(stage, puzzle.Pegs[peg], size, peg, "Brass");
                else
                    AddSprite(Pack.Sprite("peg"), GearPosition(stage, puzzle.Pegs[peg]));
            }
        }

        if (!IsPlaying)
            return;
        if (_hintPeg >= 0 && Time < _hintUntil)
        {
            Point3 center = GearPosition(Stage, Current.Pegs[_hintPeg]);
            double radius = _hintSize is GearSize hint ? GearPuzzle.Radius(hint) : 0.5;
            AddItem(center, g => DrawOutline(g, Circle(center, radius), ThemeManager.Warning, 0.4 + 0.6 * Pulse()), 0.5);
        }
        if (_held is GearSize held && _hoverPeg >= 0)
        {
            Point3 center = GearPosition(Stage, Current.Pegs[_hoverPeg]);
            Color color = Current.CanPlace(_hoverPeg, held) ? ThemeManager.Success : ThemeManager.Danger;
            AddItem(center, g => DrawOutline(g, Circle(center, GearPuzzle.Radius(held)), color, 0.9), 0.4);
        }
    }

    private void AddGear(int stage, GearPoint point, GearSize size, int key, string rowName)
    {
        SpriteSheet sheet = Pack.Sprite("gear" + size);
        double angle = 0;
        if (_motions[stage].TryGetValue(key, out GearMotion motion))
            angle = motion.Speed * _angles[stage] + motion.Phase;
        double shake = stage == Stage && Time < _shakeUntil && key >= 0 ? 0.03 * Math.Sin(Time * 70) : 0;
        AddSprite(sheet, GearPosition(stage, point) + new Point3(shake, 0), sheet.RowOf(rowName), FrameOf(sheet, size, angle));
    }

    /// <summary>Kareler dişlinin yalnızca kendini tekrar ettiği açıyı (90° veya 60°) kapsar.</summary>
    private static int FrameOf(SpriteSheet sheet, GearSize size, double angle)
    {
        double span = size == GearSize.L ? Math.PI / 3 : Math.PI / 2;
        double turn = angle / span - Math.Floor(angle / span);
        return (int)Math.Round(turn * sheet.Frames) % sheet.Frames;
    }

    private static IEnumerable<Point3> Circle(Point3 center, double radius) =>
        Enumerable.Range(0, 36).Select(i => center + new Point3(radius * Math.Cos(i * Math.PI / 18), radius * Math.Sin(i * Math.PI / 18)));

    // ---------------------------------------------------------------- Dişli çantası

    private RectangleF SlotBounds(int index)
    {
        float size = SlotSize * UiScale, gap = 10 * UiScale, margin = 24 * UiScale;
        return new RectangleF(margin + index * (size + gap), Camera.View.Height - margin - size, size, size);
    }

    private GearSize? SlotAt(PointF location)
    {
        for (int i = 0; i < Sizes.Length; i++)
        {
            if (SlotBounds(i).Contains(location))
                return Sizes[i];
        }
        return null;
    }

    /// <summary>Testler ve ipucu için: çantadaki gözün ortası.</summary>
    public PointF SlotCenter(GearSize size)
    {
        RectangleF slot = SlotBounds((int)size);
        return new PointF(slot.X + slot.Width / 2, slot.Y + slot.Height / 2);
    }

    protected override void DrawOverlay(Graphics g)
    {
        if (!IsPlaying)
            return;
        RectangleF first = SlotBounds(0), last = SlotBounds(Sizes.Length - 1);
        float padding = 12 * UiScale;
        var panel = RectangleF.FromLTRB(first.Left - padding, first.Top - 30 * UiScale, last.Right + padding, last.Bottom + padding);
        using var titleFont = new Font("Segoe UI Semibold", 10.5f * UiScale * 96 / 72, GraphicsUnit.Pixel);
        using var smallFont = new Font("Segoe UI Semibold", 9.5f * UiScale * 96 / 72, GraphicsUnit.Pixel);
        using var textBrush = new SolidBrush(ThemeManager.Text);
        using var mutedBrush = new SolidBrush(ThemeManager.TextMuted);
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

        using (GraphicsPath path = ThemeManager.RoundedRectangle(panel, 16 * UiScale))
        using (var fill = new SolidBrush(Color.FromArgb(222, ThemeManager.Surface)))
        using (var border = new Pen(Color.FromArgb(150, ThemeManager.Primary), 1.5f * UiScale))
        {
            g.FillPath(fill, path);
            g.DrawPath(border, path);
        }
        g.DrawString("Dişli çantası", titleFont, textBrush, first.Left, panel.Top + 6 * UiScale);

        for (int i = 0; i < Sizes.Length; i++)
            DrawSlot(g, i, smallFont, textBrush, mutedBrush);

        if (_held is GearSize held)
        {
            SpriteSheet sheet = Pack.Sprite("gear" + held);
            sheet.Draw(g, _mouse, Camera.Scale, CacheScale, sheet.RowOf("Brass"), 0, 0.85);
        }
    }

    private void DrawSlot(Graphics g, int index, Font font, Brush textBrush, Brush mutedBrush)
    {
        GearSize size = Sizes[index];
        RectangleF slot = SlotBounds(index);
        int count = Current.Remaining(size);
        bool isHint = _hintSize == size && _hintPeg >= 0 && Time < _hintUntil;
        bool isActive = _held == size || (count > 0 && slot.Contains(_mouse));

        using GraphicsPath path = ThemeManager.RoundedRectangle(slot, 12 * UiScale);
        using var fill = new SolidBrush(isActive ? ThemeManager.Blend(ThemeManager.Card, ThemeManager.Primary, 0.35f) : ThemeManager.Card);
        Color borderColor = isHint ? ThemeManager.Warning : isActive ? ThemeManager.Accent : ThemeManager.Blend(ThemeManager.Card, ThemeManager.TextMuted, 0.35f);
        using var border = new Pen(borderColor, (isHint || isActive ? 2.4f : 1.2f) * UiScale);
        g.FillPath(fill, path);
        g.DrawPath(border, path);

        // Üç boy da göze sığsın ama aralarındaki fark belli olsun
        SpriteSheet sheet = Pack.Sprite("gear" + size);
        double shrink = size switch { GearSize.S => 0.5, GearSize.M => 0.36, _ => 0.28 };
        double pixels = SlotSize * UiScale;
        sheet.Draw(g, new PointF(slot.X + slot.Width / 2, slot.Y + slot.Height * 0.46f), Camera.Scale, CacheScale,
            sheet.RowOf("Brass"), 0, count > 0 ? 1 : 0.25, shrink * pixels / Camera.Scale);
        g.DrawString(SizeNames[index], font, mutedBrush, slot.X + 7 * UiScale, slot.Bottom - 22 * UiScale);
        using var right = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString("x" + count, font, textBrush, slot.Right - 6 * UiScale, slot.Bottom - 22 * UiScale, right);
    }
}
