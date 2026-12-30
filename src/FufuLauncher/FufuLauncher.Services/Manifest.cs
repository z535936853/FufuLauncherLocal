using System.Collections.Generic;
using ProtoBuf;

namespace FufuLauncher.Services;

[ProtoContract]
public class Manifest
{
	[ProtoMember(1)]
	public List<FileEntry> Files { get; set; } = new List<FileEntry>();
}
