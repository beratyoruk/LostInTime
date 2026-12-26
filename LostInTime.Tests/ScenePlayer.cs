using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Scenes;
using LostInTime.Services;

namespace LostInTime.Tests;

/// <summary>
/// Bir sahneyi pencere açmadan oynatır: zamanı elle ilerletir, bulmacaları çözer ve istenirse
/// o anki karenin görüntüsünü alır. GameForm'un yaptığı işin sade hâlidir.
/// </summary>
internal sealed class ScenePlayer : IDisposable
{
    private const double Frame = 1 / 60.0;

    public ScenePlayer(Level level, int stage = 0, Size? size = null, int seed = 7)
    {
        // Animasyonlar bitince devamı hemen, aynı iş parçacığında çalışsın.
        SynchronizationContext.SetSynchronizationContext(null);
        var session = new GameSession
        {
            User = new User { Username = "test" },
            Level = level,
            Puzzles = GameService.LoadPuzzles(level.LevelId),
            StageIndex = stage
        };
        Scene = GameScene.Create(session, new Random(seed));
        Scene.PuzzleSolved += async (_, _) =>
        {
            SolvedCount++;
            await Scene.Advance();
        };
        Scene.MistakeMade += (_, _) => MistakeCount++;
        Scene.Resize(size ?? new Size(1475, 698));
        Scene.UiScale = 1.25f;
        Scene.Load();
    }

    public GameScene Scene { get; }
    public int SolvedCount { get; private set; }
    public int MistakeCount { get; private set; }
    public double Seconds { get; private set; }

    /// <summary>Verilen süre kadar ilerletir.</summary>
    public void Run(double seconds)
    {
        for (double t = 0; t < seconds; t += Frame)
            Step();
    }

    public void RunUntil(Func<bool> condition, string description, double maxSeconds = 60)
    {
        for (double t = 0; !condition(); t += Frame)
        {
            Assert.True(t < maxSeconds, $"{description} ({maxSeconds} saniyede olmadı)");
            Step();
        }
    }

    private void Step()
    {
        Scene.Update(Frame);
        Seconds += Frame;
    }

    public void Begin()
    {
        Task task = Scene.Begin();
        RunUntil(() => Scene.IsPlaying, "Bulmaca başlamadı");
        Assert.True(task.IsCompletedSuccessfully, task.Exception?.ToString());
    }

    /// <summary>Şu anki bulmacayı oyuncu gibi çözer; bir sonraki bulmaca başlayınca döner.</summary>
    public void SolveCurrent(Action? onEachMove = null)
    {
        int solvedBefore = SolvedCount, stage = Scene.Stage;
        while (SolvedCount == solvedBefore)
        {
            Move();
            onEachMove?.Invoke();
        }
        RunUntil(() => Scene.Stage > stage, "Tik sıradaki bulmacaya geçmedi");
        Assert.True(Scene.IsPlaying || Scene.Stage == Scene.Puzzles.Length);
    }

    /// <summary>Çözüme götüren tek bir hamle yapar ve animasyonunun bitmesini bekler.</summary>
    public void Move()
    {
        RunUntil(() => TryMove(Scene), "Hamle yapılamadı");
        if (Scene is TempleScene)
            RunUntil(() => Scene.CanUndo || !Scene.IsPlaying, "Tik adımını bitirmedi", 3);
        else
            Run(0.25);
    }

    /// <summary>Bulmaca hazırsa oyuncu gibi doğru hamleyi yapar. Sahne beklemedeyse (sıra gösterilirken) false döner.</summary>
    public static bool TryMove(GameScene scene)
    {
        if (!scene.IsPlaying)
            return false;
        switch (scene)
        {
            case LibraryScene library:
                if (!scene.Prompt.StartsWith("Sıra sende"))
                    return false;
                library.PressBook(((MemoryPuzzle)scene.CurrentPuzzle).NextBook);
                return true;
            case CubeScene cube:
                cube.RotateDisc(((PathPuzzle)scene.CurrentPuzzle).NextHint()!.Value);
                return true;
            case LabScene lab:
                lab.RotateMirror(((LaserPuzzle)scene.CurrentPuzzle).NextHint()!.Value);
                return true;
            case TempleScene:
                Direction direction = ((PushPuzzle)scene.CurrentPuzzle).FindSolution()![0];
                return scene.KeyDown(direction switch
                {
                    Direction.Up => Keys.Up, Direction.Right => Keys.Right, Direction.Down => Keys.Down, _ => Keys.Left
                });
            case TowerScene tower:
                var (peg, size) = ((GearPuzzle)scene.CurrentPuzzle).NextHint()!.Value;
                return tower.PlaceGear(peg, size!.Value);
            default:
                return false;
        }
    }

    /// <summary>LOSTINTIME_SCREENSHOTS verilmişse o anki kareyi kaydeder.</summary>
    public void Capture(string name)
    {
        string? folder = Environment.GetEnvironmentVariable("LOSTINTIME_SCREENSHOTS");
        if (string.IsNullOrEmpty(folder))
            return;
        Directory.CreateDirectory(folder);
        using Bitmap bitmap = Draw();
        bitmap.Save(Path.Combine(folder, name + ".png"), ImageFormat.Png);
    }

    public Bitmap Draw()
    {
        var bitmap = new Bitmap(Scene.Camera.View.Width, Scene.Camera.View.Height, PixelFormat.Format32bppPArgb);
        using Graphics g = Graphics.FromImage(bitmap);
        Scene.Draw(g);
        return bitmap;
    }

    public void Dispose() => Scene.Dispose();
}
