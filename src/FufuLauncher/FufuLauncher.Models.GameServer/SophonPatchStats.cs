using System.Text.Json.Serialization;

namespace FufuLauncher.Models.GameServer;

public sealed class SophonPatchStats
{
	[JsonPropertyName("compressed_size")]
	public long CompressedSize { get; set; }

	[JsonPropertyName("uncompressed_size")]
	public long UncompressedSize { get; set; }

	[JsonPropertyName("file_count")]
	public uint FileCount { get; set; }

	[JsonPropertyName("chunk_count")]
	public uint ChunkCount { get; set; }
}
