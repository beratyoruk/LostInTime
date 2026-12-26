using LostInTime.Controls;
using LostInTime.Helpers;
using LostInTime.Services;

namespace LostInTime.Forms;

public enum HelpTopic
{
    HowToPlay,
    About
}

/// <summary>"Nasıl Oynanır" ve "Hakkında" bilgilerini gösteren pencere.</summary>
public partial class HelpForm : BaseForm
{
    public HelpForm(HelpTopic topic)
    {
        InitializeComponent();
        picRobot.Image = ImageHelper.Get("Characters/Happy.png");
        ShowTopic(topic);
    }

    private void ShowTopic(HelpTopic topic)
    {
        bool isHowToPlay = topic == HelpTopic.HowToPlay;
        lblTitle.Text = isHowToPlay ? "Nasıl Oynanır" : "Hakkında";
        lblContent.Text = isHowToPlay ? CreateHowToPlayText() : CreateAboutText();
        btnHowToPlay.ButtonStyle = isHowToPlay ? NeonButtonStyle.Primary : NeonButtonStyle.Secondary;
        btnAbout.ButtonStyle = isHowToPlay ? NeonButtonStyle.Secondary : NeonButtonStyle.Primary;
        btnHowToPlay.Invalidate();
        btnAbout.Invalidate();
    }

    // Puanlar ScoreService'ten okunur; kural değişirse bu metin de kendiliğinden güncellenir.
    private static string CreateHowToPlayText() => string.Join("\n\n",
        "Amacın beş zaman dünyasını geçip zaman makinesinin kayıp parçalarını toplamak ve robot Tik'i evine döndürmek.",
        "•  Her bölüm bir sahne, her sahnede üç bulmaca var. Bulmacayı çözünce yol açılır ve Tik ilerler.",
        "•  Kütüphane: parlayan kitapların sırasını tekrarla.  Küp: diskleri çevirip enerjiyi bağla.  " +
        "Laboratuvar: aynalarla lazeri küreye ulaştır.  Tapınak: ok tuşlarıyla taşları mühürlere it.  Kule: dişlileri pimlere tak.",
        $"•  Üç bulmacayı Tik'in pili bitmeden çöz. İpucu {ScoreService.HintCostSeconds} saniye, yanlış kitap {ScoreService.MistakeCostSeconds} saniye götürür.",
        $"•  Bulmacalar 100, 150 ve 200 puan. Hızlı çözersen +{ScoreService.FastSolvePoints}, bölümü bitirince +{ScoreService.LevelCompletionPoints} puan.",
        "•  Oyundan çıkarsan kaldığın bulmaca kaydedilir. Ana menüden devam edebilirsin.");

    private static string CreateAboutText() => string.Join("\n\n",
        "LOST IN TIME - Zamanın İçinde Kaybolan",
        "C# Görsel Programlama dersi için hazırlanmış, hikâyeli bir bulmaca oyunudur.",
        "Teknolojiler: C#, .NET, Windows Forms, SQLite (Microsoft.Data.Sqlite), Chart, System.Text.Json.",
        "Robot Tik, beş yaşayan sahne ve simgeler Blender ile modellendi. Kaynak betikler ve sahneler Blender klasöründedir.",
        $"Sürüm {Application.ProductVersion.Split('+')[0]}");

    private void btnHowToPlay_Click(object sender, EventArgs e) => ShowTopic(HelpTopic.HowToPlay);

    private void btnAbout_Click(object sender, EventArgs e) => ShowTopic(HelpTopic.About);
}
