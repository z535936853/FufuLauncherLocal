using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Services;
using FufuLauncher.Services.CycleChallenge;
using FufuLauncher.ViewModels;
using FufuLauncher.Views.Controls.CycleChallenge;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class CycleChallengePage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ICycleChallengePage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ICycleChallengePage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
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

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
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

		public static void Set_FufuLauncher_Views_GameRoleSelector_Scope(GameRoleSelector obj, GameRoleScope value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (GameRoleScope)XamlBindingHelper.ConvertValue(typeof(GameRoleScope), targetNullValue);
			}
			obj.Scope = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class CycleChallengePage_obj31_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ICycleChallengePage_Bindings
	{
		private CycleChallengePeriodOption dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj31;

		private Border obj32;

		private Border obj33;

		private TextBlock obj34;

		private TextBlock obj35;

		private TextBlock obj36;

		private TextBlock obj37;

		private TextBlock obj38;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 31:
				obj31 = new WeakReference(target.As<Grid>());
				break;
			case 32:
				obj32 = target.As<Border>();
				break;
			case 33:
				obj33 = target.As<Border>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 35:
				obj35 = target.As<TextBlock>();
				break;
			case 36:
				obj36 = target.As<TextBlock>();
				break;
			case 37:
				obj37 = target.As<TextBlock>();
				break;
			case 38:
				obj38 = target.As<TextBlock>();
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
					Grid grid = obj31.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<CycleChallengePeriodOption>(), 1 << phase);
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
				dataRoot = newDataRoot.As<CycleChallengePeriodOption>();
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

		private void Update_(CycleChallengePeriodOption obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_IsActive(obj.IsActive, phase);
				Update_ShowInactiveStatus(obj.ShowInactiveStatus, phase);
				Update_StatusText(obj.StatusText, phase);
				Update_TitleText(obj.TitleText, phase);
				Update_SubtitleText(obj.SubtitleText, phase);
				Update_HasSubtitle(obj.HasSubtitle, phase);
				Update_MetricText(obj.MetricText, phase);
				Update_HasMetric(obj.HasMetric, phase);
			}
		}

		private void Update_IsActive(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ShowInactiveStatus(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj33, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_StatusText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj34, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj35, obj, null);
			}
		}

		private void Update_TitleText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj36, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj36, obj, null);
			}
		}

		private void Update_SubtitleText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj37, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj37, obj, null);
			}
		}

		private void Update_HasSubtitle(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj37, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_MetricText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj38, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj38, obj, null);
			}
		}

		private void Update_HasMetric(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj38, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class CycleChallengePage_obj1_Bindings : IComponentConnector, ICycleChallengePage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class CycleChallengePage_obj1_BindingsTracking
		{
			private WeakReference<CycleChallengePage_obj1_Bindings> weakRefToBindingObj;

			private CycleChallengeViewModel cache_ViewModel;

			private ObservableCollection<CycleChallengePeriodOption> cache_ViewModel_Periods;

			public CycleChallengePage_obj1_BindingsTracking(CycleChallengePage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<CycleChallengePage_obj1_Bindings>(obj);
			}

			public CycleChallengePage_obj1_Bindings TryGetBindingObject()
			{
				CycleChallengePage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_Periods(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				CycleChallengePage_obj1_Bindings cycleChallengePage_obj1_Bindings = TryGetBindingObject();
				if (cycleChallengePage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				CycleChallengeViewModel cycleChallengeViewModel = sender as CycleChallengeViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (cycleChallengeViewModel != null)
					{
						cycleChallengePage_obj1_Bindings.Update_ViewModel_HasBanner(cycleChallengeViewModel.HasBanner, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_IsLoading(cycleChallengeViewModel.IsLoading, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_HasError(cycleChallengeViewModel.HasError, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_ErrorMessage(cycleChallengeViewModel.ErrorMessage, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_IsOffline(cycleChallengeViewModel.IsOffline, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_SelectedPeriod(cycleChallengeViewModel.SelectedPeriod, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_Periods(cycleChallengeViewModel.Periods, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_StatusText(cycleChallengeViewModel.StatusText, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_AccountText(cycleChallengeViewModel.AccountText, 1073741824);
						cycleChallengePage_obj1_Bindings.Update_ViewModel_RoleSelection(cycleChallengeViewModel.RoleSelection, 1073741824);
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
					case 9:
						switch (propertyName[2])
						{
						case 's':
							if (propertyName == "HasBanner" && cycleChallengeViewModel != null)
							{
								cycleChallengePage_obj1_Bindings.Update_ViewModel_HasBanner(cycleChallengeViewModel.HasBanner, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "IsLoading" && cycleChallengeViewModel != null)
							{
								cycleChallengePage_obj1_Bindings.Update_ViewModel_IsLoading(cycleChallengeViewModel.IsLoading, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "IsOffline" && cycleChallengeViewModel != null)
							{
								cycleChallengePage_obj1_Bindings.Update_ViewModel_IsOffline(cycleChallengeViewModel.IsOffline, 1073741824);
							}
							break;
						}
						break;
					case 8:
						if (propertyName == "HasError" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_HasError(cycleChallengeViewModel.HasError, 1073741824);
						}
						break;
					case 12:
						if (propertyName == "ErrorMessage" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_ErrorMessage(cycleChallengeViewModel.ErrorMessage, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "SelectedPeriod" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_SelectedPeriod(cycleChallengeViewModel.SelectedPeriod, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "Periods" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_Periods(cycleChallengeViewModel.Periods, 1073741824);
						}
						break;
					case 10:
						if (propertyName == "StatusText" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_StatusText(cycleChallengeViewModel.StatusText, 1073741824);
						}
						break;
					case 11:
						if (propertyName == "AccountText" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_AccountText(cycleChallengeViewModel.AccountText, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "RoleSelection" && cycleChallengeViewModel != null)
						{
							cycleChallengePage_obj1_Bindings.Update_ViewModel_RoleSelection(cycleChallengeViewModel.RoleSelection, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(CycleChallengeViewModel obj)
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

			public void PropertyChanged_ViewModel_Periods(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Periods(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Periods(ObservableCollection<CycleChallengePeriodOption> obj)
			{
				if (obj != cache_ViewModel_Periods)
				{
					if (cache_ViewModel_Periods != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Periods).PropertyChanged -= PropertyChanged_ViewModel_Periods;
						((INotifyCollectionChanged)cache_ViewModel_Periods).CollectionChanged -= CollectionChanged_ViewModel_Periods;
						cache_ViewModel_Periods = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Periods = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Periods;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Periods;
					}
				}
			}

			public void RegisterTwoWayListener_26(ListView sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_26_SelectedItem();
				});
			}
		}

		private CycleChallengePage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private StackPanel obj2;

		private ProgressRing obj9;

		private InfoBar obj13;

		private InfoBar obj14;

		private StackPanel obj15;

		private Border obj16;

		private Border obj17;

		private TextBlock obj18;

		private TextBlock obj19;

		private TextBlock obj21;

		private TextBlock obj22;

		private ListView obj26;

		private ProgressRing obj39;

		private TextBlock obj40;

		private Button obj44;

		private TextBlock obj45;

		private GameRoleSelector obj46;

		private CycleChallengePage_obj1_BindingsTracking bindingsTracking;

		public CycleChallengePage_obj1_Bindings()
		{
			bindingsTracking = new CycleChallengePage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<StackPanel>();
				break;
			case 9:
				obj9 = target.As<ProgressRing>();
				break;
			case 13:
				obj13 = target.As<InfoBar>();
				break;
			case 14:
				obj14 = target.As<InfoBar>();
				break;
			case 15:
				obj15 = target.As<StackPanel>();
				break;
			case 16:
				obj16 = target.As<Border>();
				break;
			case 17:
				obj17 = target.As<Border>();
				break;
			case 18:
				obj18 = target.As<TextBlock>();
				break;
			case 19:
				obj19 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<TextBlock>();
				break;
			case 22:
				obj22 = target.As<TextBlock>();
				break;
			case 26:
				obj26 = target.As<ListView>();
				bindingsTracking.RegisterTwoWayListener_26(obj26);
				break;
			case 39:
				obj39 = target.As<ProgressRing>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
				break;
			case 44:
				obj44 = target.As<Button>();
				break;
			case 45:
				obj45 = target.As<TextBlock>();
				break;
			case 46:
				obj46 = target.As<GameRoleSelector>();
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
				dataRoot = newDataRoot.As<CycleChallengePage>();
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

		private void Update_(CycleChallengePage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(CycleChallengeViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasBanner(obj.HasBanner, phase);
					Update_ViewModel_IsLoading(obj.IsLoading, phase);
					Update_ViewModel_HasError(obj.HasError, phase);
					Update_ViewModel_ErrorMessage(obj.ErrorMessage, phase);
					Update_ViewModel_IsOffline(obj.IsOffline, phase);
					Update_ViewModel_SelectedPeriod(obj.SelectedPeriod, phase);
					Update_ViewModel_Periods(obj.Periods, phase);
					Update_ViewModel_StatusText(obj.StatusText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RefreshCommand(obj.RefreshCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_AccountText(obj.AccountText, phase);
					Update_ViewModel_RoleSelection(obj.RoleSelection, phase);
				}
			}
		}

		private void Update_ViewModel_HasBanner(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj2, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj9, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj39, obj);
			}
		}

		private void Update_ViewModel_HasError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj13, obj);
			}
		}

		private void Update_ViewModel_ErrorMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj13, obj, null);
			}
		}

		private void Update_ViewModel_IsOffline(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj14, obj);
			}
		}

		private void Update_ViewModel_SelectedPeriod(CycleChallengePeriodOption obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_SelectedPeriod_HasMetric(obj.HasMetric, phase);
				Update_ViewModel_SelectedPeriod_HasStatus(obj.HasStatus, phase);
				Update_ViewModel_SelectedPeriod_StatusText(obj.StatusText, phase);
				Update_ViewModel_SelectedPeriod_MetricText(obj.MetricText, phase);
				Update_ViewModel_SelectedPeriod_TitleText(obj.TitleText, phase);
				Update_ViewModel_SelectedPeriod_SubtitleText(obj.SubtitleText, phase);
				Update_ViewModel_SelectedPeriod_HasSubtitle(obj.HasSubtitle, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, (Visibility)LookupConverter("NullToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj26, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPeriod_HasMetric(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj16, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_SelectedPeriod_HasStatus(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj17, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_SelectedPeriod_StatusText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj18, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPeriod_MetricText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj19, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPeriod_TitleText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj21, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPeriod_SubtitleText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj22, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj22, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPeriod_HasSubtitle(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj22, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_Periods(ObservableCollection<CycleChallengePeriodOption> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Periods(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj26, obj, null);
			}
		}

		private void Update_ViewModel_StatusText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
			}
		}

		private void Update_ViewModel_RefreshCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj44, obj, null);
			}
		}

		private void Update_ViewModel_AccountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj45, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj45, obj, null);
			}
		}

		private void Update_ViewModel_RoleSelection(GameRoleScope obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_GameRoleSelector_Scope(obj46, obj, null);
			}
		}

		private void UpdateTwoWay_26_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedPeriod = (CycleChallengePeriodOption)obj26.SelectedItem;
			}
		}
	}

	private const string ChallengeArchiveDataType = "challenge";

	private readonly Dictionary<ChallengeMode, (string Payload, string? Region)> _shownByMode = new Dictionary<ChallengeMode, (string, string)>();

	private bool _subscribed;

	private bool _updateQueued;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel BannerPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer AbyssHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer TheaterHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer StygianHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel LoadingState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel EmptyState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock EmptyText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StygianPanel StygianPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TheaterPanel TheaterPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SpiralAbyssPanel AbyssPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DetailModeName;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image AbyssHeaderIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image TheaterHeaderIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image StygianHeaderIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ListView PeriodList;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel PeriodEmptyState;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton AbyssTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton TheaterTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton StygianTab;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ICycleChallengePage_Bindings Bindings;

	public CycleChallengeViewModel ViewModel { get; }

	private async Task ShowCloudChallengeManagerDialogAsync()
	{
		ICloudSyncService cloudSync = App.GetService<ICloudSyncService>();
		if (!cloudSync.IsLoggedIn)
		{
			if (await new ContentDialog
			{
				Title = "CloudSync_NotSignedInDialogTitle".GetLocalized(),
				Content = "CloudSync_CycleChallengeNotSignedInMsg".GetLocalized(),
				PrimaryButtonText = "CloudSync_OpenCenterBtn".GetLocalized(),
				CloseButtonText = "CloudSync_CancelBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot,
				RequestedTheme = base.ActualTheme
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				CloudSyncWindow.ShowOrActivate("Account");
			}
			return;
		}
		await cloudSync.EnsureAuthenticatedAsync();
		await cloudSync.GetAccountStatusAsync();
		if (cloudSync.IsLocked)
		{
			if (await new ContentDialog
			{
				Title = "CloudSync_LockedBannerTitle".GetLocalized(),
				Content = "CloudSync_ErrLocked".GetLocalized(),
				PrimaryButtonText = "CloudSync_GotoUnlockBtn".GetLocalized(),
				CloseButtonText = "CloudSync_CloseBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Primary,
				XamlRoot = base.XamlRoot,
				RequestedTheme = base.ActualTheme
			}.ShowAsync() == ContentDialogResult.Primary)
			{
				CloudSyncWindow.ShowOrActivate("Account");
			}
			return;
		}
		CycleChallengeService challengeService = App.GetService<CycleChallengeService>();
		string currentRoleUid = ViewModel.GetCurrentRoleUid();
		CycleChallengeLocalSummary cycleChallengeLocalSummary = await challengeService.GetCloudSummaryAsync();
		bool isWorking = false;
		bool slotEditedByUser = false;
		bool updatingSlotProgrammatically = false;
		bool suppressSourceSelectionChanged = false;
		XamlRoot xamlRoot = base.XamlRoot;
		double num = (((object)xamlRoot != null && xamlRoot.Size.Width > 0.0) ? base.XamlRoot.Size.Width : 900.0);
		double num2 = Math.Min(560.0, Math.Max(360.0, num - 64.0));
		double num3 = Math.Min(440.0, num2);
		TextBlock localSummaryText = new TextBlock
		{
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			TextWrapping = TextWrapping.Wrap
		};
		ComboBox sourceCombo = new ComboBox
		{
			Header = "CloudSync_CycleChallengeSourceHeader".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		TextBlock item = new TextBlock
		{
			Text = "CloudSync_CycleChallengeMergeTip".GetLocalized(),
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			TextWrapping = TextWrapping.Wrap
		};
		TextBox slotBox = new TextBox
		{
			Text = "cycle_challenges",
			MaxLength = 64,
			Header = "CloudSync_ArchiveNameHeader".GetLocalized(),
			PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized()
		};
		slotBox.TextChanged += delegate
		{
			if (!updatingSlotProgrammatically)
			{
				slotEditedByUser = true;
			}
		};
		CheckBox overwriteCheck = new CheckBox
		{
			Content = "CloudSync_OverwriteExistingCheck".GetLocalized(),
			IsChecked = true
		};
		Button uploadBtn = new Button
		{
			Content = "CloudSync_CycleChallengeUploadBtn".GetLocalized(),
			Style = (Style)Application.Current.Resources["AccentButtonStyle"],
			HorizontalAlignment = HorizontalAlignment.Left
		};
		TextBlock quotaSummaryText = new TextBlock
		{
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			TextWrapping = TextWrapping.Wrap,
			Text = "CloudSync_LoadingArchivesText".GetLocalized()
		};
		Button refreshBtn = new Button
		{
			Content = "CloudSync_RefreshListBtn".GetLocalized()
		};
		Button button = new Button
		{
			Content = "CloudSync_OpenCenterBtn".GetLocalized()
		};
		StackPanel item2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Right,
			Children = 
			{
				(UIElement)refreshBtn,
				(UIElement)button
			}
		};
		StackPanel listPanel = new StackPanel
		{
			Spacing = 8.0
		};
		InfoBar feedbackBar = new InfoBar
		{
			IsOpen = false,
			Visibility = Visibility.Collapsed,
			IsClosable = true,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		feedbackBar.Closed += delegate
		{
			feedbackBar.Visibility = Visibility.Collapsed;
		};
		StackPanel content = new StackPanel
		{
			Spacing = 12.0,
			Padding = new Thickness(0.0, 0.0, 4.0, 0.0),
			Children = 
			{
				(UIElement)localSummaryText,
				(UIElement)sourceCombo,
				(UIElement)item,
				(UIElement)slotBox,
				(UIElement)overwriteCheck,
				(UIElement)uploadBtn,
				(UIElement)new Border
				{
					Height = 1.0,
					Margin = new Thickness(0.0, 4.0, 0.0, 4.0),
					Background = (Brush)Application.Current.Resources["CardStrokeColorDefaultBrush"]
				},
				(UIElement)quotaSummaryText,
				(UIElement)item2,
				(UIElement)listPanel
			}
		};
		ScrollViewer scrollViewer = new ScrollViewer
		{
			MaxHeight = 460.0,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			Content = content
		};
		Grid grid = new Grid();
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		Grid.SetRow(scrollViewer, 0);
		Grid.SetRow(feedbackBar, 1);
		grid.Children.Add(scrollViewer);
		grid.Children.Add(feedbackBar);
		ContentDialog obj = new ContentDialog
		{
			Title = "CloudSync_CycleChallengeTitle".GetLocalized(),
			Content = grid,
			CloseButtonText = "CloudSync_CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot,
			RequestedTheme = base.ActualTheme,
			Resources = 
			{
				[(object)"ContentDialogMinWidth"] = num3,
				[(object)"ContentDialogMaxWidth"] = num2
			}
		};
		CycleChallengeLocalSummary currentSummary = cycleChallengeLocalSummary;
		PopulateSourceOptions(currentSummary, null);
		sourceCombo.SelectionChanged += delegate
		{
			if (!suppressSourceSelectionChanged)
			{
				UpdateSummaryTextForCurrentSelection(currentSummary);
				if (!slotEditedByUser)
				{
					string text = GetSelectedScopeUid();
					string text2 = (string.IsNullOrWhiteSpace(text) ? "cycle_challenges" : ("challenge_" + text));
					if (text2.Length > 64)
					{
						text2 = text2.Substring(0, 64);
					}
					updatingSlotProgrammatically = true;
					try
					{
						slotBox.Text = text2;
					}
					finally
					{
						updatingSlotProgrammatically = false;
					}
				}
			}
		};
		uploadBtn.Click += async delegate
		{
			if (!isWorking)
			{
				string slot = slotBox.Text.Trim();
				if (!cloudSync.IsValidSlotName(slot))
				{
					ShowFeedback(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), cloudSync.FormatFriendlyError("INVALID_DATA_SLOT", null, 400));
				}
				else
				{
					string selectedUid = GetSelectedScopeUid();
					if ((string.IsNullOrWhiteSpace(selectedUid) ? currentSummary.TotalCount : (currentSummary.Uids.FirstOrDefault((CycleChallengeLocalUidSummary x) => string.Equals(x.Uid, selectedUid, StringComparison.Ordinal))?.TotalCount ?? 0)) != 0)
					{
						isWorking = true;
						uploadBtn.IsEnabled = false;
						try
						{
							string jsonContent = await challengeService.BuildCloudChallengeJsonAsync(GetSelectedTargetUids(), GetAppVersionString());
							CloudApiResult<CloudUploadResultData> cloudApiResult = await cloudSync.UploadArchiveAsync("challenge", slot, jsonContent, overwriteCheck.IsChecked == true);
							if (cloudApiResult.Ok)
							{
								string resourceKey = ((cloudApiResult.Data?.Overwritten ?? false) ? "CloudSync_MsgOverwritten" : "CloudSync_MsgUploadedNew");
								ShowFeedback(InfoBarSeverity.Success, "CloudSync_MsgUploadSuccess".GetLocalized(), string.Format(resourceKey.GetLocalized(), slot));
								await LoadCloudListAsync();
							}
							else
							{
								ShowFeedback(InfoBarSeverity.Error, "CloudSync_MsgUploadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
							}
							return;
						}
						finally
						{
							uploadBtn.IsEnabled = true;
							isWorking = false;
						}
					}
					ShowFeedback(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_CycleChallengeNoLocalData".GetLocalized());
				}
			}
		};
		refreshBtn.Click += async delegate
		{
			await LoadCloudListAsync();
		};
		button.Click += delegate
		{
			CloudSyncWindow.ShowOrActivate("Archives");
		};
		LoadCloudListAsync();
		await obj.ShowAsync();
		static string GetAppVersionString()
		{
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			if ((object)version != null)
			{
				return $"{version.Major}.{version.Minor}.{version.Build}";
			}
			return "1.0.0";
		}
		string? GetSelectedScopeUid()
		{
			return (sourceCombo.SelectedItem as ComboBoxItem)?.Tag as string;
		}
		IReadOnlyList<string>? GetSelectedTargetUids()
		{
			string text = GetSelectedScopeUid();
			if (!string.IsNullOrWhiteSpace(text))
			{
				return new string[1] { text };
			}
			return null;
		}
		async Task LoadCloudListAsync()
		{
			refreshBtn.IsEnabled = false;
			listPanel.Children.Clear();
			quotaSummaryText.Text = "CloudSync_LoadingArchivesText".GetLocalized();
			CloudApiResult<CloudArchiveListData> cloudApiResult = await cloudSync.ListArchivesAsync("challenge");
			refreshBtn.IsEnabled = true;
			if (!cloudApiResult.Ok || cloudApiResult.Data == null)
			{
				quotaSummaryText.Text = "CloudSync_ArchivesLoadFailedTitle".GetLocalized();
				ShowFeedback(cloudApiResult.IsAccountLocked ? InfoBarSeverity.Warning : InfoBarSeverity.Error, "CloudSync_ArchivesLoadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
			else
			{
				quotaSummaryText.Text = string.Format("CloudSync_CycleChallengeListSummary".GetLocalized(), cloudApiResult.Data.Archives.Count, cloudApiResult.Data.FileCount, cloudApiResult.Data.FileCountLimit, CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesUsed), CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesLimit));
				if (cloudApiResult.Data.Archives.Count != 0)
				{
					foreach (CloudArchiveItem archive in cloudApiResult.Data.Archives)
					{
						Border border = new Border
						{
							Padding = new Thickness(12.0, 10.0, 12.0, 10.0),
							CornerRadius = new CornerRadius(8.0),
							BorderThickness = new Thickness(1.0),
							Background = (Brush)Application.Current.Resources["CardBackgroundFillColorDefaultBrush"],
							BorderBrush = (Brush)Application.Current.Resources["CardStrokeColorDefaultBrush"]
						};
						StackPanel stackPanel = new StackPanel
						{
							Spacing = 8.0
						};
						Grid grid2 = new Grid
						{
							ColumnSpacing = 12.0
						};
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = new GridLength(1.0, GridUnitType.Star)
						});
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = GridLength.Auto
						});
						TextBlock textBlock = new TextBlock
						{
							Text = archive.Slot,
							FontWeight = FontWeights.SemiBold,
							TextTrimming = TextTrimming.CharacterEllipsis,
							VerticalAlignment = VerticalAlignment.Center
						};
						ToolTipService.SetToolTip(textBlock, archive.Slot);
						TextBlock textBlock2 = new TextBlock
						{
							Text = archive.SizeSummary + " · " + archive.UpdatedAtLocalText,
							FontSize = 12.0,
							Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
							VerticalAlignment = VerticalAlignment.Center
						};
						Grid.SetColumn(textBlock, 0);
						Grid.SetColumn(textBlock2, 1);
						grid2.Children.Add(textBlock);
						grid2.Children.Add(textBlock2);
						StackPanel stackPanel2 = new StackPanel
						{
							Orientation = Orientation.Horizontal,
							Spacing = 6.0,
							HorizontalAlignment = HorizontalAlignment.Right
						};
						Button mergeImportBtn = new Button
						{
							Content = "CloudSync_CycleChallengeMergeImportBtn".GetLocalized(),
							Style = (Style)Application.Current.Resources["AccentButtonStyle"],
							FontSize = 12.0,
							Padding = new Thickness(10.0, 4.0, 10.0, 4.0)
						};
						Button overwriteBtn = new Button
						{
							Content = "CloudSync_BtnOverwrite".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(10.0, 4.0, 10.0, 4.0)
						};
						Button renameBtn = new Button
						{
							Content = "CloudSync_BtnRename".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(10.0, 4.0, 10.0, 4.0)
						};
						Button deleteBtn = new Button
						{
							Content = "CloudSync_BtnDelete".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(10.0, 4.0, 10.0, 4.0),
							Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
						};
						mergeImportBtn.Click += async delegate
						{
							if (isWorking)
							{
								return;
							}
							isWorking = true;
							mergeImportBtn.IsEnabled = false;
							try
							{
								CloudPullResult cloudPullResult = await cloudSync.PullArchiveAsync("challenge", archive.Slot);
								if (!cloudPullResult.Ok)
								{
									ShowFeedback(InfoBarSeverity.Error, "CloudSync_DownloadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
								}
								else
								{
									CycleChallengeMergeResult merge = await challengeService.MergeCloudChallengeJsonAsync(cloudPullResult.JsonContent);
									if (!merge.Ok)
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_CycleChallengeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
									}
									else
									{
										await RefreshLocalSummaryAsync();
										await ViewModel.ReloadAfterCloudSyncAsync();
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_CycleChallengeMergeSuccessTitle".GetLocalized(), CycleChallengeService.FormatMergeSummary(archive.Slot, merge));
									}
								}
							}
							catch (Exception)
							{
								ShowFeedback(InfoBarSeverity.Error, "CloudSync_CycleChallengeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
							}
							finally
							{
								mergeImportBtn.IsEnabled = true;
								isWorking = false;
							}
						};
						overwriteBtn.Click += delegate
						{
							StackPanel stackPanel3 = new StackPanel
							{
								Spacing = 8.0,
								MaxWidth = 240.0
							};
							stackPanel3.Children.Add(new TextBlock
							{
								Text = string.Format("CloudSync_CycleChallengeConfirmOverwriteMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button2 = new Button
							{
								Content = "CloudSync_ConfirmOverwriteBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel3.Children.Add(button2);
							Flyout flyout = new Flyout
							{
								Content = stackPanel3
							};
							button2.Click += async delegate
							{
								flyout.Hide();
								if (!isWorking)
								{
									string selectedUid = GetSelectedScopeUid();
									if ((string.IsNullOrWhiteSpace(selectedUid) ? currentSummary.TotalCount : (currentSummary.Uids.FirstOrDefault((CycleChallengeLocalUidSummary x) => string.Equals(x.Uid, selectedUid, StringComparison.Ordinal))?.TotalCount ?? 0)) != 0)
									{
										isWorking = true;
										try
										{
											string jsonContent = await challengeService.BuildCloudChallengeJsonAsync(GetSelectedTargetUids(), GetAppVersionString());
											CloudApiResult<CloudUploadResultData> cloudApiResult2 = await cloudSync.UploadArchiveAsync("challenge", archive.Slot, jsonContent);
											if (cloudApiResult2.Ok)
											{
												ShowFeedback(InfoBarSeverity.Success, "CloudSync_OverwriteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgOverwritten".GetLocalized(), archive.Slot));
												await LoadCloudListAsync();
											}
											else
											{
												ShowFeedback(InfoBarSeverity.Error, "CloudSync_OverwriteFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
											}
											return;
										}
										finally
										{
											isWorking = false;
										}
									}
									ShowFeedback(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), "CloudSync_CycleChallengeNoLocalData".GetLocalized());
								}
							};
							flyout.ShowAt(overwriteBtn);
						};
						renameBtn.Click += delegate
						{
							TextBox newBox = new TextBox
							{
								Text = archive.Slot,
								MaxLength = 64,
								Width = 220.0,
								Header = "CloudSync_RenameNewHeader".GetLocalized(),
								PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized()
							};
							Button button2 = new Button
							{
								Content = "CloudSync_RenameConfirmBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							StackPanel content2 = new StackPanel
							{
								Spacing = 8.0,
								Children = 
								{
									(UIElement)newBox,
									(UIElement)button2
								}
							};
							Flyout flyout = new Flyout
							{
								Content = content2
							};
							button2.Click += async delegate
							{
								string nextName = newBox.Text.Trim();
								flyout.Hide();
								if (!string.IsNullOrWhiteSpace(nextName) && !(nextName == archive.Slot))
								{
									CloudApiResult<CloudRenameResultData> cloudApiResult2 = await cloudSync.RenameArchiveAsync("challenge", archive.Slot, nextName);
									if (cloudApiResult2.Ok)
									{
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_RenameSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgRenameSuccess".GetLocalized(), nextName));
										await LoadCloudListAsync();
									}
									else
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_RenameFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
									}
								}
							};
							flyout.ShowAt(renameBtn);
						};
						deleteBtn.Click += delegate
						{
							StackPanel stackPanel3 = new StackPanel
							{
								Spacing = 8.0,
								MaxWidth = 240.0
							};
							stackPanel3.Children.Add(new TextBlock
							{
								Text = string.Format("CloudSync_DeleteArchiveMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button2 = new Button
							{
								Content = "CloudSync_DeleteConfirmBtn".GetLocalized(),
								Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel3.Children.Add(button2);
							Flyout flyout = new Flyout
							{
								Content = stackPanel3
							};
							button2.Click += async delegate
							{
								flyout.Hide();
								CloudApiResult<CloudDeleteResultData> cloudApiResult2 = await cloudSync.DeleteArchiveAsync("challenge", archive.Slot);
								if (cloudApiResult2.Ok)
								{
									ShowFeedback(InfoBarSeverity.Success, "CloudSync_DeleteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgDeleteSuccess".GetLocalized(), archive.Slot));
									await LoadCloudListAsync();
								}
								else
								{
									ShowFeedback(InfoBarSeverity.Error, "CloudSync_DeleteFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
								}
							};
							flyout.ShowAt(deleteBtn);
						};
						stackPanel2.Children.Add(mergeImportBtn);
						stackPanel2.Children.Add(overwriteBtn);
						stackPanel2.Children.Add(renameBtn);
						stackPanel2.Children.Add(deleteBtn);
						stackPanel.Children.Add(grid2);
						stackPanel.Children.Add(stackPanel2);
						border.Child = stackPanel;
						listPanel.Children.Add(border);
					}
					return;
				}
				listPanel.Children.Add(new TextBlock
				{
					Text = "CloudSync_CycleChallengeEmptyCloud".GetLocalized(),
					FontSize = 12.0,
					Opacity = 0.65,
					Margin = new Thickness(0.0, 12.0, 0.0, 12.0),
					HorizontalAlignment = HorizontalAlignment.Center,
					TextWrapping = TextWrapping.Wrap,
					TextAlignment = TextAlignment.Center
				});
			}
		}
		void PopulateSourceOptions(CycleChallengeLocalSummary summary, string? preferredUid)
		{
			suppressSourceSelectionChanged = true;
			try
			{
				sourceCombo.Items.Clear();
				ComboBoxItem comboBoxItem = new ComboBoxItem
				{
					Content = string.Format("CloudSync_CycleChallengeSourceAllUids".GetLocalized(), summary.TotalCount),
					Tag = null
				};
				sourceCombo.Items.Add(comboBoxItem);
				ComboBoxItem comboBoxItem2 = null;
				foreach (CycleChallengeLocalUidSummary uid in summary.Uids)
				{
					ComboBoxItem comboBoxItem3 = new ComboBoxItem
					{
						Content = string.Format("CloudSync_CycleChallengeSourceSingleUid".GetLocalized(), uid.Uid, uid.AbyssCount, uid.TheaterCount, uid.StygianCount),
						Tag = uid.Uid
					};
					sourceCombo.Items.Add(comboBoxItem3);
					if (!string.IsNullOrWhiteSpace(preferredUid) && string.Equals(uid.Uid, preferredUid, StringComparison.Ordinal))
					{
						comboBoxItem2 = comboBoxItem3;
					}
				}
				sourceCombo.SelectedItem = comboBoxItem2 ?? comboBoxItem;
			}
			finally
			{
				suppressSourceSelectionChanged = false;
			}
			UpdateSummaryTextForCurrentSelection(summary);
		}
		async Task RefreshLocalSummaryAsync()
		{
			string previousSelectedUid = GetSelectedScopeUid();
			currentSummary = await challengeService.GetCloudSummaryAsync();
			PopulateSourceOptions(currentSummary, previousSelectedUid ?? currentRoleUid);
			if (previousSelectedUid == null && sourceCombo.Items.Count > 0)
			{
				suppressSourceSelectionChanged = true;
				try
				{
					sourceCombo.SelectedIndex = 0;
				}
				finally
				{
					suppressSourceSelectionChanged = false;
				}
				UpdateSummaryTextForCurrentSelection(currentSummary);
			}
		}
		void ShowFeedback(InfoBarSeverity severity, string title, string msg)
		{
			feedbackBar.Severity = severity;
			feedbackBar.Title = title;
			feedbackBar.Message = msg;
			feedbackBar.Visibility = Visibility.Visible;
			feedbackBar.IsOpen = true;
		}
		void UpdateSummaryTextForCurrentSelection(CycleChallengeLocalSummary fullSummary)
		{
			string selectedUid = GetSelectedScopeUid();
			if (string.IsNullOrWhiteSpace(selectedUid))
			{
				localSummaryText.Text = string.Format("CloudSync_CycleChallengeLocalSummaryFormat".GetLocalized(), fullSummary.UidCount, fullSummary.TotalCount, fullSummary.AbyssCount, fullSummary.TheaterCount, fullSummary.StygianCount);
			}
			else
			{
				CycleChallengeLocalUidSummary cycleChallengeLocalUidSummary = fullSummary.Uids.FirstOrDefault((CycleChallengeLocalUidSummary x) => string.Equals(x.Uid, selectedUid, StringComparison.Ordinal));
				if (cycleChallengeLocalUidSummary == null)
				{
					localSummaryText.Text = string.Format("CloudSync_CycleChallengeLocalSummaryFormat".GetLocalized(), 0, 0, 0, 0, 0);
				}
				else
				{
					localSummaryText.Text = string.Format("CloudSync_CycleChallengeLocalSummaryFormat".GetLocalized(), 1, cycleChallengeLocalUidSummary.TotalCount, cycleChallengeLocalUidSummary.AbyssCount, cycleChallengeLocalUidSummary.TheaterCount, cycleChallengeLocalUidSummary.StygianCount);
				}
			}
		}
	}

	public CycleChallengePage()
	{
		ViewModel = App.GetService<CycleChallengeViewModel>();
		InitializeComponent();
		base.Loaded += OnLoaded;
		base.Unloaded += OnUnloaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		ViewModel.AttachCloudSyncListener();
		if (!_subscribed)
		{
			ViewModel.PropertyChanged += OnViewModelPropertyChanged;
			_subscribed = true;
			UpdateContent();
		}
	}

	private void OnUnloaded(object sender, RoutedEventArgs e)
	{
		ViewModel.DetachCloudSyncListener();
		if (_subscribed)
		{
			ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
			_subscribed = false;
		}
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		await ViewModel.InitializeAsync();
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		case "Payload":
		case "CurrentMode":
		case "HasData":
		case "HasError":
		case "IsLoading":
		case "SelectedPeriod":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			QueueUpdate();
		}
	}

	private void QueueUpdate()
	{
		if (!_updateQueued)
		{
			_updateQueued = true;
			base.DispatcherQueue.TryEnqueue(delegate
			{
				_updateQueued = false;
				UpdateContent();
			});
		}
	}

	private async void OnModeTabClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is ToggleButton { Tag: string tag }) || !Enum.TryParse<ChallengeMode>(tag, out var result))
		{
			SynchronizeModeTabs();
			return;
		}
		if (ViewModel.CurrentMode == result)
		{
			SynchronizeModeTabs();
			return;
		}
		Task task = ViewModel.SetModeAsync(result);
		SynchronizeModeTabs();
		await task;
		SynchronizeModeTabs();
	}

	private void UpdateContent()
	{
		ChallengeMode currentMode = ViewModel.CurrentMode;
		SynchronizeModeTabs();
		UpdateModeHeader(currentMode);
		AbyssHost.Visibility = ((currentMode != ChallengeMode.SpiralAbyss) ? Visibility.Collapsed : Visibility.Visible);
		TheaterHost.Visibility = ((currentMode != ChallengeMode.Theater) ? Visibility.Collapsed : Visibility.Visible);
		StygianHost.Visibility = ((currentMode != ChallengeMode.Stygian) ? Visibility.Collapsed : Visibility.Visible);
		string payload = ViewModel.Payload;
		bool flag = !string.IsNullOrEmpty(payload) && ViewModel.HasData;
		LoadingState.Visibility = ((!ViewModel.IsLoading || flag) ? Visibility.Collapsed : Visibility.Visible);
		EmptyState.Visibility = ((flag || ViewModel.HasError || ViewModel.IsLoading) ? Visibility.Collapsed : Visibility.Visible);
		PeriodEmptyState.Visibility = ((ViewModel.Periods.Count != 0 || ViewModel.IsLoading) ? Visibility.Collapsed : Visibility.Visible);
		if (!flag)
		{
			AbyssHost.Visibility = Visibility.Collapsed;
			TheaterHost.Visibility = Visibility.Collapsed;
			StygianHost.Visibility = Visibility.Collapsed;
			return;
		}
		string currentRegion = ViewModel.CurrentRegion;
		if (!_shownByMode.TryGetValue(currentMode, out (string, string) value) || !string.Equals(value.Item1, payload, StringComparison.Ordinal) || !string.Equals(value.Item2, currentRegion, StringComparison.Ordinal))
		{
			AbyssPanel.Region = currentRegion;
			TheaterPanel.Region = currentRegion;
			StygianPanel.Region = currentRegion;
			switch (currentMode)
			{
			case ChallengeMode.SpiralAbyss:
				AbyssPanel.Show(payload);
				break;
			case ChallengeMode.Theater:
				TheaterPanel.Show(payload);
				break;
			case ChallengeMode.Stygian:
				StygianPanel.Show(payload);
				break;
			}
			_shownByMode[currentMode] = (payload, currentRegion);
			ResetDetailScroll(currentMode);
		}
	}

	private void SynchronizeModeTabs()
	{
		ChallengeMode currentMode = ViewModel.CurrentMode;
		if (AbyssTab.IsChecked != (currentMode == ChallengeMode.SpiralAbyss))
		{
			AbyssTab.IsChecked = currentMode == ChallengeMode.SpiralAbyss;
		}
		if (TheaterTab.IsChecked != (currentMode == ChallengeMode.Theater))
		{
			TheaterTab.IsChecked = currentMode == ChallengeMode.Theater;
		}
		if (StygianTab.IsChecked != (currentMode == ChallengeMode.Stygian))
		{
			StygianTab.IsChecked = currentMode == ChallengeMode.Stygian;
		}
	}

	private void UpdateModeHeader(ChallengeMode mode)
	{
		DetailModeName.Text = mode.ToDisplayKey().GetLocalized();
		AbyssHeaderIcon.Visibility = ((mode != ChallengeMode.SpiralAbyss) ? Visibility.Collapsed : Visibility.Visible);
		TheaterHeaderIcon.Visibility = ((mode != ChallengeMode.Theater) ? Visibility.Collapsed : Visibility.Visible);
		StygianHeaderIcon.Visibility = ((mode != ChallengeMode.Stygian) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void ResetDetailScroll(ChallengeMode mode)
	{
		(mode switch
		{
			ChallengeMode.Theater => TheaterHost, 
			ChallengeMode.Stygian => StygianHost, 
			_ => AbyssHost, 
		}).ChangeView(null, 0.0, null, disableAnimation: true);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/CycleChallengePage.xaml");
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
			BannerPanel = target.As<StackPanel>();
			break;
		case 3:
			AbyssHost = target.As<ScrollViewer>();
			break;
		case 4:
			TheaterHost = target.As<ScrollViewer>();
			break;
		case 5:
			StygianHost = target.As<ScrollViewer>();
			break;
		case 6:
			LoadingState = target.As<StackPanel>();
			break;
		case 7:
			EmptyState = target.As<StackPanel>();
			break;
		case 8:
			EmptyText = target.As<TextBlock>();
			break;
		case 10:
			StygianPanel = target.As<StygianPanel>();
			break;
		case 11:
			TheaterPanel = target.As<TheaterPanel>();
			break;
		case 12:
			AbyssPanel = target.As<SpiralAbyssPanel>();
			break;
		case 20:
			DetailModeName = target.As<TextBlock>();
			break;
		case 23:
			AbyssHeaderIcon = target.As<Image>();
			break;
		case 24:
			TheaterHeaderIcon = target.As<Image>();
			break;
		case 25:
			StygianHeaderIcon = target.As<Image>();
			break;
		case 26:
			PeriodList = target.As<ListView>();
			break;
		case 27:
			PeriodEmptyState = target.As<StackPanel>();
			break;
		case 41:
			AbyssTab = target.As<ToggleButton>();
			AbyssTab.Click += OnModeTabClick;
			break;
		case 42:
			TheaterTab = target.As<ToggleButton>();
			TheaterTab.Click += OnModeTabClick;
			break;
		case 43:
			StygianTab = target.As<ToggleButton>();
			StygianTab.Click += OnModeTabClick;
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
			CycleChallengePage_obj1_Bindings cycleChallengePage_obj1_Bindings = new CycleChallengePage_obj1_Bindings();
			result = cycleChallengePage_obj1_Bindings;
			cycleChallengePage_obj1_Bindings.SetDataRoot(this);
			cycleChallengePage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = cycleChallengePage_obj1_Bindings;
			obj.Loading += cycleChallengePage_obj1_Bindings.Loading;
			break;
		}
		case 31:
		{
			Grid grid = (Grid)target;
			CycleChallengePage_obj31_Bindings cycleChallengePage_obj31_Bindings = new CycleChallengePage_obj31_Bindings();
			result = cycleChallengePage_obj31_Bindings;
			cycleChallengePage_obj31_Bindings.SetDataRoot(grid.DataContext);
			cycleChallengePage_obj31_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += cycleChallengePage_obj31_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, cycleChallengePage_obj31_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, cycleChallengePage_obj31_Bindings);
			break;
		}
		}
		return result;
	}
}
