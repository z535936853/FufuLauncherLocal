using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Views;

internal sealed class CutsceneChapterRow : ObservableObject
{
	private bool _isExpanded;

	private Visibility _releaseVisibility = Visibility.Collapsed;

	private Visibility _countVisibility = Visibility.Collapsed;

	private bool _showMediaActions;

	public CutsceneChapter Chapter { get; }

	public IReadOnlyList<CutsceneResourceRow> Rows { get; }

	public string Title => Chapter.Title;

	public string TypeLabel => Chapter.Label;

	public string ReleaseLabel
	{
		get
		{
			Version releaseVersion = Chapter.ReleaseVersion;
			if ((object)releaseVersion == null)
			{
				return string.Empty;
			}
			return "v" + releaseVersion.ToString(2);
		}
	}

	public Visibility ReleaseVisibility => _releaseVisibility;

	public Visibility CountVisibility => _countVisibility;

	public Visibility ExportChapterVisibility
	{
		get
		{
			if (!_showMediaActions || !Rows.Any((CutsceneResourceRow row) => row.IsVideo && row.IsInstalled))
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string SizeLabel => CutsceneResourcesWindow.FormatSize(Rows.Sum((CutsceneResourceRow row) => row.AssetSize));

	public string CountText => Rows.Count.ToString();

	public string CountLabel => string.Format(((Rows.Count == 1) ? "Cutscene_ChapterClipCountSingle" : "Cutscene_ChapterClipCount").GetLocalized(), Rows.Count);

	public bool CanToggle => Rows.Any((CutsceneResourceRow row) => row.CanToggle);

	public string? ProtectionHint
	{
		get
		{
			if (!CanToggle)
			{
				return string.Join("\n", Rows.Select((CutsceneResourceRow row) => row.ProtectionHint).Distinct());
			}
			return null;
		}
	}

	public Visibility RowsVisibility
	{
		get
		{
			if (!_isExpanded)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string ExpandChevronGlyph
	{
		get
		{
			if (!_isExpanded)
			{
				return "\uf2b0";
			}
			return "\uf2a3";
		}
	}

	public bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			if (SetProperty(ref _isExpanded, value, "IsExpanded"))
			{
				OnPropertyChanged("RowsVisibility");
				OnPropertyChanged("ExpandChevronGlyph");
			}
		}
	}

	public bool? IsKept => GetKeepState(Rows);

	public CutsceneChapterRow(CutsceneChapter chapter, CutsceneResourceRow[] rows)
	{
		Chapter = chapter;
		Rows = rows;
		base._002Ector();
	}

	public void SetDisplayOptions(bool showRelease, bool showCount, bool showMediaActions)
	{
		SetProperty(ref _releaseVisibility, (!showRelease || (object)Chapter.ReleaseVersion == null) ? Visibility.Collapsed : Visibility.Visible, "ReleaseVisibility");
		SetProperty(ref _countVisibility, (!showCount) ? Visibility.Collapsed : Visibility.Visible, "CountVisibility");
		SetProperty(ref _showMediaActions, showMediaActions, "ExportChapterVisibility");
	}

	public void RefreshSelection()
	{
		OnPropertyChanged("IsKept");
		OnPropertyChanged("CanToggle");
		OnPropertyChanged("ProtectionHint");
	}

	public static bool? GetKeepState(IReadOnlyList<CutsceneResourceRow> items)
	{
		int num = items.Count((CutsceneResourceRow item) => item.IsKept);
		if (num != 0)
		{
			if (num != items.Count)
			{
				return null;
			}
			return true;
		}
		return false;
	}
}
