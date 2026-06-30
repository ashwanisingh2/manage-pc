using System.Threading.Tasks;

namespace DriverManagerPro.Core.Services
{
    public interface IOemSupportService
    {
        Task<string> DetectOemManufacturerAsync();
        Task<string> DetectModelAsync();
        Task<string> DetectSerialNumberAsync();
        Task<string> DetectProductNumberAsync();
        Task<string> DetectMotherboardAsync();
        Task<string> GetOemDriverPageUrlAsync();
        Task OpenOemDriverPageAsync();
    }
}
