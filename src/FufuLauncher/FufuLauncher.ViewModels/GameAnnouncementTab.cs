using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FufuLauncher.Models.GameAnnouncement;

namespace FufuLauncher.ViewModels;

public sealed class GameAnnouncementTab : ObservableObject
{
	public string Header { get; }

	public IReadOnlyList<GameAnnouncement> AllItems { get; }

	public ObservableCollection<GameAnnouncement> Items { get; } = new ObservableCollection<GameAnnouncement>();

	public GameAnnouncementTab(string header, IReadOnlyList<GameAnnouncement> allItems)
	{
		Header = header;
		AllItems = allItems;
	}
}
