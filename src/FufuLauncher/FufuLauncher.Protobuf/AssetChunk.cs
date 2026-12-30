using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AssetChunk : IMessage<AssetChunk>, IMessage, IEquatable<AssetChunk>, IDeepCloneable<AssetChunk>, IBufferMessage
{
	private static readonly MessageParser<AssetChunk> _parser = new MessageParser<AssetChunk>(() => new AssetChunk());

	private UnknownFieldSet _unknownFields;

	public const int ChunkNameFieldNumber = 1;

	private string chunkName_ = "";

	public const int ChunkDecompressedHashMd5FieldNumber = 2;

	private string chunkDecompressedHashMd5_ = "";

	public const int ChunkOnFileOffsetFieldNumber = 3;

	private long chunkOnFileOffset_;

	public const int ChunkSizeFieldNumber = 4;

	private long chunkSize_;

	public const int ChunkSizeDecompressedFieldNumber = 5;

	private long chunkSizeDecompressed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AssetChunk> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SophonManifestProtoReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ChunkName
	{
		get
		{
			return chunkName_;
		}
		set
		{
			chunkName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ChunkDecompressedHashMd5
	{
		get
		{
			return chunkDecompressedHashMd5_;
		}
		set
		{
			chunkDecompressedHashMd5_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChunkOnFileOffset
	{
		get
		{
			return chunkOnFileOffset_;
		}
		set
		{
			chunkOnFileOffset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChunkSize
	{
		get
		{
			return chunkSize_;
		}
		set
		{
			chunkSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChunkSizeDecompressed
	{
		get
		{
			return chunkSizeDecompressed_;
		}
		set
		{
			chunkSizeDecompressed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AssetChunk()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AssetChunk(AssetChunk other)
		: this()
	{
		chunkName_ = other.chunkName_;
		chunkDecompressedHashMd5_ = other.chunkDecompressedHashMd5_;
		chunkOnFileOffset_ = other.chunkOnFileOffset_;
		chunkSize_ = other.chunkSize_;
		chunkSizeDecompressed_ = other.chunkSizeDecompressed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AssetChunk Clone()
	{
		return new AssetChunk(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AssetChunk);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AssetChunk other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChunkName != other.ChunkName)
		{
			return false;
		}
		if (ChunkDecompressedHashMd5 != other.ChunkDecompressedHashMd5)
		{
			return false;
		}
		if (ChunkOnFileOffset != other.ChunkOnFileOffset)
		{
			return false;
		}
		if (ChunkSize != other.ChunkSize)
		{
			return false;
		}
		if (ChunkSizeDecompressed != other.ChunkSizeDecompressed)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (ChunkName.Length != 0)
		{
			num ^= ChunkName.GetHashCode();
		}
		if (ChunkDecompressedHashMd5.Length != 0)
		{
			num ^= ChunkDecompressedHashMd5.GetHashCode();
		}
		if (ChunkOnFileOffset != 0L)
		{
			num ^= ChunkOnFileOffset.GetHashCode();
		}
		if (ChunkSize != 0L)
		{
			num ^= ChunkSize.GetHashCode();
		}
		if (ChunkSizeDecompressed != 0L)
		{
			num ^= ChunkSizeDecompressed.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (ChunkName.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(ChunkName);
		}
		if (ChunkDecompressedHashMd5.Length != 0)
		{
			output.WriteRawTag(18);
			output.WriteString(ChunkDecompressedHashMd5);
		}
		if (ChunkOnFileOffset != 0L)
		{
			output.WriteRawTag(24);
			output.WriteInt64(ChunkOnFileOffset);
		}
		if (ChunkSize != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(ChunkSize);
		}
		if (ChunkSizeDecompressed != 0L)
		{
			output.WriteRawTag(40);
			output.WriteInt64(ChunkSizeDecompressed);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (ChunkName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChunkName);
		}
		if (ChunkDecompressedHashMd5.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ChunkDecompressedHashMd5);
		}
		if (ChunkOnFileOffset != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChunkOnFileOffset);
		}
		if (ChunkSize != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChunkSize);
		}
		if (ChunkSizeDecompressed != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChunkSizeDecompressed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AssetChunk other)
	{
		if (other != null)
		{
			if (other.ChunkName.Length != 0)
			{
				ChunkName = other.ChunkName;
			}
			if (other.ChunkDecompressedHashMd5.Length != 0)
			{
				ChunkDecompressedHashMd5 = other.ChunkDecompressedHashMd5;
			}
			if (other.ChunkOnFileOffset != 0L)
			{
				ChunkOnFileOffset = other.ChunkOnFileOffset;
			}
			if (other.ChunkSize != 0L)
			{
				ChunkSize = other.ChunkSize;
			}
			if (other.ChunkSizeDecompressed != 0L)
			{
				ChunkSizeDecompressed = other.ChunkSizeDecompressed;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				ChunkName = input.ReadString();
				break;
			case 18u:
				ChunkDecompressedHashMd5 = input.ReadString();
				break;
			case 24u:
				ChunkOnFileOffset = input.ReadInt64();
				break;
			case 32u:
				ChunkSize = input.ReadInt64();
				break;
			case 40u:
				ChunkSizeDecompressed = input.ReadInt64();
				break;
			}
		}
	}
}
