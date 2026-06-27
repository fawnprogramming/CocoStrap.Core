using System.Text.Json;

namespace CocoStrap.Core
{
    public class FastFlagManager
    {
        private string configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CocoStrap", "FastFlags.json");
        private Dictionary<string, string> flags = new Dictionary<string, string>();

        public FastFlagManager()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(configPath));
            if (File.Exists(configPath))
                flags = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(configPath)) ?? new Dictionary<string, string>();
        }

        public void Set(string key, string value)
        {
            flags[key] = value;
            Save();
        }

        public string Get(string key) => flags.ContainsKey(key) ? flags[key] : null;

        public void Import(string json)
        {
            var imported = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
            foreach (var kv in imported)
                flags[kv.Key] = kv.Value;
            Save();
        }

        public string Export() => JsonSerializer.Serialize(flags, new JsonSerializerOptions { WriteIndented = true });

        public void Apply()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string path = Path.Combine(appData, "Roblox", "Versions", "ClientSettings", "ClientAppSettings.json");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, Export());
        }

        private void Save() => File.WriteAllText(configPath, Export());
    }
}