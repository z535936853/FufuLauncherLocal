using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Services.Yae.Proto;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AchievementInfo : IMessage<AchievementInfo>, IMessage, IEquatable<AchievementInfo>, IDeepCloneable<AchievementInfo>, IBufferMessage
{
	private static readonly MessageParser<AchievementInfo> _parser = new MessageParser<AchievementInfo>(() => new AchievementInfo());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private string version_ = "";

	public const int GroupFieldNumber = 2;

	private static readonly MapField<uint, string>.Codec _map_group_codec = new MapField<uint, string>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForString(18u, ""), 18u);

	private readonly MapField<uint, string> group_ = new MapField<uint, string>();

	public const int ItemsFieldNumber = 3;

	private static readonly MapField<uint, AchievementItem>.Codec _map_items_codec = new MapField<uint, AchievementItem>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, AchievementItem.Parser), 26u);

	private readonly MapField<uint, AchievementItem> items_ = new MapField<uint, AchievementItem>();

	public const int PbInfoFieldNumber = 4;

	private AchievementProtoFieldInfo pbInfo_;

	public const int NativeConfigFieldNumber = 5;

	private NativeLibConfig nativeConfig_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AchievementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementInfoReflection.Descriptor.MessageTypes[4];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, string> Group => group_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, AchievementItem> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProtoFieldInfo PbInfo
	{
		get
		{
			return pbInfo_;
		}
		set
		{
			pbInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NativeLibConfig NativeConfig
	{
		get
		{
			return nativeConfig_;
		}
		set
		{
			nativeConfig_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementInfo(AchievementInfo other)
		: this()
	{
		version_ = other.version_;
		group_ = other.group_.Clone();
		items_ = other.items_.Clone();
		pbInfo_ = ((other.pbInfo_ != null) ? other.pbInfo_.Clone() : null);
		nativeConfig_ = ((other.nativeConfig_ != null) ? other.nativeConfig_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementInfo Clone()
	{
		return new AchievementInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (!Group.Equals(other.Group))
		{
			return false;
		}
		if (!Items.Equals(other.Items))
		{
			return false;
		}
		if (!object.Equals(PbInfo, other.PbInfo))
		{
			return false;
		}
		if (!object.Equals(NativeConfig, other.NativeConfig))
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
		if (Version.Length != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= Group.GetHashCode();
		num ^= Items.GetHashCode();
		if (pbInfo_ != null)
		{
			num ^= PbInfo.GetHashCode();
		}
		if (nativeConfig_ != null)
		{
			num ^= NativeConfig.GetHashCode();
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
		if (Version.Length != 0)
		{
			output.WriteRawTag(10);
			output.WriteString(Version);
		}
		group_.WriteTo(ref output, _map_group_codec);
		items_.WriteTo(ref output, _map_items_codec);
		if (pbInfo_ != null)
		{
			output.WriteRawTag(34);
			output.WriteMessage(PbInfo);
		}
		if (nativeConfig_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(NativeConfig);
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
		if (Version.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Version);
		}
		num += group_.CalculateSize(_map_group_codec);
		num += items_.CalculateSize(_map_items_codec);
		if (pbInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PbInfo);
		}
		if (nativeConfig_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NativeConfig);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Version.Length != 0)
		{
			Version = other.Version;
		}
		group_.MergeFrom(other.group_);
		items_.MergeFrom(other.items_);
		if (other.pbInfo_ != null)
		{
			if (pbInfo_ == null)
			{
				PbInfo = new AchievementProtoFieldInfo();
			}
			PbInfo.MergeFrom(other.PbInfo);
		}
		if (other.nativeConfig_ != null)
		{
			if (nativeConfig_ == null)
			{
				NativeConfig = new NativeLibConfig();
			}
			NativeConfig.MergeFrom(other.NativeConfig);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				Version = input.ReadString();
				break;
			case 18u:
				group_.AddEntriesFrom(ref input, _map_group_codec);
				break;
			case 26u:
				items_.AddEntriesFrom(ref input, _map_items_codec);
				break;
			case 34u:
				if (pbInfo_ == null)
				{
					PbInfo = new AchievementProtoFieldInfo();
				}
				input.ReadMessage(PbInfo);
				break;
			case 42u:
				if (nativeConfig_ == null)
				{
					NativeConfig = new NativeLibConfig();
				}
				input.ReadMessage(NativeConfig);
				break;
			}
		}
	}
}
