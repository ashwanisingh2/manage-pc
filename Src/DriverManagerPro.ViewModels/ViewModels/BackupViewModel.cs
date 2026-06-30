using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class BackupViewModel : ViewModelBase
    {
        private readonly IDriverBackupService _backupService;
        private readonly IDriverInventoryService _inventoryService;
        private readonly ISettingsService _settingsService;
        private readonly ILoggingService _logger;

        private ObservableCollection<DriverDevice> _drivers = new();
        private ObservableCollection<HistoryItem> _backupHistory = new();
        private string _backupDestination = string.Empty;
        private bool _compressBackup = true;
        private double _progressValue;
        private bool _isWorking;
        private string _statusText = string.Empty;

        public ObservableCollection<DriverDevice> Drivers
        {
            get => _drivers;
            set => SetProperty(ref _drivers, value);
        }

        public ObservableCollection<HistoryItem> BackupHistory
        {
            get => _backupHistory;
            set => SetProperty(ref _backupHistory, value);
        }

        public string BackupDestination
        {
            get => _backupDestination;
            set => SetProperty(ref _backupDestination, value);
        }

        public bool CompressBackup
        {
            get => _compressBackup;
            set => SetProperty(ref _compressBackup, value);
        }

        public double ProgressValue
        {
            get => _progressValue;
            set => SetProperty(ref _progressValue, value);
        }

        public bool IsWorking
        {
            get => _isWorking;
            set => SetProperty(ref _isWorking, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand LoadDriversCommand { get; }
        public ICommand StartBackupCommand { get; }
        public ICommand RefreshHistoryCommand { get; }

        public BackupViewModel(IDriverBackupService backupService, IDriverInventoryService inventoryService, ISettingsService settingsService, ILoggingService logger)
        {
            _backupService = backupService;
            _inventoryService = inventoryService;
            _settingsService = settingsService;
            _logger = logger;

            BackupDestination = _settingsService.BackupFolder;

            LoadDriversCommand = new RelayCommand(async () => await LoadDriversAsync());
            StartBackupCommand = new RelayCommand(async () => await StartBackupAsync());
            RefreshHistoryCommand = new RelayCommand(async () => await LoadHistoryAsync());
        }

        public async Task LoadDriversAsync()
        {
            IsWorking = true;
            StatusText = "Loading drivers list...";
            try
            {
                var list = await _inventoryService.GetInstalledDriversAsync();
                Drivers = new ObservableCollection<DriverDevice>(list);
                StatusText = $"Loaded {list.Count} drivers.";
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to load driver inventory for backup.", ex);
                StatusText = "Failed to load drivers.";
            }
            finally
            {
                IsWorking = false;
            }
        }

        public async Task StartBackupAsync()
        {
            if (string.IsNullOrWhiteSpace(BackupDestination))
            {
                StatusText = "Destination directory is required.";
                return;
            }

            IsWorking = true;
            ProgressValue = 0;
            StatusText = "Initializing backup process...";

            try
            {
                var progress = new Progress<double>(val =>
                {
                    ProgressValue = val;
                    StatusText = $"Backing up: {val:F0}% completed.";
                });

                var success = await _backupService.BackupDriversAsync(Drivers.ToList(), BackupDestination, "All", progress, CompressBackup);
                if (success)
                {
                    StatusText = "Backup successfully completed!";
                    _logger.LogInfo($"Backup completed successfully to {BackupDestination}.");
                    await LoadHistoryAsync();
                }
                else
                {
                    StatusText = "Backup failed. See logs.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Backup operation failed.", ex);
                StatusText = $"Error: {ex.Message}";
            }
            finally
            {
                IsWorking = false;
            }
        }

        public async Task LoadHistoryAsync()
        {
            try
            {
                var history = await _backupService.GetBackupHistoryAsync();
                BackupHistory = new ObservableCollection<HistoryItem>(history);
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to load backup history.", ex);
            }
        }
    }
}
