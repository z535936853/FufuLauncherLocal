using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Services.Yae.Proto;
using Google.Protobuf;

namespace FufuLauncher.Services.Yae;

public static class YaeAchievementParser
{
	public static List<YaeUiafItem> ParseAchievement(byte[] bytes, AchievementProtoFieldInfo pb)
	{
		List<Dictionary<uint, uint>> list = new List<Dictionary<uint, uint>>();
		int num = 0;
		using CodedInputStream codedInputStream = new CodedInputStream(bytes);
		try
		{
			uint num2;
			while ((num2 = codedInputStream.ReadTag()) != 0)
			{
				if ((num2 & 7) != 2)
				{
					continue;
				}
				Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
				using CodedInputStream codedInputStream2 = codedInputStream.ReadLengthDelimitedAsStream();
				try
				{
					while ((num2 = codedInputStream2.ReadTag()) != 0)
					{
						if ((num2 & 7) != 0)
						{
							dictionary = null;
							break;
						}
						dictionary[num2 >> 3] = codedInputStream2.ReadUInt32();
					}
					if (dictionary != null && dictionary.Count > 2)
					{
						list.Add(dictionary);
					}
				}
				catch (InvalidProtocolBufferException)
				{
					if (num++ > 0)
					{
						throw;
					}
				}
			}
		}
		catch (InvalidProtocolBufferException)
		{
		}
		return list.Select((Dictionary<uint, uint> record) => new YaeUiafItem
		{
			Id = (int)record.GetValueOrDefault(pb.Id),
			Current = (int)record.GetValueOrDefault(pb.CurrentProgress),
			Status = (int)record.GetValueOrDefault(pb.Status),
			Timestamp = record.GetValueOrDefault(pb.FinishTimestamp)
		}).ToList();
	}
}
