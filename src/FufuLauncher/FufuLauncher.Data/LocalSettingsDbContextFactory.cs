using System.IO;
using Microsoft.EntityFrameworkCore.Design;

namespace FufuLauncher.Data;

public class LocalSettingsDbContextFactory : IDesignTimeDbContextFactory<LocalSettingsDbContext>
{
	public LocalSettingsDbContext CreateDbContext(string[] args)
	{
		return new LocalSettingsDbContext(Path.Combine(Path.GetTempPath(), "ef_design_LocalSettings.db"));
	}
}
