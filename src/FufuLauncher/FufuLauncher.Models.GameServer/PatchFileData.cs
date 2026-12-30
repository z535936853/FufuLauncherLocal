using System.Collections.Generic;
using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchFileData
{
	[ProtoMember(1)]
	public string FileName { get; set; } = string.Empty;

	[ProtoMember(2)]
	public long FileSize { get; set; }

	[ProtoMember(3)]
	public string FileHash { get; set; } = string.Empty;

	[ProtoMember(4)]
	public List<PatchEntry> PatchesEntries { get; set; } = new List<PatchEntry>();
}
