using System;
using System.Media;

namespace ZachFreeOrbs
{
    internal static class Sound
    {
        public static void Start()
        {
            Play(SystemSounds.Asterisk);
        }

        public static void Done()
        {
            Play(SystemSounds.Exclamation);
        }

        public static void Stop()
        {
            Play(SystemSounds.Beep);
        }

        private static void Play(SystemSound sound)
        {
            try
            {
                sound.Play();
            }
            catch
            {
            }
        }
    }
}
