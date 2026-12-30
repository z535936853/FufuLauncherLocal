namespace FufuLauncher.Models.CycleChallenge;

public sealed record TheaterEnemy(string? Name, string? IconUrl, int Level)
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

	public string LevelText
	{
		get
		{
			if (Level <= 0)
			{
				return string.Empty;
			}
			return $"Lv.{Level}";
		}
	}

	public bool HasLevel => Level > 0;
}
