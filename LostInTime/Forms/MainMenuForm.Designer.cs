using LostInTime.Controls;

namespace LostInTime.Forms;

partial class MainMenuForm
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
        menuStrip = new MenuStrip();
        menuGame = new ToolStripMenuItem();
        menuNewGame = new ToolStripMenuItem();
        menuResume = new ToolStripMenuItem();
        menuGameSeparator = new ToolStripSeparator();
        menuLogout = new ToolStripMenuItem();
        menuExit = new ToolStripMenuItem();
        menuProfileRoot = new ToolStripMenuItem();
        menuProfile = new ToolStripMenuItem();
        menuStatistics = new ToolStripMenuItem();
        menuSettingsRoot = new ToolStripMenuItem();
        menuSound = new ToolStripMenuItem();
        menuTheme = new ToolStripMenuItem();
        menuHelpRoot = new ToolStripMenuItem();
        menuHowToPlay = new ToolStripMenuItem();
        menuAbout = new ToolStripMenuItem();
        picLogo = new PictureBox();
        btnPlay = new NeonButton();
        btnResume = new NeonButton();
        btnProfile = new NeonButton();
        btnStatistics = new NeonButton();
        btnSettings = new NeonButton();
        btnHelp = new NeonButton();
        btnExit = new NeonButton();
        pnlWelcome = new GlassPanel();
        lblWelcome = new Label();
        lblStory = new Label();
        progressBar = new NeonProgressBar();
        picRobot = new FloatingPictureBox();
        cardTotalScore = new StatCard();
        cardBestScore = new StatCard();
        cardProgress = new StatCard();
        menuStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picRobot).BeginInit();
        pnlWelcome.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Font = new Font("Segoe UI", 10F);
        menuStrip.Items.AddRange(new ToolStripItem[] { menuGame, menuProfileRoot, menuSettingsRoot, menuHelpRoot });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Padding = new Padding(12, 4, 0, 4);
        menuStrip.Size = new Size(1180, 31);
        menuStrip.TabIndex = 20;
        // 
        // menuGame
        // 
        menuGame.DropDownItems.AddRange(new ToolStripItem[] { menuNewGame, menuResume, menuGameSeparator, menuLogout, menuExit });
        menuGame.Name = "menuGame";
        menuGame.Text = "&Oyun";
        // 
        // menuNewGame
        // 
        menuNewGame.Name = "menuNewGame";
        menuNewGame.ShortcutKeys = Keys.Control | Keys.N;
        menuNewGame.Text = "Yeni Oyun";
        menuNewGame.Click += btnPlay_Click;
        // 
        // menuResume
        // 
        menuResume.Name = "menuResume";
        menuResume.ShortcutKeys = Keys.Control | Keys.D;
        menuResume.Text = "Kaldığım Yerden Devam Et";
        menuResume.Click += btnResume_Click;
        // 
        // menuGameSeparator
        // 
        menuGameSeparator.Name = "menuGameSeparator";
        // 
        // menuLogout
        // 
        menuLogout.Name = "menuLogout";
        menuLogout.Text = "Oturumu Kapat";
        menuLogout.Click += menuLogout_Click;
        // 
        // menuExit
        // 
        menuExit.Name = "menuExit";
        menuExit.Text = "Çıkış";
        menuExit.Click += btnExit_Click;
        // 
        // menuProfileRoot
        // 
        menuProfileRoot.DropDownItems.AddRange(new ToolStripItem[] { menuProfile, menuStatistics });
        menuProfileRoot.Name = "menuProfileRoot";
        menuProfileRoot.Text = "&Profil";
        // 
        // menuProfile
        // 
        menuProfile.Name = "menuProfile";
        menuProfile.Text = "Profilim";
        menuProfile.Click += btnProfile_Click;
        // 
        // menuStatistics
        // 
        menuStatistics.Name = "menuStatistics";
        menuStatistics.Text = "İstatistikler";
        menuStatistics.Click += btnStatistics_Click;
        // 
        // menuSettingsRoot
        // 
        menuSettingsRoot.DropDownItems.AddRange(new ToolStripItem[] { menuSound, menuTheme });
        menuSettingsRoot.Name = "menuSettingsRoot";
        menuSettingsRoot.Text = "&Ayarlar";
        // 
        // menuSound
        // 
        menuSound.Name = "menuSound";
        menuSound.Text = "Ses Ayarları";
        menuSound.Click += btnSettings_Click;
        // 
        // menuTheme
        // 
        menuTheme.Name = "menuTheme";
        menuTheme.Text = "Tema Ayarları";
        menuTheme.Click += menuTheme_Click;
        // 
        // menuHelpRoot
        // 
        menuHelpRoot.DropDownItems.AddRange(new ToolStripItem[] { menuHowToPlay, menuAbout });
        menuHelpRoot.Name = "menuHelpRoot";
        menuHelpRoot.Text = "&Yardım";
        // 
        // menuHowToPlay
        // 
        menuHowToPlay.Name = "menuHowToPlay";
        menuHowToPlay.ShortcutKeys = Keys.F1;
        menuHowToPlay.Text = "Nasıl Oynanır";
        menuHowToPlay.Click += btnHelp_Click;
        // 
        // menuAbout
        // 
        menuAbout.Name = "menuAbout";
        menuAbout.Text = "Hakkında";
        menuAbout.Click += menuAbout_Click;
        // 
        // picLogo
        // 
        picLogo.Anchor = AnchorStyles.None;
        picLogo.BackColor = Color.Transparent;
        picLogo.Location = new Point(46, 44);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(480, 140);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabStop = false;
        // 
        // btnPlay
        // 
        btnPlay.Anchor = AnchorStyles.None;
        btnPlay.Font = new Font("Segoe UI Semibold", 14F);
        btnPlay.Glyph = "\uE768";
        btnPlay.Location = new Point(46, 196);
        btnPlay.Name = "btnPlay";
        btnPlay.Size = new Size(480, 66);
        btnPlay.TabIndex = 0;
        btnPlay.Text = "Oyuna Başla";
        btnPlay.Click += btnPlay_Click;
        // 
        // btnResume
        // 
        btnResume.Anchor = AnchorStyles.None;
        btnResume.ButtonStyle = NeonButtonStyle.Secondary;
        btnResume.Glyph = "\uE72C";
        btnResume.Location = new Point(46, 266);
        btnResume.Name = "btnResume";
        btnResume.Size = new Size(480, 56);
        btnResume.TabIndex = 1;
        btnResume.Text = "Kaldığım Yerden Devam Et";
        btnResume.Click += btnResume_Click;
        // 
        // btnProfile
        // 
        btnProfile.Anchor = AnchorStyles.None;
        btnProfile.ButtonStyle = NeonButtonStyle.Secondary;
        btnProfile.Glyph = "\uE77B";
        btnProfile.Location = new Point(46, 326);
        btnProfile.Name = "btnProfile";
        btnProfile.Size = new Size(238, 54);
        btnProfile.TabIndex = 2;
        btnProfile.Text = "Profilim";
        btnProfile.Click += btnProfile_Click;
        // 
        // btnStatistics
        // 
        btnStatistics.Anchor = AnchorStyles.None;
        btnStatistics.ButtonStyle = NeonButtonStyle.Secondary;
        btnStatistics.Glyph = "\uE9D2";
        btnStatistics.Location = new Point(288, 326);
        btnStatistics.Name = "btnStatistics";
        btnStatistics.Size = new Size(238, 54);
        btnStatistics.TabIndex = 3;
        btnStatistics.Text = "İstatistikler";
        btnStatistics.Click += btnStatistics_Click;
        // 
        // btnSettings
        // 
        btnSettings.Anchor = AnchorStyles.None;
        btnSettings.ButtonStyle = NeonButtonStyle.Secondary;
        btnSettings.Glyph = "\uE713";
        btnSettings.Location = new Point(46, 384);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(238, 54);
        btnSettings.TabIndex = 4;
        btnSettings.Text = "Ayarlar";
        btnSettings.Click += btnSettings_Click;
        // 
        // btnHelp
        // 
        btnHelp.Anchor = AnchorStyles.None;
        btnHelp.ButtonStyle = NeonButtonStyle.Secondary;
        btnHelp.Glyph = "\uE897";
        btnHelp.Location = new Point(288, 384);
        btnHelp.Name = "btnHelp";
        btnHelp.Size = new Size(238, 54);
        btnHelp.TabIndex = 5;
        btnHelp.Text = "Nasıl Oynanır";
        btnHelp.Click += btnHelp_Click;
        // 
        // btnExit
        // 
        btnExit.Anchor = AnchorStyles.None;
        btnExit.ButtonStyle = NeonButtonStyle.Danger;
        btnExit.Glyph = "\uE7E8";
        btnExit.Location = new Point(46, 442);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(480, 54);
        btnExit.TabIndex = 6;
        btnExit.Text = "Çıkış";
        btnExit.Click += btnExit_Click;
        // 
        // pnlWelcome
        // 
        pnlWelcome.Anchor = AnchorStyles.None;
        pnlWelcome.Controls.Add(lblWelcome);
        pnlWelcome.Controls.Add(lblStory);
        pnlWelcome.Controls.Add(progressBar);
        pnlWelcome.Location = new Point(600, 52);
        pnlWelcome.Name = "pnlWelcome";
        pnlWelcome.Size = new Size(530, 124);
        // 
        // lblWelcome
        // 
        lblWelcome.AutoEllipsis = true;
        lblWelcome.BackColor = Color.Transparent;
        lblWelcome.Font = new Font("Segoe UI Semibold", 17F);
        lblWelcome.Location = new Point(22, 14);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(486, 38);
        lblWelcome.Text = "Hoş geldin!";
        lblWelcome.UseMnemonic = false;
        // 
        // lblStory
        // 
        lblStory.AutoEllipsis = true;
        lblStory.BackColor = Color.Transparent;
        lblStory.Font = new Font("Segoe UI", 10.5F);
        lblStory.Location = new Point(24, 54);
        lblStory.Name = "lblStory";
        lblStory.Size = new Size(484, 28);
        lblStory.Tag = "muted";
        lblStory.Text = "";
        // 
        // progressBar
        // 
        progressBar.Location = new Point(26, 92);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(478, 12);
        // 
        // picRobot
        // 
        picRobot.Anchor = AnchorStyles.None;
        picRobot.FloatDistance = 14;
        picRobot.Location = new Point(690, 180);
        picRobot.Name = "picRobot";
        picRobot.Size = new Size(350, 326);
        picRobot.TabStop = false;
        // 
        // cardTotalScore
        // 
        cardTotalScore.Anchor = AnchorStyles.None;
        cardTotalScore.Glyph = "\uE735";
        cardTotalScore.Location = new Point(50, 520);
        cardTotalScore.Name = "cardTotalScore";
        cardTotalScore.Size = new Size(348, 92);
        cardTotalScore.Title = "Toplam Puan";
        // 
        // cardBestScore
        // 
        cardBestScore.Anchor = AnchorStyles.None;
        cardBestScore.Glyph = "\uE945";
        cardBestScore.Location = new Point(416, 520);
        cardBestScore.Name = "cardBestScore";
        cardBestScore.Size = new Size(348, 92);
        cardBestScore.Title = "En Yüksek Puan";
        // 
        // cardProgress
        // 
        cardProgress.Anchor = AnchorStyles.None;
        cardProgress.Glyph = "\uE7C1";
        cardProgress.Location = new Point(782, 520);
        cardProgress.Name = "cardProgress";
        cardProgress.Size = new Size(348, 92);
        cardProgress.Title = "Hikâye İlerlemesi";
        // 
        // MainMenuForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 80;
        ClientSize = new Size(1180, 640);
        Controls.Add(cardProgress);
        Controls.Add(cardBestScore);
        Controls.Add(cardTotalScore);
        Controls.Add(picRobot);
        Controls.Add(pnlWelcome);
        Controls.Add(btnExit);
        Controls.Add(btnHelp);
        Controls.Add(btnSettings);
        Controls.Add(btnStatistics);
        Controls.Add(btnProfile);
        Controls.Add(btnResume);
        Controls.Add(btnPlay);
        Controls.Add(picLogo);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(1196, 679);
        Name = "MainMenuForm";
        Text = "LOST IN TIME - Ana Menü";
        Load += MainMenuForm_Load;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ((System.ComponentModel.ISupportInitialize)picRobot).EndInit();
        pnlWelcome.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem menuGame;
    private ToolStripMenuItem menuNewGame;
    private ToolStripMenuItem menuResume;
    private ToolStripSeparator menuGameSeparator;
    private ToolStripMenuItem menuLogout;
    private ToolStripMenuItem menuExit;
    private ToolStripMenuItem menuProfileRoot;
    private ToolStripMenuItem menuProfile;
    private ToolStripMenuItem menuStatistics;
    private ToolStripMenuItem menuSettingsRoot;
    private ToolStripMenuItem menuSound;
    private ToolStripMenuItem menuTheme;
    private ToolStripMenuItem menuHelpRoot;
    private ToolStripMenuItem menuHowToPlay;
    private ToolStripMenuItem menuAbout;
    private PictureBox picLogo;
    private NeonButton btnPlay;
    private NeonButton btnResume;
    private NeonButton btnProfile;
    private NeonButton btnStatistics;
    private NeonButton btnSettings;
    private NeonButton btnHelp;
    private NeonButton btnExit;
    private GlassPanel pnlWelcome;
    private Label lblWelcome;
    private Label lblStory;
    private NeonProgressBar progressBar;
    private FloatingPictureBox picRobot;
    private StatCard cardTotalScore;
    private StatCard cardBestScore;
    private StatCard cardProgress;
}
