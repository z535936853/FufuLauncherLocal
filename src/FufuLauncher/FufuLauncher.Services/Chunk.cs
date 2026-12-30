using ProtoBuf;

namespace FufuLauncher.Services;

[ProtoContract]
public class Chunk
{
	[ProtoMember(1)]
	public string Id { get; set; } = string.Empty;

	[ProtoMember(2)]
	public string Checksum { get; set; } = string.Empty;

	[ProtoMember(3)]
	public long Offset { get; set; }

	[ProtoMember(4)]
	public int CompressedSize { get; set; }

	[ProtoMember(5)]
	public int UncompressedSize { get; set; }
}
