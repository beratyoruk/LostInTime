using System.Diagnostics;
using System.Drawing;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Scenes;
using LostInTime.Services;
using Xunit.Abstractions;

namespace LostInTime.Tests;

/// <summary>Beş sahnenin baştan sona oynanışı, fare/klavye kullanımı ve çizim hızı.</summary>
public class SceneTests : TestBase
{
    private readonly ITestOutputHelper _output;

    public SceneTests(ITestOutputHelper output)
    {
        _output = output;
        SoundService.ApplySettings(new AppSettings { Volume = 0, MusicEnabled = false });
    }

    [Theory]
    [InlineData(1), InlineData(2), InlineData(3), InlineData(4), InlineData(5)]
    public void Sahne_bastan_sona_oynanir(int levelId)
    {
        using var player = new ScenePlayer(Levels.GetLevel(levelId)!);
        string name = player.Scene.GetType().Name.Replace("Scene", "");
        player.Capture($"{name}-0-genel");
        player.Begin();
        for (int stage = 0; stage < 3; stage++)
        {
            Assert.Equal(stage, player.Scene.Stage);
            player.Run(1.2);
            player.Capture($"{name}-{stage + 1}-a-baslangic");
            int move = 0;
            player.SolveCurrent(() =>
            {
                if (++move == 2)
                    player.Capture($"{name}-{stage + 1}-b-oynarken");
                if (!player.Scene.IsPlaying)
                {
                    player.Run(0.5);
                    player.Capture($"{name}-{stage + 1}-c-cozuldu");
                    player.Run(1.9);
                    player.Capture($"{name}-{stage + 1}-d-ilerliyor");
                    player.Run(1.2);
                    player.Capture($"{name}-{stage + 1}-e-ilerliyor");
                }
            });
        }
        Assert.Equal(3, player.SolvedCount);
        Assert.Equal(0, player.MistakeCount);
        Assert.False(player.Scene.IsPlaying);
        player.Capture($"{name}-4-bitti");
        _output.WriteLine($"{name}: {player.Seconds:0} sn");
    }

    [Theory]
    [InlineData(1), InlineData(2), InlineData(3), InlineData(4), InlineData(5)]
    public void Yarim_kalan_bolum_son_bulmacadan_surer(int levelId)
    {
        using var player = new ScenePlayer(Levels.GetLevel(levelId)!, stage: 2);
        player.Begin();
        player.Run(1);
        player.Capture($"{player.Scene.GetType().Name.Replace("Scene", "")}-5-devam");
        player.SolveCurrent();
        Assert.Equal(1, player.SolvedCount);
        Assert.Equal(3, player.Scene.Stage);
    }

    [Theory]
    [InlineData(1), InlineData(2), InlineData(3), InlineData(4), InlineData(5)]
    public void Cizim_saniyede_60_kareye_yetisir(int levelId)
    {
        using var player = new ScenePlayer(Levels.GetLevel(levelId)!, size: new Size(1920, 890));
        player.Begin();
        player.Run(0.5);
        using var bitmap = new Bitmap(1920, 890, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        using Graphics g = Graphics.FromImage(bitmap);
        for (int i = 0; i < 150; i++) // kareler belleğe alınsın
        {
            player.Run(1 / 60.0);
            player.Scene.Draw(g);
        }
        var watch = Stopwatch.StartNew();
        for (int i = 0; i < 120; i++)
        {
            player.Run(1 / 60.0);
            player.Scene.Draw(g);
        }
        double milliseconds = watch.Elapsed.TotalMilliseconds / 120;
        _output.WriteLine($"{player.Scene.GetType().Name}: {milliseconds:0.0} ms/kare, bellek {Environment.WorkingSet / 1048576} MB");
        Assert.True(milliseconds < 16, $"Bir kare {milliseconds:0.0} ms sürüyor");
    }
}
