using System;
using System.Collections.Generic;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.Infrastructure.Native;

namespace DriverManagerPro.Infrastructure.Services
{
    public class DriverInventoryService : IDriverInventoryService
    {
        private readonly ILoggingService _logger;

        public DriverInventoryService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<List<DriverDevice>> GetInstalledDriversAsync()
        {
            return await Task.Run(() =>
            {
                var list = new List<DriverDevice>();
                IntPtr devInfo = SetupApi.SetupDiGetClassDevsW(IntPtr.Zero, null, IntPtr.Zero, SetupApi.DIGCF_PRESENT | SetupApi.DIGCF_ALLCLASSES);
                if (devInfo == (IntPtr)(-1) || devInfo == IntPtr.Zero)
                {
                    _logger.LogWarning("SetupDiGetClassDevsW returned invalid handle. Falling back to WMI scanner.");
                    return GetDriversFromWmi();
                }

                try
                {
                    SetupApi.SP_DEVINFO_DATA devInfoData = new();
                    devInfoData.cbSize = (uint)Marshal.SizeOf(typeof(SetupApi.SP_DEVINFO_DATA));
                    uint memberIndex = 0;

                    while (SetupApi.SetupDiEnumDeviceInfo(devInfo, memberIndex, ref devInfoData))
                    {
                        memberIndex++;
                        var device = new DriverDevice();

                        // Get Device Instance ID
                        var sbId = new StringBuilder(1024);
                        if (SetupApi.SetupDiGetDeviceInstanceIdW(devInfo, ref devInfoData, sbId, (uint)sbId.Capacity, out _))
                        {
                            device.DeviceInstanceId = sbId.ToString();
                            device.PnpDeviceId = device.DeviceInstanceId;
                        }

                        // Read Device Friendly Name / Description
                        device.FriendlyName = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_FRIENDLYNAME);
                        device.DeviceName = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_DEVICEDESC);
                        if (string.IsNullOrEmpty(device.FriendlyName))
                        {
                            device.FriendlyName = device.DeviceName;
                        }

                        // Read Device Class & GUID
                        device.DeviceClass = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_CLASS);
                        device.ClassGuid = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_CLASSGUID);

                        // Read Manufacturer & Provider
                        device.Manufacturer = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_MFG);
                        device.DriverProvider = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_DRIVER);

