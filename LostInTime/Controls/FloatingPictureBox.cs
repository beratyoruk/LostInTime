using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace LostInTime.Controls;

/// <summary>
/// Görseli havada süzülüyormuş gibi yavaşça yukarı aşağı oynatan PictureBox.
/// Robot karakter (Tik) bununla gösterilir.
/// </summary>
public class FloatingPictureBox : PictureBox
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 33 };
    private Bitmap? _scaledImage;   // her karede yeniden ölçeklememek için hazır kopya
    private Image? _scaledSource;
    private double _phase;

    public FloatingPictureBox()
    {
        SizeMode = PictureBoxSizeMode.Zoom;
        BackColor = Color.Transparent;
        _timer.Tick += (_, _) =>
        {
            _phase += 0.07;
            Invalidate();
        };
    }

    /// <summary>Yukarı-aşağı hareketin yüksekliği (piksel). 0 olursa görsel sabit durur.</summary>
    [Category("Lost In Time"), DefaultValue(8)]
    public int FloatDistance { get; set; } = 8;

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        _timer.Enabled = Visible && FloatDistance > 0 && !DesignMode;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Image is null || Width < 20 || Height < 20)
            return;

        PrepareScaledImage();
        int distance = LogicalToDeviceUnits(FloatDistance);
        float offset = (float)(Math.Sin(_phase) * distance / 2);
        e.Graphics.DrawImage(_scaledImage!,
            (Width - _scaledImage!.Width) / 2f, (Height - _scaledImage.Height) / 2f + offset,
            _scaledImage.Width, _scaledImage.Height);
    }

    /// <summary>Görseli, hareket payı bırakıp taşmayacak en büyük boyuta bir kez ölçekler.</summary>
    private void PrepareScaledImage()
    {
        int distance = LogicalToDeviceUnits(FloatDistance);
        double scale = Math.Min((double)Width / Image!.Width, (double)(Height - distance) / Image.Height);
        var size = new Size(Math.Max(1, (int)(Image.Width * scale)), Math.Max(1, (int)(Image.Height * scale)));
        if (_scaledImage?.Size == size && _scaledSource == Image)
            return;

        _scaledImage?.Dispose();
        _scaledImage = new Bitmap(size.Width, size.Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
        _scaledSource = Image;
        using Graphics g = Graphics.FromImage(_scaledImage);
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(Image, 0, 0, size.Width, size.Height);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            _scaledImage?.Dispose();
        }
        base.Dispose(disposing);
    }
}
