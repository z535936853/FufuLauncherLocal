using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Views;

namespace FufuLauncher.Services.Mcp;

public sealed class McpInstallJobService
{
	private sealed class InstallJob
	{
		public string Id { get; }

		public CancellationTokenSource Cts { get; } = new CancellationTokenSource();

		public DateTimeOffset StartedAt { get; }

		public string Status { get; set; }

		public int ProgressPercent { get; set; }

		public string Message { get; set; }

		public string? PluginId { get; set; }

		public string? PluginName { get; set; }

		public string? CaptchaUrl { get; set; }

		public string? Error { get; set; }

		public DateTimeOffset UpdatedAt { get; set; }

		public InstallJob(string id, string? pluginId)
		{
			Id = id;
			PluginId = pluginId;
			StartedAt = DateTimeOffset.Now;
			UpdatedAt = StartedAt;
			Status = "queued";
			Message = "Waiting to start.";
		}
	}

	private const int MaxJobs = 20;

	private const int MaxCaptchaRetries = 3;

	private readonly PluginStoreService _store;

	private readonly LuaPluginInstaller _installer;

	private readonly LightweightPluginService _lightweightPlugin;

	private readonly object _gate = new object();

	private readonly List<InstallJob> _jobs = new List<InstallJob>();

	private InstallJob? _active;

	private int _counter;

	private static string PluginsDirectory => Path.Combine(AppContext.BaseDirectory, "Plugins");

	public McpInstallJobService(PluginStoreService store, LuaPluginInstaller installer, LightweightPluginService lightweightPlugin)
	{
		_store = store;
		_installer = installer;
		_lightweightPlugin = lightweightPlugin;
	}

	public McpInstallJobSnapshot StartStoreInstall(string pluginId, string? accessKey)
	{
		if (string.IsNullOrWhiteSpace(pluginId))
		{
			throw new McpToolException("pluginId is required.");
		}
		string id = pluginId.Trim();
		return StartJob(id, (InstallJob job, CancellationToken ct) => RunStoreAsync(job, id, accessKey, ct));
	}

	public McpInstallJobSnapshot StartPathInstall(string path, bool overwrite)
	{
		string fullPath = Path.GetFullPath(path);
		if (!File.Exists(fullPath))
		{
			throw new McpToolException("File not found: " + fullPath);
		}
		return StartJob(null, (InstallJob job, CancellationToken ct) => RunPathAsync(job, fullPath, overwrite, ct));
	}

