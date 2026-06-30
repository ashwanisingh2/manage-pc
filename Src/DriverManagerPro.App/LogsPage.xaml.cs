using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class LogsPage : Page
    {
        public LogsPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(LogsViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is LogsViewModel vm)
            {
                vm.RefreshLogs();
            }
        }
    }
}

