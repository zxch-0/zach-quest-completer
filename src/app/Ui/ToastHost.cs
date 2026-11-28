using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal enum ToastKind
    {
        Info,
        Success,
        Warn,
        Error
    }

    internal sealed class Toast
    {
        public string Message;
        public ToastKind Kind;
        public DateTime Born;
        public int Width;
    }

    internal sealed class ToastHost : Control
    {
        private readonly List<Toast> _items = new List<Toast>();
        private readonly Timer _timer;

        public ToastHost()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Enabled = false;

            _timer = new Timer { Interval = 60 };
            _timer.Tick += (s, e) =>
            {
                _items.RemoveAll(toast => (DateTime.UtcNow - toast.Born).TotalMilliseconds > 4200);
                if (_items.Count == 0) _timer.Stop();
                Reflow();
                Invalidate();
            };
        }

        public void Push(string message, ToastKind kind)
        {
            Toast toast = new Toast { Message = message, Kind = kind, Born = DateTime.UtcNow };
            _items.Add(toast);
            if (_items.Count > 4) _items.RemoveAt(0);
            _timer.Start();
            Reflow();
            Invalidate();
        }

        private void Reflow()
        {
            using (Graphics g = CreateGraphics())
            {
                foreach (Toast toast in _items)
                {
                    SizeF size = g.MeasureString(toast.Message, Theme.Small);
                    toast.Width = Math.Min(460, (int)size.Width + 40);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);
            int y = 0;
            foreach (Toast toast in _items)
            {
                double age = (DateTime.UtcNow - toast.Born).TotalMilliseconds;
                float appear = Theme.EaseOut((float)Math.Min(1d, age / 220d));
                float fade = age > 3800d ? (float)(1d - (age - 3800d) / 400d) : 1f;
                int alpha = (int)(255 * Math.Max(0f, Math.Min(1f, fade)));

                int x = (Width - toast.Width) / 2;
                RectangleF box = new RectangleF(x, y + (1f - appear) * 14f, toast.Width, 38);
                Theme.FillRound(g, box, 12f, Color.FromArgb(alpha, 20, 20, 28));
                Theme.StrokeRound(g, box, 12f, Color.FromArgb(alpha, 255, 255, 255), 1f);

                Color accent = toast.Kind == ToastKind.Success ? Theme.Good
                    : toast.Kind == ToastKind.Error ? Theme.Bad
                    : toast.Kind == ToastKind.Warn ? Theme.Gold
                    : Theme.Accent2;
                Theme.FillRound(g, new RectangleF(box.X + 10, box.Y + 9, 3, 20), 2f, Color.FromArgb(alpha, accent));
                Theme.DrawText(g, toast.Message, Theme.Small, Color.FromArgb(alpha, Theme.Text),
                    new RectangleF(box.X + 22, box.Y, box.Width - 30, box.Height), StringAlignment.Near);

                y += 44;
            }
        }

        public void Clear()
        {
            _items.Clear();
            Invalidate();
        }
    }
}
