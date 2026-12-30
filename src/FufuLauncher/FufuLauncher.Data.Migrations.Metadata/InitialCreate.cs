using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace FufuLauncher.Data.Migrations.Metadata;

public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("Metadata", (ColumnsBuilder table) => new
		{
			Name = table.Column<string>("TEXT"),
			ImgSrc = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			ElementSrc = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			Type = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			Rank = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			ItemId = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("PK_Metadata", x => x.Name);
		});
		migrationBuilder.CreateTable("GachaLogs", (ColumnsBuilder table) => new
		{
			Id = table.Column<string>("TEXT"),
			Uid = table.Column<string>("TEXT"),
			GachaType = table.Column<string>("TEXT"),
			ItemId = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			Count = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			Time = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			Name = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			Lang = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			ItemType = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			RankType = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("PK_GachaLogs", x => new { x.Id, x.Uid });
		});
		migrationBuilder.CreateIndex("IX_GachaLogs_Uid", "GachaLogs", "Uid");
		migrationBuilder.CreateTable("GachaPoolMetadata", (ColumnsBuilder table) => new
		{
			Version = table.Column<string>("TEXT"),
			PoolType = table.Column<string>("TEXT"),
			StartTime = table.Column<string>("TEXT"),
			EndTime = table.Column<string>("TEXT"),
			UpItems = table.Column<string>("TEXT"),
			UpItemNames = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: false, "[]")
		}, null, table =>
		{
			table.PrimaryKey("PK_GachaPoolMetadata", x => new { x.Version, x.PoolType });
		});
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("GachaPoolMetadata");
		migrationBuilder.DropTable("GachaLogs");
		migrationBuilder.DropTable("Metadata");
	}
}
