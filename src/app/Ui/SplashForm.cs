using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class SplashForm : Form
    {
        private float _phase;

        public SplashForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(420, 220);
            BackColor = Color.FromArgb(6, 6, 10);
            ShowInTaskbar = false;
            DoubleBuffered = true;

            Timer timer = new Timer { Interval = 33 };
            timer.Tick += (s, e) => { _phase += 0.06f; Invalidate(); };
            timer.Start();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            using (GraphicsPath path = Theme.Round(new Rectangle(0, 0, Width, Height), 18f))
            {
                Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);

            using (LinearGradientBrush brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(22, 16, 34), Color.FromArgb(6, 6, 10), 90f))
            {
                g.FillRectangle(brush, ClientRectangle);
            }

            float cx = Width / 2f;
            using (SolidBrush halo = new SolidBrush(Color.FromArgb(60, Theme.Accent)))
            {
                g.FillEllipse(halo, cx - 70, 26, 140, 140);
            }

            RectangleF mark = new RectangleF(cx - 28, 52, 56, 56);
            using (LinearGradientBrush brush = new LinearGradientBrush(mark, Theme.Accent, Theme.Accent2, 45f))
            {
                Theme.FillRound(g, mark, 18f, brush);
            }
            using (Pen pen = new Pen(Color.White, 3f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawArc(pen, mark.X + 17, mark.Y + 17, 22, 22, _phase * 57f, 250f);
            }

            Theme.DrawText(g, "Zach Free Orbs", Theme.H1, Theme.Text, new RectangleF(0, 124, Width, 26), StringAlignment.Center);
            Theme.DrawText(g, "Discord quests, without downloading the games.", Theme.Small, Theme.TextFaint,
                new RectangleF(0, 152, Width, 20), StringAlignment.Center);

            using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, Height - 3, Width, 3), Theme.Accent, Theme.Accent2, 0f))
            {
                g.FillRectangle(brush, 0, Height - 3, Width, 3);
            }
        }
    }
}
