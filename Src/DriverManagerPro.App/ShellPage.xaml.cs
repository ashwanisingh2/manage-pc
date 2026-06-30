using System;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace DriverManagerPro.App
{
    public sealed partial class ShellPage : Page
    {
        public ShellPage()
        {
            this.InitializeComponent();
            ContentFrame.Navigate(typeof(DashboardPage));
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                ContentFrame.Navigate(typeof(SettingsPage));
                sender.Header = "Settings";
                return;
            }

            if (args.SelectedItemContainer is NavigationViewItem item)
            {
                var tag = item.Tag?.ToString();
                if (!string.IsNullOrEmpty(tag))
                {
                    var type = Type.GetType($"DriverManagerPro.App.Views.{tag}");
                    if (type != null)
                    {
                        ContentFrame.Navigate(type);
                        sender.Header = item.Content.ToString();
                    }
                }
            }
        }
    }
}

