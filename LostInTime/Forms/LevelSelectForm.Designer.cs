using LostInTime.Controls;

namespace LostInTime.Forms;

partial class LevelSelectForm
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
        btnBack = new NeonButton();
        lblTitle = new Label();
        lblSubtitle = new Label();
        tblCards = new TableLayoutPanel();
        cardLevel1 = new LevelCard();
        cardLevel2 = new LevelCard();
        cardLevel3 = new LevelCard();
        cardLevel4 = new LevelCard();
        cardLevel5 = new LevelCard();
        tblCards.SuspendLayout();
        SuspendLayout();
        // 
        // btnBack
        // 
        btnBack.ButtonStyle = NeonButtonStyle.Secondary;
        btnBack.Glyph = "\uE72B";
        btnBack.Location = new Point(28, 24);
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(160, 52);
        btnBack.TabIndex = 10;
        btnBack.Text = "Ana Menü";
        btnBack.Click += btnBack_Click;
        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.BackColor = Color.Transparent;
        lblTitle.Font = new Font("Segoe UI Semibold", 24F);
        lblTitle.Location = new Point(206, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(940, 48);
        lblTitle.Text = "Zaman Dünyaları";
        // 
        // lblSubtitle
        // 
        lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.AutoEllipsis = true;
        lblSubtitle.BackColor = Color.Transparent;
        lblSubtitle.Font = new Font("Segoe UI", 10.5F);
        lblSubtitle.Location = new Point(210, 62);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(936, 26);
        lblSubtitle.Text = "";
        lblSubtitle.UseMnemonic = false;
        // 
        // tblCards
        // 
        tblCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tblCards.BackColor = Color.Transparent;
        tblCards.ColumnCount = 5;
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tblCards.Controls.Add(cardLevel1, 0, 0);
        tblCards.Controls.Add(cardLevel2, 1, 0);
        tblCards.Controls.Add(cardLevel3, 2, 0);
        tblCards.Controls.Add(cardLevel4, 3, 0);
        tblCards.Controls.Add(cardLevel5, 4, 0);
        tblCards.Location = new Point(16, 100);
        tblCards.Name = "tblCards";
        tblCards.RowCount = 1;
        tblCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblCards.Size = new Size(1148, 526);
        tblCards.TabIndex = 0;
        // 
        // cardLevel1
        // 
        cardLevel1.Dock = DockStyle.Fill;
        cardLevel1.Margin = new Padding(6, 4, 6, 4);
        cardLevel1.Name = "cardLevel1";
        cardLevel1.TabIndex = 0;
        cardLevel1.PlayClicked += LevelCard_PlayClicked;
        // 
        // cardLevel2
        // 
        cardLevel2.Dock = DockStyle.Fill;
        cardLevel2.Margin = new Padding(6, 4, 6, 4);
        cardLevel2.Name = "cardLevel2";
        cardLevel2.TabIndex = 1;
        cardLevel2.PlayClicked += LevelCard_PlayClicked;
        // 
        // cardLevel3
        // 
        cardLevel3.Dock = DockStyle.Fill;
        cardLevel3.Margin = new Padding(6, 4, 6, 4);
        cardLevel3.Name = "cardLevel3";
        cardLevel3.TabIndex = 2;
        cardLevel3.PlayClicked += LevelCard_PlayClicked;
        // 
        // cardLevel4
        // 
        cardLevel4.Dock = DockStyle.Fill;
        cardLevel4.Margin = new Padding(6, 4, 6, 4);
        cardLevel4.Name = "cardLevel4";
        cardLevel4.TabIndex = 3;
        cardLevel4.PlayClicked += LevelCard_PlayClicked;
        // 
        // cardLevel5
        // 
        cardLevel5.Dock = DockStyle.Fill;
        cardLevel5.Margin = new Padding(6, 4, 6, 4);
        cardLevel5.Name = "cardLevel5";
        cardLevel5.TabIndex = 4;
        cardLevel5.PlayClicked += LevelCard_PlayClicked;
        // 
        // LevelSelectForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackgroundShade = 130;
        ClientSize = new Size(1180, 640);
        Controls.Add(tblCards);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Controls.Add(btnBack);
        MinimumSize = new Size(1196, 679);
        Name = "LevelSelectForm";
        Text = "LOST IN TIME - Seviye Seç";
        Load += LevelSelectForm_Load;
        tblCards.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private NeonButton btnBack;
    private Label lblTitle;
    private Label lblSubtitle;
    private TableLayoutPanel tblCards;
    private LevelCard cardLevel1;
    private LevelCard cardLevel2;
    private LevelCard cardLevel3;
    private LevelCard cardLevel4;
    private LevelCard cardLevel5;
}
