using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.Miyoushe;

namespace FufuLauncher.Services.Miyoushe;

public sealed class CommunityLibrary(string path)
{
	private sealed record LibraryData(List<CommunityPost> Bookmarks, List<CommunityPost> History);

	private List<CommunityPost> _bookmarks = new List<CommunityPost>();

	private List<CommunityPost> _history = new List<CommunityPost>();

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private bool _loadFailed;

	public IReadOnlyList<CommunityPost> Bookmarks => _bookmarks.ToArray();

	public IReadOnlyList<CommunityPost> History => _history.ToArray();

	public bool Contains(string id)
	{
		return _bookmarks.Any((CommunityPost p) => p.Id == id);
	}

	public async Task LoadAsync(CancellationToken ct)
	{
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			await using FileStream file = File.OpenRead(path);
			LibraryData libraryData = await JsonSerializer.DeserializeAsync<LibraryData>((Stream)file, (JsonSerializerOptions?)null, ct);
			_bookmarks = libraryData?.Bookmarks ?? new List<CommunityPost>();
			_history = libraryData?.History ?? new List<CommunityPost>();
			_loadFailed = false;
		}
		catch (Exception ex) when (((ex is IOException || ex is JsonException) ? 1 : 0) != 0)
		{
			_loadFailed = true;
			throw;
		}
	}

	public Task ToggleAsync(CommunityPost post, CancellationToken ct)
	{
		return UpdateAsync(delegate
		{
			if (Contains(post.Id))
			{
				_bookmarks.RemoveAll((CommunityPost p) => p.Id == post.Id);
			}
			else
			{
				_bookmarks.Insert(0, post with
				{
					Raw = default(JsonElement)
				});
			}
		}, ct);
	}

	public Task VisitAsync(CommunityPost post, CancellationToken ct)
	{
		return UpdateAsync(delegate
		{
			_history.RemoveAll((CommunityPost p) => p.Id == post.Id);
			_history.Insert(0, post with
			{
				Raw = default(JsonElement)
			});
			if (_history.Count > 200)
			{
				_history.RemoveRange(200, _history.Count - 200);
			}
		}, ct);
	}

	private async Task UpdateAsync(Action update, CancellationToken ct)
	{
		await _gate.WaitAsync(ct);
		List<CommunityPost> previousBookmarks = _bookmarks.ToList();
		List<CommunityPost> previousHistory = _history.ToList();
		try
		{
			if (_loadFailed)
			{
				throw new IOException("Miyoushe_LibraryLoadFailedIO".GetLocalized());
			}
			update();
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			string temp = path + ".tmp";
			await using (FileStream file = File.Create(temp))
			{
				await JsonSerializer.SerializeAsync((Stream)file, new LibraryData(_bookmarks, _history), (JsonSerializerOptions?)null, ct);
			}
			File.Move(temp, path, overwrite: true);
		}
		catch
		{
			_bookmarks = previousBookmarks;
			_history = previousHistory;
			throw;
		}
		finally
		{
			_gate.Release();
		}
	}
}
