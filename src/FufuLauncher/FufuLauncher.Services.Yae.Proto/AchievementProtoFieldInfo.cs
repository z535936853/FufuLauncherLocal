using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Services.Yae.Proto;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class AchievementProtoFieldInfo : IMessage<AchievementProtoFieldInfo>, IMessage, IEquatable<AchievementProtoFieldInfo>, IDeepCloneable<AchievementProtoFieldInfo>, IBufferMessage
{
	private static readonly MessageParser<AchievementProtoFieldInfo> _parser = new MessageParser<AchievementProtoFieldInfo>(() => new AchievementProtoFieldInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private uint id_;

	public const int StatusFieldNumber = 2;

	private uint status_;

	public const int TotalProgressFieldNumber = 3;

	private uint totalProgress_;

	public const int CurrentProgressFieldNumber = 4;

	private uint currentProgress_;

	public const int FinishTimestampFieldNumber = 5;

	private uint finishTimestamp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AchievementProtoFieldInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementInfoReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TotalProgress
	{
		get
		{
			return totalProgress_;
		}
		set
		{
			totalProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CurrentProgress
	{
		get
		{
			return currentProgress_;
		}
		set
		{
			currentProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FinishTimestamp
	{
		get
		{
			return finishTimestamp_;
		}
		set
		{
			finishTimestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProtoFieldInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProtoFieldInfo(AchievementProtoFieldInfo other)
		: this()
	{
		id_ = other.id_;
		status_ = other.status_;
		totalProgress_ = other.totalProgress_;
		currentProgress_ = other.currentProgress_;
		finishTimestamp_ = other.finishTimestamp_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProtoFieldInfo Clone()
	{
		return new AchievementProtoFieldInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementProtoFieldInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementProtoFieldInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (TotalProgress != other.TotalProgress)
		{
			return false;
		}
		if (CurrentProgress != other.CurrentProgress)
		{
			return false;
		}
		if (FinishTimestamp != other.FinishTimestamp)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (TotalProgress != 0)
		{
			num ^= TotalProgress.GetHashCode();
		}
		if (CurrentProgress != 0)
		{
			num ^= CurrentProgress.GetHashCode();
		}
		if (FinishTimestamp != 0)
		{
			num ^= FinishTimestamp.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Id);
		}
		if (Status != 0)
		{
			output.WriteRawTag(16);
			output.WriteUInt32(Status);
		}
		if (TotalProgress != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(TotalProgress);
		}
		if (CurrentProgress != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(CurrentProgress);
		}
		if (FinishTimestamp != 0)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(FinishTimestamp);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Id);
		}
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Status);
		}
		if (TotalProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TotalProgress);
		}
		if (CurrentProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CurrentProgress);
		}
		if (FinishTimestamp != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FinishTimestamp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementProtoFieldInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Status != 0)
			{
				Status = other.Status;
			}
			if (other.TotalProgress != 0)
			{
				TotalProgress = other.TotalProgress;
			}
			if (other.CurrentProgress != 0)
			{
				CurrentProgress = other.CurrentProgress;
			}
			if (other.FinishTimestamp != 0)
			{
				FinishTimestamp = other.FinishTimestamp;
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
			case 8u:
				Id = input.ReadUInt32();
				break;
			case 16u:
				Status = input.ReadUInt32();
				break;
			case 24u:
				TotalProgress = input.ReadUInt32();
				break;
			case 32u:
				CurrentProgress = input.ReadUInt32();
				break;
			case 40u:
				FinishTimestamp = input.ReadUInt32();
				break;
			}
		}
	}
}
