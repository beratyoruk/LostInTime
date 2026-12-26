using System.Windows.Forms.DataVisualization.Charting;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>
/// FORM 7 - İstatistikler. Kartlar ve iki Chart, aktif kullanıcının SQLite'taki kayıtlarından beslenir.
/// </summary>
public partial class StatisticsForm : BaseForm
{
    private readonly User _user;
    private readonly StatisticsService _statisticsService = new();

    public StatisticsForm(User user)
    {
        _user = user;
        InitializeComponent();
        lblSubtitle.Text = $"{_user.Username} adlı oyuncunun oyun kayıtları";
    }

    private void StatisticsForm_Load(object sender, EventArgs e)
    {
        StyleChart(chartLevels, "Seviye", "En yüksek puan");
        StyleChart(chartHistory, "Oyun sırası", "Puan");
        try
        {
            LoadCards();
            LoadLevelChart();
            LoadHistoryChart();
        }
        catch (Exception ex)
        {
            ShowEmptyMessage(chartLevels, lblLevelsEmpty, "Veriler yüklenemedi: " + ex.Message);
            ShowEmptyMessage(chartHistory, lblHistoryEmpty, "Veriler yüklenemedi.");
        }
    }

    private void LoadCards()
    {
        PlayerStatistics statistics = _statisticsService.GetStatistics(_user.UserId);
        cardGames.Value = statistics.TotalGames.ToString("N0");
        cardTotalScore.Value = statistics.TotalScore.ToString("N0");
        cardBestScore.Value = statistics.BestScore.ToString("N0");
        cardLevels.Value = $"{statistics.CompletedLevels} / {statistics.LevelCount}";
        cardSuccess.Value = $"%{statistics.SuccessPercent}";
    }

    /// <summary>1. grafik: seviyelere göre en yüksek puan (sütun).</summary>
    private void LoadLevelChart()
    {
        var rows = _statisticsService.GetBestScoresByLevel(_user.UserId);
        if (rows.All(row => row.BestScore == 0))
        {
            ShowEmptyMessage(chartLevels, lblLevelsEmpty, "Henüz oyun kaydın yok. Bir bölüm bitirince grafik burada görünür.");
            return;
        }

        Series series = chartLevels.Series["Puan"];
        series.Points.Clear();
        series.Color = ThemeManager.Accent;
        series["PointWidth"] = "0.45";
        series.SmartLabelStyle.Enabled = false; // puan her zaman sütunun tam üstünde dursun
        foreach (var (levelName, bestScore) in rows)
        {
            // X değeri sayı olmalı (1, 2, 3); ad yalnızca eksen etiketidir. Yoksa sütunlar üst üste biner.
            int index = series.Points.AddXY(series.Points.Count + 1, bestScore);
            series.Points[index].AxisLabel = levelName;
            series.Points[index].Label = bestScore.ToString("N0");
            series.Points[index].LabelForeColor = ThemeManager.Text;
            series.Points[index].ToolTip = $"{levelName}: {bestScore:N0} puan";
        }

        // Beş sütun bütün genişliği kullansın, uzun bölüm adları sığsın
        Axis axis = chartLevels.ChartAreas[0].AxisX;
        axis.Minimum = 0.5;
        axis.Maximum = rows.Count + 0.5;
        axis.Interval = 1;
        axis.IntervalOffset = 0.5;
    }

    /// <summary>2. grafik: son oyunlardaki puan değişimi (çizgi).</summary>
    private void LoadHistoryChart()
    {
        List<Score> games = _statisticsService.GetRecentGames(_user.UserId);
        if (games.Count == 0)
        {
            ShowEmptyMessage(chartHistory, lblHistoryEmpty, "Oyun geçmişin boş. İlk oyununu oynayınca puan değişimin burada çizilir.");
            return;
        }

        Series series = chartHistory.Series["Puan"];
        series.Points.Clear();
        series.Color = ThemeManager.Accent;
        series.BorderWidth = LogicalToDeviceUnits(2);
        series.MarkerStyle = MarkerStyle.Circle;
        series.MarkerSize = LogicalToDeviceUnits(9);
        series.MarkerColor = ThemeManager.Accent;
        series.MarkerBorderColor = ThemeManager.Card;
        series.MarkerBorderWidth = 2;

        for (int i = 0; i < games.Count; i++)
        {
            Score game = games[i];
            int index = series.Points.AddXY(i + 1, game.Points);
            series.Points[index].ToolTip =
                $"{game.LevelName}\n{game.Points:N0} puan\n{game.PlayedAt:dd.MM.yyyy HH:mm}";
        }

        // Yalnızca son oyunun değeri yazılır; hepsi yazılsa etiketler üst üste biner.
        DataPoint last = series.Points[^1];
        last.Label = games[^1].Points.ToString("N0");
        last.LabelForeColor = ThemeManager.Text;

        Axis axis = chartHistory.ChartAreas[0].AxisX;
        axis.Minimum = 0.5;
        axis.Maximum = games.Count + 0.5;
        axis.Interval = Math.Max(1, (int)Math.Ceiling(games.Count / 8.0));
        axis.IntervalOffset = 0.5;
    }

    /// <summary>Chart kontrolünün renklerini, yazılarını ve eksenlerini temaya uydurur.</summary>
    private static void StyleChart(Chart chart, string axisXTitle, string axisYTitle)
    {
        var labelFont = new Font("Segoe UI", 9F);
        chart.BackColor = ThemeManager.Card;
        chart.AntiAliasing = AntiAliasingStyles.All;
        chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

        Title title = chart.Titles[0];
        title.ForeColor = ThemeManager.Text;
        title.Font = new Font("Segoe UI Semibold", 12F);
        title.Alignment = ContentAlignment.TopLeft;

        ChartArea area = chart.ChartAreas[0];
        area.BackColor = ThemeManager.Card;
        area.AxisX.Title = axisXTitle;
        area.AxisY.Title = axisYTitle;
        area.AxisX.MajorGrid.Enabled = false;
        area.AxisY.MajorGrid.LineColor = ThemeManager.Blend(ThemeManager.Card, ThemeManager.Text, 0.12f);
        area.AxisY.Minimum = 0;
        area.AxisY.LabelStyle.Format = "N0";
        foreach (Axis axis in new[] { area.AxisX, area.AxisY })
        {
            axis.TitleFont = labelFont;
            axis.TitleForeColor = ThemeManager.TextMuted;
            axis.LabelStyle.Font = labelFont;
            axis.LabelStyle.ForeColor = ThemeManager.TextMuted;
            axis.LineColor = ThemeManager.Blend(ThemeManager.Card, ThemeManager.Text, 0.25f);
            axis.MajorTickMark.Enabled = false;
        }

        foreach (Series series in chart.Series)
            series.Font = new Font("Segoe UI Semibold", 10F);
    }

    /// <summary>Veri yokken boş eksenler yerine açıklama gösterir.</summary>
    private static void ShowEmptyMessage(Chart chart, Label label, string message)
    {
        chart.Visible = false;
        label.Text = message;
        label.Visible = true;
    }

    private void btnBack_Click(object sender, EventArgs e) => NavigateTo(new MainMenuForm(_user));
}
