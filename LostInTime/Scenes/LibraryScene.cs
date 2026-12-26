using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;

namespace LostInTime.Scenes;

/// <summary>
/// 1. bölüm, Kayıp Kütüphane: kitaplar sırayla açılıp parlar, oyuncu aynı sırayla dokunur.
/// Sıra bilinince kitaplar uçup köprü olur.
/// </summary>
public class LibraryScene : IslandScene
{
    private const double BookHeight = 0.55; // kaidenin üstü

    // Blender/library.py içindeki GLOWS ile aynı renkler
    private static readonly Color[] Glows =
    {
        ColorTranslator.FromHtml("#FF5C7A"), ColorTranslator.FromHtml("#38BDF8"), ColorTranslator.FromHtml("#FBBF24"),
        ColorTranslator.FromHtml("#A78BFA"), ColorTranslator.FromHtml("#34D399")
    };

    private readonly double[] _open = new double[5];     // her kitap ne kadar açık (0-1)
    private readonly bool[] _isBookGone;                 // adanın kitapları köprü oldu mu
    private double _bookOpacity = 1;                     // köprü kurulurken kitaplar kaybolur
    private double _shakeUntil;
    private int _hoverBook = -1, _hintBook = -1;
    private double _hintUntil;
    private bool _canPress;
    private int _showNumber;                             // yeni gösterim başlayınca eskisi durur

    public LibraryScene(Level level, IReadOnlyList<PuzzleDefinition> definitions, int stage, Random? random = null)
        : base(level, definitions, stage, random)
    {
        _isBookGone = Enumerable.Range(0, Puzzles.Length).Select(i => i < stage).ToArray();
    }

    private MemoryPuzzle Current => (MemoryPuzzle)CurrentPuzzle;

    /// <summary>Kitaplar Tik'in karşısında bir yay üzerinde durur.</summary>
    public Point3 BookPoint(int stage, int book)
    {
        int count = ((MemoryPuzzle)Puzzles[stage]).BookCount;
        double t = book - (count - 1) / 2.0;
        double right = t * (count > 4 ? 1.24 : 1.36), up = 0.5 - 0.14 * t * t;
        double sum = right / 0.7071, difference = up / 0.35355;
        return Islands[stage] + new Point3((sum - difference) / 2, (sum + difference) / 2);
    }

    // ---------------------------------------------------------------- Sırayı gösterme

    protected override void OnPuzzleStarted() => _ = ShowSequence();

    private async Task ShowSequence()
    {
        int number = ++_showNumber;
        _canPress = false;
        _hintBook = -1;
        Prompt = $"İzle!   Tur {Current.Round} / {Current.RoundCount}";
        await Animator.Wait(0.9);

        double pace = 0.72 - 0.1 * Stage; // her adada biraz daha hızlı
        foreach (int book in Current.CurrentSequence)
        {
            if (number != _showNumber)
                return;
            await OpenBook(book, pace);
        }
        if (number != _showNumber || !IsPlaying)
            return;
        _canPress = true;
        ShowProgress();
    }

    private void ShowProgress() => Prompt = $"Sıra sende!   {Current.Progress} / {Current.CurrentSequence.Count}";

    /// <summary>Kitabı açar, notasını çalar ve kapatır.</summary>
    private async Task OpenBook(int book, double seconds)
    {
        SoundService.PlayNote(book);
        Effects.Sparkle(BookPoint(Stage, book) + new Point3(0, 0, 1.1), Glows[book], 8, 0.8);
        await Animator.Run(seconds, t => _open[book] = t < 0.25 ? Ease.Out(t / 0.25) : t < 0.65 ? 1 : 1 - Ease.InOut((t - 0.65) / 0.35));
    }

    // ---------------------------------------------------------------- Oyuncunun sırası

    public override void MouseMove(PointF location)
    {
        _hoverBook = IsPlaying && _canPress ? BookAt(location) : -1;
        IsHandCursor = _hoverBook >= 0;
    }

    public override void MouseDown(PointF location)
    {
        int book = BookAt(location);
        if (book >= 0)
            PressBook(book);
    }

    /// <summary>Kitaplara 1-5 tuşlarıyla da dokunulabilir.</summary>
    public override bool KeyDown(Keys key)
    {
        int book = key is >= Keys.D1 and <= Keys.D5 ? key - Keys.D1 : key is >= Keys.NumPad1 and <= Keys.NumPad5 ? key - Keys.NumPad1 : -1;
        if (book < 0 || book >= Current.BookCount)
            return false;
        PressBook(book);
        return true;
    }

