using FufuLauncher.Data.Entities;
using FufuLauncher.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FufuLauncher.Data;

public class MetadataDbContext : DbContext
{
	private readonly string _dbPath;

	public DbSet<MetadataEntity> Metadata => Set<MetadataEntity>();

	public DbSet<GachaLogEntity> GachaLogs => Set<GachaLogEntity>();

	public DbSet<GachaPoolMetadataEntity> GachaPoolMetadata => Set<GachaPoolMetadataEntity>();

	public MetadataDbContext(string dbPath)
	{
		_dbPath = dbPath;
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSqlite(SqlitePaths.BuildConnectionString(_dbPath));
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity(delegate(EntityTypeBuilder<MetadataEntity> entity)
		{
			entity.HasKey((MetadataEntity e) => e.Name);
		});
		modelBuilder.Entity(delegate(EntityTypeBuilder<GachaLogEntity> entity)
		{
			entity.HasKey((GachaLogEntity e) => new { e.Id, e.Uid });
			entity.HasIndex((GachaLogEntity e) => e.Uid);
		});
		modelBuilder.Entity(delegate(EntityTypeBuilder<GachaPoolMetadataEntity> entity)
		{
			entity.HasKey((GachaPoolMetadataEntity e) => new { e.Version, e.PoolType });
		});
	}
}
