using System.Collections.Generic;

namespace FufuLauncher.ViewModels;

public sealed class DcWishBanner
{
	public string? Avatar { get; init; }

	public string Version { get; init; } = string.Empty;

	public string TimeText { get; init; } = string.Empty;

	public string StatusText { get; init; } = string.Empty;

	public string StatusTag { get; init; } = "flat";

	public bool HasStatus => !string.IsNullOrEmpty(StatusText);

	public string RelativeText { get; init; } = string.Empty;

	public List<DcNamedIcon> Star5 { get; init; } = new List<DcNamedIcon>();

	public List<DcNamedIcon> Star4 { get; init; } = new List<DcNamedIcon>();

	public bool HasStar4 => Star4.Count > 0;

	public string SearchKey { get; init; } = string.Empty;
}
