namespace DriverManagerPro.Core.Services
{
    public interface ISettingsService
    {
        string Theme { get; set; }
        string Language { get; set; }
        bool AutoUpdate { get; set; }
        bool EnableNotifications { get; set; }
        string ExportFolder { get; set; }
        string BackupFolder { get; set; }
        string ProxyAddress { get; set; }
        string LoggingLevel { get; set; }
        void Load();
        void Save();
    }
}
