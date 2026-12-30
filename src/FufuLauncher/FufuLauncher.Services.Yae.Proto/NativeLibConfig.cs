using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Services.Yae.Proto;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class NativeLibConfig : IMessage<NativeLibConfig>, IMessage, IEquatable<NativeLibConfig>, IDeepCloneable<NativeLibConfig>, IBufferMessage
{
	private static readonly MessageParser<NativeLibConfig> _parser = new MessageParser<NativeLibConfig>(() => new NativeLibConfig());

	private UnknownFieldSet _unknownFields;

	public const int StoreCmdIdFieldNumber = 1;

	private uint storeCmdId_;

	public const int AchievementCmdIdFieldNumber = 2;

	private uint achievementCmdId_;

	public const int AvatarCmdIdFieldNumber = 3;

	private uint avatarCmdId_;

	public const int MethodRvaFieldNumber = 10;

	private static readonly MapField<uint, MethodRvaConfig>.Codec _map_methodRva_codec = new MapField<uint, MethodRvaConfig>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MethodRvaConfig.Parser), 82u);

	private readonly MapField<uint, MethodRvaConfig> methodRva_ = new MapField<uint, MethodRvaConfig>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NativeLibConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementInfoReflection.Descriptor.MessageTypes[3];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint StoreCmdId
	{
		get
		{
			return storeCmdId_;
		}
		set
		{
			storeCmdId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AchievementCmdId
	{
		get
		{
			return achievementCmdId_;
		}
		set
		{
			achievementCmdId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AvatarCmdId
	{
		get
		{
			return avatarCmdId_;
		}
		set
		{
			avatarCmdId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, MethodRvaConfig> MethodRva => methodRva_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NativeLibConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NativeLibConfig(NativeLibConfig other)
		: this()
	{
		storeCmdId_ = other.storeCmdId_;
		achievementCmdId_ = other.achievementCmdId_;
		avatarCmdId_ = other.avatarCmdId_;
		methodRva_ = other.methodRva_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NativeLibConfig Clone()
	{
		return new NativeLibConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NativeLibConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NativeLibConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StoreCmdId != other.StoreCmdId)
		{
			return false;
		}
		if (AchievementCmdId != other.AchievementCmdId)
		{
			return false;
		}
		if (AvatarCmdId != other.AvatarCmdId)
		{
			return false;
		}
		if (!MethodRva.Equals(other.MethodRva))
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
		if (StoreCmdId != 0)
		{
			num ^= StoreCmdId.GetHashCode();
		}
		if (AchievementCmdId != 0)
		{
			num ^= AchievementCmdId.GetHashCode();
		}
		if (AvatarCmdId != 0)
		{
			num ^= AvatarCmdId.GetHashCode();
		}
		num ^= MethodRva.GetHashCode();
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
		if (StoreCmdId != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(StoreCmdId);
		}
		if (AchievementCmdId != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(AchievementCmdId);
		}
		if (AvatarCmdId != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(AvatarCmdId);
		}
		methodRva_.WriteTo(ref output, _map_methodRva_codec);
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
		if (StoreCmdId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(StoreCmdId);
		}
		if (AchievementCmdId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AchievementCmdId);
		}
		if (AvatarCmdId != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AvatarCmdId);
		}
		num += methodRva_.CalculateSize(_map_methodRva_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NativeLibConfig other)
	{
		if (other != null)
		{
			if (other.StoreCmdId != 0)
			{
				StoreCmdId = other.StoreCmdId;
			}
			if (other.AchievementCmdId != 0)
			{
				AchievementCmdId = other.AchievementCmdId;
			}
			if (other.AvatarCmdId != 0)
			{
				AvatarCmdId = other.AvatarCmdId;
			}
			methodRva_.MergeFrom(other.methodRva_);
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
			case 8u:
				StoreCmdId = input.ReadUInt32();
				break;
			case 16u:
				AchievementCmdId = input.ReadUInt32();
				break;
			case 24u:
				AvatarCmdId = input.ReadUInt32();
				break;
			case 82u:
				methodRva_.AddEntriesFrom(ref input, _map_methodRva_codec);
				break;
			}
		}
	}
}
