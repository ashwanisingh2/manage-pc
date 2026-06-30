namespace DriverManagerPro.Core.Models
{
    public class MissingDevice
    {
        public string DeviceName { get; set; } = string.Empty;
        public string HardwareId { get; set; } = string.Empty;
        public string VendorId { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public string DeviceClass { get; set; } = string.Empty;
        public uint ProblemCode { get; set; }
        public string RecommendedOem { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty; // High, Medium, Low
        public string DeviceInstanceId { get; set; } = string.Empty;
    }
}
