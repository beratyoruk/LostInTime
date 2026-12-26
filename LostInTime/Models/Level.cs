namespace LostInTime.Models;

/// <summary>Oyundaki bir dünya (bölüm). LevelSelectForm seçilen Level nesnesini GameForm'a gönderir.</summary>
public class Level
{
    public int LevelId { get; set; }
    public string LevelName { get; set; } = "";
    public string Description { get; set; } = "";
    public string Difficulty { get; set; } = "";

    /// <summary>Bölüm kartında gösterilen hedef puan.</summary>
    public int RequiredScore { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Tik'in pilinin yettiği süre (saniye). Bölümdeki bütün bulmacalar için ortaktır.</summary>
    public int TimeLimitSeconds { get; set; }

    /// <summary>Bölüm sonunda bulunan zaman makinesi parçasının adı.</summary>
    public string PartName { get; set; } = "";
    public string StoryIntro { get; set; } = "";
    public string StoryOutro { get; set; } = "";

    /// <summary>Assets/Scenes içindeki sahne klasörünün adı: Library, Cube, Lab, Temple, Tower.</summary>
    public string SceneName { get; set; } = "";

    public string BackgroundPath => $"Scenes/{SceneName}/background.jpg";

    /// <summary>Bölüm kartında gösterilen küçük görsel.</summary>
    public string CardImagePath => $"Scenes/{SceneName}/card.jpg";
}
