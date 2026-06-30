using System;
using Microsoft.UI.Xaml;
using DriverManagerPro.Core.Services;
using DriverManagerPro.Infrastructure.Services;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public partial class App : Application
    {
        private Window? _window;

        // Static Service Provider for VM and View lookups
        public static IServiceProvider Services { get; private set; } = null!;

        public App()
        {
            this.InitializeComponent();
            ConfigureServices();
        }

        private void ConfigureServices()
        {
            var serviceProvider = new SimpleServiceProvider();

            // Services
            var logger = new LoggingService();
            serviceProvider.Register<ILoggingService>(logger);

            var settings = new SettingsService();
            serviceProvider.Register<ISettingsService>(settings);

            var inventory = new DriverInventoryService(logger);
            serviceProvider.Register<IDriverInventoryService>(inventory);

            var backup = new DriverBackupService(logger);
            serviceProvider.Register<IDriverBackupService>(backup);

            var restore = new DriverRestoreService(logger);
            serviceProvider.Register<IDriverRestoreService>(restore);

            var devControl = new DeviceControlService(logger);
            serviceProvider.Register<IDeviceControlService>(devControl);

            var sysInfo = new SystemInfoService(logger);
            serviceProvider.Register<ISystemInfoService>(sysInfo);

            var sysRestore = new SystemRestoreService(logger);
            serviceProvider.Register<ISystemRestoreService>(sysRestore);

            var oem = new OemSupportService(logger);
            serviceProvider.Register<IOemSupportService>(oem);

            var reporting = new ReportingService(logger);
            serviceProvider.Register<IReportingService>(reporting);

            // ViewModels
            var inventoryVM = new InventoryViewModel(inventory, logger);
            var missingVM = new MissingDriversViewModel(inventory, logger);
            var backupVM = new BackupViewModel(backup, inventory, settings, logger);
            var restoreVM = new RestoreViewModel(restore, logger);
            var healthVM = new HealthViewModel(inventory, logger);
            var sysInfoVM = new SystemInfoViewModel(sysInfo, logger);
            var oemVM = new OemViewModel(oem, logger);
            var deviceControlVM = new DeviceControlViewModel(devControl, logger);
            var restorePointVM = new RestorePointViewModel(sysRestore, logger);
            var reportsVM = new ReportsViewModel(reporting, inventory, settings, logger);
            var settingsVM = new SettingsViewModel(settings, logger);
            var logsVM = new LogsViewModel(logger);

            var mainVM = new MainViewModel(
                inventoryVM, missingVM, backupVM, restoreVM, healthVM,
                sysInfoVM, oemVM, deviceControlVM, restorePointVM,
                reportsVM, settingsVM, logsVM
            );

            serviceProvider.Register(mainVM);
            serviceProvider.Register(inventoryVM);
            serviceProvider.Register(missingVM);
            serviceProvider.Register(backupVM);
            serviceProvider.Register(restoreVM);
            serviceProvider.Register(healthVM);
            serviceProvider.Register(sysInfoVM);
            serviceProvider.Register(oemVM);
            serviceProvider.Register(deviceControlVM);
            serviceProvider.Register(restorePointVM);
            serviceProvider.Register(reportsVM);
            serviceProvider.Register(settingsVM);
            serviceProvider.Register(logsVM);

            Services = serviceProvider;
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            _window.Activate();
        }
    }

    // A simple dependency injection container implementation
    public class SimpleServiceProvider : IServiceProvider
    {
        private readonly System.Collections.Generic.Dictionary<Type, object> _instances = new();

        public void Register<T>(object instance)
        {
            _instances[typeof(T)] = instance;
        }

        public object? GetService(Type serviceType)
        {
            _instances.TryGetValue(serviceType, out var instance);
            return instance;
        }
    }
}

