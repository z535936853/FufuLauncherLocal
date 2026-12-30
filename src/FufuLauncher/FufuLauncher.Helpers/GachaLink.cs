using System;

namespace FufuLauncher.Helpers;

public sealed class GachaLink
{
	public required string ApiUrl { get; init; }

	public string? Region { get; init; }

	public DateTimeOffset? CreatedAt { get; init; }
}
