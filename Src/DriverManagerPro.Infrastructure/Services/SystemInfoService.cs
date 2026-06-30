using System;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.Win32;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;

namespace DriverManagerPro.Infrastructure.Services
{
    public class SystemInfoService : ISystemInfoService
    {
        private readonly ILoggingService _logger;

        public SystemInfoService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<SystemInfoModel> GetSystemInfoAsync()
        {
            return await Task.Run(() =>
            {
                var model = new SystemInfoModel();
                try
                {
                    model.ComputerName = Environment.MachineName;

                    // Query basic motherboard/BIOS info
                    using (var searcher = new ManagementObjectSearcher("SELECT Manufacturer, Model FROM Win32_ComputerSystem"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            model.Manufacturer = obj["Manufacturer"]?.ToString() ?? "Unknown";
                            model.Model = obj["Model"]?.ToString() ?? "Unknown";
                        }
                    }

                    using (var searcher = new ManagementObjectSearcher("SELECT Name, Version FROM Win32_Bios"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            model.BiosVersion = $"{obj["Name"]} v{obj["Version"]}";
                        }
                    }

                    // Query CPU info
                    using (var searcher = new ManagementObjectSearcher("SELECT Name, NumberOfCores FROM Win32_Processor"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            model.CpuName = $"{obj["Name"]} ({obj["NumberOfCores"]} Cores)";
                        }
                    }

                    // Query RAM info
                    using (var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            var totalBytes = Convert.ToDouble(obj["TotalPhysicalMemory"] ?? 0);
                            model.RamAmount = $"{Math.Round(totalBytes / (1024 * 1024 * 1024), 2)} GB";
                        }
                    }

                    // Query GPU info
                    using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_VideoController"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            if (string.IsNullOrEmpty(model.GpuName))
                                model.GpuName = obj["Name"]?.ToString() ?? "Unknown";
                            else
                                model.GpuName += ", " + obj["Name"]?.ToString();
                        }
                    }

                    // Query OS info
                    using (var searcher = new ManagementObjectSearcher("SELECT Caption, Version, OSArchitecture FROM Win32_OperatingSystem"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            model.WindowsVersion = obj["Caption"]?.ToString() ?? "Windows OS";
                            model.BuildNumber = obj["Version"]?.ToString() ?? "N/A";
                            model.Architecture = obj["OSArchitecture"]?.ToString() ?? "N/A";
                        }
                    }

                    // Query Audio
                    using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_SoundDevice"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            if (string.IsNullOrEmpty(model.AudioDevices))
                                model.AudioDevices = obj["Name"]?.ToString() ?? "Unknown";
                            else
                                model.AudioDevices += ", " + obj["Name"]?.ToString();
                        }
                    }

                    // Query Network
                    using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_NetworkAdapter WHERE NetConnectionStatus = 2"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            if (string.IsNullOrEmpty(model.NetworkAdapters))
                                model.NetworkAdapters = obj["Name"]?.ToString() ?? "Unknown";
                            else
                                model.NetworkAdapters += "; " + obj["Name"]?.ToString();
                        }
                    }

                    // Disk Drives
                    using (var searcher = new ManagementObjectSearcher("SELECT Model, Size FROM Win32_DiskDrive"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            var sizeGb = Convert.ToDouble(obj["Size"] ?? 0) / (1024.0 * 1024.0 * 1024.0);
                            var diskInfo = $"{obj["Model"]} ({Math.Round(sizeGb, 0)} GB)";
                            if (string.IsNullOrEmpty(model.DiskDrives))
                                model.DiskDrives = diskInfo;
                            else
                                model.DiskDrives += ", " + diskInfo;
                        }
                    }

                    // TPM Status (Registry / WMI fallback)
                    model.TpmStatus = GetTpmStatus();

                    // Secure Boot Status (Registry check)
                    model.SecureBootStatus = GetSecureBootStatus();

                    // BitLocker Status
                    model.BitLockerStatus = GetBitLockerStatus();
                }
                catch (Exception ex)
                {
                    _logger.LogError("Failed to construct complete system hardware details profile.", ex);
                }

                return model;
            });
        }

        private string GetTpmStatus()
        {
            try
            {
                var searcher = new ManagementObjectSearcher(@"Root\CIMv2\Security\MicrosoftTpm", "SELECT IsEnabled_InitialValue, IsActivated_InitialValue FROM Win32_Tpm");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var enabled = Convert.ToBoolean(obj["IsEnabled_InitialValue"] ?? false);
                    var activated = Convert.ToBoolean(obj["IsActivated_InitialValue"] ?? false);
                    return enabled && activated ? "Enabled & Active" : "Disabled/Inactive";
                }
            }
            catch
            {
                // Fallback to registry check
                try
                {
                    using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tpm");
                    if (key != null)
                    {
                        var startVal = key.GetValue("Start");
                        if (startVal != null && (int)startVal != 4)
                        {
                            return "Detected (Start Service Active)";
                        }
                    }
                }
                catch {}
            }
            return "TPM Module Missing or Disabled";
        }

        private string GetSecureBootStatus()
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\SecureBoot\State");
                if (key != null)
                {
                    var val = key.GetValue("UEFISecureBootEnabled");
                    if (val != null && Convert.ToInt32(val) == 1)
                    {
                        return "Enabled (UEFI Verified)";
                    }
                }
            }
            catch {}
            return "Disabled or Unsupported BIOS";
        }

        private string GetBitLockerStatus()
        {
            try
            {
                var searcher = new ManagementObjectSearcher(@"Root\CIMv2\Security\MicrosoftVolumeEncryption", "SELECT ProtectionStatus FROM Win32_EncryptableVolume WHERE DriveLetter = 'C:'");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var status = Convert.ToUInt32(obj["ProtectionStatus"] ?? 0);
                    return status == 1 ? "Encrypted (Active)" : "Decrypted (Inactive)";
                }
            }
            catch
            {
                // Fallback to checking registry or service state
            }
            return "Disabled or Protection Status Query Blocked";
        }
    }
}
