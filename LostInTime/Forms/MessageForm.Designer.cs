using LostInTime.Controls;

namespace LostInTime.Forms;

partial class MessageForm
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
        picCharacter = new FloatingPictureBox();
        lblTitle = new Label();
        lblMessage = new Label();
        btnConfirm = new NeonButton();
        btnCancel = new NeonButton();
        ((System.ComponentModel.ISupportInitialize)picCharacter).BeginInit();
        SuspendLayout();
        //
        // picCharacter
        //
        picCharacter.FloatDistance = 6;
        picCharacter.Location = new Point(16, 28);
        picCharacter.Name = "picCharacter";
        picCharacter.Size = new Size(150, 170);
        picCharacter.TabStop = false;
        //
        // lblTitle
        //
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 16F);
        lblTitle.Location = new Point(176, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(340, 36);
        lblTitle.Text = "Başlık";
        //
        // lblMessage
        //
        lblMessage.BackColor = Color.Transparent;
        lblMessage.Font = new Font("Segoe UI", 10.5F);
        lblMessage.Location = new Point(178, 66);
        lblMessage.Name = "lblMessage";
        lblMessage.Size = new Size(338, 104);
        lblMessage.Text = "Mesaj";
        lblMessage.UseMnemonic = false;
        //
        // btnConfirm
        //
        btnConfirm.DialogResult = DialogResult.OK;
        btnConfirm.Location = new Point(348, 180);
        btnConfirm.Name = "btnConfirm";
        btnConfirm.Size = new Size(170, 50);
        btnConfirm.TabIndex = 0;
        btnConfirm.Text = "Tamam";
        //
        // btnCancel
        //
        btnCancel.ButtonStyle = NeonButtonStyle.Secondary;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(176, 180);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(170, 50);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Vazgeç";
        //
        // MessageForm
        //
        AcceptButton = btnConfirm;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 200;
        CancelButton = btnCancel;
        ClientSize = new Size(536, 248);
        Controls.Add(btnCancel);
        Controls.Add(btnConfirm);
        Controls.Add(lblMessage);
        Controls.Add(lblTitle);
        Controls.Add(picCharacter);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "MessageForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Mesaj";
        ((System.ComponentModel.ISupportInitialize)picCharacter).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private FloatingPictureBox picCharacter;
    private Label lblTitle;
    private Label lblMessage;
    private NeonButton btnConfirm;
    private NeonButton btnCancel;
}
