using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LostInTime.Controls;
using LostInTime.Forms;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Puzzles;
using LostInTime.Scenes;
using LostInTime.Services;
using static LostInTime.Tests.UiRunner;

namespace LostInTime.Tests;

/// <summary>Arayüz testlerinin ortak kısmı: sessiz ayarlar ve sık kullanılan adımlar.</summary>
public abstract class UiTestBase : TestBase
{
    private readonly string _assetsFolder = ImageHelper.AssetsFolder;

    protected UiTestBase()
    {
        var settings = new AppSettings { Volume = 0, MusicEnabled = false }; // testler ses çıkarmasın
        FileService.SaveSettings(settings);
        SoundService.ApplySettings(settings);
        ThemeManager.SetTheme(settings.Theme);
    }

    protected void RestoreAssets() => ImageHelper.AssetsFolder = _assetsFolder;

    protected static async Task<MainMenuForm> LoginThroughForm(string username)
    {
        new LoginForm().Show();
        LoginForm login = await WaitForm<LoginForm>();
        Find<NeonTextBox>(login, "txtUsername").Text = username;
        Find<NeonTextBox>(login, "txtPassword").Text = Password;
        Click(login, "btnLogin");
        return await WaitForm<MainMenuForm>();
    }

    protected static GameScene SceneOf(GameForm form) => Find<SceneView>(form, "sceneView").Scene!;

    /// <summary>
    /// Koşul sağlanana kadar bekler. Beklerken sahnenin animasyonlarını hızlandırır; pil yalnızca
    /// formun kendi saatine göre azaldığı için etkilenmez.
    /// </summary>
    protected static async Task WaitScene(GameForm form, Func<bool> condition, string description)
    {
        GameScene scene = SceneOf(form);
        for (int i = 0; !condition(); i++)
        {
            Assert.True(i < 3000, description);
            for (int k = 0; k < 6 && !condition(); k++)
                scene.Update(1 / 60.0);
            await Task.Delay(1);
        }
    }

    /// <summary>Hikâye kartını geçer; bulmaca oyuncunun eline geçince döner.</summary>
    protected static async Task Begin(GameForm form)
    {
        await WaitUntil(() => Find<Button>(form, "btnStart").Enabled, "Sahne yüklenmedi", 20000);
        Click(form, "btnStart");
        await WaitScene(form, () => SceneOf(form).IsPlaying, "Bulmaca başlamadı");
    }

    /// <summary>Şu anki bulmacayı formun içindeki sahnede çözer.</summary>
    protected static async Task SolvePuzzle(GameForm form)
    {
        GameScene scene = SceneOf(form);
        while (scene.IsPlaying)
            await WaitScene(form, () => ScenePlayer.TryMove(scene) || !scene.IsPlaying, "Hamle yapılamadı");
        if (scene.Stage < scene.Puzzles.Length - 1)
            await WaitScene(form, () => scene.IsPlaying, "Tik sıradaki bulmacaya geçmedi");
    }

    /// <summary>Son bulmaca çözüldükten sonra Tik'in kaçışını ve sonuç ekranını bekler.</summary>
    protected static async Task<ResultForm> WaitResult(GameForm form)
    {
        GameScene scene = SceneOf(form);
        for (int i = 0; i < 1500 && !Application.OpenForms.OfType<ResultForm>().Any(); i++)
        {
            for (int k = 0; k < 6; k++)
                scene.Update(1 / 60.0);
            await Task.Delay(1);
        }
        return await WaitForm<ResultForm>();
    }
}

