using System;

namespace DriverManagerPro.Core.Models
{
    public class HistoryItem
    {
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string EventType { get; set; } = string.Empty; // Scan, Backup, Restore, Install
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Success, Failed
        public string Details { get; set; } = string.Empty;
    }
}
