using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ZachFreeOrbs
{
    internal static class PrefsStore
    {
        public static Prefs Load()
        {
            Prefs prefs = new Prefs();
            try
            {
                if (!File.Exists(Paths.PrefsFile)) return prefs;
                foreach (string line in File.ReadAllLines(Paths.PrefsFile))
                {
                    int split = line.IndexOf('=');
                    if (split <= 0) continue;
                    string key = line.Substring(0, split).Trim();
                    string value = line.Substring(split + 1).Trim();
                    switch (key)
                    {
                        case "duration":
                            int minutes;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out minutes))
                                prefs.Duration = Math.Max(1, Math.Min(180, minutes));
                            break;
                        case "effects":
                            prefs.Effects = value == "1";
                            break;
                        case "sound":
                            prefs.Sound = value == "1";
                            break;
                        case "rpc":
                            prefs.Rpc = value == "1";
                            break;
                        case "rpcClientId":
                            prefs.RpcClientId = value;
                            break;
                        case "onboarded":
                            prefs.Onboarded = value == "1";
                            break;
                    }
                }
            }
            catch
            {
            }
            return prefs;
        }

        public static void Save(Prefs prefs)
        {
            try
            {
                List<string> lines = new List<string>
                {
                    "duration=" + prefs.Duration.ToString(CultureInfo.InvariantCulture),
                    "effects=" + (prefs.Effects ? "1" : "0"),
                    "sound=" + (prefs.Sound ? "1" : "0"),
                    "rpc=" + (prefs.Rpc ? "1" : "0"),
                    "rpcClientId=" + prefs.RpcClientId,
                    "onboarded=" + (prefs.Onboarded ? "1" : "0")
                };
                File.WriteAllLines(Paths.PrefsFile, lines);
            }
            catch
            {
            }
        }
    }
}
