using FufuLauncher.Helpers;

namespace FufuLauncher.Models.CycleChallenge;

public static class TheaterDifficulty
{
	public static string GetDisplayName(int difficultyId)
	{
		return difficultyId switch
		{
			1 => "Theater_Difficulty_1".GetLocalized(), 
			2 => "Theater_Difficulty_2".GetLocalized(), 
			3 => "Theater_Difficulty_3".GetLocalized(), 
			4 => "Theater_Difficulty_4".GetLocalized(), 
			5 => "Theater_Difficulty_5".GetLocalized(), 
			_ => "Theater_Difficulty_Unknown".GetLocalized(), 
		};
	}
}
