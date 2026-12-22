using System;
using System.Collections.ObjectModel;
using System.Linq;
using Windows.Data.Json;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;

namespace OpenTube.WP
{
    public sealed partial class MainPage : Page
    {
        // Supply your own key locally; never commit a real key to source control.
        private const string ApiKey = "YOUR_YOUTUBE_DATA_API_KEY";
        private readonly ObservableCollection<VideoItem> _items = new ObservableCollection<VideoItem>();

        public MainPage() { InitializeComponent(); Results.ItemsSource = _items; }

        private async void Search_Click(object sender, RoutedEventArgs e) => await SearchAsync();
        private async void QueryBox_KeyDown(object sender, KeyRoutedEventArgs e) { if (e.Key == Windows.System.VirtualKey.Enter) await SearchAsync(); }

        private async System.Threading.Tasks.Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(QueryBox.Text) || ApiKey.StartsWith("YOUR_"))
            { _items.Clear(); _items.Add(new VideoItem { Title = "Add a YouTube Data API key in MainPage.xaml.cs", Description = "Create a key in Google Cloud, enable YouTube Data API v3, and keep the key private." }); return; }
            var url = "https://www.googleapis.com/youtube/v3/search?part=snippet&type=video&maxResults=25&q=" + Uri.EscapeDataString(QueryBox.Text) + "&key=" + ApiKey;
            using (var client = new System.Net.Http.HttpClient())
            {
                var json = JsonObject.Parse(await client.GetStringAsync(new Uri(url)));
                _items.Clear();
                foreach (var value in json.GetNamedArray("items"))
                {
                    var item = value.GetObject(); var snippet = item.GetNamedObject("snippet");
                    _items.Add(new VideoItem { Id = item.GetNamedObject("id").GetNamedString("videoId"), Title = snippet.GetNamedString("title"), Channel = snippet.GetNamedString("channelTitle"), Description = snippet.GetNamedString("description") });
                }
            }
        }

        private async void Results_ItemClick(object sender, ItemClickEventArgs e)
        { var item = e.ClickedItem as VideoItem; if (item != null && !string.IsNullOrEmpty(item.Id)) await Launcher.LaunchUriAsync(new Uri("https://www.youtube.com/watch?v=" + item.Id)); }

        public class VideoItem { public string Id { get; set; } public string Title { get; set; } public string Channel { get; set; } public string Description { get; set; } }
    }
}