    private int BookAt(PointF location)
    {
        for (int book = 0; book < Current.BookCount; book++)
        {
            PointF center = Camera.ToScreen(BookPoint(Stage, book) + new Point3(0, 0, 0.75));
            double dx = (location.X - center.X) / Camera.Scale, dy = (location.Y - center.Y) / Camera.Scale;
            if (Math.Abs(dx) < 0.58 && Math.Abs(dy) < 0.85)
                return book;
        }
        return -1;
    }

    public void PressBook(int book)
    {
        if (!IsPlaying || !_canPress)
            return;
        _hintBook = -1;
        PressResult result = Current.Press(book);
        if (result == PressResult.Wrong)
        {
            _ = RepeatAfterMistake();
            return;
        }

        _ = OpenBook(book, 0.45);
        switch (result)
        {
            case PressResult.Correct:
                ShowProgress();
                break;
            case PressResult.RoundCompleted:
                _ = StartNextRound();
                break;
            case PressResult.Solved:
                _canPress = false;
                FinishPuzzle();
                break;
        }
    }

    private async Task RepeatAfterMistake()
    {
        int number = ++_showNumber;
        _canPress = false;
        _shakeUntil = Time + 0.45;
        Prompt = "Yanlış kitap! Sırayı bir daha izle.";
        SoundService.Play(Sound.Wrong);
        ReportMistake();
        await Animator.Wait(1.2);
        if (IsPlaying && number == _showNumber)
            await ShowSequence();
    }

    private async Task StartNextRound()
    {
        int number = ++_showNumber;
        _canPress = false;
        Prompt = "Harika! Melodi uzuyor...";
        await Animator.Wait(0.9);
        SoundService.Play(Sound.Place);
        await Animator.Wait(0.4);
        if (IsPlaying && number == _showNumber)
            await ShowSequence();
    }

    public override bool ShowHint()
    {
        if (!IsPlaying || !_canPress)
            return false;
        _hintBook = Current.NextBook;
        _hintUntil = Time + 4;
        return true;
    }

    public override void Restart()
    {
        base.Restart();
        if (IsPlaying)
            _ = ShowSequence();
    }

    // ---------------------------------------------------------------- Köprü: kitaplar uçar

    protected override double BridgeArc => 1.6;

    protected override Point3 BridgeStart(int stage, int piece, Point3 target)
    {
        if (piece == 0) // ilk kitap havalanırken adadaki bütün kitaplar kaidelerinden ayrılır
            _ = LaunchBooks(stage);
        return BookPoint(stage, piece + 1) + new Point3(0, 0, 1);
    }

    private async Task LaunchBooks(int stage)
    {
        await Animator.Run(0.8, t => _bookOpacity = 1 - t);
        _isBookGone[stage] = true;
        _bookOpacity = 1;
    }

    // ---------------------------------------------------------------- Çizim

    protected override void AddItems()
    {
        base.AddItems();
        SpriteSheet pedestal = Pack.Sprite("pedestal"), bookSheet = Pack.Sprite("book");
        for (int stage = 0; stage < Puzzles.Length; stage++)
        {
            bool isCurrent = stage == Stage;
            for (int book = 0; book < ((MemoryPuzzle)Puzzles[stage]).BookCount; book++)
            {
                Point3 point = BookPoint(stage, book);
                AddSprite(pedestal, point, depthOffset: 0.1);
                if (_isBookGone[stage])
                    continue;

                double shake = isCurrent && Time < _shakeUntil ? 0.05 * Math.Sin(Time * 60) : 0;
                double lift = 0.035 * Math.Sin(Time * 1.6 + book) + (isCurrent ? 0.12 * _open[book] : 0);
                var position = point + new Point3(shake, shake, BookHeight + lift);
                int frame = isCurrent ? (int)Math.Round(_open[book] * (bookSheet.Frames - 1)) : 0;
                double opacity = isCurrent ? _bookOpacity : 1;
                AddSprite(bookSheet, position, book, frame, opacity, isCurrent && _hoverBook == book ? 1.07 : 1, depthOffset: -0.4);

                bool isHint = isCurrent && _hintBook == book && Time < _hintUntil;
                if (isHint)
                    AddItem(point, g => DrawOutline(g, FloorSquare(point, 0.55), ThemeManager.Warning, 0.4 + 0.6 * Pulse()), 0.2);
            }
        }
    }
}
