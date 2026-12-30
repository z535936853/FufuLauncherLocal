using System;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;

namespace FufuLauncher.Services;

public class ThemeSelectorService : IThemeSelectorService
{
	private const string SettingsKey = "AppBackgroundRequestedTheme";

	private readonly ILocalSettingsService _localSettingsService;

	public ElementTheme Theme { get; set; }

	public ThemeSelectorService(ILocalSettingsService localSettingsService)
	{
		_localSettingsService = localSettingsService;
	}

	public async Task InitializeAsync()
	{
		Theme = await LoadThemeFromSettingsAsync();
		await Task.CompletedTask;
		try
		{
			object obj = await _localSettingsService.ReadSettingAsync("AppThemeColor");
			if (obj != null)
			{
				string text = obj.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					ThemeHelper.ApplyThemeColor(text);
				}
			}
		}
		catch
		{
		}
	}

	public async Task SetThemeAsync(ElementTheme theme)
	{
		Theme = theme;
		await SetRequestedThemeAsync();
		await SaveThemeInSettingsAsync(Theme);
	}

	public async Task SetRequestedThemeAsync()
	{
		UIElement uIElement = App.MainWindow?.Content;
		if (uIElement is FrameworkElement rootElement)
		{
			Panel rootPanel = rootElement as Panel;
			if ((object)rootPanel != null && rootElement.ActualWidth > 0.0 && rootElement.ActualHeight > 0.0)
			{
				try
				{
					RenderTargetBitmap rtb = new RenderTargetBitmap();
					await rtb.RenderAsync(rootElement);
					Image image = new Image
					{
						Source = rtb,
						Stretch = Stretch.None,
						HorizontalAlignment = HorizontalAlignment.Left,
						VerticalAlignment = VerticalAlignment.Top,
						IsHitTestVisible = false,
						Width = rootElement.ActualWidth,
						Height = rootElement.ActualHeight
					};
					ImageFadeInHelper.SetIsFadeInEnabled(image, value: false);
					Canvas.SetZIndex(image, 10000);
					rootPanel.Children.Add(image);
					rootElement.RequestedTheme = Theme;
					TitleBarHelper.UpdateTitleBar(Theme);
					Storyboard storyboard = new Storyboard();
					DoubleAnimation doubleAnimation = new DoubleAnimation
					{
						From = 1.0,
						To = 0.0,
						Duration = new Duration(TimeSpan.FromMilliseconds(400.0)),
						EasingFunction = new SineEase
						{
							EasingMode = EasingMode.EaseInOut
						}
					};
					Storyboard.SetTarget(doubleAnimation, image);
					Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
					storyboard.Children.Add(doubleAnimation);
					storyboard.Completed += delegate
					{
						rootPanel.Children.Remove(image);
					};
					storyboard.Begin();
				}
				catch
				{
					rootElement.RequestedTheme = Theme;
					TitleBarHelper.UpdateTitleBar(Theme);
				}
			}
			else
			{
				rootElement.RequestedTheme = Theme;
				TitleBarHelper.UpdateTitleBar(Theme);
			}
		}
		await Task.CompletedTask;
	}

	private async Task<ElementTheme> LoadThemeFromSettingsAsync()
	{
		object obj = await _localSettingsService.ReadSettingAsync("AppBackgroundRequestedTheme");
		if (obj != null && Enum.TryParse<ElementTheme>(obj.ToString(), out var result))
		{
			return result;
		}
		return ElementTheme.Default;
	}

	private async Task SaveThemeInSettingsAsync(ElementTheme theme)
	{
		await _localSettingsService.SaveSettingAsync("AppBackgroundRequestedTheme", theme.ToString());
	}
}
