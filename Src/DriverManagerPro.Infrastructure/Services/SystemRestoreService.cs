using System;
using System.Collections.Generic;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.Infrastructure.Native;

namespace DriverManagerPro.Infrastructure.Services
{
    public class SystemRestoreService : ISystemRestoreService
    {
        private readonly ILoggingService _logger;

        public SystemRestoreService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<bool> CreateRestorePointAsync(string description)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInfo($"Attempting to trigger Restore Point creation: {description}");

                    SrClient.RESTOREPOINTINFOW rpInfo = new();
                    rpInfo.dwEventType = SrClient.BEGIN_SYSTEM_CHANGE;
                    rpInfo.dwRestorePointType = SrClient.DEVICE_DRIVER_INSTALL;
                    rpInfo.llSequenceNumber = 0;
                    rpInfo.szDescription = description;

                    SrClient.STATEMGRSTATUS status;

                    bool success = SrClient.SRSetRestorePointW(ref rpInfo, out status);
                    if (success)
                    {
                        _logger.LogInfo($"System Restore Point created successfully. SequenceNumber: {status.llSequenceNumber}");
                        return true;
                    }
                    else
                    {
                        var lastError = Marshal.GetLastWin32Error();
                        _logger.LogWarning($"Failed calling SRSetRestorePointW. Win32 Error: {lastError}. Calling PowerShell fallback.");
                        return CreateRestorePointWithPowerShell(description);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Exception creating system restore point.", ex);
                    return CreateRestorePointWithPowerShell(description);
                }
            });
        }

        private bool CreateRestorePointWithPowerShell(string description)
        {
            try
            {
                var startInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -ExecutionPolicy Bypass -Command \"Checkpoint-Computer -Description '{description}' -RestorePointType DEVICE_DRIVER_INSTALL -Confirm:$false\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = System.Diagnostics.Process.Start(startInfo);
                if (process != null)
                {
                    process.WaitForExit();
                    return process.ExitCode == 0;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError("PowerShell fallback Restore Point creation failed.", ex);
                return false;
            }
        }

        public async Task<bool> DeleteRestorePointAsync(long sequenceNumber)
        {
            return await Task.Run(() =>
            {
                try
                {
                    _logger.LogInfo($"Deleting restore point checkpoint sequence #{sequenceNumber}");
                    // Native deletion usually handled via WMI helper: (Get-WmiObject -Namespace root\default -Class SystemRestore).Delete(sequenceNumber)
                    using (var searcher = new ManagementObjectSearcher(@"Root\default", $"SELECT * FROM SystemRestore WHERE SequenceNumber = {sequenceNumber}"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            var result = obj.InvokeMethod("Delete", new object[] { (uint)sequenceNumber });
                            _logger.LogInfo($"WMI SystemRestore.Delete returned status: {result}");
                            return true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"WMI restore point deletion for sequence #{sequenceNumber} failed.", ex);
                }
                return false;
            });
        }

        public async Task<List<RestorePointItem>> ListRestorePointsAsync()
        {
            return await Task.Run(() =>
            {
                var list = new List<RestorePointItem>();
                try
                {
                    using (var searcher = new ManagementObjectSearcher(@"Root\default", "SELECT * FROM SystemRestore"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            var seq = Convert.ToInt64(obj["SequenceNumber"] ?? 0);
                            var desc = obj["Description"]?.ToString() ?? "N/A";
                            var rawDate = obj["CreationTime"]?.ToString() ?? string.Empty;

                            var date = DateTime.Now;
                            if (!string.IsNullOrEmpty(rawDate))
                            {
                                try
                                {
                                    date = ManagementDateTimeConverter.ToDateTime(rawDate);
                                }
                                catch {}
                            }

                            list.Add(new RestorePointItem
                            {
                                SequenceNumber = seq,
                                Description = desc,
                                CreationTime = date
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"Could not access WMI default SystemRestore class list: {ex.Message}");
                }
                return list;
            });
        }
    }
}
