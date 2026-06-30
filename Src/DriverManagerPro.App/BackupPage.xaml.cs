using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class BackupPage : Page
    {
        public BackupPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(BackupViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is BackupViewModel vm)
            {
                _ = vm.LoadDriversAsync();
                _ = vm.LoadHistoryAsync();
            }
        }
    }
}

