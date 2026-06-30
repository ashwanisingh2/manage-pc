using System;
using System.IO;
using System.Text.Json;
using DriverManagerPro.Core.Services;

namespace DriverManagerPro.Infrastructure.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly string _settingsFile;

        public string Theme { get; set; } = "Dark";
        public string Language { get; set; } = "en-US";
        public bool AutoUpdate { get; set; } = true;
        public bool EnableNotifications { get; set; } = true;
        public string ExportFolder { get; set; } = string.Empty;
        public string BackupFolder { get; set; } = string.Empty;
        public string ProxyAddress { get; set; } = string.Empty;
        public string LoggingLevel { get; set; } = "Info";

        public SettingsService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var appDir = Path.Combine(appData, "DriverManagerPro");
            if (!Directory.Exists(appDir))
            {
                Directory.CreateDirectory(appDir);
            }
            _settingsFile = Path.Combine(appDir, "settings.json");

            // Setup default folders
            ExportFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "DriverManagerPro", "Exports");
            BackupFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "DriverManagerPro", "Backups");
        }

        public void Load()
        {
            try
            {
                if (File.Exists(_settingsFile))
                {
                    var data = File.ReadAllText(_settingsFile);
                    var settings = JsonSerializer.Deserialize<SettingsData>(data);
                    if (settings != null)
                    {
                        Theme = settings.Theme ?? Theme;
                        Language = settings.Language ?? Language;
                        AutoUpdate = settings.AutoUpdate;
                        EnableNotifications = settings.EnableNotifications;
                        ExportFolder = settings.ExportFolder ?? ExportFolder;
                        BackupFolder = settings.BackupFolder ?? BackupFolder;
                        ProxyAddress = settings.ProxyAddress ?? ProxyAddress;
                        LoggingLevel = settings.LoggingLevel ?? LoggingLevel;
                    }
                }
            }
            catch
            {
                // Fallback to default properties on parsing error
            }
        }

        public void Save()
        {
            try
            {
                var data = new SettingsData
                {
                    Theme = Theme,
                    Language = Language,
                    AutoUpdate = AutoUpdate,
                    EnableNotifications = EnableNotifications,
                    ExportFolder = ExportFolder,
                    BackupFolder = BackupFolder,
                    ProxyAddress = ProxyAddress,
                    LoggingLevel = LoggingLevel
                };

                var serialized = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_settingsFile, serialized);
            }
            catch
            {
            }
        }

        private class SettingsData
        {
            public string? Theme { get; set; }
            public string? Language { get; set; }
            public bool AutoUpdate { get; set; }
            public bool EnableNotifications { get; set; }
            public string? ExportFolder { get; set; }
            public string? BackupFolder { get; set; }
            public string? ProxyAddress { get; set; }
            public string? LoggingLevel { get; set; }
        }
    }
}
