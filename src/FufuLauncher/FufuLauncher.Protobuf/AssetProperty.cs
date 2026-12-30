using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AssetProperty : IMessage<AssetProperty>, IMessage, IEquatable<AssetProperty>, IDeepCloneable<AssetProperty>, IBufferMessage
{
	private static readonly MessageParser<AssetProperty> _parser = new MessageParser<AssetProperty>(() => new AssetProperty());

	private UnknownFieldSet _unknownFields;

	public const int AssetNameFieldNumber = 1;

	private string assetName_ = "";

	public const int AssetChunksFieldNumber = 2;

	private static readonly FieldCodec<AssetChunk> _repeated_assetChunks_codec = FieldCodec.ForMessage(18u, AssetChunk.Parser);

	private readonly RepeatedField<AssetChunk> assetChunks_ = new RepeatedField<AssetChunk>();

	public const int AssetTypeFieldNumber = 3;

	private int assetType_;

	public const int AssetSizeFieldNumber = 4;

	private long assetSize_;

	public const int AssetHashMd5FieldNumber = 5;

	private string assetHashMd5_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AssetProperty> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => SophonManifestProtoReflection.Descriptor.MessageTypes[1];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AssetName
	{
		get
		{
			return assetName_;
		}
		set
		{
			assetName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AssetChunk> AssetChunks => assetChunks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AssetType
	{
		get
		{
			return assetType_;
		}
		set
		{
			assetType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AssetSize
	{
		get
		{
			return assetSize_;
		}
		set
		{
			assetSize_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AssetHashMd5
	{
		get
		{
			return assetHashMd5_;
		}
		set
		{
			assetHashMd5_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AssetProperty()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AssetProperty(AssetProperty other)
		: this()
	{
		assetName_ = other.assetName_;
		assetChunks_ = other.assetChunks_.Clone();
		assetType_ = other.assetType_;
		assetSize_ = other.assetSize_;
		assetHashMd5_ = other.assetHashMd5_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AssetProperty Clone()
	{
		return new AssetProperty(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AssetProperty);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AssetProperty other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AssetName != other.AssetName)
		{
			return false;
		}
		if (!assetChunks_.Equals(other.assetChunks_))
		{
			return false;
		}
		if (AssetType != other.AssetType)
		{
			return false;
		}
		if (AssetSize != other.AssetSize)
		{
			return false;
		}
		if (AssetHashMd5 != other.AssetHashMd5)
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
		if (AssetName.Length != 0)
		{
			num ^= AssetName.GetHashCode();
		}
		num ^= assetChunks_.GetHashCode();
		if (AssetType != 0)
		{
			num ^= AssetType.GetHashCode();
		}
		if (AssetSize != 0L)
		{
			num ^= AssetSize.GetHashCode();
		}
		if (AssetHashMd5.Length != 0)
		{
			num ^= AssetHashMd5.GetHashCode();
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
		if (AssetName.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(AssetName);
		}
		assetChunks_.WriteTo(ref output, _repeated_assetChunks_codec);
		if (AssetType != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(AssetType);
		}
		if (AssetSize != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(AssetSize);
		}
		if (AssetHashMd5.Length != 0)
		{
			output.WriteRawTag(42);
			output.WriteString(AssetHashMd5);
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
		if (AssetName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssetName);
		}
		num += assetChunks_.CalculateSize(_repeated_assetChunks_codec);
		if (AssetType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AssetType);
		}
		if (AssetSize != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AssetSize);
		}
		if (AssetHashMd5.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AssetHashMd5);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AssetProperty other)
	{
		if (other != null)
		{
			if (other.AssetName.Length != 0)
			{
				AssetName = other.AssetName;
			}
			assetChunks_.Add(other.assetChunks_);
			if (other.AssetType != 0)
			{
				AssetType = other.AssetType;
			}
			if (other.AssetSize != 0L)
			{
				AssetSize = other.AssetSize;
			}
			if (other.AssetHashMd5.Length != 0)
			{
				AssetHashMd5 = other.AssetHashMd5;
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
				AssetName = input.ReadString();
				break;
			case 18u:
				assetChunks_.AddEntriesFrom(ref input, _repeated_assetChunks_codec);
				break;
			case 24u:
				AssetType = input.ReadInt32();
				break;
			case 32u:
				AssetSize = input.ReadInt64();
				break;
			case 42u:
				AssetHashMd5 = input.ReadString();
				break;
			}
		}
	}
}
