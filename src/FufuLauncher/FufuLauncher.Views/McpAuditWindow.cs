using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services.Mcp;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class McpAuditWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IMcpAuditWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IMcpAuditWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class McpAuditWindow_obj7_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IMcpAuditWindow_Bindings
	{
		private McpAuditEntryView dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj7;

		private TextBlock obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private FontIcon obj11;

		private FontIcon obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 7:
				obj7 = new WeakReference(target.As<Expander>());
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<FontIcon>();
				break;
			case 12:
				obj12 = target.As<FontIcon>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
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
					Expander expander = obj7.Target as Expander;
					if (expander != null)
					{
						expander.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<McpAuditEntryView>(), 1 << phase);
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
				dataRoot = newDataRoot.As<McpAuditEntryView>();
				return true;
			}
			return false;
		}

		private void Update_(McpAuditEntryView obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ResultText(obj.ResultText, phase);
				Update_Title(obj.Title, phase);
				Update_Meta(obj.Meta, phase);
				Update_SuccessVisibility(obj.SuccessVisibility, phase);
				Update_FailureVisibility(obj.FailureVisibility, phase);
				Update_DetailMeta(obj.DetailMeta, phase);
				Update_DetailMessage(obj.DetailMessage, phase);
				Update_DetailMessageVisibility(obj.DetailMessageVisibility, phase);
			}
		}

		private void Update_ResultText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}

		private void Update_Meta(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
			}
		}

		private void Update_SuccessVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_FailureVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void Update_DetailMeta(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_DetailMessage(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}

		private void Update_DetailMessageVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class McpAuditWindow_obj1_Bindings : IComponentConnector, IMcpAuditWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class McpAuditWindow_obj1_BindingsTracking
		{
			private WeakReference<McpAuditWindow_obj1_Bindings> weakRefToBindingObj;

			private McpAuditViewModel cache_ViewModel;

			private ObservableCollection<McpAuditEntryView> cache_ViewModel_Entries;

			public McpAuditWindow_obj1_BindingsTracking(McpAuditWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<McpAuditWindow_obj1_Bindings>(obj);
			}

			public McpAuditWindow_obj1_Bindings TryGetBindingObject()
			{
				McpAuditWindow_obj1_Bindings target = null;
				if (weakRefToBindingObj != null)
				{
					weakRefToBindingObj.TryGetTarget(out target);
					if (target == null)
					{
						weakRefToBindingObj = null;
						ReleaseAllListeners();
					}
				}
				return target;
			}

			public void ReleaseAllListeners()
			{
				UpdateChildListeners_ViewModel(null);
				UpdateChildListeners_ViewModel_Entries(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				McpAuditWindow_obj1_Bindings mcpAuditWindow_obj1_Bindings = TryGetBindingObject();
				if (mcpAuditWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				McpAuditViewModel mcpAuditViewModel = sender as McpAuditViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (mcpAuditViewModel != null)
					{
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_Entries(mcpAuditViewModel.Entries, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_EmptyVisibility(mcpAuditViewModel.EmptyVisibility, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_ArchiveText(mcpAuditViewModel.ArchiveText, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_ArchiveHint(mcpAuditViewModel.ArchiveHint, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_FailuresText(mcpAuditViewModel.FailuresText, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_CallsText(mcpAuditViewModel.CallsText, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_ConnectionsText(mcpAuditViewModel.ConnectionsText, 1073741824);
						mcpAuditWindow_obj1_Bindings.Update_ViewModel_AuditEnabled(mcpAuditViewModel.AuditEnabled, 1073741824);
					}
				}
				else
				{
					if (propertyName == null)
					{
						return;
					}
					switch (propertyName.Length)
					{
					case 15:
						switch (propertyName[0])
						{
						case 'E':
							if (propertyName == "EmptyVisibility" && mcpAuditViewModel != null)
							{
								mcpAuditWindow_obj1_Bindings.Update_ViewModel_EmptyVisibility(mcpAuditViewModel.EmptyVisibility, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "ConnectionsText" && mcpAuditViewModel != null)
							{
								mcpAuditWindow_obj1_Bindings.Update_ViewModel_ConnectionsText(mcpAuditViewModel.ConnectionsText, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[7])
						{
						case 'T':
							if (propertyName == "ArchiveText" && mcpAuditViewModel != null)
							{
								mcpAuditWindow_obj1_Bindings.Update_ViewModel_ArchiveText(mcpAuditViewModel.ArchiveText, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "ArchiveHint" && mcpAuditViewModel != null)
							{
								mcpAuditWindow_obj1_Bindings.Update_ViewModel_ArchiveHint(mcpAuditViewModel.ArchiveHint, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[0])
						{
						case 'F':
							if (propertyName == "FailuresText" && mcpAuditViewModel != null)
							{
								mcpAuditWindow_obj1_Bindings.Update_ViewModel_FailuresText(mcpAuditViewModel.FailuresText, 1073741824);
							}
							break;
						case 'A':
							if (propertyName == "AuditEnabled" && mcpAuditViewModel != null)
							{
								mcpAuditWindow_obj1_Bindings.Update_ViewModel_AuditEnabled(mcpAuditViewModel.AuditEnabled, 1073741824);
							}
							break;
						}
						break;
					case 7:
						if (propertyName == "Entries" && mcpAuditViewModel != null)
						{
							mcpAuditWindow_obj1_Bindings.Update_ViewModel_Entries(mcpAuditViewModel.Entries, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "CallsText" && mcpAuditViewModel != null)
						{
							mcpAuditWindow_obj1_Bindings.Update_ViewModel_CallsText(mcpAuditViewModel.CallsText, 1073741824);
						}
						break;
					case 8:
					case 10:
					case 13:
					case 14:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(McpAuditViewModel obj)
			{
				if (obj != cache_ViewModel)
				{
					if (cache_ViewModel != null)
					{
						((INotifyPropertyChanged)cache_ViewModel).PropertyChanged -= PropertyChanged_ViewModel;
						cache_ViewModel = null;
					}
					if (obj != null)
					{
						cache_ViewModel = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel;
					}
				}
			}

			public void PropertyChanged_ViewModel_Entries(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Entries(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Entries(ObservableCollection<McpAuditEntryView> obj)
			{
				if (obj != cache_ViewModel_Entries)
				{
					if (cache_ViewModel_Entries != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Entries).PropertyChanged -= PropertyChanged_ViewModel_Entries;
						((INotifyCollectionChanged)cache_ViewModel_Entries).CollectionChanged -= CollectionChanged_ViewModel_Entries;
						cache_ViewModel_Entries = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Entries = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Entries;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Entries;
					}
				}
			}

			public void RegisterTwoWayListener_22(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_22_IsOn();
				});
			}
		}

		private McpAuditWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ItemsRepeater obj4;

		private TextBlock obj5;

		private TextBlock obj17;

		private TextBlock obj18;

		private TextBlock obj19;

		private TextBlock obj20;

		private TextBlock obj21;

		private ToggleSwitch obj22;

		private McpAuditWindow_obj1_BindingsTracking bindingsTracking;

		public McpAuditWindow_obj1_Bindings()
		{
			bindingsTracking = new McpAuditWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 4:
				obj4 = target.As<ItemsRepeater>();
				break;
			case 5:
				obj5 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<TextBlock>();
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 19:
				obj19 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<TextBlock>();
				break;
			case 22:
				obj22 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_22(obj22);
				break;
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
			bindingsTracking.ReleaseAllListeners();
			initialized = false;
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			bindingsTracking.ReleaseAllListeners();
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<McpAuditWindow>();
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

		private void Update_(McpAuditWindow obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(McpAuditViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_Entries(obj.Entries, phase);
				Update_ViewModel_EmptyVisibility(obj.EmptyVisibility, phase);
				Update_ViewModel_ArchiveText(obj.ArchiveText, phase);
				Update_ViewModel_ArchiveHint(obj.ArchiveHint, phase);
				Update_ViewModel_FailuresText(obj.FailuresText, phase);
				Update_ViewModel_CallsText(obj.CallsText, phase);
				Update_ViewModel_ConnectionsText(obj.ConnectionsText, phase);
				Update_ViewModel_AuditEnabled(obj.AuditEnabled, phase);
			}
		}

		private void Update_ViewModel_Entries(ObservableCollection<McpAuditEntryView> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Entries(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj4, obj, null);
			}
		}

		private void Update_ViewModel_EmptyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_ViewModel_ArchiveText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void Update_ViewModel_ArchiveHint(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_ViewModel_FailuresText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_ViewModel_CallsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_ViewModel_ConnectionsText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_ViewModel_AuditEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj22, obj);
			}
		}

		private void UpdateTwoWay_22_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AuditEnabled = obj22.IsOn;
			}
		}
	}

	private static McpAuditWindow? _current;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IMcpAuditWindow_Bindings Bindings;

	public McpAuditViewModel ViewModel { get; }

	public static void ShowOrActivate()
	{
		if (_current != null)
		{
			_current.Activate();
			return;
		}
		McpAuditWindow mcpAuditWindow = new McpAuditWindow();
		mcpAuditWindow.Closed += delegate
		{
			_current = null;
		};
		_current = mcpAuditWindow;
		mcpAuditWindow.Activate();
	}

	public McpAuditWindow()
	{
		ViewModel = new McpAuditViewModel(App.GetService<McpHostService>(), DispatcherQueue.GetForCurrentThread());
		InitializeComponent();
		base.Title = "Mcp_AuditWindowTitle".GetLocalized();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		base.Closed += OnClosed;
		ConfigureWindow();
		ApplyThemeAndChrome();
		try
		{
			base.SystemBackdrop = new MicaBackdrop();
		}
		catch
		{
			try
			{
				base.SystemBackdrop = new DesktopAcrylicBackdrop();
			}
			catch
			{
				bool flag = IsDarkTheme();
				RootGrid.Background = new SolidColorBrush(flag ? Color.FromArgb(byte.MaxValue, 32, 32, 32) : Color.FromArgb(byte.MaxValue, 243, 243, 243));
			}
		}
		ViewModel.InitializeAsync();
	}

	private void ConfigureWindow()
	{
		try
		{
			AppWindow appWindow = base.AppWindow;
			if (!(appWindow == null))
			{
				string text = Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
				if (File.Exists(text))
				{
					appWindow.SetIcon(text);
				}
				double scaleFactor = WindowManagerHelper.GetScaleFactor(this);
				int num = (int)Math.Round(620.0 * scaleFactor);
				int num2 = (int)Math.Round(480.0 * scaleFactor);
				int num3 = (int)Math.Round(800.0 * scaleFactor);
				int num4 = (int)Math.Round(760.0 * scaleFactor);
				DisplayArea fromWindowId = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Primary);
				if (fromWindowId != null)
				{
					num3 = Math.Min(num3, Math.Max(num, fromWindowId.WorkArea.Width - 24));
					num4 = Math.Min(num4, Math.Max(num2, fromWindowId.WorkArea.Height - 24));
				}
				SizeInt32 size = new SizeInt32(num3, num4);
				appWindow.Resize(size);
				WindowManagerHelper.CenterWindowOnScreen(appWindow, size.Width, size.Height);
				if (appWindow.Presenter is OverlappedPresenter overlappedPresenter)
				{
					overlappedPresenter.PreferredMinimumWidth = num;
					overlappedPresenter.PreferredMinimumHeight = num2;
				}
			}
		}
		catch
		{
		}
	}

	private void ApplyThemeAndChrome()
	{
		try
		{
			ElementTheme theme = App.GetService<IThemeSelectorService>().Theme;
			RootGrid.RequestedTheme = theme;
			bool flag = IsDarkTheme();
			AppWindowTitleBar appWindowTitleBar = base.AppWindow?.TitleBar;
			if (!(appWindowTitleBar == null))
			{
				appWindowTitleBar.BackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
				appWindowTitleBar.ButtonForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonInactiveForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverForegroundColor = (flag ? Colors.White : Colors.Black);
				appWindowTitleBar.ButtonHoverBackgroundColor = (flag ? Color.FromArgb(51, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(51, 0, 0, 0));
				appWindowTitleBar.ButtonPressedBackgroundColor = (flag ? Color.FromArgb(102, byte.MaxValue, byte.MaxValue, byte.MaxValue) : Color.FromArgb(102, 0, 0, 0));
			}
		}
		catch
		{
		}
	}

	private bool IsDarkTheme()
	{
		return RootGrid.RequestedTheme switch
		{
			ElementTheme.Default => Application.Current.RequestedTheme == ApplicationTheme.Dark, 
			ElementTheme.Dark => true, 
			_ => false, 
		};
	}

	private void OnOpenArchiveFolderClick(object sender, RoutedEventArgs e)
	{
		try
		{
			string archiveDirectory = ViewModel.ArchiveDirectory;
			Directory.CreateDirectory(archiveDirectory);
			Process.Start(new ProcessStartInfo
			{
				FileName = archiveDirectory,
				UseShellExecute = true
			});
		}
		catch
		{
		}
	}

	private void OnClearClick(object sender, RoutedEventArgs e)
	{
		ViewModel.ClearAudit();
	}

	private void OnClosed(object sender, WindowEventArgs args)
	{
		ViewModel.Detach();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/McpAuditWindow.xaml");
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
			RootGrid = target.As<Grid>();
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 15:
			target.As<Button>().Click += OnOpenArchiveFolderClick;
			break;
		case 16:
			target.As<Button>().Click += OnClearClick;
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
			McpAuditWindow_obj1_Bindings mcpAuditWindow_obj1_Bindings = new McpAuditWindow_obj1_Bindings();
			result = mcpAuditWindow_obj1_Bindings;
			mcpAuditWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = mcpAuditWindow_obj1_Bindings;
			obj.Activated += mcpAuditWindow_obj1_Bindings.Activated;
			break;
		}
		case 7:
		{
			Expander expander = (Expander)target;
			McpAuditWindow_obj7_Bindings mcpAuditWindow_obj7_Bindings = new McpAuditWindow_obj7_Bindings();
			result = mcpAuditWindow_obj7_Bindings;
			mcpAuditWindow_obj7_Bindings.SetDataRoot(expander.DataContext);
			expander.DataContextChanged += mcpAuditWindow_obj7_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(expander, mcpAuditWindow_obj7_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(expander, mcpAuditWindow_obj7_Bindings);
			break;
		}
		}
		return result;
	}
}
