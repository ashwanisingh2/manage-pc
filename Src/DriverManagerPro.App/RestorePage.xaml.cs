using System;
using Windows.Storage.Pickers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using DriverManagerPro.ViewModels.ViewModels;

namespace DriverManagerPro.App
{
    public sealed partial class RestorePage : Page
    {
        public RestorePage()
        {
            this.InitializeComponent();
            this.DataContext = App.Services.GetService(typeof(RestoreViewModel));
        }

        private async void Browse_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var folderPicker = new FolderPicker();
                folderPicker.FileTypeFilter.Add("*");

                // Get MainWindow window handle to associate Picker
                var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.Services.GetService(typeof(MainWindow)) ?? Window.Current);
                WinRT.Interop.InitializeWithWindow.Initialize(folderPicker, hwnd);

                var folder = await folderPicker.PickSingleFolderAsync();
                if (folder != null && DataContext is RestoreViewModel vm)
                {
                    vm.RestoreSourcePath = folder.Path;
                }
            }
            catch
            {
                // Fallback to text input if window handle retrieval fails in designer or unpackaged setups
            }
        }
    }
}

