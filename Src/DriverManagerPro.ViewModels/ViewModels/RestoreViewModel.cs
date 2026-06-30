using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class RestoreViewModel : ViewModelBase
    {
        private readonly IDriverRestoreService _restoreService;
        private readonly ILoggingService _logger;

        private string _restoreSourcePath = string.Empty;
        private ObservableCollection<string> _availableInfs = new();
        private bool _isSilent = true;
        private bool _rebootIfRequired = true;
        private double _progressValue;
        private bool _isWorking;
        private string _statusText = string.Empty;

        public string RestoreSourcePath
        {
            get => _restoreSourcePath;
            set
            {
                if (SetProperty(ref _restoreSourcePath, value))
                {
                    _ = ScanSourceFolderAsync();
                }
            }
        }

        public ObservableCollection<string> AvailableInfs
        {
            get => _availableInfs;
            set => SetProperty(ref _availableInfs, value);
        }

        public bool IsSilent
        {
            get => _isSilent;
            set => SetProperty(ref _isSilent, value);
        }

        public bool RebootIfRequired
        {
            get => _rebootIfRequired;
            set => SetProperty(ref _rebootIfRequired, value);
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

        public ICommand StartRestoreCommand { get; }
        public ICommand BrowseSourceCommand { get; }

        public RestoreViewModel(IDriverRestoreService restoreService, ILoggingService logger)
        {
            _restoreService = restoreService;
            _logger = logger;

            StartRestoreCommand = new RelayCommand(async () => await StartRestoreAsync());
            BrowseSourceCommand = new RelayCommand(BrowseSource);
        }

        private void BrowseSource()
        {
            // Flow logic implemented in View (FolderPicker/FilePicker)
        }

        public async Task ScanSourceFolderAsync()
        {
            if (string.IsNullOrWhiteSpace(RestoreSourcePath) || !Directory.Exists(RestoreSourcePath))
            {
                StatusText = "Selected source path is invalid.";
                AvailableInfs.Clear();
                return;
            }

            IsWorking = true;
            StatusText = "Scanning directory for driver packages...";
            try
            {
                var isValid = await _restoreService.ValidateRestoreSourceAsync(RestoreSourcePath);
                if (isValid)
                {
                    var files = Directory.GetFiles(RestoreSourcePath, "*.inf", SearchOption.AllDirectories)
                                         .Select(Path.GetFileName)
                                         .Where(f => f != null)
                                         .Cast<string>()
                                         .ToList();

                    AvailableInfs = new ObservableCollection<string>(files);
                    StatusText = $"Detected {files.Count} INF configuration packages.";
                }
                else
                {
                    StatusText = "Directory doesn't contain valid driver signatures.";
                    AvailableInfs.Clear();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed scanning restore folder path.", ex);
                StatusText = "Error scanning folder.";
                AvailableInfs.Clear();
            }
            finally
            {
                IsWorking = false;
            }
        }

        public async Task StartRestoreAsync()
        {
            if (AvailableInfs.Count == 0)
            {
                StatusText = "No driver INF files found to restore.";
                return;
            }

            IsWorking = true;
            ProgressValue = 0;
            StatusText = "Restoring driver packages...";

            try
            {
                var progress = new Progress<double>(val =>
                {
                    ProgressValue = val;
                    StatusText = $"Restoring drivers: {val:F0}% completed.";
                });

                var success = await _restoreService.RestoreDriversAsync(RestoreSourcePath, AvailableInfs.ToList(), IsSilent, RebootIfRequired, progress);
                if (success)
                {
                    StatusText = "Driver packages restored successfully!";
                    _logger.LogInfo("Driver restore completed successfully.");
                }
                else
                {
                    StatusText = "Restore failed. Verify output logs.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Restore operation failed.", ex);
                StatusText = $"Restore Error: {ex.Message}";
            }
            finally
            {
                IsWorking = false;
            }
        }
    }
}
