using System;
using Windows.Storage.Pickers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class ReportsPage : Page
    {
        public ReportsPage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(ReportsViewModel));
        }

        private async void Browse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var folderPicker = new FolderPicker();
                folderPicker.FileTypeFilter.Add("*");

                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.Services.GetService(typeof(MainWindow)) ?? Window.Current);
                WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);

                var folder = await folderPicker.PickSingleFolderAsync();
                if (folder != null && DataContext is ReportsViewModel vm)
                {
                    vm.ExportPath = folder.Path;
                }
            }
            catch
            {
                // Fallback to manual entry if window handle registration fails
            }
        }
    }
}

