using System.Diagnostics;

namespace CocoStrap.Core
{
    public class Launcher
    {
        private Updater updater = new Updater();

        public async Task<bool> Launch(string cookie = null)
        {
            string exePath = updater.GetRobloxPath();
            if (!File.Exists(exePath))
            {
                await updater.PerformUpdate();
                exePath = updater.GetRobloxPath();
            }

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = exePath,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            if (!string.IsNullOrEmpty(cookie))
                startInfo.EnvironmentVariables["ROBLOSECURITY"] = cookie;

            try
            {
                Process.Start(startInfo);
                return true;
            }
            catch { return false; }
        }
    }
}