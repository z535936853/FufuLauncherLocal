using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class HutaoRecordUploadRequest
{
	[JsonPropertyName("Uid")]
	public string Uid { get; set; } = string.Empty;

	[JsonPropertyName("Identity")]
	public string Identity { get; set; } = "FufuLauncher";

	[JsonPropertyName("SpiralAbyss")]
	public HutaoSpiralAbyssData SpiralAbyss { get; set; } = new HutaoSpiralAbyssData();

	[JsonPropertyName("Avatars")]
	public List<HutaoSimpleAvatar> Avatars { get; set; } = new List<HutaoSimpleAvatar>();

	[JsonPropertyName("ReservedUserName")]
	public string ReservedUserName { get; set; } = string.Empty;
}
