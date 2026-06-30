using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;

namespace DriverManagerPro.Infrastructure.Services
{
    public class DriverBackupService : IDriverBackupService
    {
        private readonly ILoggingService _logger;

        public DriverBackupService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<bool> BackupDriversAsync(List<DriverDevice> drivers, string destinationPath, string backupType, IProgress<double> progress, bool compress)
        {
            return await Task.Run(async () =>
            {
                progress.Report(10);
                if (!Directory.Exists(destinationPath))
                {
                    Directory.CreateDirectory(destinationPath);
                }

                var backupSubDirName = $"Backup_{DateTime.Now:yyyyMMdd_HHmmss}";
                var backupSubDir = Path.Combine(destinationPath, backupSubDirName);
                Directory.CreateDirectory(backupSubDir);

                _logger.LogInfo($"Exporting drivers using PnPUtil to: {backupSubDir}");
                progress.Report(30);

                var startInfo = new ProcessStartInfo
                {
                    FileName = "pnputil.exe",
                    Arguments = $"/export-driver * \"{backupSubDir}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(startInfo))
                {
                    if (process != null)
                    {
                        await process.WaitForExitAsync();
                        _logger.LogInfo($"PnPUtil backup process finished with ExitCode: {process.ExitCode}");
                    }
                }

                progress.Report(60);

                // Compute checksum manifest
                var manifestPath = Path.Combine(backupSubDir, "manifest.json");
                var manifestItems = new List<ManifestEntry>();
                var infFiles = Directory.GetFiles(backupSubDir, "*.inf", SearchOption.AllDirectories);

                foreach (var inf in infFiles)
                {
                    var hash = ComputeFileHash(inf);
                    manifestItems.Add(new ManifestEntry
                    {
                        InfFile = Path.GetFileName(inf),
                        Sha256 = hash,
                        Size = new FileInfo(inf).Length
                    });
                }

                var manifestJson = JsonSerializer.Serialize(manifestItems, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(manifestPath, manifestJson);

                progress.Report(80);

                if (compress)
                {
                    var zipPath = Path.Combine(destinationPath, $"{backupSubDirName}.zip");
                    _logger.LogInfo($"Compressing backup into ZIP: {zipPath}");
                    ZipFile.CreateFromDirectory(backupSubDir, zipPath);
                    try
                    {
                        Directory.Delete(backupSubDir, true);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Could not delete temporary backup directory: {ex.Message}");
                    }
                }

                progress.Report(100);

                // Record history
                await SaveHistoryItemAsync(destinationPath, compress ? $"{backupSubDirName}.zip" : backupSubDirName);

                return true;
            });
        }

        private string ComputeFileHash(string filePath)
        {
            using var sha = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var bytes = sha.ComputeHash(stream);
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }

        private async Task SaveHistoryItemAsync(string rootPath, string folderOrZipName)
        {
            try
            {
                var historyFile = Path.Combine(rootPath, "backup_history.json");
                var list = new List<HistoryItem>();
                if (File.Exists(historyFile))
                {
                    var content = await File.ReadAllTextAsync(historyFile);
                    list = JsonSerializer.Deserialize<List<HistoryItem>>(content) ?? new List<HistoryItem>();
                }

                list.Insert(0, new HistoryItem
                {
                    Timestamp = DateTime.Now,
                    EventType = "Backup",
                    Description = $"Backup package: {folderOrZipName}",
                    Status = "Success",
                    Details = Path.Combine(rootPath, folderOrZipName)
                });

                var serialized = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(historyFile, serialized);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Failed saving history item details: {ex.Message}");
            }
        }

        public async Task<List<HistoryItem>> GetBackupHistoryAsync()
        {
            return await Task.Run(() =>
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var rootPath = Path.Combine(appData, "DriverManagerPro", "Backups");
                var historyFile = Path.Combine(rootPath, "backup_history.json");

                if (File.Exists(historyFile))
                {
                    try
                    {
                        var content = File.ReadAllText(historyFile);
                        return JsonSerializer.Deserialize<List<HistoryItem>>(content) ?? new List<HistoryItem>();
                    }
                    catch
                    {
                        return new List<HistoryItem>();
                    }
                }
                return new List<HistoryItem>();
            });
        }

        public async Task<bool> VerifyBackupAsync(string backupManifestPath)
        {
            if (!File.Exists(backupManifestPath)) return false;

            return await Task.Run(() =>
            {
                try
                {
                    var dir = Path.GetDirectoryName(backupManifestPath);
                    if (string.IsNullOrEmpty(dir)) return false;

                    var content = File.ReadAllText(backupManifestPath);
                    var items = JsonSerializer.Deserialize<List<ManifestEntry>>(content);
                    if (items == null) return false;

                    foreach (var entry in items)
                    {
                        var fullPath = Path.Combine(dir, entry.InfFile);
                        if (!File.Exists(fullPath))
                        {
                            _logger.LogWarning($"Verification failed: {entry.InfFile} is missing.");
                            return false;
                        }

                        var hash = ComputeFileHash(fullPath);
                        if (hash != entry.Sha256)
                        {
                            _logger.LogWarning($"Verification failed: {entry.InfFile} hash mismatch.");
                            return false;
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError("Backup validation threw errors.", ex);
                    return false;
                }
            });
        }

        private class ManifestEntry
        {
            public string InfFile { get; set; } = string.Empty;
            public string Sha256 { get; set; } = string.Empty;
            public long Size { get; set; }
        }
    }
}
