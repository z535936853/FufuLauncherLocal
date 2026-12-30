using Microsoft.EntityFrameworkCore.Migrations;

namespace FufuLauncher.Data.Migrations.Metadata;

public class AddGachaPoolPresentation : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.AddColumn<string>("BannerImageUrl", "GachaPoolMetadata", "TEXT", null, null, rowVersion: false, null, nullable: false, "");
		migrationBuilder.AddColumn<string>("PoolName", "GachaPoolMetadata", "TEXT", null, null, rowVersion: false, null, nullable: false, "");
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropColumn("BannerImageUrl", "GachaPoolMetadata");
		migrationBuilder.DropColumn("PoolName", "GachaPoolMetadata");
	}
}
