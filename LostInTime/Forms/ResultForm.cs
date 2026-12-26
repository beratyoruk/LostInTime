using LostInTime.Controls;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>FORM 6 - Bölüm sonucu. Kullanıcı, bölüm, puan ve çözülen bulmaca sayısını GameResult ile alır.</summary>
public partial class ResultForm : BaseForm
{
    private readonly GameResult _result;

    public ResultForm(GameResult result)
    {
        _result = result;
        InitializeComponent();
        BackgroundPath = result.Level.BackgroundPath;
        ShowResult();
    }

    private void ShowResult()
    {
        bool isStoryFinished = _result.IsPassed && _result.NextLevel is null;

        lblTitle.Text = isStoryFinished ? "Hikâye Tamamlandı!"
            : _result.IsPassed ? "Bölüm Tamamlandı!" : "Bölüm Başarısız";
        lblTitle.Tag = _result.IsPassed ? "success" : "error";
        lblLevel.Text = $"{_result.User.Username}  ·  {_result.Level.LevelName}";
        lblScore.Text = _result.TotalScore.ToString("N0");

        cardSolved.Value = $"{_result.SolvedCount} / {_result.PuzzleCount}";
        cardHints.Value = _result.HintCount.ToString();
        cardTime.Value = TimerRing.FormatTime(_result.DurationSeconds);
        cardBonus.Value = $"+{_result.BonusScore}";

        lblStory.Text = _result.IsPassed
            ? _result.Level.StoryOutro
            : $"Tik'in pili bitti ve {_result.Level.PartName} bulunamadı. " +
              "Yanlış hamleler ve ipuçları pil harcar; bu kez daha dikkatli dene!";

        // Yeni başarımlar yalnızca bildirimler açıksa gösterilir (Ayarlar > Bildirimler).
        bool showAchievements = _result.NewAchievements.Count > 0 && FileService.LoadSettings().NotificationsEnabled;
        lblAchievements.Text = showAchievements
            ? "Yeni başarım: " + string.Join(", ", _result.NewAchievements.Select(a => a.Title))
            : "";

        picRobot.Image = ImageHelper.Get(_result.IsPassed ? "Characters/Happy.png" : "Characters/Sad.png");
        btnNextLevel.Enabled = _result.NextLevel is not null; // yalnızca başarı koşulu sağlandıysa
        AcceptButton = btnNextLevel.Enabled ? btnNextLevel : btnRetry;
    }

    private void ResultForm_Shown(object sender, EventArgs e)
    {
        if (_result.IsPassed)
            SoundService.Play(Sound.Success);
        else
            SoundService.Play(Sound.Fail);
    }

    private void btnRetry_Click(object sender, EventArgs e) => StartLevel(_result.Level);

    private void btnNextLevel_Click(object sender, EventArgs e)
    {
        if (_result.NextLevel is not null)
            StartLevel(_result.NextLevel);
    }

    private void StartLevel(Level level)
    {
        try
        {
            NavigateTo(new GameForm(_result.User, level));
        }
        catch (Exception ex)
        {
            MessageForm.ShowInfo(this, "Bölüm açılamadı", ex.Message);
        }
    }

    private void btnMenu_Click(object sender, EventArgs e) => NavigateTo(new MainMenuForm(_result.User));
}
