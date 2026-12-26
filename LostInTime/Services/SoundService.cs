using LostInTime.Models;
using MediaPlayer = System.Windows.Media.MediaPlayer;

namespace LostInTime.Services;

/// <summary>Oyundaki efektler. Her ad, Assets/Sounds klasöründeki aynı adlı .wav dosyasıdır.</summary>
public enum Sound
{
    Correct, Wrong, Warning, Success, Fail,
    Portal, Place, Rotate, Power, Step, Push, Blocked, Gear,
    Note1, Note2, Note3, Note4, Note5
}

/// <summary>
/// Müzik ve efektleri çalar. Ses dosyası yoksa veya ses aygıtı çalışmıyorsa oyun sessizce devam eder.
/// </summary>
public static class SoundService
{
    private static MediaPlayer? _music;
    private static AppSettings _settings = new();

    // Her efektin kendi oynatıcısı vardır; böylece iki efekt üst üste gelince biri diğerini kesmez.
    private static readonly Dictionary<Sound, MediaPlayer> Effects = new();

    private static string SoundFolder => Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds");

    /// <summary>Ayarlar yüklendiğinde veya değiştiğinde çağrılır.</summary>
    public static void ApplySettings(AppSettings settings)
    {
        _settings = settings;
        if (settings.MusicEnabled && settings.Volume > 0)
            StartMusic();
        else
            _music?.Pause();
    }

    /// <summary>Efektleri önceden açar; ilk çalışta gecikme olmaz. Arayüz iş parçacığından çağrılmalıdır.</summary>
    public static void Preload()
    {
        foreach (Sound sound in Enum.GetValues<Sound>())
            GetPlayer(sound);
    }

    public static void Play(Sound sound)
    {
        if (_settings.Volume == 0 || GetPlayer(sound) is not MediaPlayer player)
            return;
        try
        {
            player.Volume = _settings.Volume / 100.0;
            player.Position = TimeSpan.Zero;
            player.Play();
        }
        catch (Exception)
        {
            Effects.Remove(sound); // aygıt çıkarıldıysa sonraki çalışta yeniden denenir
        }
    }

    /// <summary>Kütüphane bölümünde her kitabın kendi notası vardır (0-4).</summary>
    public static void PlayNote(int index) => Play(Sound.Note1 + Math.Clamp(index, 0, 4));

    private static MediaPlayer? GetPlayer(Sound sound)
    {
        if (Effects.TryGetValue(sound, out MediaPlayer? existing))
            return existing;
        string path = Path.Combine(SoundFolder, sound + ".wav");
        if (!File.Exists(path))
            return null;
        try
        {
            var player = new MediaPlayer();
            player.Open(new Uri(path));
            return Effects[sound] = player;
        }
        catch (Exception)
        {
            return null; // Windows'ta medya bileşeni yoksa efektsiz devam et
        }
    }

    private static void StartMusic()
    {
        string path = Path.Combine(SoundFolder, "Music.wav");
        if (!File.Exists(path))
            return;
        try
        {
            if (_music is null)
            {
                _music = new MediaPlayer();
                _music.MediaEnded += (_, _) =>
                {
                    _music!.Position = TimeSpan.Zero; // müzik bitince başa sar
                    _music.Play();
                };
                _music.Open(new Uri(path));
            }
            _music.Volume = _settings.Volume / 100.0 * 0.45; // müzik efektlerin gerisinde kalsın
            _music.Play();
        }
        catch (Exception)
        {
            _music = null; // Windows'ta medya bileşeni yoksa müziksiz devam et
        }
    }

    /// <summary>Program kapanırken ses kaynaklarını bırakır.</summary>
    public static void Close()
    {
        _music?.Close();
        _music = null;
        foreach (MediaPlayer player in Effects.Values)
            player.Close();
        Effects.Clear();
    }
}
