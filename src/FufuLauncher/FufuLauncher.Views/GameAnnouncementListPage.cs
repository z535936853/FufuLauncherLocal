using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Models.GameAnnouncement;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class GameAnnouncementListPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IGameAnnouncementListPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IGameAnnouncementListPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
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

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_AutoSuggestBox_Text(AutoSuggestBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(Selector obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.SelectedItem = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_GameAnnouncementBanner_BannerUrl(GameAnnouncementBanner obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.BannerUrl = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GameAnnouncementListPage_obj8_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGameAnnouncementListPage_Bindings
	{
		private GameAnnouncementTab dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj8;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 8)
			{
				obj8 = new WeakReference(target.As<TextBlock>());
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
					TextBlock textBlock = obj8.Target as TextBlock;
					if (textBlock != null)
					{
						textBlock.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GameAnnouncementTab>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GameAnnouncementTab>();
				return true;
			}
			return false;
		}

		private void Update_(GameAnnouncementTab obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Header(obj.Header, phase);
			}
		}

		private void Update_Header(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj8.Target as TextBlock != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8.Target as TextBlock, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GameAnnouncementListPage_obj14_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGameAnnouncementListPage_Bindings
	{
		private GameAnnouncement dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj14;

		private TextBlock obj15;

		private TextBlock obj16;

		private GameAnnouncementBanner obj17;

		private Border obj18;

		private TextBlock obj19;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 14:
				obj14 = new WeakReference(target.As<Grid>());
				break;
			case 15:
				obj15 = target.As<TextBlock>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<GameAnnouncementBanner>();
				break;
			case 18:
				obj18 = target.As<Border>();
				break;
			case 19:
				obj19 = target.As<TextBlock>();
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
					Grid grid = obj14.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GameAnnouncement>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GameAnnouncement>();
				return true;
			}
			return false;
		}

		public void SetConverterLookupRoot(FrameworkElement rootElement)
		{
			converterLookupRoot = new WeakReference<FrameworkElement>(rootElement);
		}

		public IValueConverter LookupConverter(string key)
		{
			if (localResources == null)
			{
				converterLookupRoot.TryGetTarget(out var target);
				localResources = target.Resources;
				converterLookupRoot = null;
			}
			return (IValueConverter)(localResources.ContainsKey(key) ? localResources[key] : Application.Current.Resources[key]);
		}

		private void Update_(GameAnnouncement obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Subtitle(obj.Subtitle, phase);
				Update_Title(obj.Title, phase);
				Update_Banner(obj.Banner, phase);
				Update_ShouldShowTimeDescription(obj.ShouldShowTimeDescription, phase);
				Update_TimeDescription(obj.TimeDescription, phase);
			}
		}

		private void Update_Subtitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj15, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_Banner(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_GameAnnouncementBanner_BannerUrl(obj17, obj, null);
			}
		}

		private void Update_ShouldShowTimeDescription(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj18, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_TimeDescription(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GameAnnouncementListPage_obj10_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGameAnnouncementListPage_Bindings
	{
		private GameAnnouncementTab dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj10;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 10)
			{
				obj10 = new WeakReference(target.As<ListView>());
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
					ListView listView = obj10.Target as ListView;
					if (listView != null)
					{
						listView.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GameAnnouncementTab>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GameAnnouncementTab>();
				return true;
			}
			return false;
		}

		private void Update_(GameAnnouncementTab obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Items(obj.Items, phase);
			}
		}

		private void Update_Items(ObservableCollection<GameAnnouncement> obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj10.Target as ListView != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj10.Target as ListView, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class GameAnnouncementListPage_obj1_Bindings : IComponentConnector, IGameAnnouncementListPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class GameAnnouncementListPage_obj1_BindingsTracking
		{
			private WeakReference<GameAnnouncementListPage_obj1_Bindings> weakRefToBindingObj;

			private GameAnnouncementViewModel cache_ViewModel;

			private ObservableCollection<GameAnnouncementTab> cache_ViewModel_Tabs;

			public GameAnnouncementListPage_obj1_BindingsTracking(GameAnnouncementListPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<GameAnnouncementListPage_obj1_Bindings>(obj);
			}

			public GameAnnouncementListPage_obj1_Bindings TryGetBindingObject()
			{
				GameAnnouncementListPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_Tabs(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				GameAnnouncementListPage_obj1_Bindings gameAnnouncementListPage_obj1_Bindings = TryGetBindingObject();
				if (gameAnnouncementListPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				GameAnnouncementViewModel gameAnnouncementViewModel = sender as GameAnnouncementViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_Tabs(gameAnnouncementViewModel.Tabs, 1073741824);
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_IsLoading(gameAnnouncementViewModel.IsLoading, 1073741824);
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_HasError(gameAnnouncementViewModel.HasError, 1073741824);
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_IsEmpty(gameAnnouncementViewModel.IsEmpty, 1073741824);
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_SearchText(gameAnnouncementViewModel.SearchText, 1073741824);
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_SelectedRegion(gameAnnouncementViewModel.SelectedRegion, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "Tabs":
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_Tabs(gameAnnouncementViewModel.Tabs, 1073741824);
					}
					break;
				case "IsLoading":
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_IsLoading(gameAnnouncementViewModel.IsLoading, 1073741824);
					}
					break;
				case "HasError":
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_HasError(gameAnnouncementViewModel.HasError, 1073741824);
					}
					break;
				case "IsEmpty":
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_IsEmpty(gameAnnouncementViewModel.IsEmpty, 1073741824);
					}
					break;
				case "SearchText":
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_SearchText(gameAnnouncementViewModel.SearchText, 1073741824);
					}
					break;
				case "SelectedRegion":
					if (gameAnnouncementViewModel != null)
					{
						gameAnnouncementListPage_obj1_Bindings.Update_ViewModel_SelectedRegion(gameAnnouncementViewModel.SelectedRegion, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_ViewModel(GameAnnouncementViewModel obj)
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

			public void PropertyChanged_ViewModel_Tabs(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Tabs(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Tabs(ObservableCollection<GameAnnouncementTab> obj)
			{
				if (obj != cache_ViewModel_Tabs)
				{
					if (cache_ViewModel_Tabs != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Tabs).PropertyChanged -= PropertyChanged_ViewModel_Tabs;
						((INotifyCollectionChanged)cache_ViewModel_Tabs).CollectionChanged -= CollectionChanged_ViewModel_Tabs;
						cache_ViewModel_Tabs = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Tabs = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Tabs;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Tabs;
					}
				}
			}

			public void RegisterTwoWayListener_20(AutoSuggestBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(AutoSuggestBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_20_Text();
				});
			}

			public void RegisterTwoWayListener_21(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_21_SelectedItem();
				});
			}
		}

		private GameAnnouncementListPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private Pivot obj2;

		private StackPanel obj3;

		private StackPanel obj4;

		private TextBlock obj5;

		private Button obj6;

		private AutoSuggestBox obj20;

		private ComboBox obj21;

		private Button obj22;

		private GameAnnouncementListPage_obj1_BindingsTracking bindingsTracking;

		public GameAnnouncementListPage_obj1_Bindings()
		{
			bindingsTracking = new GameAnnouncementListPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<Pivot>();
				break;
			case 3:
				obj3 = target.As<StackPanel>();
				break;
			case 4:
				obj4 = target.As<StackPanel>();
				break;
			case 5:
				obj5 = target.As<TextBlock>();
				break;
			case 6:
				obj6 = target.As<Button>();
				break;
			case 20:
				obj20 = target.As<AutoSuggestBox>();
				bindingsTracking.RegisterTwoWayListener_20(obj20);
				break;
			case 21:
				obj21 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_21(obj21);
				break;
			case 22:
				obj22 = target.As<Button>();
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
				dataRoot = newDataRoot.As<GameAnnouncementListPage>();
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

		public void SetConverterLookupRoot(FrameworkElement rootElement)
		{
			converterLookupRoot = new WeakReference<FrameworkElement>(rootElement);
		}

		public IValueConverter LookupConverter(string key)
		{
			if (localResources == null)
			{
				converterLookupRoot.TryGetTarget(out var target);
				localResources = target.Resources;
				converterLookupRoot = null;
			}
			return (IValueConverter)(localResources.ContainsKey(key) ? localResources[key] : Application.Current.Resources[key]);
		}

		private void Update_(GameAnnouncementListPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(GameAnnouncementViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_Tabs(obj.Tabs, phase);
					Update_ViewModel_IsLoading(obj.IsLoading, phase);
					Update_ViewModel_HasError(obj.HasError, phase);
					Update_ViewModel_IsEmpty(obj.IsEmpty, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RetryCommand(obj.RetryCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SearchText(obj.SearchText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_Regions(obj.Regions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedRegion(obj.SelectedRegion, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RefreshCommand(obj.RefreshCommand, phase);
				}
			}
		}

		private void Update_ViewModel_Tabs(ObservableCollection<GameAnnouncementTab> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Tabs(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj2, obj, null);
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj3, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_HasError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsEmpty(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_RetryCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj6, obj, null);
			}
		}

		private void Update_ViewModel_SearchText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_AutoSuggestBox_Text(obj20, obj, null);
			}
		}

		private void Update_ViewModel_Regions(ObservableCollection<AnnouncementRegionOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj21, obj, null);
			}
		}

		private void Update_ViewModel_SelectedRegion(AnnouncementRegionOption obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj21, obj, null);
			}
		}

		private void Update_ViewModel_RefreshCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj22, obj, null);
			}
		}

		private void UpdateTwoWay_20_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SearchText = obj20.Text;
			}
		}

		private void UpdateTwoWay_21_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedRegion = (AnnouncementRegionOption)obj21.SelectedItem;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Pivot AnnouncementPivot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IGameAnnouncementListPage_Bindings Bindings;

	public GameAnnouncementViewModel ViewModel { get; }

	public GameAnnouncementListPage()
	{
		ViewModel = App.GetService<GameAnnouncementViewModel>();
		InitializeComponent();
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		try
		{
			await ViewModel.InitializeAsync();
		}
		catch (Exception)
		{
		}
	}

	private void AnnouncementCard_Tapped(object sender, TappedRoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: GameAnnouncement dataContext })
		{
			base.Frame.Navigate(typeof(GameAnnouncementContentPage), dataContext);
		}
	}

	private void AnnouncementCard_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		ZoomCardImage((FrameworkElement)sender, 1.06);
	}

	private void AnnouncementCard_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		ZoomCardImage((FrameworkElement)sender, 1.0);
	}

	private static void ZoomCardImage(FrameworkElement card, double target)
	{
		if (card.FindName("BannerImage") is GameAnnouncementBanner gameAnnouncementBanner)
		{
			gameAnnouncementBanner.AnimateZoom(target);
		}
	}

	private void ClassicMode_Click(object sender, RoutedEventArgs e)
	{
		new AnnouncementWindow().Activate();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/GameAnnouncementListPage.xaml");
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
			AnnouncementPivot = target.As<Pivot>();
			break;
		case 14:
		{
			Grid grid = target.As<Grid>();
			grid.Tapped += AnnouncementCard_Tapped;
			grid.PointerEntered += AnnouncementCard_PointerEntered;
			grid.PointerExited += AnnouncementCard_PointerExited;
			break;
		}
		case 23:
			target.As<Button>().Click += ClassicMode_Click;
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
			Page obj = (Page)target;
			GameAnnouncementListPage_obj1_Bindings gameAnnouncementListPage_obj1_Bindings = new GameAnnouncementListPage_obj1_Bindings();
			result = gameAnnouncementListPage_obj1_Bindings;
			gameAnnouncementListPage_obj1_Bindings.SetDataRoot(this);
			gameAnnouncementListPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = gameAnnouncementListPage_obj1_Bindings;
			obj.Loading += gameAnnouncementListPage_obj1_Bindings.Loading;
			break;
		}
		case 8:
		{
			TextBlock textBlock = (TextBlock)target;
			GameAnnouncementListPage_obj8_Bindings gameAnnouncementListPage_obj8_Bindings = new GameAnnouncementListPage_obj8_Bindings();
			result = gameAnnouncementListPage_obj8_Bindings;
			gameAnnouncementListPage_obj8_Bindings.SetDataRoot(textBlock.DataContext);
			textBlock.DataContextChanged += gameAnnouncementListPage_obj8_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(textBlock, gameAnnouncementListPage_obj8_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(textBlock, gameAnnouncementListPage_obj8_Bindings);
			break;
		}
		case 10:
		{
			ListView listView = (ListView)target;
			GameAnnouncementListPage_obj10_Bindings gameAnnouncementListPage_obj10_Bindings = new GameAnnouncementListPage_obj10_Bindings();
			result = gameAnnouncementListPage_obj10_Bindings;
			gameAnnouncementListPage_obj10_Bindings.SetDataRoot(listView.DataContext);
			listView.DataContextChanged += gameAnnouncementListPage_obj10_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(listView, gameAnnouncementListPage_obj10_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(listView, gameAnnouncementListPage_obj10_Bindings);
			break;
		}
		case 14:
		{
			Grid grid = (Grid)target;
			GameAnnouncementListPage_obj14_Bindings gameAnnouncementListPage_obj14_Bindings = new GameAnnouncementListPage_obj14_Bindings();
			result = gameAnnouncementListPage_obj14_Bindings;
			gameAnnouncementListPage_obj14_Bindings.SetDataRoot(grid.DataContext);
			gameAnnouncementListPage_obj14_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += gameAnnouncementListPage_obj14_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, gameAnnouncementListPage_obj14_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, gameAnnouncementListPage_obj14_Bindings);
			break;
		}
		}
		return result;
	}
}
