using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>FORM 3 - Ana menü. LoginForm'dan gelen User nesnesini alır ve diğer formlara aktarır.</summary>
public partial class MainMenuForm : BaseForm
{
    private readonly User _user;
    private readonly GameService _gameService = new();
    private readonly StatisticsService _statisticsService = new();

    public MainMenuForm(User user)
    {
        _user = user;
        InitializeComponent();
        picLogo.Image = ImageHelper.Get("Icons/Logo.png");
        picRobot.Image = ImageHelper.Get("Characters/Idle.png");
    }

    private void MainMenuForm_Load(object sender, EventArgs e)
    {
        lblWelcome.Text = $"Hoş geldin, {_user.Username}!";
        try
        {
            PlayerStatistics statistics = _statisticsService.GetStatistics(_user.UserId);
            cardTotalScore.Value = statistics.TotalScore.ToString("N0");
            cardBestScore.Value = statistics.BestScore.ToString("N0");
            cardProgress.Value = $"%{statistics.ProgressPercent}";
            progressBar.Value = statistics.ProgressPercent;

            GameSession? savedGame = _gameService.ResumeGame(_user);
            btnResume.Enabled = savedGame is not null;
            menuResume.Enabled = savedGame is not null;
            lblStory.Text = CreateStoryText(statistics, savedGame);
        }
        catch (Exception ex)
        {
            lblStory.Text = "Bilgiler yüklenemedi: " + ex.Message;
        }
    }

    private static string CreateStoryText(PlayerStatistics statistics, GameSession? savedGame)
    {
        if (savedGame is not null && !savedGame.IsFinished)
            return $"Yarım kalan oyunun: {savedGame.Level.LevelName}, {savedGame.StageIndex + 1}. bulmaca.";
        if (statistics.LevelCount > 0 && statistics.CompletedLevels == statistics.LevelCount)
            return "Zaman makinesi çalışıyor! İstersen rekorlarını geliştir.";
        return $"Zaman makinesinin {statistics.LevelCount} parçasından {statistics.CompletedLevels} tanesi bulundu.";
    }

    // ---------------------------------------------------------------- Oyun

    private void btnPlay_Click(object sender, EventArgs e) => NavigateTo(new LevelSelectForm(_user));

    private void btnResume_Click(object sender, EventArgs e)
    {
        try
        {
            GameSession? session = _gameService.ResumeGame(_user);
            if (session is null)
                MessageForm.ShowInfo(this, "Kayıt yok", "Yarım kalan bir oyunun bulunmuyor.");
            else
                NavigateTo(new GameForm(session));
        }
        catch (Exception ex)
        {
            MessageForm.ShowInfo(this, "Oyun açılamadı", ex.Message);
        }
    }

    private void menuLogout_Click(object sender, EventArgs e) => NavigateTo(new LoginForm());

    private void btnExit_Click(object sender, EventArgs e)
    {
        if (MessageForm.Ask(this, "Çıkış", "Oyundan çıkmak istediğine emin misin?", "Çık", "Vazgeç"))
            Close();
    }

    // ---------------------------------------------------------------- Profil

    private void btnProfile_Click(object sender, EventArgs e) => NavigateTo(new ProfileForm(_user));

    private void btnStatistics_Click(object sender, EventArgs e) => NavigateTo(new StatisticsForm(_user));

    // ---------------------------------------------------------------- Ayarlar

    private void btnSettings_Click(object sender, EventArgs e) => OpenSettings(SettingsSection.Sound);

    private void menuTheme_Click(object sender, EventArgs e) => OpenSettings(SettingsSection.Theme);

    private void OpenSettings(SettingsSection section)
    {
        using var form = new SettingsForm(section);
        form.ShowDialog(this);
        ApplyTheme(); // tema değişmiş olabilir
    }

    // ---------------------------------------------------------------- Yardım

    private void btnHelp_Click(object sender, EventArgs e) => OpenHelp(HelpTopic.HowToPlay);

    private void menuAbout_Click(object sender, EventArgs e) => OpenHelp(HelpTopic.About);

    private void OpenHelp(HelpTopic topic)
    {
        using var form = new HelpForm(topic);
        form.ShowDialog(this);
    }
}
