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
    public static bool Ask(IWin32Window owner, string title, string message, string confirmText, string cancelText) =>
        Choose(owner, title, message, confirmText, cancelText) == true;

    /// <summary>
    /// İki butonu da bir seçim olan soru: ilk buton true, ikinci buton false döndürür.
    /// Pencere X veya Esc ile kapatılırsa hiçbiri seçilmemiştir ve null döner.
    /// </summary>
    public static bool? Choose(IWin32Window owner, string title, string message, string firstText, string secondText)
    {
        using var form = new MessageForm(title, message, firstText, secondText);
        return form.ShowDialog(owner) switch
        {
            DialogResult.OK => true,
            DialogResult.No => false,
            _ => null
        };
    }

    /// <summary>Esc, X tuşu gibi davranır: seçim yapılmadan pencere kapanır.</summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessDialogKey(keyData);
        DialogResult = DialogResult.Cancel;
        return true;
    }
}
