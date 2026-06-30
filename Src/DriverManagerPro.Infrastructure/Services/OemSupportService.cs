using System;
using System.Diagnostics;
using System.Management;
using System.Threading.Tasks;
using DriverManagerPro.Core.Services;

namespace DriverManagerPro.Infrastructure.Services
{
    public class OemSupportService : IOemSupportService
    {
        private readonly ILoggingService _logger;

        public OemSupportService(ILoggingService logger)
        {
            _logger = logger;
        }

        public async Task<string> DetectOemManufacturerAsync()
        {
            return await Task.Run(() => GetWmiProperty("Win32_ComputerSystem", "Manufacturer"));
        }

        public async Task<string> DetectModelAsync()
        {
            return await Task.Run(() => GetWmiProperty("Win32_ComputerSystem", "Model"));
        }

        public async Task<string> DetectSerialNumberAsync()
        {
            return await Task.Run(() => GetWmiProperty("Win32_Bios", "SerialNumber"));
        }

        public async Task<string> DetectProductNumberAsync()
        {
            return await Task.Run(() =>
            {
                // Surface / Lenovo specific WMI queries can extract SKU/Product code or fall back to SystemSKU
                var sku = GetWmiProperty("Win32_ComputerSystem", "SystemSKUNumber");
                if (string.IsNullOrEmpty(sku) || sku == "N/A")
                {
                    sku = GetWmiProperty("Win32_BaseBoard", "Product");
                }
                return sku;
            });
        }

        public async Task<string> DetectMotherboardAsync()
        {
            return await Task.Run(() =>
            {
                var mfg = GetWmiProperty("Win32_BaseBoard", "Manufacturer");
                var prod = GetWmiProperty("Win32_BaseBoard", "Product");
                var ver = GetWmiProperty("Win32_BaseBoard", "Version");
                return $"{mfg} {prod} (v{ver})";
            });
        }

        public async Task<string> GetOemDriverPageUrlAsync()
        {
            var manufacturer = await DetectOemManufacturerAsync();
            var serial = await DetectSerialNumberAsync();

            manufacturer = manufacturer.ToLowerInvariant();

            if (manufacturer.Contains("dell"))
            {
                // Service Tag lookup URL
                return $"https://www.dell.com/support/home/en-us/product-support/servicetag/{serial}/drivers";
            }
            if (manufacturer.Contains("hp") || manufacturer.Contains("hewlett-packard"))
            {
                return "https://support.hp.com/us-en/drivers";
            }
            if (manufacturer.Contains("lenovo"))
            {
                return "https://pcsupport.lenovo.com/us/en/products/search";
            }
            if (manufacturer.Contains("asus"))
            {
                return "https://www.asus.com/support/Download-Center/";
            }
            if (manufacturer.Contains("microsoft") && (await DetectModelAsync()).Contains("surface", StringComparison.OrdinalIgnoreCase))
            {
                return "https://support.microsoft.com/en-us/surface/download-drivers-and-firmware-for-surface-09bb2e09-2a4b-cb69-0951-4dacd302777d";
            }
            if (manufacturer.Contains("intel") && (await DetectModelAsync()).Contains("nuc", StringComparison.OrdinalIgnoreCase))
            {
                return "https://www.intel.com/content/www/us/en/download-center/home.html";
            }
            if (manufacturer.Contains("gigabyte"))
            {
                return "https://www.gigabyte.com/Support/Consumer/Download-Center";
            }
            if (manufacturer.Contains("msi"))
            {
                return "https://www.msi.com/support/download";
            }
            if (manufacturer.Contains("acer"))
            {
                return "https://www.acer.com/ac/en/US/content/support";
            }

            // Fallback generic page
            return "https://support.microsoft.com/en-us/windows/update-drivers-manually-in-windows-ec62f40c-ffdf-f459-621b-ae54d2d4b3da";
        }

        public async Task OpenOemDriverPageAsync()
        {
            var url = await GetOemDriverPageUrlAsync();
            _logger.LogInfo($"Resolved OEM destination URL: {url}");
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to open OEM support portal URL: {url}", ex);
            }
        }

        private string GetWmiProperty(string wmiClass, string propertyName)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher($"SELECT {propertyName} FROM {wmiClass}");
                foreach (ManagementObject obj in searcher.Get())
                {
                    return obj[propertyName]?.ToString()?.Trim() ?? "N/A";
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Failed fetching WMI property {propertyName} from class {wmiClass}: {ex.Message}");
            }
            return "N/A";
        }
    }
}
