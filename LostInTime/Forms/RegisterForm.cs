using LostInTime.Helpers;
using LostInTime.Services;

namespace LostInTime.Forms;

/// <summary>FORM 2 - Kayıt ekranı. Denetimlerin tamamı AuthenticationService.Register içindedir.</summary>
public partial class RegisterForm : BaseForm
{
    private readonly AuthenticationService _authenticationService = new();

    public RegisterForm()
    {
        InitializeComponent();
        picLogo.Image = ImageHelper.Get("Icons/Logo.png");
        picRobot.Image = ImageHelper.Get("Characters/Happy.png");
    }

    private void RegisterForm_Shown(object sender, EventArgs e) => txtUsername.FocusInput();

    private void btnRegister_Click(object sender, EventArgs e)
    {
        try
        {
            string? error = _authenticationService.Register(
                txtUsername.Text, txtEmail.Text, txtPassword.Text, txtPasswordRepeat.Text);
            if (error is not null)
            {
                lblMessage.Text = error;
                return;
            }

            string username = txtUsername.Text.Trim();
            MessageForm.ShowInfo(this, "Hoş geldin!",
                $"{username}, kaydın başarıyla tamamlandı. Giriş yaparak maceraya başlayabilirsin.");
            NavigateTo(new LoginForm(username));
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Kayıt yapılamadı: " + ex.Message;
        }
    }

    private void btnBack_Click(object sender, EventArgs e) => NavigateTo(new LoginForm());
}
