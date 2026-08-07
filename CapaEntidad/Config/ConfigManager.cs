using System;
using System.IO;
using System.Text.Json;

namespace CapaEntidad.Config
{
    public static class ConfigManager
    {
        private static readonly string _path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "AMELIA", "config.json");

        public static string AppDataDirectory => Path.GetDirectoryName(_path)!;

        public static string GetAssetPath(string fileName)
        {
            return Path.Combine(AppDataDirectory, "Assets", fileName);
        }

        private static AppConfigData? _cache;

        public static AppConfigData Load()
        {
            if (_cache != null) return _cache;
            try
            {
                if (File.Exists(_path))
                {
                    string json = File.ReadAllText(_path);
                    _cache = JsonSerializer.Deserialize<AppConfigData>(json) 
                             ?? new AppConfigData();
                    return _cache;
                }
            }
            catch { }
            _cache = new AppConfigData();
            return _cache;
        }

        public static void Save(AppConfigData data)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
                string json = JsonSerializer.Serialize(data, 
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_path, json);
                _cache = data;
            }
            catch { }
        }

        public static void InvalidarCache() => _cache = null;
    }
}
