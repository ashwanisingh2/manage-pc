namespace DriverManagerPro.Core.Models
{
    public class DriverDevice
    {
        public string DriverName { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceClass { get; set; } = string.Empty;
        public string DriverProvider { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public string ReleaseDate { get; set; } = string.Empty;
        public string InfFile { get; set; } = string.Empty;
        public string PublishedName { get; set; } = string.Empty;
        public string DigitalSignature { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string DeviceStatus { get; set; } = string.Empty;
        public string DriverStatus { get; set; } = string.Empty;
        public List<string> HardwareIds { get; set; } = new();
        public List<string> CompatibleIds { get; set; } = new();
        public string Location { get; set; } = string.Empty;
        public string BusType { get; set; } = string.Empty;
        public string ClassGuid { get; set; } = string.Empty;
        public string DriverStorePath { get; set; } = string.Empty;
        public long DriverSize { get; set; }
        public string DriverType { get; set; } = string.Empty; // Microsoft vs Third-party
        public bool IsBootCritical { get; set; }
        public uint DriverRank { get; set; }
        public string DeviceInstanceId { get; set; } = string.Empty;
        public string PnpDeviceId { get; set; } = string.Empty;
        public string FriendlyName { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
        public string DriverSource { get; set; } = string.Empty;
        public bool IsOemInf { get; set; }
        public string ExportDriverPath { get; set; } = string.Empty;
        public bool IsSigned { get; set; }
        public string WhqlStatus { get; set; } = string.Empty;
    }
}
