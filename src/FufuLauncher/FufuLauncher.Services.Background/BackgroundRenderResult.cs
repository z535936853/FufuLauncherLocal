using Microsoft.UI.Xaml.Media;
using Windows.Media.Core;
using Windows.Storage.Streams;

namespace FufuLauncher.Services.Background;

public class BackgroundRenderResult
{
	public bool IsFallback { get; set; }

	public ImageSource ImageSource { get; set; }

	public MediaSource VideoSource { get; set; }

	public InMemoryRandomAccessStream VideoStream { get; set; }

	public bool IsVideo { get; set; }
}