/// <summary>Bir oyuncunun izleyeceği adımları gerçek formlar üzerinden dener.</summary>
public class UiFlowTests : UiTestBase
{
    [Fact]
    public void Kayit_giris_ve_ilk_bolum_formlardan_tamamlanir()
    {
        Run(async () =>
        {
            new LoginForm().Show();
            LoginForm login = await WaitForm<LoginForm>();

            // Boş alan ve olmayan kullanıcı
            Click(login, "btnLogin");
            await WaitUntil(() => TextOf(login, "lblMessage") == "Kullanıcı adını ve şifreni gir.", "Boş alan uyarısı yok");
            Find<NeonTextBox>(login, "txtUsername").Text = "Zaman_Yolcusu";
            Find<NeonTextBox>(login, "txtPassword").Text = "yanlisSifre";
            Click(login, "btnLogin");
            await WaitUntil(() => TextOf(login, "lblMessage") == "Kullanıcı adı veya şifre hatalı.", "Yanlış şifre uyarısı yok");
            Assert.Equal("", TextOf(login, "txtPassword"));

            // Kayıt: önce eşleşmeyen şifre, sonra doğru bilgiler
            Click(login, "btnRegister");
            RegisterForm register = await WaitForm<RegisterForm>();
            Find<NeonTextBox>(register, "txtUsername").Text = "Zaman_Yolcusu";
            Find<NeonTextBox>(register, "txtEmail").Text = "yolcu@example.com";
            Find<NeonTextBox>(register, "txtPassword").Text = Password;
            Find<NeonTextBox>(register, "txtPasswordRepeat").Text = "farkli123";
            Click(register, "btnRegister");
            await WaitUntil(() => TextOf(register, "lblMessage") != "", "Şifre uyarısı yok");
            Find<NeonTextBox>(register, "txtPasswordRepeat").Text = Password;
            Click(register, "btnRegister");
            MessageForm message = await WaitForm<MessageForm>();
            Click(message, "btnConfirm");

            // Kayıttan sonra kullanıcı adı hazır gelir
            login = await WaitForm<LoginForm>();
            Assert.Equal("Zaman_Yolcusu", TextOf(login, "txtUsername"));
            Find<NeonTextBox>(login, "txtPassword").Text = Password;
            Click(login, "btnLogin");
            MainMenuForm menu = await WaitForm<MainMenuForm>();
            Assert.Contains("Zaman_Yolcusu", TextOf(menu, "lblWelcome"));
            Assert.False(Find<Button>(menu, "btnResume").Enabled);
            Assert.False(MenuItem(menu, "menuResume").Enabled);

            // Yalnızca ilk bölüm açık
            Click(menu, "btnPlay");
            LevelSelectForm select = await WaitForm<LevelSelectForm>();
            Assert.Equal(new[] { true, false, false, false, false }, Enumerable.Range(1, 5)
                .Select(i => Find<LevelCard>(select, "cardLevel" + i).PlayButton.Enabled));
            Click(select, Find<LevelCard>(select, "cardLevel1").PlayButton);

            // Yanlış kitap 10, ipucu 20 saniye pil götürür
            GameForm game = await WaitForm<GameForm>();
            await Begin(game);
            var library = (LibraryScene)SceneOf(game);
            var puzzle = (MemoryPuzzle)library.CurrentPuzzle;
            TimerRing battery = Find<TimerRing>(game, "timerRing");
            await WaitScene(game, () => library.Prompt.StartsWith("Sıra sende"), "Sıra oyuncuya gelmedi");
            double before = battery.Remaining;
            library.PressBook((puzzle.NextBook + 1) % puzzle.BookCount);
            await WaitUntil(() => battery.Remaining < before - 9.9, "Hata pil götürmedi");
            Assert.InRange(battery.Remaining, before - 12, before - 9.9);
            await WaitScene(game, () => library.Prompt.StartsWith("Sıra sende"), "Sıra yeniden gösterilmedi");
            before = battery.Remaining;
            Click(game, "btnHint");
            await WaitUntil(() => battery.Remaining < before - 19.9, "İpucu pil götürmedi");
            Assert.InRange(battery.Remaining, before - 22, before - 19.9);

            // Üç hızlı çözüm: 150 + 200 + 250, bölüm bonusu 200
            await SolvePuzzle(game);
            Assert.Equal("150", TextOf(game, "lblScore"));
            Assert.StartsWith("Bulmaca 2 / 3", TextOf(game, "lblStage"));
            await SolvePuzzle(game);
            Assert.Equal("350", TextOf(game, "lblScore"));
            await SolvePuzzle(game);
            ResultForm result = await WaitResult(game);
            Assert.Equal("Bölüm Tamamlandı!", TextOf(result, "lblTitle"));
            await WaitUntil(() => TextOf(result, "lblScore") == "800", "Puan 800 olmadı: " + TextOf(result, "lblScore"));
            Assert.Equal("3 / 3", Find<StatCard>(result, "cardSolved").Value);
            Assert.Equal("1", Find<StatCard>(result, "cardHints").Value);

            // Sonraki bölüm doğrudan açılır
            Click(result, "btnNextLevel");
            game = await WaitForm<GameForm>();
            Assert.Contains("Zaman Küpü", game.Text);
        });
        Assert.Single(Scores.GetHistory(Authentication.Login("Zaman_Yolcusu", Password)!.UserId));
    }

