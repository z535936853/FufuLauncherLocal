using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Graphics;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class ServiceStatusWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IServiceStatusWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IServiceStatusWindow_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(Shape obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Fill = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_DataContext(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.DataContext = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class ServiceStatusWindow_obj17_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IServiceStatusWindow_Bindings
	{
		private ServiceStatusMonitor dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj17;

		private ServiceUptimeGraph obj18;

		private Ellipse obj19;

		private Button obj20;

		private TextBlock obj21;

		private TextBlock obj22;

		private TextBlock obj23;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 17:
				obj17 = new WeakReference(target.As<Grid>());
				break;
			case 18:
				obj18 = target.As<ServiceUptimeGraph>();
				break;
			case 19:
				obj19 = target.As<Ellipse>();
				break;
			case 20:
				obj20 = target.As<Button>();
				break;
			case 21:
				obj21 = target.As<TextBlock>();
				break;
			case 22:
				obj22 = target.As<TextBlock>();
				break;
			case 23:
				obj23 = target.As<TextBlock>();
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
					Grid grid = obj17.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ServiceStatusMonitor>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ServiceStatusMonitor>();
				return true;
			}
			return false;
		}

		private void Update_(ServiceStatusMonitor obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_StatusBrush(obj.StatusBrush, phase);
				Update_Uptime90Text(obj.Uptime90Text, phase);
				Update_Name(obj.Name, phase);
				Update_CaptionText(obj.CaptionText, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_DataContext(obj18, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_DataContext(obj20, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj20, obj, null);
			}
		}

		private void Update_StatusBrush(Brush obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(obj19, obj, null);
			}
		}

		private void Update_Uptime90Text(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj22, obj, null);
			}
		}

		private void Update_CaptionText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj23, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class ServiceStatusWindow_obj1_Bindings : IComponentConnector, IServiceStatusWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class ServiceStatusWindow_obj1_BindingsTracking
		{
			private WeakReference<ServiceStatusWindow_obj1_Bindings> weakRefToBindingObj;

			private ServiceStatusViewModel cache_ViewModel;

			private ObservableCollection<ServiceStatusMonitor> cache_ViewModel_Monitors;

			public ServiceStatusWindow_obj1_BindingsTracking(ServiceStatusWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<ServiceStatusWindow_obj1_Bindings>(obj);
			}

			public ServiceStatusWindow_obj1_Bindings TryGetBindingObject()
			{
				ServiceStatusWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_Monitors(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				ServiceStatusWindow_obj1_Bindings serviceStatusWindow_obj1_Bindings = TryGetBindingObject();
				if (serviceStatusWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ServiceStatusViewModel serviceStatusViewModel = sender as ServiceStatusViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (serviceStatusViewModel != null)
					{
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowContentVisibility(serviceStatusViewModel.ShowContentVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowLoadingVisibility(serviceStatusViewModel.ShowLoadingVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_ErrorMessage(serviceStatusViewModel.ErrorMessage, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_HasErrorVisibility(serviceStatusViewModel.HasErrorVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowSummaryVisibility(serviceStatusViewModel.ShowSummaryVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_Monitors(serviceStatusViewModel.Monitors, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowEmptyVisibility(serviceStatusViewModel.ShowEmptyVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowFooterVisibility(serviceStatusViewModel.ShowFooterVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_IsLoadingMore(serviceStatusViewModel.IsLoadingMore, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_LoadingMoreVisibility(serviceStatusViewModel.LoadingMoreVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_CanLoadMore(serviceStatusViewModel.CanLoadMore, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_PausedCountText(serviceStatusViewModel.PausedCountText, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_OutageCountText(serviceStatusViewModel.OutageCountText, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_OperationalCountText(serviceStatusViewModel.OperationalCountText, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_OverallBrush(serviceStatusViewModel.OverallBrush, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_CanRefresh(serviceStatusViewModel.CanRefresh, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_RefreshIconVisibility(serviceStatusViewModel.RefreshIconVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_IsLoading(serviceStatusViewModel.IsLoading, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_RefreshProgressVisibility(serviceStatusViewModel.RefreshProgressVisibility, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_UptimeText(serviceStatusViewModel.UptimeText, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_OverallTitle(serviceStatusViewModel.OverallTitle, 1073741824);
						serviceStatusWindow_obj1_Bindings.Update_ViewModel_OverallCaption(serviceStatusViewModel.OverallCaption, 1073741824);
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
					case 21:
						switch (propertyName[4])
						{
						case 'C':
							if (propertyName == "ShowContentVisibility" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowContentVisibility(serviceStatusViewModel.ShowContentVisibility, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "ShowLoadingVisibility" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowLoadingVisibility(serviceStatusViewModel.ShowLoadingVisibility, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "ShowSummaryVisibility" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowSummaryVisibility(serviceStatusViewModel.ShowSummaryVisibility, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "LoadingMoreVisibility" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_LoadingMoreVisibility(serviceStatusViewModel.LoadingMoreVisibility, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "RefreshIconVisibility" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_RefreshIconVisibility(serviceStatusViewModel.RefreshIconVisibility, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[7])
						{
						case 's':
							if (propertyName == "ErrorMessage" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_ErrorMessage(serviceStatusViewModel.ErrorMessage, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "OverallBrush" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_OverallBrush(serviceStatusViewModel.OverallBrush, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "OverallTitle" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_OverallTitle(serviceStatusViewModel.OverallTitle, 1073741824);
							}
							break;
						}
						break;
					case 20:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "ShowFooterVisibility" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowFooterVisibility(serviceStatusViewModel.ShowFooterVisibility, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "OperationalCountText" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_OperationalCountText(serviceStatusViewModel.OperationalCountText, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[0])
						{
						case 'P':
							if (propertyName == "PausedCountText" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_PausedCountText(serviceStatusViewModel.PausedCountText, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "OutageCountText" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_OutageCountText(serviceStatusViewModel.OutageCountText, 1073741824);
							}
							break;
						}
						break;
					case 10:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "CanRefresh" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_CanRefresh(serviceStatusViewModel.CanRefresh, 1073741824);
							}
							break;
						case 'U':
							if (propertyName == "UptimeText" && serviceStatusViewModel != null)
							{
								serviceStatusWindow_obj1_Bindings.Update_ViewModel_UptimeText(serviceStatusViewModel.UptimeText, 1073741824);
							}
							break;
						}
						break;
					case 18:
						if (propertyName == "HasErrorVisibility" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_HasErrorVisibility(serviceStatusViewModel.HasErrorVisibility, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "Monitors" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_Monitors(serviceStatusViewModel.Monitors, 1073741824);
						}
						break;
					case 19:
						if (propertyName == "ShowEmptyVisibility" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_ShowEmptyVisibility(serviceStatusViewModel.ShowEmptyVisibility, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "IsLoadingMore" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_IsLoadingMore(serviceStatusViewModel.IsLoadingMore, 1073741824);
						}
						break;
					case 11:
						if (propertyName == "CanLoadMore" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_CanLoadMore(serviceStatusViewModel.CanLoadMore, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "IsLoading" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_IsLoading(serviceStatusViewModel.IsLoading, 1073741824);
						}
						break;
					case 25:
						if (propertyName == "RefreshProgressVisibility" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_RefreshProgressVisibility(serviceStatusViewModel.RefreshProgressVisibility, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "OverallCaption" && serviceStatusViewModel != null)
						{
							serviceStatusWindow_obj1_Bindings.Update_ViewModel_OverallCaption(serviceStatusViewModel.OverallCaption, 1073741824);
						}
						break;
					case 16:
					case 17:
					case 22:
					case 23:
					case 24:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(ServiceStatusViewModel obj)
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

			public void PropertyChanged_ViewModel_Monitors(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Monitors(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Monitors(ObservableCollection<ServiceStatusMonitor> obj)
			{
				if (obj != cache_ViewModel_Monitors)
				{
					if (cache_ViewModel_Monitors != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Monitors).PropertyChanged -= PropertyChanged_ViewModel_Monitors;
						((INotifyCollectionChanged)cache_ViewModel_Monitors).CollectionChanged -= CollectionChanged_ViewModel_Monitors;
						cache_ViewModel_Monitors = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Monitors = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Monitors;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Monitors;
					}
				}
			}
		}

		private ServiceStatusWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ScrollViewer obj4;

		private Grid obj5;

		private InfoBar obj6;

		private Grid obj7;

		private Grid obj8;

		private Rectangle obj9;

		private Grid obj10;

		private ItemsRepeater obj11;

		private StackPanel obj12;

		private StackPanel obj13;

		private ProgressRing obj14;

		private Button obj15;

		private TextBlock obj24;

		private TextBlock obj25;

		private TextBlock obj26;

		private Ellipse obj27;

		private Button obj28;

		private FontIcon obj29;

		private ProgressRing obj30;

		private TextBlock obj31;

		private TextBlock obj32;

		private TextBlock obj33;

		private Button obj34;

		private ServiceStatusWindow_obj1_BindingsTracking bindingsTracking;

		public ServiceStatusWindow_obj1_Bindings()
		{
			bindingsTracking = new ServiceStatusWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 4:
				obj4 = target.As<ScrollViewer>();
				break;
			case 5:
				obj5 = target.As<Grid>();
				break;
			case 6:
				obj6 = target.As<InfoBar>();
				break;
			case 7:
				obj7 = target.As<Grid>();
				break;
			case 8:
				obj8 = target.As<Grid>();
				break;
			case 9:
				obj9 = target.As<Rectangle>();
				break;
			case 10:
				obj10 = target.As<Grid>();
				break;
			case 11:
				obj11 = target.As<ItemsRepeater>();
				break;
			case 12:
				obj12 = target.As<StackPanel>();
				break;
			case 13:
				obj13 = target.As<StackPanel>();
				break;
			case 14:
				obj14 = target.As<ProgressRing>();
				break;
			case 15:
				obj15 = target.As<Button>();
				break;
			case 24:
				obj24 = target.As<TextBlock>();
				break;
			case 25:
				obj25 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<TextBlock>();
				break;
			case 27:
				obj27 = target.As<Ellipse>();
				break;
			case 28:
				obj28 = target.As<Button>();
				break;
			case 29:
				obj29 = target.As<FontIcon>();
				break;
			case 30:
				obj30 = target.As<ProgressRing>();
				break;
			case 31:
				obj31 = target.As<TextBlock>();
				break;
			case 32:
				obj32 = target.As<TextBlock>();
				break;
			case 33:
				obj33 = target.As<TextBlock>();
				break;
			case 34:
				obj34 = target.As<Button>();
				break;
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 23:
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
				dataRoot = newDataRoot.As<ServiceStatusWindow>();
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

		private void Update_(ServiceStatusWindow obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(ServiceStatusViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ShowContentVisibility(obj.ShowContentVisibility, phase);
					Update_ViewModel_ShowLoadingVisibility(obj.ShowLoadingVisibility, phase);
					Update_ViewModel_ErrorMessage(obj.ErrorMessage, phase);
					Update_ViewModel_HasErrorVisibility(obj.HasErrorVisibility, phase);
					Update_ViewModel_ShowSummaryVisibility(obj.ShowSummaryVisibility, phase);
					Update_ViewModel_Monitors(obj.Monitors, phase);
					Update_ViewModel_ShowEmptyVisibility(obj.ShowEmptyVisibility, phase);
					Update_ViewModel_ShowFooterVisibility(obj.ShowFooterVisibility, phase);
					Update_ViewModel_IsLoadingMore(obj.IsLoadingMore, phase);
					Update_ViewModel_LoadingMoreVisibility(obj.LoadingMoreVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LoadMoreCommand(obj.LoadMoreCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CanLoadMore(obj.CanLoadMore, phase);
					Update_ViewModel_PausedCountText(obj.PausedCountText, phase);
					Update_ViewModel_OutageCountText(obj.OutageCountText, phase);
					Update_ViewModel_OperationalCountText(obj.OperationalCountText, phase);
					Update_ViewModel_OverallBrush(obj.OverallBrush, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RefreshCommand(obj.RefreshCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CanRefresh(obj.CanRefresh, phase);
					Update_ViewModel_RefreshIconVisibility(obj.RefreshIconVisibility, phase);
					Update_ViewModel_IsLoading(obj.IsLoading, phase);
					Update_ViewModel_RefreshProgressVisibility(obj.RefreshProgressVisibility, phase);
					Update_ViewModel_UptimeText(obj.UptimeText, phase);
					Update_ViewModel_OverallTitle(obj.OverallTitle, phase);
					Update_ViewModel_OverallCaption(obj.OverallCaption, phase);
				}
			}
		}

		private void Update_ViewModel_ShowContentVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, obj);
			}
		}

		private void Update_ViewModel_ShowLoadingVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_ViewModel_ErrorMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj6, obj, null);
			}
		}

		private void Update_ViewModel_HasErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, obj);
			}
		}

		private void Update_ViewModel_ShowSummaryVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj7, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj9, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj10, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_ViewModel_Monitors(ObservableCollection<ServiceStatusMonitor> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Monitors(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj11, obj, null);
			}
		}

		private void Update_ViewModel_ShowEmptyVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void Update_ViewModel_ShowFooterVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, obj);
			}
		}

		private void Update_ViewModel_IsLoadingMore(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj14, obj);
			}
		}

		private void Update_ViewModel_LoadingMoreVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, obj);
			}
		}

		private void Update_ViewModel_LoadMoreCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj15, obj, null);
			}
		}

		private void Update_ViewModel_CanLoadMore(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj15, obj);
			}
		}

		private void Update_ViewModel_PausedCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj24, obj, null);
			}
		}

		private void Update_ViewModel_OutageCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}

		private void Update_ViewModel_OperationalCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_ViewModel_OverallBrush(Brush obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(obj27, obj, null);
			}
		}

		private void Update_ViewModel_RefreshCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj28, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj34, obj, null);
			}
		}

		private void Update_ViewModel_CanRefresh(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj28, obj);
			}
		}

		private void Update_ViewModel_RefreshIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj29, obj);
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj30, obj);
			}
		}

		private void Update_ViewModel_RefreshProgressVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj30, obj);
			}
		}

		private void Update_ViewModel_UptimeText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
			}
		}

		private void Update_ViewModel_OverallTitle(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj32, obj, null);
			}
		}

		private void Update_ViewModel_OverallCaption(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
			}
		}
	}

	private static ServiceStatusWindow? _current;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IServiceStatusWindow_Bindings Bindings;

	public ServiceStatusViewModel ViewModel { get; }

	public static void ShowOrActivate()
	{
		if (_current != null)
		{
			_current.Activate();
			return;
		}
		ServiceStatusWindow serviceStatusWindow = new ServiceStatusWindow();
		serviceStatusWindow.Closed += delegate
		{
			_current = null;
		};
		_current = serviceStatusWindow;
		serviceStatusWindow.Activate();
	}

	public ServiceStatusWindow()
	{
		ViewModel = new ServiceStatusViewModel();
		InitializeComponent();
		base.Title = "ServiceStatus_WindowTitle".GetLocalized();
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
		ViewModel.RefreshCommand.Execute(null);
	}

	private void ConfigureWindow()
	{
		try
		{
			AppWindow appWindow = base.AppWindow;
			if (!(appWindow == null))
			{
				string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets", "WindowIcon.ico");
				if (File.Exists(text))
				{
					appWindow.SetIcon(text);
				}
				double scaleFactor = WindowManagerHelper.GetScaleFactor(this);
				int num = (int)Math.Round(480.0 * scaleFactor);
				int num2 = (int)Math.Round(400.0 * scaleFactor);
				int num3 = (int)Math.Round(1168.0 * scaleFactor);
				int num4 = (int)Math.Round(720.0 * scaleFactor);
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

	private void OnOpenDetailClick(object sender, RoutedEventArgs e)
	{
		OpenDetail(sender);
	}

	private static void OpenDetail(object sender)
	{
		if (sender is FrameworkElement frameworkElement)
		{
			ServiceStatusMonitor serviceStatusMonitor = (frameworkElement.Tag as ServiceStatusMonitor) ?? (frameworkElement.DataContext as ServiceStatusMonitor);
			if (serviceStatusMonitor != null)
			{
				ServiceMonitorDetailWindow.ShowOrActivate(serviceStatusMonitor.MonitorId, serviceStatusMonitor.Name);
			}
		}
	}

	private void OnClosed(object sender, WindowEventArgs args)
	{
		ViewModel.Cancel();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/ServiceStatusWindow.xaml");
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
		case 20:
			target.As<Button>().Click += OnOpenDetailClick;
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
			ServiceStatusWindow_obj1_Bindings serviceStatusWindow_obj1_Bindings = new ServiceStatusWindow_obj1_Bindings();
			result = serviceStatusWindow_obj1_Bindings;
			serviceStatusWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = serviceStatusWindow_obj1_Bindings;
			obj.Activated += serviceStatusWindow_obj1_Bindings.Activated;
			break;
		}
		case 17:
		{
			Grid grid = (Grid)target;
			ServiceStatusWindow_obj17_Bindings serviceStatusWindow_obj17_Bindings = new ServiceStatusWindow_obj17_Bindings();
			result = serviceStatusWindow_obj17_Bindings;
			serviceStatusWindow_obj17_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += serviceStatusWindow_obj17_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, serviceStatusWindow_obj17_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, serviceStatusWindow_obj17_Bindings);
			break;
		}
		}
		return result;
	}
}
