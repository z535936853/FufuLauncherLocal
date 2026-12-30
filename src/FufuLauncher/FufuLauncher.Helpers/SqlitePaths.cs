using Microsoft.Data.Sqlite;

namespace FufuLauncher.Helpers;

public static class SqlitePaths
{
	public static string BuildConnectionString(string dbPath)
	{
		return new SqliteConnectionStringBuilder
		{
			DataSource = dbPath,
			Mode = SqliteOpenMode.ReadWriteCreate
		}.ToString();
	}
}
