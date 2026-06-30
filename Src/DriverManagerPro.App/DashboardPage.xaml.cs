using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace DriverManagerPro.App
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            this.InitializeComponent();
        }

        private Frame? GetParentFrame()
        {
            // Traverse up to find the central shell Frame
            if (this.Frame != null) return this.Frame;
            return null;
        }

        private void ScanInventory_Click(object sender, RoutedEventArgs e)
        {
            GetParentFrame()?.Navigate(typeof(InventoryPage));
        }

        private void BackupDrivers_Click(object sender, RoutedEventArgs e)
        {
            GetParentFrame()?.Navigate(typeof(BackupPage));
        }

        private void DetectMissing_Click(object sender, RoutedEventArgs e)
        {
            GetParentFrame()?.Navigate(typeof(MissingDriversPage));
        }

        private void VerifyHealth_Click(object sender, RoutedEventArgs e)
        {
            GetParentFrame()?.Navigate(typeof(HealthPage));
        }

        private void OpenOemSupport_Click(object sender, RoutedEventArgs e)
        {
            GetParentFrame()?.Navigate(typeof(OemPage));
        }

        private void RestorePoints_Click(object sender, RoutedEventArgs e)
        {
            GetParentFrame()?.Navigate(typeof(RestorePointPage));
        }
    }
}

