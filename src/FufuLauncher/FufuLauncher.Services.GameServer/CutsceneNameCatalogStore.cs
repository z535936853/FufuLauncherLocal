using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;

namespace FufuLauncher.Services.GameServer;

internal static class CutsceneNameCatalogStore
{
	internal const int MaxCatalogBytes = 16777216;

	private static readonly HttpClient Client = CreateClient();

	private static string DirectoryPath => Path.Combine(AppPaths.CacheDir, "CutsceneCatalog");

	private static string CatalogPath => Path.Combine(DirectoryPath, "CutsceneNames.json");

	public static CutsceneNameCatalog? LoadCurrent()
	{
		return ReadCache()?.Catalog;
	}

	public static async Task<CutsceneCatalogUpdateResult> UpdateAsync(SophonBuildClient sophonClient, GameServerScheme? preferredScheme, IProgress<string>? status, CancellationToken token)
	{
		(CutsceneNameCatalog, byte[])? tuple = ReadCache();
		var (array, cutsceneNameCatalog) = await CutsceneCatalogUpdater.PullAndMergeAsync(Client, sophonClient, preferredScheme, tuple?.Item1, tuple?.Item2, status, token).ConfigureAwait(continueOnCapturedContext: false);
		return (array != null) ? (await SaveAsync(array, cutsceneNameCatalog, replaceSameVersion: false, token).ConfigureAwait(continueOnCapturedContext: false)) : new CutsceneCatalogUpdateResult(cutsceneNameCatalog, Updated: false);
	}

	public static async Task<CutsceneCatalogUpdateResult> ImportFromFileAsync(string filePath, CancellationToken token)
	{
		FileInfo fileInfo = new FileInfo(filePath);
		bool flag = !fileInfo.Exists;
		if (!flag)
		{
			long length = fileInfo.Length;
			bool flag2 = ((length <= 0 || length > 16777216) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			throw new InvalidDataException("Invalid cutscene catalog file.");
		}
		byte[] array = await File.ReadAllBytesAsync(filePath, token).ConfigureAwait(continueOnCapturedContext: false);
		using MemoryStream source = new MemoryStream(array, writable: false);
		return await SaveAsync(array, CutsceneNames.Read(source), replaceSameVersion: true, token).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static (CutsceneNameCatalog Catalog, byte[] Bytes)? ReadCache()
	{
		try
		{
			using FileStream fileStream = new FileStream(CatalogPath, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
			long length = fileStream.Length;
			if ((length <= 0 || length > 16777216) ? true : false)
			{
				throw new InvalidDataException("Invalid cached cutscene catalog size.");
			}
			byte[] array = new byte[(int)fileStream.Length];
			fileStream.ReadExactly(array);
			using MemoryStream source = new MemoryStream(array, writable: false);
			return (CutsceneNames.Read(source), array);
		}
		catch (Exception ex) when (((ex is FileNotFoundException || ex is DirectoryNotFoundException) ? 1 : 0) != 0)
		{
			return null;
		}
		catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is InvalidDataException || ex2 is JsonException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private static async Task<CutsceneCatalogUpdateResult> SaveAsync(byte[] bytes, CutsceneNameCatalog candidate, bool replaceSameVersion, CancellationToken token)
	{
		if (bytes.Length > 16777216)
		{
			throw new InvalidDataException("Cutscene catalog exceeds the size limit.");
		}
		Directory.CreateDirectory(DirectoryPath);
		using (new FileStream(Path.Combine(DirectoryPath, ".update.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
		{
			CutsceneNameCatalog cutsceneNameCatalog = LoadCurrent();
			if ((object)cutsceneNameCatalog != null)
			{
				if (!replaceSameVersion && !candidate.IsNewerThan(cutsceneNameCatalog))
				{
					return new CutsceneCatalogUpdateResult(cutsceneNameCatalog, Updated: false);
				}
				if (replaceSameVersion && cutsceneNameCatalog.IsNewerThan(candidate))
				{
					throw new InvalidOperationException("Cutscene_CatalogImportOutdated".GetLocalized());
				}
				if (!cutsceneNameCatalog.Entries.Keys.All(candidate.Entries.ContainsKey))
				{
					throw new InvalidDataException("Catalog is missing previously published entries.");
				}
			}
			string temporary = Path.Combine(DirectoryPath, $"{Guid.NewGuid():N}.tmp");
			try
			{
				await File.WriteAllBytesAsync(temporary, bytes, token).ConfigureAwait(continueOnCapturedContext: false);
				token.ThrowIfCancellationRequested();
				File.Move(temporary, CatalogPath, overwrite: true);
			}
			finally
			{
				try
				{
					File.Delete(temporary);
				}
				catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
				}
			}
			return new CutsceneCatalogUpdateResult(candidate, Updated: true);
		}
	}

	private static HttpClient CreateClient()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			MaxAutomaticRedirections = 5,
			AutomaticDecompression = DecompressionMethods.All
		});
		httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "FufuLauncher-CutsceneCatalog/1.0");
		return httpClient;
	}
}
