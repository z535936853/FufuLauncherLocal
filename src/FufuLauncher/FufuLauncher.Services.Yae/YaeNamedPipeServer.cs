using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Runtime.InteropServices;
using System.Text;

namespace FufuLauncher.Services.Yae;

internal sealed class YaeNamedPipeServer
{
	public const string PipeName = "YaeAchievementPipe";

	private readonly NamedPipeServerStream _serverStream;

	private readonly YaeNativeConfiguration _config;

	private YaeGameProcess? _game;

	public YaeNamedPipeServer(YaeNativeConfiguration config)
	{
		_config = config;
		_serverStream = new NamedPipeServerStream("YaeAchievementPipe");
	}

	public void AttachGame(YaeGameProcess game)
	{
		_game = game;
	}

	public List<YaeData> Collect()
	{
		_serverStream.WaitForConnection();
		List<YaeData> list = new List<YaeData>();
		using BinaryReader binaryReader = new BinaryReader(_serverStream, Encoding.UTF8, leaveOpen: true);
		using BinaryWriter binaryWriter = new BinaryWriter(_serverStream, Encoding.UTF8, leaveOpen: true);
		while (_game != null && _game.IsRunning && _serverStream.IsConnected)
		{
			int num;
			try
			{
				num = binaryReader.ReadByte();
			}
			catch (IOException)
			{
				break;
			}
			if (num < 0)
			{
				break;
			}
			switch ((YaeCommandKind)(byte)num)
			{
			case YaeCommandKind.RequestCmdId:
				binaryWriter.Write(_config.AchievementCmdId);
				binaryWriter.Write(_config.StoreCmdId);
				break;
			case YaeCommandKind.RequestRva:
				binaryWriter.Write(_config.DoCmd);
				binaryWriter.Write(_config.UpdateNormalProperty);
				binaryWriter.Write(_config.NewString);
				binaryWriter.Write(_config.FindGameObject);
				binaryWriter.Write(_config.EventSystemUpdate);
				binaryWriter.Write(_config.SimulatePointerClick);
				binaryWriter.Write(_config.ToInt32);
				binaryWriter.Write(_config.TcpStatePtr);
				binaryWriter.Write(_config.SharedInfoPtr);
				binaryWriter.Write(_config.Decompress);
				break;
			case YaeCommandKind.RequestResumeThread:
				_game.ResumeMainThread();
				break;
			case YaeCommandKind.ResponseAchievement:
			case YaeCommandKind.ResponsePlayerStore:
			{
				byte[] array2 = new byte[binaryReader.ReadInt32()];
				binaryReader.BaseStream.ReadExactly(array2);
				list.Add(new YaeData((YaeCommandKind)num, array2));
				break;
			}
			case YaeCommandKind.ResponsePlayerProp:
			{
				byte[] array = new byte[Marshal.SizeOf<YaePropertyTypeValue>()];
				binaryReader.BaseStream.ReadExactly(array);
				list.Add(new YaeData(YaeCommandKind.ResponsePlayerProp, array));
				break;
			}
			case YaeCommandKind.SessionEnd:
				binaryWriter.Write(value: true);
				binaryWriter.Flush();
				_game.Kill();
				list.Add(YaeData.SessionEnd);
				return list;
			}
		}
		return list;
	}
}