	public McpInstallJobSnapshot StartUrlInstall(string url, bool overwrite)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri result) || (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps))
		{
			throw new McpToolException("url must be an http or https address.");
		}
		return StartJob(null, (InstallJob job, CancellationToken ct) => RunUrlAsync(job, url.Trim(), overwrite, ct));
	}

	public McpInstallJobSnapshot? GetJob(string jobId)
	{
		if (string.IsNullOrWhiteSpace(jobId))
		{
			return null;
		}
		lock (_gate)
		{
			InstallJob installJob = _jobs.FirstOrDefault((InstallJob item) => string.Equals(item.Id, jobId.Trim(), StringComparison.OrdinalIgnoreCase));
			return (installJob == null) ? null : Snapshot(installJob);
		}
	}

	public IReadOnlyList<McpInstallJobSnapshot> GetJobs(int maximum = 10)
	{
		lock (_gate)
		{
			return _jobs.Take(Math.Max(1, maximum)).Select(Snapshot).ToList();
		}
	}

	public bool Cancel(string jobId)
	{
		InstallJob installJob;
		lock (_gate)
		{
			installJob = _jobs.FirstOrDefault((InstallJob item) => string.Equals(item.Id, jobId.Trim(), StringComparison.OrdinalIgnoreCase));
			if (installJob == null || IsTerminal(installJob.Status))
			{
				return false;
			}
			installJob.Message = "Cancelling installation.";
			installJob.UpdatedAt = DateTimeOffset.Now;
		}
		try
		{
			installJob.Cts.Cancel();
		}
		catch (ObjectDisposedException)
		{
			return false;
		}
		return true;
	}

	private McpInstallJobSnapshot StartJob(string? pluginId, Func<InstallJob, CancellationToken, Task> run)
	{
		InstallJob job;
		lock (_gate)
		{
			if (_active != null && !IsTerminal(_active.Status))
			{
				throw new McpToolException("Another installation is already running (" + _active.Id + "). Use get_install_status or cancel_install first.");
			}
			job = new InstallJob($"install-{++_counter}", pluginId);
			_jobs.Insert(0, job);
			if (_jobs.Count > 20)
			{
				_jobs.RemoveRange(20, _jobs.Count - 20);
			}
			_active = job;
		}
		Task.Run(() => ExecuteAsync(job, run));
		lock (_gate)
		{
			return Snapshot(job);
		}
	}

	private async Task ExecuteAsync(InstallJob job, Func<InstallJob, CancellationToken, Task> run)
	{
		Update(job, delegate(InstallJob state)
		{
			state.Status = "running";
			state.Message = "Starting installation.";
		});
		try
		{
			await run(job, job.Cts.Token).ConfigureAwait(continueOnCapturedContext: false);
			Update(job, delegate(InstallJob state)
			{
				state.Status = "succeeded";
				state.ProgressPercent = 100;
				state.Message = "Installation completed.";
				state.Error = null;
			});
		}
		catch (OperationCanceledException)
		{
			Update(job, delegate(InstallJob state)
			{
				state.Status = "cancelled";
				state.Message = "Installation cancelled.";
			});
		}
		catch (McpToolException ex2)
		{
			McpToolException ex3 = ex2;
			McpToolException ex4 = ex3;
			Update(job, delegate(InstallJob state)
			{
				state.Status = "failed";
				state.Message = "Installation failed.";
				state.Error = ex4.Message;
			});
		}
		catch (Exception ex5)
		{
			Exception ex6 = ex5;
			Exception ex7 = ex6;
			Update(job, delegate(InstallJob state)
			{
				state.Status = "failed";
				state.Message = "Installation failed.";
				state.Error = ex7.Message;
			});
		}
		finally
		{
			lock (_gate)
			{
				if (_active == job)
				{
					_active = null;
				}
			}
			job.Cts.Dispose();
		}
	}

	private async Task RunStoreAsync(InstallJob job, string pluginId, string? accessKey, CancellationToken cancellationToken)
	{
		Update(job, delegate(InstallJob state)
		{
			state.Message = "Reading plugin information.";
		});
		PluginStoreItem pluginStoreItem;
		try
		{
			pluginStoreItem = await _store.GetPluginDetailAsync(pluginId).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (!(ex is OperationCanceledException))
		{
			throw new McpToolException("Failed to read plugin information: " + ex.Message);
		}
		PluginStoreItem detail = pluginStoreItem ?? throw new McpToolException("Plugin not found in the store: " + pluginId);
		if (!string.IsNullOrWhiteSpace(detail.MinAppVersion) && AppVersionHelper.IsNewerVersion(detail.MinAppVersion, AppVersionHelper.NumericVersion))
		{
			throw new McpToolException($"This plugin requires launcher version {detail.MinAppVersion} or newer; current version is {AppVersionHelper.NumericVersion}.");
		}
		Update(job, delegate(InstallJob state)
		{
			state.PluginId = detail.Id;
			state.PluginName = detail.Name;
		});
		string accessToken = null;
		string archivePassword = null;
		if (detail.IsPrivate)
		{
			if (string.IsNullOrWhiteSpace(accessKey))
			{
				throw new McpToolException("This is a private plugin. Provide accessKey or install it manually from the launcher plugin store.");
			}
			try
			{
				PrivateAccessResponse privateAccessResponse = await _store.GetPrivateAccessAsync(detail.Id, accessKey).ConfigureAwait(continueOnCapturedContext: false);
				accessToken = privateAccessResponse.AccessToken;
				archivePassword = privateAccessResponse.ArchivePassword;
				if (privateAccessResponse.Plugin != null)
				{
					detail = privateAccessResponse.Plugin;
				}
			}
			catch (Exception ex2) when (!(ex2 is OperationCanceledException))
			{
				throw new McpToolException("Private plugin authorization failed: " + ex2.Message);
			}
		}
		if (string.IsNullOrWhiteSpace(detail.LuaInstallUrl))
		{
			throw new McpToolException("This plugin has no install script URL and cannot be installed through MCP.");
		}
		_installer.ProgressChanged += OnProgress;
		try
		{
			string downloadToken = null;
			int captchaAttempts = 0;
			while (true)
			{
				cancellationToken.ThrowIfCancellationRequested();
				try
				{
					await _installer.ExecuteInstallScriptAsync(detail.LuaInstallUrl, detail.LuaHash, detail.FileHash, cancellationToken, detail.DllFileName, detail.Id, downloadToken, accessToken, detail.DownloadUrl, archivePassword, detail.ArchiveFileName).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (CaptchaRequiredException ex3)
				{
					CaptchaRequiredException ex4 = ex3;
					captchaAttempts++;
					if (captchaAttempts > 3)
					{
						throw new McpToolException("Verification was required too many times; install the plugin manually from the plugin store.");
					}
					Update(job, delegate(InstallJob state)
					{
						state.Status = "awaiting_verification";
						state.CaptchaUrl = ex4.VerifyUrl;
						state.Message = "Waiting for the user to complete verification in the opened window.";
					});
					string text = await PluginCaptchaDialog.ShowAsync(ex4.VerifyUrl, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (string.IsNullOrWhiteSpace(text))
					{
						cancellationToken.ThrowIfCancellationRequested();
						throw new McpToolException("The verification window was closed before verification completed.");
					}
					downloadToken = text;
					Update(job, delegate(InstallJob state)
					{
						state.Status = "running";
						state.CaptchaUrl = null;
						state.Message = "Verification completed; retrying installation.";
					});
					continue;
				}
				catch (PluginArchivePasswordException)
				{
					throw new McpToolException("The plugin archive requires a password; install it manually from the plugin store.");
				}
				catch (PrivatePluginAccessException ex6)
				{
					throw new McpToolException("Private plugin access failed: " + ex6.Message);
				}
				break;
			}
		}
		finally
		{
			_installer.ProgressChanged -= OnProgress;
		}
		string text2 = Path.Combine(PluginsDirectory, detail.Id);
		_installer.EnsureConfigFileEntry(text2, detail.DllFileName);
		if (!Directory.Exists(text2))
		{
			throw new McpToolException("The install script finished but the plugin folder was not created.");
		}
		Update(job, delegate(InstallJob state)
		{
			state.PluginId = detail.Id;
			state.PluginName = detail.Name;
			state.Message = "Installation completed.";
		});
		void OnProgress(DownloadProgressInfo info)
		{
			int percent = Math.Clamp((int)Math.Round(info.Percent), 0, 99);
			Update(job, delegate(InstallJob state)
			{
				if (state.Status == "running")
				{
					state.ProgressPercent = Math.Max(state.ProgressPercent, percent);
				}
			});
		}
	}

	private async Task RunPathAsync(InstallJob job, string fullPath, bool overwrite, CancellationToken cancellationToken)
	{
		Update(job, delegate(InstallJob state)
		{
			state.ProgressPercent = 10;
			state.Message = "Reading package.";
		});
		if (string.Equals(Path.GetExtension(fullPath), ".dll", StringComparison.OrdinalIgnoreCase))
		{
			InstallSingleDll(job, fullPath, overwrite);
			return;
		}
		string extractionDirectory = Path.Combine(Path.GetTempPath(), "FufuMcpExtract_" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(extractionDirectory);
		try
		{
			await InstallArchiveAsync(job, fullPath, Path.GetFileNameWithoutExtension(fullPath), overwrite, extractionDirectory, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			TryDeleteDirectory(extractionDirectory);
		}
	}

	private async Task RunUrlAsync(InstallJob job, string url, bool overwrite, CancellationToken cancellationToken)
	{
		Uri uri = new Uri(url);
		string fileName = Path.GetFileName(uri.LocalPath);
		if (string.IsNullOrWhiteSpace(fileName))
		{
			fileName = "plugin.zip";
		}
		string temporaryDirectory = Path.Combine(Path.GetTempPath(), "FufuMcpDownload_" + Guid.NewGuid().ToString("N"));
		Directory.CreateDirectory(temporaryDirectory);
		string temporaryFile = Path.Combine(temporaryDirectory, fileName);
		try
		{
			Update(job, delegate(InstallJob state)
			{
				state.ProgressPercent = 5;
				state.Message = "Downloading package.";
			});
			using HttpClient client = new HttpClient
			{
				Timeout = TimeSpan.FromMinutes(10.0)
			};
			using HttpResponseMessage response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!response.IsSuccessStatusCode)
			{
				throw new McpToolException($"Plugin download failed: HTTP {response.StatusCode}");
			}
			long totalBytes = response.Content.Headers.ContentLength ?? (-1);
			await using (Stream source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				await using FileStream target = File.Create(temporaryFile);
				byte[] buffer = new byte[81920];
				long received = 0L;
				while (true)
				{
					int num;
					int read = (num = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
					if (num <= 0)
					{
						break;
					}
					await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					received += read;
					if (totalBytes <= 0)
					{
						continue;
					}
					int percent = 5 + (int)(received * 85 / totalBytes);
					Update(job, delegate(InstallJob state)
					{
						if (state.ProgressPercent < percent)
						{
							state.ProgressPercent = Math.Min(percent, 90);
						}
					});
				}
			}
			Update(job, delegate(InstallJob state)
			{
				state.ProgressPercent = 92;
				state.Message = "Installing package.";
			});
			if (string.Equals(Path.GetExtension(fileName), ".dll", StringComparison.OrdinalIgnoreCase))
			{
				InstallSingleDll(job, temporaryFile, overwrite);
				return;
			}
			string extractionDirectory = Path.Combine(Path.GetTempPath(), "FufuMcpExtract_" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(extractionDirectory);
			try
			{
				await InstallArchiveAsync(job, temporaryFile, Path.GetFileNameWithoutExtension(fileName), overwrite, extractionDirectory, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				TryDeleteDirectory(extractionDirectory);
			}
		}
		finally
		{
			TryDeleteFile(temporaryFile);
			TryDeleteDirectory(temporaryDirectory);
		}
	}

	private void InstallSingleDll(InstallJob job, string dllPath, bool overwrite)
	{
		string fileName = Path.GetFileName(dllPath);
		string folderName = Path.GetFileNameWithoutExtension(fileName);
		string installBlockReason = _lightweightPlugin.GetInstallBlockReason(folderName, fileName);
		if (installBlockReason != null)
		{
			throw new McpToolException("Plugin installation is blocked by the launcher settings: " + installBlockReason);
		}
		string text = Path.Combine(PluginsDirectory, folderName);
		if (Directory.Exists(text) && !overwrite)
		{
			throw new McpToolException("Plugin directory already exists: " + folderName + ". Set overwrite=true to replace it.");
		}
		string text2 = FileLockHelper.FindLockedFileInDirectory(text);
		if (text2 != null)
		{
			throw new McpToolException("The plugin file is in use: " + FileLockHelper.GetLockedFileMessage(text2));
		}
		Directory.CreateDirectory(text);
		File.Copy(dllPath, Path.Combine(text, fileName), overwrite: true);
		_installer.EnsureConfigFileEntry(text, fileName);
		Update(job, delegate(InstallJob state)
		{
			state.PluginId = folderName;
			state.PluginName = folderName;
			state.ProgressPercent = 100;
			state.Message = "Installation completed.";
		});
	}

	private async Task InstallArchiveAsync(InstallJob job, string archivePath, string fallbackFolderName, bool overwrite, string extractionDirectory, CancellationToken cancellationToken)
	{
		Update(job, delegate(InstallJob state)
		{
			state.ProgressPercent = 30;
			state.Message = "Extracting package.";
		});
		PluginArchiveExtractor pluginArchiveExtractor = new PluginArchiveExtractor();
		try
		{
			await pluginArchiveExtractor.ExtractAsync(archivePath, extractionDirectory, null, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (PluginArchivePasswordException)
		{
			throw new McpToolException("The archive requires a password and cannot be installed through MCP.");
		}
		catch (Exception ex2) when (!(ex2 is OperationCanceledException))
		{
			throw new McpToolException("Failed to extract the plugin archive: " + ex2.Message);
		}
		string[] directories = Directory.GetDirectories(extractionDirectory);
		string[] files = Directory.GetFiles(extractionDirectory);
		string text = extractionDirectory;
		string folderName = fallbackFolderName;
		if (directories.Length == 1 && files.Length == 0)
		{
			text = directories[0];
			folderName = new DirectoryInfo(text).Name;
		}
		string dllName = Directory.GetFiles(text, "*.dll", SearchOption.AllDirectories).Select(Path.GetFileName).FirstOrDefault();
		string installBlockReason = _lightweightPlugin.GetInstallBlockReason(folderName, dllName);
		if (installBlockReason != null)
		{
			throw new McpToolException("Plugin installation is blocked by the launcher settings: " + installBlockReason);
		}
		string text2 = Path.Combine(PluginsDirectory, folderName);
		string text3 = FileLockHelper.FindLockedFileInDirectory(text2);
		if (text3 != null)
		{
			throw new McpToolException("The plugin file is in use: " + FileLockHelper.GetLockedFileMessage(text3));
		}
		if (Directory.Exists(text2))
		{
			if (!overwrite)
			{
				throw new McpToolException("Plugin directory already exists: " + folderName + ". Set overwrite=true to replace it.");
			}
			Directory.Delete(text2, recursive: true);
		}
		Update(job, delegate(InstallJob state)
		{
			state.ProgressPercent = 70;
			state.Message = "Installing package.";
		});
		Directory.CreateDirectory(PluginsDirectory);
		CopyDirectory(text, text2);
		_installer.EnsureConfigFileEntry(text2);
		Update(job, delegate(InstallJob state)
		{
			state.PluginId = folderName;
			state.PluginName = folderName;
			state.ProgressPercent = 100;
			state.Message = "Installation completed.";
		});
	}

	private static void CopyDirectory(string sourceDirectory, string destinationDirectory)
	{
		Directory.CreateDirectory(destinationDirectory);
		string[] files = Directory.GetFiles(sourceDirectory);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(destinationDirectory, Path.GetFileName(text)), overwrite: true);
		}
		files = Directory.GetDirectories(sourceDirectory);
		foreach (string text2 in files)
		{
			CopyDirectory(text2, Path.Combine(destinationDirectory, Path.GetFileName(text2)));
		}
	}

	private static void TryDeleteDirectory(string? path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		try
		{
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void TryDeleteFile(string? path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	private void Update(InstallJob job, Action<InstallJob> mutate)
	{
		lock (_gate)
		{
			mutate(job);
			job.UpdatedAt = DateTimeOffset.Now;
		}
	}

	private McpInstallJobSnapshot Snapshot(InstallJob job)
	{
		return new McpInstallJobSnapshot(job.Id, job.Status, job.ProgressPercent, job.Message, job.PluginId, job.PluginName, job.CaptchaUrl, job.Error, job.StartedAt, job.UpdatedAt);
	}

	private static bool IsTerminal(string status)
	{
		switch (status)
		{
		case "succeeded":
		case "failed":
		case "cancelled":
			return true;
		default:
			return false;
		}
	}
}
