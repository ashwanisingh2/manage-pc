using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DriverManagerPro.Core.Services
{
    public interface IDriverRestoreService
    {
        Task<bool> RestoreDriversAsync(string sourcePath, List<string> infFiles, bool silent, bool rebootIfRequired, IProgress<double> progress);
        Task<bool> ValidateRestoreSourceAsync(string sourcePath);
    }
}
