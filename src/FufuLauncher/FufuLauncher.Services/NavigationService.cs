using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Contracts.ViewModels;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using FufuLauncher.Views;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace FufuLauncher.Services;

public class NavigationService : INavigationService
{
	private static readonly Dictionary<string, Type> Pages = new Dictionary<string, Type>
	{
		[typeof(MainViewModel).FullName] = typeof(MainPage),
		[typeof(SettingsViewModel).FullName] = typeof(SettingsPage),
		[typeof(GameSettingsViewModel).FullName] = typeof(GameSettingsPage)
	};

	private object? _lastParameterUsed;

	private Frame? _frame;

	public Frame? Frame
	{
		get
		{
			if (_frame == null)
			{
				_frame = App.MainWindow.Content as Frame;
				RegisterFrameEvents();
			}
			return _frame;
		}
		set
		{
			UnregisterFrameEvents();
			_frame = value;
			RegisterFrameEvents();
		}
	}

	[MemberNotNullWhen(true, new string[] { "Frame", "_frame" })]
	public bool CanGoBack
	{
		[MemberNotNullWhen(true, new string[] { "Frame", "_frame" })]
		get
		{
			if (Frame != null)
			{
				return Frame.CanGoBack;
			}
			return false;
		}
	}

	public event NavigatedEventHandler? Navigated;

	private void RegisterFrameEvents()
	{
		if (_frame != null)
		{
			_frame.Navigated += OnNavigated;
		}
	}

	private void UnregisterFrameEvents()
	{
		if (_frame != null)
		{
			_frame.Navigated -= OnNavigated;
		}
	}

	public bool GoBack()
	{
		if (CanGoBack)
		{
			object? pageViewModel = _frame.GetPageViewModel();
			_frame.GoBack();
			if (pageViewModel is INavigationAware navigationAware)
			{
				navigationAware.OnNavigatedFrom();
			}
			return true;
		}
		return false;
	}

	public bool NavigateTo(string pageKey, object? parameter = null, bool clearNavigation = false)
	{
		if (!Pages.TryGetValue(pageKey, out Type value))
		{
			throw new ArgumentException("Page not found: " + pageKey);
		}
		if (_frame != null && (_frame.Content?.GetType() != value || (parameter != null && !parameter.Equals(_lastParameterUsed))))
		{
			_frame.Tag = clearNavigation;
			object pageViewModel = _frame.GetPageViewModel();
			bool num = _frame.Navigate(value, parameter);
			if (num)
			{
				_lastParameterUsed = parameter;
				if (pageViewModel is INavigationAware navigationAware)
				{
					navigationAware.OnNavigatedFrom();
				}
			}
			return num;
		}
		return false;
	}

	private void OnNavigated(object sender, NavigationEventArgs e)
	{
		if (sender is Frame frame)
		{
			if ((bool)frame.Tag)
			{
				frame.BackStack.Clear();
			}
			if (frame.GetPageViewModel() is INavigationAware navigationAware)
			{
				navigationAware.OnNavigatedTo(e.Parameter);
			}
			this.Navigated?.Invoke(sender, e);
		}
	}
}