    [Fact]
    public void Pencere_kapatilinca_oyun_kaydedilir_ve_yeniden_acilista_surer()
    {
        CreateUser("kaydeden");
        CreateUser("baskasi");

        Run(async () =>
        {
            MainMenuForm menu = await LoginThroughForm("kaydeden");
            Click(menu, "btnPlay");
            LevelSelectForm select = await WaitForm<LevelSelectForm>();
            Click(select, Find<LevelCard>(select, "cardLevel1").PlayButton);
            GameForm game = await WaitForm<GameForm>();
            await Begin(game);
            await SolvePuzzle(game);
            game.Close(); // X tuşu
            await Task.Delay(Timeout.Infinite); // program kapanmazsa test zaman aşımına uğrar
        }, expectExit: true);

        RestartApplication();
        Run(async () =>
        {
            MainMenuForm menu = await LoginThroughForm("kaydeden");
            Assert.Contains("2. bulmaca", TextOf(menu, "lblStory"));
            Click(menu, "btnResume");
            GameForm game = await WaitForm<GameForm>();
            await WaitUntil(() => TextOf(game, "btnStart") == "Devam Et", "Devam Et yazmıyor", 20000);
            await Begin(game);
            Assert.StartsWith("Bulmaca 2 / 3", TextOf(game, "lblStage"));
            Assert.Equal("150", TextOf(game, "lblScore"));

            // Menü sorusu açıkken pil azalmaz; önce "Oyuna Dön", sonra "Kaydet ve Çık"
            Click(game, "btnMenu");
            MessageForm question = await WaitForm<MessageForm>();
            double battery = Find<TimerRing>(game, "timerRing").Remaining;
            await Task.Delay(600);
            Assert.Equal(battery, Find<TimerRing>(game, "timerRing").Remaining);
            Click(question, "btnCancel");
            await WaitUntil(() => !Application.OpenForms.OfType<MessageForm>().Any(), "Soru penceresi kapanmadı");
            await WaitUntil(() => Find<TimerRing>(game, "timerRing").Remaining < battery, "Pil yeniden azalmaya başlamadı");
            Click(game, "btnMenu");
            Click(await WaitForm<MessageForm>(), "btnConfirm");
            menu = await WaitForm<MainMenuForm>();

            // Kullanıcı değişince öncekinin bilgisi görünmez
            MenuItem(menu, "menuLogout").PerformClick();
            LoginForm login = await WaitForm<LoginForm>();
            Assert.Equal("", TextOf(login, "txtUsername"));
            Find<NeonTextBox>(login, "txtUsername").Text = "baskasi";
            Find<NeonTextBox>(login, "txtPassword").Text = Password;
            Click(login, "btnLogin");
            menu = await WaitForm<MainMenuForm>();
            Assert.DoesNotContain("kaydeden", TextOf(menu, "lblWelcome"));
            Assert.False(Find<Button>(menu, "btnResume").Enabled);
            Assert.Equal("0", Find<StatCard>(menu, "cardTotalScore").Value);
        });
    }

    [Fact]
    public void Pil_bitince_bolum_basarisiz_olur_ve_tekrar_oynanir()
    {
        User user = CreateUser();
        GameSession session = Start(user, 1);
        session.RemainingSeconds = 1.2;
        Run(async () =>
        {
            new GameForm(session).Show();
            GameForm game = await WaitForm<GameForm>();
            await Begin(game);
            Assert.False(Find<Button>(game, "btnHint").Enabled); // pil ipucuna yetmiyor
            ResultForm result = await WaitResult(game);
            Assert.Equal("Bölüm Başarısız", TextOf(result, "lblTitle"));
            Assert.False(Find<Button>(result, "btnNextLevel").Enabled);
            Click(result, "btnRetry");
            Assert.Contains("Kayıp Kütüphane", (await WaitForm<GameForm>()).Text);
        });
        Assert.False(Scores.GetHistory(user.UserId).Single().IsCompleted);
    }

