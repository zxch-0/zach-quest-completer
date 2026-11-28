using System;
using System.IO;

namespace ZachFreeOrbs
{
    internal static class Paths
    {
        public static string AppDir
        {
            get { return AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\'); }
        }

        public static string DataDir
        {
            get { return Path.Combine(AppDir, "data"); }
        }

        public static string IconsDir
        {
            get { return Path.Combine(DataDir, "icons"); }
        }

        public static string GamesDir
        {
            get { return Path.Combine(AppDir, "games"); }
        }

        public static string Runner
        {
            get { return Path.Combine(AppDir, "runner.exe"); }
        }

        public static string PrefsFile
        {
            get { return Path.Combine(DataDir, "prefs.ini"); }
        }

        public static string FavoritesFile
        {
            get { return Path.Combine(DataDir, "favorites.txt"); }
        }

        public static string CatalogCache
        {
            get { return Path.Combine(DataDir, "games.json"); }
        }

        public static string CatalogSeed
        {
            get { return Path.Combine(DataDir, "games.seed.json"); }
        }

        public static void Ensure()
        {
            Directory.CreateDirectory(DataDir);
            Directory.CreateDirectory(IconsDir);
            Directory.CreateDirectory(GamesDir);
        }

        public static string Sanitize(string segment)
        {
            char[] buffer = segment.ToCharArray();
            for (int i = 0; i < buffer.Length; i++)
            {
                char c = buffer[i];
                bool ok = char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == '.';
                if (!ok) buffer[i] = '_';
            }
            string result = new string(buffer).Trim('.');
            return result.Length == 0 ? "game" : result;
        }

        public static string RelativeExe(string exe)
        {
            string normalized = exe.Replace('/', '\\');
            string[] parts = normalized.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            string result = string.Empty;
            foreach (string part in parts)
            {
                if (part == "." || part == "..") continue;
                result = result.Length == 0 ? Sanitize(part) : Path.Combine(result, Sanitize(part));
            }
            return result.Length == 0 ? "game.exe" : result;
        }
    }
}
