using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal enum Glyph
    {
        Minimize,
        Maximize,
        Close,
        Gear,
        Grid,
        Clock
    }

    internal sealed class TinyButton : Control
    {
        private bool _hover;

        public Glyph Glyph { get; set; }

        public TinyButton(Glyph glyph, int size)
        {
            Glyph = glyph;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Size = new Size(size, size);
            BackColor = Theme.Bg;
            Cursor = Cursors.Hand;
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
            Color color = _hover ? Theme.Text : Theme.TextDim;
            if (_hover) Theme.FillRound(g, new RectangleF(0, 0, Width, Height), 9f, Color.FromArgb(20, 255, 255, 255));

            float cx = Width / 2f;
            float cy = Height / 2f;
            using (Pen pen = new Pen(color, 1.4f))
            {
                switch (Glyph)
                {
                    case Glyph.Minimize:
                        g.DrawLine(pen, cx - 5f, cy, cx + 5f, cy);
                        break;
                    case Glyph.Maximize:
                        g.DrawRectangle(pen, cx - 5f, cy - 5f, 10f, 10f);
                        break;
                    case Glyph.Close:
                        g.DrawLine(pen, cx - 5f, cy - 5f, cx + 5f, cy + 5f);
                        g.DrawLine(pen, cx + 5f, cy - 5f, cx - 5f, cy + 5f);
                        break;
                    case Glyph.Gear:
                        g.DrawEllipse(pen, cx - 3.5f, cy - 3.5f, 7f, 7f);
                        g.DrawLine(pen, cx, cy - 8f, cx, cy - 5f);
                        g.DrawLine(pen, cx, cy + 5f, cx, cy + 8f);
                        g.DrawLine(pen, cx - 8f, cy, cx - 5f, cy);
                        g.DrawLine(pen, cx + 5f, cy, cx + 8f, cy);
                        break;
                    case Glyph.Grid:
                        g.DrawRectangle(pen, cx - 8f, cy - 8f, 6f, 6f);
                        g.DrawRectangle(pen, cx + 2f, cy - 8f, 6f, 6f);
                        g.DrawRectangle(pen, cx - 8f, cy + 2f, 6f, 6f);
                        g.DrawRectangle(pen, cx + 2f, cy + 2f, 6f, 6f);
                        break;
                    case Glyph.Clock:
                        g.DrawEllipse(pen, cx - 7f, cy - 7f, 14f, 14f);
                        g.DrawLine(pen, cx, cy - 4f, cx, cy);
                        g.DrawLine(pen, cx, cy, cx + 3.5f, cy + 2f);
                        break;
                }
            }
        }
    }
}
