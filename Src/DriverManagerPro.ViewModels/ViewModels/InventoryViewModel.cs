using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using DriverManagerPro.Core.Models;
using DriverManagerPro.Core.Services;
using DriverManagerPro.ViewModels.Commands;

namespace DriverManagerPro.ViewModels.ViewModels
{
    public class InventoryViewModel : ViewModelBase
    {
        private readonly IDriverInventoryService _inventoryService;
        private readonly ILoggingService _logger;

        private List<DriverDevice> _allDrivers = new();
        private ObservableCollection<DriverDevice> _filteredDrivers = new();
        private DriverDevice? _selectedDriver;
        private string _searchText = string.Empty;
        private bool _isLoading;

        // Filter toggles
        private bool _filterMicrosoft = true;
        private bool _filterThirdParty = true;
        private bool _filterUnsigned;
        private bool _filterDisabled;

        public ObservableCollection<DriverDevice> FilteredDrivers
        {
            get => _filteredDrivers;
            set => SetProperty(ref _filteredDrivers, value);
        }

        public DriverDevice? SelectedDriver
        {
            get => _selectedDriver;
            set => SetProperty(ref _selectedDriver, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    ApplyFiltersAndSearch();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public bool FilterMicrosoft
        {
            get => _filterMicrosoft;
            set { if (SetProperty(ref _filterMicrosoft, value)) ApplyFiltersAndSearch(); }
        }

        public bool FilterThirdParty
        {
            get => _filterThirdParty;
            set { if (SetProperty(ref _filterThirdParty, value)) ApplyFiltersAndSearch(); }
        }

        public bool FilterUnsigned
        {
            get => _filterUnsigned;
            set { if (SetProperty(ref _filterUnsigned, value)) ApplyFiltersAndSearch(); }
        }

        public bool FilterDisabled
        {
            get => _filterDisabled;
            set { if (SetProperty(ref _filterDisabled, value)) ApplyFiltersAndSearch(); }
        }

        public ICommand LoadDriversCommand { get; }

        public InventoryViewModel(IDriverInventoryService inventoryService, ILoggingService logger)
        {
            _inventoryService = inventoryService;
            _logger = logger;
            LoadDriversCommand = new RelayCommand(async () => await LoadDriversAsync());
        }

        public async Task LoadDriversAsync()
        {
            IsLoading = true;
            _logger.LogInfo("Scanning for installed drivers...");
            try
            {
                _allDrivers = await _inventoryService.GetInstalledDriversAsync();
                ApplyFiltersAndSearch();
                _logger.LogInfo($"Successfully loaded {_allDrivers.Count} drivers.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to load driver inventory.", ex);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void ApplyFiltersAndSearch()
        {
            var query = _allDrivers.AsQueryable();

            // Apply search term
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(d => 
                    d.DriverName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.DeviceName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.DriverProvider.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.Manufacturer.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.DeviceClass.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    d.InfFile.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            // Apply type filters
            if (!FilterMicrosoft || !FilterThirdParty)
            {
                if (FilterMicrosoft)
                {
                    query = query.Where(d => d.DriverType.Equals("Microsoft", StringComparison.OrdinalIgnoreCase) || d.DriverProvider.Contains("Microsoft", StringComparison.OrdinalIgnoreCase));
                }
                else if (FilterThirdParty)
                {
                    query = query.Where(d => !d.DriverType.Equals("Microsoft", StringComparison.OrdinalIgnoreCase) && !d.DriverProvider.Contains("Microsoft", StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    query = query.Where(d => false);
                }
            }

            if (FilterUnsigned)
            {
                query = query.Where(d => !d.IsSigned);
            }

            if (FilterDisabled)
            {
                query = query.Where(d => d.CurrentStatus.Contains("Disabled", StringComparison.OrdinalIgnoreCase) || d.DeviceStatus.Contains("Disabled", StringComparison.OrdinalIgnoreCase));
            }

            FilteredDrivers = new ObservableCollection<DriverDevice>(query.ToList());
        }
    }
}
