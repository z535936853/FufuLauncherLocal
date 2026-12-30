namespace FufuLauncher.Models;

public sealed class HutaoDeviceListItem
{
	public string DeviceId { get; init; } = string.Empty;

	public string TitleText { get; init; } = string.Empty;

	public string SubtitleText { get; init; } = string.Empty;

	public string BadgeText { get; init; } = string.Empty;

	public bool IsCurrentDevice { get; init; }
}
