using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace ZachFreeOrbs
{
    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(7, 7, 12);
        public static readonly Color BgDeep = Color.FromArgb(4, 4, 8);
        public static readonly Color Surface = Color.FromArgb(28, 255, 255, 255);
        public static readonly Color SurfaceHover = Color.FromArgb(44, 255, 255, 255);
        public static readonly Color SurfaceSolid = Color.FromArgb(18, 18, 26);
        public static readonly Color SurfaceSolidHigh = Color.FromArgb(24, 24, 34);
        public static readonly Color Border = Color.FromArgb(24, 255, 255, 255);
        public static readonly Color BorderStrong = Color.FromArgb(44, 255, 255, 255);
        public static readonly Color Text = Color.FromArgb(242, 241, 247);
        public static readonly Color TextDim = Color.FromArgb(162, 160, 179);
        public static readonly Color TextFaint = Color.FromArgb(108, 106, 125);
        public static readonly Color Accent = Color.FromArgb(124, 92, 255);
        public static readonly Color Accent2 = Color.FromArgb(34, 211, 238);
        public static readonly Color Accent3 = Color.FromArgb(255, 77, 157);
        public static readonly Color Gold = Color.FromArgb(255, 209, 102);
        public static readonly Color Good = Color.FromArgb(74, 222, 128);
        public static readonly Color Bad = Color.FromArgb(255, 107, 129);

        public static readonly Font H1 = Make(17f, FontStyle.Bold);
        public static readonly Font H2 = Make(11f, FontStyle.Bold);
        public static readonly Font H3 = Make(9.5f, FontStyle.Bold);
        public static readonly Font Body = Make(9.75f, FontStyle.Regular);
        public static readonly Font Small = Make(8.5f, FontStyle.Regular);
        public static readonly Font Tiny = Make(7.5f, FontStyle.Regular);
        public static readonly Font Mono = new Font("Consolas", 8f, FontStyle.Regular, GraphicsUnit.Point);
        public static readonly Font MonoBig = new Font("Consolas", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        public static Font Make(float size, FontStyle style)
        {
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);
        }

        public static void Prepare(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }

        public static GraphicsPath Round(RectangleF rect, float radius)
        {
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            GraphicsPath path = new GraphicsPath();
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        public static void FillRound(Graphics g, RectangleF rect, float radius, Color color)
        {
            using (GraphicsPath path = Round(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillPath(brush, path);
            }
        }

        public static void FillRound(Graphics g, RectangleF rect, float radius, Brush brush)
        {
            using (GraphicsPath path = Round(rect, radius))
            {
                g.FillPath(brush, path);
            }
        }

        public static void StrokeRound(Graphics g, RectangleF rect, float radius, Color color, float width)
        {
            RectangleF r = new RectangleF(rect.X + width / 2f, rect.Y + width / 2f, rect.Width - width, rect.Height - width);
            using (GraphicsPath path = Round(r, radius))
            using (Pen pen = new Pen(color, width))
            {
                g.DrawPath(pen, path);
            }
        }

        public static Color Mix(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb(
                (int)(from.A + (to.A - from.A) * amount),
                (int)(from.R + (to.R - from.R) * amount),
                (int)(from.G + (to.G - from.G) * amount),
                (int)(from.B + (to.B - from.B) * amount));
        }

        public static Color Hsl(float hue, float saturation, float lightness, int alpha)
        {
            hue = ((hue % 360f) + 360f) % 360f / 360f;
            float q = lightness < 0.5f ? lightness * (1f + saturation) : lightness + saturation - lightness * saturation;
            float p = 2f * lightness - q;
            return Color.FromArgb(alpha, Channel(p, q, hue + 1f / 3f), Channel(p, q, hue), Channel(p, q, hue - 1f / 3f));
        }

        private static int Channel(float p, float q, float t)
        {
            if (t < 0f) t += 1f;
            if (t > 1f) t -= 1f;
            float value;
            if (t < 1f / 6f) value = p + (q - p) * 6f * t;
            else if (t < 0.5f) value = q;
            else if (t < 2f / 3f) value = p + (q - p) * (2f / 3f - t) * 6f;
            else value = p;
            return (int)Math.Round(Math.Max(0f, Math.Min(1f, value)) * 255f);
        }

        public static float EaseOut(float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return 1f - (1f - t) * (1f - t) * (1f - t);
        }

        public static int HueOf(string seed)
        {
            int hash = 0;
            foreach (char c in seed) hash = (hash * 31 + c) % 360;
            return hash;
        }

        public static string Initials(string name)
        {
            string cleaned = name.Trim();
            if (cleaned.Length == 0) return "?";
            string[] parts = cleaned.Split(new[] { ' ', '-', '_', ':' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpperInvariant();
            return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpperInvariant();
        }

        public static void DrawText(Graphics g, string value, Font font, Color color, RectangleF rect, StringAlignment align)
        {
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = align;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString(value, font, brush, rect, format);
            }
        }

        public static void DrawTextWrapped(Graphics g, string value, Font font, Color color, RectangleF rect)
        {
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Near;
                format.LineAlignment = StringAlignment.Near;
                format.Trimming = StringTrimming.EllipsisCharacter;
                g.DrawString(value, font, brush, rect, format);
            }
        }
    }
}
