using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchFileInfo
{
	[ProtoMember(1)]
	public string Name { get; set; } = string.Empty;

	[ProtoMember(2)]
	public long Size { get; set; }

	[ProtoMember(3)]
	public string Hash { get; set; } = string.Empty;
}
