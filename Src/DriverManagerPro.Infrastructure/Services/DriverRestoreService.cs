using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
using DriverManagerPro.Core.Services;

namespace DriverManagerPro.Infrastructure.Services
{
    public class DriverRestoreService : IDriverRestoreService
    {
        private readonly ILoggingService _logger;

        public DriverRestoreService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<bool> ValidateRestoreSourceAsync(string sourcePath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath)) return false;

            return await Task.Run(() =>
            {
                if (Directory.Exists(sourcePath))
                {
                    // Confirm we have at least one INF file
                    var files = Directory.GetFiles(sourcePath, "*.inf", SearchOption.AllDirectories);
                    return files.Length > 0;
                }
                else if (File.Exists(sourcePath) && sourcePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        using var archive = ZipFile.OpenRead(sourcePath);
                        foreach (var entry in archive.Entries)
                        {
                            if (entry.FullName.EndsWith(".inf", StringComparison.OrdinalIgnoreCase))
                            {
                                return true;
                            }
                        }
                    }
                    catch
                    {
                        return false;
                    }
                }
                return false;
            });
        }

        public async Task<bool> RestoreDriversAsync(string sourcePath, List<string> infFiles, bool silent, bool rebootIfRequired, IProgress<double> progress)
        {
            return await Task.Run(async () =>
            {
                progress.Report(10);
                var workingDir = sourcePath;

                // Handle ZIP source
                if (File.Exists(sourcePath) && sourcePath.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    var tempDir = Path.Combine(Path.GetTempPath(), $"DriverManagerPro_Restore_{Guid.NewGuid()}");
                    Directory.CreateDirectory(tempDir);
                    _logger.LogInfo($"Extracting backup ZIP to temporary folder: {tempDir}");
                    ZipFile.ExtractToDirectory(sourcePath, tempDir);
                    workingDir = tempDir;
                }

                progress.Report(30);

                var total = infFiles.Count;
                var current = 0;

                foreach (var inf in infFiles)
                {
                    current++;
                    var infFullPath = FindInfFile(workingDir, inf);
                    if (string.IsNullOrEmpty(infFullPath))
                    {
                        _logger.LogWarning($"Could not locate absolute file path for configuration: {inf}");
                        continue;
                    }

                    _logger.LogInfo($"Registering driver INF package via PnPUtil: {infFullPath}");

                    // Invoke: pnputil.exe /add-driver <inf> /install
                    var args = $"/add-driver \"{infFullPath}\" /install";
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = "pnputil.exe",
                        Arguments = args,
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    };

                    using (var process = Process.Start(startInfo))
                    {
                        if (process != null)
                        {
                            await process.WaitForExitAsync();
                            var output = await process.StandardOutput.ReadToEndAsync();
                            _logger.LogInfo($"PnPUtil returned ExitCode: {process.ExitCode} for {inf}. Details:\n{output}");
                        }
                    }

                    var percent = 30 + ((double)current / total * 70);
                    progress.Report(percent);
                }

                // If working directory was a temporary ZIP extraction folder, clean it up
                if (workingDir != sourcePath && Directory.Exists(workingDir))
                {
                    try
                    {
                        Directory.Delete(workingDir, true);
                    }
                    catch
                    {
                    }
                }

                progress.Report(100);
                return true;
            });
        }

        private string? FindInfFile(string dir, string targetName)
        {
            var files = Directory.GetFiles(dir, targetName, SearchOption.AllDirectories);
            return files.Length > 0 ? files[0] : null;
        }
    }
}
