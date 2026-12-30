using System;

namespace FufuLauncher.Services.Yae;

public sealed class YaeData
{
	public static YaeData SessionEnd { get; } = new YaeData(YaeCommandKind.SessionEnd, Array.Empty<byte>());

	public YaeCommandKind Kind { get; }

	public byte[] Payload { get; }

	public YaeData(YaeCommandKind kind, byte[] payload)
	{
		Kind = kind;
		Payload = payload;
	}
}