    [Fact]
    public void Pil_bittikten_sonra_menu_dugmesi_sonucu_gosterir()
    {
        User user = CreateUser();
        GameSession session = Start(user, 1);
        session.RemainingSeconds = 0.6;
        Run(async () =>
        {
            new GameForm(session).Show();
            GameForm game = await WaitForm<GameForm>();
            await Begin(game);
            await WaitUntil(() => session.IsBatteryEmpty, "Pil bitmedi");
            Click(game, "btnMenu"); // Tik'in kapanma animasyonu sürüyor
            ResultForm result = await WaitForm<ResultForm>();
            Assert.Equal("Bölüm Başarısız", TextOf(result, "lblTitle"));
            Click(result, "btnMenu");
            Assert.False(Find<Button>(await WaitForm<MainMenuForm>(), "btnResume").Enabled);
        });
        Assert.False(Scores.GetHistory(user.UserId).Single().IsCompleted); // oyun yalnızca bir kez kaydedildi
    }

    [Fact]
    public void Fare_ve_klavye_sahneye_ulasir()
    {
        User user = CreateUser();
        for (int level = 1; level <= 3; level++)
            Play(user, level);
        Run(async () =>
        {
            // Küp: diske gerçek fare tıklaması
            new GameForm(user, Levels.GetLevel(2)!).Show();
            GameForm game = await WaitForm<GameForm>();
            await Begin(game);
            SceneView view = Find<SceneView>(game, "sceneView");
            var path = (PathPuzzle)view.Scene!.CurrentPuzzle;
            foreach (Cell cell in path.Cells.ToList())
            {
                int turns = path.TurnsAt(cell);
                ClickAt(view, view.Scene.Camera.ToScreen(CubeScene.CellPoint(0, cell)));
                await WaitUntil(() => path.TurnsAt(cell) == (turns + 1) % 4, $"{cell} diski tıklanınca dönmedi");
                if (path.IsSolved)
                    break;
            }
            game.Hide();
            game.Dispose();

            // Tapınak: ok tuşu Tik'i yürütür, "Geri Al" geri getirir
            new GameForm(user, Levels.GetLevel(4)!).Show();
            game = await WaitForm<GameForm>();
            await Begin(game);
            view = Find<SceneView>(game, "sceneView");
            var push = (PushPuzzle)view.Scene!.CurrentPuzzle;
            Cell start = push.Player;
            Assert.True(Find<Button>(game, "btnUndo").Visible);
            Assert.False(Find<Button>(game, "btnUndo").Enabled);
            Keys key = push.FindSolution()![0] switch
            {
                Direction.Up => Keys.Up, Direction.Right => Keys.Right, Direction.Down => Keys.Down, _ => Keys.Left
            };
            PressKey(game, key);
            await WaitUntil(() => push.Player != start, "Ok tuşu Tik'i yürütmedi");
            await WaitUntil(() => Find<Button>(game, "btnUndo").Enabled, "Geri Al açılmadı");
            Click(game, "btnUndo");
            await WaitUntil(() => push.Player == start, "Geri Al çalışmadı");

            // Kareye tıklayınca Tik oraya yürür
            Cell target = new[] { Direction.Up, Direction.Right, Direction.Down, Direction.Left }.Select(start.Next)
                .First(cell => push.FindWalk(cell) is not null);
            ClickAt(view, view.Scene.Camera.ToScreen(TempleScene.CellPoint(0, target)));
            await WaitUntil(() => push.Player == target, "Tıklanan kareye yürümedi");
            game.Hide();
            game.Dispose();
        });
    }

    [Fact]
    public void Menu_ogelerinin_hepsi_calisir()
    {
        User user = CreateUser();
        Start(user, 1);
        Run(async () =>
        {
            async Task Navigate<T>(string item, string? backButton) where T : Form
            {
                new MainMenuForm(user).Show();
                MainMenuForm menu = await WaitForm<MainMenuForm>();
                MenuItem(menu, item).PerformClick();
                T form = await WaitForm<T>();
                if (backButton is null)
                {
                    form.Hide(); // Close() programı kapatırdı
                    form.Dispose();
                    return;
                }
                Click(form, backButton);
                (await WaitForm<MainMenuForm>()).Dispose();
            }
            await Navigate<LevelSelectForm>("menuNewGame", "btnBack");
            await Navigate<GameForm>("menuResume", null);
            await Navigate<ProfileForm>("menuProfile", "btnBack");
            await Navigate<StatisticsForm>("menuStatistics", "btnBack");
            await Navigate<LoginForm>("menuLogout", null);

            new MainMenuForm(user).Show();
            MainMenuForm menu = await WaitForm<MainMenuForm>();
            async Task OpenDialog<T>(string item, Action<T> check) where T : Form
            {
                menu.BeginInvoke(MenuItem(menu, item).PerformClick);
                T dialog = await WaitForm<T>();
                check(dialog);
                dialog.Close();
                await WaitUntil(() => !Application.OpenForms.OfType<T>().Any(), item + " penceresi kapanmadı");
            }
            await OpenDialog<SettingsForm>("menuSound", f => Assert.True(Find<GlassPanel>(f, "pnlSound").Highlighted));
            await OpenDialog<SettingsForm>("menuTheme", f => Assert.True(Find<GlassPanel>(f, "pnlTheme").Highlighted));
            await OpenDialog<HelpForm>("menuHowToPlay", f => Assert.Equal("Nasıl Oynanır", TextOf(f, "lblTitle")));
            await OpenDialog<HelpForm>("menuAbout", f => Assert.Equal("Hakkında", TextOf(f, "lblTitle")));
            await OpenDialog<MessageForm>("menuExit", f => Assert.Contains("çıkmak", TextOf(f, "lblMessage")));
        });
    }

