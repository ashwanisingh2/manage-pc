using System;
using System.Collections.Generic;
using System.IO;
using DriverManagerPro.Core.Services;

namespace DriverManagerPro.Infrastructure.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly string _logFile;
        private readonly List<string> _inMemoryLogs = new();
        private readonly object _lock = new();

        public string LogFilePath => _logFile;

        public LoggingService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var appDir = Path.Combine(appData, "DriverManagerPro");
            if (!Directory.Exists(appDir))
            {
                Directory.CreateDirectory(appDir);
            }
            _logFile = Path.Combine(appDir, "driver_manager.log");
        }

        public void LogInfo(string message) => Log("INFO", message);
        public void LogWarning(string message) => Log("WARN", message);
        public void LogError(string message, Exception? ex = null)
        {
            var detail = ex != null ? $"{message} | Exception: {ex.Message}\n{ex.StackTrace}" : message;
            Log("ERROR", detail);
        }

        private void Log(string level, string message)
        {
            var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            lock (_lock)
            {
                try
                {
                    File.AppendAllText(_logFile, line + Environment.NewLine);
                }
                catch
                {
                    // Fallback if file is locked
                }
                _inMemoryLogs.Add(line);
                if (_inMemoryLogs.Count > 1000)
                {
                    _inMemoryLogs.RemoveAt(0);
                }
            }
        }

        public List<string> GetLogs()
        {
            lock (_lock)
            {
                return new List<string>(_inMemoryLogs);
            }
        }

        public void ClearLogs()
        {
            lock (_lock)
            {
                _inMemoryLogs.Clear();
                try
                {
                    File.WriteAllText(_logFile, string.Empty);
                }
                catch
                {
                }
            }
        }
    }
}
