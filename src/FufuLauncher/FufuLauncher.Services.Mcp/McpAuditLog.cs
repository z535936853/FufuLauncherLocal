using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Mcp;

public sealed class McpAuditLog
{
	public const int MaxEntries = 200;

	public const int ArchiveBatch = 100;

	private const long MaxArchiveFileBytes = 2097152L;

	private const string ArchiveFileName = "mcp-audit.log";

	private const string ArchiveHeader = "# timestamp | result | kind | action | remote | duration | detail";

	private readonly object _gate = new object();

	private readonly List<McpAuditEntry> _entries = new List<McpAuditEntry>();

	private readonly string _archiveDirectory;

	private bool _enabled = true;

	private int _connections;

	private int _calls;

	private int _failures;

	private int _archivedCount;

	public string ArchiveDirectory => _archiveDirectory;

	public bool IsEnabled
	{
		get
		{
			lock (_gate)
			{
				return _enabled;
			}
		}
	}

	public int ArchivedCount
	{
		get
		{
			lock (_gate)
			{
				return _archivedCount;
			}
		}
	}

	public event EventHandler? Changed;

	public McpAuditLog()
	{
		_archiveDirectory = Path.Combine(AppPaths.RootDir, "Logs");
	}

	public void SetEnabled(bool enabled)
	{
		bool flag;
		lock (_gate)
		{
			flag = _enabled != enabled;
			_enabled = enabled;
		}
		if (flag)
		{
			this.Changed?.Invoke(this, EventArgs.Empty);
		}
	}

	public void Record(McpAuditKind kind, string remoteAddress, string action, bool success, int durationMs, string? detail = null)
	{
		lock (_gate)
		{
			if (!_enabled)
			{
				return;
			}
			_entries.Add(new McpAuditEntry(DateTimeOffset.Now, remoteAddress, kind, action, success, durationMs, detail));
			if (kind == McpAuditKind.Connection)
			{
				if (success)
				{
					_connections++;
				}
			}
			else
			{
				_calls++;
			}
			if (!success)
			{
				_failures++;
			}
			if (_entries.Count > 300)
			{
				int count = _entries.Count - 200;
				List<McpAuditEntry> range = _entries.GetRange(0, count);
				_entries.RemoveRange(0, count);
				ArchiveLocked(range);
			}
		}
		this.Changed?.Invoke(this, EventArgs.Empty);
	}

	public IReadOnlyList<McpAuditEntry> Snapshot(int maximum = 100)
	{
		lock (_gate)
		{
			int num = Math.Max(0, _entries.Count - maximum);
			List<McpAuditEntry> list = new List<McpAuditEntry>(_entries.Count - num);
			for (int num2 = _entries.Count - 1; num2 >= num; num2--)
			{
				list.Add(_entries[num2]);
			}
			return list;
		}
	}

	public (int Connections, int Calls, int Failures) GetCounters()
	{
		lock (_gate)
		{
			return (Connections: _connections, Calls: _calls, Failures: _failures);
		}
	}

	public void Clear()
	{
		lock (_gate)
		{
			if (_entries.Count == 0 && _connections == 0 && _calls == 0 && _failures == 0)
			{
				return;
			}
			_entries.Clear();
			_connections = 0;
			_calls = 0;
			_failures = 0;
		}
		this.Changed?.Invoke(this, EventArgs.Empty);
	}

	private void ArchiveLocked(IReadOnlyList<McpAuditEntry> entries)
	{
		if (entries.Count == 0)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(_archiveDirectory);
			string text = Path.Combine(_archiveDirectory, "mcp-audit.log");
			if (File.Exists(text) && new FileInfo(text).Length >= 2097152)
			{
				string destFileName = Path.Combine(_archiveDirectory, $"mcp-audit-{DateTime.Now:yyyyMMdd-HHmmss}.log");
				File.Move(text, destFileName, overwrite: true);
			}
			bool flag = !File.Exists(text);
			using StreamWriter streamWriter = new StreamWriter(text, append: true, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			if (flag)
			{
				streamWriter.WriteLine("# timestamp | result | kind | action | remote | duration | detail");
			}
			foreach (McpAuditEntry entry in entries)
			{
				streamWriter.WriteLine(FormatLine(entry));
			}
			_archivedCount += entries.Count;
		}
		catch (Exception)
		{
		}
	}

	private static string FormatLine(McpAuditEntry entry)
	{
		string value = entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
		string value2 = (entry.Success ? "OK" : "FAIL");
		string value3 = ((entry.Kind == McpAuditKind.Connection) ? "conn" : "tool");
		string value4 = ((entry.Kind == McpAuditKind.ToolCall) ? $"{entry.DurationMs}ms" : "-");
		string value5 = (string.IsNullOrWhiteSpace(entry.Detail) ? string.Empty : entry.Detail.Replace('\r', ' ').Replace('\n', ' '));
		return $"{value} | {value2,-4} | {value3,-4} | {entry.Action,-20} | {entry.RemoteAddress,-15} | {value4,-8} | {value5}";
	}
}
