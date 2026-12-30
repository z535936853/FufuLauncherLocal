namespace FufuLauncher.Models.GameAnnouncement;

public sealed class AnnouncementRegionOption
{
	public AnnouncementRegion Value { get; }

	public string DisplayName => Value.GetDisplayName();

	public AnnouncementRegionOption(AnnouncementRegion value)
	{
		Value = value;
	}
}
