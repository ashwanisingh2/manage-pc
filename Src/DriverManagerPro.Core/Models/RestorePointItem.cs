using System;

namespace DriverManagerPro.Core.Models
{
    public class RestorePointItem
    {
        public long SequenceNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; }
    }
}
