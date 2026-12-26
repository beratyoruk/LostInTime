using LostInTime.Controls;

namespace LostInTime.Forms;

partial class SettingsForm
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
        lblTitle = new Label();
        pnlSound = new GlassPanel();
        lblSoundTitle = new Label();
        lblVolume = new Label();
        lblVolumeValue = new Label();
        sliderVolume = new NeonSlider();
        switchMusic = new NeonSwitch();
        switchNotifications = new NeonSwitch();
        btnTest = new NeonButton();
        pnlTheme = new GlassPanel();
        lblThemeTitle = new Label();
        lblThemeHint = new Label();
        tblThemes = new TableLayoutPanel();
        btnCancel = new NeonButton();
        btnSave = new NeonButton();
        pnlSound.SuspendLayout();
        pnlTheme.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 20F);
        lblTitle.Location = new Point(26, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(500, 44);
        lblTitle.Text = "Ayarlar";
        // 
        // pnlSound
        // 
        pnlSound.Controls.Add(lblSoundTitle);
        pnlSound.Controls.Add(lblVolume);
        pnlSound.Controls.Add(lblVolumeValue);
        pnlSound.Controls.Add(sliderVolume);
        pnlSound.Controls.Add(switchMusic);
        pnlSound.Controls.Add(switchNotifications);
        pnlSound.Controls.Add(btnTest);
        pnlSound.Location = new Point(28, 66);
        pnlSound.Name = "pnlSound";
        pnlSound.Size = new Size(564, 248);
        pnlSound.TabIndex = 0;
        // 
        // lblSoundTitle
        // 
        lblSoundTitle.BackColor = Color.Transparent;
        lblSoundTitle.Font = new Font("Segoe UI Semibold", 13F);
        lblSoundTitle.Location = new Point(22, 14);
        lblSoundTitle.Name = "lblSoundTitle";
        lblSoundTitle.Size = new Size(320, 32);
        lblSoundTitle.Text = "Ses ve bildirimler";
        // 
        // lblVolume
        // 
        lblVolume.BackColor = Color.Transparent;
        lblVolume.Font = new Font("Segoe UI", 10.5F);
        lblVolume.Location = new Point(23, 60);
        lblVolume.Name = "lblVolume";
        lblVolume.Size = new Size(120, 34);
        lblVolume.Text = "Ses seviyesi";
        lblVolume.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblVolumeValue
        // 
        lblVolumeValue.BackColor = Color.Transparent;
        lblVolumeValue.Font = new Font("Segoe UI Semibold", 10.5F);
        lblVolumeValue.Location = new Point(478, 60);
        lblVolumeValue.Name = "lblVolumeValue";
        lblVolumeValue.Size = new Size(62, 34);
        lblVolumeValue.Tag = "accent";
        lblVolumeValue.Text = "%60";
        lblVolumeValue.TextAlign = ContentAlignment.MiddleRight;
        // 
        // sliderVolume
        // 
        sliderVolume.AccessibleName = "Ses seviyesi";
        sliderVolume.Location = new Point(148, 61);
        sliderVolume.Name = "sliderVolume";
        sliderVolume.Size = new Size(322, 32);
        sliderVolume.TabIndex = 0;
        sliderVolume.ValueChanged += sliderVolume_ValueChanged;
        // 
        // switchMusic
        // 
        switchMusic.Location = new Point(24, 104);
        switchMusic.Name = "switchMusic";
        switchMusic.Size = new Size(516, 36);
        switchMusic.TabIndex = 1;
        switchMusic.Text = "Müzik";
        switchMusic.CheckedChanged += switchMusic_CheckedChanged;
        // 
        // switchNotifications
        // 
        switchNotifications.Location = new Point(24, 144);
        switchNotifications.Name = "switchNotifications";
        switchNotifications.Size = new Size(516, 36);
        switchNotifications.TabIndex = 2;
        switchNotifications.Text = "Bildirimler (yeni başarım ve son 5 saniye uyarısı)";
        // 
        // btnTest
        // 
        btnTest.ButtonStyle = NeonButtonStyle.Secondary;
        btnTest.Glyph = "\uE768";
        btnTest.Location = new Point(20, 188);
        btnTest.Name = "btnTest";
        btnTest.Size = new Size(180, 48);
        btnTest.TabIndex = 3;
        btnTest.Text = "Sesi Dene";
        btnTest.Click += btnTest_Click;
        // 
        // pnlTheme
        // 
        pnlTheme.Controls.Add(lblThemeTitle);
        pnlTheme.Controls.Add(lblThemeHint);
        pnlTheme.Controls.Add(tblThemes);
        pnlTheme.Location = new Point(28, 326);
        pnlTheme.Name = "pnlTheme";
        pnlTheme.Size = new Size(564, 150);
        pnlTheme.TabIndex = 1;
        // 
        // lblThemeTitle
        // 
        lblThemeTitle.BackColor = Color.Transparent;
        lblThemeTitle.Font = new Font("Segoe UI Semibold", 13F);
        lblThemeTitle.Location = new Point(22, 12);
        lblThemeTitle.Name = "lblThemeTitle";
        lblThemeTitle.Size = new Size(320, 32);
        lblThemeTitle.Text = "Tema";
        // 
        // lblThemeHint
        // 
        lblThemeHint.BackColor = Color.Transparent;
        lblThemeHint.Location = new Point(24, 44);
        lblThemeHint.Name = "lblThemeHint";
        lblThemeHint.Size = new Size(516, 26);
        lblThemeHint.Tag = "muted";
        lblThemeHint.Text = "Bir temaya tıklayınca renkler hemen ön izlenir.";
        // 
        // tblThemes
        // 
        tblThemes.BackColor = Color.Transparent;
        tblThemes.ColumnCount = 3;
        tblThemes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        tblThemes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        tblThemes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        tblThemes.Location = new Point(16, 76);
        tblThemes.Name = "tblThemes";
        tblThemes.RowCount = 1;
        tblThemes.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblThemes.Size = new Size(532, 60);
        tblThemes.TabIndex = 0;
        // 
        // btnCancel
        // 
        btnCancel.ButtonStyle = NeonButtonStyle.Secondary;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(228, 488);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(180, 54);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Vazgeç";
        // 
        // btnSave
        // 
        btnSave.Glyph = "\uE73E";
        btnSave.Location = new Point(412, 488);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(184, 54);
        btnSave.TabIndex = 2;
        btnSave.Text = "Kaydet";
        btnSave.Click += btnSave_Click;
        // 
        // SettingsForm
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 190;
        CancelButton = btnCancel;
        ClientSize = new Size(620, 558);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        Controls.Add(pnlTheme);
        Controls.Add(pnlSound);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SettingsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ayarlar";
        FormClosed += SettingsForm_FormClosed;
        pnlSound.ResumeLayout(false);
        pnlTheme.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private GlassPanel pnlSound;
    private Label lblSoundTitle;
    private Label lblVolume;
    private Label lblVolumeValue;
    private NeonSlider sliderVolume;
    private NeonSwitch switchMusic;
    private NeonSwitch switchNotifications;
    private NeonButton btnTest;
    private GlassPanel pnlTheme;
    private Label lblThemeTitle;
    private Label lblThemeHint;
    private TableLayoutPanel tblThemes;
    private NeonButton btnCancel;
    private NeonButton btnSave;
}
