using LostInTime.Controls;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Scenes;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>
/// FORM 5 - Oyun ekranı. Sahneyi (GameScene) gösterir, puanı ve pili GameService'e hesaplatır.
/// Bulmacayı sahne yönetir; bu form yalnızca olan bitene (çözüldü, hata yapıldı, pil bitti) karşılık verir.
/// </summary>
public partial class GameForm : BaseForm
{
    private const int WarningSeconds = 30;

    private readonly GameSession _session;
    private readonly GameService _gameService = new();
    private readonly AppSettings _settings = FileService.LoadSettings();
    private readonly GameScene _scene;
    private Task _loading = Task.CompletedTask;
    private bool _isWarningPlayed;
    private bool _isBatteryEmpty;
    private bool _isGameRecorded;

    /// <summary>Yeni oyun: LevelSelectForm'dan gelen kullanıcı ve seçilen bölüm ile başlar.</summary>
    public GameForm(User user, Level level) : this(new GameService().StartGame(user, level)) { }

    /// <summary>Yarım kalan oyuna devam.</summary>
    public GameForm(GameSession session)
    {
        _session = session;
        _scene = GameScene.Create(session);
        _scene.PuzzleSolved += Scene_PuzzleSolved;
        _scene.MistakeMade += Scene_MistakeMade;

        InitializeComponent();
        Text = $"LOST IN TIME - {session.Level.LevelName}";
        lblLevel.Text = $"{session.Level.LevelId}. {session.Level.LevelName}";
        timerRing.Total = session.Level.TimeLimitSeconds;
        btnHint.Text = $"İpucu  (-{ScoreService.HintCostSeconds} sn)";
        btnUndo.Visible = _scene.HasUndo;
        ShowStory();
        UpdateHud();
        UpdateButtons();
    }

    private async void GameForm_Load(object sender, EventArgs e)
    {
        pnlHud.BackColor = ThemeManager.Surface;
        sceneView.Scene = _scene;
        try
        {
            // Görseller arka planda okunur; bu sırada pencere donmaz.
            _loading = Task.Run(_scene.Load);
            await _loading;
            if (IsDisposed)
                return; // yüklenirken pencere kapatıldı
            SoundService.Preload();
            btnStart.Text = _session.IsFinished ? "Sonuçları Gör" : _session.StageIndex > 0 ? "Devam Et" : "Maceraya Başla";
            btnStart.Enabled = true;
            btnStart.Focus();
        }
        catch (Exception ex)
        {
            lblStoryText.Text = "Sahne yüklenemedi: " + ex.Message;
        }
    }

    // ---------------------------------------------------------------- Bölüm hikâyesi

    /// <summary>Pil azalmaya başlamadan önce hikâyeyi gösterir; oyuncu hazır olunca başlatır.</summary>
    private void ShowStory()
    {
        pnlStory.FillOpacity = 255;
        foreach (Control control in pnlStory.Controls)
            control.BackColor = ThemeManager.Card; // saydam olsaydı her yazıda arkadaki sahne yeniden çizilirdi

        lblStoryTitle.Text = _session.Level.LevelName;
        lblStoryText.Text = _session.Level.StoryIntro;
        lblStoryRules.Text = _session.IsFinished
            ? "Bütün bulmacaları çözmüştün. Sonucunu görebilirsin."
            : _session.StageIndex > 0
                ? $"Kaldığın yer: {_session.StageIndex + 1}. bulmaca  ·  Puanın: {_session.Score}"
                : $"{_session.Puzzles.Count} bulmaca  ·  Pil: {TimerRing.FormatTime(_session.RemainingSeconds)}  ·  Hedef: {_session.Level.PartName}";
        btnStart.Text = "Sahne hazırlanıyor...";
        btnStart.Enabled = false;
        AcceptButton = btnStart;
    }

    private async void btnStart_Click(object sender, EventArgs e)
    {
        if (_session.IsFinished)
        {
            FinishGame();
            return;
        }
        pnlStory.Visible = false;
        AcceptButton = null;
        sceneView.Focus();
        await _scene.Begin();
    }

    // ---------------------------------------------------------------- Sahneden gelen olaylar

    private async void Scene_PuzzleSolved(object? sender, EventArgs e)
    {
        StageResult result = _gameService.SolveStage(_session);
        _scene.ShowPoints(result);
        UpdateHud();
        await _scene.Advance(); // yol açılır, Tik sıradaki bulmacaya yürür
        if (_session.IsFinished)
            FinishGame();
        else
            UpdateHud();
    }

    private void Scene_MistakeMade(object? sender, EventArgs e)
    {
        _gameService.AddMistake(_session);
        _scene.ShowMistake(ScoreService.MistakeCostSeconds);
    }