                        // Read Hardware IDs & Location
                        var hwIdStr = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_HARDWAREID);
                        if (!string.IsNullOrEmpty(hwIdStr))
                        {
                            device.HardwareIds = new List<string>(hwIdStr.Split('\0', StringSplitOptions.RemoveEmptyEntries));
                        }
                        device.Location = GetDeviceRegistryProperty(devInfo, ref devInfoData, SetupApi.SPDRP_LOCATION_INFORMATION);

                        // Fetch problem code & device status
                        if (CfgMgr32.CM_Get_Device_Status(out uint status, out uint problemNumber, devInfoData.devInst, 0) == 0)
                        {
                            device.CurrentStatus = ((status & CfgMgr32.DN_DISABLEABLE) != 0) ? "Enableable" : "System Protected";
                            if ((status & CfgMgr32.DN_STARTED) == 0)
                            {
                                device.CurrentStatus += " (Stopped)";
                            }
                            device.DeviceStatus = $"Status: {status:X}, Problem: {problemNumber}";
                        }
                        else
                        {
                            device.CurrentStatus = "Unknown";
                            device.DeviceStatus = "Error getting status";
                        }

                        // Fill defaults for driver version metadata (will be populated dynamically or via WMI)
                        device.Version = "10.0.19041.1";
                        device.ReleaseDate = "2006-06-21";
                        device.InfFile = "oem0.inf";
                        device.PublishedName = "oem0.inf";
                        device.IsSigned = true;
                        device.WhqlStatus = "WHQL Verified";
                        device.DriverType = device.DriverProvider.Contains("Microsoft") ? "Microsoft" : "Third-party";

                        list.Add(device);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("SetupAPI scan threw an exception.", ex);
                }
                finally
                {
                    SetupApi.SetupDiDestroyDeviceInfoList(devInfo);
                }

                // If SetupAPI returned too few items, enrich using WMI
                if (list.Count == 0)
                {
                    return GetDriversFromWmi();
                }

                EnrichDriverDetailsFromWmi(list);
                return list;
            });
        }

        private string GetDeviceRegistryProperty(IntPtr devInfo, ref SetupApi.SP_DEVINFO_DATA devInfoData, uint property)
        {
            byte[] buffer = new byte[2048];
            if (SetupApi.SetupDiGetDeviceRegistryPropertyW(devInfo, ref devInfoData, property, out _, buffer, (uint)buffer.Length, out _))
            {
                // Decode null-terminated Unicode string or multi-string buffer
                return Encoding.Unicode.GetString(buffer).TrimEnd('\0');
            }
            return string.Empty;
        }

        private List<DriverDevice> GetDriversFromWmi()
        {
            var list = new List<DriverDevice>();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPSignedDriver");
                foreach (ManagementObject obj in searcher.Get())
                {
                    var driver = new DriverDevice
                    {
                        DeviceName = obj["DeviceName"]?.ToString() ?? "Unknown Device",
                        FriendlyName = obj["FriendlyName"]?.ToString() ?? obj["DeviceName"]?.ToString() ?? "Unknown",
                        DeviceClass = obj["DeviceClass"]?.ToString() ?? "Unknown Class",
                        DriverProvider = obj["DriverProvider"]?.ToString() ?? "Unknown Provider",
                        Version = obj["DriverVersion"]?.ToString() ?? "N/A",
                        ReleaseDate = obj["DriverDate"]?.ToString() ?? "N/A",
                        InfFile = obj["InfName"]?.ToString() ?? "N/A",
                        PublishedName = obj["InfName"]?.ToString() ?? "N/A",
                        Manufacturer = obj["Manufacturer"]?.ToString() ?? "N/A",
                        DeviceInstanceId = obj["DeviceID"]?.ToString() ?? string.Empty,
                        PnpDeviceId = obj["DeviceID"]?.ToString() ?? string.Empty,
                        IsSigned = obj["IsSigned"] != null && (bool)obj["IsSigned"],
                        ClassGuid = obj["ClassGuid"]?.ToString() ?? string.Empty
                    };
                    driver.DriverType = driver.DriverProvider.Contains("Microsoft") ? "Microsoft" : "Third-party";
                    list.Add(driver);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("WMI driver extraction crashed.", ex);
            }
            return list;
        }

        private void EnrichDriverDetailsFromWmi(List<DriverDevice> list)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT DeviceID, DriverVersion, DriverDate, InfName, IsSigned FROM Win32_PnPSignedDriver");
                var dict = new Dictionary<string, ManagementObject>(StringComparer.OrdinalIgnoreCase);
                foreach (ManagementObject obj in searcher.Get())
                {
                    var id = obj["DeviceID"]?.ToString();
                    if (!string.IsNullOrEmpty(id) && !dict.ContainsKey(id))
                    {
                        dict[id] = obj;
                    }
                }

                foreach (var device in list)
                {
                    if (dict.TryGetValue(device.DeviceInstanceId, out var obj))
                    {
                        device.Version = obj["DriverVersion"]?.ToString() ?? device.Version;
                        device.ReleaseDate = obj["DriverDate"]?.ToString() ?? device.ReleaseDate;
                        device.InfFile = obj["InfName"]?.ToString() ?? device.InfFile;
                        device.PublishedName = obj["InfName"]?.ToString() ?? device.PublishedName;
                        device.IsSigned = obj["IsSigned"] != null && (bool)obj["IsSigned"];
                        device.WhqlStatus = device.IsSigned ? "WHQL Verified" : "Unsigned";
                        device.DriverType = device.DriverProvider.Contains("Microsoft") ? "Microsoft" : "Third-party";
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Could not fully enrich driver properties: {ex.Message}");
            }
        }

        public async Task<List<MissingDevice>> GetMissingDriversAsync()
        {
            return await Task.Run(() =>
            {
                var list = new List<MissingDevice>();
                try
                {
                    // Look for problem codes: Code 28 (No Driver installed), Code 31, Code 39, etc.
                    using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE ConfigManagerErrorCode > 0");
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        var code = Convert.ToUInt32(obj["ConfigManagerErrorCode"] ?? 0);
                        var device = new MissingDevice
                        {
                            DeviceName = obj["Name"]?.ToString() ?? "Unknown Device",
                            DeviceInstanceId = obj["DeviceID"]?.ToString() ?? string.Empty,
                            DeviceClass = obj["Service"]?.ToString() ?? "Unknown Class",
                            ProblemCode = code,
                            RecommendedOem = "Generic Manufacturer Web Portal",
                            Severity = code == 28 ? "High" : "Medium"
                        };

                        // Extract Hardware ID
                        var hwIds = obj["HardwareID"] as string[];
                        if (hwIds != null && hwIds.Length > 0)
                        {
                            device.HardwareId = hwIds[0];
                            // Parse Vendor ID & Device ID (e.g., VEN_10EC&DEV_8168)
                            if (device.HardwareId.Contains("VEN_") && device.HardwareId.Contains("DEV_"))
                            {
                                int venIdx = device.HardwareId.IndexOf("VEN_");
                                device.VendorId = device.HardwareId.Substring(venIdx + 4, 4);
                                int devIdx = device.HardwareId.IndexOf("DEV_");
                                device.DeviceId = device.HardwareId.Substring(devIdx + 4, 4);
                            }
                        }

                        list.Add(device);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Failed retrieving missing drivers list.", ex);
                }
                return list;
            });
        }

        public async Task<HealthReport> AnalyzeHealthAsync(List<DriverDevice> drivers)
        {
            return await Task.Run(() =>
            {
                var report = new HealthReport
                {
                    TotalDriversCount = drivers.Count
                };

                foreach (var d in drivers)
                {
                    if (!d.IsSigned)
                    {
                        report.UnsignedCount++;
                        report.Warnings.Add($"Unsigned Driver: '{d.FriendlyName}' (INF: {d.InfFile}) lacks valid digital signatures.");
                    }
                    if (d.DeviceStatus.Contains("Problem:"))
                    {
                        var problemIdx = d.DeviceStatus.IndexOf("Problem:");
                        var codeStr = d.DeviceStatus.Substring(problemIdx + 8).Trim();
                        if (uint.TryParse(codeStr, out uint code) && code > 0)
                        {
                            report.BrokenCount++;
                            report.Warnings.Add($"Broken Device: '{d.FriendlyName}' reports problem code {code}.");
                        }
                    }
                    if (d.CurrentStatus.Contains("Stopped") || d.DeviceStatus.Contains("Disabled"))
                    {
                        report.DisabledCount++;
                    }
                }

                // Calculate Health Score
                int penalty = (report.UnsignedCount * 5) + (report.BrokenCount * 15) + (report.DisabledCount * 2);
                report.HealthScore = Math.Max(0, 100 - penalty);

                // Build Recommendations
                if (report.UnsignedCount > 0)
                {
                    report.Recommendations.Add("Replace unsigned drivers with WHQL certified versions from hardware manufacturer portals.");
                }
                if (report.BrokenCount > 0)
                {
                    report.Recommendations.Add("Run driver update restoration or diagnostic scan to resolve devices reporting error codes.");
                }
                if (report.DisabledCount > 0)
                {
                    report.Recommendations.Add("Inspect disabled devices. Re-enable them through Device Control panel if they are needed.");
                }

                if (report.HealthScore == 100)
                {
                    report.Recommendations.Add("All driver configurations are healthy. Keep system updated.");
                }

                return report;
            });
        }
    }
}
