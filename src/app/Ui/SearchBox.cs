using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class SearchBox : Control
    {
        private readonly TextBox _input;
        private int _count;

        public event EventHandler DiceClicked;
        public event EventHandler ValueChanged;

        public SearchBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;

            _input = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(20, 20, 28),
                ForeColor = Theme.Text,
                Font = Theme.Body
            };
            _input.TextChanged += (s, e) =>
            {
                Invalidate();
                EventHandler handler = ValueChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            };
            Controls.Add(_input);
            Height = 46;
        }

        public string Value
        {
            get { return _input.Text; }
            set { _input.Text = value; }
        }

        public int ResultCount
        {
            get { return _count; }
            set { _count = value; Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_input == null) return;
            _input.SetBounds(40, (Height - _input.Height) / 2, Math.Max(20, Width - 110), _input.Height);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            _input.BackColor = Color.FromArgb(20, 20, 28);

            RectangleF box = new RectangleF(0, 0, Width - 1, Height - 1);
            Theme.FillRound(g, box, 15f, Color.FromArgb(20, 20, 28));
            Theme.StrokeRound(g, box, 15f, BorderColor(), 1f);

            using (Pen pen = new Pen(Theme.TextFaint, 1.6f))
            {
                g.DrawEllipse(pen, 14f, Height / 2f - 6f, 10f, 10f);
                g.DrawLine(pen, 23f, Height / 2f + 4f, 28f, Height / 2f + 9f);
            }

            if (_input.Text.Length == 0)
            {
                Theme.DrawText(g, "Search a game, executable or alias…", Theme.Body, Theme.TextFaint,
                    new RectangleF(42, 0, Width - 150, Height), StringAlignment.Near);
            }

            string count = _count.ToString();
            SizeF size = g.MeasureString(count, Theme.Tiny);
            RectangleF pill = new RectangleF(Width - 74, (Height - 18) / 2f, size.Width + 14, 18);
            Theme.FillRound(g, pill, 9f, Color.FromArgb(20, 255, 255, 255));
            Theme.DrawText(g, count, Theme.Tiny, Theme.TextFaint, pill, StringAlignment.Center);

            RectangleF dice = new RectangleF(Width - 40, (Height - 32) / 2f, 32, 32);
            Theme.FillRound(g, dice, 10f, Color.FromArgb(12, 255, 255, 255));
            using (Pen pen = new Pen(Theme.TextDim, 1.4f))
            {
                g.DrawRectangle(pen, dice.X + 9, dice.Y + 9, 14, 14);
                using (SolidBrush brush = new SolidBrush(Theme.TextDim))
                {
                    g.FillEllipse(brush, dice.X + 12.5f, dice.Y + 12.5f, 2.4f, 2.4f);
                    g.FillEllipse(brush, dice.X + 17.5f, dice.Y + 17.5f, 2.4f, 2.4f);
                    g.FillEllipse(brush, dice.X + 17.5f, dice.Y + 12.5f, 2.4f, 2.4f);
                    g.FillEllipse(brush, dice.X + 12.5f, dice.Y + 17.5f, 2.4f, 2.4f);
                }
            }
        }

        private Color BorderColor()
        {
            return _input.Focused ? Color.FromArgb(140, Theme.Accent) : Theme.Border;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.X > Width - 44)
            {
                EventHandler handler = DiceClicked;
                if (handler != null) handler(this, EventArgs.Empty);
                return;
            }
            _input.Focus();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            _input.Focus();
        }
    }
}
