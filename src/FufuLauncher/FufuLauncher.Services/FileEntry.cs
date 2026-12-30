using System.Collections.Generic;
using ProtoBuf;

namespace FufuLauncher.Services;

[ProtoContract]
public class FileEntry
{
	[ProtoMember(1)]
	public string Path { get; set; } = string.Empty;

	[ProtoMember(2)]
	public List<Chunk> Chunks { get; set; } = new List<Chunk>();

	[ProtoMember(3)]
	public bool IsFolder { get; set; }

	[ProtoMember(4)]
	public long Size { get; set; }

	[ProtoMember(5)]
	public string Checksum { get; set; } = string.Empty;
}
