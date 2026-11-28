using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace ZachRunner
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new RunnerForm());
        }
    }

    internal sealed class RunnerForm : Form
    {
        private readonly Timer _watch;
        private float _phase;
        private readonly string _marker;

        public RunnerForm()
        {
            string exe = Application.ExecutablePath;
            string folder = Path.GetDirectoryName(exe);
            _marker = Path.Combine(folder, ".nebula-stop");

            string name = Path.GetFileNameWithoutExtension(exe);
            Text = name.Length > 0 ? name : "Discord Game";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(440, 168);
            BackColor = Color.FromArgb(13, 15, 18);
            ShowInTaskbar = true;
            DoubleBuffered = true;
            TopMost = false;

            _watch = new Timer { Interval = 400 };
            _watch.Tick += (s, e) =>
            {
                _phase += 0.09f;
                if (File.Exists(_marker)) Close();
                Invalidate();
            };
            _watch.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            using (GraphicsPath path = Theme.RoundPath(new Rectangle(0, 0, Width, Height), 16f))
            {
                Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle,
                Color.FromArgb(24, 20, 32), Color.FromArgb(11, 12, 16), 90f))
            {
                g.FillRectangle(brush, ClientRectangle);
            }

            using (Pen ring = new Pen(Color.FromArgb(124, 92, 255), 3f))
            {
                ring.StartCap = LineCap.Round;
                ring.EndCap = LineCap.Round;
                g.DrawArc(ring, Width / 2f - 16, 34, 32, 32, _phase * 57f, 260f);
            }

            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                using (SolidBrush title = new SolidBrush(Color.FromArgb(242, 241, 247)))
                using (SolidBrush sub = new SolidBrush(Color.FromArgb(34, 211, 238)))
                using (Font titleFont = new Font("Segoe UI", 12f, FontStyle.Bold))
                using (Font subFont = new Font("Segoe UI", 8.5f))
                {
                    g.DrawString(Text, titleFont, title, new RectangleF(16, 78, Width - 32, 26), format);
                    g.DrawString("Zach Free Orbs - quest in progress", subFont, sub,
                        new RectangleF(16, 108, Width - 32, 20), format);
                }
            }

            using (Pen border = new Pen(Color.FromArgb(40, 255, 255, 255), 1f))
            {
                g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
            }
        }
    }

    internal static class Theme
    {
        public static GraphicsPath RoundPath(Rectangle rect, float radius)
        {
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }
    }
}
