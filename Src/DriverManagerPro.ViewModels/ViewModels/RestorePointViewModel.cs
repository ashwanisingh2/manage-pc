using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class RestorePointViewModel : ViewModelBase
    {
        private readonly ISystemRestoreService _restorePointService;
        private readonly ILoggingService _logger;

        private ObservableCollection<RestorePointItem> _restorePoints = new();
        private string _newRestoreDescription = string.Empty;
        private bool _isWorking;
        private string _statusText = string.Empty;

        public ObservableCollection<RestorePointItem> RestorePoints
        {
            get => _restorePoints;
            set => SetProperty(ref _restorePoints, value);
        }

        public string NewRestoreDescription
        {
            get => _newRestoreDescription;
            set => SetProperty(ref _newRestoreDescription, value);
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

        public ICommand LoadPointsCommand { get; }
        public ICommand CreatePointCommand { get; }
        public ICommand DeletePointCommand { get; }

        public RestorePointViewModel(ISystemRestoreService restorePointService, ILoggingService logger)
        {
            _restorePointService = restorePointService;
            _logger = logger;

            LoadPointsCommand = new RelayCommand(async () => await LoadRestorePointsAsync());
            CreatePointCommand = new RelayCommand(async () => await CreateRestorePointAsync());
            DeletePointCommand = new RelayCommand<RestorePointItem>(async (pt) => await DeleteRestorePointAsync(pt));
        }

        public async Task LoadRestorePointsAsync()
        {
            IsWorking = true;
            StatusText = "Reading restore points details...";
            try
            {
                var list = await _restorePointService.ListRestorePointsAsync();
                RestorePoints = new ObservableCollection<RestorePointItem>(list);
                StatusText = $"Detected {list.Count} restore checkpoints.";
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to list system restore points.", ex);
                StatusText = "Failed to list restore points.";
            }
            finally
            {
                IsWorking = false;
            }
        }

        public async Task CreateRestorePointAsync()
        {
            if (string.IsNullOrWhiteSpace(NewRestoreDescription))
            {
                StatusText = "Provide a checkpoint description.";
                return;
            }

            IsWorking = true;
            StatusText = "Creating system restore point...";
            _logger.LogInfo($"Creating restore point: {NewRestoreDescription}");

            try
            {
                var success = await _restorePointService.CreateRestorePointAsync(NewRestoreDescription);
                if (success)
                {
                    StatusText = "System restore point created successfully.";
                    _logger.LogInfo($"Restore point '{NewRestoreDescription}' created.");
                    NewRestoreDescription = string.Empty;
                    await LoadRestorePointsAsync();
                }
                else
                {
                    StatusText = "Create restore point failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Restore point creation failed.", ex);
                StatusText = $"Error: {ex.Message}";
            }
            finally
            {
                IsWorking = false;
            }
        }

        public async Task DeleteRestorePointAsync(RestorePointItem? point)
        {
            if (point == null) return;

            IsWorking = true;
            StatusText = $"Deleting restore checkpoint #{point.SequenceNumber}...";
            _logger.LogInfo($"Deleting restore point index: {point.SequenceNumber}");

            try
            {
                var success = await _restorePointService.DeleteRestorePointAsync(point.SequenceNumber);
                if (success)
                {
                    StatusText = "System restore checkpoint deleted.";
                    _logger.LogInfo($"Restore point #{point.SequenceNumber} deleted.");
                    await LoadRestorePointsAsync();
                }
                else
                {
                    StatusText = "Delete checkpoint failed.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to delete restore point.", ex);
                StatusText = $"Error: {ex.Message}";
            }
            finally
            {
                IsWorking = false;
            }
        }
    }
}
