namespace DriverManagerPro.Core.Models
{
    public class SystemInfoModel
    {
        public string ComputerName { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string BiosVersion { get; set; } = string.Empty;
        public string CpuName { get; set; } = string.Empty;
        public string RamAmount { get; set; } = string.Empty;
        public string GpuName { get; set; } = string.Empty;
        public string AudioDevices { get; set; } = string.Empty;
        public string NetworkAdapters { get; set; } = string.Empty;
        public string BluetoothDevices { get; set; } = string.Empty;
        public string DiskDrives { get; set; } = string.Empty;
        public string WindowsVersion { get; set; } = string.Empty;
        public string BuildNumber { get; set; } = string.Empty;
        public string Architecture { get; set; } = string.Empty;
        public string TpmStatus { get; set; } = string.Empty;
        public string SecureBootStatus { get; set; } = string.Empty;
        public string BitLockerStatus { get; set; } = string.Empty;
    }
}
