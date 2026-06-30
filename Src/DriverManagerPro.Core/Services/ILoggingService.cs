using System;
using System.Collections.Generic;

namespace DriverManagerPro.Core.Services
{
    public interface ILoggingService
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message, Exception? ex = null);
        List<string> GetLogs();
        void ClearLogs();
        string LogFilePath { get; }
    }
}
