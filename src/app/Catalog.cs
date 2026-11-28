using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace ZachFreeOrbs
{
    internal sealed class Catalog
    {
        private const string Endpoint = "https://discord.com/api/v9/applications/detectable";

        public List<Game> All = new List<Game>();
        public HashSet<string> Favorites = new HashSet<string>();
        public string Platform = "win";
        public string Error = string.Empty;
        public bool Loading;

        private static readonly Dictionary<string, string[]> OsByPlatform = new Dictionary<string, string[]>
        {
            { "win", new[] { "win32" } },
            { "mac", new[] { "darwin" } },
            { "linux", new[] { "linux" } }
        };

        public Catalog()
        {
            LoadFavorites();
            Platform = DetectPlatform();
        }

        private static string DetectPlatform()
        {
            switch (Environment.OSVersion.Platform)
            {
                case PlatformID.MacOSX: return "mac";
                case PlatformID.Unix: return "linux";
                default: return "win";
            }
        }

        public string ExeFor(Game game)
        {
            string[] accepted = OsByPlatform[Platform];
            foreach (Executable executable in game.Executables)
            {
                if (Array.IndexOf(accepted, executable.Os) >= 0) return executable.Name;
            }
            return null;
        }

        private void LoadFavorites()
        {
            try
            {
                if (!File.Exists(Paths.FavoritesFile)) return;
                foreach (string line in File.ReadAllLines(Paths.FavoritesFile))
                {
                    string id = line.Trim();
                    if (id.Length > 0) Favorites.Add(id);
                }
            }
            catch
            {
            }
        }

        public void SaveFavorites()
        {
            try
            {
                File.WriteAllLines(Paths.FavoritesFile, Favorites.ToArray());
            }
            catch
            {
            }
        }

        public void ToggleFavorite(string id)
        {
            if (!Favorites.Remove(id)) Favorites.Add(id);
            SaveFavorites();
        }

        public async Task LoadAsync()
        {
            Loading = true;
            Error = string.Empty;
            try
            {
                if (All.Count == 0) LoadCache();
                string payload = await DownloadAsync().ConfigureAwait(false);
                List<Game> fresh = Parse(payload);
                if (fresh.Count > 0)
                {
                    All = fresh;
                    try { File.WriteAllText(Paths.CatalogCache, payload, Encoding.UTF8); } catch { }
                }
            }
            catch (Exception err)
            {
                if (All.Count == 0) Error = err.Message;
            }
            finally
            {
                Loading = false;
            }
        }

        private static async Task<string> DownloadAsync()
        {
            using (WebClient client = new WebClient())
            {
                client.Headers[HttpRequestHeader.UserAgent] = "ZachFreeOrbs/1.0";
                client.Headers[HttpRequestHeader.Accept] = "application/json";
                client.Encoding = Encoding.UTF8;
                return await client.DownloadStringTaskAsync(Endpoint).ConfigureAwait(false);
            }
        }

        private void LoadCache()
        {
            try
            {
                if (!File.Exists(Paths.CatalogCache)) return;
                List<Game> cached = Parse(File.ReadAllText(Paths.CatalogCache, Encoding.UTF8));
                if (cached.Count > 0) All = cached;
            }
            catch
            {
            }
        }

        public static List<Game> Parse(string json)
        {
            List<Game> result = new List<Game>();
            try
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                serializer.MaxJsonLength = int.MaxValue;
                object[] rows = serializer.DeserializeObject(json) as object[];
                if (rows == null) return result;

                foreach (object row in rows)
                {
                    Dictionary<string, object> entry = row as Dictionary<string, object>;
                    if (entry == null) continue;

                    string id = Str(entry, "id");
                    string name = Str(entry, "name");
                    if (id.Length == 0 || name.Length == 0) continue;

                    Game game = new Game
                    {
                        Id = id,
                        Name = name,
                        Icon = Str(entry, "icon"),
                        Hook = Bool(entry, "hook")
                    };

                    object[] aliases = Value(entry, "aliases") as object[];
                    if (aliases != null)
                    {
                        foreach (object alias in aliases)
                        {
                            string value = alias as string;
                            if (!string.IsNullOrWhiteSpace(value)) game.Aliases.Add(value);
                        }
                    }

                    object[] executables = Value(entry, "executables") as object[];
                    if (executables != null)
                    {
                        foreach (object raw in executables)
                        {
                            Dictionary<string, object> executable = raw as Dictionary<string, object>;
                            if (executable == null) continue;
                            string os = Str(executable, "os");
                            string exe = Str(executable, "name");
                            if (os.Length == 0 || exe.Trim().Length == 0) continue;
                            game.Executables.Add(new Executable { Os = os, Name = exe });
                        }
                    }

                    if (game.Executables.Count > 0) result.Add(game);
                }
            }
            catch
            {
            }

            result.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));
            return result;
        }

        private static object Value(Dictionary<string, object> source, string key)
        {
            object value;
            return source.TryGetValue(key, out value) ? value : null;
        }

        private static string Str(Dictionary<string, object> source, string key)
        {
            object value = Value(source, key);
            if (value == null) return string.Empty;
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private static bool Bool(Dictionary<string, object> source, string key)
        {
            object value = Value(source, key);
            if (value is bool) return (bool)value;
            return false;
        }

        private static string Normalize(string value)
        {
            string decomposed = value.Normalize(NormalizationForm.FormD);
            StringBuilder builder = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    builder.Append(char.ToLowerInvariant(c));
            }
            return builder.ToString().Trim();
        }

        private static int Score(Game game, string needle)
        {
            string name = Normalize(game.Name);
            if (name == needle) return 100;
            if (name.StartsWith(needle, StringComparison.Ordinal)) return 80;
            if (name.IndexOf(needle, StringComparison.Ordinal) >= 0) return 60;
            foreach (string alias in game.Aliases)
            {
                if (Normalize(alias).IndexOf(needle, StringComparison.Ordinal) >= 0) return 40;
            }
            foreach (Executable executable in game.Executables)
            {
                if (Normalize(executable.Name).IndexOf(needle, StringComparison.Ordinal) >= 0) return 20;
            }
            return 0;
        }

        public List<Game> Filter(string query, bool onlyFavorites, int sortMode)
        {
            IEnumerable<Game> list = All.Where(game => ExeFor(game) != null);
            if (onlyFavorites) list = list.Where(game => Favorites.Contains(game.Id));

            string needle = Normalize(query ?? string.Empty);
            if (needle.Length > 0)
            {
                list = list
                    .Select(game => new { Game = game, Rank = Score(game, needle) })
                    .Where(entry => entry.Rank > 0)
                    .OrderByDescending(entry => entry.Rank)
                    .ThenBy(entry => entry.Game.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(entry => entry.Game);
            }
            else if (sortMode == 0)
            {
                list = list
                    .OrderBy(game => Favorites.Contains(game.Id) ? 0 : 1)
                    .ThenBy(game => game.Name, StringComparer.OrdinalIgnoreCase);
            }

            if (sortMode == 1) list = list.OrderBy(game => game.Name, StringComparer.OrdinalIgnoreCase);
            if (sortMode == 2) list = list.OrderByDescending(game => game.Name, StringComparer.OrdinalIgnoreCase);

            return list.ToList();
        }
    }
}
