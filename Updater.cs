using System.IO.Compression;
using System.Text.Json;

namespace CocoStrap.Core
{
    public class Updater
    {
        private string version;
        private string localPath;

        public async Task<bool> CheckForUpdate()
        {
            using HttpClient client = new HttpClient();
            string json = await client.GetStringAsync("https://clientsettingscdn.roblox.com/v2/client-version/WindowsPlayer");
            var doc = JsonDocument.Parse(json);
            version = doc.RootElement.GetProperty("clientVersionUpload").GetString();

            localPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roblox", "Versions", version);
            return !Directory.Exists(localPath);
        }

        public async Task PerformUpdate()
        {
            Directory.CreateDirectory(localPath);
            string manifestUrl = $"https://rbxcdn.com/{version}-rbxPkgManifest.txt";
            string manifest;
            using (HttpClient client = new HttpClient())
                manifest = await client.GetStringAsync(manifestUrl);

            foreach (string pkg in manifest.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string pkgUrl = $"https://rbxcdn.com/{version}-{pkg}";
                string pkgPath = Path.Combine(localPath, $"{pkg}.zip");
                using (HttpClient client = new HttpClient())
                using (var stream = await client.GetStreamAsync(pkgUrl))
                using (var fileStream = File.Create(pkgPath))
                    await stream.CopyToAsync(fileStream);

                ZipFile.ExtractToDirectory(pkgPath, localPath, true);
                File.Delete(pkgPath);
            }
        }

        public string GetRobloxPath() => Path.Combine(localPath, "RobloxPlayerBeta.exe");
    }
}