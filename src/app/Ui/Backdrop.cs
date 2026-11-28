using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ZachFreeOrbs
{
    internal sealed class Backdrop
    {
        private sealed class Ember
        {
            public float X;
            public float Y;
            public float Speed;
            public float Size;
            public float Drift;
            public float Alpha;
        }

        private readonly Ember[] _embers;
        private readonly Random _random = new Random();
        private float _phase;
        private Point _pointer = new Point(-9999, -9999);

        public Backdrop()
        {
            _embers = new Ember[34];
            for (int i = 0; i < _embers.Length; i++)
            {
                _embers[i] = new Ember
                {
                    X = (float)_random.NextDouble(),
                    Y = (float)_random.NextDouble(),
                    Speed = 0.0004f + (float)_random.NextDouble() * 0.0016f,
                    Size = 1.2f + (float)_random.NextDouble() * 2.6f,
                    Drift = (float)(_random.NextDouble() - 0.5) * 0.0007f,
                    Alpha = 0.14f + (float)_random.NextDouble() * 0.46f
                };
            }
        }

        public void SetPointer(Point point)
        {
            _pointer = point;
        }

        public void Advance(float delta)
        {
            _phase += delta;
            foreach (Ember ember in _embers)
            {
                ember.Y -= ember.Speed * delta * 60f;
                ember.X += ember.Drift * delta * 60f;
                if (ember.Y < -0.06f)
                {
                    ember.Y = 1.06f;
                    ember.X = (float)_random.NextDouble();
                }
                if (ember.X < -0.06f) ember.X = 1.06f;
                if (ember.X > 1.06f) ember.X = -0.06f;
            }
        }

        public void Paint(Graphics g, Rectangle bounds)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;
            try
            {
                using (LinearGradientBrush baseBrush = new LinearGradientBrush(
                    bounds, Color.FromArgb(11, 7, 9), Color.FromArgb(3, 2, 3), 90f))
                {
                    g.FillRectangle(baseBrush, bounds);
                }

                DrawSweep(g, bounds);
                DrawGlow(g, bounds, new PointF(0.10f, 0.06f), 0.46f, Color.FromArgb(96, Theme.Accent), 0.55f);
                DrawGlow(g, bounds, new PointF(0.94f, 0.90f), 0.38f, Color.FromArgb(74, Theme.Accent3), 1.35f);

                using (Pen line = new Pen(Color.FromArgb(13, 255, 70, 70), 1f))
                {
                    for (int x = 0; x < bounds.Width; x += 72) g.DrawLine(line, x, 0, x, bounds.Height);
                    for (int y = 0; y < bounds.Height; y += 72) g.DrawLine(line, 0, y, bounds.Width, y);
                }

                using (SolidBrush emberBrush = new SolidBrush(Color.FromArgb(120, 255, 110, 70)))
                {
                    foreach (Ember ember in _embers)
                    {
                        emberBrush.Color = Color.FromArgb((int)(ember.Alpha * 255), 255, 108, 66);
                        g.FillEllipse(emberBrush,
                            ember.X * bounds.Width,
                            ember.Y * bounds.Height,
                            ember.Size,
                            ember.Size);
                    }
                }

                DrawPointer(g, bounds);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(
                        bounds.X - bounds.Width * 0.2f,
                        bounds.Y - bounds.Height * 0.6f,
                        bounds.Width * 1.4f,
                        bounds.Height * 1.7f);
                    using (PathGradientBrush brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(0, 0, 0, 0);
                        brush.SurroundColors = new[] { Color.FromArgb(205, 2, 1, 2) };
                        g.FillRectangle(brush, bounds);
                    }
                }
            }
            catch
            {
            }
        }

        private void DrawSweep(Graphics g, Rectangle bounds)
        {
            GraphicsState state = g.Save();
            try
            {
                g.TranslateTransform(bounds.Width * 0.5f, bounds.Height * 0.5f);
                g.RotateTransform(20f + (float)Math.Sin(_phase * 0.15f) * 7f);

                int width = Math.Max(60, (int)(bounds.Width * 0.30f));
                int height = (int)(Math.Max(bounds.Width, bounds.Height) * 2.4f);
                int offset = (int)(Math.Sin(_phase * 0.2f) * bounds.Width * 0.65f);
                Rectangle band = new Rectangle(offset - width / 2, -height / 2, width, height);

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    band, Color.FromArgb(0, 255, 50, 70), Color.FromArgb(0, 255, 50, 70), 0f))
                {
                    ColorBlend blend = new ColorBlend(3)
                    {
                        Colors = new[]
                        {
                            Color.FromArgb(0, 255, 50, 70),
                            Color.FromArgb(30, 255, 50, 70),
                            Color.FromArgb(0, 255, 50, 70)
                        },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    brush.InterpolationColors = blend;
                    g.FillRectangle(brush, band);
                }
            }
            finally
            {
                g.Restore(state);
            }
        }

        private void DrawGlow(Graphics g, Rectangle bounds, PointF anchor, float radius, Color color, float speed)
        {
            float pulse = 0.88f + 0.12f * (float)Math.Sin(_phase * speed);
            float width = bounds.Width * radius * pulse;
            float height = bounds.Height * radius * pulse;
            RectangleF area = new RectangleF(
                bounds.Width * anchor.X - width / 2f,
                bounds.Height * anchor.Y - height / 2f,
                width,
                height);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(area);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = color;
                    brush.SurroundColors = new[] { Color.FromArgb(0, color) };
                    g.FillPath(brush, path);
                }
            }
        }

        private void DrawPointer(Graphics g, Rectangle bounds)
        {
            if (_pointer.X < -1000) return;
            float size = 320f;
            RectangleF area = new RectangleF(_pointer.X - size / 2f, _pointer.Y - size / 2f, size, size);
            if (!area.IntersectsWith(bounds)) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(area);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(38, Theme.Accent);
                    brush.SurroundColors = new[] { Color.FromArgb(0, Theme.Accent) };
                    g.FillPath(brush, path);
                }
            }
        }
    }
}
