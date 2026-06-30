using Microsoft.UI.Xaml.Controls;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(SettingsViewModel));
        }
    }
}

