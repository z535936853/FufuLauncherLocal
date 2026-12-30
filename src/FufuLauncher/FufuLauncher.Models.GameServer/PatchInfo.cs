using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchInfo
{
	[ProtoMember(1)]
	public string Id { get; set; } = string.Empty;

	[ProtoMember(2)]
	public string Tag { get; set; } = string.Empty;

	[ProtoMember(3)]
	public string BuildId { get; set; } = string.Empty;

	[ProtoMember(4)]
	public long PatchFileSize { get; set; }

	[ProtoMember(5)]
	public string PatchesFileHash { get; set; } = string.Empty;

	[ProtoMember(6)]
	public long PatchStartOffset { get; set; }

	[ProtoMember(7)]
	public long PatchLength { get; set; }

	[ProtoMember(8)]
	public string? OriginalFileName { get; set; }

	[ProtoMember(9)]
	public long OriginalFileSize { get; set; }

	[ProtoMember(10)]
	public string OriginalFileHash { get; set; } = string.Empty;
}
