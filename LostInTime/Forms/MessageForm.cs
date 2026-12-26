using LostInTime.Helpers;

namespace LostInTime.Forms;

/// <summary>Oyunun tasarımına uygun mesaj kutusu (standart MessageBox yerine).</summary>
public partial class MessageForm : BaseForm
{
    private MessageForm(string title, string message, string confirmText, string? cancelText)
    {
        InitializeComponent();
        Text = title;
        lblTitle.Text = title;
        lblMessage.Text = message;
        btnConfirm.Text = confirmText;
        picCharacter.Image = ImageHelper.Get("Characters/Thinking.png");

        if (cancelText is null)
        {
            btnCancel.Visible = false;
            btnConfirm.Left = btnCancel.Left;
            btnConfirm.Width = btnConfirm.Width * 2;
        }
        else
        {
            btnCancel.Text = cancelText;
        }
    }

    /// <summary>Tek butonlu bilgi mesajı.</summary>
    public static void ShowInfo(IWin32Window owner, string title, string message)
    {
        using var form = new MessageForm(title, message, "Tamam", null);
        form.ShowDialog(owner);
    }

    /// <summary>İki seçenekli soru. Onay butonuna basılırsa true döner.</summary>
    public static bool Ask(IWin32Window owner, string title, string message, string confirmText, string cancelText)
    {
        using var form = new MessageForm(title, message, confirmText, cancelText);
        return form.ShowDialog(owner) == DialogResult.OK;
    }
}
