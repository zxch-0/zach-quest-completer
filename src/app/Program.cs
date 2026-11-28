using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace ZachFreeOrbs
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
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

                    ServicePointManager.SecurityProtocol =
                        SecurityProtocolType.Tls12 | (SecurityProtocolType)12288;
                    ServicePointManager.DefaultConnectionLimit = 8;

                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                    Application.ThreadException += (s, e) => Report(e.Exception);
                    AppDomain.CurrentDomain.UnhandledException += (s, e) => Report(e.ExceptionObject as Exception);

                    Paths.Ensure();
                    ShowSplash();

                    Application.Run(new MainForm());
                }
            }
            catch (Exception err)
            {
                Report(err);
            }
        }

        private static void ShowSplash()
        {
            try
            {
                using (SplashForm splash = new SplashForm())
                {
                    splash.Show();
                    Stopwatch watch = Stopwatch.StartNew();
                    while (watch.ElapsedMilliseconds < 1200)
                    {
                        Application.DoEvents();
                        Thread.Sleep(15);
                    }
                    splash.Close();
                }
            }
            catch
            {
            }
        }

        private static void Report(Exception err)
        {
            if (err == null) return;
            string log = Path.Combine(Paths.DataDir, "crash.log");
            try
            {
                Directory.CreateDirectory(Paths.DataDir);
                File.AppendAllText(log,
                    DateTime.Now.ToString("s") + Environment.NewLine + err + Environment.NewLine + Environment.NewLine,
                    Encoding.UTF8);
            }
            catch
            {
            }

            try
            {
                MessageBox.Show(err.GetType().Name + ": " + err.Message + Environment.NewLine + Environment.NewLine
                        + "Details were written to:" + Environment.NewLine + log,
                    "Zach Free Orbs", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
            }
        }
    }
}
