using System;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Protobuf;

public static class SophonManifestProtoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static SophonManifestProtoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChlTb3Bob25NYW5pZmVzdFByb3RvLnByb3RvEi5TbmFwLkh1dGFvLldlYi5I" + "b3lvbGFiLlRha3VtaS5Eb3dubG9hZGVyLlByb3RvImQKE1NvcGhvbk1hbmlm" + "ZXN0UHJvdG8STQoGQXNzZXRzGAEgAygLMj0uU25hcC5IdXRhby5XZWIuSG95" + "b2xhYi5UYWt1bWkuRG93bmxvYWRlci5Qcm90by5Bc3NldFByb3BlcnR5Iq8B" + "Cg1Bc3NldFByb3BlcnR5EhEKCUFzc2V0TmFtZRgBIAEoCRJPCgtBc3NldENo" + "dW5rcxgCIAMoCzI6LlNuYXAuSHV0YW8uV2ViLkhveW9sYWIuVGFrdW1pLkRv" + "d25sb2FkZXIuUHJvdG8uQXNzZXRDaHVuaxIRCglBc3NldFR5cGUYAyABKAUS" + "EQoJQXNzZXRTaXplGAQgASgDEhQKDEFzc2V0SGFzaE1kNRgFIAEoCSKOAQoK" + "QXNzZXRDaHVuaxIRCglDaHVua05hbWUYASABKAkSIAoYQ2h1bmtEZWNvbXBy" + "ZXNzZWRIYXNoTWQ1GAIgASgJEhkKEUNodW5rT25GaWxlT2Zmc2V0GAMgASgD" + "EhEKCUNodW5rU2l6ZRgEIAEoAxIdChVDaHVua1NpemVEZWNvbXByZXNzZWQY" + "BSABKANiBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[3]
		{
			new GeneratedClrTypeInfo(typeof(SophonManifestProto), SophonManifestProto.Parser, new string[1] { "Assets" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AssetProperty), AssetProperty.Parser, new string[5] { "AssetName", "AssetChunks", "AssetType", "AssetSize", "AssetHashMd5" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AssetChunk), AssetChunk.Parser, new string[5] { "ChunkName", "ChunkDecompressedHashMd5", "ChunkOnFileOffset", "ChunkSize", "ChunkSizeDecompressed" }, null, null, null, null)
		}));
	}
}
