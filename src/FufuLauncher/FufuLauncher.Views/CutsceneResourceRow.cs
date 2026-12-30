using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Helpers;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services.GameServer;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Views;

internal sealed class CutsceneResourceRow : ObservableObject
{
	private readonly Action _onSelectionChanged;

	private bool _isKept;

	private readonly string[] _linkedVideoTitles = Array.Empty<string>();

	private bool _showMediaActions;

	public CutsceneAsset? Video { get; }

	public CutsceneAudioAsset? Audio { get; }

	public bool IsVideo => (object)Video != null;

	public bool IsAudio => (object)Audio != null;

	public IReadOnlyList<CutsceneChapter> Chapters { get; }

	public string Name => Video?.Name ?? Audio.RelativePath;

	public string? AudioLanguageFolder => Audio?.LanguageFolder;

	public bool IsInstalled => Video?.IsInstalled ?? Audio.IsInstalled;

	public bool IsStubbedLocked => Video?.IsStubbedLocked ?? Audio.IsStubbedLocked;

	public long AssetSize => Video?.Asset.AssetSize ?? Audio.Asset.AssetSize;

	public long DiskBytes => Video?.DiskBytes ?? Audio.DiskBytes;

	public long DownloadBytes => Video?.DownloadBytes ?? Audio.DownloadBytes;

	public bool CanRemove => Video?.CanRemove ?? Audio.CanRemove;

	public bool CanToggle
	{
		get
		{
			if (!CanRemove && IsInstalled)
			{
				return RemoveUnusedTraveler;
			}
			return true;
		}
	}

	public string? ProtectionHint
	{
		get
		{
			if (!CanToggle)
			{
				return $"Cutscene_Protection_{Video?.RemovalProtection ?? Audio.RemovalProtection}".GetLocalized();
			}
			return null;
		}
	}

	public bool RemoveUnusedTraveler { get; private set; }

	public bool IsRemovalPending
	{
		get
		{
			if (IsInstalled)
			{
				return !IsKept;
			}
			return false;
		}
	}

	public bool IsDownloadPending
	{
		get
		{
			if (!IsInstalled)
			{
				return IsKept;
			}
			return false;
		}
	}

	public Visibility LocalActionsVisibility
	{
		get
		{
			if (!_showMediaActions || !IsVideo || !IsInstalled)
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public string KindTagText
	{
		get
		{
			if (!IsVideo)
			{
				return Audio.LanguageKey.GetLocalized();
			}
			return "Cutscene_KindVideo".GetLocalized();
		}
	}

	public string KindGlyph
	{
		get
		{
			if (!IsVideo)
			{
				return "\ueb42";
			}
			return "\uf84c";
		}
	}

	public string DisplayName
	{
		get
		{
			if ((object)Video == null)
			{
				return (Audio.IsQuestVoice ? "Cutscene_QuestAudioItemTitle" : "Cutscene_AudioItemTitle").GetLocalized();
			}
			CutsceneName metadata = Video.Metadata;
			if ((object)metadata == null)
			{
				return Path.GetFileNameWithoutExtension(Video.Name);
			}
			string text = CutsceneNames.Localize(metadata.Titles);
			CutsceneTraveler? traveler = Video.Traveler;
			if (traveler.HasValue)
			{
				CutsceneTraveler valueOrDefault = traveler.GetValueOrDefault();
				return text + " · " + valueOrDefault.DisplayName();
			}
			return text;
		}
	}

	public string SizeLabel => CutsceneResourcesWindow.FormatSize(AssetSize);

	public string SearchText => $"{Name} {DisplayName} {string.Join(" ", _linkedVideoTitles)}";

	public string StateLabel
	{
		get
		{
			string localized = (IsRemovalPending ? "Cutscene_PendingRemoval" : (IsDownloadPending ? "Cutscene_PendingDownload" : (IsStubbedLocked ? "Cutscene_StubbedLocked" : ((!IsInstalled) ? "Cutscene_NotInstalled" : "Cutscene_Installed")))).GetLocalized();
			localized = ProtectionHint ?? localized;
			CutsceneAudioAsset audio = Audio;
			if ((object)audio == null)
			{
				return localized;
			}
			List<string> list = new List<string> { localized };
			if (audio.IsSharedAcrossChapters)
			{
				list.Add(string.Format("Cutscene_SharedChaptersBadge".GetLocalized(), audio.LinkedChapters.Count));
			}
			if (_linkedVideoTitles.Length != 0)
			{
				string text = string.Join(" · ", _linkedVideoTitles.Take(2));
				if (_linkedVideoTitles.Length > 2)
				{
					text += $" (+{_linkedVideoTitles.Length - 2})";
				}
				list.Add(string.Format("Cutscene_TraceChainVideos".GetLocalized(), text));
			}
			return string.Join(" · ", list);
		}
	}

	public bool IsKept
	{
		get
		{
			return _isKept;
		}
		set
		{
			if (CanToggle && SetProperty(ref _isKept, value, "IsKept"))
			{
				if (value && RemoveUnusedTraveler)
				{
					RemoveUnusedTraveler = false;
					OnPropertyChanged("CanToggle");
					OnPropertyChanged("ProtectionHint");
				}
				OnPropertyChanged("StateLabel");
				_onSelectionChanged();
			}
		}
	}

	public CutsceneResourceRow(CutsceneAsset video, Action onSelectionChanged)
	{
		Video = video;
		Chapters = new global::_003C_003Ez__ReadOnlySingleElementList<CutsceneChapter>(video.Chapter);
		_isKept = video.IsInstalled;
		_onSelectionChanged = onSelectionChanged;
	}

	public CutsceneResourceRow(CutsceneAudioAsset audio, CutsceneNameCatalog names, Action onSelectionChanged)
	{
		Audio = audio;
		Chapters = audio.LinkedChapters;
		_linkedVideoTitles = (from scene in audio.LinkedVideoNames.Select(names.FindByFilename).OfType<CutsceneName>()
			select CutsceneNames.Localize(scene.Titles)).Distinct<string>(StringComparer.CurrentCultureIgnoreCase).ToArray();
		_isKept = audio.IsInstalled;
		_onSelectionChanged = onSelectionChanged;
	}

	public void SetMediaActionsVisibility(bool show)
	{
		SetProperty(ref _showMediaActions, show, "LocalActionsVisibility");
	}

	public void SetTravelerRemoval(CutsceneTraveler? traveler)
	{
		if (!IsVideo)
		{
			return;
		}
		if (!traveler.HasValue || Video.Traveler != traveler)
		{
			if (RemoveUnusedTraveler)
			{
				IsKept = true;
			}
		}
		else if (IsInstalled && !IsRemovalPending)
		{
			RemoveUnusedTraveler = true;
			OnPropertyChanged("CanToggle");
			OnPropertyChanged("ProtectionHint");
			IsKept = false;
		}
	}

	public void QueueRemovalIfAllowed()
	{
		if (IsInstalled && CanRemove && IsKept)
		{
			IsKept = false;
		}
	}
}
