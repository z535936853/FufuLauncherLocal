using System.IO;
using Microsoft.EntityFrameworkCore.Design;

namespace FufuLauncher.Data;

public class MetadataDbContextFactory : IDesignTimeDbContextFactory<MetadataDbContext>
{
	public MetadataDbContext CreateDbContext(string[] args)
	{
		return new MetadataDbContext(Path.Combine(Path.GetTempPath(), "ef_design_metadata.db"));
	}
}
