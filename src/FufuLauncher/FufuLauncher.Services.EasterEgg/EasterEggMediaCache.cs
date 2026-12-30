using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services.EasterEgg;

public static class EasterEggMediaCache
{
	public static string CacheDirectory => Path.Combine(Path.GetTempPath(), "FufuLauncher", "EasterEgg");

	public static Task<string?> GetVideoAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return Cached("BgVideo.mp4", cancellationToken);
	}

	public static Task<string?> GetMusicAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		return Cached("BgMusic.wav", cancellationToken);
	}

	private static Task<string?> Cached(string name, CancellationToken token)
	{
		string text = Path.Combine(CacheDirectory, name);
		return Task.FromResult((!token.IsCancellationRequested && IsUsableFile(text)) ? text : null);
	}

	private static bool IsUsableFile(string path)
	{
		try
		{
			FileInfo fileInfo = new FileInfo(path);
			return fileInfo.Exists && fileInfo.Length > 0;
		}
		catch
		{
			return false;
		}
	}
}
