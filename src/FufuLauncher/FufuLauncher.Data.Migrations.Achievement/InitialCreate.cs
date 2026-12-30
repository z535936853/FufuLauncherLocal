using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations.Builders;

namespace FufuLauncher.Data.Migrations.Achievement;

public class InitialCreate : Migration
{
	protected override void Up(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.CreateTable("Categories", (ColumnsBuilder table) => new
		{
			Name = table.Column<string>("TEXT"),
			IconUrl = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true)
		}, null, table =>
		{
			table.PrimaryKey("PK_Categories", x => x.Name);
		});
		migrationBuilder.CreateTable("Achievements", (ColumnsBuilder table) => new
		{
			Uid = table.Column<int>("INTEGER").Annotation("Sqlite:Autoincrement", true),
			Id = table.Column<int>("INTEGER"),
			Title = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			CategoryName = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			RawJson = table.Column<string>("TEXT", null, null, rowVersion: false, null, nullable: true),
			IsCompleted = table.Column<int>("INTEGER"),
			CurrentProgress = table.Column<int>("INTEGER"),
			MaxProgress = table.Column<int>("INTEGER"),
			CompletionTimestamp = table.Column<long>("INTEGER", null, null, rowVersion: false, null, nullable: false, 0L)
		}, null, table =>
		{
			table.PrimaryKey("PK_Achievements", x => x.Uid);
		});
	}

	protected override void Down(MigrationBuilder migrationBuilder)
	{
		migrationBuilder.DropTable("Achievements");
		migrationBuilder.DropTable("Categories");
	}
}