    [Fact]
    public void Ayarlar_kaydedilir_vazgecilirse_eski_hale_doner()
    {
        User user = CreateUser();
        string firstTheme = ThemeManager.Current.Name;
        Run(async () =>
        {
            new MainMenuForm(user).Show();
            MainMenuForm menu = await WaitForm<MainMenuForm>();

            async Task ChangeTheme(string button)
            {
                Click(menu, "btnSettings");
                SettingsForm form = await WaitForm<SettingsForm>();
                Click(form, Find<TableLayoutPanel>(form, "tblThemes").Controls.OfType<NeonButton>()
                    .Single(b => b.Text == "Antik Altın"));
                await WaitUntil(() => ThemeManager.Current.Name == "Antik Altın", "Tema ön izlenmedi");
                Find<NeonSwitch>(form, "switchNotifications").Checked = false;
                await Capture(form, "09-ayarlar-antik");
                Click(form, button);
                await WaitUntil(() => !Application.OpenForms.OfType<SettingsForm>().Any(), "Ayarlar kapanmadı");
            }
            await ChangeTheme("btnCancel");
            Assert.Equal(firstTheme, ThemeManager.Current.Name);
            Assert.True(FileService.LoadSettings().NotificationsEnabled);

            await ChangeTheme("btnSave");
            Assert.Equal("Antik Altın", ThemeManager.Current.Name);
            Assert.Equal("Antik Altın", FileService.LoadSettings().Theme);
            await Capture(menu, "03-menu-antik");
            Assert.False(FileService.LoadSettings().NotificationsEnabled);
        });
    }

    [Fact]
    public void Yarim_kalan_oyun_varken_bolum_secimi_sorar()
    {
        User user = CreateUser();
        GameSession saved = Start(user, 1);
        Game.SolveStage(saved);
        Run(async () =>
        {
            foreach ((string button, string expected) in new[] { ("btnCancel", "Devam Et"), ("btnConfirm", "Maceraya Başla") })
            {
                new LevelSelectForm(user).Show();
                LevelSelectForm select = await WaitForm<LevelSelectForm>();
                Click(select, Find<LevelCard>(select, "cardLevel1").PlayButton);
                Click(await WaitForm<MessageForm>(), button);
                GameForm game = await WaitForm<GameForm>();
                await WaitUntil(() => TextOf(game, "btnStart") == expected, expected + " yazmıyor", 20000);
                game.Hide();
                game.Dispose();
            }
        });
    }

    [Theory]
    [InlineData("X")]
    [InlineData("Esc")]
    public void Yarim_kalan_oyun_sorusu_kapatilinca_bolum_seciminde_kalinir(string way)
    {
        User user = CreateUser();
        Game.SolveStage(Start(user, 1));
        Run(async () =>
        {
            new LevelSelectForm(user).Show();
            LevelSelectForm select = await WaitForm<LevelSelectForm>();
            Click(select, Find<LevelCard>(select, "cardLevel1").PlayButton);
            MessageForm question = await WaitForm<MessageForm>();
            if (way == "X")
                question.Close();
            else
                PressKey(question, Keys.Escape);
            await WaitUntil(() => !Application.OpenForms.OfType<MessageForm>().Any(), "Soru penceresi kapanmadı");
            await Task.Delay(300); // oyun açılacaksa bu sürede açılır
            Assert.Equal(new Form[] { select }, Application.OpenForms.Cast<Form>());
        });
        Assert.Equal(1, FileService.LoadSave(user)!.StageIndex); // kayıt duruyor
    }

