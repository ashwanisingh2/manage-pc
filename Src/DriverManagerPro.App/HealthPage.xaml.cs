using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class HealthPage : Page
    {
        public HealthPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(HealthViewModel));
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (DataContext is HealthViewModel vm)
            {
                _ = vm.RunAnalysisAsync();
            }
        }
    }
}

