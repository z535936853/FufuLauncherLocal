using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FufuLauncher.Data;

public class AchievementDbContext : DbContext
{
	private string _dbPath;

	public DbSet<AchievementCategoryEntity> Categories => Set<AchievementCategoryEntity>();

	public DbSet<AchievementEntity> Achievements => Set<AchievementEntity>();

	public AchievementDbContext(string dbPath)
	{
		_dbPath = dbPath;
	}

	public void ChangeDatabase(string newDbPath)
	{
		_dbPath = newDbPath;
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSqlite(SqlitePaths.BuildConnectionString(_dbPath) + ";Pooling=False");
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity(delegate(EntityTypeBuilder<AchievementCategoryEntity> entity)
		{
			entity.HasKey((AchievementCategoryEntity e) => e.Name);
		});
		modelBuilder.Entity(delegate(EntityTypeBuilder<AchievementEntity> entity)
		{
			entity.HasKey((AchievementEntity e) => e.Uid);
			entity.Property((AchievementEntity e) => e.Uid).ValueGeneratedOnAdd();
		});
	}
}
