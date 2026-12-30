using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Models;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_GachaDialogWinRTTypeDetails))]
public sealed class GachaDialog : ContentDialog, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IGachaDialog_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IGachaDialog_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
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

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(RangeBase obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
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
	private class GachaDialog_obj12_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaDialog_Bindings
	{
		private FiveStarRecord dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		private TextBlock obj15;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 12:
				obj12 = new WeakReference(target.As<Grid>());
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
				break;
			case 15:
				obj15 = target.As<TextBlock>();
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
					Grid grid = obj12.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<FiveStarRecord>(), 1 << phase);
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
				dataRoot = newDataRoot.As<FiveStarRecord>();
				return true;
			}
			return false;
		}

		private void Update_(FiveStarRecord obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_PityUsed(obj.PityUsed, phase);
				Update_Name(obj.Name, phase);
				Update_Time(obj.Time, phase);
			}
		}

		private void Update_PityUsed(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj.ToString(), null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}

		private void Update_Time(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj15, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class GachaDialog_obj4_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IGachaDialog_Bindings
	{
		private GachaStatistic dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj4;

		private TextBlock obj5;

		private ProgressBar obj6;

		private Run obj7;

		private TextBlock obj8;

		private Run obj9;

		private ListView obj10;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 4:
				obj4 = new WeakReference(target.As<Expander>());
				break;
			case 5:
				obj5 = target.As<TextBlock>();
				break;
			case 6:
				obj6 = target.As<ProgressBar>();
				break;
			case 7:
				obj7 = target.As<Run>();
				break;
			case 8:
				obj8 = target.As<TextBlock>();
				break;
			case 9:
				obj9 = target.As<Run>();
				break;
			case 10:
				obj10 = target.As<ListView>();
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
					Expander expander = obj4.Target as Expander;
					if (expander != null)
					{
						expander.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GachaStatistic>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GachaStatistic>();
				return true;
			}
			return false;
		}

		private void Update_(GachaStatistic obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_FiveStarCount(obj.FiveStarCount, phase);
				Update_CurrentPity(obj.CurrentPity, phase);
				Update_PoolName(obj.PoolName, phase);
				Update_TotalCount(obj.TotalCount, phase);
				Update_FiveStarRecords(obj.FiveStarRecords, phase);
			}
		}

		private void Update_FiveStarCount(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj5, obj.ToString(), null);
			}
		}

		private void Update_CurrentPity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj6, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj7, obj.ToString(), null);
			}
		}

		private void Update_PoolName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj8, obj, null);
			}
		}

		private void Update_TotalCount(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj9, obj.ToString(), null);
			}
		}

		private void Update_FiveStarRecords(List<FiveStarRecord> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj10, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class GachaDialog_obj1_Bindings : IComponentConnector, IGachaDialog_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class GachaDialog_obj1_BindingsTracking
		{
			private WeakReference<GachaDialog_obj1_Bindings> weakRefToBindingObj;

			private GachaViewModel cache_ViewModel;

			private ObservableCollection<GachaStatistic> cache_ViewModel_Statistics;

			public GachaDialog_obj1_BindingsTracking(GachaDialog_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<GachaDialog_obj1_Bindings>(obj);
			}

			public GachaDialog_obj1_Bindings TryGetBindingObject()
			{
				GachaDialog_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_Statistics(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				GachaDialog_obj1_Bindings gachaDialog_obj1_Bindings = TryGetBindingObject();
				if (gachaDialog_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				GachaViewModel gachaViewModel = sender as GachaViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_Statistics(gachaViewModel.Statistics, 1073741824);
						gachaDialog_obj1_Bindings.Update_ViewModel_InputUrl(gachaViewModel.InputUrl, 1073741824);
						gachaDialog_obj1_Bindings.Update_ViewModel_IsAnalyzing(gachaViewModel.IsAnalyzing, 1073741824);
						gachaDialog_obj1_Bindings.Update_ViewModel_StatusMessage(gachaViewModel.StatusMessage, 1073741824);
						gachaDialog_obj1_Bindings.Update_ViewModel_CaptureButtonText(gachaViewModel.CaptureButtonText, 1073741824);
						gachaDialog_obj1_Bindings.Update_ViewModel_CanExport(gachaViewModel.CanExport, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "Statistics":
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_Statistics(gachaViewModel.Statistics, 1073741824);
					}
					break;
				case "InputUrl":
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_InputUrl(gachaViewModel.InputUrl, 1073741824);
					}
					break;
				case "IsAnalyzing":
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_IsAnalyzing(gachaViewModel.IsAnalyzing, 1073741824);
					}
					break;
				case "StatusMessage":
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_StatusMessage(gachaViewModel.StatusMessage, 1073741824);
					}
					break;
				case "CaptureButtonText":
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_CaptureButtonText(gachaViewModel.CaptureButtonText, 1073741824);
					}
					break;
				case "CanExport":
					if (gachaViewModel != null)
					{
						gachaDialog_obj1_Bindings.Update_ViewModel_CanExport(gachaViewModel.CanExport, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_ViewModel(GachaViewModel obj)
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

			public void PropertyChanged_ViewModel_Statistics(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Statistics(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Statistics(ObservableCollection<GachaStatistic> obj)
			{
				if (obj != cache_ViewModel_Statistics)
				{
					if (cache_ViewModel_Statistics != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Statistics).PropertyChanged -= PropertyChanged_ViewModel_Statistics;
						((INotifyCollectionChanged)cache_ViewModel_Statistics).CollectionChanged -= CollectionChanged_ViewModel_Statistics;
						cache_ViewModel_Statistics = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Statistics = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Statistics;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Statistics;
					}
				}
			}

			public void RegisterTwoWayListener_16(TextBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(TextBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_16_Text();
				});
			}
		}

		private GachaDialog dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private ListView obj2;

		private TextBox obj16;

		private ProgressRing obj17;

		private TextBlock obj18;

		private Button obj19;

		private Button obj20;

		private Button obj21;

		private GachaDialog_obj1_BindingsTracking bindingsTracking;

		public GachaDialog_obj1_Bindings()
		{
			bindingsTracking = new GachaDialog_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<ListView>();
				break;
			case 16:
				obj16 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_16(obj16);
				break;
			case 17:
				obj17 = target.As<ProgressRing>();
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 19:
				obj19 = target.As<Button>();
				break;
			case 20:
				obj20 = target.As<Button>();
				break;
			case 21:
				obj21 = target.As<Button>();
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
				dataRoot = newDataRoot.As<GachaDialog>();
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

		private void Update_(GachaDialog obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(GachaViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_Statistics(obj.Statistics, phase);
					Update_ViewModel_InputUrl(obj.InputUrl, phase);
					Update_ViewModel_IsAnalyzing(obj.IsAnalyzing, phase);
					Update_ViewModel_StatusMessage(obj.StatusMessage, phase);
					Update_ViewModel_CaptureButtonText(obj.CaptureButtonText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ToggleCaptureCommand(obj.ToggleCaptureCommand, phase);
					Update_ViewModel_StartAnalysisCommand(obj.StartAnalysisCommand, phase);
					Update_ViewModel_ExportUigfCommand(obj.ExportUigfCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CanExport(obj.CanExport, phase);
				}
			}
		}

		private void Update_ViewModel_Statistics(ObservableCollection<GachaStatistic> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Statistics(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj2, obj, null);
			}
		}

		private void Update_ViewModel_InputUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj16, obj, null);
			}
		}

		private void Update_ViewModel_IsAnalyzing(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj17, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj19, (bool)LookupConverter("BoolNegationConverter").Convert(obj, typeof(bool), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj20, (bool)LookupConverter("BoolNegationConverter").Convert(obj, typeof(bool), null, null));
			}
		}

		private void Update_ViewModel_StatusMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_ViewModel_CaptureButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj19, obj, null);
			}
		}

		private void Update_ViewModel_ToggleCaptureCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj19, obj, null);
			}
		}

		private void Update_ViewModel_StartAnalysisCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj20, obj, null);
			}
		}

		private void Update_ViewModel_ExportUigfCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj21, obj, null);
			}
		}

		private void Update_ViewModel_CanExport(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj21, obj);
			}
		}

		private void UpdateTwoWay_16_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.InputUrl = obj16.Text;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IGachaDialog_Bindings Bindings;

	public GachaViewModel ViewModel { get; }

	public GachaDialog()
	{
		ViewModel = App.GetService<GachaViewModel>();
		InitializeComponent();
	}

	private async void GachaDialog_Loaded(object sender, RoutedEventArgs e)
	{
		if (ViewModel != null)
		{
			await ViewModel.OnViewLoadedAsync();
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Dialogs/GachaDialog.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 1)
		{
			target.As<ContentDialog>().Loaded += GachaDialog_Loaded;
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
			ContentDialog obj = (ContentDialog)target;
			GachaDialog_obj1_Bindings gachaDialog_obj1_Bindings = new GachaDialog_obj1_Bindings();
			result = gachaDialog_obj1_Bindings;
			gachaDialog_obj1_Bindings.SetDataRoot(this);
			gachaDialog_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = gachaDialog_obj1_Bindings;
			obj.Loading += gachaDialog_obj1_Bindings.Loading;
			break;
		}
		case 4:
		{
			Expander expander = (Expander)target;
			GachaDialog_obj4_Bindings gachaDialog_obj4_Bindings = new GachaDialog_obj4_Bindings();
			result = gachaDialog_obj4_Bindings;
			gachaDialog_obj4_Bindings.SetDataRoot(expander.DataContext);
			expander.DataContextChanged += gachaDialog_obj4_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(expander, gachaDialog_obj4_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(expander, gachaDialog_obj4_Bindings);
			break;
		}
		case 12:
		{
			Grid grid = (Grid)target;
			GachaDialog_obj12_Bindings gachaDialog_obj12_Bindings = new GachaDialog_obj12_Bindings();
			result = gachaDialog_obj12_Bindings;
			gachaDialog_obj12_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += gachaDialog_obj12_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, gachaDialog_obj12_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, gachaDialog_obj12_Bindings);
			break;
		}
		}
		return result;
	}
}
