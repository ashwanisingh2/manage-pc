namespace DriverManagerPro.Core.Models
{
    public class HealthReport
    {
        public int HealthScore { get; set; } = 100;
        public List<string> Warnings { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
        public int UnsignedCount { get; set; }
        public int BrokenCount { get; set; }
        public int DisabledCount { get; set; }
        public int DuplicateCount { get; set; }
        public int OutdatedCount { get; set; }
        public int TotalDriversCount { get; set; }
    }
}
