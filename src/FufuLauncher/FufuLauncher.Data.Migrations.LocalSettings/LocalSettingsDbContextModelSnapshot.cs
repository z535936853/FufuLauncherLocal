using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FufuLauncher.Data.Migrations.LocalSettings;

[DbContext(typeof(LocalSettingsDbContext))]
internal class LocalSettingsDbContextModelSnapshot : ModelSnapshot
{
	protected override void BuildModel(ModelBuilder modelBuilder)
	{
		modelBuilder.HasAnnotation("ProductVersion", "8.0.28");
		modelBuilder.Entity("FufuLauncher.Data.Entities.SettingEntity", delegate(EntityTypeBuilder b)
		{
			b.Property<string>("Key").HasColumnType("TEXT").HasColumnName("Key");
			b.Property<string>("Value").HasColumnType("TEXT").HasColumnName("Value");
			b.HasKey("Key");
			b.ToTable("Settings");
		});
	}
}
