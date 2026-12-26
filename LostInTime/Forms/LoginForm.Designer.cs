using LostInTime.Controls;

namespace LostInTime.Forms;

partial class LoginForm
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
        lblHint = new Label();
        txtUsername = new NeonTextBox();
        txtPassword = new NeonTextBox();
        lblMessage = new Label();
        btnLogin = new NeonButton();
        lblNoAccount = new Label();
        btnRegister = new NeonButton();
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
        lblSubtitle.Text = "Zamanın İçinde Kaybolan";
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
        pnlCard.Controls.Add(lblHint);
        pnlCard.Controls.Add(txtUsername);
        pnlCard.Controls.Add(txtPassword);
        pnlCard.Controls.Add(lblMessage);
        pnlCard.Controls.Add(btnLogin);
        pnlCard.Controls.Add(lblNoAccount);
        pnlCard.Controls.Add(btnRegister);
        pnlCard.Location = new Point(676, 74);
        pnlCard.Name = "pnlCard";
        pnlCard.Size = new Size(430, 492);
        pnlCard.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 22F);
        lblTitle.Location = new Point(36, 34);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(358, 46);
        lblTitle.Text = "Giriş Yap";
        // 
        // lblHint
        // 
        lblHint.BackColor = Color.Transparent;
        lblHint.Location = new Point(39, 82);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(355, 26);
        lblHint.Tag = "muted";
        lblHint.Text = "Zaman makinesi seni bekliyor.";
        // 
        // txtUsername
        // 
        txtUsername.Glyph = "\uE77B";
        txtUsername.Location = new Point(40, 128);
        txtUsername.MaxLength = 20;
        txtUsername.Name = "txtUsername";
        txtUsername.Placeholder = "Kullanıcı adı";
        txtUsername.Size = new Size(350, 48);
        txtUsername.TabIndex = 0;
        // 
        // txtPassword
        // 
        txtPassword.Glyph = "\uE72E";
        txtPassword.IsPassword = true;
        txtPassword.Location = new Point(40, 190);
        txtPassword.MaxLength = 100;
        txtPassword.Name = "txtPassword";
        txtPassword.Placeholder = "Şifre";
        txtPassword.Size = new Size(350, 48);
        txtPassword.TabIndex = 1;
        // 
        // lblMessage
        // 
        lblMessage.BackColor = Color.Transparent;
        lblMessage.Location = new Point(40, 246);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(350, 44);
        lblMessage.Tag = "error";
        lblMessage.Text = "";
        lblMessage.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // btnLogin
        // 
        btnLogin.Glyph = "\uE72A";
        btnLogin.Location = new Point(36, 296);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(358, 56);
        btnLogin.TabIndex = 2;
        btnLogin.Text = "Giriş Yap";
        btnLogin.Click += btnLogin_Click;
        // 
        // lblNoAccount
        // 
        lblNoAccount.BackColor = Color.Transparent;
        lblNoAccount.Location = new Point(40, 368);
        lblNoAccount.Name = "lblNoAccount";
        lblNoAccount.Size = new Size(350, 26);
        lblNoAccount.Tag = "muted";
        lblNoAccount.Text = "Henüz hesabın yok mu?";
        lblNoAccount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnRegister
        // 
        btnRegister.ButtonStyle = NeonButtonStyle.Secondary;
        btnRegister.Location = new Point(36, 398);
        btnRegister.Name = "btnRegister";
        btnRegister.Size = new Size(358, 54);
        btnRegister.TabIndex = 3;
        btnRegister.Text = "Kayıt Ol";
        btnRegister.Click += btnRegister_Click;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 70;
        ClientSize = new Size(1180, 640);
        Controls.Add(pnlCard);
        Controls.Add(picRobot);
        Controls.Add(lblSubtitle);
        Controls.Add(picLogo);
        MinimumSize = new Size(1196, 679);
        Name = "LoginForm";
        Text = "LOST IN TIME - Giriş";
        Shown += LoginForm_Shown;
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
    private Label lblHint;
    private NeonTextBox txtUsername;
    private NeonTextBox txtPassword;
    private Label lblMessage;
    private NeonButton btnLogin;
    private Label lblNoAccount;
    private NeonButton btnRegister;
}
