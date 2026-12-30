using System;
using System.Collections.Generic;
using System.Globalization;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record SpiralAbyssDisplay(string Uid, string ScheduleId, DateTimeOffset? StartTime, DateTimeOffset? EndTime, int TotalStar, int MaxTotalStar, int MaxFloor, string MaxFloorText, int TotalBattleTimes, int TotalWinTimes, long StrongestHitValue, bool IsUnlocked, bool IsJustSkippedFloor, string? SkippedFloor, IReadOnlyList<SpiralAbyssFloor> Floors, SpiralAbyssRankSection RevealRank, SpiralAbyssRankSection DefeatRank, SpiralAbyssRankSection DamageRank, SpiralAbyssRankSection TakeDamageRank, SpiralAbyssRankSection NormalSkillRank, SpiralAbyssRankSection EnergySkillRank, CycleChallengeTimeContext TimeContext)
{
	public string StarText => TotalStar.ToString(CultureInfo.InvariantCulture) + "/" + MaxTotalStar.ToString(CultureInfo.InvariantCulture);

	public string MaxFloorDisplay
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(MaxFloorText))
			{
				return MaxFloorText;
			}
			return "--";
		}
	}

	public string BattleTimesText => TotalBattleTimes.ToString(CultureInfo.InvariantCulture);

	public string WinTimesText => TotalWinTimes.ToString(CultureInfo.InvariantCulture);

	public string StrongestHitText
	{
		get
		{
			if (StrongestHitValue <= 0)
			{
				return "--";
			}
			return StrongestHitValue.ToString("N0", CultureInfo.InvariantCulture);
		}
	}

	public bool HasStrongestHit => StrongestHitValue > 0;

	public string PeriodText
	{
		get
		{
			DateTimeOffset? startTime = StartTime;
			if (startTime.HasValue)
			{
				DateTimeOffset valueOrDefault = startTime.GetValueOrDefault();
				startTime = EndTime;
				if (startTime.HasValue)
				{
					DateTimeOffset valueOrDefault2 = startTime.GetValueOrDefault();
					return CycleChallengeTime.Format(valueOrDefault, "yyyy-MM-dd", TimeContext) + " ~ " + CycleChallengeTime.Format(valueOrDefault2, "yyyy-MM-dd", TimeContext);
				}
			}
			return string.Empty;
		}
	}

	public bool HasFloors => Floors.Count > 0;

	public bool ShowSkippedFloorHint
	{
		get
		{
			if (!IsJustSkippedFloor)
			{
				return !string.IsNullOrWhiteSpace(SkippedFloor);
			}
			return true;
		}
	}

	public string SkippedFloorText
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(SkippedFloor))
			{
				return SkippedFloor;
			}
			return "--";
		}
	}

	public bool HasAnyRank
	{
		get
		{
			if (!RevealRank.HasRows && !DefeatRank.HasRows && !DamageRank.HasRows && !TakeDamageRank.HasRows && !NormalSkillRank.HasRows)
			{
				return EnergySkillRank.HasRows;
			}
			return true;
		}
	}

	public static SpiralAbyssDisplay Empty(string? uid = null, string? scheduleId = null, CycleChallengeTimeContext? timeContext = null)
	{
		return new SpiralAbyssDisplay(uid ?? string.Empty, scheduleId ?? string.Empty, null, null, 0, 36, 0, string.Empty, 0, 0, 0L, IsUnlocked: true, IsJustSkippedFloor: false, null, Array.Empty<SpiralAbyssFloor>(), new SpiralAbyssRankSection(SpiralAbyssRankKind.Reveal, Array.Empty<SpiralAbyssRankRow>()), new SpiralAbyssRankSection(SpiralAbyssRankKind.Defeat, Array.Empty<SpiralAbyssRankRow>()), new SpiralAbyssRankSection(SpiralAbyssRankKind.Damage, Array.Empty<SpiralAbyssRankRow>()), new SpiralAbyssRankSection(SpiralAbyssRankKind.TakeDamage, Array.Empty<SpiralAbyssRankRow>()), new SpiralAbyssRankSection(SpiralAbyssRankKind.NormalSkill, Array.Empty<SpiralAbyssRankRow>()), new SpiralAbyssRankSection(SpiralAbyssRankKind.EnergySkill, Array.Empty<SpiralAbyssRankRow>()), timeContext ?? CycleChallengeTimeContext.Default);
	}
}
