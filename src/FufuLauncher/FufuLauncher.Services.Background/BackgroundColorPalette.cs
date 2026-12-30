using Windows.UI;

namespace FufuLauncher.Services.Background;

internal sealed class BackgroundColorPalette
{
	public Color ThemeColor { get; init; }

	public Color SourceColor { get; init; }

	public double Coverage { get; init; }

	public double Flatness { get; init; }

	public double Saturation { get; init; }

	public bool IsFillColor { get; init; }
}
