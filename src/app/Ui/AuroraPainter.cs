using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ZachFreeOrbs
{
    internal sealed class AuroraPainter
    {
        private float _phase;

        public void Advance(float delta)
        {
            _phase += delta;
            if (_phase > 3600f) _phase -= 3600f;
        }

        public void Paint(Graphics g, Rectangle bounds)
        {
            using (SolidBrush background = new SolidBrush(Theme.BgDeep))
            {
                g.FillRectangle(background, bounds);
            }

            DrawBlob(g, bounds, Theme.Accent, 0.42f, 0.22f, 0.30f, 0.85f, 0f);
            DrawBlob(g, bounds, Theme.Accent2, 0.78f, 0.82f, 0.34f, 0.95f, 2.1f);
            DrawBlob(g, bounds, Theme.Accent3, 0.55f, 0.52f, 0.22f, 1.6f, 4.3f);

            using (Pen pen = new Pen(Color.FromArgb(9, 255, 255, 255), 1f))
            {
                int step = 64;
                for (int x = 0; x < bounds.Width; x += step) g.DrawLine(pen, x, 0, x, bounds.Height);
                for (int y = 0; y < bounds.Height; y += step) g.DrawLine(pen, 0, y, bounds.Width, y);
            }

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(bounds.X - bounds.Width * 0.2f, bounds.Y - bounds.Height * 0.55f, bounds.Width * 1.4f, bounds.Height * 1.6f);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(0, 0, 0, 0);
                    brush.SurroundColors = new[] { Color.FromArgb(190, 3, 3, 6) };
                    g.FillRectangle(brush, bounds);
                }
            }
        }

        private void DrawBlob(Graphics g, Rectangle bounds, Color color, float cx, float cy, float radius, float speed, float offset)
        {
            float angle = _phase * speed + offset;
            float x = bounds.Width * (cx + 0.09f * (float)Math.Sin(angle)) - bounds.Width * radius;
            float y = bounds.Height * (cy + 0.07f * (float)Math.Cos(angle * 0.8f)) - bounds.Height * radius;
            RectangleF area = new RectangleF(x, y, bounds.Width * radius * 2f, bounds.Height * radius * 2f);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(area);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(86, color);
                    brush.SurroundColors = new[] { Color.FromArgb(0, color) };
                    g.FillPath(brush, path);
                }
            }
        }
    }
}
