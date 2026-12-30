using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Services.Background;

public static class RandomBackgroundService
{
	public const string PinnedSettingKey = "IsRandomBackgroundPinned";

	private const int MaxImageSize = 20971520;

	private static readonly object DisplayedImageLock = new object();

	private static byte[]? _lastDisplayedBytes;

	private static string? _lastDisplayedPath;

	private static int _generation;

	public static string Gallery => Path.Combine(AppPaths.DataDir, "Backgrounds");

	public static string CacheDirectory => Path.Combine(AppPaths.CacheDir, "RandomBackground");

	public static string PinnedImagePath => Path.Combine(AppPaths.DataDir, "RandomBackgroundPinned", "pinned.img");

	public static bool HasPinnedImage => File.Exists(PinnedImagePath);

	public static RandomBackgroundType ParseType(string? value)
	{
		if (!Enum.TryParse<RandomBackgroundType>(value, ignoreCase: true, out var result) || !Enum.IsDefined(typeof(RandomBackgroundType), result))
		{
			return RandomBackgroundType.All;
		}
		return result;
	}

	private static string GetCacheFilePath(RandomBackgroundType type)
	{
		return Path.Combine(CacheDirectory, type switch
		{
			RandomBackgroundType.Home => "next_home.img", 
			RandomBackgroundType.Cg => "next_cg.img", 
			_ => "next_all.img", 
		});
	}

	public static async Task<BackgroundRenderResult?> LoadCachedAsync(RandomBackgroundType type)
	{
		string path = GetCacheFilePath(type);
		if (!File.Exists(path))
		{
			return null;
		}
		try
		{
			ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(path);
			lock (DisplayedImageLock)
			{
				_lastDisplayedPath = path;
				_lastDisplayedBytes = null;
			}
			return new BackgroundRenderResult
			{
				ImageSource = imageSource,
				IsVideo = false
			};
		}
		catch (Exception)
		{
			TryDelete(path);
			return null;
		}
	}

