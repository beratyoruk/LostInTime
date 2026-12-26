using LostInTime.Controls;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>FORM 4 - Seviye seçme. Seçilen Level nesnesini, kullanıcıyla birlikte GameForm'a gönderir.</summary>
public partial class LevelSelectForm : BaseForm
{
    private readonly User _user;
    private readonly LevelService _levelService = new();

    public LevelSelectForm(User user)
    {
        _user = user;
        InitializeComponent();
    }

    private void LevelSelectForm_Load(object sender, EventArgs e)
    {
        try
        {
            // Kilitler veritabanındaki kullanıcı ilerlemesine göre belirlenir.
            List<Level> levels = _levelService.GetLevels();
            Dictionary<int, UserProgress> progress = _levelService.GetProgress(_user.UserId);
            LevelCard[] cards = { cardLevel1, cardLevel2, cardLevel3, cardLevel4, cardLevel5 };

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Visible = i < levels.Count;
                if (i < levels.Count)
                    cards[i].Bind(levels[i], progress.GetValueOrDefault(levels[i].LevelId));
            }

            int completed = progress.Values.Count(p => p.IsCompleted);
            lblSubtitle.Text = $"{_user.Username}, {completed} / {levels.Count} bölüm tamamlandı. " +
                               "Bir bölümü geçmek için Tik'in pili bitmeden üç bulmacayı da çöz.";
        }
        catch (Exception ex)
        {
            lblSubtitle.Text = "Bölümler yüklenemedi: " + ex.Message;
        }
    }

    private void LevelCard_PlayClicked(object sender, Level level)
    {
        if (IsNavigating)
            return; // çift tıklamanın ikincisi: oyun zaten açılıyor
        try
        {
            SaveGame? save = FileService.LoadSave(_user);
            if (save is not null && save.LevelId == level.LevelId)
            {
                bool? restart = MessageForm.Choose(this, "Yarım kalan oyun",
                    "Bu bölümde yarım kalan bir oyunun var. Kaldığın yerden devam edebilir veya baştan başlayabilirsin.",
                    "Baştan Başla", "Devam Et");
                if (restart is null)
                    return; // soru cevaplanmadan kapatıldı
                GameSession? session = restart.Value ? null : new GameService().ResumeGame(_user);
                if (session is not null)
                {
                    NavigateTo(new GameForm(session));
                    return;
                }
            }
            else if (save is not null)
            {
                bool confirmed = MessageForm.Ask(this, "Yeni oyun",
                    "Başka bir bölümde yarım kalan oyunun var. Yeni oyuna başlarsan o kayıt silinir.",
                    "Yeni Oyun", "Vazgeç");
                if (!confirmed)
                    return;
            }

            NavigateTo(new GameForm(_user, level));
        }
        catch (Exception ex)
        {
            MessageForm.ShowInfo(this, "Bölüm açılamadı", ex.Message);
        }
    }

    private void btnBack_Click(object sender, EventArgs e) => NavigateTo(new MainMenuForm(_user));
}
