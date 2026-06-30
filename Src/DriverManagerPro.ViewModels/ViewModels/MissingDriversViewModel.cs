using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class MissingDriversViewModel : ViewModelBase
    {
        private readonly IDriverInventoryService _inventoryService;
        private readonly ILoggingService _logger;

        private ObservableCollection<MissingDevice> _missingDevices = new();
        private MissingDevice? _selectedDevice;
        private bool _isLoading;

        public ObservableCollection<MissingDevice> MissingDevices
        {
            get => _missingDevices;
            set => SetProperty(ref _missingDevices, value);
        }

        public MissingDevice? SelectedDevice
        {
            get => _selectedDevice;
            set => SetProperty(ref _selectedDevice, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand ScanCommand { get; }

        public MissingDriversViewModel(IDriverInventoryService inventoryService, ILoggingService logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;
            ScanCommand = new RelayCommand(async () => await ScanAsync());
        }

        public async Task ScanAsync()
        {
            IsLoading = true;
            _logger.LogInfo("Scanning for unknown devices and missing drivers...");
            try
            {
                var list = await _inventoryService.GetMissingDriversAsync();
                MissingDevices = new ObservableCollection<MissingDevice>(list);
                _logger.LogInfo($"Scanning complete. Found {list.Count} missing/broken devices.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to detect missing drivers.", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
