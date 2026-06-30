using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DriverManagerPro.Core.Models;

namespace DriverManagerPro.Core.Services
{
    public interface ISystemRestoreService
    {
        Task<bool> CreateRestorePointAsync(string description);
        Task<bool> DeleteRestorePointAsync(long sequenceNumber);
        Task<List<RestorePointItem>> ListRestorePointsAsync();
    }
}
