using System;
using System.Collections.ObjectModel;
using System.Linq;
using FufuLauncher.ViewModels;
using Windows.System;

namespace FufuLauncher.Helpers;

public static class VirtualKeyCatalog
{
	public static ObservableCollection<VirtualKeyOption> Keys { get; } = new ObservableCollection<VirtualKeyOption>(from key in Enum.GetValues<VirtualKey>()
		where key != VirtualKey.None
		select new VirtualKeyOption
		{
			KeyCode = (int)key,
			KeyName = key.ToString()
		} into key
		group key by key.KeyCode into @group
		select @group.First() into key
		orderby key.KeyCode
		select key);

	public static ObservableCollection<VirtualKeyOption> CreateQuickFpsOptions()
	{
		ObservableCollection<VirtualKeyOption> observableCollection = new ObservableCollection<VirtualKeyOption>
		{
			new VirtualKeyOption
			{
				KeyCode = 0,
				KeyName = "QuickFpsUnbound".GetLocalized()
			}
		};
		foreach (VirtualKeyOption key in Keys)
		{
			observableCollection.Add(key);
		}
		return observableCollection;
	}
}
