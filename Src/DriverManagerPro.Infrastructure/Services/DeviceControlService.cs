using System;
using System.Diagnostics;
using System.Threading.Tasks;
using DriverManagerPro.Core.Services;
using DriverManagerPro.Infrastructure.Native;

namespace DriverManagerPro.Infrastructure.Services
{
    public class DeviceControlService : IDeviceControlService
    {
        private readonly ILoggingService _logger;

        public DeviceControlService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<bool> EnableDeviceAsync(string deviceInstanceId)
        {
            return await Task.Run(() =>
            {
                _logger.LogInfo($"Enabling device: {deviceInstanceId}");
                return RunPnpUtilCommand($"/enable-device \"{deviceInstanceId}\"");
            });
        }

        public async Task<bool> DisableDeviceAsync(string deviceInstanceId)
        {
            return await Task.Run(() =>
            {
                _logger.LogInfo($"Disabling device: {deviceInstanceId}");
                return RunPnpUtilCommand($"/disable-device \"{deviceInstanceId}\"");
            });
        }

        public async Task<bool> RestartDeviceAsync(string deviceInstanceId)
        {
            return await Task.Run(() =>
            {
                _logger.LogInfo($"Restarting device: {deviceInstanceId}");
                return RunPnpUtilCommand($"/restart-device \"{deviceInstanceId}\"");
            });
        }

        public async Task<bool> ScanHardwareChangesAsync()
        {
            return await Task.Run(() =>
            {
                _logger.LogInfo("Scanning hardware changes using PnPUtil...");
                return RunPnpUtilCommand("/scan-devices");
            });
        }

        public void OpenDeviceProperties(string deviceInstanceId)
        {
            try
            {
                _logger.LogInfo($"Opening hardware device properties view: {deviceInstanceId}");
                var processInfo = new ProcessStartInfo
                {
                    FileName = "rundll32.exe",
                    Arguments = $"devmgr.dll,DeviceProperties_RunDLL /DeviceID \"{deviceInstanceId}\"",
                    UseShellExecute = true
                };
                Process.Start(processInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed opening Device properties: {deviceInstanceId}", ex);
            }
        }

        public void OpenDeviceManager()
        {
            try
            {
                _logger.LogInfo("Opening native devmgmt.msc...");
                var processInfo = new ProcessStartInfo
                {
                    FileName = "devmgmt.msc",
                    UseShellExecute = true
                };
                Process.Start(processInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed launching devmgmt.msc", ex);
            }
        }

        private bool RunPnpUtilCommand(string arguments)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "pnputil.exe",
                    Arguments = arguments,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process != null)
                {
                    process.WaitForExit();
                    var output = process.StandardOutput.ReadToEnd();
                    _logger.LogInfo($"PnPUtil output for arguments '{arguments}':\n{output}");
                    return process.ExitCode == 0;
                }
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Execution of PnPUtil command '{arguments}' failed.", ex);
                return false;
            }
        }
    }
}
