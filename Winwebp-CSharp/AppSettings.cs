using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Winwebp
{
    public class AppSettings
    {
        public int Quality { get; set; } = 80;
        public bool Lossless { get; set; } = false;
        public string ResizeMode { get; set; } = "none"; // none, percentage, max_width, max_height, fixed
        public int ResizePercentage { get; set; } = 50;
        public int MaxWidth { get; set; } = 1920;
        public int MaxHeight { get; set; } = 1080;
        public int FixedWidth { get; set; } = 800;
        public int FixedHeight { get; set; } = 600;
        public bool KeepAspectRatio { get; set; } = true;
        public string OutputMode { get; set; } = "same"; // same, subfolder, custom
        public string CustomOutputFolder { get; set; } = "";
        public string LastPreset { get; set; } = "Web Optimized";
        public int WindowWidth { get; set; } = 900;
        public int WindowHeight { get; set; } = 650;
        public int WindowX { get; set; } = -1;
        public int WindowY { get; set; } = -1;
        public bool ContextMenuEnabled { get; set; } = false;

        private static string ConfigPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Winwebp", "config.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    var json = File.ReadAllText(ConfigPath);
                    return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch { }
            return new AppSettings();
        }

        public void Save()
        {
            try
            {
                var dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
                var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigPath, json);
            }
            catch { }
        }
    }

    public class Preset
    {
        public string Name { get; set; } = "";
        public int Quality { get; set; } = 80;
        public bool Lossless { get; set; } = false;
        public string ResizeMode { get; set; } = "none";
        public int ResizePercentage { get; set; } = 50;
        public int MaxWidth { get; set; } = 1920;
        public int MaxHeight { get; set; } = 1080;
        public int FixedWidth { get; set; } = 800;
        public int FixedHeight { get; set; } = 600;
        public bool KeepAspectRatio { get; set; } = true;
    }

    public class PresetManager
    {
        private Dictionary<string, Preset> _presets = new();

        private static readonly Dictionary<string, Preset> DefaultPresets = new()
        {
            ["Web Optimized"] = new Preset { Name = "Web Optimized", Quality = 80, ResizeMode = "max_width", MaxWidth = 1920 },
            ["High Quality"] = new Preset { Name = "High Quality", Quality = 95, ResizeMode = "none" },
            ["Thumbnail"] = new Preset { Name = "Thumbnail", Quality = 75, ResizeMode = "fixed", FixedWidth = 150, FixedHeight = 150 },
            ["Social Media"] = new Preset { Name = "Social Media", Quality = 85, ResizeMode = "max_width", MaxWidth = 1200 }
        };

        private static string PresetsPath => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Winwebp", "presets.json");

        public PresetManager()
        {
            foreach (var p in DefaultPresets) _presets[p.Key] = p.Value;
            Load();
        }

        private void Load()
        {
            try
            {
                if (File.Exists(PresetsPath))
                {
                    var json = File.ReadAllText(PresetsPath);
                    var saved = JsonSerializer.Deserialize<Dictionary<string, Preset>>(json);
                    if (saved != null)
                    {
                        foreach (var p in saved) _presets[p.Key] = p.Value;
                    }
                }
            }
            catch { }
        }

        public void Save()
        {
            try
            {
                var dir = Path.GetDirectoryName(PresetsPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir!);
                var json = JsonSerializer.Serialize(_presets, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(PresetsPath, json);
            }
            catch { }
        }

        public IEnumerable<string> GetPresetNames() => _presets.Keys;
        public Preset? GetPreset(string name) => _presets.TryGetValue(name, out var p) ? p : null;
        public bool IsBuiltIn(string name) => DefaultPresets.ContainsKey(name);

        public void AddPreset(Preset preset)
        {
            _presets[preset.Name] = preset;
            Save();
        }

        public bool DeletePreset(string name)
        {
            if (IsBuiltIn(name)) return false;
            if (_presets.Remove(name)) { Save(); return true; }
            return false;
        }
    }
}
