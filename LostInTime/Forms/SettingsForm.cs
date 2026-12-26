using LostInTime.Controls;
using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>Menüden hangi ayara tıklandığını belirtir; o bölüm vurgulanarak açılır.</summary>
public enum SettingsSection
{
    Sound,
    Theme
}

/// <summary>Ses, bildirim ve tema ayarları. Kaydet'e basılınca Settings.txt dosyasına yazılır.</summary>
public partial class SettingsForm : BaseForm
{
    private readonly AppSettings _savedSettings = FileService.LoadSettings();
    private readonly List<NeonButton> _themeButtons = new();
    private string _selectedTheme;
    private bool _isSaved;

    public SettingsForm(SettingsSection section)
    {
        InitializeComponent();
        _selectedTheme = ThemeManager.Current.Name;
        sliderVolume.Value = _savedSettings.Volume;
        switchMusic.Checked = _savedSettings.MusicEnabled;
        switchNotifications.Checked = _savedSettings.NotificationsEnabled;
        lblVolumeValue.Text = $"%{sliderVolume.Value}";

        pnlSound.Highlighted = section == SettingsSection.Sound;
        pnlTheme.Highlighted = section == SettingsSection.Theme;
        CreateThemeButtons();
    }

    /// <summary>Her tema için bir buton oluşturur; ThemeManager'a eklenen yeni tema burada kendiliğinden çıkar.</summary>
    private void CreateThemeButtons()
    {
        foreach (ThemePalette theme in ThemeManager.Themes)
        {
            var button = new NeonButton { Text = theme.Name, Dock = DockStyle.Fill, Margin = new Padding(2) };
            button.Click += (_, _) => SelectTheme(theme.Name);
            _themeButtons.Add(button);
            tblThemes.Controls.Add(button);
        }
        UpdateThemeButtons();
    }

    private void SelectTheme(string themeName)
    {
        _selectedTheme = themeName;
        ThemeManager.SetTheme(themeName); // renkler hemen ön izlenir
        UpdateThemeButtons();
        ApplyTheme();
    }

    private void UpdateThemeButtons()
    {
        foreach (NeonButton button in _themeButtons)
        {
            bool isSelected = button.Text == _selectedTheme;
            button.ButtonStyle = isSelected ? NeonButtonStyle.Primary : NeonButtonStyle.Secondary;
            button.Glyph = isSelected ? Icons.Check : "";
            button.Invalidate();
        }
    }

    private AppSettings ReadSettingsFromScreen() => new()
    {
        Volume = sliderVolume.Value,
        MusicEnabled = switchMusic.Checked,
        NotificationsEnabled = switchNotifications.Checked,
        Theme = _selectedTheme
    };

    private void sliderVolume_ValueChanged(object sender, EventArgs e)
    {
        lblVolumeValue.Text = $"%{sliderVolume.Value}";
        SoundService.ApplySettings(ReadSettingsFromScreen()); // ses değişimi hemen duyulsun
    }

    private void switchMusic_CheckedChanged(object sender, EventArgs e) =>
        SoundService.ApplySettings(ReadSettingsFromScreen());

    private void btnTest_Click(object sender, EventArgs e) => SoundService.Play(Sound.Correct);

    private void btnSave_Click(object sender, EventArgs e)
    {
        try
        {
            FileService.SaveSettings(ReadSettingsFromScreen());
            _isSaved = true;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) when (FileService.IsFileError(ex))
        {
            MessageForm.ShowInfo(this, "Kaydedilemedi", "Settings.txt yazılamadı: " + ex.Message);
        }
    }

    /// <summary>Kaydetmeden kapatılırsa ön izlenen tema ve ses eski hâline döner.</summary>
    private void SettingsForm_FormClosed(object sender, FormClosedEventArgs e)
    {
        if (_isSaved)
            return;
        ThemeManager.SetTheme(_savedSettings.Theme);
        SoundService.ApplySettings(_savedSettings);
    }
}
