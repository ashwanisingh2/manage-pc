using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class OemPage : Page
    {
        public OemPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(OemViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is OemViewModel vm)
            {
                _ = vm.ScanOemAsync();
            }
        }
    }
}

