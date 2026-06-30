using System;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class OemViewModel : ViewModelBase
    {
        private readonly IOemSupportService _oemService;
        private readonly ILoggingService _logger;

        private string _manufacturer = "Scanning...";
        private string _model = "Scanning...";
        private string _serialNumber = "Scanning...";
        private string _productNumber = "Scanning...";
        private string _motherboard = "Scanning...";
        private bool _isScanning;

        public string Manufacturer
        {
            get => _manufacturer;
            set => SetProperty(ref _manufacturer, value);
        }

        public string Model
        {
            get => _model;
            set => SetProperty(ref _model, value);
        }

        public string SerialNumber
        {
            get => _serialNumber;
            set => SetProperty(ref _serialNumber, value);
        }

        public string ProductNumber
        {
            get => _productNumber;
            set => SetProperty(ref _productNumber, value);
        }

        public string Motherboard
        {
            get => _motherboard;
            set => SetProperty(ref _motherboard, value);
        }

        public bool IsScanning
        {
            get => _isScanning;
            set => SetProperty(ref _isScanning, value);
        }

        public ICommand ScanOemCommand { get; }
        public ICommand OpenDriverPageCommand { get; }

        public OemViewModel(IOemSupportService oemService, ILoggingService logger)
        {
            _oemService = oemService;
            _logger = logger;

            ScanOemCommand = new RelayCommand(async () => await ScanOemAsync());
            OpenDriverPageCommand = new RelayCommand(async () => await OpenDriverPageAsync());
        }

        public async Task ScanOemAsync()
        {
            IsScanning = true;
            _logger.LogInfo("Scanning OEM system tags and parameters...");
            try
            {
                Manufacturer = await _oemService.DetectOemManufacturerAsync();
                Model = await _oemService.DetectModelAsync();
                SerialNumber = await _oemService.DetectSerialNumberAsync();
                ProductNumber = await _oemService.DetectProductNumberAsync();
                Motherboard = await _oemService.DetectMotherboardAsync();

                _logger.LogInfo($"OEM scan complete: {Manufacturer} {Model}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to resolve system manufacturer metrics.", ex);
            }
            finally
            {
                IsScanning = false;
            }
        }

        public async Task OpenDriverPageAsync()
        {
            try
            {
                _logger.LogInfo("Opening official OEM Driver support portal...");
                await _oemService.OpenOemDriverPageAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError("Could not open OEM web endpoint.", ex);
            }
        }
    }
}