    [Fact]
    public void Oyna_dugmesine_cift_tiklamak_oyunu_bir_kez_acar()
    {
        User user = CreateUser();
        Run(async () =>
        {
            new LevelSelectForm(user).Show();
            LevelSelectForm select = await WaitForm<LevelSelectForm>();
            Button play = Find<LevelCard>(select, "cardLevel1").PlayButton;
            Click(select, play);
            Click(select, play); // ilki işlenirken ikincisi sırada bekler
            GameForm game = await WaitForm<GameForm>();
            await Task.Delay(500); // program kapanacaksa bu sürede kapanır
            Assert.Equal(new Form[] { game }, Application.OpenForms.Cast<Form>());
        });
    }

    [Fact]
    public void Sahibi_kapanan_soru_penceresi_programi_kapatmaz()
    {
        User user = CreateUser();
        Run(async () =>
        {
            new MainMenuForm(user).Show();
            MainMenuForm menu = await WaitForm<MainMenuForm>();
            Click(menu, "btnPlay");
            Click(menu, "btnExit"); // geçiş sürerken soru açılır, eski form kapanınca o da kapanır
            LevelSelectForm select = await WaitForm<LevelSelectForm>();
            await Task.Delay(500);
            Assert.Equal(new Form[] { select }, Application.OpenForms.Cast<Form>());
        });
    }
}

/// <summary>Grafikler, eksik görseller ve bütün ekranların yerleşimi.</summary>
public class UiScreenTests : UiTestBase
{
    [Fact]
    public void Grafikler_veritabanindaki_kayitlari_gosterir()
    {
        User user = CreateUser();
        Run(async () =>
        {
            new StatisticsForm(user).Show();
            StatisticsForm form = await WaitForm<StatisticsForm>();
            Assert.True(Find<Label>(form, "lblLevelsEmpty").Visible);
            Assert.True(Find<Label>(form, "lblHistoryEmpty").Visible);
            Assert.False(Find<Chart>(form, "chartLevels").Visible);
            form.Hide();
            form.Dispose();

            Play(user, 1, secondsPerPuzzle: 10);
            Play(user, 2, solved: 1);
            new StatisticsForm(user).Show();
            form = await WaitForm<StatisticsForm>();
            double[] Values(string chart) => Find<Chart>(form, chart).Series["Puan"].Points.Select(p => p.YValues[0]).ToArray();
            Assert.Equal(new double[] { 800, 100, 0, 0, 0 }, Values("chartLevels"));
            Assert.Equal(new double[] { 800, 100 }, Values("chartHistory"));

            // Her seviye kendi adıyla ayrı bir sütunda olmalı
            var columns = Find<Chart>(form, "chartLevels").Series["Puan"].Points;
            Assert.Equal(new double[] { 1, 2, 3, 4, 5 }, columns.Select(p => p.XValue));
            Assert.Equal(Levels.GetLevels().Select(l => l.LevelName), columns.Select(p => p.AxisLabel));
            Assert.Equal("2", Find<StatCard>(form, "cardGames").Value);
            Assert.Equal("1 / 5", Find<StatCard>(form, "cardLevels").Value);
            foreach (string name in new[] { "chartLevels", "chartHistory" })
            {
                Chart chart = Find<Chart>(form, name);
                Assert.True(chart.Visible);
                Assert.NotEqual("", chart.Titles[0].Text);
                Assert.NotEqual("", chart.ChartAreas[0].AxisX.Title);
                Assert.NotEqual("", chart.ChartAreas[0].AxisY.Title);
            }
        });
    }

    [Theory]
    [InlineData("menü")]
    [InlineData("oyun")]
    public void Gorseller_hic_yokken_butun_ekranlar_acilir(string group)
    {
        ImageHelper.AssetsFolder = Path.Combine(DataFolder, "olmayan-klasor");
        try
        {
            Run(() => VisitScreens(group, CreateUser("gorselsiz"), (form, name) => Capture(form, "eksik-" + name)));
        }
        finally
        {
            RestoreAssets();
        }
    }

