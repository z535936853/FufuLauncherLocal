using FufuLauncher.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FufuLauncher.Data;

public class CycleChallengeDbContext : DbContext
{
	private readonly string _dbPath;

	public DbSet<CycleChallengeRecordEntity> CycleChallengeRecords => Set<CycleChallengeRecordEntity>();

	public CycleChallengeDbContext(string dbPath)
	{
		_dbPath = dbPath;
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		optionsBuilder.UseSqlite("Data Source=" + _dbPath + ";Pooling=False");
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity(delegate(EntityTypeBuilder<CycleChallengeRecordEntity> entity)
		{
			entity.ToTable("CycleChallengeRecord");
			entity.HasKey((CycleChallengeRecordEntity e) => new { e.Uid, e.Mode, e.ScheduleId });
		});
	}
}
