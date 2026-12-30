using System.Collections.Generic;
using ProtoBuf;

namespace FufuLauncher.Models.GameServer;

[ProtoContract]
public sealed class PatchDeleteFiles
{
	[ProtoMember(1)]
	public List<PatchFileInfo> Infos { get; set; } = new List<PatchFileInfo>();
}
