using System.Drawing.Drawing2D;
using LostInTime.Helpers;

namespace LostInTime.Scenes;

/// <summary>Sahnenin üzerine çizilen küçük efektler: ışık tanecikleri ve yükselen puan yazıları.</summary>
public class SceneEffects
{
    private class Particle
    {
        public Point3 Position;
        public Point3 Velocity;
        public Color Color;
        public double Age, Life, Size;
    }

    private class FloatingText
    {
        public required string Text;
        public required Point3 Position;
        public required Color Color;
        public double Age;
    }

    private const double TextLife = 1.8;

    private readonly Random _random = new();
    private readonly List<Particle> _particles = new();
    private readonly List<FloatingText> _texts = new();

    /// <summary>Verilen noktadan etrafa ışık tanecikleri saçar.</summary>
    public void Sparkle(Point3 position, Color color, int count = 18, double speed = 1.6)
    {
        for (int i = 0; i < count; i++)
        {
            double angle = _random.NextDouble() * Math.PI * 2, strength = speed * (0.35 + 0.65 * _random.NextDouble());
            _particles.Add(new Particle
            {
                Position = position,
                Velocity = new Point3(Math.Cos(angle) * strength, Math.Sin(angle) * strength, 1.0 + 1.6 * _random.NextDouble()),
                Color = _random.Next(3) == 0 ? Color.White : color,
                Life = 0.6 + 0.6 * _random.NextDouble(),
                Size = 0.035 + 0.045 * _random.NextDouble()
            });
        }
    }

    public void ShowText(string text, Point3 position, Color color) =>
        _texts.Add(new FloatingText { Text = text, Position = position, Color = color });

    public void Update(double seconds)
    {
        foreach (Particle p in _particles)
        {
            p.Age += seconds;
            p.Position += new Point3(p.Velocity.X * seconds, p.Velocity.Y * seconds, p.Velocity.Z * seconds);
            p.Velocity -= new Point3(0, 0, 3.4 * seconds); // yerçekimi
        }
        foreach (FloatingText text in _texts)
            text.Age += seconds;
        _particles.RemoveAll(p => p.Age >= p.Life);
        _texts.RemoveAll(t => t.Age >= TextLife);
    }

    public void Draw(Graphics g, IsoCamera camera, float uiScale)
    {
        foreach (Particle p in _particles)
        {
            double life = 1 - p.Age / p.Life;
            PointF center = camera.ToScreen(p.Position);
            float radius = (float)(p.Size * camera.Scale * life);
            using var halo = new SolidBrush(Color.FromArgb((int)(70 * life), p.Color));
            using var core = new SolidBrush(Color.FromArgb((int)(255 * life), p.Color));
            g.FillEllipse(halo, center.X - radius * 2.4f, center.Y - radius * 2.4f, radius * 4.8f, radius * 4.8f);
            g.FillEllipse(core, center.X - radius, center.Y - radius, radius * 2, radius * 2);
        }

        using var family = new FontFamily("Segoe UI Black");
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        foreach (FloatingText text in _texts)
        {
            double t = text.Age / TextLife;
            int alpha = (int)(255 * Math.Min(1, (1 - t) * 3));
            PointF center = camera.ToScreen(text.Position + new Point3(0, 0, 0.9 * Ease.Out(t)));
            using var path = new GraphicsPath();
            path.AddString(text.Text, family, 0, 25 * uiScale, center, format);
            using var outline = new Pen(Color.FromArgb(alpha, ThemeManager.Background), 5 * uiScale) { LineJoin = LineJoin.Round };
            using var fill = new SolidBrush(Color.FromArgb(alpha, text.Color));
            g.DrawPath(outline, path);
            g.FillPath(fill, path);
        }
    }
}
