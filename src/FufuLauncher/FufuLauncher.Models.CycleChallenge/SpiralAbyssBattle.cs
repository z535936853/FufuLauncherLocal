using System;
using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record SpiralAbyssBattle(int Index, DateTime? SettleTime, DateTimeOffset? Timestamp, IReadOnlyList<SpiralAbyssAvatar> Avatars, CycleChallengeTimeContext TimeContext)
{
	public bool IsUpperHalf => Index == 1;

	public bool IsLowerHalf => Index == 2;

	public string TimeText
	{
		get
		{
			DateTime? settleTime = SettleTime;
			if (settleTime.HasValue)
			{
				DateTime valueOrDefault = settleTime.GetValueOrDefault();
				return CycleChallengeTime.FormatWallClock(valueOrDefault, "MM-dd HH:mm", TimeContext);
			}
			DateTimeOffset? timestamp = Timestamp;
			if (timestamp.HasValue)
			{
				DateTimeOffset valueOrDefault2 = timestamp.GetValueOrDefault();
				return CycleChallengeTime.Format(valueOrDefault2, "MM-dd HH:mm", TimeContext);
			}
			return "--";
		}
	}

	public bool HasAvatars => Avatars.Count > 0;
}
