using System.Threading.Tasks;

namespace DriverManagerPro.Core.Services
{
    public interface IDeviceControlService
    {
        Task<bool> EnableDeviceAsync(string deviceInstanceId);
        Task<bool> DisableDeviceAsync(string deviceInstanceId);
        Task<bool> RestartDeviceAsync(string deviceInstanceId);
        Task<bool> ScanHardwareChangesAsync();
        void OpenDeviceProperties(string deviceInstanceId);
        void OpenDeviceManager();
    }
}
