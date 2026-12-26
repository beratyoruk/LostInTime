using LostInTime.Controls;

namespace LostInTime.Forms;

partial class GameForm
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
        pnlHud = new Panel();
        btnMenu = new NeonButton();
        lblLevel = new Label();
        lblStage = new Label();
        btnUndo = new NeonButton();
        btnRestart = new NeonButton();
        btnHint = new NeonButton();
        lblScoreTitle = new Label();
        lblScore = new Label();
        timerRing = new TimerRing();
        sceneView = new SceneView();
        pnlStory = new GlassPanel();
        lblStoryTitle = new Label();
        lblStoryText = new Label();
        lblStoryRules = new Label();
        btnStart = new NeonButton();
        pnlHud.SuspendLayout();
        sceneView.SuspendLayout();
        pnlStory.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHud
        // 
        pnlHud.Controls.Add(btnMenu);
        pnlHud.Controls.Add(lblLevel);
        pnlHud.Controls.Add(lblStage);
        pnlHud.Controls.Add(btnUndo);
        pnlHud.Controls.Add(btnRestart);
        pnlHud.Controls.Add(btnHint);
        pnlHud.Controls.Add(lblScoreTitle);
        pnlHud.Controls.Add(lblScore);
        pnlHud.Controls.Add(timerRing);
        pnlHud.Dock = DockStyle.Top;
        pnlHud.Location = new Point(0, 0);
        pnlHud.Name = "pnlHud";
        pnlHud.Size = new Size(1180, 82);
        pnlHud.TabIndex = 1;
        // 
        // btnMenu
        // 
        btnMenu.ButtonStyle = NeonButtonStyle.Secondary;
        btnMenu.Glyph = "\uE80F";
        btnMenu.Location = new Point(14, 15);
        btnMenu.Name = "btnMenu";
        btnMenu.Size = new Size(122, 52);
        btnMenu.TabIndex = 0;
        btnMenu.Text = "Menü";
        btnMenu.Click += btnMenu_Click;
        // 
        // lblLevel
        // 
        lblLevel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblLevel.AutoEllipsis = true;
        lblLevel.Font = new Font("Segoe UI Semibold", 15F);
        lblLevel.Location = new Point(150, 11);
        lblLevel.Name = "lblLevel";
        lblLevel.Size = new Size(352, 34);
        lblLevel.Text = "Seviye";
        // 
        // lblStage
        // 
        lblStage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblStage.AutoEllipsis = true;
        lblStage.Font = new Font("Segoe UI", 10.5F);
        lblStage.Location = new Point(152, 45);
        lblStage.Name = "lblStage";
        lblStage.Size = new Size(350, 26);
        lblStage.Tag = "muted";
        lblStage.Text = "Bulmaca 1 / 3";
        // 
        // btnUndo
        // 
        btnUndo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnUndo.ButtonStyle = NeonButtonStyle.Secondary;
        btnUndo.Glyph = "\uE7A7";
        btnUndo.Location = new Point(508, 15);
        btnUndo.Name = "btnUndo";
        btnUndo.Size = new Size(126, 52);
        btnUndo.TabIndex = 1;
        btnUndo.Text = "Geri Al";
        btnUndo.Click += btnUndo_Click;
        // 
        // btnRestart
        // 
        btnRestart.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRestart.ButtonStyle = NeonButtonStyle.Secondary;
        btnRestart.Glyph = "\uE72C";
        btnRestart.Location = new Point(638, 15);
        btnRestart.Name = "btnRestart";
        btnRestart.Size = new Size(126, 52);
        btnRestart.TabIndex = 2;
        btnRestart.Text = "Baştan";
        btnRestart.Click += btnRestart_Click;
        // 
        // btnHint
        // 
        btnHint.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnHint.ButtonStyle = NeonButtonStyle.Secondary;
        btnHint.Glyph = "\uE82F";
        btnHint.Location = new Point(768, 15);
        btnHint.Name = "btnHint";
        btnHint.Size = new Size(196, 52);
        btnHint.TabIndex = 3;
        btnHint.Text = "İpucu";
        btnHint.Click += btnHint_Click;
        // 
        // lblScoreTitle
        // 
        lblScoreTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblScoreTitle.Location = new Point(972, 10);
        lblScoreTitle.Name = "lblScoreTitle";
        lblScoreTitle.Size = new Size(110, 22);
        lblScoreTitle.Tag = "muted";
        lblScoreTitle.Text = "Puan";
        lblScoreTitle.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblScore
        // 
        lblScore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblScore.Font = new Font("Segoe UI Semibold", 20F);
        lblScore.Location = new Point(972, 30);
        lblScore.Name = "lblScore";
        lblScore.Size = new Size(110, 42);
        lblScore.Text = "0";
        lblScore.TextAlign = ContentAlignment.MiddleRight;
        // 
        // timerRing
        // 
        timerRing.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        timerRing.Location = new Point(1094, 5);
        timerRing.Name = "timerRing";
        timerRing.Size = new Size(72, 72);
        // 
        // sceneView
        // 
        sceneView.Controls.Add(pnlStory);
        sceneView.Dock = DockStyle.Fill;
        sceneView.Location = new Point(0, 82);
        sceneView.Name = "sceneView";
        sceneView.Size = new Size(1180, 558);
        sceneView.TabIndex = 0;
        sceneView.FrameUpdated += sceneView_FrameUpdated;
        // 
        // pnlStory
        // 
        pnlStory.Anchor = AnchorStyles.Bottom;
        pnlStory.Controls.Add(lblStoryTitle);
        pnlStory.Controls.Add(lblStoryText);
        pnlStory.Controls.Add(lblStoryRules);
        pnlStory.Controls.Add(btnStart);
        pnlStory.Location = new Point(230, 240);
        pnlStory.Name = "pnlStory";
        pnlStory.Size = new Size(720, 292);
        pnlStory.TabIndex = 0;
        // 
        // lblStoryTitle
        // 
        lblStoryTitle.Font = new Font("Segoe UI Semibold", 22F);
        lblStoryTitle.Location = new Point(30, 20);
        lblStoryTitle.Name = "lblStoryTitle";
        lblStoryTitle.Size = new Size(660, 46);
        lblStoryTitle.Text = "Bölüm adı";
        // 
        // lblStoryText
        // 
        lblStoryText.Font = new Font("Segoe UI", 11.5F);
        lblStoryText.Location = new Point(32, 70);
        lblStoryText.Name = "lblStoryText";
        lblStoryText.Size = new Size(656, 100);
        lblStoryText.Text = "Hikâye";
        lblStoryText.UseMnemonic = false;
        // 
        // lblStoryRules
        // 
        lblStoryRules.AutoEllipsis = true;
        lblStoryRules.Font = new Font("Segoe UI Semibold", 11F);
        lblStoryRules.Location = new Point(32, 174);
        lblStoryRules.Name = "lblStoryRules";
        lblStoryRules.Size = new Size(656, 28);
        lblStoryRules.Tag = "accent";
        lblStoryRules.Text = "Kurallar";
        // 
        // btnStart
        // 
        btnStart.Font = new Font("Segoe UI Semibold", 13F);
        btnStart.Glyph = "\uE768";
        btnStart.Location = new Point(28, 212);
        btnStart.Name = "btnStart";
        btnStart.Size = new Size(290, 60);
        btnStart.TabIndex = 0;
        btnStart.Text = "Maceraya Başla";
        btnStart.Click += btnStart_Click;
        // 
        // GameForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1180, 640);
        Controls.Add(sceneView);
        Controls.Add(pnlHud);
        MinimumSize = new Size(1196, 679);
        Name = "GameForm";
        Text = "LOST IN TIME - Oyun";
        FormClosing += GameForm_FormClosing;
        Disposed += GameForm_Disposed;
        Load += GameForm_Load;
        pnlHud.ResumeLayout(false);
        sceneView.ResumeLayout(false);
        pnlStory.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHud;
    private NeonButton btnMenu;
    private Label lblLevel;
    private Label lblStage;
    private NeonButton btnUndo;
    private NeonButton btnRestart;
    private NeonButton btnHint;
    private Label lblScoreTitle;
    private Label lblScore;
    private TimerRing timerRing;
    private SceneView sceneView;
    private GlassPanel pnlStory;
    private Label lblStoryTitle;
    private Label lblStoryText;
    private Label lblStoryRules;
    private NeonButton btnStart;
}
