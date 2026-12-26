using LostInTime.Controls;

namespace LostInTime.Forms;

partial class ProfileForm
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
        btnBack = new NeonButton();
        lblTitle = new Label();
        pnlUser = new GlassPanel();
        picAvatar = new FloatingPictureBox();
        lblUsername = new Label();
        lblEmail = new Label();
        lblJoined = new Label();
        cardTotalScore = new StatCard();
        cardBestScore = new StatCard();
        cardLevels = new StatCard();
        btnStatistics = new NeonButton();
        lblAchievements = new Label();
        tblAchievements = new TableLayoutPanel();
        lblHistory = new Label();
        pnlHistory = new GlassPanel();
        gridHistory = new DataGridView();
        colDate = new DataGridViewTextBoxColumn();
        colLevel = new DataGridViewTextBoxColumn();
        colScore = new DataGridViewTextBoxColumn();
        colSolved = new DataGridViewTextBoxColumn();
        colHints = new DataGridViewTextBoxColumn();
        colResult = new DataGridViewTextBoxColumn();
        lblHistoryEmpty = new Label();
        pnlUser.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
        pnlHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
        SuspendLayout();
        // 
        // btnBack
        // 
        btnBack.ButtonStyle = NeonButtonStyle.Secondary;
        btnBack.Glyph = "\uE72B";
        btnBack.Location = new Point(28, 18);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(160, 52);
        btnBack.TabIndex = 0;
        btnBack.Text = "Ana Menü";
        btnBack.Click += btnBack_Click;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 24F);
        lblTitle.Location = new Point(206, 18);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(500, 48);
        lblTitle.Text = "Profilim";
        // 
        // pnlUser
        // 
        pnlUser.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        pnlUser.Controls.Add(picAvatar);
        pnlUser.Controls.Add(lblUsername);
        pnlUser.Controls.Add(lblEmail);
        pnlUser.Controls.Add(lblJoined);
        pnlUser.Controls.Add(cardTotalScore);
        pnlUser.Controls.Add(cardBestScore);
        pnlUser.Controls.Add(cardLevels);
        pnlUser.Controls.Add(btnStatistics);
        pnlUser.Location = new Point(30, 82);
        pnlUser.Name = "pnlUser";
        pnlUser.Size = new Size(320, 540);
        pnlUser.TabIndex = 1;
        // 
        // picAvatar
        // 
        picAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        picAvatar.FloatDistance = 6;
        picAvatar.Location = new Point(40, 10);
        picAvatar.Name = "picAvatar";
        picAvatar.Size = new Size(240, 142);
        picAvatar.TabStop = false;
        // 
        // lblUsername
        // 
        lblUsername.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblUsername.AutoEllipsis = true;
        lblUsername.BackColor = Color.Transparent;
        lblUsername.Font = new Font("Segoe UI Semibold", 17F);
        lblUsername.Location = new Point(16, 154);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(288, 36);
        lblUsername.Text = "Oyuncu";
        lblUsername.TextAlign = ContentAlignment.MiddleCenter;
        lblUsername.UseMnemonic = false;
        // 
        // lblEmail
        // 
        lblEmail.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblEmail.AutoEllipsis = true;
        lblEmail.BackColor = Color.Transparent;
        lblEmail.Location = new Point(16, 190);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(288, 24);
        lblEmail.Tag = "muted";
        lblEmail.Text = "e-posta";
        lblEmail.TextAlign = ContentAlignment.MiddleCenter;
        lblEmail.UseMnemonic = false;
        // 
        // lblJoined
        // 
        lblJoined.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblJoined.BackColor = Color.Transparent;
        lblJoined.Font = new Font("Segoe UI", 9F);
        lblJoined.Location = new Point(16, 214);
        lblJoined.Name = "lblJoined";
        lblJoined.Size = new Size(288, 22);
        lblJoined.Tag = "muted";
        lblJoined.Text = "Kayıt tarihi";
        lblJoined.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cardTotalScore
        // 
        cardTotalScore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cardTotalScore.Glyph = "\uE735";
        cardTotalScore.Location = new Point(18, 244);
        cardTotalScore.Name = "cardTotalScore";
        cardTotalScore.Size = new Size(284, 70);
        cardTotalScore.Title = "Toplam Puan";
        // 
        // cardBestScore
        // 
        cardBestScore.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cardBestScore.Glyph = "\uE945";
        cardBestScore.Location = new Point(18, 320);
        cardBestScore.Name = "cardBestScore";
        cardBestScore.Size = new Size(284, 70);
        cardBestScore.Title = "En Yüksek Puan";
        // 
        // cardLevels
        // 
        cardLevels.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        cardLevels.Glyph = "\uE7C1";
        cardLevels.Location = new Point(18, 396);
        cardLevels.Name = "cardLevels";
        cardLevels.Size = new Size(284, 70);
        cardLevels.Title = "Tamamlanan Seviye";
        // 
        // btnStatistics
        // 
        btnStatistics.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        btnStatistics.Glyph = "\uE9D2";
        btnStatistics.Location = new Point(14, 474);
        btnStatistics.Name = "btnStatistics";
        btnStatistics.Size = new Size(292, 54);
        btnStatistics.TabIndex = 0;
        btnStatistics.Text = "İstatistiklerim";
        btnStatistics.Click += btnStatistics_Click;
        // 
        // lblAchievements
        // 
        lblAchievements.BackColor = Color.Transparent;
        lblAchievements.Font = new Font("Segoe UI Semibold", 13F);
        lblAchievements.Location = new Point(372, 78);
        lblAchievements.Name = "lblAchievements";
        lblAchievements.Size = new Size(500, 32);
        lblAchievements.Text = "Başarımlar";
        // 
        // tblAchievements
        // 
        tblAchievements.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tblAchievements.BackColor = Color.Transparent;
        tblAchievements.ColumnCount = 4;
        tblAchievements.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblAchievements.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblAchievements.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblAchievements.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tblAchievements.Location = new Point(366, 112);
        tblAchievements.Name = "tblAchievements";
        tblAchievements.RowCount = 2;
        tblAchievements.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblAchievements.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tblAchievements.Size = new Size(788, 172);
        // 
        // lblHistory
        // 
        lblHistory.BackColor = Color.Transparent;
        lblHistory.Font = new Font("Segoe UI Semibold", 13F);
        lblHistory.Location = new Point(372, 294);
        lblHistory.Name = "lblHistory";
        lblHistory.Size = new Size(500, 32);
        lblHistory.Text = "Oyun Geçmişi";
        // 
        // pnlHistory
        // 
        pnlHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pnlHistory.Controls.Add(gridHistory);
        pnlHistory.Controls.Add(lblHistoryEmpty);
        pnlHistory.FillOpacity = 255;
        pnlHistory.Location = new Point(370, 330);
        pnlHistory.Name = "pnlHistory";
        pnlHistory.Padding = new Padding(14);
        pnlHistory.Size = new Size(780, 292);
        pnlHistory.TabIndex = 2;
        // 
        // gridHistory
        // 
        gridHistory.AllowUserToAddRows = false;
        gridHistory.AllowUserToDeleteRows = false;
        gridHistory.AllowUserToResizeRows = false;
        gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHistory.ColumnHeadersHeight = 36;
        gridHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        gridHistory.Columns.AddRange(new DataGridViewColumn[] { colDate, colLevel, colScore, colSolved, colHints, colResult });
        gridHistory.Dock = DockStyle.Fill;
        gridHistory.MultiSelect = false;
        gridHistory.Name = "gridHistory";
        gridHistory.ReadOnly = true;
        gridHistory.RowHeadersVisible = false;
        gridHistory.RowTemplate.Height = 34;
        gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridHistory.TabIndex = 0;
        // 
        // colDate
        // 
        colDate.FillWeight = 120F;
        colDate.HeaderText = "Tarih";
        colDate.Name = "colDate";
        colDate.ReadOnly = true;
        // 
        // colLevel
        // 
        colLevel.FillWeight = 150F;
        colLevel.HeaderText = "Seviye";
        colLevel.Name = "colLevel";
        colLevel.ReadOnly = true;
        // 
        // colScore
        // 
        colScore.FillWeight = 65F;
        colScore.HeaderText = "Puan";
        colScore.Name = "colScore";
        colScore.ReadOnly = true;
        // 
        // colSolved
        // 
        colSolved.FillWeight = 60F;
        colSolved.HeaderText = "Bulmaca";
        colSolved.Name = "colSolved";
        colSolved.ReadOnly = true;
        // 
        // colHints
        // 
        colHints.FillWeight = 60F;
        colHints.HeaderText = "İpucu";
        colHints.Name = "colHints";
        colHints.ReadOnly = true;
        // 
        // colResult
        // 
        colResult.FillWeight = 95F;
        colResult.HeaderText = "Sonuç";
        colResult.Name = "colResult";
        colResult.ReadOnly = true;
        // 
        // lblHistoryEmpty
        // 
        lblHistoryEmpty.BackColor = Color.Transparent;
        lblHistoryEmpty.Dock = DockStyle.Fill;
        lblHistoryEmpty.Font = new Font("Segoe UI", 12F);
        lblHistoryEmpty.Name = "lblHistoryEmpty";
        lblHistoryEmpty.Tag = "muted";
        lblHistoryEmpty.Text = "";
        lblHistoryEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblHistoryEmpty.Visible = false;
        // 
        // ProfileForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 150;
        ClientSize = new Size(1180, 640);
        Controls.Add(pnlHistory);
        Controls.Add(lblHistory);
        Controls.Add(tblAchievements);
        Controls.Add(lblAchievements);
        Controls.Add(pnlUser);
        Controls.Add(lblTitle);
        Controls.Add(btnBack);
        MinimumSize = new Size(1196, 679);
        Name = "ProfileForm";
        Text = "LOST IN TIME - Profilim";
        Load += ProfileForm_Load;
        pnlUser.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
        pnlHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private NeonButton btnBack;
    private Label lblTitle;
    private GlassPanel pnlUser;
    private FloatingPictureBox picAvatar;
    private Label lblUsername;
    private Label lblEmail;
    private Label lblJoined;
    private StatCard cardTotalScore;
    private StatCard cardBestScore;
    private StatCard cardLevels;
    private NeonButton btnStatistics;
    private Label lblAchievements;
    private TableLayoutPanel tblAchievements;
    private Label lblHistory;
    private GlassPanel pnlHistory;
    private DataGridView gridHistory;
    private DataGridViewTextBoxColumn colDate;
    private DataGridViewTextBoxColumn colLevel;
    private DataGridViewTextBoxColumn colScore;
    private DataGridViewTextBoxColumn colSolved;
    private DataGridViewTextBoxColumn colHints;
    private DataGridViewTextBoxColumn colResult;
    private Label lblHistoryEmpty;
}
