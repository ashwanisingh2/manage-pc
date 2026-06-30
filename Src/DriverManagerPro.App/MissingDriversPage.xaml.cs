using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class MissingDriversPage : Page
    {
        public MissingDriversPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(MissingDriversViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is MissingDriversViewModel vm)
            {
                _ = vm.ScanAsync();
            }
        }
    }
}

