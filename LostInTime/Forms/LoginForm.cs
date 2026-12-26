using LostInTime.Helpers;
using LostInTime.Models;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>FORM 1 - Giriş ekranı. Başarılı girişte User nesnesini MainMenuForm'a aktarır.</summary>
public partial class LoginForm : BaseForm
{
    private readonly AuthenticationService _authenticationService = new();

    public LoginForm() : this("") { }

    /// <param name="username">Kayıttan dönülüyorsa yeni kullanıcı adı hazır yazılı gelir.</param>
    public LoginForm(string username)
    {
        InitializeComponent();
        picLogo.Image = ImageHelper.Get("Icons/Logo.png");
        picRobot.Image = ImageHelper.Get("Characters/Idle.png");
        txtUsername.Text = username;
        if (username != "")
        {
            lblMessage.Tag = "success";
            lblMessage.Text = "Kaydın tamamlandı! Şimdi giriş yapabilirsin.";
        }
    }

    private void LoginForm_Shown(object sender, EventArgs e)
    {
        if (txtUsername.Text == "")
            txtUsername.FocusInput();
        else
            txtPassword.FocusInput();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
        {
            ShowError("Kullanıcı adını ve şifreni gir.");
            return;
        }

        try
        {
            User? user = _authenticationService.Login(txtUsername.Text, txtPassword.Text);
            if (user is null)
            {
                ShowError("Kullanıcı adı veya şifre hatalı.");
                txtPassword.Text = "";
                txtPassword.FocusInput();
                return;
            }
            NavigateTo(new MainMenuForm(user)); // giriş yapan kullanıcı sonraki forma aktarılıyor
        }
        catch (Exception ex)
        {
            ShowError("Giriş yapılamadı: " + ex.Message);
        }
    }

    private void btnRegister_Click(object sender, EventArgs e) => NavigateTo(new RegisterForm());

    private void ShowError(string message)
    {
        lblMessage.ForeColor = ThemeManager.Danger;
        lblMessage.Text = message;
    }
}
