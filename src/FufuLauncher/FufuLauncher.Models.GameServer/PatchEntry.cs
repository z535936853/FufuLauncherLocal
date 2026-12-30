using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchEntry
{
	[ProtoMember(1)]
	public string Key { get; set; } = string.Empty;

	[ProtoMember(2)]
	public PatchInfo? PatchInfo { get; set; }
}
