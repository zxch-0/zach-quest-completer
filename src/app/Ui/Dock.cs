using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class Dock : Control
    {
        private List<Session> _sessions = new List<Session>();
        private readonly List<Rectangle> _stopButtons = new List<Rectangle>();
        private Rectangle _track;
        private bool _dragging;
        private int _duration = 15;
        private int _hoverStop = -1;

        public event Action<string> StopRequested;
        public event Action<int> DurationChanged;
        public event Action StopAllRequested;

        public Dock()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;
            Width = 316;
        }

        public int Duration
        {
            get { return _duration; }
            set { _duration = Math.Max(1, Math.Min(60, value)); Invalidate(); }
        }

        public void SetSessions(List<Session> sessions)
        {
            _sessions = sessions;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            try
            {
                PaintDock(e.Graphics);
            }
            catch
            {
            }
        }

        private void PaintDock(Graphics g)
        {
            try
            {
                Theme.Prepare(g);
                _stopButtons.Clear();

            int y = 4;

            RectangleF sessionsBlock = new RectangleF(0, y, Width - 1, 150);
            PaintBlock(g, sessionsBlock);
            Theme.DrawText(g, "SESSIONS", Theme.H2, Theme.TextDim, new RectangleF(14, y + 10, 160, 16), StringAlignment.Near);

            if (_sessions.Count > 0)
            {
                Theme.DrawText(g, "stop all", Theme.Tiny, Theme.Accent2,
                    new RectangleF(Width - 80, y + 10, 66, 16), StringAlignment.Far);
            }

            int row = y + 34;
            if (_sessions.Count == 0)
            {
                Theme.DrawTextWrapped(g, "No active session. Pick a game and launch it.", Theme.Small, Theme.TextFaint,
                    new RectangleF(14, row, Width - 28, 40));
                row += 44;
            }
            else
            {
                foreach (Session session in _sessions)
                {
                    RectangleF card = new RectangleF(12, row, Width - 24, 44);
                    Theme.FillRound(g, card, 12f, Color.FromArgb(20, 255, 255, 255));
                    Theme.StrokeRound(g, card, 12f, Color.FromArgb(45, Theme.Accent2), 1f);

                    RectangleF ring = new RectangleF(card.X + 9, card.Y + 7, 30, 30);
                    using (Pen track = new Pen(Color.FromArgb(30, 255, 255, 255), 3f))
                    {
                        g.DrawEllipse(track, ring);
                    }
                    using (Pen value = new Pen(Theme.Accent2, 3f))
                    {
                        value.StartCap = LineCap.Round;
                        value.EndCap = LineCap.Round;
                        g.DrawArc(value, ring, -90f, Math.Max(2f, 360f * session.Progress));
                    }

                    Theme.DrawText(g, session.Game.Name, Theme.Small, Theme.Text,
                        new RectangleF(card.X + 46, card.Y + 6, card.Width - 78, 16), StringAlignment.Near);
                    Theme.DrawText(g, Clock(session.Remaining) + " · pid " + session.Pid, Theme.Mono, Theme.TextFaint,
                        new RectangleF(card.X + 46, card.Y + 22, card.Width - 78, 14), StringAlignment.Near);

                    Rectangle stop = new Rectangle((int)card.Right - 30, (int)card.Y + 10, 22, 22);
                    Theme.FillRound(g, stop, 7f, Color.FromArgb(18, 255, 255, 255));
                    using (SolidBrush brush = new SolidBrush(_hoverStop == _stopButtons.Count ? Theme.Bad : Theme.TextDim))
                    {
                        g.FillRectangle(brush, stop.X + 7, stop.Y + 7, 8, 8);
                    }
                    _stopButtons.Add(stop);

                    row += 50;
                }
            }

            y = Math.Max(row + 8, y + 150);

            RectangleF durationBlock = new RectangleF(0, y, Width - 1, 96);
            PaintBlock(g, durationBlock);
            Theme.DrawText(g, "QUEST DURATION", Theme.H2, Theme.TextDim, new RectangleF(14, y + 10, 180, 16), StringAlignment.Near);
            Theme.DrawText(g, _duration + " min", Theme.Tiny, Theme.Text, new RectangleF(Width - 66, y + 10, 52, 16), StringAlignment.Far);

            _track = new Rectangle(16, y + 40, Width - 32, 5);
            using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(_track.X, _track.Y, Math.Max(1, _track.Width), 6), Theme.Accent, Theme.Accent2, 0f))
            {
                Theme.FillRound(g, _track, 3f, brush);
            }
            float ratio = (_duration - 1) / 59f;
            float thumbX = _track.X + _track.Width * ratio;
            using (SolidBrush brush = new SolidBrush(Color.White))
            {
                g.FillEllipse(brush, thumbX - 7f, _track.Y - 5f, 15, 15);
            }
            using (Pen halo = new Pen(Color.FromArgb(60, Theme.Accent), 4f))
            {
                g.DrawEllipse(halo, thumbX - 7f, _track.Y - 5f, 15, 15);
            }

            Theme.DrawTextWrapped(g, "Discord validates a game quest after 15 minutes. The runner stops on its own at the end.",
                Theme.Tiny, Theme.TextFaint, new RectangleF(14, y + 56, Width - 28, 32));

            y += 106;

            RectangleF tips = new RectangleF(0, y, Width - 1, 108);
            using (GraphicsPath path = Theme.Round(tips, 18f))
            using (Pen pen = new Pen(Theme.Border, 1f))
            {
                pen.DashStyle = DashStyle.Dash;
                g.DrawPath(pen, path);
            }
            Theme.DrawText(g, "GOOD TO KNOW", Theme.H2, Theme.TextDim, new RectangleF(14, y + 12, 200, 16), StringAlignment.Near);
                Theme.DrawTextWrapped(g, "• Discord must be running, not in Invisible mode.\n• One game at a time is enough.\n• Stand-in files live in the app data folder.",
                    Theme.Tiny, Theme.TextFaint, new RectangleF(14, y + 34, Width - 28, 66));
            }
            catch
            {
            }
        }

        private void PaintBlock(Graphics g, RectangleF block)
        {
            Theme.FillRound(g, block, 18f, Theme.Surface);
            Theme.StrokeRound(g, block, 18f, Theme.Border, 1f);
        }

        private static string Clock(TimeSpan span)
        {
            int total = (int)Math.Ceiling(span.TotalSeconds);
            if (total < 0) total = 0;
            return (total / 60) + ":" + (total % 60).ToString("00");
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            for (int i = 0; i < _stopButtons.Count; i++)
            {
                if (_stopButtons[i].Contains(e.Location) && i < _sessions.Count)
                {
                    Action<string> handler = StopRequested;
                    if (handler != null) handler(_sessions[i].Game.Id);
                    return;
                }
            }

            if (e.Y > 4 && e.Y < 30 && e.X > Width - 86)
            {
                Action handler = StopAllRequested;
                if (handler != null) handler();
                return;
            }

            if (Math.Abs(e.Y - _track.Y - 2) < 14)
            {
                _dragging = true;
                ApplyTrack(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hover = -1;
            for (int i = 0; i < _stopButtons.Count; i++)
            {
                if (_stopButtons[i].Contains(e.Location)) hover = i;
            }
            if (hover != _hoverStop)
            {
                _hoverStop = hover;
                Invalidate();
            }

            if (_dragging) ApplyTrack(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
        }

        private void ApplyTrack(int x)
        {
            if (_track.Width <= 0) return;
            float ratio = (float)(x - _track.X) / _track.Width;
            ratio = Math.Max(0f, Math.Min(1f, ratio));
            int value = 1 + (int)Math.Round(ratio * 59f);
            if (value == _duration) return;
            _duration = value;
            Action<int> handler = DurationChanged;
            if (handler != null) handler(value);
            Invalidate();
        }
    }
}
