namespace DriverManagerPro.ViewModels.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public InventoryViewModel InventoryVM { get; }
        public MissingDriversViewModel MissingDriversVM { get; }
        public BackupViewModel BackupVM { get; }
        public RestoreViewModel RestoreVM { get; }
        public HealthViewModel HealthVM { get; }
        public SystemInfoViewModel SystemInfoVM { get; }
        public OemViewModel OemVM { get; }
        public DeviceControlViewModel DeviceControlVM { get; }
        public RestorePointViewModel RestorePointVM { get; }
        public ReportsViewModel ReportsVM { get; }
        public SettingsViewModel SettingsVM { get; }
        public LogsViewModel LogsVM { get; }

        public MainViewModel(
            InventoryViewModel inventoryVM,
            MissingDriversViewModel missingDriversVM,
            BackupViewModel backupVM,
            RestoreViewModel restoreVM,
            HealthViewModel healthVM,
            SystemInfoViewModel systemInfoVM,
            OemViewModel oemVM,
            DeviceControlViewModel deviceControlVM,
            RestorePointViewModel restorePointVM,
            ReportsViewModel reportsVM,
            SettingsViewModel settingsVM,
            LogsViewModel logsVM)
        {
            InventoryVM = inventoryVM;
            MissingDriversVM = missingDriversVM;
            BackupVM = backupVM;
            RestoreVM = restoreVM;
            HealthVM = healthVM;
            SystemInfoVM = systemInfoVM;
            OemVM = oemVM;
            DeviceControlVM = deviceControlVM;
            RestorePointVM = restorePointVM;
            ReportsVM = reportsVM;
            SettingsVM = settingsVM;
            LogsVM = logsVM;
        }
    }
}
