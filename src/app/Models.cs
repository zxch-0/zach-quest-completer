using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace ZachFreeOrbs
{
    internal sealed class Executable
    {
        public string Os = string.Empty;
        public string Name = string.Empty;
    }

    internal sealed class Game
    {
        public string Id = string.Empty;
        public string Name = string.Empty;
        public List<string> Aliases = new List<string>();
        public List<Executable> Executables = new List<Executable>();
        public string Icon = string.Empty;
        public bool Hook;
    }

    internal sealed class Session
    {
        public Game Game;
        public string Path;
        public int Pid;
        public DateTime Started;
        public TimeSpan Duration;
        public Process Process;

        public TimeSpan Remaining
        {
            get
            {
                TimeSpan left = Started + Duration - DateTime.UtcNow;
                return left < TimeSpan.Zero ? TimeSpan.Zero : left;
            }
        }

        public float Progress
        {
            get
            {
                if (Duration.TotalMilliseconds <= 0) return 1f;
                double ratio = (DateTime.UtcNow - Started).TotalMilliseconds / Duration.TotalMilliseconds;
                return (float)Math.Max(0d, Math.Min(1d, ratio));
            }
        }
    }

    internal sealed class Prefs
    {
        public int Duration = 15;
        public bool Effects = true;
        public bool Sound = true;
        public bool Rpc;
        public string RpcClientId = string.Empty;
        public bool Onboarded;
    }
}
