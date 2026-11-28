using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading.Tasks;

namespace ZachFreeOrbs
{
    internal static class IconCache
    {
        private static readonly Dictionary<string, Image> Loaded = new Dictionary<string, Image>();
        private static readonly HashSet<string> Pending = new HashSet<string>();

        public static Image Get(string gameId, string hash, Action onReady)
        {
            if (string.IsNullOrEmpty(hash)) return null;

            Image cached;
            if (Loaded.TryGetValue(gameId, out cached)) return cached;

            string file = Path.Combine(Paths.IconsDir, Paths.Sanitize(gameId) + ".png");
            if (File.Exists(file))
            {
                try
                {
                    using (FileStream stream = File.OpenRead(file))
                    using (Image image = Image.FromStream(stream))
                    {
                        Image copy = new Bitmap(image);
                        Loaded[gameId] = copy;
                        return copy;
                    }
                }
                catch
                {
                    return null;
                }
            }

            if (Pending.Contains(gameId)) return null;
            Pending.Add(gameId);

            string url = "https://cdn.discordapp.com/app-icons/" + gameId + "/" + hash + ".png?size=128";
            Task.Run(async () =>
            {
                try
                {
                    using (WebClient client = new WebClient())
                    {
                        byte[] bytes = await client.DownloadDataTaskAsync(url).ConfigureAwait(false);
                        File.WriteAllBytes(file, bytes);
                    }
                    if (onReady != null) onReady();
                }
                catch
                {
                }
                finally
                {
                    Pending.Remove(gameId);
                }
            });

            return null;
        }
    }
}
