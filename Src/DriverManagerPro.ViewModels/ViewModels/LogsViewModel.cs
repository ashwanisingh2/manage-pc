using System.Collections.ObjectModel;
using System.Windows.Input;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class LogsViewModel : ViewModelBase
    {
        private readonly ILoggingService _logger;

        private ObservableCollection<string> _logEntries = new();
        private string _logFilePath = string.Empty;

        public ObservableCollection<string> LogEntries
        {
            get => _logEntries;
            set => SetProperty(ref _logEntries, value);
        }

        public string LogFilePath
        {
            get => _logFilePath;
            set => SetProperty(ref _logFilePath, value);
        }

        public ICommand RefreshLogsCommand { get; }
        public ICommand ClearLogsCommand { get; }

        public LogsViewModel(ILoggingService logger)
        {
            _logger = logger;
            LogFilePath = _logger.LogFilePath;

            RefreshLogsCommand = new RelayCommand(RefreshLogs);
            ClearLogsCommand = new RelayCommand(ClearLogs);

            RefreshLogs();
        }

        public void RefreshLogs()
        {
            LogEntries = new ObservableCollection<string>(_logger.GetLogs());
        }

        public void ClearLogs()
        {
            _logger.ClearLogs();
            RefreshLogs();
        }
    }
}
