namespace FufuLauncher.Models.CycleChallenge;

public static class ChallengeModeExtensions
{
	public static string ToDisplayKey(this ChallengeMode mode)
	{
		return mode switch
		{
			ChallengeMode.SpiralAbyss => "CycleChallenge_TabAbyss", 
			ChallengeMode.Theater => "CycleChallenge_TabTheater", 
			ChallengeMode.Stygian => "CycleChallenge_TabStygian", 
			_ => "CycleChallenge_Title", 
		};
	}

	public static string ToPeriodFolder(this ChallengeMode mode)
	{
		return mode switch
		{
			ChallengeMode.SpiralAbyss => "abyss", 
			ChallengeMode.Theater => "theater", 
			ChallengeMode.Stygian => "stygian", 
			_ => "unknown", 
		};
	}
}
