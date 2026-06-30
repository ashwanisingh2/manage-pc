using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class ReportsViewModel : ViewModelBase
    {
        private readonly IReportingService _reportingService;
        private readonly IDriverInventoryService _inventoryService;
        private readonly ISettingsService _settingsService;
        private readonly ILoggingService _logger;

        private string _exportPath = string.Empty;
        private bool _isGenerating;
        private string _statusText = string.Empty;

        public string ExportPath
        {
            get => _exportPath;
            set => SetProperty(ref _exportPath, value);
        }

        public bool IsGenerating
        {
            get => _isGenerating;
            set => SetProperty(ref _isGenerating, value);
        }

        public string StatusText
        {
            get => _statusText;
            set => SetProperty(ref _statusText, value);
        }

        public ICommand ExportPdfCommand { get; }
        public ICommand ExportHtmlCommand { get; }
        public ICommand ExportCsvCommand { get; }
        public ICommand ExportJsonCommand { get; }
        public ICommand ExportXmlCommand { get; }

        public ReportsViewModel(IReportingService reportingService, IDriverInventoryService inventoryService, ISettingsService settingsService, ILoggingService logger)
        {
            _reportingService = reportingService;
            _inventoryService = inventoryService;
            _settingsService = settingsService;
            _logger = logger;

            ExportPath = _settingsService.ExportFolder;

            ExportPdfCommand = new RelayCommand(async () => await GenerateReportAsync("PDF", (file, d, m, h) => _reportingService.GeneratePdfReportAsync(file, d, m, h)));
            ExportHtmlCommand = new RelayCommand(async () => await GenerateReportAsync("HTML", (file, d, m, h) => _reportingService.GenerateHtmlReportAsync(file, d, m, h)));
            ExportCsvCommand = new RelayCommand(async () => await GenerateCsvAsync());
            ExportJsonCommand = new RelayCommand(async () => await GenerateReportAsync("JSON", (file, d, m, h) => _reportingService.GenerateJsonReportAsync(file, d, m, h)));
            ExportXmlCommand = new RelayCommand(async () => await GenerateReportAsync("XML", (file, d, m, h) => _reportingService.GenerateXmlReportAsync(file, d, m, h)));
        }

        private async Task GenerateReportAsync(string format, Func<string, List<Core.Models.DriverDevice>, List<Core.Models.MissingDevice>, Core.Models.HealthReport, Task<bool>> generateFunc)
        {
            if (string.IsNullOrWhiteSpace(ExportPath))
            {
                StatusText = "Export path is required.";
                return;
            }

            IsGenerating = true;
            StatusText = $"Generating {format} export report...";
            _logger.LogInfo($"Initiating report serialization to: {format}");

            try
            {
                var drivers = await _inventoryService.GetInstalledDriversAsync();
                var missing = await _inventoryService.GetMissingDriversAsync();
                var health = await _inventoryService.AnalyzeHealthAsync(drivers);

                var fileName = $"Driver_Manager_Report_{DateTime.Now:yyyyMMdd_HHmmss}.{format.ToLower()}";
                var fullPath = Path.Combine(ExportPath, fileName);

                if (!Directory.Exists(ExportPath))
                {
                    Directory.CreateDirectory(ExportPath);
                }

                var success = await generateFunc(fullPath, drivers, missing, health);
                if (success)
                {
                    StatusText = $"Report exported to {fileName}.";
                    _logger.LogInfo($"Successfully exported {format} report to {fullPath}");
                }
                else
                {
                    StatusText = $"Failed to export {format} report.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error exporting {format} report.", ex);
                StatusText = $"Error: {ex.Message}";
            }
            finally
            {
                IsGenerating = false;
            }
        }

        private async Task GenerateCsvAsync()
        {
            if (string.IsNullOrWhiteSpace(ExportPath))
            {
                StatusText = "Export path is required.";
                return;
            }

            IsGenerating = true;
            StatusText = "Generating CSV export report...";
            _logger.LogInfo("Initiating report serialization to: CSV");

            try
            {
                var drivers = await _inventoryService.GetInstalledDriversAsync();
                var fileName = $"Driver_Manager_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                var fullPath = Path.Combine(ExportPath, fileName);

                if (!Directory.Exists(ExportPath))
                {
                    Directory.CreateDirectory(ExportPath);
                }

                var success = await _reportingService.GenerateCsvReportAsync(fullPath, drivers);
                if (success)
                {
                    StatusText = $"Report exported to {fileName}.";
                    _logger.LogInfo($"Successfully exported CSV report to {fullPath}");
                }
                else
                {
                    StatusText = "Failed to export CSV report.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error exporting CSV report.", ex);
                StatusText = $"Error: {ex.Message}";
            }
            finally
            {
                IsGenerating = false;
            }
        }
    }
}
