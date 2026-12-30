using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.RegularExpressions.Generated;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Services.PluginMirror;

namespace FufuLauncher.Services.GameServer;

internal static class CutsceneMediaService
{
	public const string DecoderFileName = "charlotte-cli.exe";

	public const string FfmpegFileName = "ffmpeg.exe";

	private const string CharlotteLatestApiUrl = "https://api.github.com/repos/The-Steambird/charlotte/releases/latest";

	private const string CharlotteLatestPageUrl = "https://github.com/The-Steambird/charlotte/releases/latest";

	private static readonly HttpClient ToolDownloadClient = CreateToolClient();

	public static string ManagedToolsDirectory => Path.Combine(AppPaths.DataDir, "Tools", "Charlotte");

	public static string PreviewCacheRoot => Path.Combine(AppPaths.CacheDir, "CutscenePreview");

	private static HttpClient CreateToolClient()
	{
		HttpClient httpClient = new HttpClient(new HttpClientHandler
		{
			AllowAutoRedirect = true,
			MaxAutomaticRedirections = 8
		});
		httpClient.Timeout = TimeSpan.FromMinutes(5.0);
		httpClient.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "FufuLauncher-MediaSetup/1.0");
		return httpClient;
	}

	public static bool IsToolPath(string? path, string fileName)
	{
		if (Path.IsPathFullyQualified(path ?? string.Empty) && string.Equals(Path.GetFileName(path), fileName, StringComparison.OrdinalIgnoreCase))
		{
			return File.Exists(path);
		}
		return false;
	}

	public static string? ResolveToolPath(string? configuredPath, string fileName, string? companionToolPath = null)
	{
		if (IsToolPath(configuredPath, fileName))
		{
			return configuredPath;
		}
		if (!string.IsNullOrEmpty(companionToolPath))
		{
			string directoryName = Path.GetDirectoryName(companionToolPath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string text = Path.Combine(directoryName, fileName);
				if (IsToolPath(text, fileName))
				{
					return text;
				}
			}
		}
		string text2 = FindFileInDirectory(ManagedToolsDirectory, fileName);
		if (text2 != null)
		{
			return text2;
		}
		string text3 = FindFileInDirectory(AppContext.BaseDirectory, fileName) ?? FindFileInDirectory(Path.Combine(AppContext.BaseDirectory, "Tools"), fileName);
		if (text3 != null)
		{
			return text3;
		}
		string environmentVariable = Environment.GetEnvironmentVariable("PATH");
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			string[] array = environmentVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			foreach (string text4 in array)
			{
				try
				{
					string text5 = Path.Combine(text4.Trim('"'), fileName);
					if (IsToolPath(text5, fileName))
					{
						return text5;
					}
				}
				catch
				{
				}
			}
		}
		return null;
	}

	private static string? FindFileInDirectory(string directory, string fileName)
	{
		try
		{
			if (!Directory.Exists(directory))
			{
				return null;
			}
			string text = Path.Combine(directory, fileName);
			if (IsToolPath(text, fileName))
			{
				return text;
			}
			return Directory.EnumerateFiles(directory, fileName, new EnumerationOptions
			{
				RecurseSubdirectories = true,
				MaxRecursionDepth = 2,
				MatchCasing = MatchCasing.CaseInsensitive
			}).FirstOrDefault((string p) => IsToolPath(p, fileName));
		}
		catch
		{
			return null;
		}
	}

	public static async Task<(string DecoderPath, string? FfmpegPath)> DownloadAndInstallCharlotteAsync(IProgress<string>? status, CancellationToken token)
	{
		status?.Report("Cutscene_ToolFetchingRelease".GetLocalized());
		string originalUrl = await ResolveCharlotteZipUrlAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		Directory.CreateDirectory(ManagedToolsDirectory);
		string tempZip = Path.Combine(Path.GetTempPath(), $"fufu-charlotte-{Guid.NewGuid():N}.zip");
		string stagingDir = Path.Combine(Path.GetDirectoryName(ManagedToolsDirectory), $"Charlotte-staging-{Guid.NewGuid():N}");
		try
		{
			status?.Report("Cutscene_ToolDownloading".GetLocalized());
			await DownloadWithMirrorsAsync(originalUrl, tempZip, token).ConfigureAwait(continueOnCapturedContext: false);
			status?.Report("Cutscene_ToolExtracting".GetLocalized());
			Directory.CreateDirectory(stagingDir);
			string value = Path.GetFullPath(stagingDir).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
			using (ZipArchive zipArchive = ZipFile.OpenRead(tempZip))
			{
				foreach (ZipArchiveEntry entry in zipArchive.Entries)
				{
					token.ThrowIfCancellationRequested();
					if (!string.IsNullOrEmpty(entry.Name))
					{
						string fullPath = Path.GetFullPath(Path.Combine(stagingDir, entry.FullName));
						if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
						{
							throw new InvalidDataException("Invalid archive entry path.");
						}
						Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
						entry.ExtractToFile(fullPath, overwrite: true);
					}
				}
			}
			if (FindFileInDirectory(stagingDir, "charlotte-cli.exe") == null)
			{
				throw new InvalidOperationException(string.Format("Cutscene_InvalidDecoder".GetLocalized(), "charlotte-cli.exe"));
			}
			if (Directory.Exists(ManagedToolsDirectory))
			{
				Directory.Delete(ManagedToolsDirectory, recursive: true);
			}
			Directory.Move(stagingDir, ManagedToolsDirectory);
			string text = FindFileInDirectory(ManagedToolsDirectory, "charlotte-cli.exe") ?? throw new InvalidOperationException(string.Format("Cutscene_InvalidDecoder".GetLocalized(), "charlotte-cli.exe"));
			string item = ResolveToolPath(null, "ffmpeg.exe", text);
			return (DecoderPath: text, FfmpegPath: item);
		}
		finally
		{
			try
			{
				if (File.Exists(tempZip))
				{
					File.Delete(tempZip);
				}
			}
			catch
			{
			}
			try
			{
				if (Directory.Exists(stagingDir))
				{
					Directory.Delete(stagingDir, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	private static async Task<string> ResolveCharlotteZipUrlAsync(CancellationToken token)
	{
		try
		{
			using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
			timeout.CancelAfter(TimeSpan.FromSeconds(15.0));
			using HttpResponseMessage response = await ToolDownloadClient.GetAsync("https://api.github.com/repos/The-Steambird/charlotte/releases/latest", timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				using JsonDocument jsonDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false));
				if (jsonDocument.RootElement.TryGetProperty("assets", out var value) && value.ValueKind == JsonValueKind.Array)
				{
					foreach (JsonElement item in value.EnumerateArray())
					{
						JsonElement value2;
						string text = (item.TryGetProperty("name", out value2) ? value2.GetString() : null);
						JsonElement value3;
						string text2 = (item.TryGetProperty("browser_download_url", out value3) ? value3.GetString() : null);
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && text.EndsWith(".zip", StringComparison.OrdinalIgnoreCase) && !text.Contains("source", StringComparison.OrdinalIgnoreCase))
						{
							return text2;
						}
					}
				}
			}
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			throw;
		}
		catch
		{
		}
		foreach (string item2 in BuildMirrorCandidates("https://github.com/The-Steambird/charlotte/releases/latest"))
		{
			try
			{
				using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
				timeout.CancelAfter(TimeSpan.FromSeconds(12.0));
				using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Head, item2);
				using HttpResponseMessage httpResponseMessage = await ToolDownloadClient.SendAsync(req, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				string text3 = httpResponseMessage.RequestMessage?.RequestUri?.ToString() ?? string.Empty;
				int num = text3.IndexOf("/releases/tag/", StringComparison.OrdinalIgnoreCase);
				if (num >= 0)
				{
					string text4 = text3.Substring(num + "/releases/tag/".Length).Trim('/');
					if (!string.IsNullOrWhiteSpace(text4))
					{
						string value4 = text4.TrimStart('v', 'V');
						return $"https://github.com/The-Steambird/charlotte/releases/download/{text4}/charlotte-{value4}.zip";
					}
				}
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				throw;
			}
			catch
			{
			}
		}
		throw new InvalidOperationException("Cutscene_ToolDownloadFailed".GetLocalized());
	}

	private static async Task DownloadWithMirrorsAsync(string originalUrl, string destinationPath, CancellationToken token)
	{
		Exception lastError = null;
		foreach (string item in BuildMirrorCandidates(originalUrl))
		{
			token.ThrowIfCancellationRequested();
			try
			{
				using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
				timeout.CancelAfter(TimeSpan.FromMinutes(4.0));
				using HttpResponseMessage response = await ToolDownloadClient.GetAsync(item, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				response.EnsureSuccessStatusCode();
				await using Stream input = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				await using FileStream output = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 131072, FileOptions.Asynchronous);
				await input.CopyToAsync(output, timeout.Token).ConfigureAwait(continueOnCapturedContext: false);
				if (new FileInfo(destinationPath).Length <= 0)
				{
					continue;
				}
				return;
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception ex2)
			{
				lastError = ex2;
			}
		}
		throw new InvalidOperationException("Cutscene_ToolDownloadFailed".GetLocalized(), lastError);
	}

	private static IReadOnlyList<string> BuildMirrorCandidates(string originalUrl)
	{
		List<string> list = new List<string> { originalUrl };
		try
		{
			string host = new Uri("https://gh-proxy.org").Host;
			list.Add(ApiEndpoints.BuildMirrorUrl(host, originalUrl));
			foreach (string item in new MirrorSiteProvider().LoadConfig().Mirrors.Take(6))
			{
				if (!string.IsNullOrWhiteSpace(item))
				{
					string text = ApiEndpoints.BuildMirrorUrl(item.Trim(), originalUrl);
					if (!list.Contains<string>(text, StringComparer.OrdinalIgnoreCase))
					{
						list.Add(text);
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static string GetPreviewCacheDirectory(string assetMd5)
	{
		string path = (string.IsNullOrWhiteSpace(assetMd5) ? "temp" : assetMd5.ToLowerInvariant());
		string text = Path.Combine(PreviewCacheRoot, path);
		Directory.CreateDirectory(text);
		return text;
	}

	public static long ClearPreviewCache()
	{
		if (!Directory.Exists(PreviewCacheRoot))
		{
			return 0L;
		}
		long num = 0L;
		foreach (string item in Directory.EnumerateFiles(PreviewCacheRoot, "*", SearchOption.AllDirectories))
		{
			try
			{
				num += new FileInfo(item).Length;
				File.Delete(item);
			}
			catch
			{
			}
		}
		try
		{
			Directory.Delete(PreviewCacheRoot, recursive: true);
		}
		catch
		{
		}
		return num;
	}

	public static async Task<string> DecodeAsync(string decoder, string input, string workspace, CancellationToken token)
	{
		string expectedOutput = Path.Combine(workspace, Path.GetFileNameWithoutExtension(input) + ".mkv");
		FileInfo fileInfo = new FileInfo(expectedOutput);
		if (fileInfo.Exists && fileInfo.Length > 0 && !fileInfo.Attributes.HasFlag(FileAttributes.ReparsePoint))
		{
			return expectedOutput;
		}
		string? currentCulture = ResourceExtensions.CurrentCulture;
		string text = ((currentCulture != null) ? currentCulture.Split('-')[0] : null) ?? "zh";
		bool flag;
		switch (text)
		{
		case "zh":
		case "ja":
		case "ko":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		string text2 = (flag ? text : "en");
		string text3 = text2 switch
		{
			"zh" => (ResourceExtensions.CurrentCulture == "zh-TW") ? "cht" : "chs", 
			"ja" => "jp", 
			"ko" => "kr", 
			_ => "en", 
		};
		int num = await RunToolAsync(decoder, workspace, new global::_003C_003Ez__ReadOnlyArray<string>(new string[10] { input, "--output", workspace, "--flat", "--audio-codec", "flac", "--default-audio", text2, "--default-sub", text3 }), token).ConfigureAwait(continueOnCapturedContext: false);
		FileInfo fileInfo2 = new FileInfo(expectedOutput);
		if (num != 0 || !fileInfo2.Exists || fileInfo2.Length == 0L || fileInfo2.Attributes.HasFlag(FileAttributes.ReparsePoint))
		{
			throw new InvalidOperationException("Cutscene_DecodeFailed".GetLocalized());
		}
		return expectedOutput;
	}

	public static async Task<IReadOnlyList<CutsceneExtractedSubtitleTrack>> ExtractSubtitlesAsync(string? ffmpeg, string mkvPath, IReadOnlyList<CutsceneSubtitleTrack> tracks, string workspace, CancellationToken token)
	{
		if (ffmpeg == null || tracks.Count == 0)
		{
			return Array.Empty<CutsceneExtractedSubtitleTrack>();
		}
		string text = Path.Combine(workspace, "subs");
		Directory.CreateDirectory(text);
		List<CutsceneExtractedSubtitleTrack> extracted = new List<CutsceneExtractedSubtitleTrack>();
		List<(CutsceneSubtitleTrack Track, string Path)> pendingTracks = new List<(CutsceneSubtitleTrack, string)>();
		List<string> list = new List<string> { "-nostdin", "-hide_banner", "-loglevel", "error", "-y", "-i", mkvPath };
		foreach (CutsceneSubtitleTrack track2 in tracks)
		{
			string value = (((track2.CodecId?.Contains("UTF8", StringComparison.OrdinalIgnoreCase) ?? false) || (track2.CodecId?.Contains("SRT", StringComparison.OrdinalIgnoreCase) ?? false)) ? ".srt" : ".ass");
			string text2 = Path.Combine(text, $"sub_{track2.Index}{value}");
			if (File.Exists(text2) && new FileInfo(text2).Length > 0)
			{
				extracted.Add(new CutsceneExtractedSubtitleTrack(track2, text2, ParseSubtitleFile(text2)));
				continue;
			}
			list.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[5]
			{
				"-map",
				$"0:s:{track2.Index}",
				"-c:s",
				"copy",
				text2
			}));
			pendingTracks.Add((track2, text2));
		}
		if (pendingTracks.Count > 0 && await RunToolAsync(ffmpeg, text, list, token).ConfigureAwait(continueOnCapturedContext: false) == 0)
		{
			foreach (var (track, text3) in pendingTracks)
			{
				if (File.Exists(text3) && new FileInfo(text3).Length > 0)
				{
					extracted.Add(new CutsceneExtractedSubtitleTrack(track, text3, ParseSubtitleFile(text3)));
				}
			}
		}
		return extracted.OrderBy((CutsceneExtractedSubtitleTrack item) => item.Track.Index).ToArray();
	}

	private static IReadOnlyList<CutsceneSubtitleCue> ParseSubtitleFile(string path)
	{
		string text = Path.GetExtension(path).ToLowerInvariant();
		string[] lines = File.ReadAllLines(path);
		return (from c in (text == ".srt") ? ParseSrtLines(lines) : ParseAssLines(lines)
			orderby c.Start, c.End
			select c).ToArray();
	}

	private static List<CutsceneSubtitleCue> ParseAssLines(string[] lines)
	{
		List<CutsceneSubtitleCue> list = new List<CutsceneSubtitleCue>();
		int num = 1;
		int num2 = 2;
		int num3 = 9;
		bool flag = false;
		for (int i = 0; i < lines.Length; i++)
		{
			string text = lines[i].Trim();
			if (text.StartsWith('['))
			{
				flag = text.Equals("[Events]", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				if (!flag)
				{
					continue;
				}
				if (text.StartsWith("Format:", StringComparison.OrdinalIgnoreCase))
				{
					string[] array = text.Substring("Format:".Length).Split(',', StringSplitOptions.TrimEntries);
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j].Equals("Start", StringComparison.OrdinalIgnoreCase))
						{
							num = j;
						}
						else if (array[j].Equals("End", StringComparison.OrdinalIgnoreCase))
						{
							num2 = j;
						}
						else if (array[j].Equals("Text", StringComparison.OrdinalIgnoreCase))
						{
							num3 = j;
						}
					}
				}
				else
				{
					if (!text.StartsWith("Dialogue:", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					string[] array2 = text.Substring("Dialogue:".Length).TrimStart().Split(',', num3 + 1);
					if (array2.Length > num3 && TryParseAssTime(array2[num].Trim(), out var result) && TryParseAssTime(array2[num2].Trim(), out var result2))
					{
						string text2 = CleanAssText(array2[num3]);
						if (text2.Length > 0)
						{
							list.Add(new CutsceneSubtitleCue(result, result2, text2));
						}
					}
				}
			}
		}
		return list;
	}

	private static List<CutsceneSubtitleCue> ParseSrtLines(string[] lines)
	{
		List<CutsceneSubtitleCue> list = new List<CutsceneSubtitleCue>();
		for (int i = 0; i < lines.Length; i++)
		{
			string text = lines[i].Trim();
			if (!text.Contains("-->", StringComparison.Ordinal))
			{
				continue;
			}
			string[] array = text.Split("-->", StringSplitOptions.TrimEntries);
			if (array.Length == 2 && TimeSpan.TryParse(array[0].Replace(',', '.'), CultureInfo.InvariantCulture, out var result) && TimeSpan.TryParse(array[1].Replace(',', '.'), CultureInfo.InvariantCulture, out var result2))
			{
				List<string> list2 = new List<string>();
				for (i++; i < lines.Length && !string.IsNullOrWhiteSpace(lines[i]); i++)
				{
					list2.Add(HtmlTagRegex().Replace(lines[i].Trim(), string.Empty));
				}
				string text2 = string.Join("\n", list2).Trim();
				if (text2.Length > 0)
				{
					list.Add(new CutsceneSubtitleCue(result, result2, text2));
				}
			}
		}
		return list;
	}

	private static bool TryParseAssTime(string value, out TimeSpan result)
	{
		string[] array = value.Split(':');
		if (array.Length == 3 && int.TryParse(array[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2) && int.TryParse(array[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var result3) && double.TryParse(array[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var result4))
		{
			result = TimeSpan.FromHours(result2) + TimeSpan.FromMinutes(result3) + TimeSpan.FromSeconds(result4);
			return true;
		}
		result = TimeSpan.Zero;
		return false;
	}

	private static string CleanAssText(string raw)
	{
		return AssTagRegex().Replace(raw, string.Empty).Replace("\\N", "\n", StringComparison.Ordinal).Replace("\\n", "\n", StringComparison.Ordinal)
			.Replace("\\h", " ", StringComparison.Ordinal)
			.Trim();
	}

	public static async Task ExportRawUsmAsync(string usmSourcePath, string destination, CancellationToken token)
	{
		string directoryName = Path.GetDirectoryName(destination);
		Directory.CreateDirectory(directoryName);
		string temporary = Path.Combine(directoryName, $".fufu-cutscene-{Guid.NewGuid():N}.usm");
		try
		{
			await using (FileStream input = new FileStream(usmSourcePath, FileMode.Open, FileAccess.Read, FileShare.Read, 131072, FileOptions.Asynchronous | FileOptions.SequentialScan))
			{
				await using FileStream output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 131072, FileOptions.Asynchronous);
				await input.CopyToAsync(output, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			token.ThrowIfCancellationRequested();
			if (new FileInfo(temporary).Length == 0L)
			{
				throw new IOException("Cutscene_ExportFailed".GetLocalized());
			}
			File.Move(temporary, destination, overwrite: true);
		}
		finally
		{
			try
			{
				if (File.Exists(temporary))
				{
					File.Delete(temporary);
				}
			}
			catch
			{
			}
		}
	}

	public static Task ExportAsync(string video, string destination, string? ffmpeg, IReadOnlyList<int>? audioTracks, CancellationToken token)
	{
		return ExportAsync(video, destination, ffmpeg, audioTracks, CutsceneSubtitleExportMode.None, null, token);
	}

	public static async Task ExportAsync(string video, string destination, string? ffmpeg, IReadOnlyList<int>? audioTracks, CutsceneSubtitleExportMode subtitleMode, int? subtitleTrackIndex, CancellationToken token)
	{
		string text = Path.GetExtension(destination).ToLowerInvariant();
		if ((!(text == ".mkv") && !(text == ".mp4")) || 1 == 0)
		{
			throw new InvalidOperationException("Cutscene_InvalidExportFormat".GetLocalized());
		}
		string directoryName = Path.GetDirectoryName(destination);
		Directory.CreateDirectory(directoryName);
		string path = $".fufu-cutscene-{Guid.NewGuid():N}{text}";
		string temporary = Path.Combine(directoryName, path);
		try
		{
			if (text == ".mkv" && audioTracks == null)
			{
				await using FileStream input = File.OpenRead(video);
				await using FileStream output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 131072, FileOptions.Asynchronous);
				await input.CopyToAsync(output, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				if (ffmpeg == null)
				{
					throw new InvalidOperationException("Cutscene_Mp4Unavailable".GetLocalized());
				}
				await ConvertAsync(ffmpeg, video, temporary, text == ".mp4", audioTracks, subtitleMode, subtitleTrackIndex, token).ConfigureAwait(continueOnCapturedContext: false);
			}
			token.ThrowIfCancellationRequested();
			if (new FileInfo(temporary).Length == 0L)
			{
				throw new IOException("Cutscene_ExportFailed".GetLocalized());
			}
			File.Move(temporary, destination, overwrite: true);
		}
		finally
		{
			try
			{
				if (File.Exists(temporary))
				{
					File.Delete(temporary);
				}
			}
			catch
			{
			}
		}
	}

	public static Task ConvertToMp4Async(string ffmpeg, string video, string destination, CancellationToken token)
	{
		return ConvertAsync(ffmpeg, video, destination, mp4: true, null, CutsceneSubtitleExportMode.None, null, token);
	}

	private static async Task ConvertAsync(string ffmpeg, string video, string destination, bool mp4, IReadOnlyList<int>? audioTracks, CutsceneSubtitleExportMode subtitleMode, int? subtitleTrackIndex, CancellationToken token)
	{
		string workingDir = Path.GetDirectoryName(video);
		string tempBurnSubPath = null;
		try
		{
			List<string> arguments = new List<string>(10)
			{
				"-nostdin",
				"-hide_banner",
				"-loglevel",
				"error",
				"-xerror",
				"-y",
				"-i",
				video,
				"-map",
				mp4 ? "0:v:0" : "0:v"
			};
			if (audioTracks == null)
			{
				arguments.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[2] { "-map", "0:a?" }));
			}
			else
			{
				foreach (int audioTrack in audioTracks)
				{
					arguments.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[2]
					{
						"-map",
						"0:a:" + audioTrack.ToString(CultureInfo.InvariantCulture)
					}));
				}
			}
			if (mp4)
			{
				if (subtitleMode == CutsceneSubtitleExportMode.BurnIn && subtitleTrackIndex.HasValue)
				{
					int valueOrDefault = subtitleTrackIndex.GetValueOrDefault();
					string burnFile = $"burn_{Guid.NewGuid():N}.ass";
					tempBurnSubPath = Path.Combine(workingDir, burnFile);
					if (await RunToolAsync(ffmpeg, workingDir, new global::_003C_003Ez__ReadOnlyArray<string>(new string[12]
					{
						"-nostdin",
						"-hide_banner",
						"-loglevel",
						"error",
						"-y",
						"-i",
						video,
						"-map",
						$"0:s:{valueOrDefault}",
						"-c:s",
						"copy",
						tempBurnSubPath
					}), token).ConfigureAwait(continueOnCapturedContext: false) == 0 && File.Exists(tempBurnSubPath) && new FileInfo(tempBurnSubPath).Length > 0)
					{
						arguments.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[2]
						{
							"-vf",
							"ass=" + burnFile
						}));
					}
				}
				else if (subtitleMode == CutsceneSubtitleExportMode.SoftText && subtitleTrackIndex.HasValue)
				{
					int valueOrDefault2 = subtitleTrackIndex.GetValueOrDefault();
					arguments.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[4]
					{
						"-map",
						$"0:s:{valueOrDefault2}",
						"-c:s",
						"mov_text"
					}));
				}
				arguments.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[14]
				{
					"-c:v", "libx264", "-preset", "veryfast", "-crf", "20", "-pix_fmt", "yuv420p", "-c:a", "aac",
					"-b:a", "192k", "-movflags", "+faststart"
				}));
			}
			else
			{
				arguments.AddRange(new global::_003C_003Ez__ReadOnlyArray<string>(new string[6] { "-map", "0:s?", "-map", "0:t?", "-c", "copy" }));
			}
			arguments.Add(destination);
			if (await RunToolAsync(ffmpeg, workingDir, arguments, token).ConfigureAwait(continueOnCapturedContext: false) != 0)
			{
				throw new InvalidOperationException((mp4 ? "Cutscene_Mp4Unavailable" : "Cutscene_ExportFailed").GetLocalized());
			}
		}
		finally
		{
			if (tempBurnSubPath != null)
			{
				try
				{
					if (File.Exists(tempBurnSubPath))
					{
						File.Delete(tempBurnSubPath);
					}
				}
				catch
				{
				}
			}
		}
	}

	private static async Task<int> RunToolAsync(string executable, string workspace, IReadOnlyList<string> arguments, CancellationToken token)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo(executable)
		{
			WorkingDirectory = workspace,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			RedirectStandardInput = true
		};
		foreach (string argument in arguments)
		{
			processStartInfo.ArgumentList.Add(argument);
		}
		token.ThrowIfCancellationRequested();
		using Process process = Process.Start(processStartInfo) ?? throw new IOException("Could not start media converter.");
		process.StandardInput.Close();
		Task output = process.StandardOutput.BaseStream.CopyToAsync(Stream.Null);
		Task errors = process.StandardError.BaseStream.CopyToAsync(Stream.Null);
		try
		{
			await process.WaitForExitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException) when (token.IsCancellationRequested)
		{
			try
			{
				process.Kill(entireProcessTree: true);
			}
			catch (InvalidOperationException) when (process.HasExited)
			{
			}
			await process.WaitForExitAsync().ConfigureAwait(continueOnCapturedContext: false);
			throw;
		}
		finally
		{
			await Task.WhenAll(output, errors).ConfigureAwait(continueOnCapturedContext: false);
		}
		return process.ExitCode;
	}

	[GeneratedRegex("\\{[^}]*\\}", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex AssTagRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__AssTagRegex_10.Instance;
	}

	[GeneratedRegex("<[^>]+>", RegexOptions.CultureInvariant)]
	[GeneratedCode("System.Text.RegularExpressions.Generator", "8.0.14.42015")]
	private static Regex HtmlTagRegex()
	{
		return _003CRegexGenerator_g_003EFA4DF73EECA42E695AD319D8DAA8435F11D21999C32D412968179D54BD0FE5F38__HtmlTagRegex_11.Instance;
	}
}
