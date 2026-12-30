using FufuLauncher.Helpers;

public class BackgroundItem
{
	public string Url { get; set; }

	public string PreviewUrl { get; set; }

	public bool IsVideo { get; set; }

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
