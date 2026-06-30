using System;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class RestorePointPage : Page
    {
        public RestorePointPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(RestorePointViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is RestorePointViewModel vm)
            {
                _ = vm.LoadRestorePointsAsync();
            }
        }

        private void LaunchSystemRestore_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "rstrui.exe",
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                if (DataContext is RestorePointViewModel vm)
                {
                    vm.StatusText = $"Could not launch rstrui.exe: {ex.Message}";
                }
            }
        }
    }
}

