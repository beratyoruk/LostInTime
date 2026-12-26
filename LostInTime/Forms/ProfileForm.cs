using LostInTime.Controls;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>
/// FORM 8 - Profil. Bütün veriler giriş yapan kullanıcının UserId değeriyle çekilir;
/// başka bir oyuncunun bilgisi bu ekrana hiçbir zaman gelmez.
/// </summary>
public partial class ProfileForm : BaseForm
{
    private readonly User _user;

    public ProfileForm(User user)
    {
        _user = user;
        InitializeComponent();
        lblUsername.Text = user.Username;
        lblEmail.Text = user.Email;
        lblJoined.Text = $"Kayıt tarihi: {user.CreatedAt:dd.MM.yyyy}";
    }

    private void ProfileForm_Load(object sender, EventArgs e)
    {
        try
        {
            PlayerStatistics statistics = new StatisticsService().GetStatistics(_user.UserId);
            cardTotalScore.Value = statistics.TotalScore.ToString("N0");
            cardBestScore.Value = statistics.BestScore.ToString("N0");
            cardLevels.Value = $"{statistics.CompletedLevels} / {statistics.LevelCount}";
            picAvatar.Image = ImageHelper.Get(statistics.CompletedLevels > 0 ? "Characters/Happy.png" : "Characters/Idle.png");

            LoadAchievements();
            LoadHistory();
        }
        catch (Exception ex)
        {
            ShowHistoryMessage("Profil bilgileri yüklenemedi: " + ex.Message);
        }
    }

    private void LoadAchievements()
    {
        List<Achievement> achievements = new AchievementService().GetAchievements(_user.UserId);
        lblAchievements.Text = $"Başarımlar ({achievements.Count(a => a.IsEarned)} / {achievements.Count})";
        for (int i = 0; i < achievements.Count; i++)
        {
            var card = new AchievementCard(achievements[i]) { Dock = DockStyle.Fill, Margin = new Padding(4) };
            tblAchievements.Controls.Add(card, i % tblAchievements.ColumnCount, i / tblAchievements.ColumnCount);
        }
    }

    private void LoadHistory()
    {
        List<Score> history = new ScoreService().GetHistory(_user.UserId);
        if (history.Count == 0)
        {
            ShowHistoryMessage("Henüz oyun oynamadın. İlk oyunun burada listelenecek.");
            return;
        }
        foreach (Score score in history)
        {
            gridHistory.Rows.Add(
                score.PlayedAt.ToString("dd.MM.yyyy HH:mm"),
                score.LevelName,
                score.Points.ToString("N0"),
                score.SolvedCount,
                score.HintCount,
                score.IsCompleted ? "Tamamlandı" : "Başarısız");
        }
        gridHistory.ClearSelection();
    }

    private void ShowHistoryMessage(string message)
    {
        gridHistory.Visible = false;
        lblHistoryEmpty.Text = message;
        lblHistoryEmpty.Visible = true;
    }

    private void btnBack_Click(object sender, EventArgs e) => NavigateTo(new MainMenuForm(_user));

    private void btnStatistics_Click(object sender, EventArgs e) => NavigateTo(new StatisticsForm(_user));
}
