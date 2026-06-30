using Microsoft.UI.Xaml.Controls;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class DeviceControlPage : Page
    {
        public DeviceControlPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(DeviceControlViewModel));
        }
    }
}

