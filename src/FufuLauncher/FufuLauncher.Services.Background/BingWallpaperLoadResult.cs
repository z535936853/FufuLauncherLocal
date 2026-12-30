namespace FufuLauncher.Services.Background;

public sealed class BingWallpaperLoadResult
{
	public BingWallpaperItem Wallpaper { get; init; } = new BingWallpaperItem();

	public BackgroundRenderResult Result { get; init; } = new BackgroundRenderResult();
}
