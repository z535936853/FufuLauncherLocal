using System.Collections.Generic;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record StygianChallenge(string Name, int Second, string TimeText, IReadOnlyList<StygianAvatar> Team, IReadOnlyList<StygianBestAvatar> BestAvatars, StygianMonster Monster)
{
	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Name))
			{
				return Name;
			}
			return "?";
		}
	}

	public bool HasTeam => Team.Count > 0;

	public bool HasBestAvatars => BestAvatars.Count > 0;
}
