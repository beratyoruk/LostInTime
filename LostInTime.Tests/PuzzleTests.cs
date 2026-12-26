using System.Diagnostics;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Services;
using Xunit.Abstractions;

namespace LostInTime.Tests;

/// <summary>Bulmaca kuralları: ekran olmadan, yalnızca mantık.</summary>
public class PuzzleTests : TestBase
{
    private readonly ITestOutputHelper _output;

    public PuzzleTests(ITestOutputHelper output) => _output = output;

    private static T Create<T>(int levelId, int stage, int seed = 1) where T : Puzzle =>
        (T)Puzzle.Create(GameService.LoadPuzzles(levelId)[stage - 1], new Random(seed));

    [Fact]
    public void Butun_bulmacalar_cozulmemis_baslar_ve_ipuclariyla_cozulur()
    {
        for (int levelId = 1; levelId <= 5; levelId++)
        {
            foreach (PuzzleDefinition definition in GameService.LoadPuzzles(levelId))
            {
                for (int seed = 0; seed < 25; seed++)
                {
                    Puzzle puzzle = Puzzle.Create(definition, new Random(seed));
                    Assert.False(puzzle.IsSolved, $"{definition.Title} çözülmüş başladı");
                    int moves = FollowHints(puzzle);
                    Assert.True(puzzle.IsSolved, definition.Title);
                    puzzle.Reset();
                    Assert.False(puzzle.IsSolved, $"{definition.Title} baştan başlamadı");
                    puzzle.Solve();
                    Assert.True(puzzle.IsSolved);
                    if (seed == 0)
                        _output.WriteLine($"{levelId}.{definition.StageNumber} {definition.Title}: {moves} hamle");
                    if (puzzle is PushPuzzle or GearPuzzle)
                        break; // bu türlerde rastgelelik yok
                }
            }
        }
    }

    /// <summary>Yalnızca ipuçlarını izleyerek çözer; hamle sayısını döndürür.</summary>
    private static int FollowHints(Puzzle puzzle)
    {
        int moves = 0;
        for (; !puzzle.IsSolved; moves++)
        {
            Assert.True(moves < 200, "İpuçları çözüme götürmüyor");
            switch (puzzle)
            {
                case MemoryPuzzle memory: Assert.NotEqual(PressResult.Wrong, memory.Press(memory.NextBook)); break;
                case PathPuzzle path: Assert.True(path.Rotate(path.NextHint()!.Value)); break;
                case LaserPuzzle laser: Assert.True(laser.Rotate(laser.NextHint()!.Value)); break;
                case PushPuzzle push: Assert.NotEqual(MoveResult.Blocked, push.Move(push.FindSolution()![0])); break;
                case GearPuzzle gear:
                    var (peg, size) = gear.NextHint()!.Value;
                    Assert.True(gear.Place(peg, size!.Value));
                    break;
            }
        }
        return moves;
    }

    [Fact]
    public void Tapinak_ipucu_aninda_bulunur()
    {
        for (int stage = 1; stage <= 3; stage++)
        {
            PushPuzzle puzzle = Create<PushPuzzle>(4, stage);
            var watch = Stopwatch.StartNew();
            int length = puzzle.FindSolution()!.Count;
            _output.WriteLine($"4.{stage}: {length} adım, {watch.ElapsedMilliseconds} ms");
            Assert.True(watch.ElapsedMilliseconds < 700);
        }
    }

    [Fact]
    public void Yanlis_kitap_turu_bastan_baslatir()
    {
        MemoryPuzzle puzzle = Create<MemoryPuzzle>(1, 1);
        Assert.Equal((1, 2), (puzzle.Round, puzzle.RoundCount));
        Assert.Equal(PressResult.Correct, puzzle.Press(puzzle.NextBook));
        Assert.Equal(PressResult.Wrong, puzzle.Press((puzzle.NextBook + 1) % puzzle.BookCount));
        Assert.Equal(0, puzzle.Progress);
        Assert.Equal(3, puzzle.CurrentSequence.Count);
        foreach (int book in puzzle.CurrentSequence.ToList())
            puzzle.Press(book);
        Assert.Equal((2, 4), (puzzle.Round, puzzle.CurrentSequence.Count));
    }

    [Fact]
    public void Tapinakta_tas_cekilemez_ve_geri_alinabilir()
    {
        PushPuzzle puzzle = Create<PushPuzzle>(4, 1);
        Assert.False(puzzle.CanUndo);
        Cell player = puzzle.Player;
        Cell[] blocks = puzzle.Blocks.ToArray();
        List<Direction> solution = puzzle.FindSolution()!;
        foreach (Direction direction in solution)
            puzzle.Move(direction);
        Assert.True(puzzle.IsSolved);
        for (int i = 0; i < solution.Count; i++)
            Assert.True(puzzle.Undo());
        Assert.False(puzzle.Undo());
        Assert.Equal(player, puzzle.Player);
        Assert.Equal(blocks, puzzle.Blocks);
    }

    [Fact]
    public void Disliler_ust_uste_takilamaz_ve_komsular_ters_doner()
    {
        for (int stage = 1; stage <= 3; stage++)
        {
            GearPuzzle puzzle = Create<GearPuzzle>(5, stage);
            puzzle.Solve();
            Dictionary<int, GearMotion> motions = puzzle.Motions();
            Assert.Equal(1, motions[-1].Speed);
            Assert.NotEqual(0, motions[-2].Speed);
            int peg = puzzle.Placed.Keys.First();
            Assert.False(puzzle.Place(peg, puzzle.Placed[peg])); // dolu pim
            Assert.True(puzzle.Remove(peg));
            Assert.False(puzzle.IsSolved);
            Assert.False(puzzle.Motions().ContainsKey(-2));
        }
    }

    [Fact]
    public void Diskler_dort_turda_basa_doner()
    {
        PathPuzzle puzzle = Create<PathPuzzle>(2, 1);
        Cell cell = puzzle.Cells.First();
        int start = puzzle.TurnsAt(cell);
        for (int i = 0; i < 4; i++)
            puzzle.Rotate(cell);
        Assert.Equal(start, puzzle.TurnsAt(cell));
        Assert.False(puzzle.Rotate(new Cell(9, 9)));
    }
}
