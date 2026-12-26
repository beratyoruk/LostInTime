using LostInTime.Controls;

namespace LostInTime.Forms;

partial class ResultForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        picRobot = new FloatingPictureBox();
        pnlCard = new GlassPanel();
        lblTitle = new Label();
        lblLevel = new Label();
        lblScoreTitle = new Label();
        lblScore = new Label();
        cardSolved = new StatCard();
        cardHints = new StatCard();
        cardTime = new StatCard();
        cardBonus = new StatCard();
        lblStory = new Label();
        lblAchievements = new Label();
        btnRetry = new NeonButton();
        btnNextLevel = new NeonButton();
        btnMenu = new NeonButton();
        ((System.ComponentModel.ISupportInitialize)picRobot).BeginInit();
        pnlCard.SuspendLayout();
        SuspendLayout();
        // 
        // picRobot
        // 
        picRobot.Anchor = AnchorStyles.None;
        picRobot.FloatDistance = 16;
        picRobot.Location = new Point(24, 120);
        picRobot.Name = "picRobot";
        picRobot.Size = new Size(380, 410);
        picRobot.TabStop = false;
        // 
        // pnlCard
        // 
        pnlCard.Anchor = AnchorStyles.None;
        pnlCard.Controls.Add(lblTitle);
        pnlCard.Controls.Add(lblLevel);
        pnlCard.Controls.Add(lblScoreTitle);
        pnlCard.Controls.Add(lblScore);
        pnlCard.Controls.Add(cardSolved);
        pnlCard.Controls.Add(cardHints);
        pnlCard.Controls.Add(cardTime);
        pnlCard.Controls.Add(cardBonus);
        pnlCard.Controls.Add(lblStory);
        pnlCard.Controls.Add(lblAchievements);
        pnlCard.Controls.Add(btnRetry);
        pnlCard.Controls.Add(btnNextLevel);
        pnlCard.Controls.Add(btnMenu);
        pnlCard.FillOpacity = 238;
        pnlCard.Location = new Point(416, 44);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(724, 552);
        pnlCard.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 25F);
        lblTitle.Location = new Point(34, 26);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(470, 52);
        lblTitle.Text = "Bölüm Tamamlandı!";
        // 
        // lblLevel
        // 
        lblLevel.AutoEllipsis = true;
        lblLevel.BackColor = Color.Transparent;
        lblLevel.Font = new Font("Segoe UI", 11F);
        lblLevel.Location = new Point(38, 80);
        lblLevel.Name = "lblLevel";
        lblLevel.Size = new Size(460, 28);
        lblLevel.Tag = "muted";
        lblLevel.Text = "Oyuncu";
        lblLevel.UseMnemonic = false;
        // 
        // lblScoreTitle
        // 
        lblScoreTitle.BackColor = Color.Transparent;
        lblScoreTitle.Location = new Point(510, 22);
        lblScoreTitle.Name = "lblScoreTitle";
        lblScoreTitle.Size = new Size(176, 26);
        lblScoreTitle.Tag = "muted";
        lblScoreTitle.Text = "Toplam puan";
        lblScoreTitle.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblScore
        // 
        lblScore.BackColor = Color.Transparent;
        lblScore.Font = new Font("Segoe UI Semibold", 32F);
        lblScore.Location = new Point(500, 46);
        lblScore.Name = "lblScore";
        lblScore.Size = new Size(192, 64);
        lblScore.Tag = "accent";
        lblScore.Text = "0";
        lblScore.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cardSolved
        // 
        cardSolved.Glyph = "\uE73E";
        cardSolved.Location = new Point(36, 128);
        cardSolved.Name = "cardSolved";
        cardSolved.Size = new Size(154, 92);
        cardSolved.Title = "Bulmaca";
        // 
        // cardHints
        // 
        cardHints.Glyph = "\uE82F";
        cardHints.Location = new Point(202, 128);
        cardHints.Name = "cardHints";
        cardHints.Size = new Size(154, 92);
        cardHints.Title = "İpucu";
        // 
        // cardTime
        // 
        cardTime.Glyph = "\uE823";
        cardTime.Location = new Point(368, 128);
        cardTime.Name = "cardTime";
        cardTime.Size = new Size(154, 92);
        cardTime.Title = "Süre";
        // 
        // cardBonus
        // 
        cardBonus.Glyph = "\uE945";
        cardBonus.Location = new Point(534, 128);
        cardBonus.Name = "cardBonus";
        cardBonus.Size = new Size(154, 92);
        cardBonus.Title = "Bonus";
        // 
        // lblStory
        // 
        lblStory.BackColor = Color.Transparent;
        lblStory.Font = new Font("Segoe UI", 12.5F);
        lblStory.Location = new Point(38, 240);
        lblStory.Name = "lblStory";
        lblStory.Size = new Size(650, 92);
        lblStory.Text = "Hikâye";
        lblStory.UseMnemonic = false;
        // 
        // lblAchievements
        // 
        lblAchievements.BackColor = Color.Transparent;
        lblAchievements.Font = new Font("Segoe UI Semibold", 11F);
        lblAchievements.Location = new Point(38, 336);
        lblAchievements.Name = "lblAchievements";
        lblAchievements.Size = new Size(650, 50);
        lblAchievements.Tag = "accent";
        lblAchievements.Text = "";
        // 
        // btnRetry
        // 
        btnRetry.ButtonStyle = NeonButtonStyle.Secondary;
        btnRetry.Glyph = "\uE72C";
        btnRetry.Location = new Point(34, 466);
        btnRetry.Name = "btnRetry";
        btnRetry.Size = new Size(326, 60);
        btnRetry.TabIndex = 1;
        btnRetry.Text = "Tekrar Oyna";
        btnRetry.Click += btnRetry_Click;
        // 
        // btnNextLevel
        // 
        btnNextLevel.Font = new Font("Segoe UI Semibold", 13F);
        btnNextLevel.Glyph = "\uE72A";
        btnNextLevel.Location = new Point(34, 394);
        btnNextLevel.Name = "btnNextLevel";
        btnNextLevel.Size = new Size(656, 66);
        btnNextLevel.TabIndex = 0;
        btnNextLevel.Text = "Sonraki Seviye";
        btnNextLevel.Click += btnNextLevel_Click;
        // 
        // btnMenu
        // 
        btnMenu.ButtonStyle = NeonButtonStyle.Secondary;
        btnMenu.Glyph = "\uE80F";
        btnMenu.Location = new Point(364, 466);
        btnMenu.Name = "btnMenu";
        btnMenu.Size = new Size(326, 60);
        btnMenu.TabIndex = 2;
        btnMenu.Text = "Ana Menü";
        btnMenu.Click += btnMenu_Click;
        // 
        // ResultForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 90;
        ClientSize = new Size(1180, 640);
        Controls.Add(pnlCard);
        Controls.Add(picRobot);
        MinimumSize = new Size(1196, 679);
        Name = "ResultForm";
        Text = "LOST IN TIME - Sonuç";
        Shown += ResultForm_Shown;
        ((System.ComponentModel.ISupportInitialize)picRobot).EndInit();
        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private FloatingPictureBox picRobot;
    private GlassPanel pnlCard;
    private Label lblTitle;
    private Label lblLevel;
    private Label lblScoreTitle;
    private Label lblScore;
    private StatCard cardSolved;
    private StatCard cardHints;
    private StatCard cardTime;
    private StatCard cardBonus;
    private Label lblStory;
    private Label lblAchievements;
    private NeonButton btnRetry;
    private NeonButton btnNextLevel;
    private NeonButton btnMenu;
}