	public static async Task<BackgroundRenderResult?> LoadPinnedAsync()
	{
		string path = PinnedImagePath;
		if (!File.Exists(path))
		{
			return null;
		}
		try
		{
			ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(path);
			lock (DisplayedImageLock)
			{
				_lastDisplayedPath = path;
				_lastDisplayedBytes = null;
			}
			return new BackgroundRenderResult
			{
				ImageSource = imageSource,
				IsVideo = false
			};
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static async Task<bool> PinCurrentImageAsync()
	{
		byte[] lastDisplayedBytes;
		string lastDisplayedPath;
		lock (DisplayedImageLock)
		{
			lastDisplayedBytes = _lastDisplayedBytes;
			lastDisplayedPath = _lastDisplayedPath;
		}
		if (lastDisplayedBytes == null && (lastDisplayedPath == null || !File.Exists(lastDisplayedPath)))
		{
			return false;
		}
		string directoryName = Path.GetDirectoryName(PinnedImagePath);
		if (string.IsNullOrEmpty(directoryName))
		{
			return false;
		}
		string temp = PinnedImagePath + ".tmp";
		try
		{
			Directory.CreateDirectory(directoryName);
			if (lastDisplayedBytes != null)
			{
				await File.WriteAllBytesAsync(temp, lastDisplayedBytes);
			}
			else
			{
				File.Copy(lastDisplayedPath, temp, overwrite: true);
			}
			File.Move(temp, PinnedImagePath, overwrite: true);
			lock (DisplayedImageLock)
			{
				_lastDisplayedPath = PinnedImagePath;
				_lastDisplayedBytes = null;
			}
			return true;
		}
		catch (Exception)
		{
			TryDelete(temp);
			return false;
		}
	}

	public static async Task<BackgroundRenderResult?> FetchAndCacheAsync(RandomBackgroundType type)
	{
		int generation = Volatile.Read(in _generation);
		byte[] first = null;
		byte[] second = null;
		try
		{
			Directory.CreateDirectory(Gallery);
			EnumerationOptions options = new EnumerationOptions
			{
				IgnoreInaccessible = true,
				AttributesToSkip = FileAttributes.ReparsePoint
			};
			IEnumerable<string> enumerable = Images((type == RandomBackgroundType.All) ? Gallery : Path.Combine(Gallery, type.ToString()));
			if (type == RandomBackgroundType.All)
			{
				enumerable = enumerable.Concat(Images(Path.Combine(Gallery, "Home"))).Concat(Images(Path.Combine(Gallery, "Cg")));
			}
			else if (!enumerable.Any())
			{
				enumerable = Images(Gallery);
			}
			foreach (string item in enumerable.OrderBy((string _) => Random.Shared.Next()).Take(12))
			{
				try
				{
					long length = new FileInfo(item).Length;
					if ((length > 0 && length <= 20971520) || 1 == 0)
					{
						byte[] array = await File.ReadAllBytesAsync(item);
						if (first != null)
						{
							second = array;
							break;
						}
						first = array;
					}
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			IEnumerable<string> Images(string path)
			{
				if (!Directory.Exists(path))
				{
					return Enumerable.Empty<string>();
				}
				return Directory.EnumerateFiles(path, "*", options).Where(delegate(string x)
				{
					switch (Path.GetExtension(x).ToLowerInvariant())
					{
					case ".png":
					case ".jpg":
					case ".jpeg":
					case ".webp":
						return true;
					default:
						return false;
					}
				});
			}
		}
		catch (Exception)
		{
		}
		if (first == null)
		{
			return null;
		}
		if (generation != Volatile.Read(in _generation))
		{
			return null;
		}
		BackgroundRenderResult display = await CreateResultAsync(first);
		byte[] array2;
		byte[] array3;
		if (display != null)
		{
			array2 = first;
			array3 = second ?? first;
		}
		else
		{
			display = await CreateResultAsync(second);
			array2 = second;
			array3 = second;
		}
		if (display == null || array2 == null || array3 == null || array3.Length == 0)
		{
			return null;
		}
		lock (DisplayedImageLock)
		{
			_lastDisplayedBytes = array2;
			_lastDisplayedPath = null;
		}
		await SaveNextCacheAsync(array3, type, generation);
		return display;
	}

	private static async Task<BackgroundRenderResult?> CreateResultAsync(byte[]? bytes)
	{
		if (bytes == null || bytes.Length <= 0)
		{
			return null;
		}
		string temp = Path.Combine(CacheDirectory, $"display_{Guid.NewGuid():N}.img");
		try
		{
			Directory.CreateDirectory(CacheDirectory);
			await File.WriteAllBytesAsync(temp, bytes);
			ImageSource imageSource = await BackgroundImageLoader.LoadFileAsync(temp);
			return new BackgroundRenderResult
			{
				ImageSource = imageSource,
				IsVideo = false
			};
		}
		catch (Exception)
		{
			return null;
		}
		finally
		{
			TryDelete(temp);
		}
	}

	private static async Task SaveNextCacheAsync(byte[] bytes, RandomBackgroundType type, int generation)
	{
		try
		{
			Directory.CreateDirectory(CacheDirectory);
			string temp = Path.Combine(CacheDirectory, $"next_{Guid.NewGuid():N}.tmp");
			await File.WriteAllBytesAsync(temp, bytes);
			if (generation != Volatile.Read(in _generation))
			{
				TryDelete(temp);
				return;
			}
			string cacheFilePath = GetCacheFilePath(type);
			File.Move(temp, cacheFilePath, overwrite: true);
			if (generation != Volatile.Read(in _generation))
			{
				TryDelete(cacheFilePath);
			}
		}
		catch (Exception)
		{
			_ = generation;
			Volatile.Read(in _generation);
		}
	}

	public static void ClearCache()
	{
		Interlocked.Increment(ref _generation);
		try
		{
			if (Directory.Exists(CacheDirectory))
			{
				Directory.Delete(CacheDirectory, recursive: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch
		{
		}
	}
}
