using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class GameRoleSelector : UserControl, IComponentConnector
{
	public static readonly DependencyProperty ScopeProperty = DependencyProperty.Register("Scope", typeof(GameRoleScope), typeof(GameRoleSelector), new PropertyMetadata(null, delegate(DependencyObject sender, DependencyPropertyChangedEventArgs _)
	{
		if (sender is GameRoleSelector { IsLoaded: not false } gameRoleSelector)
		{
			gameRoleSelector.UpdateItems();
		}
	}));

	private readonly AccountManager _accounts = App.GetService<AccountManager>();

	private readonly GameRoleService _roles = App.GetService<GameRoleService>();

	private List<GameRoleInfo> _items = new List<GameRoleInfo>();

	private string? _accountId;

	private bool _updating;

	private int _loadVersion;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ErrorText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox RoleBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public GameRoleScope? Scope
	{
		get
		{
			return (GameRoleScope)GetValue(ScopeProperty);
		}
		set
		{
			SetValue(ScopeProperty, value);
		}
	}

	public GameRoleSelector()
	{
		InitializeComponent();
		base.Loaded += OnLoaded;
		base.Unloaded += delegate
		{
			_loadVersion++;
			WeakReferenceMessenger.Default.UnregisterAll(this);
		};
	}

	private async void OnLoaded(object sender, RoutedEventArgs e)
	{
		WeakReferenceMessenger.Default.UnregisterAll(this);
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await LoadAsync(refresh: true);
			});
		});
		WeakReferenceMessenger.Default.Register<GameRoleChangedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(UpdateItems);
		});
		WeakReferenceMessenger.Default.Register(this, delegate(object r, FeatureGameRoleChangedMessage m)
		{
			if (m.Scope == Scope)
			{
				base.DispatcherQueue.TryEnqueue(UpdateItems);
			}
		});
		WeakReferenceMessenger.Default.Register<GameRolesUpdatedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(UpdateItems);
		});
		await LoadAsync(refresh: true);
	}

	private void UpdateItems()
	{
		_updating = true;
		try
		{
			AccountEntry activeAccountEntry = _accounts.GetActiveAccountEntry();
			_accountId = activeAccountEntry?.Id;
			_items = ((activeAccountEntry == null) ? new List<GameRoleInfo>() : GameRoleSelection.Filter(activeAccountEntry.GameRoles ?? new List<GameRoleInfo>(), activeAccountEntry.ServerType));
			if (Scope != null)
			{
				_items = _items.DistinctBy((GameRoleInfo r) => r.region).ToList();
			}
			RoleBox.ItemsSource = _items.Select((GameRoleInfo role) => (Scope != null) ? GameRoleDisplay.ServerName(role.region, role.region_name) : GameRoleDisplay.BoundRole(role)).ToList();
			GameRoleInfo selected = ((activeAccountEntry == null) ? null : ((Scope == null) ? GameRoleSelection.Current(activeAccountEntry) : Scope.Current(activeAccountEntry)));
			RoleBox.SelectedIndex = _items.FindIndex((GameRoleInfo r) => r.game_uid == selected?.game_uid && r.region == selected?.region);
			RoleBox.IsEnabled = _items.Count > 0;
			if (RoleBox.SelectedIndex >= 0)
			{
				ErrorText.Visibility = Visibility.Collapsed;
			}
		}
		finally
		{
			_updating = false;
		}
	}

	private async Task LoadAsync(bool refresh)
	{
		int version = ++_loadVersion;
		UpdateItems();
		ErrorText.Visibility = Visibility.Collapsed;
		try
		{
			if (refresh)
			{
				await _roles.RefreshAsync();
			}
			if (version == _loadVersion && base.IsLoaded)
			{
				UpdateItems();
				if (_accounts.GetActiveAccountEntry() != null && RoleBox.SelectedIndex < 0)
				{
					ShowError("GameRole_Unavailable".GetLocalized());
				}
			}
		}
		catch (Exception ex)
		{
			if (version == _loadVersion && base.IsLoaded)
			{
				ShowError(ex.Message);
			}
		}
	}

	private async void RoleBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_updating || RoleBox.SelectedIndex < 0 || _accountId == null)
		{
			return;
		}
		GameRoleInfo role = _items[RoleBox.SelectedIndex];
		try
		{
			await _roles.SelectAsync(_accountId, role, Scope);
			ErrorText.Visibility = Visibility.Collapsed;
		}
		catch (Exception ex)
		{
			UpdateItems();
			ShowError(ex.Message);
		}
	}

	private async void Refresh_Click(object sender, RoutedEventArgs e)
	{
		await LoadAsync(refresh: true);
	}

	private void ShowError(string error)
	{
		ErrorText.Text = error;
		ErrorText.Visibility = Visibility.Visible;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/GameRoleSelector.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
			ErrorText = target.As<TextBlock>();
			break;
		case 3:
			RoleBox = target.As<ComboBox>();
			RoleBox.SelectionChanged += RoleBox_SelectionChanged;
			break;
		case 4:
			target.As<Button>().Click += Refresh_Click;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
