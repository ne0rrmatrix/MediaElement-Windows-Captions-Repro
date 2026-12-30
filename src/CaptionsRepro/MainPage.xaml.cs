using CommunityToolkit.Maui.Views;

namespace CaptionsRepro;

public partial class MainPage : ContentPage
{
	const string clip = "captions.mkv";

	public MainPage()
	{
		InitializeComponent();
	}

	void OpenHls(object? sender, EventArgs e) =>
		Open("HLS from a URL", MediaSource.FromUri("https://devstreaming-cdn.apple.com/videos/streaming/examples/bipbop_16x9/bipbop_16x9_variant.m3u8"));

	void OpenResource(object? sender, EventArgs e) =>
		Open("MKV from a resource", MediaSource.FromResource(clip));

	async void OpenStream(object? sender, EventArgs e)
	{
		// The player needs a stream that can seek
		var stream = new MemoryStream();
		await using (var package = await FileSystem.OpenAppPackageFileAsync(clip))
		{
			await package.CopyToAsync(stream);
		}

		stream.Position = 0;
		Open("Same MKV from a stream", MediaSource.FromStream(stream));
	}

	void Open(string name, MediaSource? source)
	{
		OpenedLabel.Text = $"Opened: {name}";
		Player.Source = source;
	}
}
