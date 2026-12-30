using System;
using System.IO;
using System.Threading.Tasks;

namespace FufuLauncher;

internal static class LocalFiles
{
	public static bool HasOnlineStore => false;

	public static string Resolve(string name)
	{
		return Path.Combine(AppContext.BaseDirectory, "LocalFiles", name);
	}

	public static Task<string> ReadAsync(string name)
	{
		return File.ReadAllTextAsync(Resolve(name));
	}
}
