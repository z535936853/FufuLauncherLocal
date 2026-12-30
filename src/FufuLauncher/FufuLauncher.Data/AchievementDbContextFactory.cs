using System.IO;
using Microsoft.EntityFrameworkCore.Design;

namespace FufuLauncher.Data;

public class AchievementDbContextFactory : IDesignTimeDbContextFactory<AchievementDbContext>
{
	public AchievementDbContext CreateDbContext(string[] args)
	{
		return new AchievementDbContext(Path.Combine(Path.GetTempPath(), "ef_design_achievements.db"));
	}
}
