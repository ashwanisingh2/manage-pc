using System.Collections.Generic;
using System.Threading.Tasks;
using DriverManagerPro.Core.Models;

namespace DriverManagerPro.Core.Services
{
    public interface IDriverInventoryService
    {
        Task<List<DriverDevice>> GetInstalledDriversAsync();
        Task<List<MissingDevice>> GetMissingDriversAsync();
        Task<HealthReport> AnalyzeHealthAsync(List<DriverDevice> drivers);
    }
}
