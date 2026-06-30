using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DriverManagerPro.Core.Models;

namespace DriverManagerPro.Core.Services
{
    public interface IDriverBackupService
    {
        Task<bool> BackupDriversAsync(List<DriverDevice> drivers, string destinationPath, string backupType, IProgress<double> progress, bool compress);
        Task<List<HistoryItem>> GetBackupHistoryAsync();
        Task<bool> VerifyBackupAsync(string backupManifestPath);
    }
}
