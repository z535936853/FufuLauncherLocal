using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace FufuLauncher.Views;

internal static class PluginDllConflictDialog
{
	internal static async Task<bool> ShowAsync(IReadOnlyList<PluginDllConflict> conflicts)
	{
		XamlRoot xamlRoot = App.MainWindow?.Content?.XamlRoot;
		if ((object)xamlRoot == null)
		{
			return false;
		}
		List<PluginDllConflict> remaining = conflicts.Select((PluginDllConflict conflict) => new PluginDllConflict(conflict.DllName, conflict.Candidates.ToList())).ToList();
		StackPanel panel = new StackPanel
		{
			Spacing = 12.0,
			MinWidth = 520.0
		};
		TextBlock status = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			Visibility = Visibility.Collapsed,
			Foreground = GetBrush("SystemFillColorCriticalBrush", Colors.Red)
		};
		Rebuild();
		var (flag, contentDialogResult) = await ShowWithRetryAsync(new ContentDialog
		{
			Title = "PluginDllConflict_Title".GetLocalized(),
			Content = new ScrollViewer
			{
				Content = panel,
				MaxHeight = 460.0,
				HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
				VerticalScrollBarVisibility = ScrollBarVisibility.Auto
			},
			PrimaryButtonText = "PluginPage_OpenPluginFolderBtn".GetLocalized(),
			CloseButtonText = "CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = xamlRoot,
			Resources = { [(object)"ContentDialogMaxWidth"] = 760.0 }
		});
		if (flag && contentDialogResult == ContentDialogResult.Primary)
		{
			OpenFolder(LightweightPluginService.PluginsDir);
		}
		return flag;
		void DeleteCandidate(PluginDllConflict conflict, PluginDllCandidate candidate)
		{
			if (!PluginInjectionGuard.TryRemovePlugin(candidate.FilePath, out string errorMessage))
			{
				status.Text = string.Format("PluginDllConflict_DeleteFailedFormat".GetLocalized(), errorMessage);
				status.Visibility = Visibility.Visible;
			}
			else
			{
				status.Visibility = Visibility.Collapsed;
				int num = remaining.IndexOf(conflict);
				if (num >= 0)
				{
					List<PluginDllCandidate> list = remaining[num].Candidates.Where((PluginDllCandidate item) => (object)item != candidate).ToList();
					if (list.Count < 2)
					{
						remaining.RemoveAt(num);
					}
					else
					{
						remaining[num] = new PluginDllConflict(conflict.DllName, list);
					}
					Rebuild();
				}
			}
		}
		void Rebuild()
		{
			panel.Children.Clear();
			panel.Children.Add(new TextBlock
			{
				Text = "PluginDllConflict_Message".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			});
			if (remaining.Count == 0)
			{
				panel.Children.Add(new TextBlock
				{
					Text = "PluginDllConflict_Resolved".GetLocalized(),
					TextWrapping = TextWrapping.Wrap,
					Foreground = GetBrush("SystemFillColorSuccessBrush", Colors.Green)
				});
			}
			else
			{
				foreach (PluginDllConflict item in remaining)
				{
					panel.Children.Add(BuildConflictCard(item, DeleteCandidate));
				}
				panel.Children.Add(new TextBlock
				{
					Text = "PluginDllConflict_Hint".GetLocalized(),
					FontSize = 12.0,
					Opacity = 0.75,
					TextWrapping = TextWrapping.Wrap
				});
			}
			panel.Children.Add(status);
		}
	}

	private static Border BuildConflictCard(PluginDllConflict conflict, Action<PluginDllConflict, PluginDllCandidate> onDelete)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = string.Format("PluginDllConflict_DllNameFormat".GetLocalized(), conflict.DllName),
			FontWeight = FontWeights.SemiBold,
			TextWrapping = TextWrapping.Wrap
		});
		for (int i = 0; i < conflict.Candidates.Count; i++)
		{
			stackPanel.Children.Add(BuildCandidateRow(conflict, conflict.Candidates[i], i == 0, onDelete));
		}
		return new Border
		{
			Padding = new Thickness(12.0),
			CornerRadius = new CornerRadius(6.0),
			Background = GetBrush("CardBackgroundFillColorDefaultBrush", Colors.Transparent),
			Child = stackPanel
		};
	}

	private static Grid BuildCandidateRow(PluginDllConflict conflict, PluginDllCandidate candidate, bool isNewest, Action<PluginDllConflict, PluginDllCandidate> onDelete)
	{
		Brush brush = GetBrush(isNewest ? "SystemFillColorSuccessBrush" : "SystemFillColorCriticalBrush", isNewest ? Colors.Green : Colors.Red);
		Grid obj = new Grid
		{
			ColumnSpacing = 12.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = GridLength.Auto
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		TextBlock item = new TextBlock
		{
			Text = (isNewest ? "PluginDllConflict_NewestBadge" : "PluginDllConflict_OlderBadge").GetLocalized(),
			Foreground = brush,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		obj.Children.Add(item);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = candidate.FilePath,
			Foreground = brush,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = candidate.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"),
			FontSize = 12.0,
			Opacity = 0.7
		});
		Grid.SetColumn(stackPanel, 1);
		obj.Children.Add(stackPanel);
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel2.Children.Add(BuildLocateButton(candidate));
		stackPanel2.Children.Add(BuildDeleteButton(conflict, candidate, onDelete));
		Grid.SetColumn(stackPanel2, 2);
		obj.Children.Add(stackPanel2);
		return obj;
	}

	private static Button BuildLocateButton(PluginDllCandidate candidate)
	{
		Button button = new Button();
		button.Content = "PluginDllConflict_LocateBtn".GetLocalized();
		button.VerticalAlignment = VerticalAlignment.Center;
		button.Click += delegate
		{
			RevealInExplorer(candidate.FilePath);
		};
		return button;
	}

	private static Button BuildDeleteButton(PluginDllConflict conflict, PluginDllCandidate candidate, Action<PluginDllConflict, PluginDllCandidate> onDelete)
	{
		Button obj = new Button
		{
			Content = "PluginDllConflict_DeleteBtn".GetLocalized(),
			VerticalAlignment = VerticalAlignment.Center
		};
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			Padding = new Thickness(10.0),
			MaxWidth = 320.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "PluginDllConflict_DeleteConfirm".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			FontSize = 12.0
		});
		Button button = new Button
		{
			Content = "PluginDllConflict_ConfirmDeleteBtn".GetLocalized(),
			Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 200, 50, 50)),
			Foreground = new SolidColorBrush(Colors.White),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			FontSize = 12.0
		};
		stackPanel.Children.Add(button);
		Flyout flyout = new Flyout
		{
			Content = stackPanel
		};
		obj.Flyout = flyout;
		button.Click += delegate
		{
			flyout.Hide();
			onDelete(conflict, candidate);
		};
		return obj;
	}

	private static async Task<(bool Shown, ContentDialogResult Result)> ShowWithRetryAsync(ContentDialog dialog)
	{
		try
		{
			return (Shown: true, Result: await dialog.ShowAsync());
		}
		catch (COMException)
		{
			await Task.Delay(300);
			try
			{
				return (Shown: true, Result: await dialog.ShowAsync());
			}
			catch (Exception)
			{
				return (Shown: false, Result: ContentDialogResult.None);
			}
		}
	}

	private static void RevealInExplorer(string filePath)
	{
		try
		{
			Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + filePath + "\"")
			{
				UseShellExecute = true
			});
		}
		catch (Exception)
		{
		}
	}

	private static void OpenFolder(string folderPath)
	{
		try
		{
			Process.Start(new ProcessStartInfo(folderPath)
			{
				UseShellExecute = true
			});
		}
		catch (Exception)
		{
		}
	}

	private static Brush GetBrush(string key, Color fallback)
	{
		try
		{
			if (Application.Current.Resources.TryGetValue(key, out var value) && value is Brush result)
			{
				return result;
			}
		}
		catch (Exception)
		{
		}
		return new SolidColorBrush(fallback);
	}
}
