using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CycleChallengeCloudDocument
{
	[JsonPropertyName("info")]
	public CycleChallengeCloudInfo Info { get; set; } = new CycleChallengeCloudInfo();

	[JsonPropertyName("records")]
	public List<CycleChallengeCloudRecord> Records { get; set; } = new List<CycleChallengeCloudRecord>();
}
