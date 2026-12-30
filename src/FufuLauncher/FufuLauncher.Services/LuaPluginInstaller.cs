using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MoonSharp.Interpreter;

namespace FufuLauncher.Services;

public class LuaPluginInstaller
{
	private readonly PluginStoreService _storeService;

	private string _pluginsDir;

	private string? _expectedFileHash;

	private string? _expectedLuaHash;

	private string? _dlToken;

	private string? _accessToken;

	private string? _pluginId;

	private string? _downloadUrl;

	private readonly HashSet<string> _downloadedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private readonly HashSet<string> _temporaryArchives = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private Exception? _installFailure;

	private PluginArchiveExtractor _archiveExtractor = new PluginArchiveExtractor();

	private readonly SemaphoreSlim _scriptGate = new SemaphoreSlim(1, 1);

	public static DispatcherQueue? UIDispatcher { get; set; }

	public static XamlRoot? MainXamlRoot { get; set; }

	public List<string> CollectedLogs { get; } = new List<string>();

	public event Action<DownloadProgressInfo>? ProgressChanged;

	public event Action<string>? LogReceived;

	private void RegisterFileOperationHandlers(Table table, CancellationToken cancellationToken)
	{
		table["move_file"] = (Action<string, string>)delegate(string source, string dest)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(source, "move_file source");
			string text2 = SanitizePath(dest, "move_file destination");
			if (!File.Exists(text))
			{
				LogMessage("Move failed: source file not found: " + text);
			}
			else
			{
				string rawPath;
				if (Directory.Exists(text2))
				{
					rawPath = Path.Combine(text2, Path.GetFileName(text));
					rawPath = SanitizePath(rawPath, "move_file final destination");
				}
				else
				{
					rawPath = text2;
					string directoryName = Path.GetDirectoryName(rawPath);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
				}
				LogMessage("Moving file: " + text + " -> " + rawPath);
				if (File.Exists(rawPath))
				{
					File.Delete(rawPath);
				}
				File.Move(text, rawPath);
				LogMessage("File move complete");
			}
		};
		table["move_files"] = (Action<DynValue, string>)delegate(DynValue sources, string destDir)
		{
			cancellationToken.ThrowIfCancellationRequested();
			List<string> list = TableToStringList(sources, "move_files");
			string text = SanitizePath(destDir, "move_files destination");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			LogMessage($"Batch moving {list.Count} files to: {text}");
			foreach (string item in list)
			{
				string text2 = SanitizePath(item, "move_files source");
				if (!File.Exists(text2))
				{
					LogMessage("  skipping missing file: " + text2);
				}
				else
				{
					string rawPath = Path.Combine(text, Path.GetFileName(text2));
					rawPath = SanitizePath(rawPath, "move_files dest");
					if (File.Exists(rawPath))
					{
						File.Delete(rawPath);
					}
					File.Move(text2, rawPath);
					LogMessage("  moved: " + Path.GetFileName(text2));
				}
			}
			LogMessage("Batch move complete");
		};
		table["copy_file"] = (Action<string, string>)delegate(string source, string dest)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(source, "copy_file source");
			string text2 = SanitizePath(dest, "copy_file destination");
			if (!File.Exists(text))
			{
				LogMessage("Copy failed: source file not found: " + text);
			}
			else
			{
				string rawPath;
				if (Directory.Exists(text2))
				{
					rawPath = Path.Combine(text2, Path.GetFileName(text));
					rawPath = SanitizePath(rawPath, "copy_file final destination");
				}
				else
				{
					rawPath = text2;
					string directoryName = Path.GetDirectoryName(rawPath);
					if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
				}
				LogMessage("Copying file: " + text + " -> " + rawPath);
				File.Copy(text, rawPath, overwrite: true);
				LogMessage("File copy complete");
			}
		};
		table["copy_files"] = (Action<DynValue, string>)delegate(DynValue sources, string destDir)
		{
			cancellationToken.ThrowIfCancellationRequested();
			List<string> list = TableToStringList(sources, "copy_files");
			string text = SanitizePath(destDir, "copy_files destination");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			LogMessage($"Batch copying {list.Count} files to: {text}");
			foreach (string item2 in list)
			{
				string text2 = SanitizePath(item2, "copy_files source");
				if (!File.Exists(text2))
				{
					LogMessage("  skipping missing file: " + text2);
				}
				else
				{
					string rawPath = Path.Combine(text, Path.GetFileName(text2));
					rawPath = SanitizePath(rawPath, "copy_files dest");
					File.Copy(text2, rawPath, overwrite: true);
					LogMessage("  copied: " + Path.GetFileName(text2));
				}
			}
			LogMessage("Batch copy complete");
		};
		table["rename"] = (Action<string, string>)delegate(string oldPath, string newName)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(oldPath, "rename source");
			string path = SanitizeName(newName, "rename");
			string? directoryName = Path.GetDirectoryName(text);
			if (string.IsNullOrEmpty(directoryName))
			{
				throw new InvalidOperationException("Cannot rename root plugins directory.");
			}
			string rawPath = Path.Combine(directoryName, path);
			rawPath = SanitizePath(rawPath, "rename destination");
			bool flag = Directory.Exists(text);
			bool flag2 = File.Exists(text);
			if (!flag && !flag2)
			{
				LogMessage("Rename failed: path not found: " + text);
			}
			else if (flag)
			{
				LogMessage("Renaming directory: " + text + " -> " + rawPath);
				if (Directory.Exists(rawPath))
				{
					LogMessage("  target directory already exists, merging or overwriting...");
				}
				Directory.Move(text, rawPath);
				LogMessage("Directory rename complete");
			}
			else
			{
				LogMessage("Renaming file: " + text + " -> " + rawPath);
				if (File.Exists(rawPath))
				{
					File.Delete(rawPath);
				}
				File.Move(text, rawPath);
				LogMessage("File rename complete");
			}
		};
	}

	private static List<string> TableToStringList(DynValue tableValue, string operation)
	{
		List<string> list = new List<string>();
		if (tableValue.Type != DataType.Table)
		{
			throw new InvalidOperationException("'" + operation + "' expects a table (array) of strings.");
		}
		Table table = tableValue.Table;
		int num = (table.Get(0).IsNil() ? 1 : 0);
		while (true)
		{
			DynValue dynValue = table.Get(num);
			if (dynValue.IsNil())
			{
				break;
			}
			if (dynValue.Type != DataType.String)
			{
				throw new InvalidOperationException("'" + operation + "' expects all table entries to be strings.");
			}
			list.Add(dynValue.String);
			num++;
		}
		if (list.Count == 0)
		{
			throw new InvalidOperationException("'" + operation + "' expects a non-empty table.");
		}
		return list;
	}

	private void RegisterGlobalHandlers(Script script)
	{
		script.Globals["tostring"] = (Func<DynValue, string>)delegate(DynValue value)
		{
			if (value.IsNil())
			{
				return "nil";
			}
			if (value.Type == DataType.String)
			{
				return value.String ?? "";
			}
			if (value.Type == DataType.Number)
			{
				return value.Number.ToString(CultureInfo.InvariantCulture);
			}
			if (value.Type == DataType.Boolean)
			{
				if (!value.Boolean)
				{
					return "false";
				}
				return "true";
			}
			if (value.Type == DataType.Function)
			{
				return "(function)";
			}
			if (value.Type == DataType.Table)
			{
				return "(table)";
			}
			if (value.Type == DataType.UserData)
			{
				return "(userdata)";
			}
			return (value.Type == DataType.Thread) ? "(thread)" : (value.ToPrintString() ?? "");
		};
		script.Globals["print"] = (Action<DynValue>)delegate(DynValue value)
		{
			string text = (value.IsNil() ? "nil" : ((value.Type == DataType.String) ? value.String : value.ToPrintString()));
			LogMessage("[Lua print] " + text);
		};
		script.Globals["pcall"] = (Func<DynValue, DynValue>)delegate(DynValue fn)
		{
			if (fn.IsNil() || fn.Type != DataType.Function)
			{
				return DynValue.True;
			}
			try
			{
				script.Call(fn);
			}
			catch (Exception ex)
			{
				string text;
				try
				{
					text = ((!(ex is InterpreterException ex2)) ? ((!(ex is TargetInvocationException { InnerException: not null } ex3)) ? (ex.Message ?? ex.GetType().Name) : (ex3.InnerException.Message ?? ex3.InnerException.GetType().Name)) : (ex2.Message ?? ex2.GetType().Name));
				}
				catch
				{
					text = "Unknown error";
				}
				LogMessage("pcall caught: " + text);
			}
			return DynValue.True;
		};
	}

	private void RegisterFileInfoHandlers(Script script, Table table, CancellationToken cancellationToken)
	{
		table["get_file_info"] = (Func<string, DynValue>)delegate(string path)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "get_file_info");
			LogMessage("Get file info: " + text);
			Table table2 = new Table(script);
			bool flag = File.Exists(text) || Directory.Exists(text);
			table2["exists"] = DynValue.NewBoolean(flag);
			if (!flag)
			{
				table2["size"] = DynValue.NewNumber(0.0);
				table2["last_modified"] = DynValue.NewString("");
				table2["is_directory"] = DynValue.NewBoolean(v: false);
				table2["hash"] = DynValue.NewString("");
				return DynValue.NewTable(table2);
			}
			bool flag2 = Directory.Exists(text);
			table2["is_directory"] = DynValue.NewBoolean(flag2);
			if (flag2)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				table2["size"] = DynValue.NewNumber(0.0);
				table2["last_modified"] = DynValue.NewString(directoryInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"));
				table2["hash"] = DynValue.NewString("");
			}
			else
			{
				FileInfo fileInfo = new FileInfo(text);
				table2["size"] = DynValue.NewNumber(fileInfo.Length);
				table2["last_modified"] = DynValue.NewString(fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"));
				try
				{
					string str = PluginVerifier.ComputeFileSha256(text);
					table2["hash"] = DynValue.NewString(str);
				}
				catch
				{
					table2["hash"] = DynValue.NewString("");
				}
			}
			return DynValue.NewTable(table2);
		};
		table["compare_files"] = (Func<string, string, DynValue>)delegate(string path1, string path2)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path1, "compare_files path1");
			string text2 = SanitizePath(path2, "compare_files path2");
			LogMessage("Compare files: " + text + " <-> " + text2);
			Table table2 = new Table(script);
			bool flag = File.Exists(text);
			bool flag2 = File.Exists(text2);
			if (!flag || !flag2)
			{
				table2["same"] = DynValue.NewBoolean(v: false);
				table2["same_size"] = DynValue.NewBoolean(v: false);
				table2["same_hash"] = DynValue.NewBoolean(v: false);
				table2["size1"] = DynValue.NewNumber(flag ? new FileInfo(text).Length : (-1));
				table2["size2"] = DynValue.NewNumber(flag2 ? new FileInfo(text2).Length : (-1));
				table2["hash1"] = DynValue.NewString(flag ? PluginVerifier.ComputeFileSha256(text) : "");
				table2["hash2"] = DynValue.NewString(flag2 ? PluginVerifier.ComputeFileSha256(text2) : "");
				return DynValue.NewTable(table2);
			}
			FileInfo fileInfo = new FileInfo(text);
			FileInfo fileInfo2 = new FileInfo(text2);
			bool flag3 = fileInfo.Length == fileInfo2.Length;
			table2["same_size"] = DynValue.NewBoolean(flag3);
			table2["size1"] = DynValue.NewNumber(fileInfo.Length);
			table2["size2"] = DynValue.NewNumber(fileInfo2.Length);
			string text3;
			string text4;
			try
			{
				text3 = PluginVerifier.ComputeFileSha256(text);
				text4 = PluginVerifier.ComputeFileSha256(text2);
			}
			catch
			{
				text3 = "";
				text4 = "";
			}
			table2["hash1"] = DynValue.NewString(text3);
			table2["hash2"] = DynValue.NewString(text4);
			bool flag4 = string.Equals(text3, text4, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text3);
			table2["same_hash"] = DynValue.NewBoolean(flag4);
			table2["same"] = DynValue.NewBoolean(flag3 && flag4);
			LogMessage($"Compare result: same_size={flag3}, same_hash={flag4}");
			return DynValue.NewTable(table2);
		};
		table["get_file_hash"] = (Func<DynValue, DynValue, string>)delegate(DynValue pathArg, DynValue algoArg)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string rawPath = (pathArg.IsNil() ? "" : pathArg.String);
			string text = (algoArg.IsNil() ? "" : algoArg.String);
			string text2 = SanitizePath(rawPath, "get_file_hash");
			string text3 = (string.IsNullOrWhiteSpace(text) ? "sha256" : text.ToLowerInvariant().Trim());
			LogMessage("Compute file hash [" + text3 + "]: " + text2);
			if (!File.Exists(text2))
			{
				LogMessage("File not found: " + text2);
				return "";
			}
			using FileStream source = File.OpenRead(text2);
			string text4 = PluginVerifier.BytesToHex(text3 switch
			{
				"md5" => MD5.HashData(source), 
				"sha1" => SHA1.HashData(source), 
				_ => SHA256.HashData(source), 
			});
			LogMessage("Hash: " + text4);
			return text4;
		};
		table["list_files"] = (Func<string, string, DynValue>)delegate(string dir, string pattern)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(dir, "list_files");
			LogMessage("List files: " + text + (string.IsNullOrEmpty(pattern) ? "" : (" (pattern: " + pattern + ")")));
			Table table2 = new Table(script);
			if (!Directory.Exists(text))
			{
				LogMessage("Directory not found: " + text);
				return DynValue.NewTable(table2);
			}
			string[] files = Directory.GetFiles(text, "*", SearchOption.TopDirectoryOnly);
			int num = 1;
			string[] array = files;
			foreach (string text2 in array)
			{
				string fileName = Path.GetFileName(text2);
				if (string.IsNullOrEmpty(pattern) || WildcardMatch(fileName, pattern))
				{
					table2[num] = DynValue.NewString(text2);
					num++;
				}
			}
			LogMessage($"Found {num - 1} files");
			return DynValue.NewTable(table2);
		};
		table["file_exists"] = (Func<string, bool>)delegate(string path)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "file_exists");
			bool flag = File.Exists(text);
			LogMessage($"Check file exists: {text} = {flag}");
			return flag;
		};
		table["dir_exists"] = (Func<string, bool>)delegate(string path)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "dir_exists");
			bool flag = Directory.Exists(text);
			LogMessage($"Check directory exists: {text} = {flag}");
			return flag;
		};
	}

	private void RegisterInstallHandlers(Script script, Table table, CancellationToken cancellationToken)
	{
		table["download"] = (Action<string, string>)delegate(string url, string path)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "download");
			LogMessage("Download: " + url + " -> " + text);
			try
			{
				_storeService.DownloadFileAsync(url, text, new Progress<DownloadProgressInfo>(delegate(DownloadProgressInfo p)
				{
					ReportProgress(5.0 + p.Percent * 70.0 / 100.0, p.StatusText, p.BytesDownloaded, p.TotalBytes, p.SpeedBytesPerSecond);
				}), _expectedFileHash, _dlToken, _accessToken, cancellationToken).GetAwaiter().GetResult();
				_downloadedFiles.Add(text);
			}
			catch (Exception ex)
			{
				LogMessage("Download failed: " + ex.Message);
				throw;
			}
		};
		table["download_plugin"] = (Func<string, DynValue>)delegate(string pluginId)
		{
			cancellationToken.ThrowIfCancellationRequested();
			Table table2 = new Table(script)
			{
				["success"] = DynValue.NewBoolean(v: false),
				["error"] = DynValue.NewString("")
			};
			try
			{
				if (string.IsNullOrWhiteSpace(pluginId))
				{
					table2["error"] = DynValue.NewString("plugin_id is required");
					return DynValue.NewTable(table2);
				}
				if (pluginId.Contains("..") || pluginId.Contains('/') || pluginId.Contains('\\') || pluginId.Contains(':') || pluginId.Contains('*') || pluginId.Contains('?') || pluginId.Contains('"') || pluginId.Contains('<') || pluginId.Contains('>') || pluginId.Contains('|'))
				{
					table2["error"] = DynValue.NewString("plugin_id contains invalid characters");
					return DynValue.NewTable(table2);
				}
				string rawPath = Path.Combine(_pluginsDir, pluginId);
				rawPath = SanitizePath(rawPath, "download_plugin");
				if (!Directory.Exists(rawPath))
				{
					Directory.CreateDirectory(rawPath);
				}
				string text = ((pluginId == _pluginId && !string.IsNullOrWhiteSpace(_downloadUrl)) ? _downloadUrl : ApiEndpoints.GetPluginFileDownloadUrl(pluginId));
				string rawPath2 = Path.Combine(rawPath, "package.zip");
				rawPath2 = SanitizePath(rawPath2, "download_plugin zip");
				LogMessage($"One-click plugin download [{pluginId}]: {text} -> {rawPath2}");
				ReportProgress(5.0, string.Format("PluginStoreDownloading".GetLocalized(), 0), 0L, -1L, 0L);
				try
				{
					_storeService.DownloadFileAsync(text, rawPath2, new Progress<DownloadProgressInfo>(delegate(DownloadProgressInfo p)
					{
						ReportProgress(5.0 + p.Percent * 70.0 / 100.0, p.StatusText, p.BytesDownloaded, p.TotalBytes, p.SpeedBytesPerSecond);
					}), _expectedFileHash, _dlToken, _accessToken, cancellationToken).GetAwaiter().GetResult();
					_downloadedFiles.Add(rawPath2);
				}
				catch (Exception ex)
				{
					_installFailure = ex;
					LogMessage("Plugin download failed: " + ex.Message);
					try
					{
						if (File.Exists(rawPath2))
						{
							File.Delete(rawPath2);
						}
					}
					catch
					{
					}
					table2["error"] = DynValue.NewString(ex.Message);
					return DynValue.NewTable(table2);
				}
				LogMessage("Plugin archive downloaded, extracting...");
				ReportProgress(75.0, "PluginStoreExtracting".GetLocalized(), 0L, -1L, 0L);
				try
				{
					ExtractPluginArchive(rawPath2, rawPath, null, cancellationToken);
					LogMessage("Extraction complete");
				}
				catch (Exception ex2)
				{
					_installFailure = ex2;
					LogMessage("Extraction failed: " + ex2.Message);
					table2["error"] = DynValue.NewString("Extract failed: " + ex2.Message);
					return DynValue.NewTable(table2);
				}
				try
				{
					if (File.Exists(rawPath2))
					{
						File.Delete(rawPath2);
					}
					LogMessage("Cleaned up temporary archive file");
				}
				catch (Exception ex3)
				{
					LogMessage("Failed to clean up archive file: " + ex3.Message);
				}
				ReportProgress(90.0, "PluginStoreWritingConfig".GetLocalized(), 0L, -1L, 0L);
				EnsureConfigFileEntry(rawPath);
				ReportProgress(100.0, "PluginStoreInstallComplete".GetLocalized(), 0L, -1L, 0L);
				LogMessage("Plugin [" + pluginId + "] downloaded and installed");
				table2["success"] = DynValue.NewBoolean(v: true);
				return DynValue.NewTable(table2);
			}
			catch (Exception ex4)
			{
				_installFailure = ex4;
				LogMessage("download_plugin error: " + ex4.Message);
				table2["error"] = DynValue.NewString(ex4.Message);
				return DynValue.NewTable(table2);
			}
		};
		table["extract"] = (Action<string, string>)delegate(string zipPath, string destDir)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(zipPath, "extract source");
			string text2 = SanitizePath(destDir, "extract destination");
			LogMessage("Extract: " + text + " -> " + text2);
			if (!File.Exists(text))
			{
				string message = "Archive file not found: " + text;
				LogMessage(message);
				throw new FileNotFoundException(message);
			}
			try
			{
				ExtractPluginArchive(text, text2, null, cancellationToken);
				LogMessage("Extraction complete");
			}
			catch (Exception ex)
			{
				_installFailure = ex;
				LogMessage("Extraction failed: " + ex.Message);
				throw;
			}
		};
		table["create_dir"] = (Action<string>)delegate(string path)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "create_dir");
			LogMessage("Create directory: " + text);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
		};
		table["delete"] = (Action<string>)delegate(string path)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "delete");
			LogMessage("Delete: " + text);
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			else if (Directory.Exists(text))
			{
				Directory.Delete(text, recursive: true);
			}
		};
		table["get_plugins_dir"] = (Func<string>)(() => _pluginsDir);
		table["extract_files"] = (Action<string, DynValue, string>)delegate(string zipPath, DynValue patterns, string destDir)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(zipPath, "extract_files source");
			string text2 = SanitizePath(destDir, "extract_files destination");
			List<string> patternList = TableToStringList(patterns, "extract_files");
			LogMessage("Extract with patterns: " + text + " -> " + text2);
			LogMessage("  filter patterns: " + string.Join(", ", patternList));
			int value = ExtractPluginArchive(text, text2, (string path) => patternList.Any((string pattern) => WildcardMatch(path, pattern) || WildcardMatch(Path.GetFileName(path), pattern)), cancellationToken);
			LogMessage($"Pattern extraction complete, extracted {value} files");
		};
	}

	private int ExtractPluginArchive(string path, string destination, Func<string, bool>? include, CancellationToken cancellationToken)
	{
		if (_downloadedFiles.Contains(path))
		{
			_temporaryArchives.Add(path);
		}
		try
		{
			return _archiveExtractor.ExtractAsync(path, destination, include, cancellationToken).GetAwaiter().GetResult();
		}
		catch (Exception installFailure)
		{
			_installFailure = installFailure;
			throw;
		}
	}

	private void RegisterSystemHandlers(Script script, Table sysTable)
	{
		sysTable["get_gpu"] = (Func<DynValue>)delegate
		{
			GpuInfo gpuInfo = SystemEnvironmentHelper.GetGpuInfo();
			return DynValue.NewTable(new Table(script)
			{
				["name"] = DynValue.NewString(gpuInfo.Name),
				["vendor"] = DynValue.NewString(gpuInfo.Vendor),
				["family"] = DynValue.NewString(gpuInfo.Family),
				["series"] = DynValue.NewString(gpuInfo.Series),
				["raw"] = DynValue.NewString(gpuInfo.Name)
			});
		};
		sysTable["gpu_matches"] = (Func<DynValue, bool>)delegate(DynValue rule)
		{
			try
			{
				GpuInfo gpuInfo = SystemEnvironmentHelper.GetGpuInfo();
				if (rule.IsNil() || rule.Type != DataType.Table)
				{
					return true;
				}
				Dictionary<string, string> dictionary = TableToDict(rule, "gpu_matches");
				if (dictionary.Count == 0)
				{
					return true;
				}
				return MatchesGpuRule(gpuInfo, dictionary);
			}
			catch (Exception ex)
			{
				LogMessage("gpu_matches failed: " + ex.Message);
				return false;
			}
		};
		sysTable["gpu_matches_any"] = (Func<DynValue, bool>)delegate(DynValue rules)
		{
			try
			{
				GpuInfo gpuInfo = SystemEnvironmentHelper.GetGpuInfo();
				if (rules.IsNil() || rules.Type != DataType.Table)
				{
					return true;
				}
				bool flag = false;
				foreach (TablePair pair in rules.Table.Pairs)
				{
					DynValue value = pair.Value;
					if (!value.IsNil() && value.Type == DataType.Table)
					{
						flag = true;
						Dictionary<string, string> rule = TableToDict(value, "gpu_matches_any rule");
						if (MatchesGpuRule(gpuInfo, rule))
						{
							return true;
						}
					}
				}
				return !flag;
			}
			catch (Exception ex)
			{
				LogMessage("gpu_matches_any failed: " + ex.Message);
				return false;
			}
		};
		sysTable["get_cpu"] = (Func<DynValue>)(() => DynValue.NewTable(new Table(script) { ["name"] = DynValue.NewString(SystemEnvironmentHelper.GetCpuName()) }));
		sysTable["get_memory"] = (Func<DynValue>)(() => DynValue.NewTable(new Table(script) { ["total_gb"] = DynValue.NewNumber(SystemEnvironmentHelper.GetTotalMemoryGB()) }));
		sysTable["get_os"] = (Func<DynValue>)(() => DynValue.NewTable(new Table(script) { ["version"] = DynValue.NewString(SystemEnvironmentHelper.GetOsVersion()) }));
	}

	private static Dictionary<string, string> TableToDict(DynValue tableValue, string operation)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		if (tableValue.IsNil())
		{
			return dictionary;
		}
		if (tableValue.Type != DataType.Table)
		{
			throw new InvalidOperationException("'" + operation + "' expects a table of string key/value pairs.");
		}
		foreach (TablePair pair in tableValue.Table.Pairs)
		{
			DynValue key = pair.Key;
			if (key.Type != DataType.String)
			{
				continue;
			}
			DynValue value = pair.Value;
			if (!value.IsNil())
			{
				string text = ((value.Type != DataType.String) ? value.ToString() : value.String);
				if (text != null)
				{
					dictionary[key.String] = text;
				}
			}
		}
		return dictionary;
	}

	private static bool MatchesGpuRule(GpuInfo info, IReadOnlyDictionary<string, string> rule)
	{
		if (rule == null || rule.Count == 0)
		{
			return true;
		}
		if (rule.TryGetValue("vendor", out string value) && !string.IsNullOrEmpty(value) && !string.Equals(info.Vendor, value, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (rule.TryGetValue("family", out string value2) && !string.IsNullOrEmpty(value2))
		{
			bool flag = !string.IsNullOrEmpty(info.Family) && !string.Equals(info.Family, "Unknown", StringComparison.OrdinalIgnoreCase) && string.Equals(info.Family, value2, StringComparison.OrdinalIgnoreCase);
			if (!flag)
			{
				flag = info.Name != null && info.Name.Contains(value2, StringComparison.OrdinalIgnoreCase);
			}
			if (!flag)
			{
				return false;
			}
		}
		if (rule.TryGetValue("series", out string value3) && !string.IsNullOrEmpty(value3))
		{
			bool flag2 = !string.IsNullOrEmpty(info.Series) && string.Equals(info.Series, value3, StringComparison.OrdinalIgnoreCase);
			if (!flag2)
			{
				flag2 = info.Name != null && info.Name.Contains(value3, StringComparison.OrdinalIgnoreCase);
			}
			if (!flag2)
			{
				return false;
			}
		}
		if (rule.TryGetValue("name", out string value4) && !string.IsNullOrEmpty(value4) && (info.Name == null || !info.Name.Contains(value4, StringComparison.OrdinalIgnoreCase)))
		{
			return false;
		}
		return true;
	}

	private void RegisterUiHandlers(Table table)
	{
		table["show_notification"] = (Action<string, string, string, int>)delegate(string title, string message, string typeStr, int duration)
		{
			LogMessage($"Notification: [{typeStr}] {title} - {message}");
			NotificationType type = typeStr?.ToLowerInvariant() switch
			{
				"success" => NotificationType.Success, 
				"warning" => NotificationType.Warning, 
				"error" => NotificationType.Error, 
				_ => NotificationType.Information, 
			};
			if (duration <= 0)
			{
				duration = 5000;
			}
			WeakReferenceMessenger.Default.Send(new NotificationMessage(title, message, type, duration));
		};
		table["show_dialog"] = (Func<string, string, string, string, string, string>)delegate(string title, string content, string primaryText, string secondaryText, string closeText)
		{
			LogMessage("Dialog: " + title);
			DispatcherQueue uIDispatcher = UIDispatcher;
			XamlRoot xamlRoot = MainXamlRoot;
			if (uIDispatcher == null)
			{
				LogMessage("Dialog failed: UI dispatcher not initialized");
				return "none";
			}
			TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
			uIDispatcher.TryEnqueue(async delegate
			{
				try
				{
					ContentDialog contentDialog = new ContentDialog
					{
						Title = title,
						Content = content,
						XamlRoot = xamlRoot,
						DefaultButton = ContentDialogButton.Primary
					};
					if (!string.IsNullOrEmpty(primaryText))
					{
						contentDialog.PrimaryButtonText = primaryText;
					}
					if (!string.IsNullOrEmpty(secondaryText))
					{
						contentDialog.SecondaryButtonText = secondaryText;
					}
					if (!string.IsNullOrEmpty(closeText))
					{
						contentDialog.CloseButtonText = closeText;
					}
					else
					{
						contentDialog.CloseButtonText = "PluginStoreDialogClose".GetLocalized();
					}
					ContentDialogResult contentDialogResult = await contentDialog.ShowAsync();
					tcs.TrySetResult(contentDialogResult.ToString().ToLowerInvariant());
				}
				catch (Exception)
				{
					tcs.TrySetResult("error");
				}
			});
			try
			{
				return tcs.Task.GetAwaiter().GetResult();
			}
			catch (Exception)
			{
				return "error";
			}
		};
	}

	private static async Task<string?> RequestArchivePasswordAsync(string archiveName, bool retry, CancellationToken cancellationToken)
	{
		DispatcherQueue dispatcher = UIDispatcher;
		if (dispatcher == null || MainXamlRoot == null)
		{
			throw new PluginArchivePasswordException("PluginStoreArchivePasswordUnavailable".GetLocalized());
		}
		TaskCompletionSource<string?> completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
		ContentDialog dialog = null;
		using (cancellationToken.Register(delegate
		{
			completion.TrySetCanceled(cancellationToken);
			dispatcher.TryEnqueue(delegate
			{
				dialog?.Hide();
			});
		}))
		{
			if (!dispatcher.TryEnqueue(async delegate
			{
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				try
				{
					PasswordBox passwordBox = new PasswordBox
					{
						PlaceholderText = "PluginStoreArchivePasswordPlaceholder".GetLocalized(),
						MinWidth = 300.0
					};
					StackPanel stackPanel = new StackPanel
					{
						Spacing = 12.0
					};
					stackPanel.Children.Add(new TextBlock
					{
						Text = string.Format((retry ? "PluginStoreArchivePasswordRetry" : "PluginStoreArchivePasswordPrompt").GetLocalized(), archiveName),
						TextWrapping = TextWrapping.Wrap
					});
					stackPanel.Children.Add(passwordBox);
					dialog = new ContentDialog
					{
						Title = "PluginStoreArchivePasswordTitle".GetLocalized(),
						Content = stackPanel,
						PrimaryButtonText = "PluginStoreArchivePasswordExtract".GetLocalized(),
						CloseButtonText = "PluginStoreArchivePasswordCancel".GetLocalized(),
						DefaultButton = ContentDialogButton.Primary,
						XamlRoot = MainXamlRoot
					};
					ContentDialogResult contentDialogResult = await dialog.ShowAsync();
					completion.TrySetResult((contentDialogResult == ContentDialogResult.Primary) ? passwordBox.Password : null);
				}
				catch (Exception exception)
				{
					completion.TrySetException(exception);
				}
			}))
			{
				throw new PluginArchivePasswordException("PluginStoreArchivePasswordUnavailable".GetLocalized());
			}
			return await completion.Task.ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private void RegisterUtilityHandlers(Table table, CancellationToken cancellationToken)
	{
		table["log"] = (Action<string>)delegate(string msg)
		{
			LogMessage(msg);
		};
		table["set_progress"] = (Action<int, string>)delegate(int percent, string status)
		{
			ReportProgress(Math.Clamp(percent, 0, 100), status, 0L, -1L, 0L);
		};
		table["write_config"] = (Action<string, DynValue>)delegate(string dir, DynValue value)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(dir, "write_config");
			LogMessage("Write config: " + text);
			string path = Path.Combine(text, "config.ini");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (value.Type == DataType.Table)
			{
				foreach (TablePair pair in value.Table.Pairs)
				{
					string value2 = pair.Key.String;
					Table table2 = pair.Value.Table;
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(2, 1, stringBuilder2);
					handler.AppendLiteral("[");
					handler.AppendFormatted(value2);
					handler.AppendLiteral("]");
					stringBuilder3.AppendLine(ref handler);
					foreach (TablePair pair2 in table2.Pairs)
					{
						string value3 = pair2.Key.String;
						string value4 = pair2.Value.String;
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(3, 2, stringBuilder2);
						handler.AppendFormatted(value3);
						handler.AppendLiteral(" = ");
						handler.AppendFormatted(value4);
						stringBuilder4.AppendLine(ref handler);
					}
					stringBuilder.AppendLine();
				}
			}
			File.WriteAllText(path, stringBuilder.ToString(), Encoding.UTF8);
			LogMessage("Config write complete");
		};
		table["verify_file_hash"] = (Func<string, string, bool>)delegate(string path, string expectedHash)
		{
			cancellationToken.ThrowIfCancellationRequested();
			string text = SanitizePath(path, "verify_file_hash");
			LogMessage("Verify file hash: " + text);
			try
			{
				PluginVerifier.VerifyFileHash(text, expectedHash, Path.GetFileName(text));
				LogMessage("File hash verified");
				return true;
			}
			catch (HashMismatchException ex)
			{
				LogMessage("File hash verification failed: " + ex.Message);
				return false;
			}
		};
	}

	public void EnsureConfigFileEntry(string pluginDir, string? dllFileName = null)
	{
		if (string.IsNullOrWhiteSpace(pluginDir) || !Directory.Exists(pluginDir))
		{
			return;
		}
		string path = Path.Combine(pluginDir, "config.ini");
		if (!File.Exists(path))
		{
			string text = ResolveDllFileName(pluginDir, dllFileName);
			if (!string.IsNullOrEmpty(text))
			{
				string contents = $"[General]\nName = {Path.GetFileName(pluginDir)}\nFile = {text}\n";
				File.WriteAllText(path, contents, Encoding.UTF8);
				LogMessage("Created config.ini with File = " + text);
			}
			return;
		}
		string[] array = File.ReadAllLines(path, Encoding.UTF8);
		bool flag = false;
		bool flag2 = false;
		int num = -1;
		for (int i = 0; i < array.Length; i++)
		{
			string text2 = array[i].Trim();
			if (text2.StartsWith("[") && text2.EndsWith("]"))
			{
				if (flag)
				{
					num = i;
					break;
				}
				flag = text2.Equals("[General]", StringComparison.OrdinalIgnoreCase);
			}
			else if (flag)
			{
				int num2 = text2.IndexOf('=');
				if (num2 > 0 && text2.Substring(0, num2).Trim().Equals("File", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(text2.Substring(num2 + 1).Trim()))
				{
					flag2 = true;
					break;
				}
			}
		}
		if (flag2)
		{
			return;
		}
		string text3 = ResolveDllFileName(pluginDir, dllFileName);
		if (!string.IsNullOrEmpty(text3))
		{
			List<string> list = new List<string>(array);
			string item = "File = " + text3;
			if (num > 0)
			{
				list.Insert(num, item);
			}
			else if (flag)
			{
				list.Add(item);
			}
			else
			{
				list.Insert(0, "[General]");
				list.Insert(1, item);
				list.Insert(2, "");
			}
			File.WriteAllLines(path, list, Encoding.UTF8);
			LogMessage("Filled in config.ini File = " + text3);
		}
	}

	private static string? ResolveDllFileName(string pluginDir, string? dllFileName)
	{
		if (!string.IsNullOrWhiteSpace(dllFileName))
		{
			return dllFileName;
		}
		string text = Directory.GetFiles(pluginDir, "*.dll", SearchOption.TopDirectoryOnly).FirstOrDefault((string f) => !f.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase));
		if (text == null)
		{
			return null;
		}
		return Path.GetFileName(text);
	}

	public LuaPluginInstaller(PluginStoreService storeService)
	{
		_storeService = storeService;
		_pluginsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
	}

	public void ClearCollectedLogs()
	{
		lock (CollectedLogs)
		{
			CollectedLogs.Clear();
		}
	}

	public void SaveLogsToFile(string filePath)
	{
		string directoryName = Path.GetDirectoryName(filePath);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		lock (CollectedLogs)
		{
			File.WriteAllLines(filePath, CollectedLogs, Encoding.UTF8);
		}
	}

	private void ReportProgress(double percent, string status, long bytesDownloaded = 0L, long totalBytes = -1L, long speed = 0L)
	{
		DownloadProgressInfo obj = new DownloadProgressInfo
		{
			Percent = percent,
			BytesDownloaded = bytesDownloaded,
			TotalBytes = totalBytes,
			SpeedBytesPerSecond = speed,
			StatusText = status
		};
		this.ProgressChanged?.Invoke(obj);
	}

	private static string FormatSize(long bytes)
	{
		if (bytes <= 0)
		{
			return "?";
		}
		if (bytes >= 1048576)
		{
			if (bytes >= 1073741824)
			{
				return $"{(double)bytes / 1073741824.0:F2} GB";
			}
			return $"{(double)bytes / 1048576.0:F1} MB";
		}
		if (bytes >= 1024)
		{
			return $"{(double)bytes / 1024.0:F1} KB";
		}
		return $"{bytes} B";
	}

	private static string FormatSpeed(long bytesPerSecond)
	{
		if (bytesPerSecond <= 0)
		{
			return "?";
		}
		if (bytesPerSecond < 1048576)
		{
			if (bytesPerSecond >= 1024)
			{
				return $"{(double)bytesPerSecond / 1024.0:F1} KB/s";
			}
			return $"{bytesPerSecond} B/s";
		}
		return $"{(double)bytesPerSecond / 1048576.0:F1} MB/s";
	}

	private void LogMessage(string message)
	{
		this.LogReceived?.Invoke(message);
		lock (CollectedLogs)
		{
			CollectedLogs.Add($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
		}
	}

	public async Task ExecuteUserScriptAsync(string luaScript, CancellationToken cancellationToken = default(CancellationToken))
	{
		ClearCollectedLogs();
		LogMessage("Start");
		LogMessage($"Script length: {luaScript.Length} chars");
		LogMessage("Sandbox directory: " + _pluginsDir);
		ReportProgress(0.0, "PluginInstaller_ExecutingScript".GetLocalized(), 0L, -1L, 0L);
		try
		{
			await ExecuteScriptAsync(luaScript, cancellationToken);
			LogMessage("No exception");
			ReportProgress(100.0, "PluginInstaller_ScriptCompleted".GetLocalized(), 0L, -1L, 0L);
		}
		catch (Exception ex)
		{
			LogMessage("Script test aborted: " + ex.Message);
			ReportProgress(100.0, "PluginInstaller_ScriptFailed".GetLocalized(), 0L, -1L, 0L);
			throw;
		}
	}

	public async Task ExecuteInstallScriptAsync(string luaScriptUrl, string? expectedLuaHash = null, string? expectedFileHash = null, CancellationToken cancellationToken = default(CancellationToken), string? dllFileName = null, string? pluginId = null, string? dlToken = null, string? accessToken = null, string? downloadUrl = null, string? archivePassword = null, string? archiveFileName = null)
	{
		await _scriptGate.WaitAsync(cancellationToken);
		try
		{
			_expectedLuaHash = expectedLuaHash;
			_expectedFileHash = expectedFileHash;
			_dlToken = dlToken;
			_accessToken = accessToken;
			_pluginId = pluginId;
			_downloadUrl = downloadUrl;
			_installFailure = null;
			_archiveExtractor = new PluginArchiveExtractor(archivePassword, (string fileName, bool retry, CancellationToken token) => RequestArchivePasswordAsync(string.IsNullOrWhiteSpace(archiveFileName) ? fileName : Path.GetFileName(archiveFileName), retry, token));
			ReportProgress(0.0, "PluginStoreScriptDownloading".GetLocalized(), 0L, -1L, 0L);
			LogMessage("Downloading Lua script from: " + luaScriptUrl);
			string luaScript = await _storeService.DownloadLuaScriptAsync(luaScriptUrl, expectedLuaHash, dlToken, accessToken);
			ReportProgress(3.0, "PluginStoreScriptScanning".GetLocalized(), 0L, -1L, 0L);
			LogMessage("Running Lua security validation...");
			SecurityValidationResult securityValidationResult = PluginVerifier.ValidateLuaSecurity(luaScript);
			if (!securityValidationResult.IsValid)
			{
				LogMessage("SECURITY BLOCK: " + securityValidationResult.Reason);
				throw new SecurityViolationException(securityValidationResult.Reason ?? "PluginStoreLuaSecurityFailed".GetLocalized());
			}
			LogMessage("Lua security scan passed.");
			ReportProgress(5.0, "PluginStoreScriptExecuting".GetLocalized(), 0L, -1L, 0L);
			LogMessage("Executing Lua install script...");
			await ExecuteScriptCoreAsync(luaScript, cancellationToken);
			if (!string.IsNullOrEmpty(pluginId))
			{
				string pluginDir = Path.Combine(_pluginsDir, pluginId);
				EnsureConfigFileEntry(pluginDir, dllFileName);
			}
		}
		finally
		{
			ResetInstallContext();
			_scriptGate.Release();
		}
	}

	public async Task ExecuteScriptAsync(string luaScript, CancellationToken cancellationToken = default(CancellationToken))
	{
		await _scriptGate.WaitAsync(cancellationToken);
		try
		{
			ResetInstallContext();
			_archiveExtractor = new PluginArchiveExtractor(null, RequestArchivePasswordAsync);
			await ExecuteScriptCoreAsync(luaScript, cancellationToken);
		}
		finally
		{
			ResetInstallContext();
			_scriptGate.Release();
		}
	}

	private void ResetInstallContext()
	{
		foreach (string temporaryArchive in _temporaryArchives)
		{
			try
			{
				if (File.Exists(temporaryArchive))
				{
					File.Delete(temporaryArchive);
				}
			}
			catch (Exception)
			{
			}
		}
		_temporaryArchives.Clear();
		_downloadedFiles.Clear();
		_expectedLuaHash = null;
		_expectedFileHash = null;
		_dlToken = null;
		_accessToken = null;
		_pluginId = null;
		_downloadUrl = null;
		_installFailure = null;
		_archiveExtractor = new PluginArchiveExtractor();
	}

	private async Task ExecuteScriptCoreAsync(string luaScript, CancellationToken cancellationToken)
	{
		await Task.Run(delegate
		{
			Script script = new Script(CoreModules.None);
			RegisterInstallApi(script, cancellationToken);
			try
			{
				script.DoString("\n                    ipairs = function(t)\n                        local i = 0\n                        return function()\n                            i = i + 1\n                            local v = t[i]\n                            if v ~= nil then\n                                return i, v\n                            end\n                        end, t, 0\n                    end\n                    pairs = function(t)\n                        return next, t, nil\n                    end\n                ");
			}
			catch (InterpreterException)
			{
			}
			try
			{
				script.DoString(luaScript);
				if (_installFailure != null)
				{
					ExceptionDispatchInfo.Capture(_installFailure).Throw();
				}
			}
			catch (InterpreterException ex2)
			{
				Exception ex3 = _installFailure ?? ex2;
				while (true)
				{
					bool flag = ex3.InnerException != null;
					if (flag)
					{
						bool flag2 = ((ex3 is OperationCanceledException || ex3 is CaptchaRequiredException || ex3 is PrivatePluginAccessException || ex3 is HashMismatchException || ex3 is SecurityViolationException || ex3 is PluginArchivePasswordException) ? true : false);
						flag = !flag2;
					}
					if (!flag)
					{
						break;
					}
					ex3 = ex3.InnerException;
				}
				if (ex3 is OperationCanceledException ex4)
				{
					LogMessage("Script execution cancelled");
					throw ex4;
				}
				if ((ex3 is CaptchaRequiredException || ex3 is PrivatePluginAccessException || ex3 is HashMismatchException || ex3 is SecurityViolationException || ex3 is PluginArchivePasswordException) ? true : false)
				{
					ExceptionDispatchInfo.Capture(ex3).Throw();
				}
				LogMessage("Lua script error: " + ex2.Message);
				throw new InvalidOperationException(string.Format("PluginStoreLuaScriptFailed".GetLocalized(), ex2.Message), ex2);
			}
		}, cancellationToken);
	}

	private void RegisterInstallApi(Script script, CancellationToken cancellationToken)
	{
		DynValue dynValue = DynValue.NewTable(script);
		Table table = dynValue.Table;
		RegisterInstallHandlers(script, table, cancellationToken);
		RegisterFileOperationHandlers(table, cancellationToken);
		RegisterFileInfoHandlers(script, table, cancellationToken);
		RegisterUtilityHandlers(table, cancellationToken);
		RegisterUiHandlers(table);
		RegisterGlobalHandlers(script);
		script.Globals["install"] = dynValue;
		DynValue dynValue2 = DynValue.NewTable(script);
		Table table2 = dynValue2.Table;
		RegisterSystemHandlers(script, table2);
		script.Globals["system"] = dynValue2;
	}

	private string SanitizePath(string rawPath, string operation)
	{
		if (string.IsNullOrWhiteSpace(rawPath))
		{
			throw new SecurityViolationException(string.Format("PluginStoreSecurityEmptyPath".GetLocalized(), operation));
		}
		if (rawPath.Contains(".."))
		{
			throw new SecurityViolationException(string.Format("PluginStorePathTraversal".GetLocalized()));
		}
		string fullPath;
		try
		{
			fullPath = Path.GetFullPath(rawPath);
		}
		catch (Exception ex)
		{
			throw new SecurityViolationException(string.Format("PluginStoreSecurityInvalidPath".GetLocalized(), operation, ex.Message));
		}
		string fullPath2 = Path.GetFullPath(_pluginsDir);
		if (!fullPath.Equals(fullPath2, StringComparison.OrdinalIgnoreCase) && !fullPath.StartsWith(Path.TrimEndingDirectorySeparator(fullPath2) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
		{
			throw new SecurityViolationException(string.Format("PluginStoreSecurityOutsideDir".GetLocalized(), operation));
		}
		return fullPath;
	}

	private static string SanitizeName(string name, string operation)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new SecurityViolationException(string.Format("PluginStoreSecurityEmptyPath".GetLocalized(), operation));
		}
		if (name.Contains("..") || name.Contains('/') || name.Contains('\\') || name.Contains(':') || name.Contains('*') || name.Contains('?') || name.Contains('"') || name.Contains('<') || name.Contains('>') || name.Contains('|'))
		{
			throw new SecurityViolationException(string.Format("PluginStorePathTraversal".GetLocalized()));
		}
		return name;
	}

	private static bool WildcardMatch(string input, string pattern)
	{
		if (string.IsNullOrEmpty(pattern))
		{
			return string.IsNullOrEmpty(input);
		}
		if (pattern.Length > 500)
		{
			throw new SecurityViolationException("Wildcard pattern too long.");
		}
		string pattern2 = "^" + Regex.Escape(pattern).Replace("\\*", ".*").Replace("\\?", ".") + "$";
		try
		{
			return Regex.IsMatch(input, pattern2, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(500.0));
		}
		catch (RegexMatchTimeoutException)
		{
			return false;
		}
	}
}
