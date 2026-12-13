using System;
using Microsoft.Web.WebView2.Core;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace CouchCards
{
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            Application.Current.RequiresPointerMode = ApplicationRequiresPointerMode.WhenRequested;
            SystemNavigationManager.GetForCurrentView().BackRequested += OnBack;
            Loaded += OnLoaded;
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            await Web.EnsureCoreWebView2Async();
            Web.CoreWebView2.SetVirtualHostNameToFolderMapping(
                "app.example", "Web", CoreWebView2HostResourceAccessKind.Allow);
            Web.Source = new Uri("https://app.example/index.html");
            Web.NavigationCompleted += (s, a) => Web.Focus(FocusState.Programmatic);
        }

        // B returns to the deck list; on the deck list it leaves the app.
        private async void OnBack(object sender, BackRequestedEventArgs e)
        {
            if (Web.CoreWebView2 == null) return;
            e.Handled = true;
            var onHome = await Web.ExecuteScriptAsync("document.getElementById('home').hidden");
            if (onHome == "false") Application.Current.Exit();
            else await Web.ExecuteScriptAsync("home()");
        }
    }
}
