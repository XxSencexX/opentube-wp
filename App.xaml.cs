using Windows.UI.Xaml;

namespace OpenTube.WP
{
    sealed partial class App : Application
    {
        public App() => InitializeComponent();
        protected override void OnLaunched(Windows.ApplicationModel.Activation.LaunchActivatedEventArgs e)
        {
            if (Window.Current.Content == null) Window.Current.Content = new MainPage();
            Window.Current.Activate();
        }
    }
}
