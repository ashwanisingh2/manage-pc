using System.Threading.Tasks;
using DriverManagerPro.Core.Models;

namespace DriverManagerPro.Core.Services
{
    public interface IReportingService
    {
        Task<bool> GeneratePdfReportAsync(string filePath, List<DriverDevice> drivers, List<MissingDevice> missing, HealthReport health);
        Task<bool> GenerateHtmlReportAsync(string filePath, List<DriverDevice> drivers, List<MissingDevice> missing, HealthReport health);
        Task<bool> GenerateCsvReportAsync(string filePath, List<DriverDevice> drivers);
        Task<bool> GenerateJsonReportAsync(string filePath, List<DriverDevice> drivers, List<MissingDevice> missing, HealthReport health);
        Task<bool> GenerateXmlReportAsync(string filePath, List<DriverDevice> drivers, List<MissingDevice> missing, HealthReport health);
    }
}
