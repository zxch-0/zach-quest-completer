using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            bool created;
            using (Mutex mutex = new Mutex(true, "ZachFreeOrbs.SingleInstance", out created))
            {
                if (!created)
                {
                    MessageBox.Show("Zach Free Orbs is already running.", "Zach Free Orbs",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Paths.Ensure();

                using (SplashForm splash = new SplashForm())
                {
                    splash.Show();
                    Stopwatch watch = Stopwatch.StartNew();
                    while (watch.ElapsedMilliseconds < 1250)
                    {
                        Application.DoEvents();
                        Thread.Sleep(15);
                    }
                    splash.Close();
                }

                Application.Run(new MainForm());
            }
        }
    }
}
