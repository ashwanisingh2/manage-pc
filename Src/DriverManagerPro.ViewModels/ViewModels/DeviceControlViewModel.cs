using System;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class DeviceControlViewModel : ViewModelBase
    {
        private readonly IDeviceControlService _deviceService;
        private readonly ILoggingService _logger;

        private string _targetInstanceId = string.Empty;
        private bool _isBusy;
        private string _operationResult = string.Empty;

        public string TargetInstanceId
        {
            get => _targetInstanceId;
            set => SetProperty(ref _targetInstanceId, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public string OperationResult
        {
            get => _operationResult;
            set => SetProperty(ref _operationResult, value);
        }

        public ICommand EnableDeviceCommand { get; }
        public ICommand DisableDeviceCommand { get; }
        public ICommand RestartDeviceCommand { get; }
        public ICommand ScanHardwareChangesCommand { get; }
        public ICommand OpenDevicePropertiesCommand { get; }
        public ICommand OpenDeviceManagerCommand { get; }

        public DeviceControlViewModel(IDeviceControlService deviceService, ILoggingService logger)
        {
            _deviceService = deviceService;
            _logger = logger;

            EnableDeviceCommand = new RelayCommand(async () => await ExecuteDeviceActionAsync("Enable", () => _deviceService.EnableDeviceAsync(TargetInstanceId)));
            DisableDeviceCommand = new RelayCommand(async () => await ExecuteDeviceActionAsync("Disable", () => _deviceService.DisableDeviceAsync(TargetInstanceId)));
            RestartDeviceCommand = new RelayCommand(async () => await ExecuteDeviceActionAsync("Restart", () => _deviceService.RestartDeviceAsync(TargetInstanceId)));
            ScanHardwareChangesCommand = new RelayCommand(async () => await ScanHardwareChangesAsync());
            OpenDevicePropertiesCommand = new RelayCommand(OpenDeviceProperties);
            OpenDeviceManagerCommand = new RelayCommand(OpenDeviceManager);
        }

        private async Task ExecuteDeviceActionAsync(string actionName, Func<Task<bool>> action)
        {
            if (string.IsNullOrWhiteSpace(TargetInstanceId))
            {
                OperationResult = "Specify a target Device Instance ID.";
                return;
            }

            IsBusy = true;
            OperationResult = $"Executing {actionName} operation...";
            _logger.LogInfo($"Executing {actionName} on device: {TargetInstanceId}");

            try
            {
                var success = await action();
                if (success)
                {
                    OperationResult = $"{actionName} operation completed successfully.";
                    _logger.LogInfo($"Device action {actionName} succeeded on {TargetInstanceId}");
                }
                else
                {
                    OperationResult = $"{actionName} operation failed. Verify system permissions.";
                    _logger.LogWarning($"Device action {actionName} failed on {TargetInstanceId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error running device action: {actionName}", ex);
                OperationResult = $"Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task ScanHardwareChangesAsync()
        {
            IsBusy = true;
            OperationResult = "Scanning system hardware configurations...";
            _logger.LogInfo("Triggering system PNP hardware changes scan...");
            try
            {
                var success = await _deviceService.ScanHardwareChangesAsync();
                OperationResult = success ? "Hardware inventory scan completed." : "Hardware inventory scan returned warnings.";
            }
            catch (Exception ex)
            {
                _logger.LogError("Hardware changes scan failed.", ex);
                OperationResult = $"Error: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OpenDeviceProperties()
        {
            if (string.IsNullOrWhiteSpace(TargetInstanceId))
            {
                OperationResult = "Specify a target Device Instance ID.";
                return;
            }
            _logger.LogInfo($"Launching Windows Properties view for {TargetInstanceId}");
            _deviceService.OpenDeviceProperties(TargetInstanceId);
        }

        private void OpenDeviceManager()
        {
            _logger.LogInfo("Launching native Device Manager console (devmgmt.msc)...");
            _deviceService.OpenDeviceManager();
        }
    }
}
