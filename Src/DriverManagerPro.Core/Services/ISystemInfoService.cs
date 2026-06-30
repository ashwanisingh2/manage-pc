using System.Threading.Tasks;
using DriverManagerPro.Core.Models;

namespace DriverManagerPro.Core.Services
{
    public interface ISystemInfoService
    {
        Task<SystemInfoModel> GetSystemInfoAsync();
    }
}
