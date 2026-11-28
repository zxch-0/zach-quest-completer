using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class SettingsOverlay : Control
    {
        private readonly Prefs _prefs;
        private readonly List<Rectangle> _toggles = new List<Rectangle>();
        private readonly List<string> _toggleKeys = new List<string>();
        private Rectangle _close;
        private Rectangle _openFolder;
        private Rectangle _refresh;
        private Rectangle _clean;
        private Rectangle _durationField;
        private Rectangle _panel;
        private bool _editingDuration;

        public event Action CloseRequested;
        public event Action OpenFolderRequested;
        public event Action RefreshRequested;
        public event Action CleanRequested;
        public event Action PrefsChanged;

        public SettingsOverlay(Prefs prefs)
        {
            _prefs = prefs;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;
            Dock = DockStyle.Fill;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Theme.Prepare(g);

            using (SolidBrush scrim = new SolidBrush(Color.FromArgb(160, 5, 5, 10)))
            {
                g.FillRectangle(scrim, ClientRectangle);
            }

            int width = Math.Min(480, Width - 48);
            int height = 470;
            _panel = new Rectangle((Width - width) / 2, (Height - height) / 2, width, height);

            Theme.FillRound(g, _panel, 22f, Theme.SurfaceSolid);
            Theme.StrokeRound(g, _panel, 22f, Theme.BorderStrong, 1f);

            Theme.DrawText(g, "Settings", Theme.H1, Theme.Text, new Rectangle(_panel.X + 20, _panel.Y + 16, 200, 26), StringAlignment.Near);
            _close = new Rectangle(_panel.Right - 44, _panel.Y + 16, 26, 26);
            Theme.FillRound(g, _close, 9f, Color.FromArgb(16, 255, 255, 255));
            Theme.DrawText(g, "×", Theme.H2, Theme.TextDim, _close, StringAlignment.Center);

            _toggles.Clear();
            _toggleKeys.Clear();

            int y = _panel.Y + 56;
            y = Row(g, y, "Visual effects", "Animated aurora, cursor glow, reveals. Off keeps it flat.", "effects", _prefs.Effects);
            y = Row(g, y, "Sounds", "Short feedback on launch and on completion.", "sound", _prefs.Sound);

            Theme.DrawText(g, "Default duration", Theme.Small, Theme.Text, new Rectangle(_panel.X + 20, y, 200, 16), StringAlignment.Near);
            Theme.DrawText(g, "In minutes, between 1 and 180.", Theme.Tiny, Theme.TextFaint, new Rectangle(_panel.X + 20, y + 16, 240, 14), StringAlignment.Near);
            _durationField = new Rectangle(_panel.Right - 120, y, 100, 30);
            Theme.FillRound(g, _durationField, 10f, Color.FromArgb(14, 255, 255, 255));
            Theme.StrokeRound(g, _durationField, 10f, Theme.Border, 1f);
            Theme.DrawText(g, _prefs.Duration.ToString(), Theme.MonoBig, Theme.Text, _durationField, StringAlignment.Center);
            y += 52;

            y = Row(g, y, "Rich Presence (experimental)", "Publishes an activity over the Discord IPC.", "rpc", _prefs.Rpc);

            Theme.DrawText(g, "Application ID", Theme.Small, Theme.Text, new Rectangle(_panel.X + 20, y, 200, 16), StringAlignment.Near);
            Theme.DrawText(g, "Discord identifier used for the activity.", Theme.Tiny, Theme.TextFaint, new Rectangle(_panel.X + 20, y + 16, 260, 14), StringAlignment.Near);
            Rectangle idField = new Rectangle(_panel.Right - 220, y, 200, 30);
            Theme.FillRound(g, idField, 10f, Color.FromArgb(14, 255, 255, 255));
            Theme.StrokeRound(g, idField, 10f, Theme.Border, 1f);
            Theme.DrawText(g, _prefs.RpcClientId.Length == 0 ? "356875221078245376" : _prefs.RpcClientId,
                Theme.Mono, _prefs.RpcClientId.Length == 0 ? Theme.TextFaint : Theme.Text, idField, StringAlignment.Center);
            y += 52;

            _openFolder = new Rectangle(_panel.X + 20, y, 130, 32);
            _refresh = new Rectangle(_panel.X + 158, y, 140, 32);
            _clean = new Rectangle(_panel.X + 306, y, 134, 32);
            ActionButton(g, _openFolder, "Runners folder");
            ActionButton(g, _refresh, "Refresh catalogue");
            ActionButton(g, _clean, "Clean runners");

            Theme.DrawText(g, "Zach Free Orbs · private build, not affiliated with Discord", Theme.Tiny, Theme.TextFaint,
                new Rectangle(_panel.X, _panel.Bottom - 34, _panel.Width, 16), StringAlignment.Center);
        }

        private int Row(Graphics g, int y, string title, string description, string key, bool value)
        {
            Theme.DrawText(g, title, Theme.Small, Theme.Text, new Rectangle(_panel.X + 20, y, 250, 16), StringAlignment.Near);
            Theme.DrawText(g, description, Theme.Tiny, Theme.TextFaint, new Rectangle(_panel.X + 20, y + 16, 280, 14), StringAlignment.Near);

            Rectangle toggle = new Rectangle(_panel.Right - 58, y + 2, 38, 21);
            Theme.FillRound(g, toggle, 10f, value ? Theme.Accent : Color.FromArgb(36, 255, 255, 255));
            using (SolidBrush knob = new SolidBrush(Color.White))
            {
                int knobX = value ? toggle.Right - 18 : toggle.X + 3;
                g.FillEllipse(knob, knobX, toggle.Y + 3, 15, 15);
            }

            _toggles.Add(toggle);
            _toggleKeys.Add(key);
            return y + 46;
        }

        private void ActionButton(Graphics g, Rectangle rect, string label)
        {
            Theme.FillRound(g, rect, 10f, Color.FromArgb(16, 255, 255, 255));
            Theme.StrokeRound(g, rect, 10f, Theme.Border, 1f);
            Theme.DrawText(g, label, Theme.Tiny, Theme.TextDim, rect, StringAlignment.Center);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (!_panel.Contains(e.Location) || _close.Contains(e.Location))
            {
                Action close = CloseRequested;
                if (close != null) close();
                return;
            }

            for (int i = 0; i < _toggles.Count; i++)
            {
                if (!_toggles[i].Contains(e.Location)) continue;
                switch (_toggleKeys[i])
                {
                    case "effects": _prefs.Effects = !_prefs.Effects; break;
                    case "sound": _prefs.Sound = !_prefs.Sound; break;
                    case "rpc": _prefs.Rpc = !_prefs.Rpc; break;
                }
                Action changed = PrefsChanged;
                if (changed != null) changed();
                Invalidate();
                return;
            }

            if (_durationField.Contains(e.Location))
            {
                _editingDuration = true;
                Invalidate();
                return;
            }

            if (_openFolder.Contains(e.Location)) { Fire(OpenFolderRequested); return; }
            if (_refresh.Contains(e.Location)) { Fire(RefreshRequested); return; }
            if (_clean.Contains(e.Location)) { Fire(CleanRequested); return; }
        }

        private static void Fire(Action handler)
        {
            if (handler != null) handler();
        }

        public bool EditingDuration
        {
            get { return _editingDuration; }
            set { _editingDuration = value; }
        }

        public void NudgeDuration(int delta)
        {
            _prefs.Duration = Math.Max(1, Math.Min(180, _prefs.Duration + delta));
            Action changed = PrefsChanged;
            if (changed != null) changed();
            Invalidate();
        }
    }
}
