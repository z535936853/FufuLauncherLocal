using FufuLauncher.Helpers;

namespace FufuLauncher.Models.CycleChallenge;

public static class StygianDifficulty
{
	public static string GetDisplayName(int difficulty)
	{
		return difficulty switch
		{
			1 => "Stygian_Difficulty_1".GetLocalized(), 
			2 => "Stygian_Difficulty_2".GetLocalized(), 
			3 => "Stygian_Difficulty_3".GetLocalized(), 
			4 => "Stygian_Difficulty_4".GetLocalized(), 
			5 => "Stygian_Difficulty_5".GetLocalized(), 
			6 => "Stygian_Difficulty_6".GetLocalized(), 
			_ => "Stygian_Difficulty_Unknown".GetLocalized(), 
		};
	}
}
