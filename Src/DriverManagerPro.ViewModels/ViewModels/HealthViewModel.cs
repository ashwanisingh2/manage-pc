using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class HealthViewModel : ViewModelBase
    {
        private readonly IDriverInventoryService _inventoryService;
        private readonly ILoggingService _logger;

        private HealthReport _report = new();
        private int _healthScore = 100;
        private ObservableCollection<string> _warnings = new();
        private ObservableCollection<string> _recommendations = new();
        private bool _isAnalyzing;

        public HealthReport Report
        {
            get => _report;
            set => SetProperty(ref _report, value);
        }

        public int HealthScore
        {
            get => _healthScore;
            set => SetProperty(ref _healthScore, value);
        }

        public ObservableCollection<string> Warnings
        {
            get => _warnings;
            set => SetProperty(ref _warnings, value);
        }

        public ObservableCollection<string> Recommendations
        {
            get => _recommendations;
            set => SetProperty(ref _recommendations, value);
        }

        public bool IsAnalyzing
        {
            get => _isAnalyzing;
            set => SetProperty(ref _isAnalyzing, value);
        }

        public ICommand RunAnalysisCommand { get; }

        public HealthViewModel(IDriverInventoryService inventoryService, ILoggingService logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;

            RunAnalysisCommand = new RelayCommand(async () => await RunAnalysisAsync());
        }

        public async Task RunAnalysisAsync()
        {
            IsAnalyzing = true;
            _logger.LogInfo("Starting driver health analysis...");
            try
            {
                var drivers = await _inventoryService.GetInstalledDriversAsync();
                var result = await _inventoryService.AnalyzeHealthAsync(drivers);

                Report = result;
                HealthScore = result.HealthScore;
                Warnings = new ObservableCollection<string>(result.Warnings);
                Recommendations = new ObservableCollection<string>(result.Recommendations);

                _logger.LogInfo($"Analysis finished. Health score computed: {HealthScore}%");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to complete driver health analysis.", ex);
            }
            finally
            {
                IsAnalyzing = false;
            }
        }
    }
}
