using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class GameGrid : ScrollableControl
    {
        private const int CardHeight = 148;
        private const int Gap = 14;
        private const int MinWidth = 248;
        private const int Pad = 6;

        private struct Hit
        {
            public int Index;
            public Rectangle Card;
            public Rectangle Launch;
            public Rectangle Fav;
        }

        private readonly List<Game> _games = new List<Game>();
        private readonly HashSet<string> _favorites = new HashSet<string>();
        private readonly HashSet<string> _running = new HashSet<string>();
        private readonly Dictionary<int, DateTime> _reveal = new Dictionary<int, DateTime>();
        private readonly List<Hit> _hits = new List<Hit>();
        private readonly Timer _anim;
        private int _hover = -1;
        private int _pressed = -1;
        private bool _loading;
        private string _error = string.Empty;

        public event Action<Game> LaunchRequested;
        public event Action<Game> FavoriteToggled;

        public GameGrid()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            AutoScroll = true;
            BackColor = Theme.Bg;

            _anim = new Timer { Interval = 33 };
            _anim.Tick += (s, e) =>
            {
                DateTime now = DateTime.UtcNow;
                bool alive = false;
                foreach (DateTime stamp in _reveal.Values)
                {
                    if ((now - stamp).TotalMilliseconds < 900d) alive = true;
                }
                Invalidate();
                if (!alive) _anim.Stop();
            };
        }

        public void SetData(List<Game> games, HashSet<string> favorites, HashSet<string> running, bool loading, string error)
        {
            _games.Clear();
            _games.AddRange(games);
            _favorites.Clear();
            foreach (string id in favorites) _favorites.Add(id);
            _running.Clear();
            foreach (string id in running) _running.Add(id);
            _loading = loading;
            _error = error ?? string.Empty;

            _reveal.Clear();
            DateTime now = DateTime.UtcNow;
            for (int i = 0; i < Math.Min(_games.Count, 60); i++) _reveal[i] = now;
            _anim.Start();
            UpdateScroll();
            VerticalScroll.Value = 0;
            Invalidate();
        }

        private int Columns()
        {
            int usable = ClientSize.Width - Pad * 2;
            return Math.Max(1, (usable + Gap) / (MinWidth + Gap));
        }

        private int TotalHeight()
        {
            int rows = (int)Math.Ceiling(_games.Count / (double)Columns());
            return Pad * 2 + Math.Max(0, rows * (CardHeight + Gap) - Gap);
        }

        private void UpdateScroll()
        {
            AutoScrollMinSize = new Size(0, TotalHeight());
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateScroll();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            try
            {
                PaintGrid(e.Graphics);
            }
            catch
            {
            }
        }

        private void PaintGrid(Graphics g)
        {
            try
            {
                Theme.Prepare(g);

            using (SolidBrush back = new SolidBrush(Theme.Bg))
            {
                g.FillRectangle(back, ClientRectangle);
            }

            if (_games.Count == 0)
            {
                PaintEmpty(g);
                return;
            }

            int columns = Columns();
            int cardWidth = (ClientSize.Width - Pad * 2 - Gap * (columns - 1)) / columns;
            int scroll = -AutoScrollPosition.Y;
            int firstRow = Math.Max(0, scroll / (CardHeight + Gap) - 1);
            int lastRow = Math.Min((int)Math.Ceiling(_games.Count / (double)columns), (scroll + ClientSize.Height) / (CardHeight + Gap) + 2);

            g.TranslateTransform(0, AutoScrollPosition.Y);
            _hits.Clear();
            DateTime now = DateTime.UtcNow;

            for (int row = firstRow; row < lastRow; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int index = row * columns + column;
                    if (index >= _games.Count) break;
                    Rectangle card = new Rectangle(Pad + column * (cardWidth + Gap), Pad + row * (CardHeight + Gap), cardWidth, CardHeight);
                    PaintCard(g, card, index, now);
                }
            }

                g.ResetTransform();
            }
            catch
            {
            }
        }

        private void PaintEmpty(Graphics g)
        {
            float centerX = ClientSize.Width / 2f;
            float centerY = ClientSize.Height / 2f - 40f;

            using (SolidBrush glow = new SolidBrush(Color.FromArgb(70, Theme.Accent)))
            {
                g.FillEllipse(glow, centerX - 38f, centerY - 38f, 76f, 76f);
            }

            string title = _loading ? "Loading the catalogue…" : (_error.Length > 0 ? "No game available" : "Nothing here");
            string body = _loading
                ? "Discord is returning the list of detectable games. This takes a few seconds."
                : (_error.Length > 0
                    ? "The catalogue could not be loaded. Check your connection and try again."
                    : "Try another game name, clear the favorites filter, or use a shorter search.");

            Theme.DrawText(g, title, Theme.H1, Theme.Text, new RectangleF(0, centerY + 50, ClientSize.Width, 28), StringAlignment.Center);
            Theme.DrawTextWrapped(g, body, Theme.Body, Theme.TextDim, new RectangleF(centerX - 190, centerY + 80, 380, 44));
        }

        private void PaintCard(Graphics g, Rectangle card, int index, DateTime now)
        {
            Game game = _games[index];
            bool favorite = _favorites.Contains(game.Id);
            bool running = _running.Contains(game.Id);
            bool hovered = index == _hover;
            string exe = null;
            foreach (Executable executable in game.Executables)
            {
                if (executable.Os == "win32") { exe = executable.Name; break; }
            }
            if (exe == null && game.Executables.Count > 0) exe = game.Executables[0].Name;

            float reveal = 1f;
            DateTime stamp;
            if (_reveal.TryGetValue(index, out stamp))
                reveal = Theme.EaseOut((float)Math.Min(1d, (now - stamp).TotalMilliseconds / 450d));

            int hue = Theme.HueOf(game.Name);
            RectangleF box = new RectangleF(card.X, card.Y + (1f - reveal) * 14f, card.Width, card.Height);

            using (SolidBrush shadow = new SolidBrush(Color.FromArgb((int)(150 * reveal), 0, 0, 0)))
            {
                g.FillRectangle(shadow, box.X + 2, box.Y + 6, box.Width - 4, box.Height);
            }

            Color top = hovered ? Color.FromArgb(28, 255, 255, 255) : Color.FromArgb(16, 255, 255, 255);
            Color bottom = hovered ? Color.FromArgb(12, 255, 255, 255) : Color.FromArgb(6, 255, 255, 255);
            using (LinearGradientBrush brush = new LinearGradientBrush(box, top, bottom, 90f))
            {
                Theme.FillRound(g, box, 18f, brush);
            }

            Color line = running ? Color.FromArgb(150, Theme.Accent)
                : hovered ? Color.FromArgb(120, Theme.Accent)
                : Theme.Border;
            Theme.StrokeRound(g, box, 18f, line, 1f);

            if (hovered)
            {
                using (GraphicsPath path = Theme.Round(box, 18f))
                {
                    using (PathGradientBrush glow = new PathGradientBrush(path))
                    {
                        glow.CenterColor = Color.FromArgb(48, Theme.Accent);
                        glow.SurroundColors = new[] { Color.FromArgb(0, 0, 0, 0) };
                        g.FillPath(glow, path);
                    }
                }
            }

            RectangleF icon = new RectangleF(box.X + 14, box.Y + 14, 42, 42);
            using (LinearGradientBrush iconBrush = new LinearGradientBrush(icon, Theme.Hsl(hue, 0.52f, 0.46f, 95), Theme.Hsl(hue, 0.52f, 0.22f, 55), 90f))
            {
                Theme.FillRound(g, icon, 13f, iconBrush);
            }

            Image image = IconCache.Get(game.Id, game.Icon, Invalidate);
            if (image != null)
            {
                using (GraphicsPath path = Theme.Round(icon, 13f))
                {
                    g.SetClip(path);
                    g.DrawImage(image, icon);
                    g.ResetClip();
                }
            }
            else
            {
                Theme.DrawText(g, Theme.Initials(game.Name), Theme.H3, Color.FromArgb(225, 255, 255, 255), icon, StringAlignment.Center);
            }

            Theme.DrawTextWrapped(g, game.Name, Theme.H3, Theme.Text,
                new RectangleF(box.X + 66, box.Y + 14, box.Width - 100, 40));
            Theme.DrawText(g, exe ?? "unavailable", Theme.Mono, Theme.TextFaint,
                new RectangleF(box.X + 66, box.Y + 56, box.Width - 90, 16), StringAlignment.Near);

            Rectangle fav = new Rectangle((int)box.Right - 36, (int)box.Y + 10, 26, 26);
            Theme.DrawText(g, favorite ? "★" : "☆", Theme.H2, favorite ? Theme.Gold : Theme.TextFaint, fav, StringAlignment.Center);

            string badge = running ? "running" : "ready";
            Theme.DrawText(g, badge, Theme.Tiny, running ? Theme.Accent2 : Theme.TextFaint,
                new RectangleF(box.X + 14, box.Bottom - 38, 90, 24), StringAlignment.Near);

            if (running)
            {
                using (SolidBrush dot = new SolidBrush(Theme.Accent2))
                {
                    g.FillEllipse(dot, box.X + 14, box.Bottom - 30, 5, 5);
                }
            }

            Rectangle launch = new Rectangle((int)box.Right - 88, (int)box.Bottom - 42, 74, 28);
            using (LinearGradientBrush brush = new LinearGradientBrush(launch, Color.White, Color.FromArgb(255, 200, 190), 0f))
            {
                Theme.FillRound(g, launch, 9f, brush);
            }
            Theme.DrawText(g, "Launch", Theme.Tiny, Color.FromArgb(11, 11, 18), launch, StringAlignment.Center);

            _hits.Add(new Hit { Index = index, Card = card, Launch = launch, Fav = fav });
        }

        private int HitTest(Point point)
        {
            point.Y -= AutoScrollPosition.Y;
            foreach (Hit hit in _hits)
            {
                if (hit.Launch.Contains(point)) return hit.Index * 10 + 1;
                if (hit.Fav.Contains(point)) return hit.Index * 10 + 2;
                if (hit.Card.Contains(point)) return hit.Index * 10;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hit = HitTest(e.Location);
            int index = hit < 0 ? -1 : hit / 10;
            if (index != _hover)
            {
                _hover = index;
                Cursor = hit % 10 > 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int hit = HitTest(e.Location);
            if (hit < 0) return;
            _pressed = hit;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            int hit = HitTest(e.Location);
            int pressed = _pressed;
            _pressed = -1;
            Invalidate();
            if (hit < 0 || hit != pressed) return;

            int index = hit / 10;
            if (index >= _games.Count) return;
            Game game = _games[index];

            if (hit % 10 == 1)
            {
                Action<Game> handler = LaunchRequested;
                if (handler != null) handler(game);
            }
            else if (hit % 10 == 2)
            {
                Action<Game> handler = FavoriteToggled;
                if (handler != null) handler(game);
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Invalidate();
        }

        protected override void OnScroll(ScrollEventArgs se)
        {
            base.OnScroll(se);
            Invalidate();
        }
    }
}
