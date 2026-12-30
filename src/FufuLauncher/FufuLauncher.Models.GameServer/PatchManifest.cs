using System.Collections.Generic;
using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchManifest
{
	[ProtoMember(1)]
	public List<PatchFileData> FileDatas { get; set; } = new List<PatchFileData>();

	[ProtoMember(2)]
	public List<PatchDeleteFilesEntry> DeleteFilesEntries { get; set; } = new List<PatchDeleteFilesEntry>();
}
