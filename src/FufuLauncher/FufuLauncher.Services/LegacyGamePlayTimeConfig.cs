using System.Collections.Generic;

namespace FufuLauncher.Services;

internal sealed class LegacyGamePlayTimeConfig
{
	public Dictionary<string, long>? GamePlayTimeData { get; set; }

	public string? LastPlayDate { get; set; }
}
