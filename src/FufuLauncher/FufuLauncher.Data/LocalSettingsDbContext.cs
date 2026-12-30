using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FufuLauncher.Data;

public class LocalSettingsDbContext : DbContext
{
	private readonly string _dbPath;

	public DbSet<SettingEntity> Settings => Set<SettingEntity>();

	public LocalSettingsDbContext(string dbPath)
	{
		_dbPath = dbPath;
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSqlite(SqlitePaths.BuildConnectionString(_dbPath));
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity(delegate(EntityTypeBuilder<SettingEntity> entity)
		{
			entity.HasKey((SettingEntity e) => e.Key);
		});
	}
}
