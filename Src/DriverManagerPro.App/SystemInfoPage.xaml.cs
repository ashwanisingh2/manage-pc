using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class SystemInfoPage : Page
    {
        public SystemInfoPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(SystemInfoViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is SystemInfoViewModel vm)
            {
                _ = vm.LoadInfoAsync();
            }
        }
    }
}

