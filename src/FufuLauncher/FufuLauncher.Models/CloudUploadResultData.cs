using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudUploadResultData
{
	[JsonPropertyName("type")]
	public string Type { get; set; } = string.Empty;

	[JsonPropertyName("slot")]
	public string Slot { get; set; } = string.Empty;

	[JsonPropertyName("overwritten")]
	public bool Overwritten { get; set; }

	[JsonPropertyName("compressed_size")]
	public long CompressedSize { get; set; }

	[JsonPropertyName("raw_size")]
	public long RawSize { get; set; }

	[JsonPropertyName("sha256")]
	public string Sha256 { get; set; } = string.Empty;

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(FlexibleTimestampConverter))]
	public string UpdatedAt { get; set; } = string.Empty;
}
