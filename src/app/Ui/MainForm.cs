using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class MainForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr handle, int message, int wParam, int lParam);

        private const int WmNcLButtonDown = 0xA1;
        private const int HtCaption = 0x2;

        private readonly Catalog _catalog = new Catalog();
        private readonly Engine _engine = new Engine();
        private readonly Prefs _prefs = PrefsStore.Load();
        private readonly Backdrop _backdrop = new Backdrop();
        private readonly Timer _frame;
        private readonly Timer _discord;
        private readonly ToastHost _toasts;
        private readonly GameGrid _grid;
        private readonly Dock _dock;
        private readonly SearchBox _search;
        private readonly ChipButton _favoritesChip;
        private readonly ChipButton _sortChip;
        private readonly TinyButton _minimize;
        private readonly TinyButton _maximize;
        private readonly TinyButton _close;
        private readonly TinyButton _settings;
        private SettingsOverlay _overlay;

        private string _query = string.Empty;
        private bool _onlyFavorites;
        private int _sort;
        private bool _discordOn;
        private bool _busy;
        private bool _dockOpen = true;
        private List<Game> _filtered = new List<Game>();

        public MainForm()
        {
            Text = "Zach Free Orbs (private)";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(960, 640);
            Size = new Size(1280, 820);
            BackColor = Theme.Bg;
            DoubleBuffered = true;
            KeyPreview = true;

            _grid = new GameGrid { Dock = DockStyle.None };
            _dock = new Dock { Duration = Math.Min(60, _prefs.Duration) };
            _search = new SearchBox();
            _favoritesChip = new ChipButton("Favorites");
            _sortChip = new ChipButton("Relevance");
            _toasts = new ToastHost();

            _minimize = new TinyButton(Glyph.Minimize, 30);
            _maximize = new TinyButton(Glyph.Maximize, 30);
            _close = new TinyButton(Glyph.Close, 30);
            _settings = new TinyButton(Glyph.Gear, 34);

            Controls.Add(_grid);
            Controls.Add(_dock);
            Controls.Add(_search);
            Controls.Add(_favoritesChip);
            Controls.Add(_sortChip);
            Controls.Add(_minimize);
            Controls.Add(_maximize);
            Controls.Add(_close);
            Controls.Add(_settings);
            Controls.Add(_toasts);

            _toasts.BringToFront();

            _search.ValueChanged += (s, e) => { _query = _search.Value; RefreshList(); };
            _search.DiceClicked += (s, e) => Surprise();
            _favoritesChip.Click += (s, e) => { _onlyFavorites = !_onlyFavorites; _favoritesChip.Toggled = _onlyFavorites; RefreshList(); };
            _sortChip.Click += (s, e) => CycleSort();
            _grid.LaunchRequested += Launch;
            _grid.FavoriteToggled += ToggleFavorite;
            _dock.StopRequested += Stop;
            _dock.StopAllRequested += StopAll;
            _dock.DurationChanged += value => { _prefs.Duration = value; PrefsStore.Save(_prefs); };
            _minimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
            _maximize.Click += (s, e) => ToggleMaximize();
            _close.Click += (s, e) => Close();
            _settings.Click += (s, e) => OpenSettings();

            _engine.Changed += () => PostRefresh();
            _engine.Completed += session => OnCompleted(session);

            _frame = new Timer { Interval = 40 };
            _frame.Tick += (s, e) =>
            {
                if (!_prefs.Effects) return;
                _backdrop.Advance(0.04f);
                Invalidate();
            };

            _discord = new Timer { Interval = 5000 };
            _discord.Tick += (s, e) => CheckDiscord();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RoundCorners();
        }

        private void RoundCorners()
        {
            try
            {
                if (Width <= 0 || Height <= 0) return;
                using (System.Drawing.Drawing2D.GraphicsPath path =
                    Theme.Round(new Rectangle(0, 0, Width, Height), 14f))
                {
                    Region previous = Region;
                    Region = new Region(path);
                    if (previous != null) previous.Dispose();
                }
            }
            catch
            {
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _prefs.Onboarded = true;
            PrefsStore.Save(_prefs);
            _frame.Start();
            _discord.Start();
            LayoutChildren();
            CheckDiscord();
            _catalog.LoadAsync().ContinueWith(task => PostRefresh());
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                RefreshList();
            }
            catch
            {
            }
        }

        private async void CheckDiscord()
        {
            bool found = await System.Threading.Tasks.Task.Run(() =>
            {
                try { return Process.GetProcessesByName("Discord").Length > 0; }
                catch { return false; }
            });
            if (IsDisposed || !IsHandleCreated) return;
            if (found == _discordOn) return;
            _discordOn = found;
            try
            {
                Invalidate(new Rectangle(0, 54, Width, 90));
            }
            catch
            {
            }
        }

        private void ToggleMaximize()
        {
            WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (!IsHandleCreated) return;
            RoundCorners();
            LayoutChildren();
        }

        private void LayoutChildren()
        {
            int pad = 18;
            int top = 54;
            _minimize.Location = new Point(Width - pad - 98, 12);
            _maximize.Location = new Point(Width - pad - 66, 12);
            _close.Location = new Point(Width - pad - 34, 12);
            _settings.Location = new Point(pad, Height - 62);

            int heroBottom = top + 84;
            _search.SetBounds(pad, heroBottom, Math.Max(220, Width - pad * 2 - 320), 46);
            _favoritesChip.Location = new Point(_search.Right + 9, heroBottom + 6);
            _sortChip.Location = new Point(_favoritesChip.Right + 8, heroBottom + 6);

            int gridTop = heroBottom + 62;
            int gridHeight = Math.Max(120, Height - gridTop - 46);

            if (_dockOpen && Width > 1080)
            {
                _dock.Visible = true;
                _dock.SetBounds(Width - pad - 316, gridTop, 316, gridHeight);
                _grid.SetBounds(pad, gridTop, Width - pad * 3 - 316, gridHeight);
            }
            else
            {
                _dock.Visible = false;
                _grid.SetBounds(pad, gridTop, Width - pad * 2, gridHeight);
            }

            _toasts.SetBounds(pad, Height - 150, Width - pad * 2, 130);
            if (_overlay != null) _overlay.SetBounds(0, 0, Width, Height);
        }

        private void PostRefresh()
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke(new Action(RefreshList));
            }
            catch
            {
            }
        }

        private void RefreshList()
        {
            _filtered = _catalog.Filter(_query, _onlyFavorites, _sort);
            _search.ResultCount = _filtered.Count;
            _grid.SetData(_filtered, _catalog.Favorites, new HashSet<string>(_engine.Snapshot().Select(s => s.Game.Id)),
                _catalog.Loading, _catalog.Error);
            _dock.SetSessions(_engine.Snapshot());
            Invalidate();
        }

        private void CycleSort()
        {
            _sort = (_sort + 1) % 3;
            _sortChip.Text = _sort == 0 ? "Relevance" : _sort == 1 ? "A → Z" : "Z → A";
            _sortChip.Width = 34 + (int)(_sortChip.Text.Length * 6.4f);
            LayoutChildren();
            RefreshList();
        }

        private void ToggleFavorite(Game game)
        {
            _catalog.ToggleFavorite(game.Id);
            RefreshList();
        }

        private void Surprise()
        {
            if (_filtered.Count == 0)
            {
                _toasts.Push("Nothing to pick from.", ToastKind.Warn);
                return;
            }
            Game pick = _filtered[new Random().Next(_filtered.Count)];
            _search.Value = pick.Name;
            _query = pick.Name;
            RefreshList();
            _toasts.Push("Random pick: " + pick.Name, ToastKind.Info);
        }

        private void Launch(Game game)
        {
            if (_busy) return;
            string exe = _catalog.ExeFor(game);
            if (exe == null)
            {
                _toasts.Push("No executable found for " + game.Name + " on this platform.", ToastKind.Warn);
                return;
            }
            if (_engine.IsRunning(game.Id))
            {
                _toasts.Push(game.Name + " is already running.", ToastKind.Info);
                return;
            }

            _busy = true;
            try
            {
                int minutes = Math.Max(1, Math.Min(180, _prefs.Duration));
                _engine.Start(game, exe, minutes);
                if (_prefs.Sound) Sound.Start();
                _toasts.Push(game.Name + " launched — " + minutes + " min.", ToastKind.Success);
                if (_prefs.Rpc && _prefs.RpcClientId.Length > 0) Rpc.Set(_prefs.RpcClientId, game.Name);
            }
            catch (Exception err)
            {
                _toasts.Push(err.Message, ToastKind.Error);
            }
            finally
            {
                _busy = false;
                RefreshList();
            }
        }

        private void Stop(string gameId)
        {
            Session session = _engine.Snapshot().FirstOrDefault(s => s.Game.Id == gameId);
            _engine.Stop(gameId);
            if (_prefs.Sound) Sound.Stop();
            _toasts.Push((session != null ? session.Game.Name : "Session") + " stopped.", ToastKind.Info);
            RefreshList();
        }

        private void StopAll()
        {
            _engine.StopAll();
            _toasts.Push("All sessions stopped.", ToastKind.Info);
            RefreshList();
        }

        private void OnCompleted(Session session)
        {
            if (_prefs.Sound) Sound.Done();
            _toasts.Push("Quest completed for " + session.Game.Name + ".", ToastKind.Success);
            if (_prefs.Rpc) Rpc.Clear();
        }

        private void OpenSettings()
        {
            if (_overlay != null) return;
            _overlay = new SettingsOverlay(_prefs);
            _overlay.CloseRequested += CloseSettings;
            _overlay.OpenFolderRequested += OpenFolder;
            _overlay.RefreshRequested += () => { _toasts.Push("Refreshing the catalogue…", ToastKind.Info); _catalog.LoadAsync().ContinueWith(task => PostRefresh()); };
            _overlay.CleanRequested += CleanRunners;
            _overlay.PrefsChanged += () => { PrefsStore.Save(_prefs); _dock.Duration = Math.Min(60, _prefs.Duration); Invalidate(); };
            _overlay.SetBounds(0, 0, Width, Height);
            Controls.Add(_overlay);
            _overlay.BringToFront();
            _toasts.BringToFront();
        }

        private void CloseSettings()
        {
            if (_overlay == null) return;
            Controls.Remove(_overlay);
            _overlay.Dispose();
            _overlay = null;
            Invalidate();
        }

        private void OpenFolder()
        {
            try { Process.Start(Paths.GamesDir); }
            catch (Exception err) { _toasts.Push(err.Message, ToastKind.Error); }
        }

        private void CleanRunners()
        {
            _engine.ClearGames();
            _toasts.Push("Runners removed.", ToastKind.Success);
            RefreshList();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.F && e.Control)
            {
                _search.Focus();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape && _overlay != null)
            {
                CloseSettings();
            }
            else if (e.KeyCode == Keys.D && e.Control)
            {
                _dockOpen = !_dockOpen;
                LayoutChildren();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_prefs.Effects) _backdrop.SetPointer(e.Location);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Y < 54)
            {
                ReleaseCapture();
                SendMessage(Handle, WmNcLButtonDown, HtCaption, 0);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            try
            {
                PaintSurface(e.Graphics);
            }
            catch
            {
            }
        }

        private void PaintSurface(Graphics g)
        {
            try
            {
                Theme.Prepare(g);

            if (_prefs.Effects) _backdrop.Paint(g, ClientRectangle);
            else using (SolidBrush brush = new SolidBrush(Theme.Bg)) g.FillRectangle(brush, ClientRectangle);

            RectangleF mark = new RectangleF(18, 12, 30, 30);
            using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                new System.Drawing.Drawing2D.LinearGradientBrush(mark, Theme.Accent, Theme.Accent2, 45f))
            {
                Theme.FillRound(g, mark, 10f, brush);
            }
            using (Pen pen = new Pen(Color.FromArgb(240, 255, 255, 255), 2f))
            {
                g.DrawArc(pen, mark.X + 9, mark.Y + 9, 12, 12, 0f, 280f);
            }

            SizeF firstName = g.MeasureString("Zach", Theme.H1);
            SizeF secondName = g.MeasureString("Free Orbs", Theme.H1);
            float nameX = 58f;

            Theme.DrawText(g, "Zach", Theme.H1, Theme.Text, new RectangleF(nameX, 12, firstName.Width + 4f, 30), StringAlignment.Near);
            nameX += firstName.Width + 1f;
            Theme.DrawText(g, "Free Orbs", Theme.H1, Theme.TextDim, new RectangleF(nameX, 12, secondName.Width + 6f, 30), StringAlignment.Near);
            nameX += secondName.Width + 8f;

            RectangleF tag = new RectangleF(nameX, 20, 48, 16);
            Theme.FillRound(g, tag, 8f, Color.FromArgb(18, Theme.Accent2));
            Theme.DrawText(g, "private", Theme.Tiny, Theme.Accent2, tag, StringAlignment.Center);

            Theme.DrawText(g, "Finish your quests.", Theme.H1, Theme.Text,
                new RectangleF(18, 66, 520, 32), StringAlignment.Near);
            Theme.DrawText(g, "Without installing a single game. Pick one, launch it, let it run "
                + _prefs.Duration + " minutes.", Theme.Small, Theme.TextFaint,
                new RectangleF(18, 100, 560, 18), StringAlignment.Near);

            RectangleF status = new RectangleF(Width - 190, 74, 172, 26);
            Theme.FillRound(g, status, 13f, _discordOn ? Color.FromArgb(22, Theme.Good) : Theme.Surface);
            Theme.StrokeRound(g, status, 13f, _discordOn ? Color.FromArgb(80, Theme.Good) : Theme.Border, 1f);
            using (SolidBrush dot = new SolidBrush(_discordOn ? Theme.Good : Theme.TextFaint))
            {
                g.FillEllipse(dot, status.X + 12, status.Y + 10, 6, 6);
            }
            Theme.DrawText(g, _discordOn ? "Discord detected" : "Discord not found",
                Theme.Tiny, _discordOn ? Color.FromArgb(255, 190, 150) : Theme.TextDim,
                new RectangleF(status.X + 24, status.Y, status.Width - 30, status.Height), StringAlignment.Near);

                Theme.DrawText(g, _catalog.All.Count + " detectable games · " + _engine.Snapshot().Count + " active session(s)",
                    Theme.Tiny, Theme.TextFaint, new RectangleF(18, Height - 34, 420, 16), StringAlignment.Near);
            }
            catch
            {
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Rpc.Clear();
            _engine.StopAll();
            _engine.Dispose();
            _frame.Stop();
            _discord.Stop();
            PrefsStore.Save(_prefs);
            base.OnFormClosing(e);
        }
    }
}
