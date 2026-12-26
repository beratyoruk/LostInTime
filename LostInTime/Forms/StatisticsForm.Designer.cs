using LostInTime.Controls;
using System.Windows.Forms.DataVisualization.Charting;

namespace LostInTime.Forms;

partial class StatisticsForm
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
        ChartArea chartAreaLevels = new ChartArea();
        Series seriesLevels = new Series();
        Title titleLevels = new Title();
        ChartArea chartAreaHistory = new ChartArea();
        Series seriesHistory = new Series();
        Title titleHistory = new Title();
        btnBack = new NeonButton();
        lblTitle = new Label();
        lblSubtitle = new Label();
        tblCards = new TableLayoutPanel();
        cardGames = new StatCard();
        cardTotalScore = new StatCard();
        cardBestScore = new StatCard();
        cardLevels = new StatCard();
        cardSuccess = new StatCard();
        tblCharts = new TableLayoutPanel();
        pnlLevels = new GlassPanel();
        chartLevels = new Chart();
        lblLevelsEmpty = new Label();
        pnlHistory = new GlassPanel();
        chartHistory = new Chart();
        lblHistoryEmpty = new Label();
        tblCards.SuspendLayout();
        tblCharts.SuspendLayout();
        pnlLevels.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)chartLevels).BeginInit();
        pnlHistory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)chartHistory).BeginInit();
        SuspendLayout();
        // 
        // btnBack
        // 
        btnBack.ButtonStyle = NeonButtonStyle.Secondary;
        btnBack.Glyph = "\uE72B";
        btnBack.Location = new Point(28, 24);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(160, 52);
        btnBack.TabIndex = 0;
        btnBack.Text = "Ana Menü";
        btnBack.Click += btnBack_Click;
        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 24F);
        lblTitle.Location = new Point(206, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(940, 48);
        lblTitle.Text = "İstatistikler";
        // 
        // lblSubtitle
        // 
        lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.BackColor = Color.Transparent;
        lblSubtitle.Font = new Font("Segoe UI", 10.5F);
        lblSubtitle.Location = new Point(210, 62);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(936, 26);
        lblSubtitle.Text = "Oyuncu";
        lblSubtitle.UseMnemonic = false;
        // 
        // tblCards
        // 
        tblCards.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        tblCards.BackColor = Color.Transparent;
        tblCards.ColumnCount = 5;
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.Controls.Add(cardGames, 0, 0);
        tblCards.Controls.Add(cardTotalScore, 1, 0);
        tblCards.Controls.Add(cardBestScore, 2, 0);
        tblCards.Controls.Add(cardLevels, 3, 0);
        tblCards.Controls.Add(cardSuccess, 4, 0);
        tblCards.Location = new Point(24, 98);
        tblCards.Name = "tblCards";
        tblCards.RowCount = 1;
        tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblCards.Size = new Size(1132, 100);
        // 
        // cardGames
        // 
        cardGames.Dock = DockStyle.Fill;
        cardGames.Glyph = "\uE7FC";
        cardGames.Margin = new Padding(6);
        cardGames.Name = "cardGames";
        cardGames.Title = "Oynanan Oyun";
        // 
        // cardTotalScore
        // 
        cardTotalScore.Dock = DockStyle.Fill;
        cardTotalScore.Glyph = "\uE735";
        cardTotalScore.Margin = new Padding(6);
        cardTotalScore.Name = "cardTotalScore";
        cardTotalScore.Title = "Toplam Puan";
        // 
        // cardBestScore
        // 
        cardBestScore.Dock = DockStyle.Fill;
        cardBestScore.Glyph = "\uE945";
        cardBestScore.Margin = new Padding(6);
        cardBestScore.Name = "cardBestScore";
        cardBestScore.Title = "En Yüksek Puan";
        // 
        // cardLevels
        // 
        cardLevels.Dock = DockStyle.Fill;
        cardLevels.Glyph = "\uE7C1";
        cardLevels.Margin = new Padding(6);
        cardLevels.Name = "cardLevels";
        cardLevels.Title = "Tamamlanan Seviye";
        // 
        // cardSuccess
        // 
        cardSuccess.Dock = DockStyle.Fill;
        cardSuccess.Glyph = "\uE73E";
        cardSuccess.Margin = new Padding(6);
        cardSuccess.Name = "cardSuccess";
        cardSuccess.Title = "Tamamlama Oranı";
        // 
        // tblCharts
        // 
        tblCharts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tblCharts.BackColor = Color.Transparent;
        tblCharts.ColumnCount = 2;
        tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblCharts.Controls.Add(pnlLevels, 0, 0);
        tblCharts.Controls.Add(pnlHistory, 1, 0);
        tblCharts.Location = new Point(24, 204);
        tblCharts.Name = "tblCharts";
        tblCharts.RowCount = 1;
        tblCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblCharts.Size = new Size(1132, 420);
        // 
        // pnlLevels
        // 
        pnlLevels.Controls.Add(chartLevels);
        pnlLevels.Controls.Add(lblLevelsEmpty);
        pnlLevels.Dock = DockStyle.Fill;
        pnlLevels.FillOpacity = 255;
        pnlLevels.Margin = new Padding(6);
        pnlLevels.Name = "pnlLevels";
        pnlLevels.Padding = new Padding(16);
        // 
        // chartLevels
        // 
        chartAreaLevels.Name = "Alan";
        chartLevels.ChartAreas.Add(chartAreaLevels);
        chartLevels.Dock = DockStyle.Fill;
        chartLevels.Name = "chartLevels";
        seriesLevels.ChartArea = "Alan";
        seriesLevels.ChartType = SeriesChartType.Column;
        seriesLevels.Name = "Puan";
        chartLevels.Series.Add(seriesLevels);
        titleLevels.Name = "Baslik";
        titleLevels.Text = "Seviyelere göre en yüksek puan";
        chartLevels.Titles.Add(titleLevels);
        // 
        // lblLevelsEmpty
        // 
        lblLevelsEmpty.BackColor = Color.Transparent;
        lblLevelsEmpty.Dock = DockStyle.Fill;
        lblLevelsEmpty.Font = new Font("Segoe UI", 12F);
        lblLevelsEmpty.Name = "lblLevelsEmpty";
        lblLevelsEmpty.Tag = "muted";
        lblLevelsEmpty.Text = "";
        lblLevelsEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblLevelsEmpty.Visible = false;
        // 
        // pnlHistory
        // 
        pnlHistory.Controls.Add(chartHistory);
        pnlHistory.Controls.Add(lblHistoryEmpty);
        pnlHistory.Dock = DockStyle.Fill;
        pnlHistory.FillOpacity = 255;
        pnlHistory.Margin = new Padding(6);
        pnlHistory.Name = "pnlHistory";
        pnlHistory.Padding = new Padding(16);
        // 
        // chartHistory
        // 
        chartAreaHistory.Name = "Alan";
        chartHistory.ChartAreas.Add(chartAreaHistory);
        chartHistory.Dock = DockStyle.Fill;
        chartHistory.Name = "chartHistory";
        seriesHistory.ChartArea = "Alan";
        seriesHistory.ChartType = SeriesChartType.Line;
        seriesHistory.Name = "Puan";
        chartHistory.Series.Add(seriesHistory);
        titleHistory.Name = "Baslik";
        titleHistory.Text = "Oyun geçmişine göre puan değişimi (son 15 oyun)";
        chartHistory.Titles.Add(titleHistory);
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
        // StatisticsForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 150;
        ClientSize = new Size(1180, 640);
        Controls.Add(tblCharts);
        Controls.Add(tblCards);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Controls.Add(btnBack);
        MinimumSize = new Size(1196, 679);
        Name = "StatisticsForm";
        Text = "LOST IN TIME - İstatistikler";
        Load += StatisticsForm_Load;
        tblCards.ResumeLayout(false);
        tblCharts.ResumeLayout(false);
        pnlLevels.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)chartLevels).EndInit();
        pnlHistory.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)chartHistory).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private NeonButton btnBack;
    private Label lblTitle;
    private Label lblSubtitle;
    private TableLayoutPanel tblCards;
    private StatCard cardGames;
    private StatCard cardTotalScore;
    private StatCard cardBestScore;
    private StatCard cardLevels;
    private StatCard cardSuccess;
    private TableLayoutPanel tblCharts;
    private GlassPanel pnlLevels;
    private Chart chartLevels;
    private Label lblLevelsEmpty;
    private GlassPanel pnlHistory;
    private Chart chartHistory;
    private Label lblHistoryEmpty;
}
