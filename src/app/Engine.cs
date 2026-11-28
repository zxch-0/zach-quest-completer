using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal sealed class Engine
    {
        private readonly Dictionary<string, Session> _sessions = new Dictionary<string, Session>();
        private readonly Timer _tick;

        public event Action<Session> Completed;
        public event Action Changed;

        public Engine()
        {
            _tick = new Timer { Interval = 500 };
            _tick.Tick += OnTick;
            _tick.Start();
        }

        public List<Session> Snapshot()
        {
            Prune();
            return _sessions.Values.OrderBy(session => session.Started).ToList();
        }

        public bool IsRunning(string gameId)
        {
            return _sessions.ContainsKey(gameId);
        }

        private void Prune()
        {
            List<string> dead = new List<string>();
            foreach (KeyValuePair<string, Session> pair in _sessions)
            {
                try
                {
                    if (pair.Value.Process.HasExited) dead.Add(pair.Key);
                }
                catch
                {
                    dead.Add(pair.Key);
                }
            }
            foreach (string id in dead) _sessions.Remove(id);
        }

        private void OnTick(object sender, EventArgs e)
        {
            bool changed = false;
            foreach (Session session in _sessions.Values.ToList())
            {
                if (session.Remaining > TimeSpan.Zero) continue;
                Stop(session.Game.Id);
                changed = true;
                Action<Session> handler = Completed;
                if (handler != null) handler(session);
            }
            if (changed && Changed != null) Changed();
        }

        public Session Start(Game game, string exe, int minutes)
        {
            Session existing;
            if (_sessions.TryGetValue(game.Id, out existing))
            {
                try
                {
                    if (!existing.Process.HasExited) return existing;
                }
                catch
                {
                }
                _sessions.Remove(game.Id);
            }

            if (!File.Exists(Paths.Runner)) throw new Exception("Runner missing. Reinstall the app.");

            string folder = Path.Combine(Paths.GamesDir, Paths.Sanitize(game.Id));
            string relative = Paths.RelativeExe(exe);
            string target = Path.Combine(folder, relative);
            string parent = Path.GetDirectoryName(target);
            Directory.CreateDirectory(parent);

            if (!File.Exists(target)) File.Copy(Paths.Runner, target, true);

            string marker = Path.Combine(parent, ".nebula-stop");
            if (File.Exists(marker)) File.Delete(marker);

            ProcessStartInfo info = new ProcessStartInfo(target)
            {
                WorkingDirectory = parent,
                UseShellExecute = false
            };
            Process process = Process.Start(info);
            if (process == null) throw new Exception("The stand-in process could not be started.");

            Session session = new Session
            {
                Game = game,
                Path = target,
                Pid = process.Id,
                Started = DateTime.UtcNow,
                Duration = TimeSpan.FromMinutes(Math.Max(1, Math.Min(180, minutes))),
                Process = process
            };
            _sessions[game.Id] = session;

            if (Changed != null) Changed();
            return session;
        }

        public void Stop(string gameId)
        {
            Session session;
            if (!_sessions.TryGetValue(gameId, out session)) return;
            _sessions.Remove(gameId);

            try
            {
                string marker = Path.Combine(Path.GetDirectoryName(session.Path), ".nebula-stop");
                File.WriteAllText(marker, "stop");
            }
            catch
            {
            }

            try
            {
                if (!session.Process.HasExited)
                {
                    session.Process.WaitForExit(250);
                    if (!session.Process.HasExited) session.Process.Kill();
                }
            }
            catch
            {
            }

            try
            {
                Process.Start(new ProcessStartInfo("taskkill", "/PID " + session.Pid + " /T /F")
                {
                    CreateNoWindow = true,
                    UseShellExecute = false
                });
            }
            catch
            {
            }

            if (Changed != null) Changed();
        }

        public void StopAll()
        {
            foreach (string id in _sessions.Keys.ToList()) Stop(id);
        }

        public void ClearGames()
        {
            StopAll();
            try
            {
                if (Directory.Exists(Paths.GamesDir)) Directory.Delete(Paths.GamesDir, true);
                Directory.CreateDirectory(Paths.GamesDir);
            }
            catch
            {
            }
        }

        public void Dispose()
        {
            _tick.Stop();
            _tick.Dispose();
        }
    }
}
