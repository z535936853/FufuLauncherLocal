using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services;

public sealed class PluginConfigGuardService
{
	private static readonly SemaphoreSlim FetchGate = new SemaphoreSlim(1, 1);

	private readonly IDevBuildDetectionService _devBuildDetection;

	public PluginConfigGuardService(IDevBuildDetectionService devBuildDetection)
	{
		_devBuildDetection = devBuildDetection;
		PluginConfigGuard.AttachExemptBuildProvider(() => AppVersionHelper.IsPreviewBuild || _devBuildDetection.IsDevBuild);
	}

	public async Task<bool> RefreshBaselineAsync(CancellationToken cancellationToken = default(CancellationToken))
	{
		if (PluginConfigGuard.IsExemptBuild)
		{
			return false;
		}
		await FetchGate.WaitAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			using HttpClient client = new HttpClient
			{
				Timeout = TimeSpan.FromSeconds(20.0)
			};
			client.DefaultRequestHeaders.UserAgent.ParseAdd("FufuLauncher");
			string[] array = new string[2] { "offline://desktop/config.ini", "offline://desktop/config.ini" };
			foreach (string url in array)
			{
				cancellationToken.ThrowIfCancellationRequested();
				try
				{
					PluginConfigBaseline pluginConfigBaseline = CreateBaseline(url, Decode(await File.ReadAllBytesAsync(LocalFiles.Resolve("config.ini"), cancellationToken).ConfigureAwait(continueOnCapturedContext: false)));
					if (pluginConfigBaseline == null)
					{
						continue;
					}
					PluginConfigBaseline.Write(AppPaths.MainPluginConfigBaselineFile, pluginConfigBaseline);
					return true;
				}
				catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
				{
					throw;
				}
				catch (Exception)
				{
				}
			}
			return false;
		}
		finally
		{
			FetchGate.Release();
		}
	}

	private static PluginConfigBaseline? CreateBaseline(string url, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return null;
		}
		text = text.TrimStart('\ufeff');
		PluginConfigDocument pluginConfigDocument = PluginConfigDocument.Parse(PluginConfigBaseline.SplitLines(text));
		if (!string.Equals(Path.GetFileName(pluginConfigDocument.GetValue("General", "File")?.Trim()), "FufuLauncher.UnlockerIsland.dll", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		string description = pluginConfigDocument.GetValue("General", "Description") ?? string.Empty;
		if (!PluginConfigBaseline.TryParseBuildDate(description, out int month, out int day, out string matched))
		{
			return null;
		}
		return new PluginConfigBaseline
		{
			SourceUrl = url,
			FetchedAtUtc = DateTimeOffset.UtcNow,
			Description = description,
			BuildMonth = month,
			BuildDay = day,
			BuildDateText = matched,
			Content = text
		};
	}

	private static string Decode(byte[] bytes)
	{
		if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191)
		{
			return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
		}
		if (bytes.Length >= 2 && bytes[0] == byte.MaxValue && bytes[1] == 254)
		{
			return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
		}
		if (bytes.Length >= 2 && bytes[0] == 254 && bytes[1] == byte.MaxValue)
		{
			return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
		}
		return Encoding.UTF8.GetString(bytes);
	}
}
