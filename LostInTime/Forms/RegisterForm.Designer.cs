using LostInTime.Controls;

namespace LostInTime.Forms;

partial class RegisterForm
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
        picLogo = new PictureBox();
        lblSubtitle = new Label();
        picRobot = new FloatingPictureBox();
        pnlCard = new GlassPanel();
        lblTitle = new Label();
        txtUsername = new NeonTextBox();
        txtEmail = new NeonTextBox();
        txtPassword = new NeonTextBox();
        txtPasswordRepeat = new NeonTextBox();
        lblMessage = new Label();
        btnRegister = new NeonButton();
        btnBack = new NeonButton();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picRobot).BeginInit();
        pnlCard.SuspendLayout();
        SuspendLayout();
        // 
        // picLogo
        // 
        picLogo.Anchor = AnchorStyles.None;
        picLogo.BackColor = Color.Transparent;
        picLogo.Location = new Point(56, 36);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(540, 150);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabStop = false;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Anchor = AnchorStyles.None;
        lblSubtitle.BackColor = Color.Transparent;
        lblSubtitle.Font = new Font("Segoe UI", 15F);
        lblSubtitle.Location = new Point(56, 186);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(540, 34);
        lblSubtitle.Text = "Tik'in yolculuğuna katıl!";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // picRobot
        // 
        picRobot.Anchor = AnchorStyles.None;
        picRobot.FloatDistance = 14;
        picRobot.Location = new Point(126, 220);
        picRobot.Name = "picRobot";
        picRobot.Size = new Size(400, 400);
        picRobot.TabStop = false;
        // 
        // pnlCard
        // 
        pnlCard.Anchor = AnchorStyles.None;
        pnlCard.Controls.Add(lblTitle);
        pnlCard.Controls.Add(txtUsername);
        pnlCard.Controls.Add(txtEmail);
        pnlCard.Controls.Add(txtPassword);
        pnlCard.Controls.Add(txtPasswordRepeat);
        pnlCard.Controls.Add(lblMessage);
        pnlCard.Controls.Add(btnRegister);
        pnlCard.Controls.Add(btnBack);
        pnlCard.Location = new Point(676, 46);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(430, 548);
        pnlCard.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 22F);
        lblTitle.Location = new Point(36, 28);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(358, 46);
        lblTitle.Text = "Kayıt Ol";
        // 
        // txtUsername
        // 
        txtUsername.Glyph = "\uE77B";
        txtUsername.Location = new Point(40, 92);
        txtUsername.MaxLength = 20;
        txtUsername.Name = "txtUsername";
        txtUsername.Placeholder = "Kullanıcı adı";
        txtUsername.Size = new Size(350, 48);
        txtUsername.TabIndex = 0;
        // 
        // txtEmail
        // 
        txtEmail.Glyph = "\uE715";
        txtEmail.Location = new Point(40, 152);
        txtEmail.MaxLength = 100;
        txtEmail.Name = "txtEmail";
        txtEmail.Placeholder = "E-posta";
        txtEmail.Size = new Size(350, 48);
        txtEmail.TabIndex = 1;
        // 
        // txtPassword
        // 
        txtPassword.Glyph = "\uE72E";
        txtPassword.IsPassword = true;
        txtPassword.Location = new Point(40, 212);
        txtPassword.MaxLength = 100;
        txtPassword.Name = "txtPassword";
        txtPassword.Placeholder = "Şifre (en az 8 karakter)";
        txtPassword.Size = new Size(350, 48);
        txtPassword.TabIndex = 2;
        // 
        // txtPasswordRepeat
        // 
        txtPasswordRepeat.Glyph = "\uE72E";
        txtPasswordRepeat.IsPassword = true;
        txtPasswordRepeat.Location = new Point(40, 272);
        txtPasswordRepeat.MaxLength = 100;
        txtPasswordRepeat.Name = "txtPasswordRepeat";
        txtPasswordRepeat.Placeholder = "Şifre tekrar";
        txtPasswordRepeat.Size = new Size(350, 48);
        txtPasswordRepeat.TabIndex = 3;
        // 
        // lblMessage
        // 
        lblMessage.BackColor = Color.Transparent;
        lblMessage.Location = new Point(40, 328);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(350, 46);
        lblMessage.Tag = "error";
        lblMessage.Text = "";
        lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnRegister
        // 
        btnRegister.Glyph = "\uE73E";
        btnRegister.Location = new Point(36, 382);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(358, 56);
        btnRegister.TabIndex = 4;
        btnRegister.Text = "Kayıt Ol";
        btnRegister.Click += btnRegister_Click;
        // 
        // btnBack
        // 
        btnBack.ButtonStyle = NeonButtonStyle.Secondary;
        btnBack.Glyph = "\uE72B";
        btnBack.Location = new Point(36, 452);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(358, 54);
        btnBack.TabIndex = 5;
        btnBack.Text = "Giriş Ekranına Dön";
        btnBack.Click += btnBack_Click;
        // 
        // RegisterForm
        // 
        AcceptButton = btnRegister;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 70;
        ClientSize = new Size(1180, 640);
        Controls.Add(pnlCard);
        Controls.Add(picRobot);
        Controls.Add(lblSubtitle);
        Controls.Add(picLogo);
        MinimumSize = new Size(1196, 679);
        Name = "RegisterForm";
        Text = "LOST IN TIME - Kayıt";
        Shown += RegisterForm_Shown;
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ((System.ComponentModel.ISupportInitialize)picRobot).EndInit();
        pnlCard.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private PictureBox picLogo;
    private Label lblSubtitle;
    private FloatingPictureBox picRobot;
    private GlassPanel pnlCard;
    private Label lblTitle;
    private NeonTextBox txtUsername;
    private NeonTextBox txtEmail;
    private NeonTextBox txtPassword;
    private NeonTextBox txtPasswordRepeat;
    private Label lblMessage;
    private NeonButton btnRegister;
    private NeonButton btnBack;
}
