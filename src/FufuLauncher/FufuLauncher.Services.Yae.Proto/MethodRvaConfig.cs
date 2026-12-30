using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Services.Yae.Proto;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MethodRvaConfig : IMessage<MethodRvaConfig>, IMessage, IEquatable<MethodRvaConfig>, IDeepCloneable<MethodRvaConfig>, IBufferMessage
{
	private static readonly MessageParser<MethodRvaConfig> _parser = new MessageParser<MethodRvaConfig>(() => new MethodRvaConfig());

	private UnknownFieldSet _unknownFields;

	public const int DoCmdFieldNumber = 1;

	private uint doCmd_;

	public const int UpdateNormalPropFieldNumber = 3;

	private uint updateNormalProp_;

	public const int NewStringFieldNumber = 4;

	private uint newString_;

	public const int FindGameObjectFieldNumber = 5;

	private uint findGameObject_;

	public const int EventSystemUpdateFieldNumber = 6;

	private uint eventSystemUpdate_;

	public const int SimulatePointerClickFieldNumber = 7;

	private uint simulatePointerClick_;

	public const int ToInt32FieldNumber = 8;

	private uint toInt32_;

	public const int TcpStatePtrFieldNumber = 9;

	private uint tcpStatePtr_;

	public const int SharedInfoPtrFieldNumber = 10;

	private uint sharedInfoPtr_;

	public const int DecompressFieldNumber = 11;

	private uint decompress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MethodRvaConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => AchievementInfoReflection.Descriptor.MessageTypes[2];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DoCmd
	{
		get
		{
			return doCmd_;
		}
		set
		{
			doCmd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint UpdateNormalProp
	{
		get
		{
			return updateNormalProp_;
		}
		set
		{
			updateNormalProp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NewString
	{
		get
		{
			return newString_;
		}
		set
		{
			newString_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FindGameObject
	{
		get
		{
			return findGameObject_;
		}
		set
		{
			findGameObject_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EventSystemUpdate
	{
		get
		{
			return eventSystemUpdate_;
		}
		set
		{
			eventSystemUpdate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SimulatePointerClick
	{
		get
		{
			return simulatePointerClick_;
		}
		set
		{
			simulatePointerClick_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ToInt32
	{
		get
		{
			return toInt32_;
		}
		set
		{
			toInt32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint TcpStatePtr
	{
		get
		{
			return tcpStatePtr_;
		}
		set
		{
			tcpStatePtr_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SharedInfoPtr
	{
		get
		{
			return sharedInfoPtr_;
		}
		set
		{
			sharedInfoPtr_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Decompress
	{
		get
		{
			return decompress_;
		}
		set
		{
			decompress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MethodRvaConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MethodRvaConfig(MethodRvaConfig other)
		: this()
	{
		doCmd_ = other.doCmd_;
		updateNormalProp_ = other.updateNormalProp_;
		newString_ = other.newString_;
		findGameObject_ = other.findGameObject_;
		eventSystemUpdate_ = other.eventSystemUpdate_;
		simulatePointerClick_ = other.simulatePointerClick_;
		toInt32_ = other.toInt32_;
		tcpStatePtr_ = other.tcpStatePtr_;
		sharedInfoPtr_ = other.sharedInfoPtr_;
		decompress_ = other.decompress_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MethodRvaConfig Clone()
	{
		return new MethodRvaConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MethodRvaConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MethodRvaConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DoCmd != other.DoCmd)
		{
			return false;
		}
		if (UpdateNormalProp != other.UpdateNormalProp)
		{
			return false;
		}
		if (NewString != other.NewString)
		{
			return false;
		}
		if (FindGameObject != other.FindGameObject)
		{
			return false;
		}
		if (EventSystemUpdate != other.EventSystemUpdate)
		{
			return false;
		}
		if (SimulatePointerClick != other.SimulatePointerClick)
		{
			return false;
		}
		if (ToInt32 != other.ToInt32)
		{
			return false;
		}
		if (TcpStatePtr != other.TcpStatePtr)
		{
			return false;
		}
		if (SharedInfoPtr != other.SharedInfoPtr)
		{
			return false;
		}
		if (Decompress != other.Decompress)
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
		if (DoCmd != 0)
		{
			num ^= DoCmd.GetHashCode();
		}
		if (UpdateNormalProp != 0)
		{
			num ^= UpdateNormalProp.GetHashCode();
		}
		if (NewString != 0)
		{
			num ^= NewString.GetHashCode();
		}
		if (FindGameObject != 0)
		{
			num ^= FindGameObject.GetHashCode();
		}
		if (EventSystemUpdate != 0)
		{
			num ^= EventSystemUpdate.GetHashCode();
		}
		if (SimulatePointerClick != 0)
		{
			num ^= SimulatePointerClick.GetHashCode();
		}
		if (ToInt32 != 0)
		{
			num ^= ToInt32.GetHashCode();
		}
		if (TcpStatePtr != 0)
		{
			num ^= TcpStatePtr.GetHashCode();
		}
		if (SharedInfoPtr != 0)
		{
			num ^= SharedInfoPtr.GetHashCode();
		}
		if (Decompress != 0)
		{
			num ^= Decompress.GetHashCode();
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
		if (DoCmd != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(DoCmd);
		}
		if (UpdateNormalProp != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(UpdateNormalProp);
		}
		if (NewString != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(NewString);
		}
		if (FindGameObject != 0)
		{
			output.WriteRawTag(40);
			output.WriteUInt32(FindGameObject);
		}
		if (EventSystemUpdate != 0)
		{
			output.WriteRawTag(48);
			output.WriteUInt32(EventSystemUpdate);
		}
		if (SimulatePointerClick != 0)
		{
			output.WriteRawTag(56);
			output.WriteUInt32(SimulatePointerClick);
		}
		if (ToInt32 != 0)
		{
			output.WriteRawTag(64);
			output.WriteUInt32(ToInt32);
		}
		if (TcpStatePtr != 0)
		{
			output.WriteRawTag(72);
			output.WriteUInt32(TcpStatePtr);
		}
		if (SharedInfoPtr != 0)
		{
			output.WriteRawTag(80);
			output.WriteUInt32(SharedInfoPtr);
		}
		if (Decompress != 0)
		{
			output.WriteRawTag(88);
			output.WriteUInt32(Decompress);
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
		if (DoCmd != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DoCmd);
		}
		if (UpdateNormalProp != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(UpdateNormalProp);
		}
		if (NewString != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NewString);
		}
		if (FindGameObject != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FindGameObject);
		}
		if (EventSystemUpdate != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EventSystemUpdate);
		}
		if (SimulatePointerClick != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SimulatePointerClick);
		}
		if (ToInt32 != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ToInt32);
		}
		if (TcpStatePtr != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(TcpStatePtr);
		}
		if (SharedInfoPtr != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(SharedInfoPtr);
		}
		if (Decompress != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Decompress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MethodRvaConfig other)
	{
		if (other != null)
		{
			if (other.DoCmd != 0)
			{
				DoCmd = other.DoCmd;
			}
			if (other.UpdateNormalProp != 0)
			{
				UpdateNormalProp = other.UpdateNormalProp;
			}
			if (other.NewString != 0)
			{
				NewString = other.NewString;
			}
			if (other.FindGameObject != 0)
			{
				FindGameObject = other.FindGameObject;
			}
			if (other.EventSystemUpdate != 0)
			{
				EventSystemUpdate = other.EventSystemUpdate;
			}
			if (other.SimulatePointerClick != 0)
			{
				SimulatePointerClick = other.SimulatePointerClick;
			}
			if (other.ToInt32 != 0)
			{
				ToInt32 = other.ToInt32;
			}
			if (other.TcpStatePtr != 0)
			{
				TcpStatePtr = other.TcpStatePtr;
			}
			if (other.SharedInfoPtr != 0)
			{
				SharedInfoPtr = other.SharedInfoPtr;
			}
			if (other.Decompress != 0)
			{
				Decompress = other.Decompress;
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
				DoCmd = input.ReadUInt32();
				break;
			case 24u:
				UpdateNormalProp = input.ReadUInt32();
				break;
			case 32u:
				NewString = input.ReadUInt32();
				break;
			case 40u:
				FindGameObject = input.ReadUInt32();
				break;
			case 48u:
				EventSystemUpdate = input.ReadUInt32();
				break;
			case 56u:
				SimulatePointerClick = input.ReadUInt32();
				break;
			case 64u:
				ToInt32 = input.ReadUInt32();
				break;
			case 72u:
				TcpStatePtr = input.ReadUInt32();
				break;
			case 80u:
				SharedInfoPtr = input.ReadUInt32();
				break;
			case 88u:
				Decompress = input.ReadUInt32();
				break;
			}
		}
	}
}
