using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CurtainTagPro
{
    public class MapEntry
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public MapEntry() { }
        public MapEntry(string key, string value) { Key = key; Value = value; }
    }

    public class AppConfig
    {
        /// <summary>Legacy field kept for JSON round-trip compat. No longer used.</summary>
        public double DimensionSpacing { get; set; } = 1.5;

        /// <summary>
        /// Gap between dimension rows in millimetres measured on the printed sheet.
        /// Converted to Revit feet at runtime using the active view scale so the
        /// rows always look the same regardless of drawing scale.
        /// </summary>
        public double DimensionRowGapMM { get; set; } = 12.0;

        public string SelectedDimensionTypeName { get; set; } = "";
        public List<MapEntry> STCMap { get; set; } = new List<MapEntry>();
        public List<MapEntry> ConditionMap { get; set; } = new List<MapEntry>();
    }

    public static class ConfigManager
    {
        private static readonly string AppDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CurtainTagPro");
        private static readonly string ConfigFilePath = Path.Combine(AppDataFolder, "config.json");

        public static AppConfig Load()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                {
                    string json = File.ReadAllText(ConfigFilePath);
                    var config = JsonSerializer.Deserialize<AppConfig>(json);
                    return config ?? GetDefaultConfig();
                }
            }
            catch (Exception)
            {
                // Return defaults if parsing fails
            }

            return GetDefaultConfig();
        }

        public static void Save(AppConfig config)
        {
            try
            {
                if (!Directory.Exists(AppDataFolder))
                {
                    Directory.CreateDirectory(AppDataFolder);
                }

                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFilePath, json);
            }
            catch (Exception)
            {
                // Silent catch, in a real app might log it
            }
        }

        private static AppConfig GetDefaultConfig()
        {
            return new AppConfig
            {
                DimensionSpacing = 1.5,
                DimensionRowGapMM = 8.0,
                SelectedDimensionTypeName = "",
                STCMap = new List<MapEntry>
                {
                    new MapEntry("VG1", "STC 35"),
                    new MapEntry("VG2", "STC 38"),
                    new MapEntry("VG3", "STC 42"),
                    new MapEntry("AW1B", "STC 35"),
                    new MapEntry("AW2B", "STC 38")
                },
                ConditionMap = new List<MapEntry>
                {
                    new MapEntry("BYP", "BYPASS ABOVE"),
                    new MapEntry("BAL", "BALCONY ABOVE"),
                    new MapEntry("RBP", "REVERSE BYPASS"),
                    new MapEntry("SC", "SPECIAL CONDITION"),
                    new MapEntry("CRB", "CURB ABOVE"),
                    new MapEntry("HF", "HALF FRAME")
                }
            };
        }
    }
}
