using System.Text.Json.Serialization;

namespace FufuLauncher.Models;

public sealed class CloudDeleteAllResultData
{
	[JsonPropertyName("deleted_files")]
	public int DeletedFiles { get; set; }

	[JsonPropertyName("freed_bytes")]
	public long FreedBytes { get; set; }
}
