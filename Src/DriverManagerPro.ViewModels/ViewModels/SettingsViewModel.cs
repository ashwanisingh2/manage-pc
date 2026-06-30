using System.Windows.Input;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly ISettingsService _settingsService;
        private readonly ILoggingService _logger;

        private string _theme = "Dark";
        private string _language = "en-US";
        private bool _autoUpdate = true;
        private bool _enableNotifications = true;
        private string _exportFolder = string.Empty;
        private string _backupFolder = string.Empty;
        private string _proxyAddress = string.Empty;
        private string _loggingLevel = "Info";
        private string _statusText = string.Empty;

        public string Theme
        {
            get => _theme;
            set
            {
                if (SetProperty(ref _theme, value))
                {
                    OnPropertyChanged(nameof(ThemeIndex));
                }
            }
        }

        public int ThemeIndex
        {
            get => Theme == "Light" ? 0 : 1;
            set
            {
                Theme = value == 0 ? "Light" : "Dark";
            }
        }

        public string Language
        {
            get => _language;
            set => SetProperty(ref _language, value);
        }

        public bool AutoUpdate
        {
            get => _autoUpdate;
            set => SetProperty(ref _autoUpdate, value);
        }

        public bool EnableNotifications
        {
            get => _enableNotifications;
            set => SetProperty(ref _enableNotifications, value);
        }

        public string ExportFolder
        {
            get => _exportFolder;
            set => SetProperty(ref _exportFolder, value);
        }

        public string BackupFolder
        {
            get => _backupFolder;
            set => SetProperty(ref _backupFolder, value);
        }

        public string ProxyAddress
        {
            get => _proxyAddress;
            set => SetProperty(ref _proxyAddress, value);
        }

        public string LoggingLevel
        {
            get => _loggingLevel;
            set
            {
                if (SetProperty(ref _loggingLevel, value))
                {
                    OnPropertyChanged(nameof(LoggingLevelIndex));
                }
            }
        }

        public int LoggingLevelIndex
        {
            get => LoggingLevel == "Info" ? 0 : (LoggingLevel == "Warning" ? 1 : 2);
            set
            {
                LoggingLevel = value == 0 ? "Info" : (value == 1 ? "Warning" : "Error");
            }
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand LoadCommand { get; }

        public SettingsViewModel(ISettingsService settingsService, ILoggingService logger)
        {
            _settingsService = settingsService;
            _logger = logger;

            SaveCommand = new RelayCommand(SaveSettings);
            LoadCommand = new RelayCommand(LoadSettings);

            LoadSettings();
        }

        private void LoadSettings()
        {
            _settingsService.Load();
            Theme = _settingsService.Theme;
            Language = _settingsService.Language;
            AutoUpdate = _settingsService.AutoUpdate;
            EnableNotifications = _settingsService.EnableNotifications;
            ExportFolder = _settingsService.ExportFolder;
            BackupFolder = _settingsService.BackupFolder;
            ProxyAddress = _settingsService.ProxyAddress;
            LoggingLevel = _settingsService.LoggingLevel;
            StatusText = "Settings loaded.";
        }

        private void SaveSettings()
        {
            _settingsService.Theme = Theme;
            _settingsService.Language = Language;
            _settingsService.AutoUpdate = AutoUpdate;
            _settingsService.EnableNotifications = EnableNotifications;
            _settingsService.ExportFolder = ExportFolder;
            _settingsService.BackupFolder = BackupFolder;
            _settingsService.ProxyAddress = ProxyAddress;
            _settingsService.LoggingLevel = LoggingLevel;

            _settingsService.Save();
            _logger.LogInfo("Application configurations saved.");
            StatusText = "Settings saved successfully.";
        }
    }
}
