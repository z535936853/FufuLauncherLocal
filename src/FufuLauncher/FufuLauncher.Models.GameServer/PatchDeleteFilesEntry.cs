using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchDeleteFilesEntry
{
	[ProtoMember(1)]
	public string Key { get; set; } = string.Empty;

	[ProtoMember(2)]
	public PatchDeleteFiles? DeleteFiles { get; set; }
}
