using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace FufuLauncher.ViewModels;

public sealed class DcAbyssSection : INotifyPropertyChanged
{
	private int _selectedVersionIndex = -1;

	private int _selectedTeamFilterIndex = -1;

	private int _subView;

	private string _rankSort = "use";

	private string _headline = string.Empty;

	private string _tips = string.Empty;

	private string _teamCountText = string.Empty;

	private string _teamMoreText = string.Empty;

	private bool _hasMoreTeams;

	private bool _showRestartDistribution;

	private bool _hasMovers;

	public bool IsStygian { get; init; }

	public bool ShowClearTime { get; init; }

	public List<DcOption> RankSortOptions { get; init; } = new List<DcOption>();

	public ObservableCollection<DcKpiTile> Kpis { get; } = new ObservableCollection<DcKpiTile>();

	public ObservableCollection<DcTierGroup> Tiers { get; } = new ObservableCollection<DcTierGroup>();

	public ObservableCollection<DcRankRow> Ranks { get; } = new ObservableCollection<DcRankRow>();

	public ObservableCollection<DcTeamCard> Teams { get; } = new ObservableCollection<DcTeamCard>();

	public ObservableCollection<DcMoverRow> Risers { get; } = new ObservableCollection<DcMoverRow>();

	public ObservableCollection<DcMoverRow> Fallers { get; } = new ObservableCollection<DcMoverRow>();

	public ObservableCollection<DcBar> RestartDistribution { get; } = new ObservableCollection<DcBar>();

	public ObservableCollection<DcOption> Versions { get; } = new ObservableCollection<DcOption>();

	public ObservableCollection<DcOption> TeamFilters { get; } = new ObservableCollection<DcOption>();

	public List<DcTeamCard> AllTeams { get; } = new List<DcTeamCard>();

	public int TeamShown { get; set; }

	public string? LoadedVersion { get; set; }

	public string? LoadedTeamFilter { get; set; }

	public int SelectedVersionIndex
	{
		get
		{
			return _selectedVersionIndex;
		}
		set
		{
			if (_selectedVersionIndex != value)
			{
				_selectedVersionIndex = value;
				Raise("SelectedVersionIndex");
			}
		}
	}

	public int SelectedTeamFilterIndex
	{
		get
		{
			return _selectedTeamFilterIndex;
		}
		set
		{
			if (_selectedTeamFilterIndex != value)
			{
				_selectedTeamFilterIndex = value;
				Raise("SelectedTeamFilterIndex");
			}
		}
	}

	public bool ShowTier => _subView == 0;

	public bool ShowRank => _subView == 1;

	public bool ShowTeam => _subView == 2;

	public string RankSort
	{
		get
		{
			return _rankSort;
		}
		set
		{
			if (!(_rankSort == value))
			{
				_rankSort = value;
				Raise("RankSort");
			}
		}
	}

	public string Headline
	{
		get
		{
			return _headline;
		}
		set
		{
			if (!(_headline == value))
			{
				_headline = value;
				Raise("Headline");
			}
		}
	}

	public string Tips
	{
		get
		{
			return _tips;
		}
		set
		{
			if (!(_tips == value))
			{
				_tips = value;
				Raise("Tips");
				Raise("HasTips");
			}
		}
	}

	public bool HasTips => !string.IsNullOrEmpty(_tips);

	public string TeamCountText
	{
		get
		{
			return _teamCountText;
		}
		set
		{
			if (!(_teamCountText == value))
			{
				_teamCountText = value;
				Raise("TeamCountText");
			}
		}
	}

	public string TeamMoreText
	{
		get
		{
			return _teamMoreText;
		}
		set
		{
			if (!(_teamMoreText == value))
			{
				_teamMoreText = value;
				Raise("TeamMoreText");
			}
		}
	}

	public bool HasMoreTeams
	{
		get
		{
			return _hasMoreTeams;
		}
		set
		{
			if (_hasMoreTeams != value)
			{
				_hasMoreTeams = value;
				Raise("HasMoreTeams");
			}
		}
	}

	public bool ShowRestartDistribution
	{
		get
		{
			return _showRestartDistribution;
		}
		set
		{
			if (_showRestartDistribution != value)
			{
				_showRestartDistribution = value;
				Raise("ShowRestartDistribution");
			}
		}
	}

	public bool HasMovers
	{
		get
		{
			return _hasMovers;
		}
		set
		{
			if (_hasMovers != value)
			{
				_hasMovers = value;
				Raise("HasMovers");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public void SetSubView(int subView)
	{
		if (_subView != subView)
		{
			_subView = subView;
			Raise("ShowTier");
			Raise("ShowRank");
			Raise("ShowTeam");
		}
	}

	private void Raise([CallerMemberName] string? name = null)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