    [Theory]
    [InlineData("menü", false)]
    [InlineData("menü", true)]
    [InlineData("oyun", false)]
    [InlineData("oyun", true)]
    public void Hicbir_ekranda_tasma_veya_kesilen_yazi_yoktur(string group, bool maximized)
    {
        var problems = new List<string>();
        Run(() => VisitScreens(group, CreateUser("Zaman_Yolcusu"), async (form, name) =>
        {
            if (maximized)
            {
                if (form is MessageForm or SettingsForm or HelpForm)
                    return;
                form.WindowState = FormWindowState.Maximized;
                await Task.Delay(100);
            }
            problems.AddRange(FindLayoutProblems(form).Select(p => name + ": " + p));
            await Capture(form, (maximized ? "tam-" : "") + name);
        }));
        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }

    private Task VisitScreens(string group, User user, Func<Form, string, Task> visit) =>
        group == "oyun" ? VisitGameScreens(user, visit) : VisitMenuScreens(user, visit);

    private static async Task Show<T>(T form, string name, Func<Form, string, Task> visit, Func<T, Task>? prepare = null) where T : Form
    {
        form.Show();
        await WaitForm<T>();
        if (prepare is not null)
            await prepare(form);
        await visit(form, name);
        form.Hide();
        form.Dispose();
    }

    /// <summary>Beş bölümün hikâye kartını, sahnesini ve sonuç ekranını açar.</summary>
    private async Task VisitGameScreens(User user, Func<Form, string, Task> visit)
    {
        static Task Ready(GameForm form) => WaitUntil(() => Find<Button>(form, "btnStart").Enabled, "Sahne yüklenmedi", 20000);

        await Show(new ResultForm(Play(user, 1, solved: 1)), "06-sonuc-basarisiz", visit);
        for (int level = 1; level <= 5; level++)
        {
            await Show(new GameForm(Start(user, level)), $"05-hikaye-{level}", visit, Ready);
            await Show(new GameForm(Start(user, level)), $"05-oyun-{level}", visit, Begin);
            GameResult result = Play(user, level, secondsPerPuzzle: 20);
            if (level is 1 or 5)
                await Show(new ResultForm(result), $"06-sonuc-{level}", visit);
        }
    }

    /// <summary>Oyun dışındaki ekranları önce yeni bir oyuncuyla, sonra dolu verilerle açar.</summary>
    private async Task VisitMenuScreens(User user, Func<Form, string, Task> visit)
    {
        await Show(new LoginForm(), "01-giris", visit);
        await Show(new LoginForm("Zaman_Yolcusu"), "01-giris-kayittan-sonra", visit);
        await Show(new RegisterForm(), "02-kayit", visit, async form =>
        {
            Click(form, "btnRegister");
            await WaitUntil(() => TextOf(form, "lblMessage") != "", "Uyarı yok");
        });
        await Show(new MainMenuForm(user), "03-menu-yeni-oyuncu", visit);
        await Show(new LevelSelectForm(user), "04-seviye-yeni-oyuncu", visit);
        await Show(new StatisticsForm(user), "07-istatistik-bos", visit);
        await Show(new ProfileForm(user), "08-profil-bos", visit);

        Play(user, 1, solved: 1);
        for (int level = 1; level <= 5; level++)
        {
            Play(user, level, secondsPerPuzzle: level % 2 == 0 ? 80 : 20);
            if (level == 3)
                await Show(new LevelSelectForm(user), "04-seviye", visit);
        }
        Play(user, 4, solved: 2);
        Game.SolveStage(Start(user, 3));
        await Show(new MainMenuForm(user), "03-menu", visit);
        await Show(new StatisticsForm(user), "07-istatistik", visit);
        await Show(new ProfileForm(user), "08-profil", visit);
        await Show(new SettingsForm(SettingsSection.Theme), "09-ayarlar", visit);
        await Show(new HelpForm(HelpTopic.HowToPlay), "10-nasil-oynanir", visit);
        await Show(new HelpForm(HelpTopic.About), "10-hakkinda", visit);

        // Mesaj kutusu yalnızca ShowDialog ile açılır
        new MainMenuForm(user).Show();
        MainMenuForm menu = await WaitForm<MainMenuForm>();
        Click(menu, "btnExit");
        MessageForm message = await WaitForm<MessageForm>();
        await visit(message, "11-mesaj");
        Click(message, "btnCancel");
        await WaitUntil(() => !Application.OpenForms.OfType<MessageForm>().Any(), "Mesaj kapanmadı");
        menu.Hide();
        menu.Dispose();
    }
}
