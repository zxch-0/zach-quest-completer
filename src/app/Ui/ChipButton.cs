using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class ChipButton : Control
    {
        private bool _hover;
        private bool _on;

        public bool Toggled
        {
            get { return _on; }
            set { _on = value; Invalidate(); }
        }

        public ChipButton(string text)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Text = text;
            Font = Theme.Small;
            Height = 34;
            BackColor = Theme.Bg;
            Cursor = Cursors.Hand;
            Width = 34 + (int)(text.Length * 6.4f);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            RectangleF box = new RectangleF(0, 0, Width - 1, Height - 1);
            Color fill = _on ? Color.FromArgb(26, Theme.Gold) : (_hover ? Theme.SurfaceHover : Theme.Surface);
            Color line = _on ? Color.FromArgb(90, Theme.Gold) : Theme.Border;
            Color text = _on ? Theme.Gold : (_hover ? Theme.Text : Theme.TextDim);

            Theme.FillRound(g, box, 11f, fill);
            Theme.StrokeRound(g, box, 11f, line, 1f);
            Theme.DrawText(g, Text, Font, text, box, StringAlignment.Center);
        }
    }
}