    /// <summary>Sahnenin her karesinde çalışır. Pil yalnızca bulmaca oyuncunun elindeyken azalır.</summary>
    private void sceneView_FrameUpdated(object sender, double seconds)
    {
        if (_scene.IsPlaying && !_isBatteryEmpty)
        {
            _gameService.SpendTime(_session, seconds);
            if (_session.RemainingSeconds <= WarningSeconds && !_isWarningPlayed && _settings.NotificationsEnabled)
            {
                _isWarningPlayed = true;
                SoundService.Play(Sound.Warning);
            }
            if (_session.IsBatteryEmpty)
                RunOutOfBattery();
        }
        timerRing.Remaining = _session.RemainingSeconds;
        UpdateButtons();
    }

    private async void RunOutOfBattery()
    {
        _isBatteryEmpty = true;
        await _scene.ShutDown();
        FinishGame();
    }

    // ---------------------------------------------------------------- Üst çubuk

    private void UpdateHud()
    {
        int index = Math.Min(_session.StageIndex, _session.Puzzles.Count - 1);
        lblStage.Text = $"Bulmaca {index + 1} / {_session.Puzzles.Count}  ·  {_session.Puzzles[index].Title}";
        lblScore.Text = _session.Score.ToString("N0");
        timerRing.Remaining = _session.RemainingSeconds;
    }

    private void UpdateButtons()
    {
        bool isPlaying = _scene.IsPlaying && !_isBatteryEmpty;
        btnHint.Enabled = isPlaying && _gameService.CanUseHint(_session);
        btnRestart.Enabled = isPlaying;
        btnUndo.Enabled = isPlaying && _scene.CanUndo;
    }

    private void btnHint_Click(object sender, EventArgs e)
    {
        sceneView.Focus();
        // Gösterilecek ipucu yoksa (ör. sıra gösterilirken) pil harcanmaz.
        if (_gameService.CanUseHint(_session) && _scene.ShowHint())
        {
            _gameService.UseHint(_session);
            _scene.ShowMistake(ScoreService.HintCostSeconds);
        }
    }

    private void btnRestart_Click(object sender, EventArgs e)
    {
        sceneView.Focus();
        _scene.Restart();
    }

    private void btnUndo_Click(object sender, EventArgs e)
    {
        sceneView.Focus();
        _scene.Undo();
    }

    // ---------------------------------------------------------------- Klavye

    /// <summary>Ok tuşları normalde düğmeler arasında gezdirir; burada önce sahneye sorulur.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!pnlStory.Visible && !sceneView.IsPaused)
        {
            if (keyData == Keys.Escape)
            {
                btnMenu.PerformClick();
                return true;
            }
            if (_scene.IsPlaying && _scene.KeyDown(keyData))
                return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ---------------------------------------------------------------- Bitirme ve çıkış

    private void FinishGame()
    {
        if (_isGameRecorded)
            return;
        try
        {
            GameResult result = _gameService.FinishGame(_session);
            _isGameRecorded = true;
            NavigateTo(new ResultForm(result)); // sonuçlar ResultForm'a aktarılıyor
        }
        catch (Exception ex)
        {
            MessageForm.ShowInfo(this, "Sonuç kaydedilemedi", ex.Message);
            NavigateTo(new MainMenuForm(_session.User)); // kayıt dosyası durur, oyuncu yeniden deneyebilir
        }
    }

    private void btnMenu_Click(object sender, EventArgs e)
    {
        sceneView.IsPaused = true; // soru sorulurken pil azalmasın
        if (_session.IsBatteryEmpty)
        {
            FinishGame(); // pil bittiyse kaydedilecek oyun kalmadı; animasyon beklenmeden sonuca geçilir
            return;
        }
        bool leave = MessageForm.Ask(this, "Ana menüye dön",
            "Oyun kaydedilecek. Daha sonra bu bulmacadan devam edebilirsin.", "Kaydet ve Çık", "Oyuna Dön");
        if (leave)
        {
            NavigateTo(new MainMenuForm(_session.User));
            return;
        }
        sceneView.IsPaused = false;
        sceneView.Focus();
    }

    /// <summary>Menüye dönülse de pencere kapatılsa da yarım kalan oyun kaydedilir.</summary>
    private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        sceneView.IsPaused = true;
        if (_isGameRecorded)
            return;
        if (!_session.IsBatteryEmpty)
        {
            _gameService.SaveSession(_session);
            return;
        }
        try
        {
            _gameService.FinishGame(_session); // pil bittikten sonra kapatmak oyunu kurtarmaz
            _isGameRecorded = true;
        }
        catch (Exception)
        {
            // Pencere kapanıyor; kayıt dosyası olduğu gibi kalır.
        }
    }

    private async void GameForm_Disposed(object? sender, EventArgs e)
    {
        sceneView.Scene = null;
        try
        {
            await _loading; // görseller hâlâ okunuyorsa bitmesini bekle, sonra belleği bırak
        }
        catch (Exception)
        {
            // Yükleme hatası zaten ekranda gösterildi.
        }
        _scene.Dispose();
    }
}
