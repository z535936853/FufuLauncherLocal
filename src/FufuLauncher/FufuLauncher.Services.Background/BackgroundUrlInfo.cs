using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Background;

public class BackgroundUrlInfo
{
	public string Url { get; set; }

	public bool IsVideo { get; set; }

	public string ThumbnailUrl { get; set; }

	public string TypeText
	{
		get
		{
			if (!IsVideo)
			{
				return "Background_TypeImage".GetLocalized();
			}
			return "Background_TypeVideo".GetLocalized();
		}
	}
}
