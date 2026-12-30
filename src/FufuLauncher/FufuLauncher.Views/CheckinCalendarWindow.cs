using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
using Microsoft.UI.Xaml.Media;
using MihoyoBBS;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class CheckinCalendarWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ICheckinCalendarWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICheckinCalendarWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_FufuLauncher_Views_GameRoleSelector_Scope(GameRoleSelector obj, GameRoleScope value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (GameRoleScope)XamlBindingHelper.ConvertValue(typeof(GameRoleScope), targetNullValue);
			}
			obj.Scope = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CheckinCalendarWindow_obj7_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICheckinCalendarWindow_Bindings
	{
		private CalendarRewardItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj7;

		private Image obj8;

		private TextBlock obj9;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 7:
				obj7 = new WeakReference(target.As<Grid>());
				break;
			case 8:
				obj8 = target.As<Image>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void DataContextChangedHandler(FrameworkElement sender, DataContextChangedEventArgs args)
		{
			if (SetDataRoot(args.NewValue))
			{
				Update();
			}
		}

		public bool ProcessBinding(uint phase)
		{
			throw new NotImplementedException();
		}

		public int ProcessBindings(ContainerContentChangingEventArgs args)
		{
			int nextPhase = -1;
			ProcessBindings(args.Item, args.ItemIndex, (int)args.Phase, out nextPhase);
			return nextPhase;
		}

		public void ResetTemplate()
		{
			Recycle();
		}

		public void ProcessBindings(object item, int itemIndex, int phase, out int nextPhase)
		{
			nextPhase = -1;
			if (phase == 0)
			{
				nextPhase = -1;
				SetDataRoot(item);
				if (!removedDataContextHandler)
				{
					removedDataContextHandler = true;
					Grid grid = obj7.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<CalendarRewardItem>(), 1 << phase);
		}

		public void Recycle()
		{
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<CalendarRewardItem>();
				return true;
			}
			return false;
		}

		private void Update_(CalendarRewardItem obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
				Update_Icon(obj.Icon, phase);
				Update_CountText(obj.CountText, phase);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj7.Target as Grid != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj7.Target as Grid, obj, null);
			}
		}

		private void Update_Icon(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj8, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_CountText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class CheckinCalendarWindow_obj1_Bindings : IComponentConnector, ICheckinCalendarWindow_Bindings
	{
		private CheckinCalendarWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private GameRoleSelector obj3;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 3)
			{
				obj3 = target.As<GameRoleSelector>();
			}
		}

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		public IComponentConnector GetBindingConnector(int connectionId, object target)
		{
			return null;
		}

		public void Initialize()
		{
			if (!initialized)
			{
				Update();
			}
		}

		public void Update()
		{
			Update_(dataRoot, int.MinValue);
			initialized = true;
		}

		public void StopTracking()
		{
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<CheckinCalendarWindow>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, WindowActivatedEventArgs data)
		{
			Initialize();
		}

		public void Loading(FrameworkElement src, object data)
		{
			Initialize();
		}

		private void Update_(CheckinCalendarWindow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_RoleSelection(obj.RoleSelection, phase);
			}
		}

		private void Update_RoleSelection(GameRoleScope obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_GameRoleSelector_Scope(obj3, obj, null);
			}
		}
	}

	private int _calendarVersion;

	private bool _closed;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView CalendarGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ResignButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ICheckinCalendarWindow_Bindings Bindings;

	public ObservableCollection<CalendarRewardItem> Rewards { get; } = new ObservableCollection<CalendarRewardItem>();

	public GameRoleScope RoleSelection { get; }

	public CheckinCalendarWindow(GameRoleScope? scope = null)
	{
		RoleSelection = scope ?? new GameRoleScope();
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.SystemBackdrop = new MicaBackdrop();
		base.AppWindow.Resize(new SizeInt32(680, 720));
		WeakReferenceMessenger.Default.Register<AccountChangedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await LoadCalendarDataAsync();
			});
		});
		base.Closed += delegate
		{
			_closed = true;
			_calendarVersion++;
			WeakReferenceMessenger.Default.UnregisterAll(this);
		};
		LoadCalendarDataAsync();
	}

	private async Task LoadCalendarDataAsync()
	{
		if (_closed)
		{
			return;
		}
		int version = ++_calendarVersion;
		Rewards.Clear();
		try
		{
			AccountManager accountManager = App.GetService<AccountManager>();
			string activeId = accountManager.ActiveAccountId;
			if (activeId == null)
			{
				return;
			}
			Dictionary<string, string> dictionary = await accountManager.LoadCookiesAsync(activeId);
			if (dictionary == null || dictionary.Count == 0)
			{
				return;
			}
			IHoyoverseCheckinService service = App.GetService<IHoyoverseCheckinService>();
			AccountEntry activeAccountEntry = accountManager.GetActiveAccountEntry();
			if (activeAccountEntry == null)
			{
				return;
			}
			CheckinCalendarData calendarData = await service.GetCalendarDataAsync(dictionary, activeAccountEntry.ServerType);
			if (calendarData == null || _closed || version != _calendarVersion || !(accountManager.ActiveAccountId == activeId))
			{
				return;
			}
			base.DispatcherQueue.TryEnqueue(delegate
			{
				if (!_closed && version == _calendarVersion && !(accountManager.ActiveAccountId != activeId))
				{
					TitleText.Text = string.Format("CheckinCalendar_MonthTitle_Format".GetLocalized(), calendarData.Month);
					Rewards.Clear();
					foreach (CalendarRewardItem award in calendarData.Awards)
					{
						Rewards.Add(award);
					}
					CalendarGridView.ItemsSource = Rewards;
				}
			});
		}
		catch (Exception)
		{
		}
	}

	private async void ResignButton_Click(object sender, RoutedEventArgs e)
	{
		_ = 6;
		try
		{
			GameRoleService roles = App.GetService<GameRoleService>();
			SelectedGameRole selected = await roles.GetCurrentAsync(RoleSelection);
			if (selected == null)
			{
				return;
			}
			Dictionary<string, string> cookies = selected.Cookies;
			IHoyoverseCheckinService checkinService = App.GetService<IHoyoverseCheckinService>();
			bool isOs = selected.ServerType == "os";
			string uid = selected.Role.game_uid;
			ResignButton.IsEnabled = false;
			try
			{
				CheckinResignInfo checkinResignInfo = await checkinService.GetResignInfoAsync(uid, cookies, selected.ServerType);
				if (!roles.IsCurrent(selected, RoleSelection))
				{
					return;
				}
				if (checkinResignInfo == null)
				{
					string text = (isOs ? HoyolabCheckinService.LastApiError : GameCheckin.LastApiError);
					await ShowMessageAsync(string.IsNullOrEmpty(text) ? "Checkin_ResignQueryFailed".GetLocalized() : text);
					return;
				}
				string resourceKey = (isOs ? "Checkin_ResignConfirmFormat" : "Checkin_ResignConfirmFormatCn");
				int num = (isOs ? checkinResignInfo.QualityCount : checkinResignInfo.CoinCost);
				ContentDialog contentDialog = new ContentDialog();
				contentDialog.Title = "Checkin_ResignTitle".GetLocalized();
				contentDialog.Content = selected.Role.region_name + " · " + uid + "\n" + string.Format(resourceKey.GetLocalized(), checkinResignInfo.RemainingMonthly, num);
				contentDialog.PrimaryButtonText = "OkBtn".GetLocalized();
				contentDialog.CloseButtonText = "CancelBtn".GetLocalized();
				contentDialog.DefaultButton = ContentDialogButton.Primary;
				contentDialog.XamlRoot = base.Content.XamlRoot;
				if (await contentDialog.ShowAsync() != ContentDialogResult.Primary || !roles.IsCurrent(selected, RoleSelection))
				{
					return;
				}
				var (success, message) = await checkinService.ExecuteResignAsync(uid, cookies, selected.ServerType);
				await ShowMessageAsync(message);
				if (success)
				{
					await LoadCalendarDataAsync();
				}
			}
			finally
			{
				ResignButton.IsEnabled = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ShowMessageAsync(string message)
	{
		await new ContentDialog
		{
			Content = message,
			CloseButtonText = "OkBtn".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/CheckinCalendarWindow.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			CalendarGridView = target.As<GridView>();
			break;
		case 5:
			ResignButton = target.As<Button>();
			ResignButton.Click += ResignButton_Click;
			break;
		case 10:
			TitleText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		switch (connectionId)
		{
		case 1:
		{
			Window obj = (Window)target;
			CheckinCalendarWindow_obj1_Bindings checkinCalendarWindow_obj1_Bindings = new CheckinCalendarWindow_obj1_Bindings();
			result = checkinCalendarWindow_obj1_Bindings;
			checkinCalendarWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = checkinCalendarWindow_obj1_Bindings;
			obj.Activated += checkinCalendarWindow_obj1_Bindings.Activated;
			break;
		}
		case 7:
		{
			Grid grid = (Grid)target;
			CheckinCalendarWindow_obj7_Bindings checkinCalendarWindow_obj7_Bindings = new CheckinCalendarWindow_obj7_Bindings();
			result = checkinCalendarWindow_obj7_Bindings;
			checkinCalendarWindow_obj7_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += checkinCalendarWindow_obj7_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, checkinCalendarWindow_obj7_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, checkinCalendarWindow_obj7_Bindings);
			break;
		}
		}
		return result;
	}
}
