using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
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
public sealed class ServiceMonitorDetailWindow : Window, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IServiceMonitorDetailWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IServiceMonitorDetailWindow_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_DataContext(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.DataContext = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(Shape obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Fill = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class ServiceMonitorDetailWindow_obj15_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IServiceMonitorDetailWindow_Bindings
	{
		private ServiceMonitorEvent dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj15;

		private Ellipse obj16;

		private TextBlock obj17;

		private TextBlock obj18;

		private TextBlock obj19;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 15:
				obj15 = new WeakReference(target.As<Grid>());
				break;
			case 16:
				obj16 = target.As<Ellipse>();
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
					Grid grid = obj15.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<ServiceMonitorEvent>(), 1 << phase);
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
				dataRoot = newDataRoot.As<ServiceMonitorEvent>();
				return true;
			}
			return false;
		}

		private void Update_(ServiceMonitorEvent obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_StatusBrush(obj.StatusBrush, phase);
				Update_TimeText(obj.TimeText, phase);
				Update_StatusText(obj.StatusText, phase);
				Update_DetailText(obj.DetailText, phase);
				Update_DetailVisibility(obj.DetailVisibility, phase);
			}
		}

		private void Update_StatusBrush(Brush obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(obj16, obj, null);
			}
		}

		private void Update_TimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj17, obj, null);
			}
		}

		private void Update_StatusText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_DetailText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_DetailVisibility(Visibility obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj19, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class ServiceMonitorDetailWindow_obj1_Bindings : IComponentConnector, IServiceMonitorDetailWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class ServiceMonitorDetailWindow_obj1_BindingsTracking
		{
			private WeakReference<ServiceMonitorDetailWindow_obj1_Bindings> weakRefToBindingObj;

			private ServiceMonitorDetailViewModel cache_ViewModel;

			private ObservableCollection<ServiceMonitorEvent> cache_ViewModel_VisibleEvents;

			public ServiceMonitorDetailWindow_obj1_BindingsTracking(ServiceMonitorDetailWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<ServiceMonitorDetailWindow_obj1_Bindings>(obj);
			}

			public ServiceMonitorDetailWindow_obj1_Bindings TryGetBindingObject()
			{
				ServiceMonitorDetailWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_VisibleEvents(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				ServiceMonitorDetailWindow_obj1_Bindings serviceMonitorDetailWindow_obj1_Bindings = TryGetBindingObject();
				if (serviceMonitorDetailWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ServiceMonitorDetailViewModel serviceMonitorDetailViewModel = sender as ServiceMonitorDetailViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (serviceMonitorDetailViewModel != null)
					{
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ContentVisibility(serviceMonitorDetailViewModel.ContentVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_LoadingVisibility(serviceMonitorDetailViewModel.LoadingVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ErrorMessage(serviceMonitorDetailViewModel.ErrorMessage, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ErrorVisibility(serviceMonitorDetailViewModel.ErrorVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_DetailVisibility(serviceMonitorDetailViewModel.DetailVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime90Text(serviceMonitorDetailViewModel.Uptime90Text, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Detail(serviceMonitorDetailViewModel.Detail, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_VisibleEvents(serviceMonitorDetailViewModel.VisibleEvents, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_EventsVisibility(serviceMonitorDetailViewModel.EventsVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_NoEventsVisibility(serviceMonitorDetailViewModel.NoEventsVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ShowMoreVisibility(serviceMonitorDetailViewModel.ShowMoreVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_TotalChecksText(serviceMonitorDetailViewModel.TotalChecksText, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_MinResponseText(serviceMonitorDetailViewModel.MinResponseText, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_MaxResponseText(serviceMonitorDetailViewModel.MaxResponseText, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_AverageResponseText(serviceMonitorDetailViewModel.AverageResponseText, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime30Text(serviceMonitorDetailViewModel.Uptime30Text, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime7Text(serviceMonitorDetailViewModel.Uptime7Text, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime1Text(serviceMonitorDetailViewModel.Uptime1Text, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_StatusBrush(serviceMonitorDetailViewModel.StatusBrush, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_CanRefresh(serviceMonitorDetailViewModel.CanRefresh, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_RefreshIconVisibility(serviceMonitorDetailViewModel.RefreshIconVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_IsLoading(serviceMonitorDetailViewModel.IsLoading, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_RefreshProgressVisibility(serviceMonitorDetailViewModel.RefreshProgressVisibility, 1073741824);
						serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_HeaderCaption(serviceMonitorDetailViewModel.HeaderCaption, 1073741824);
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
					case 17:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "ContentVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ContentVisibility(serviceMonitorDetailViewModel.ContentVisibility, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LoadingVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_LoadingVisibility(serviceMonitorDetailViewModel.LoadingVisibility, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[6])
						{
						case 'e':
							if (propertyName == "ErrorMessage" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ErrorMessage(serviceMonitorDetailViewModel.ErrorMessage, 1073741824);
							}
							break;
						case '9':
							if (propertyName == "Uptime90Text" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime90Text(serviceMonitorDetailViewModel.Uptime90Text, 1073741824);
							}
							break;
						case '3':
							if (propertyName == "Uptime30Text" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime30Text(serviceMonitorDetailViewModel.Uptime30Text, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[1])
						{
						case 'r':
							if (propertyName == "ErrorVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ErrorVisibility(serviceMonitorDetailViewModel.ErrorVisibility, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "TotalChecksText" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_TotalChecksText(serviceMonitorDetailViewModel.TotalChecksText, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "MinResponseText" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_MinResponseText(serviceMonitorDetailViewModel.MinResponseText, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "MaxResponseText" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_MaxResponseText(serviceMonitorDetailViewModel.MaxResponseText, 1073741824);
							}
							break;
						}
						break;
					case 16:
						switch (propertyName[0])
						{
						case 'D':
							if (propertyName == "DetailVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_DetailVisibility(serviceMonitorDetailViewModel.DetailVisibility, 1073741824);
							}
							break;
						case 'E':
							if (propertyName == "EventsVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_EventsVisibility(serviceMonitorDetailViewModel.EventsVisibility, 1073741824);
							}
							break;
						}
						break;
					case 13:
						switch (propertyName[0])
						{
						case 'V':
							if (propertyName == "VisibleEvents" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_VisibleEvents(serviceMonitorDetailViewModel.VisibleEvents, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HeaderCaption" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_HeaderCaption(serviceMonitorDetailViewModel.HeaderCaption, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[0])
						{
						case 'N':
							if (propertyName == "NoEventsVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_NoEventsVisibility(serviceMonitorDetailViewModel.NoEventsVisibility, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "ShowMoreVisibility" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_ShowMoreVisibility(serviceMonitorDetailViewModel.ShowMoreVisibility, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[6])
						{
						case '7':
							if (propertyName == "Uptime7Text" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime7Text(serviceMonitorDetailViewModel.Uptime7Text, 1073741824);
							}
							break;
						case '1':
							if (propertyName == "Uptime1Text" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Uptime1Text(serviceMonitorDetailViewModel.Uptime1Text, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "StatusBrush" && serviceMonitorDetailViewModel != null)
							{
								serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_StatusBrush(serviceMonitorDetailViewModel.StatusBrush, 1073741824);
							}
							break;
						}
						break;
					case 6:
						if (propertyName == "Detail" && serviceMonitorDetailViewModel != null)
						{
							serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_Detail(serviceMonitorDetailViewModel.Detail, 1073741824);
						}
						break;
					case 19:
						if (propertyName == "AverageResponseText" && serviceMonitorDetailViewModel != null)
						{
							serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_AverageResponseText(serviceMonitorDetailViewModel.AverageResponseText, 1073741824);
						}
						break;
					case 10:
						if (propertyName == "CanRefresh" && serviceMonitorDetailViewModel != null)
						{
							serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_CanRefresh(serviceMonitorDetailViewModel.CanRefresh, 1073741824);
						}
						break;
					case 21:
						if (propertyName == "RefreshIconVisibility" && serviceMonitorDetailViewModel != null)
						{
							serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_RefreshIconVisibility(serviceMonitorDetailViewModel.RefreshIconVisibility, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "IsLoading" && serviceMonitorDetailViewModel != null)
						{
							serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_IsLoading(serviceMonitorDetailViewModel.IsLoading, 1073741824);
						}
						break;
					case 25:
						if (propertyName == "RefreshProgressVisibility" && serviceMonitorDetailViewModel != null)
						{
							serviceMonitorDetailWindow_obj1_Bindings.Update_ViewModel_RefreshProgressVisibility(serviceMonitorDetailViewModel.RefreshProgressVisibility, 1073741824);
						}
						break;
					case 7:
					case 8:
					case 14:
					case 20:
					case 22:
					case 23:
					case 24:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(ServiceMonitorDetailViewModel obj)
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

			public void PropertyChanged_ViewModel_VisibleEvents(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_VisibleEvents(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_VisibleEvents(ObservableCollection<ServiceMonitorEvent> obj)
			{
				if (obj != cache_ViewModel_VisibleEvents)
				{
					if (cache_ViewModel_VisibleEvents != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_VisibleEvents).PropertyChanged -= PropertyChanged_ViewModel_VisibleEvents;
						((INotifyCollectionChanged)cache_ViewModel_VisibleEvents).CollectionChanged -= CollectionChanged_ViewModel_VisibleEvents;
						cache_ViewModel_VisibleEvents = null;
					}
					if (obj != null)
					{
						cache_ViewModel_VisibleEvents = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_VisibleEvents;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_VisibleEvents;
					}
				}
			}
		}

		private ServiceMonitorDetailWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ScrollViewer obj4;

		private Grid obj5;

		private InfoBar obj7;

		private StackPanel obj8;

		private TextBlock obj9;

		private ServiceUptimeGraph obj10;

		private ServiceResponseTimeGraph obj11;

		private ItemsRepeater obj12;

		private TextBlock obj13;

		private HyperlinkButton obj20;

		private TextBlock obj21;

		private TextBlock obj22;

		private TextBlock obj23;

		private TextBlock obj24;

		private TextBlock obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private TextBlock obj28;

		private Ellipse obj29;

		private Button obj30;

		private FontIcon obj31;

		private ProgressRing obj32;

		private TextBlock obj33;

		private TextBlock obj34;

		private Button obj35;

		private TextBlock obj36;

		private ServiceMonitorDetailWindow_obj1_BindingsTracking bindingsTracking;

		public ServiceMonitorDetailWindow_obj1_Bindings()
		{
			bindingsTracking = new ServiceMonitorDetailWindow_obj1_BindingsTracking(this);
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
			case 7:
				obj7 = target.As<InfoBar>();
				break;
			case 8:
				obj8 = target.As<StackPanel>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<ServiceUptimeGraph>();
				break;
			case 11:
				obj11 = target.As<ServiceResponseTimeGraph>();
				break;
			case 12:
				obj12 = target.As<ItemsRepeater>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 20:
				obj20 = target.As<HyperlinkButton>();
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
				obj27 = target.As<TextBlock>();
				break;
			case 28:
				obj28 = target.As<TextBlock>();
				break;
			case 29:
				obj29 = target.As<Ellipse>();
				break;
			case 30:
				obj30 = target.As<Button>();
				break;
			case 31:
				obj31 = target.As<FontIcon>();
				break;
			case 32:
				obj32 = target.As<ProgressRing>();
				break;
			case 33:
				obj33 = target.As<TextBlock>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 35:
				obj35 = target.As<Button>();
				break;
			case 36:
				obj36 = target.As<TextBlock>();
				break;
			case 6:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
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
				dataRoot = newDataRoot.As<ServiceMonitorDetailWindow>();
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

		private void Update_(ServiceMonitorDetailWindow obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(ServiceMonitorDetailViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ContentVisibility(obj.ContentVisibility, phase);
					Update_ViewModel_LoadingVisibility(obj.LoadingVisibility, phase);
					Update_ViewModel_ErrorMessage(obj.ErrorMessage, phase);
					Update_ViewModel_ErrorVisibility(obj.ErrorVisibility, phase);
					Update_ViewModel_DetailVisibility(obj.DetailVisibility, phase);
					Update_ViewModel_Uptime90Text(obj.Uptime90Text, phase);
					Update_ViewModel_Detail(obj.Detail, phase);
					Update_ViewModel_VisibleEvents(obj.VisibleEvents, phase);
					Update_ViewModel_EventsVisibility(obj.EventsVisibility, phase);
					Update_ViewModel_NoEventsVisibility(obj.NoEventsVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ShowMoreEventsCommand(obj.ShowMoreEventsCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ShowMoreVisibility(obj.ShowMoreVisibility, phase);
					Update_ViewModel_TotalChecksText(obj.TotalChecksText, phase);
					Update_ViewModel_MinResponseText(obj.MinResponseText, phase);
					Update_ViewModel_MaxResponseText(obj.MaxResponseText, phase);
					Update_ViewModel_AverageResponseText(obj.AverageResponseText, phase);
					Update_ViewModel_Uptime30Text(obj.Uptime30Text, phase);
					Update_ViewModel_Uptime7Text(obj.Uptime7Text, phase);
					Update_ViewModel_Uptime1Text(obj.Uptime1Text, phase);
					Update_ViewModel_StatusBrush(obj.StatusBrush, phase);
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
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_MonitorName(obj.MonitorName, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HeaderCaption(obj.HeaderCaption, phase);
				}
			}
		}

		private void Update_ViewModel_ContentVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, obj);
			}
		}

		private void Update_ViewModel_LoadingVisibility(Visibility obj, int phase)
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
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj7, obj, null);
			}
		}

		private void Update_ViewModel_ErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj7, obj);
			}
		}

		private void Update_ViewModel_DetailVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
			}
		}

		private void Update_ViewModel_Uptime90Text(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj25, obj, null);
			}
		}

		private void Update_ViewModel_Detail(ServiceMonitorDetail obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_DataContext(obj10, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_DataContext(obj11, obj, null);
			}
		}

		private void Update_ViewModel_VisibleEvents(ObservableCollection<ServiceMonitorEvent> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_VisibleEvents(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj12, obj, null);
			}
		}

		private void Update_ViewModel_EventsVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, obj);
			}
		}

		private void Update_ViewModel_NoEventsVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, obj);
			}
		}

		private void Update_ViewModel_ShowMoreEventsCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj20, obj, null);
			}
		}

		private void Update_ViewModel_ShowMoreVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, obj);
			}
		}

		private void Update_ViewModel_TotalChecksText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}

		private void Update_ViewModel_MinResponseText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj22, obj, null);
			}
		}

		private void Update_ViewModel_MaxResponseText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj23, obj, null);
			}
		}

		private void Update_ViewModel_AverageResponseText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj24, obj, null);
			}
		}

		private void Update_ViewModel_Uptime30Text(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_ViewModel_Uptime7Text(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_ViewModel_Uptime1Text(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj28, obj, null);
			}
		}

		private void Update_ViewModel_StatusBrush(Brush obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(obj29, obj, null);
			}
		}

		private void Update_ViewModel_RefreshCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj30, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj35, obj, null);
			}
		}

		private void Update_ViewModel_CanRefresh(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj30, obj);
			}
		}

		private void Update_ViewModel_RefreshIconVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj31, obj);
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj32, obj);
			}
		}

		private void Update_ViewModel_RefreshProgressVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, obj);
			}
		}

		private void Update_ViewModel_MonitorName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj36, obj, null);
			}
		}

		private void Update_ViewModel_HeaderCaption(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
			}
		}
	}

	private static readonly Dictionary<int, ServiceMonitorDetailWindow> OpenWindows = new Dictionary<int, ServiceMonitorDetailWindow>();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IServiceMonitorDetailWindow_Bindings Bindings;

	public ServiceMonitorDetailViewModel ViewModel { get; }

	public static void ShowOrActivate(int monitorId, string monitorName)
	{
		if (OpenWindows.TryGetValue(monitorId, out ServiceMonitorDetailWindow value))
		{
			value.Activate();
			return;
		}
		ServiceMonitorDetailWindow serviceMonitorDetailWindow = new ServiceMonitorDetailWindow(monitorId, monitorName);
		serviceMonitorDetailWindow.Closed += delegate
		{
			OpenWindows.Remove(monitorId);
		};
		OpenWindows[monitorId] = serviceMonitorDetailWindow;
		serviceMonitorDetailWindow.Activate();
	}

	public ServiceMonitorDetailWindow(int monitorId, string monitorName)
	{
		ViewModel = new ServiceMonitorDetailViewModel(monitorId, monitorName);
		InitializeComponent();
		base.Title = monitorName;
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
				int num = (int)Math.Round(640.0 * scaleFactor);
				int num2 = (int)Math.Round(520.0 * scaleFactor);
				int num3 = (int)Math.Round(1000.0 * scaleFactor);
				int num4 = (int)Math.Round(800.0 * scaleFactor);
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

	private void OnBackClick(object sender, RoutedEventArgs e)
	{
		ServiceStatusWindow.ShowOrActivate();
		Close();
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/ServiceMonitorDetailWindow.xaml");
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
		case 6:
			target.As<HyperlinkButton>().Click += OnBackClick;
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
			ServiceMonitorDetailWindow_obj1_Bindings serviceMonitorDetailWindow_obj1_Bindings = new ServiceMonitorDetailWindow_obj1_Bindings();
			result = serviceMonitorDetailWindow_obj1_Bindings;
			serviceMonitorDetailWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = serviceMonitorDetailWindow_obj1_Bindings;
			obj.Activated += serviceMonitorDetailWindow_obj1_Bindings.Activated;
			break;
		}
		case 15:
		{
			Grid grid = (Grid)target;
			ServiceMonitorDetailWindow_obj15_Bindings serviceMonitorDetailWindow_obj15_Bindings = new ServiceMonitorDetailWindow_obj15_Bindings();
			result = serviceMonitorDetailWindow_obj15_Bindings;
			serviceMonitorDetailWindow_obj15_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += serviceMonitorDetailWindow_obj15_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, serviceMonitorDetailWindow_obj15_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, serviceMonitorDetailWindow_obj15_Bindings);
			break;
		}
		}
		return result;
	}
}
