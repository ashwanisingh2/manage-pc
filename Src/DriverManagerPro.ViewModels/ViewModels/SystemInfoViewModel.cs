using System;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class SystemInfoViewModel : ViewModelBase
    {
        private readonly ISystemInfoService _sysInfoService;
        private readonly ILoggingService _logger;

        private SystemInfoModel _systemInfo = new();
        private bool _isLoading;

        public SystemInfoModel SystemInfo
        {
            get => _systemInfo;
            set => SetProperty(ref _systemInfo, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand LoadInfoCommand { get; }

        public SystemInfoViewModel(ISystemInfoService sysInfoService, ILoggingService logger)
        {
            _sysInfoService = sysInfoService;
            _logger = logger;

            LoadInfoCommand = new RelayCommand(async () => await LoadInfoAsync());
        }

        public async Task LoadInfoAsync()
        {
            IsLoading = true;
            _logger.LogInfo("Gathering hardware and system specifications...");
            try
            {
                SystemInfo = await _sysInfoService.GetSystemInfoAsync();
                _logger.LogInfo("System info successfully loaded.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to load system settings profile.", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
