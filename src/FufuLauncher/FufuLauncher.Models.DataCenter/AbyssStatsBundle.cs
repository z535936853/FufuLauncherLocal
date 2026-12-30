using System;
using System.Collections.Generic;
using System.Text.Json;

namespace FufuLauncher.Models.DataCenter;

public sealed class AbyssStatsBundle
{
	public AbyssStatsResponse Response { get; }

	public List<AbyssTierGroup> Tiers { get; }

	public List<AbyssRankEntry> Ranks { get; }

	public List<AbyssTeamEntry> Teams { get; }

	public Dictionary<string, AbyssCharacterEntry> ByAvatar { get; }

	public Dictionary<string, AbyssCharacterEntry> ByName { get; }

	public AbyssStatsBundle(AbyssStatsResponse response)
	{
		Response = response;
		Tiers = new List<AbyssTierGroup>();
		Ranks = new List<AbyssRankEntry>();
		Teams = new List<AbyssTeamEntry>();
		ByAvatar = new Dictionary<string, AbyssCharacterEntry>(StringComparer.OrdinalIgnoreCase);
		ByName = new Dictionary<string, AbyssCharacterEntry>(StringComparer.Ordinal);
		foreach (AbyssCharacterEntry item in response.HasList ?? new List<AbyssCharacterEntry>())
		{
			if (!string.IsNullOrEmpty(item.Avatar))
			{
				ByAvatar[item.Avatar] = item;
			}
			if (!string.IsNullOrEmpty(item.Name))
			{
				ByName[item.Name] = item;
			}
		}
		Split(response.ResultRaw);
	}

	private void Split(JsonElement? raw)
	{
		if (!raw.HasValue)
		{
			return;
		}
		JsonElement valueOrDefault = raw.GetValueOrDefault();
		if (valueOrDefault.ValueKind != JsonValueKind.Array)
		{
			return;
		}
		foreach (JsonElement item in valueOrDefault.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Array)
			{
				continue;
			}
			JsonElement jsonElement = default(JsonElement);
			bool flag = false;
			using (JsonElement.ArrayEnumerator arrayEnumerator2 = item.EnumerateArray().GetEnumerator())
			{
				if (arrayEnumerator2.MoveNext())
				{
					jsonElement = arrayEnumerator2.Current;
					flag = true;
				}
			}
			if (!flag || jsonElement.ValueKind != JsonValueKind.Object)
			{
				continue;
			}
			JsonElement value2;
			if (jsonElement.TryGetProperty("rank_name", out var value))
			{
				if (Tiers.Count <= 0)
				{
					List<AbyssTierGroup> list = item.Deserialize<List<AbyssTierGroup>>(DataCenterJson.Options);
					if (list != null)
					{
						Tiers.AddRange(list);
					}
				}
			}
			else if (jsonElement.TryGetProperty("use_rate_change", out value))
			{
				if (Ranks.Count <= 0)
				{
					List<AbyssRankEntry> list2 = item.Deserialize<List<AbyssRankEntry>>(DataCenterJson.Options);
					if (list2 != null)
					{
						Ranks.AddRange(list2);
					}
				}
			}
			else if (jsonElement.TryGetProperty("role", out value2) && value2.ValueKind == JsonValueKind.Array)
			{
				List<AbyssTeamEntry> list3 = item.Deserialize<List<AbyssTeamEntry>>(DataCenterJson.Options);
				if (list3 != null && list3.Count > Teams.Count)
				{
					Teams.Clear();
					Teams.AddRange(list3);
				}
			}
		}
		if (Ranks.Count != 0)
		{
			return;
		}
		List<AbyssCharacterEntry> hasList = Response.HasList;
		if (hasList == null || hasList.Count <= 0)
		{
			return;
		}
		foreach (AbyssCharacterEntry item2 in hasList)
		{
			Ranks.Add(new AbyssRankEntry
			{
				Name = item2.Name,
				Star = item2.Star,
				Avatar = item2.Avatar,
				UseCount = item2.UseCount,
				OwnCount = item2.OwnCount,
				UseRate = item2.UseRate,
				OwnRate = item2.OwnRate,
				AvgConstellation = item2.AvgConstellation,
				ClearTime = item2.ClearTime,
				RankClass = item2.RankClass
			});
		}
	}

	public string? ResolveName(string? avatar)
	{
		if (string.IsNullOrEmpty(avatar) || !ByAvatar.TryGetValue(avatar, out AbyssCharacterEntry value))
		{
			return null;
		}
		return value.Name;
	}
}
