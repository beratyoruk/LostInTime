using LostInTime.Controls;

namespace LostInTime.Forms;

partial class HelpForm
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
        btnHowToPlay = new NeonButton();
        btnAbout = new NeonButton();
        picRobot = new FloatingPictureBox();
        pnlContent = new GlassPanel();
        lblContent = new Label();
        btnClose = new NeonButton();
        ((System.ComponentModel.ISupportInitialize)picRobot).BeginInit();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 20F);
        lblTitle.Location = new Point(262, 16);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(500, 44);
        lblTitle.Text = "Nasıl Oynanır";
        // 
        // btnHowToPlay
        // 
        btnHowToPlay.Glyph = "\uE897";
        btnHowToPlay.Location = new Point(20, 310);
        btnHowToPlay.Name = "btnHowToPlay";
        btnHowToPlay.Size = new Size(224, 52);
        btnHowToPlay.TabIndex = 1;
        btnHowToPlay.Text = "Nasıl Oynanır";
        btnHowToPlay.Click += btnHowToPlay_Click;
        // 
        // btnAbout
        // 
        btnAbout.ButtonStyle = NeonButtonStyle.Secondary;
        btnAbout.Glyph = "\uE735";
        btnAbout.Location = new Point(20, 366);
        btnAbout.Name = "btnAbout";
        btnAbout.Size = new Size(224, 52);
        btnAbout.TabIndex = 2;
        btnAbout.Text = "Hakkında";
        btnAbout.Click += btnAbout_Click;
        // 
        // picRobot
        // 
        picRobot.Location = new Point(14, 60);
        picRobot.Name = "picRobot";
        picRobot.Size = new Size(236, 240);
        picRobot.TabStop = false;
        // 
        // pnlContent
        // 
        pnlContent.Controls.Add(lblContent);
        pnlContent.Location = new Point(262, 68);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24, 20, 20, 16);
        pnlContent.Size = new Size(530, 408);
        // 
        // lblContent
        // 
        lblContent.BackColor = Color.Transparent;
        lblContent.Dock = DockStyle.Fill;
        lblContent.Font = new Font("Segoe UI", 10.5F);
        lblContent.Name = "lblContent";
        lblContent.Text = "";
        lblContent.UseMnemonic = false;
        // 
        // btnClose
        // 
        btnClose.ButtonStyle = NeonButtonStyle.Secondary;
        btnClose.DialogResult = DialogResult.OK;
        btnClose.Location = new Point(20, 422);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(224, 52);
        btnClose.TabIndex = 0;
        btnClose.Text = "Kapat";
        // 
        // HelpForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 180;
        CancelButton = btnClose;
        ClientSize = new Size(812, 496);
        Controls.Add(btnClose);
        Controls.Add(pnlContent);
        Controls.Add(picRobot);
        Controls.Add(btnAbout);
        Controls.Add(btnHowToPlay);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "HelpForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Yardım";
        ((System.ComponentModel.ISupportInitialize)picRobot).EndInit();
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblTitle;
    private NeonButton btnHowToPlay;
    private NeonButton btnAbout;
    private FloatingPictureBox picRobot;
    private GlassPanel pnlContent;
    private Label lblContent;
    private NeonButton btnClose;
}
