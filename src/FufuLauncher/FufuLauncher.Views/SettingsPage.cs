using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Controls;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Models.GameAnnouncement;
using FufuLauncher.Models.GameServer;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using FufuLauncher.Services.CodeSigning;
using FufuLauncher.Services.GameServer;
using FufuLauncher.ViewModels;
using Microsoft.UI;
using Microsoft.UI.Input;
using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinRT.Interop;
using Windows.Foundation;
using Windows.Graphics;
using Windows.System;
using Windows.UI;
using Windows.UI.Core;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class SettingsPage : Page, IComponentConnector
{
	private sealed record PredownloadTargetChoice(string Label, bool? IsOversea);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ISettingsPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ISettingsPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(InfoBar obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Message = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
		{
			obj.SelectedIndex = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(Selector obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.SelectedItem = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(RangeBase obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_FufuLauncher_Controls_ColorPickerButton_Color(ColorPickerButton obj, Color value)
		{
			obj.Color = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Border_Background(Border obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Background = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SettingsPage_obj96_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class SettingsPage_obj96_BindingsTracking
		{
			private WeakReference<SettingsPage_obj96_Bindings> weakRefToBindingObj;

			public SettingsPage_obj96_BindingsTracking(SettingsPage_obj96_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<SettingsPage_obj96_Bindings>(obj);
			}

			public SettingsPage_obj96_Bindings TryGetBindingObject()
			{
				SettingsPage_obj96_Bindings target = null;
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
				UpdateChildListeners_(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				SettingsPage_obj96_Bindings settingsPage_obj96_Bindings = TryGetBindingObject();
				if (settingsPage_obj96_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				NavItemConfig navItemConfig = sender as NavItemConfig;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (navItemConfig != null)
					{
						settingsPage_obj96_Bindings.Update_IsUserVisible(navItemConfig.IsUserVisible, 1073741824);
					}
				}
				else if (propertyName == "IsUserVisible" && navItemConfig != null)
				{
					settingsPage_obj96_Bindings.Update_IsUserVisible(navItemConfig.IsUserVisible, 1073741824);
				}
			}

			public void UpdateChildListeners_(NavItemConfig obj)
			{
				SettingsPage_obj96_Bindings settingsPage_obj96_Bindings = TryGetBindingObject();
				if (settingsPage_obj96_Bindings != null)
				{
					if (settingsPage_obj96_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)settingsPage_obj96_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						settingsPage_obj96_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_98(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_98_IsOn();
				});
			}
		}

		private NavItemConfig dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj96;

		private TextBlock obj97;

		private ToggleSwitch obj98;

		private SettingsPage_obj96_BindingsTracking bindingsTracking;

		public SettingsPage_obj96_Bindings()
		{
			bindingsTracking = new SettingsPage_obj96_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 96:
				obj96 = new WeakReference(target.As<Grid>());
				break;
			case 97:
				obj97 = target.As<TextBlock>();
				break;
			case 98:
				obj98 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_98(obj98);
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
					Grid grid = obj96.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<NavItemConfig>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<NavItemConfig>();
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

		private void Update_(NavItemConfig obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_DisplayName(obj.DisplayName, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_IsUserVisible(obj.IsUserVisible, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_IsForceVisible(obj.IsForceVisible, phase);
				}
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj97, obj, null);
			}
		}

		private void Update_IsUserVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj98, obj);
			}
		}

		private void Update_IsForceVisible(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj98, (bool)LookupConverter("BoolInverter").Convert(obj, typeof(bool), null, null));
			}
		}

		private void UpdateTwoWay_98_IsOn()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsUserVisible = obj98.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class SettingsPage_obj131_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, ISettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class SettingsPage_obj131_BindingsTracking
		{
			private WeakReference<SettingsPage_obj131_Bindings> weakRefToBindingObj;

			public SettingsPage_obj131_BindingsTracking(SettingsPage_obj131_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<SettingsPage_obj131_Bindings>(obj);
			}

			public SettingsPage_obj131_Bindings TryGetBindingObject()
			{
				SettingsPage_obj131_Bindings target = null;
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
				UpdateChildListeners_(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				SettingsPage_obj131_Bindings settingsPage_obj131_Bindings = TryGetBindingObject();
				if (settingsPage_obj131_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				CheckinGameItem checkinGameItem = sender as CheckinGameItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (checkinGameItem != null)
					{
						settingsPage_obj131_Bindings.Update_IsSelected(checkinGameItem.IsSelected, 1073741824);
					}
				}
				else if (propertyName == "IsSelected" && checkinGameItem != null)
				{
					settingsPage_obj131_Bindings.Update_IsSelected(checkinGameItem.IsSelected, 1073741824);
				}
			}

			public void UpdateChildListeners_(CheckinGameItem obj)
			{
				SettingsPage_obj131_Bindings settingsPage_obj131_Bindings = TryGetBindingObject();
				if (settingsPage_obj131_Bindings != null)
				{
					if (settingsPage_obj131_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)settingsPage_obj131_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						settingsPage_obj131_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_131(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_131_IsChecked();
				});
			}
		}

		private CheckinGameItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj131;

		private SettingsPage_obj131_BindingsTracking bindingsTracking;

		public SettingsPage_obj131_Bindings()
		{
			bindingsTracking = new SettingsPage_obj131_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 131)
			{
				obj131 = new WeakReference(target.As<CheckBox>());
				bindingsTracking.RegisterTwoWayListener_131(obj131.Target as CheckBox);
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
					CheckBox checkBox = obj131.Target as CheckBox;
					if (checkBox != null)
					{
						checkBox.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<CheckinGameItem>(), 1 << phase);
		}

		public void Recycle()
		{
			bindingsTracking.ReleaseAllListeners();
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
				dataRoot = newDataRoot.As<CheckinGameItem>();
				return true;
			}
			return false;
		}

		private void Update_(CheckinGameItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_DisplayName(obj.DisplayName, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_IsSelected(obj.IsSelected, phase);
				}
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj131.Target as CheckBox != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj131.Target as CheckBox, obj, null);
			}
		}

		private void Update_IsSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj131.Target as CheckBox != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj131.Target as CheckBox, obj, null);
			}
		}

		private void UpdateTwoWay_131_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsSelected = (obj131.Target as CheckBox).IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class SettingsPage_obj1_Bindings : IComponentConnector, ISettingsPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class SettingsPage_obj1_BindingsTracking
		{
			private WeakReference<SettingsPage_obj1_Bindings> weakRefToBindingObj;

			private SettingsViewModel cache_ViewModel;

			private ObservableCollection<CheckinGameItem> cache_ViewModel_CheckinGames;

			private ObservableCollection<CheckinAccountItem> cache_ViewModel_CheckinAccounts;

			private CheckinAccountItem cache_ViewModel_SelectedCheckinAccount;

			private LaunchConfigurationViewModel cache_ViewModel_LaunchConfiguration;

			private ObservableCollection<LaunchConfigurationViewModel.MonitorItem> cache_ViewModel_LaunchConfiguration_AvailableMonitors;

			public SettingsPage_obj1_BindingsTracking(SettingsPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<SettingsPage_obj1_Bindings>(obj);
			}

			public SettingsPage_obj1_Bindings TryGetBindingObject()
			{
				SettingsPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_CheckinGames(null);
				UpdateChildListeners_ViewModel_CheckinAccounts(null);
				UpdateChildListeners_ViewModel_SelectedCheckinAccount(null);
				UpdateChildListeners_ViewModel_LaunchConfiguration(null);
				UpdateChildListeners_ViewModel_LaunchConfiguration_AvailableMonitors(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				SettingsPage_obj1_Bindings settingsPage_obj1_Bindings = TryGetBindingObject();
				if (settingsPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				SettingsViewModel settingsViewModel = sender as SettingsViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (settingsViewModel != null)
					{
						settingsPage_obj1_Bindings.Update_ViewModel_AppVersion(settingsViewModel.AppVersion, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_PathError(settingsViewModel.PathError, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_HasPathError(settingsViewModel.HasPathError, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CachePath(settingsViewModel.CachePath, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_DataPath(settingsViewModel.DataPath, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IgnorePluginGameVersionRestriction(settingsViewModel.IgnorePluginGameVersionRestriction, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IgnoreConstraintRestrictions(settingsViewModel.IgnoreConstraintRestrictions, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsCaptchaNoticeEnabled(settingsViewModel.IsCaptchaNoticeEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsCaptchaPopupDisabled(settingsViewModel.IsCaptchaPopupDisabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsMemoryReleaseEnabled(settingsViewModel.IsMemoryReleaseEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CpuUsageWarningThreshold(settingsViewModel.CpuUsageWarningThreshold, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsCpuUsageWarningEnabled(settingsViewModel.IsCpuUsageWarningEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_AppProcessPriority(settingsViewModel.AppProcessPriority, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_WebView2CacheSize(settingsViewModel.WebView2CacheSize, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsBetterGICloseOnExitEnabled(settingsViewModel.IsBetterGICloseOnExitEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_BetterGIStartupDelaySeconds(settingsViewModel.BetterGIStartupDelaySeconds, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsBetterGIIntegrationEnabled(settingsViewModel.IsBetterGIIntegrationEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsStartupSoundEnabled(settingsViewModel.IsStartupSoundEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_StartupSoundPath(settingsViewModel.StartupSoundPath, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_HasCustomStartupSound(settingsViewModel.HasCustomStartupSound, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsStartupEnabled(settingsViewModel.IsStartupEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsMinWindowSizeLimitEnabled(settingsViewModel.IsMinWindowSizeLimitEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsSaveWindowSizeEnabled(settingsViewModel.IsSaveWindowSizeEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_MinimizeToTray(settingsViewModel.MinimizeToTray, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsPluginContentTranslationEnabled(settingsViewModel.IsPluginContentTranslationEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CheckinOptionsCaption(settingsViewModel.CheckinOptionsCaption, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsBatchCheckinEnabled(settingsViewModel.IsBatchCheckinEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CheckinGames(settingsViewModel.CheckinGames, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CanEditCheckinGames(settingsViewModel.CanEditCheckinGames, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CheckinAccounts(settingsViewModel.CheckinAccounts, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_SelectedCheckinAccount(settingsViewModel.SelectedCheckinAccount, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsAutoCheckinEnabled(settingsViewModel.IsAutoCheckinEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_CanEditCheckinOptions(settingsViewModel.CanEditCheckinOptions, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsCloudGameCheckinEnabled(settingsViewModel.IsCloudGameCheckinEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsCommunityCheckinEnabled(settingsViewModel.IsCommunityCheckinEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsGameCheckinEnabled(settingsViewModel.IsGameCheckinEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ScreenshotSavePath(settingsViewModel.ScreenshotSavePath, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_HasScreenshotSavePath(settingsViewModel.HasScreenshotSavePath, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ScreenshotHotkey(settingsViewModel.ScreenshotHotkey, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsScreenshotEnabled(settingsViewModel.IsScreenshotEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration(settingsViewModel.LaunchConfiguration, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsHamburgerButtonEnabled(settingsViewModel.IsHamburgerButtonEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsPageOverlaySemiTransparentEnabled(settingsViewModel.IsPageOverlaySemiTransparentEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_GlobalBackgroundImageOpacity(settingsViewModel.GlobalBackgroundImageOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsBackgroundImageAntialiasEnabled(settingsViewModel.IsBackgroundImageAntialiasEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_BackgroundImageAntialiasStrength(settingsViewModel.BackgroundImageAntialiasStrength, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_BackgroundQuality(settingsViewModel.BackgroundQuality, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ContentFrameBackgroundOpacity(settingsViewModel.ContentFrameBackgroundOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_GlobalBackgroundOverlayOpacity(settingsViewModel.GlobalBackgroundOverlayOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_PageOverlayTargetOpacity(settingsViewModel.PageOverlayTargetOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsAcrylicOverlayEnabled(settingsViewModel.IsAcrylicOverlayEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_GameCheckinTextColor(settingsViewModel.GameCheckinTextColor, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_GameCheckinTextOpacity(settingsViewModel.GameCheckinTextOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchButtonTextColor(settingsViewModel.LaunchButtonTextColor, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchButtonTextOpacity(settingsViewModel.LaunchButtonTextOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_GameNewsCardTextColor(settingsViewModel.GameNewsCardTextColor, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_GameNewsCardTextOpacity(settingsViewModel.GameNewsCardTextOpacity, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteTransformer(settingsViewModel.ShowDailyNoteTransformer, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteExpeditions(settingsViewModel.ShowDailyNoteExpeditions, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteHomeCoin(settingsViewModel.ShowDailyNoteHomeCoin, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteDailyTasks(settingsViewModel.ShowDailyNoteDailyTasks, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteResin(settingsViewModel.ShowDailyNoteResin, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsHideDailyNoteCardEnabled(settingsViewModel.IsHideDailyNoteCardEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetBBS(settingsViewModel.ShowWidgetBBS, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetVideo(settingsViewModel.ShowWidgetVideo, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetDailyNoteWindow(settingsViewModel.ShowWidgetDailyNoteWindow, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetPlayerRole(settingsViewModel.ShowWidgetPlayerRole, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetInventory(settingsViewModel.ShowWidgetInventory, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetAchievement(settingsViewModel.ShowWidgetAchievement, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetGacha(settingsViewModel.ShowWidgetGacha, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_AnnouncementViewMode(settingsViewModel.AnnouncementViewMode, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsShowWidgetCardEnabled(settingsViewModel.IsShowWidgetCardEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsShowPresetCardEnabled(settingsViewModel.IsShowPresetCardEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsHideCheckinCardEnabled(settingsViewModel.IsHideCheckinCardEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsHideGameNewsCardEnabled(settingsViewModel.IsHideGameNewsCardEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsManualThemeColorEnabled(settingsViewModel.IsManualThemeColorEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchButtonOverlayColorObj(settingsViewModel.LaunchButtonOverlayColorObj, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_AutoThemeColorPreviewBrush(settingsViewModel.AutoThemeColorPreviewBrush, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_AutoThemeColorPreviewVisibility(settingsViewModel.AutoThemeColorPreviewVisibility, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_AutoThemeColorPreviewText(settingsViewModel.AutoThemeColorPreviewText, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_IsAutoThemeColorEnabled(settingsViewModel.IsAutoThemeColorEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_AppThemeColorObj(settingsViewModel.AppThemeColorObj, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_ElementTheme(settingsViewModel.ElementTheme, 1073741824);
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
						switch (propertyName[0])
						{
						case 'P':
							if (propertyName == "PathError" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_PathError(settingsViewModel.PathError, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CachePath" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CachePath(settingsViewModel.CachePath, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[0])
						{
						case 'H':
							if (propertyName == "HasPathError" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_HasPathError(settingsViewModel.HasPathError, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CheckinGames" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CheckinGames(settingsViewModel.CheckinGames, 1073741824);
							}
							break;
						case 'E':
							if (propertyName == "ElementTheme" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ElementTheme(settingsViewModel.ElementTheme, 1073741824);
							}
							break;
						}
						break;
					case 28:
						switch (propertyName[10])
						{
						case 't':
							if (propertyName == "IgnoreConstraintRestrictions" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IgnoreConstraintRestrictions(settingsViewModel.IgnoreConstraintRestrictions, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "IsBetterGICloseOnExitEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsBetterGICloseOnExitEnabled(settingsViewModel.IsBetterGICloseOnExitEnabled, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IsBetterGIIntegrationEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsBetterGIIntegrationEnabled(settingsViewModel.IsBetterGIIntegrationEnabled, 1073741824);
							}
							break;
						case 'g':
							if (propertyName == "GlobalBackgroundImageOpacity" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_GlobalBackgroundImageOpacity(settingsViewModel.GlobalBackgroundImageOpacity, 1073741824);
							}
							break;
						}
						break;
					case 22:
						switch (propertyName[9])
						{
						case 'N':
							if (propertyName == "IsCaptchaNoticeEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsCaptchaNoticeEnabled(settingsViewModel.IsCaptchaNoticeEnabled, 1073741824);
							}
							break;
						case 'P':
							if (propertyName == "IsCaptchaPopupDisabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsCaptchaPopupDisabled(settingsViewModel.IsCaptchaPopupDisabled, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "IsMemoryReleaseEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsMemoryReleaseEnabled(settingsViewModel.IsMemoryReleaseEnabled, 1073741824);
							}
							break;
						case 'h':
							if (propertyName == "SelectedCheckinAccount" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_SelectedCheckinAccount(settingsViewModel.SelectedCheckinAccount, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "GameCheckinTextOpacity" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_GameCheckinTextOpacity(settingsViewModel.GameCheckinTextOpacity, 1073741824);
							}
							break;
						}
						break;
					case 24:
						switch (propertyName[15])
						{
						case 'T':
							if (propertyName == "CpuUsageWarningThreshold" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CpuUsageWarningThreshold(settingsViewModel.CpuUsageWarningThreshold, 1073741824);
							}
							break;
						case 'n':
							if (propertyName == "IsCpuUsageWarningEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsCpuUsageWarningEnabled(settingsViewModel.IsCpuUsageWarningEnabled, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "IsHamburgerButtonEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsHamburgerButtonEnabled(settingsViewModel.IsHamburgerButtonEnabled, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "PageOverlayTargetOpacity" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_PageOverlayTargetOpacity(settingsViewModel.PageOverlayTargetOpacity, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "ShowDailyNoteTransformer" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteTransformer(settingsViewModel.ShowDailyNoteTransformer, 1073741824);
							}
							break;
						case 'p':
							if (propertyName == "ShowDailyNoteExpeditions" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteExpeditions(settingsViewModel.ShowDailyNoteExpeditions, 1073741824);
							}
							break;
						case 'r':
							if (propertyName == "IsHideCheckinCardEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsHideCheckinCardEnabled(settingsViewModel.IsHideCheckinCardEnabled, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[1])
						{
						case 'p':
							if (propertyName == "AppProcessPriority" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_AppProcessPriority(settingsViewModel.AppProcessPriority, 1073741824);
							}
							break;
						case 'c':
							if (propertyName == "ScreenshotSavePath" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ScreenshotSavePath(settingsViewModel.ScreenshotSavePath, 1073741824);
							}
							break;
						case 'h':
							if (propertyName == "ShowDailyNoteResin" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteResin(settingsViewModel.ShowDailyNoteResin, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[0])
						{
						case 'W':
							if (propertyName == "WebView2CacheSize" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_WebView2CacheSize(settingsViewModel.WebView2CacheSize, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "BackgroundQuality" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_BackgroundQuality(settingsViewModel.BackgroundQuality, 1073741824);
							}
							break;
						}
						break;
					case 27:
						switch (propertyName[0])
						{
						case 'B':
							if (propertyName == "BetterGIStartupDelaySeconds" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_BetterGIStartupDelaySeconds(settingsViewModel.BetterGIStartupDelaySeconds, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IsMinWindowSizeLimitEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsMinWindowSizeLimitEnabled(settingsViewModel.IsMinWindowSizeLimitEnabled, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LaunchButtonOverlayColorObj" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchButtonOverlayColorObj(settingsViewModel.LaunchButtonOverlayColorObj, 1073741824);
							}
							break;
						}
						break;
					case 21:
						switch (propertyName[3])
						{
						case 't':
							if (propertyName == "IsStartupSoundEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsStartupSoundEnabled(settingsViewModel.IsStartupSoundEnabled, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "HasCustomStartupSound" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_HasCustomStartupSound(settingsViewModel.HasCustomStartupSound, 1073741824);
							}
							break;
						case 'c':
							if (propertyName == "CheckinOptionsCaption" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CheckinOptionsCaption(settingsViewModel.CheckinOptionsCaption, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "IsBatchCheckinEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsBatchCheckinEnabled(settingsViewModel.IsBatchCheckinEnabled, 1073741824);
							}
							break;
						case 'E':
							if (propertyName == "CanEditCheckinOptions" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CanEditCheckinOptions(settingsViewModel.CanEditCheckinOptions, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "HasScreenshotSavePath" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_HasScreenshotSavePath(settingsViewModel.HasScreenshotSavePath, 1073741824);
							}
							break;
						case 'n':
							if (propertyName == "LaunchButtonTextColor" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchButtonTextColor(settingsViewModel.LaunchButtonTextColor, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "GameNewsCardTextColor" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_GameNewsCardTextColor(settingsViewModel.GameNewsCardTextColor, 1073741824);
							}
							break;
						case 'w':
							if (!(propertyName == "ShowDailyNoteHomeCoin"))
							{
								if (propertyName == "ShowWidgetAchievement" && settingsViewModel != null)
								{
									settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetAchievement(settingsViewModel.ShowWidgetAchievement, 1073741824);
								}
							}
							else if (settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteHomeCoin(settingsViewModel.ShowDailyNoteHomeCoin, 1073741824);
							}
							break;
						}
						break;
					case 16:
						switch (propertyName[1])
						{
						case 't':
							if (propertyName == "StartupSoundPath" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_StartupSoundPath(settingsViewModel.StartupSoundPath, 1073741824);
							}
							break;
						case 's':
							if (propertyName == "IsStartupEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsStartupEnabled(settingsViewModel.IsStartupEnabled, 1073741824);
							}
							break;
						case 'c':
							if (propertyName == "ScreenshotHotkey" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ScreenshotHotkey(settingsViewModel.ScreenshotHotkey, 1073741824);
							}
							break;
						case 'p':
							if (propertyName == "AppThemeColorObj" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_AppThemeColorObj(settingsViewModel.AppThemeColorObj, 1073741824);
							}
							break;
						}
						break;
					case 23:
						switch (propertyName[9])
						{
						case 'd':
							if (propertyName == "IsSaveWindowSizeEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsSaveWindowSizeEnabled(settingsViewModel.IsSaveWindowSizeEnabled, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "IsAcrylicOverlayEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsAcrylicOverlayEnabled(settingsViewModel.IsAcrylicOverlayEnabled, 1073741824);
							}
							break;
						case 't':
							if (propertyName == "LaunchButtonTextOpacity" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchButtonTextOpacity(settingsViewModel.LaunchButtonTextOpacity, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "GameNewsCardTextOpacity" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_GameNewsCardTextOpacity(settingsViewModel.GameNewsCardTextOpacity, 1073741824);
							}
							break;
						case 'N':
							if (propertyName == "ShowDailyNoteDailyTasks" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowDailyNoteDailyTasks(settingsViewModel.ShowDailyNoteDailyTasks, 1073741824);
							}
							break;
						case 'g':
							if (propertyName == "IsShowWidgetCardEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsShowWidgetCardEnabled(settingsViewModel.IsShowWidgetCardEnabled, 1073741824);
							}
							break;
						case 's':
							if (propertyName == "IsShowPresetCardEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsShowPresetCardEnabled(settingsViewModel.IsShowPresetCardEnabled, 1073741824);
							}
							break;
						case 'm':
							if (propertyName == "IsAutoThemeColorEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsAutoThemeColorEnabled(settingsViewModel.IsAutoThemeColorEnabled, 1073741824);
							}
							break;
						}
						break;
					case 33:
						switch (propertyName[2])
						{
						case 'P':
							if (propertyName == "IsPluginContentTranslationEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsPluginContentTranslationEnabled(settingsViewModel.IsPluginContentTranslationEnabled, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "IsBackgroundImageAntialiasEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsBackgroundImageAntialiasEnabled(settingsViewModel.IsBackgroundImageAntialiasEnabled, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "CanEditCheckinGames" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CanEditCheckinGames(settingsViewModel.CanEditCheckinGames, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IsScreenshotEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsScreenshotEnabled(settingsViewModel.IsScreenshotEnabled, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LaunchConfiguration" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration(settingsViewModel.LaunchConfiguration, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "ShowWidgetInventory" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetInventory(settingsViewModel.ShowWidgetInventory, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[10])
						{
						case 'o':
							if (propertyName == "CheckinAccounts" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_CheckinAccounts(settingsViewModel.CheckinAccounts, 1073741824);
							}
							break;
						case 'V':
							if (propertyName == "ShowWidgetVideo" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetVideo(settingsViewModel.ShowWidgetVideo, 1073741824);
							}
							break;
						case 'G':
							if (propertyName == "ShowWidgetGacha" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetGacha(settingsViewModel.ShowWidgetGacha, 1073741824);
							}
							break;
						}
						break;
					case 20:
						switch (propertyName[2])
						{
						case 'A':
							if (propertyName == "IsAutoCheckinEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsAutoCheckinEnabled(settingsViewModel.IsAutoCheckinEnabled, 1073741824);
							}
							break;
						case 'G':
							if (propertyName == "IsGameCheckinEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsGameCheckinEnabled(settingsViewModel.IsGameCheckinEnabled, 1073741824);
							}
							break;
						case 'm':
							if (propertyName == "GameCheckinTextColor" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_GameCheckinTextColor(settingsViewModel.GameCheckinTextColor, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "ShowWidgetPlayerRole" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetPlayerRole(settingsViewModel.ShowWidgetPlayerRole, 1073741824);
							}
							break;
						case 'n':
							if (propertyName == "AnnouncementViewMode" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_AnnouncementViewMode(settingsViewModel.AnnouncementViewMode, 1073741824);
							}
							break;
						}
						break;
					case 25:
						switch (propertyName[4])
						{
						case 'o':
							if (propertyName == "IsCloudGameCheckinEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsCloudGameCheckinEnabled(settingsViewModel.IsCloudGameCheckinEnabled, 1073741824);
							}
							break;
						case 'm':
							if (propertyName == "IsCommunityCheckinEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsCommunityCheckinEnabled(settingsViewModel.IsCommunityCheckinEnabled, 1073741824);
							}
							break;
						case 'W':
							if (propertyName == "ShowWidgetDailyNoteWindow" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetDailyNoteWindow(settingsViewModel.ShowWidgetDailyNoteWindow, 1073741824);
							}
							break;
						case 'd':
							if (propertyName == "IsHideGameNewsCardEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsHideGameNewsCardEnabled(settingsViewModel.IsHideGameNewsCardEnabled, 1073741824);
							}
							break;
						case 'n':
							if (propertyName == "IsManualThemeColorEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsManualThemeColorEnabled(settingsViewModel.IsManualThemeColorEnabled, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "AutoThemeColorPreviewText" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_AutoThemeColorPreviewText(settingsViewModel.AutoThemeColorPreviewText, 1073741824);
							}
							break;
						}
						break;
					case 26:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsHideDailyNoteCardEnabled" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_IsHideDailyNoteCardEnabled(settingsViewModel.IsHideDailyNoteCardEnabled, 1073741824);
							}
							break;
						case 'A':
							if (propertyName == "AutoThemeColorPreviewBrush" && settingsViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_AutoThemeColorPreviewBrush(settingsViewModel.AutoThemeColorPreviewBrush, 1073741824);
							}
							break;
						}
						break;
					case 10:
						if (propertyName == "AppVersion" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_AppVersion(settingsViewModel.AppVersion, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "DataPath" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_DataPath(settingsViewModel.DataPath, 1073741824);
						}
						break;
					case 34:
						if (propertyName == "IgnorePluginGameVersionRestriction" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_IgnorePluginGameVersionRestriction(settingsViewModel.IgnorePluginGameVersionRestriction, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "MinimizeToTray" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_MinimizeToTray(settingsViewModel.MinimizeToTray, 1073741824);
						}
						break;
					case 35:
						if (propertyName == "IsPageOverlaySemiTransparentEnabled" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_IsPageOverlaySemiTransparentEnabled(settingsViewModel.IsPageOverlaySemiTransparentEnabled, 1073741824);
						}
						break;
					case 32:
						if (propertyName == "BackgroundImageAntialiasStrength" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_BackgroundImageAntialiasStrength(settingsViewModel.BackgroundImageAntialiasStrength, 1073741824);
						}
						break;
					case 29:
						if (propertyName == "ContentFrameBackgroundOpacity" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_ContentFrameBackgroundOpacity(settingsViewModel.ContentFrameBackgroundOpacity, 1073741824);
						}
						break;
					case 30:
						if (propertyName == "GlobalBackgroundOverlayOpacity" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_GlobalBackgroundOverlayOpacity(settingsViewModel.GlobalBackgroundOverlayOpacity, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "ShowWidgetBBS" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_ShowWidgetBBS(settingsViewModel.ShowWidgetBBS, 1073741824);
						}
						break;
					case 31:
						if (propertyName == "AutoThemeColorPreviewVisibility" && settingsViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_AutoThemeColorPreviewVisibility(settingsViewModel.AutoThemeColorPreviewVisibility, 1073741824);
						}
						break;
					case 11:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(SettingsViewModel obj)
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

			public void PropertyChanged_ViewModel_CheckinGames(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_CheckinGames(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_CheckinGames(ObservableCollection<CheckinGameItem> obj)
			{
				if (obj != cache_ViewModel_CheckinGames)
				{
					if (cache_ViewModel_CheckinGames != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CheckinGames).PropertyChanged -= PropertyChanged_ViewModel_CheckinGames;
						((INotifyCollectionChanged)cache_ViewModel_CheckinGames).CollectionChanged -= CollectionChanged_ViewModel_CheckinGames;
						cache_ViewModel_CheckinGames = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CheckinGames = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CheckinGames;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_CheckinGames;
					}
				}
			}

			public void PropertyChanged_ViewModel_CheckinAccounts(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_CheckinAccounts(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_CheckinAccounts(ObservableCollection<CheckinAccountItem> obj)
			{
				if (obj != cache_ViewModel_CheckinAccounts)
				{
					if (cache_ViewModel_CheckinAccounts != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CheckinAccounts).PropertyChanged -= PropertyChanged_ViewModel_CheckinAccounts;
						((INotifyCollectionChanged)cache_ViewModel_CheckinAccounts).CollectionChanged -= CollectionChanged_ViewModel_CheckinAccounts;
						cache_ViewModel_CheckinAccounts = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CheckinAccounts = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CheckinAccounts;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_CheckinAccounts;
					}
				}
			}

			public void PropertyChanged_ViewModel_SelectedCheckinAccount(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void UpdateChildListeners_ViewModel_SelectedCheckinAccount(CheckinAccountItem obj)
			{
				if (obj != cache_ViewModel_SelectedCheckinAccount)
				{
					if (cache_ViewModel_SelectedCheckinAccount != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_SelectedCheckinAccount).PropertyChanged -= PropertyChanged_ViewModel_SelectedCheckinAccount;
						cache_ViewModel_SelectedCheckinAccount = null;
					}
					if (obj != null)
					{
						cache_ViewModel_SelectedCheckinAccount = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_SelectedCheckinAccount;
					}
				}
			}

			public void PropertyChanged_ViewModel_LaunchConfiguration(object sender, PropertyChangedEventArgs e)
			{
				SettingsPage_obj1_Bindings settingsPage_obj1_Bindings = TryGetBindingObject();
				if (settingsPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				LaunchConfigurationViewModel launchConfigurationViewModel = sender as LaunchConfigurationViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (launchConfigurationViewModel != null)
					{
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsReady(launchConfigurationViewModel.IsReady, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_SelectedPostLaunchBehaviorItem(launchConfigurationViewModel.SelectedPostLaunchBehaviorItem, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsRedeemCodeNotificationEnabled(launchConfigurationViewModel.IsRedeemCodeNotificationEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsUsingHoyolabAccount(launchConfigurationViewModel.IsUsingHoyolabAccount, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsPluginConflictCheckEnabled(launchConfigurationViewModel.IsPluginConflictCheckEnabled, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsPluginConflictMainDllOnly(launchConfigurationViewModel.IsPluginConflictMainDllOnly, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_SelectedInjectionModule(launchConfigurationViewModel.SelectedInjectionModule, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_CustomGameExeName(launchConfigurationViewModel.CustomGameExeName, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_CustomLaunchParameters(launchConfigurationViewModel.CustomLaunchParameters, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_AvailableMonitors(launchConfigurationViewModel.AvailableMonitors, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_SelectedMonitor(launchConfigurationViewModel.SelectedMonitor, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_LaunchArgsWidth(launchConfigurationViewModel.LaunchArgsWidth, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_LaunchArgsHeight(launchConfigurationViewModel.LaunchArgsHeight, 1073741824);
						settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsCustomLaunchParametersEnabled(launchConfigurationViewModel.IsCustomLaunchParametersEnabled, 1073741824);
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
					case 31:
						switch (propertyName[2])
						{
						case 'R':
							if (propertyName == "IsRedeemCodeNotificationEnabled" && launchConfigurationViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsRedeemCodeNotificationEnabled(launchConfigurationViewModel.IsRedeemCodeNotificationEnabled, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "IsCustomLaunchParametersEnabled" && launchConfigurationViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsCustomLaunchParametersEnabled(launchConfigurationViewModel.IsCustomLaunchParametersEnabled, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[0])
						{
						case 'C':
							if (propertyName == "CustomGameExeName" && launchConfigurationViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_CustomGameExeName(launchConfigurationViewModel.CustomGameExeName, 1073741824);
							}
							break;
						case 'A':
							if (propertyName == "AvailableMonitors" && launchConfigurationViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_AvailableMonitors(launchConfigurationViewModel.AvailableMonitors, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "SelectedMonitor" && launchConfigurationViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_SelectedMonitor(launchConfigurationViewModel.SelectedMonitor, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LaunchArgsWidth" && launchConfigurationViewModel != null)
							{
								settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_LaunchArgsWidth(launchConfigurationViewModel.LaunchArgsWidth, 1073741824);
							}
							break;
						}
						break;
					case 7:
						if (propertyName == "IsReady" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsReady(launchConfigurationViewModel.IsReady, 1073741824);
						}
						break;
					case 30:
						if (propertyName == "SelectedPostLaunchBehaviorItem" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_SelectedPostLaunchBehaviorItem(launchConfigurationViewModel.SelectedPostLaunchBehaviorItem, 1073741824);
						}
						break;
					case 21:
						if (propertyName == "IsUsingHoyolabAccount" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsUsingHoyolabAccount(launchConfigurationViewModel.IsUsingHoyolabAccount, 1073741824);
						}
						break;
					case 28:
						if (propertyName == "IsPluginConflictCheckEnabled" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsPluginConflictCheckEnabled(launchConfigurationViewModel.IsPluginConflictCheckEnabled, 1073741824);
						}
						break;
					case 27:
						if (propertyName == "IsPluginConflictMainDllOnly" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_IsPluginConflictMainDllOnly(launchConfigurationViewModel.IsPluginConflictMainDllOnly, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "SelectedInjectionModule" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_SelectedInjectionModule(launchConfigurationViewModel.SelectedInjectionModule, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "CustomLaunchParameters" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_CustomLaunchParameters(launchConfigurationViewModel.CustomLaunchParameters, 1073741824);
						}
						break;
					case 16:
						if (propertyName == "LaunchArgsHeight" && launchConfigurationViewModel != null)
						{
							settingsPage_obj1_Bindings.Update_ViewModel_LaunchConfiguration_LaunchArgsHeight(launchConfigurationViewModel.LaunchArgsHeight, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel_LaunchConfiguration(LaunchConfigurationViewModel obj)
			{
				if (obj != cache_ViewModel_LaunchConfiguration)
				{
					if (cache_ViewModel_LaunchConfiguration != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_LaunchConfiguration).PropertyChanged -= PropertyChanged_ViewModel_LaunchConfiguration;
						cache_ViewModel_LaunchConfiguration = null;
					}
					if (obj != null)
					{
						cache_ViewModel_LaunchConfiguration = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_LaunchConfiguration;
					}
				}
			}

			public void PropertyChanged_ViewModel_LaunchConfiguration_AvailableMonitors(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_LaunchConfiguration_AvailableMonitors(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_LaunchConfiguration_AvailableMonitors(ObservableCollection<LaunchConfigurationViewModel.MonitorItem> obj)
			{
				if (obj != cache_ViewModel_LaunchConfiguration_AvailableMonitors)
				{
					if (cache_ViewModel_LaunchConfiguration_AvailableMonitors != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_LaunchConfiguration_AvailableMonitors).PropertyChanged -= PropertyChanged_ViewModel_LaunchConfiguration_AvailableMonitors;
						((INotifyCollectionChanged)cache_ViewModel_LaunchConfiguration_AvailableMonitors).CollectionChanged -= CollectionChanged_ViewModel_LaunchConfiguration_AvailableMonitors;
						cache_ViewModel_LaunchConfiguration_AvailableMonitors = null;
					}
					if (obj != null)
					{
						cache_ViewModel_LaunchConfiguration_AvailableMonitors = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_LaunchConfiguration_AvailableMonitors;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_LaunchConfiguration_AvailableMonitors;
					}
				}
			}

			public void RegisterTwoWayListener_67(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_67_IsOn();
				});
			}

			public void RegisterTwoWayListener_68(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_68_IsOn();
				});
			}

			public void RegisterTwoWayListener_72(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_72_IsOn();
				});
			}

			public void RegisterTwoWayListener_73(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_73_IsOn();
				});
			}

			public void RegisterTwoWayListener_74(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_74_IsOn();
				});
			}

			public void RegisterTwoWayListener_75(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_75_Value();
				});
			}

			public void RegisterTwoWayListener_77(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_77_IsOn();
				});
			}

			public void RegisterTwoWayListener_78(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_78_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_81(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_81_IsOn();
				});
			}

			public void RegisterTwoWayListener_82(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_82_Value();
				});
			}

			public void RegisterTwoWayListener_83(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_83_IsOn();
				});
			}

			public void RegisterTwoWayListener_88(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_88_IsOn();
				});
			}

			public void RegisterTwoWayListener_89(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_89_IsOn();
				});
			}

			public void RegisterTwoWayListener_91(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_91_IsOn();
				});
			}

			public void RegisterTwoWayListener_92(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_92_IsOn();
				});
			}

			public void RegisterTwoWayListener_93(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_93_IsOn();
				});
			}

			public void RegisterTwoWayListener_99(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_99_IsOn();
				});
			}

			public void RegisterTwoWayListener_117(ListView sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_117_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_125(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_125_IsOn();
				});
			}

			public void RegisterTwoWayListener_126(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_126_IsOn();
				});
			}

			public void RegisterTwoWayListener_128(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_128_IsOn();
				});
			}

			public void RegisterTwoWayListener_129(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_129_IsOn();
				});
			}

			public void RegisterTwoWayListener_132(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_132_IsOn();
				});
			}

			public void RegisterTwoWayListener_163(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_163_IsOn();
				});
			}

			public void RegisterTwoWayListener_165(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_165_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_166(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_166_IsOn();
				});
			}

			public void RegisterTwoWayListener_167(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_167_IsOn();
				});
			}

			public void RegisterTwoWayListener_168(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_168_IsOn();
				});
			}

			public void RegisterTwoWayListener_169(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_169_IsOn();
				});
			}

			public void RegisterTwoWayListener_170(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_170_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_171(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_171_Text();
				};
			}

			public void RegisterTwoWayListener_173(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_173_Text();
				};
			}

			public void RegisterTwoWayListener_174(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_174_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_183(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_183_Text();
				};
			}

			public void RegisterTwoWayListener_184(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_184_Text();
				};
			}

			public void RegisterTwoWayListener_185(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_185_IsOn();
				});
			}

			public void RegisterTwoWayListener_186(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_186_IsOn();
				});
			}

			public void RegisterTwoWayListener_188(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_188_Value();
				});
			}

			public void RegisterTwoWayListener_189(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_189_Value();
				});
			}

			public void RegisterTwoWayListener_190(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_190_IsOn();
				});
			}

			public void RegisterTwoWayListener_191(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_191_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_192(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_192_Value();
				});
			}

			public void RegisterTwoWayListener_193(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_193_Value();
				});
			}

			public void RegisterTwoWayListener_194(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_194_Value();
				});
			}

			public void RegisterTwoWayListener_195(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_195_IsOn();
				});
			}

			public void RegisterTwoWayListener_196(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_196_IsOn();
				});
			}

			public void RegisterTwoWayListener_198(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_198_Text();
				};
			}

			public void RegisterTwoWayListener_199(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_199_Value();
				});
			}

			public void RegisterTwoWayListener_200(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_200_Text();
				};
			}

			public void RegisterTwoWayListener_201(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_201_Value();
				});
			}

			public void RegisterTwoWayListener_202(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_202_Text();
				};
			}

			public void RegisterTwoWayListener_203(Slider sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(RangeBase.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_203_Value();
				});
			}

			public void RegisterTwoWayListener_204(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_204_IsOn();
				});
			}

			public void RegisterTwoWayListener_205(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_205_IsOn();
				});
			}

			public void RegisterTwoWayListener_206(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_206_IsOn();
				});
			}

			public void RegisterTwoWayListener_207(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_207_IsOn();
				});
			}

			public void RegisterTwoWayListener_208(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_208_IsOn();
				});
			}

			public void RegisterTwoWayListener_209(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_209_IsOn();
				});
			}

			public void RegisterTwoWayListener_210(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_210_IsOn();
				});
			}

			public void RegisterTwoWayListener_211(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_211_IsOn();
				});
			}

			public void RegisterTwoWayListener_212(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_212_IsOn();
				});
			}

			public void RegisterTwoWayListener_213(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_213_IsOn();
				});
			}

			public void RegisterTwoWayListener_214(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_214_IsOn();
				});
			}

			public void RegisterTwoWayListener_215(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_215_IsOn();
				});
			}

			public void RegisterTwoWayListener_216(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_216_IsOn();
				});
			}

			public void RegisterTwoWayListener_217(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_217_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_218(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_218_IsOn();
				});
			}

			public void RegisterTwoWayListener_219(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_219_IsOn();
				});
			}

			public void RegisterTwoWayListener_220(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_220_IsOn();
				});
			}

			public void RegisterTwoWayListener_221(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_221_IsOn();
				});
			}

			public void RegisterTwoWayListener_222(ColorPickerButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ColorPickerButton.ColorProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_222_Color();
				});
			}

			public void RegisterTwoWayListener_226(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_226_IsOn();
				});
			}

			public void RegisterTwoWayListener_227(ColorPickerButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ColorPickerButton.ColorProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_227_Color();
				});
			}
		}

		private SettingsPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private TextBlock obj53;

		private InfoBar obj60;

		private TextBlock obj61;

		private Button obj62;

		private TextBlock obj63;

		private Button obj64;

		private ToggleSwitch obj67;

		private ToggleSwitch obj68;

		private ToggleSwitch obj72;

		private ToggleSwitch obj73;

		private ToggleSwitch obj74;

		private NumberBox obj75;

		private Button obj76;

		private ToggleSwitch obj77;

		private ComboBox obj78;

		private TextBlock obj79;

		private Button obj80;

		private ToggleSwitch obj81;

		private NumberBox obj82;

		private ToggleSwitch obj83;

		private StackPanel obj84;

		private Button obj85;

		private TextBlock obj86;

		private Button obj87;

		private ToggleSwitch obj88;

		private ToggleSwitch obj89;

		private ToggleSwitch obj91;

		private ToggleSwitch obj92;

		private ToggleSwitch obj93;

		private ItemsRepeater obj94;

		private ToggleSwitch obj99;

		private RadioButton obj100;

		private RadioButton obj101;

		private RadioButton obj102;

		private RadioButton obj103;

		private RadioButton obj104;

		private RadioButton obj105;

		private RadioButton obj106;

		private RadioButton obj107;

		private RadioButton obj108;

		private RadioButton obj109;

		private RadioButton obj110;

		private RadioButton obj111;

		private RadioButton obj112;

		private RadioButton obj113;

		private RadioButton obj114;

		private TextBlock obj115;

		private ItemsControl obj116;

		private ListView obj117;

		private ToggleSwitch obj125;

		private ToggleSwitch obj126;

		private ToggleSwitch obj128;

		private ToggleSwitch obj129;

		private ToggleSwitch obj132;

		private ComboBox obj136;

		private ComboBox obj139;

		private ComboBox obj142;

		private ComboBox obj145;

		private ComboBox obj148;

		private ComboBox obj150;

		private ComboBox obj151;

		private TextBlock obj157;

		private Button obj158;

		private Button obj159;

		private Button obj160;

		private Button obj162;

		private ToggleSwitch obj163;

		private ContentControl obj164;

		private ComboBox obj165;

		private ToggleSwitch obj166;

		private ToggleSwitch obj167;

		private ToggleSwitch obj168;

		private ToggleSwitch obj169;

		private ComboBox obj170;

		private TextBox obj171;

		private Button obj172;

		private TextBox obj173;

		private ComboBox obj174;

		private Button obj177;

		private Button obj178;

		private Button obj179;

		private Button obj180;

		private Button obj181;

		private Button obj182;

		private TextBox obj183;

		private TextBox obj184;

		private ToggleSwitch obj185;

		private ToggleSwitch obj186;

		private StackPanel obj187;

		private Slider obj188;

		private Slider obj189;

		private ToggleSwitch obj190;

		private ComboBox obj191;

		private Slider obj192;

		private Slider obj193;

		private Slider obj194;

		private ToggleSwitch obj195;

		private ToggleSwitch obj196;

		private TextBox obj198;

		private Slider obj199;

		private TextBox obj200;

		private Slider obj201;

		private TextBox obj202;

		private Slider obj203;

		private ToggleSwitch obj204;

		private ToggleSwitch obj205;

		private ToggleSwitch obj206;

		private ToggleSwitch obj207;

		private ToggleSwitch obj208;

		private ToggleSwitch obj209;

		private ToggleSwitch obj210;

		private ToggleSwitch obj211;

		private ToggleSwitch obj212;

		private ToggleSwitch obj213;

		private ToggleSwitch obj214;

		private ToggleSwitch obj215;

		private ToggleSwitch obj216;

		private ComboBox obj217;

		private ToggleSwitch obj218;

		private ToggleSwitch obj219;

		private ToggleSwitch obj220;

		private ToggleSwitch obj221;

		private ColorPickerButton obj222;

		private Button obj223;

		private Border obj224;

		private TextBlock obj225;

		private ToggleSwitch obj226;

		private ColorPickerButton obj227;

		private Button obj228;

		private RadioButton obj229;

		private RadioButton obj230;

		private RadioButton obj231;

		private SettingsPage_obj1_BindingsTracking bindingsTracking;

		public SettingsPage_obj1_Bindings()
		{
			bindingsTracking = new SettingsPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 53:
				obj53 = target.As<TextBlock>();
				break;
			case 60:
				obj60 = target.As<InfoBar>();
				break;
			case 61:
				obj61 = target.As<TextBlock>();
				break;
			case 62:
				obj62 = target.As<Button>();
				break;
			case 63:
				obj63 = target.As<TextBlock>();
				break;
			case 64:
				obj64 = target.As<Button>();
				break;
			case 67:
				obj67 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_67(obj67);
				break;
			case 68:
				obj68 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_68(obj68);
				break;
			case 72:
				obj72 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_72(obj72);
				break;
			case 73:
				obj73 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_73(obj73);
				break;
			case 74:
				obj74 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_74(obj74);
				break;
			case 75:
				obj75 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_75(obj75);
				break;
			case 76:
				obj76 = target.As<Button>();
				break;
			case 77:
				obj77 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_77(obj77);
				break;
			case 78:
				obj78 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_78(obj78);
				break;
			case 79:
				obj79 = target.As<TextBlock>();
				break;
			case 80:
				obj80 = target.As<Button>();
				break;
			case 81:
				obj81 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_81(obj81);
				break;
			case 82:
				obj82 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_82(obj82);
				break;
			case 83:
				obj83 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_83(obj83);
				break;
			case 84:
				obj84 = target.As<StackPanel>();
				break;
			case 85:
				obj85 = target.As<Button>();
				break;
			case 86:
				obj86 = target.As<TextBlock>();
				break;
			case 87:
				obj87 = target.As<Button>();
				break;
			case 88:
				obj88 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_88(obj88);
				break;
			case 89:
				obj89 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_89(obj89);
				break;
			case 91:
				obj91 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_91(obj91);
				break;
			case 92:
				obj92 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_92(obj92);
				break;
			case 93:
				obj93 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_93(obj93);
				break;
			case 94:
				obj94 = target.As<ItemsRepeater>();
				break;
			case 99:
				obj99 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_99(obj99);
				break;
			case 100:
				obj100 = target.As<RadioButton>();
				break;
			case 101:
				obj101 = target.As<RadioButton>();
				break;
			case 102:
				obj102 = target.As<RadioButton>();
				break;
			case 103:
				obj103 = target.As<RadioButton>();
				break;
			case 104:
				obj104 = target.As<RadioButton>();
				break;
			case 105:
				obj105 = target.As<RadioButton>();
				break;
			case 106:
				obj106 = target.As<RadioButton>();
				break;
			case 107:
				obj107 = target.As<RadioButton>();
				break;
			case 108:
				obj108 = target.As<RadioButton>();
				break;
			case 109:
				obj109 = target.As<RadioButton>();
				break;
			case 110:
				obj110 = target.As<RadioButton>();
				break;
			case 111:
				obj111 = target.As<RadioButton>();
				break;
			case 112:
				obj112 = target.As<RadioButton>();
				break;
			case 113:
				obj113 = target.As<RadioButton>();
				break;
			case 114:
				obj114 = target.As<RadioButton>();
				break;
			case 115:
				obj115 = target.As<TextBlock>();
				break;
			case 116:
				obj116 = target.As<ItemsControl>();
				break;
			case 117:
				obj117 = target.As<ListView>();
				bindingsTracking.RegisterTwoWayListener_117(obj117);
				break;
			case 125:
				obj125 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_125(obj125);
				break;
			case 126:
				obj126 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_126(obj126);
				break;
			case 128:
				obj128 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_128(obj128);
				break;
			case 129:
				obj129 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_129(obj129);
				break;
			case 132:
				obj132 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_132(obj132);
				break;
			case 136:
				obj136 = target.As<ComboBox>();
				break;
			case 139:
				obj139 = target.As<ComboBox>();
				break;
			case 142:
				obj142 = target.As<ComboBox>();
				break;
			case 145:
				obj145 = target.As<ComboBox>();
				break;
			case 148:
				obj148 = target.As<ComboBox>();
				break;
			case 150:
				obj150 = target.As<ComboBox>();
				break;
			case 151:
				obj151 = target.As<ComboBox>();
				break;
			case 157:
				obj157 = target.As<TextBlock>();
				break;
			case 158:
				obj158 = target.As<Button>();
				break;
			case 159:
				obj159 = target.As<Button>();
				break;
			case 160:
				obj160 = target.As<Button>();
				break;
			case 162:
				obj162 = target.As<Button>();
				break;
			case 163:
				obj163 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_163(obj163);
				break;
			case 164:
				obj164 = target.As<ContentControl>();
				break;
			case 165:
				obj165 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_165(obj165);
				break;
			case 166:
				obj166 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_166(obj166);
				break;
			case 167:
				obj167 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_167(obj167);
				break;
			case 168:
				obj168 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_168(obj168);
				break;
			case 169:
				obj169 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_169(obj169);
				break;
			case 170:
				obj170 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_170(obj170);
				break;
			case 171:
				obj171 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_171(obj171);
				break;
			case 172:
				obj172 = target.As<Button>();
				break;
			case 173:
				obj173 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_173(obj173);
				break;
			case 174:
				obj174 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_174(obj174);
				break;
			case 177:
				obj177 = target.As<Button>();
				break;
			case 178:
				obj178 = target.As<Button>();
				break;
			case 179:
				obj179 = target.As<Button>();
				break;
			case 180:
				obj180 = target.As<Button>();
				break;
			case 181:
				obj181 = target.As<Button>();
				break;
			case 182:
				obj182 = target.As<Button>();
				break;
			case 183:
				obj183 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_183(obj183);
				break;
			case 184:
				obj184 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_184(obj184);
				break;
			case 185:
				obj185 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_185(obj185);
				break;
			case 186:
				obj186 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_186(obj186);
				break;
			case 187:
				obj187 = target.As<StackPanel>();
				break;
			case 188:
				obj188 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_188(obj188);
				break;
			case 189:
				obj189 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_189(obj189);
				break;
			case 190:
				obj190 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_190(obj190);
				break;
			case 191:
				obj191 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_191(obj191);
				break;
			case 192:
				obj192 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_192(obj192);
				break;
			case 193:
				obj193 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_193(obj193);
				break;
			case 194:
				obj194 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_194(obj194);
				break;
			case 195:
				obj195 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_195(obj195);
				break;
			case 196:
				obj196 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_196(obj196);
				break;
			case 198:
				obj198 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_198(obj198);
				break;
			case 199:
				obj199 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_199(obj199);
				break;
			case 200:
				obj200 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_200(obj200);
				break;
			case 201:
				obj201 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_201(obj201);
				break;
			case 202:
				obj202 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_202(obj202);
				break;
			case 203:
				obj203 = target.As<Slider>();
				bindingsTracking.RegisterTwoWayListener_203(obj203);
				break;
			case 204:
				obj204 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_204(obj204);
				break;
			case 205:
				obj205 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_205(obj205);
				break;
			case 206:
				obj206 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_206(obj206);
				break;
			case 207:
				obj207 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_207(obj207);
				break;
			case 208:
				obj208 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_208(obj208);
				break;
			case 209:
				obj209 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_209(obj209);
				break;
			case 210:
				obj210 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_210(obj210);
				break;
			case 211:
				obj211 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_211(obj211);
				break;
			case 212:
				obj212 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_212(obj212);
				break;
			case 213:
				obj213 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_213(obj213);
				break;
			case 214:
				obj214 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_214(obj214);
				break;
			case 215:
				obj215 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_215(obj215);
				break;
			case 216:
				obj216 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_216(obj216);
				break;
			case 217:
				obj217 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_217(obj217);
				break;
			case 218:
				obj218 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_218(obj218);
				break;
			case 219:
				obj219 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_219(obj219);
				break;
			case 220:
				obj220 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_220(obj220);
				break;
			case 221:
				obj221 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_221(obj221);
				break;
			case 222:
				obj222 = target.As<ColorPickerButton>();
				bindingsTracking.RegisterTwoWayListener_222(obj222);
				break;
			case 223:
				obj223 = target.As<Button>();
				break;
			case 224:
				obj224 = target.As<Border>();
				break;
			case 225:
				obj225 = target.As<TextBlock>();
				break;
			case 226:
				obj226 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_226(obj226);
				break;
			case 227:
				obj227 = target.As<ColorPickerButton>();
				bindingsTracking.RegisterTwoWayListener_227(obj227);
				break;
			case 228:
				obj228 = target.As<Button>();
				break;
			case 229:
				obj229 = target.As<RadioButton>();
				break;
			case 230:
				obj230 = target.As<RadioButton>();
				break;
			case 231:
				obj231 = target.As<RadioButton>();
				break;
			case 54:
			case 55:
			case 56:
			case 57:
			case 58:
			case 59:
			case 65:
			case 66:
			case 69:
			case 70:
			case 71:
			case 90:
			case 95:
			case 96:
			case 97:
			case 98:
			case 118:
			case 119:
			case 120:
			case 121:
			case 122:
			case 123:
			case 124:
			case 127:
			case 130:
			case 131:
			case 133:
			case 134:
			case 135:
			case 137:
			case 138:
			case 140:
			case 141:
			case 143:
			case 144:
			case 146:
			case 147:
			case 149:
			case 152:
			case 153:
			case 154:
			case 155:
			case 156:
			case 161:
			case 175:
			case 176:
			case 197:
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
				dataRoot = newDataRoot.As<SettingsPage>();
				return true;
			}
			return false;
		}

		public void Activated(object obj, Microsoft.UI.Xaml.WindowActivatedEventArgs data)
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

		private void Update_(SettingsPage obj, int phase)
		{
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel(obj.ViewModel, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_QuickFpsKeyChoices(obj.QuickFpsKeyChoices, phase);
				}
			}
		}

		private void Update_ViewModel(SettingsViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_AppVersion(obj.AppVersion, phase);
					Update_ViewModel_PathError(obj.PathError, phase);
					Update_ViewModel_HasPathError(obj.HasPathError, phase);
					Update_ViewModel_CachePath(obj.CachePath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ChangeCachePathCommand(obj.ChangeCachePathCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_DataPath(obj.DataPath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ChangeDataPathCommand(obj.ChangeDataPathCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IgnorePluginGameVersionRestriction(obj.IgnorePluginGameVersionRestriction, phase);
					Update_ViewModel_IgnoreConstraintRestrictions(obj.IgnoreConstraintRestrictions, phase);
					Update_ViewModel_IsCaptchaNoticeEnabled(obj.IsCaptchaNoticeEnabled, phase);
					Update_ViewModel_IsCaptchaPopupDisabled(obj.IsCaptchaPopupDisabled, phase);
					Update_ViewModel_IsMemoryReleaseEnabled(obj.IsMemoryReleaseEnabled, phase);
					Update_ViewModel_CpuUsageWarningThreshold(obj.CpuUsageWarningThreshold, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ResetCpuUsageWarningSettingsCommand(obj.ResetCpuUsageWarningSettingsCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsCpuUsageWarningEnabled(obj.IsCpuUsageWarningEnabled, phase);
					Update_ViewModel_AppProcessPriority(obj.AppProcessPriority, phase);
					Update_ViewModel_WebView2CacheSize(obj.WebView2CacheSize, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ClearWebView2CacheCommand(obj.ClearWebView2CacheCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsBetterGICloseOnExitEnabled(obj.IsBetterGICloseOnExitEnabled, phase);
					Update_ViewModel_BetterGIStartupDelaySeconds(obj.BetterGIStartupDelaySeconds, phase);
					Update_ViewModel_IsBetterGIIntegrationEnabled(obj.IsBetterGIIntegrationEnabled, phase);
					Update_ViewModel_IsStartupSoundEnabled(obj.IsStartupSoundEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SelectStartupSoundCommand(obj.SelectStartupSoundCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_StartupSoundPath(obj.StartupSoundPath, phase);
					Update_ViewModel_HasCustomStartupSound(obj.HasCustomStartupSound, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ClearStartupSoundCommand(obj.ClearStartupSoundCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsStartupEnabled(obj.IsStartupEnabled, phase);
					Update_ViewModel_IsMinWindowSizeLimitEnabled(obj.IsMinWindowSizeLimitEnabled, phase);
					Update_ViewModel_IsSaveWindowSizeEnabled(obj.IsSaveWindowSizeEnabled, phase);
					Update_ViewModel_MinimizeToTray(obj.MinimizeToTray, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_NavItems(obj.NavItems, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsPluginContentTranslationEnabled(obj.IsPluginContentTranslationEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SelectedLanguage(obj.SelectedLanguage, phase);
					Update_ViewModel_SwitchLanguageCommand(obj.SwitchLanguageCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CheckinOptionsCaption(obj.CheckinOptionsCaption, phase);
					Update_ViewModel_IsBatchCheckinEnabled(obj.IsBatchCheckinEnabled, phase);
					Update_ViewModel_CheckinGames(obj.CheckinGames, phase);
					Update_ViewModel_CanEditCheckinGames(obj.CanEditCheckinGames, phase);
					Update_ViewModel_CheckinAccounts(obj.CheckinAccounts, phase);
					Update_ViewModel_SelectedCheckinAccount(obj.SelectedCheckinAccount, phase);
					Update_ViewModel_IsAutoCheckinEnabled(obj.IsAutoCheckinEnabled, phase);
					Update_ViewModel_CanEditCheckinOptions(obj.CanEditCheckinOptions, phase);
					Update_ViewModel_IsCloudGameCheckinEnabled(obj.IsCloudGameCheckinEnabled, phase);
					Update_ViewModel_IsCommunityCheckinEnabled(obj.IsCommunityCheckinEnabled, phase);
					Update_ViewModel_IsGameCheckinEnabled(obj.IsGameCheckinEnabled, phase);
					Update_ViewModel_ScreenshotSavePath(obj.ScreenshotSavePath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SelectScreenshotFolderCommand(obj.SelectScreenshotFolderCommand, phase);
					Update_ViewModel_ClearScreenshotFolderCommand(obj.ClearScreenshotFolderCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasScreenshotSavePath(obj.HasScreenshotSavePath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_OpenScreenshotFolderCommand(obj.OpenScreenshotFolderCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ScreenshotHotkey(obj.ScreenshotHotkey, phase);
					Update_ViewModel_IsScreenshotEnabled(obj.IsScreenshotEnabled, phase);
					Update_ViewModel_LaunchConfiguration(obj.LaunchConfiguration, phase);
					Update_ViewModel_IsHamburgerButtonEnabled(obj.IsHamburgerButtonEnabled, phase);
					Update_ViewModel_IsPageOverlaySemiTransparentEnabled(obj.IsPageOverlaySemiTransparentEnabled, phase);
					Update_ViewModel_GlobalBackgroundImageOpacity(obj.GlobalBackgroundImageOpacity, phase);
					Update_ViewModel_IsBackgroundImageAntialiasEnabled(obj.IsBackgroundImageAntialiasEnabled, phase);
					Update_ViewModel_BackgroundImageAntialiasStrength(obj.BackgroundImageAntialiasStrength, phase);
					Update_ViewModel_BackgroundQuality(obj.BackgroundQuality, phase);
					Update_ViewModel_ContentFrameBackgroundOpacity(obj.ContentFrameBackgroundOpacity, phase);
					Update_ViewModel_GlobalBackgroundOverlayOpacity(obj.GlobalBackgroundOverlayOpacity, phase);
					Update_ViewModel_PageOverlayTargetOpacity(obj.PageOverlayTargetOpacity, phase);
					Update_ViewModel_IsAcrylicOverlayEnabled(obj.IsAcrylicOverlayEnabled, phase);
					Update_ViewModel_GameCheckinTextColor(obj.GameCheckinTextColor, phase);
					Update_ViewModel_GameCheckinTextOpacity(obj.GameCheckinTextOpacity, phase);
					Update_ViewModel_LaunchButtonTextColor(obj.LaunchButtonTextColor, phase);
					Update_ViewModel_LaunchButtonTextOpacity(obj.LaunchButtonTextOpacity, phase);
					Update_ViewModel_GameNewsCardTextColor(obj.GameNewsCardTextColor, phase);
					Update_ViewModel_GameNewsCardTextOpacity(obj.GameNewsCardTextOpacity, phase);
					Update_ViewModel_ShowDailyNoteTransformer(obj.ShowDailyNoteTransformer, phase);
					Update_ViewModel_ShowDailyNoteExpeditions(obj.ShowDailyNoteExpeditions, phase);
					Update_ViewModel_ShowDailyNoteHomeCoin(obj.ShowDailyNoteHomeCoin, phase);
					Update_ViewModel_ShowDailyNoteDailyTasks(obj.ShowDailyNoteDailyTasks, phase);
					Update_ViewModel_ShowDailyNoteResin(obj.ShowDailyNoteResin, phase);
					Update_ViewModel_IsHideDailyNoteCardEnabled(obj.IsHideDailyNoteCardEnabled, phase);
					Update_ViewModel_ShowWidgetBBS(obj.ShowWidgetBBS, phase);
					Update_ViewModel_ShowWidgetVideo(obj.ShowWidgetVideo, phase);
					Update_ViewModel_ShowWidgetDailyNoteWindow(obj.ShowWidgetDailyNoteWindow, phase);
					Update_ViewModel_ShowWidgetPlayerRole(obj.ShowWidgetPlayerRole, phase);
					Update_ViewModel_ShowWidgetInventory(obj.ShowWidgetInventory, phase);
					Update_ViewModel_ShowWidgetAchievement(obj.ShowWidgetAchievement, phase);
					Update_ViewModel_ShowWidgetGacha(obj.ShowWidgetGacha, phase);
					Update_ViewModel_AnnouncementViewMode(obj.AnnouncementViewMode, phase);
					Update_ViewModel_IsShowWidgetCardEnabled(obj.IsShowWidgetCardEnabled, phase);
					Update_ViewModel_IsShowPresetCardEnabled(obj.IsShowPresetCardEnabled, phase);
					Update_ViewModel_IsHideCheckinCardEnabled(obj.IsHideCheckinCardEnabled, phase);
					Update_ViewModel_IsHideGameNewsCardEnabled(obj.IsHideGameNewsCardEnabled, phase);
					Update_ViewModel_IsManualThemeColorEnabled(obj.IsManualThemeColorEnabled, phase);
					Update_ViewModel_LaunchButtonOverlayColorObj(obj.LaunchButtonOverlayColorObj, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ResetLaunchButtonOverlayColorCommand(obj.ResetLaunchButtonOverlayColorCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_AutoThemeColorPreviewBrush(obj.AutoThemeColorPreviewBrush, phase);
					Update_ViewModel_AutoThemeColorPreviewVisibility(obj.AutoThemeColorPreviewVisibility, phase);
					Update_ViewModel_AutoThemeColorPreviewText(obj.AutoThemeColorPreviewText, phase);
					Update_ViewModel_IsAutoThemeColorEnabled(obj.IsAutoThemeColorEnabled, phase);
					Update_ViewModel_AppThemeColorObj(obj.AppThemeColorObj, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ResetAppThemeColorCommand(obj.ResetAppThemeColorCommand, phase);
					Update_ViewModel_SwitchThemeCommand(obj.SwitchThemeCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_ElementTheme(obj.ElementTheme, phase);
				}
			}
		}

		private void Update_ViewModel_AppVersion(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj53, obj, null);
			}
		}

		private void Update_ViewModel_PathError(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj60, obj, null);
			}
		}

		private void Update_ViewModel_HasPathError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj60, obj);
			}
		}

		private void Update_ViewModel_CachePath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj61, obj, null);
			}
		}

		private void Update_ViewModel_ChangeCachePathCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj62, obj, null);
			}
		}

		private void Update_ViewModel_DataPath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj63, obj, null);
			}
		}

		private void Update_ViewModel_ChangeDataPathCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj64, obj, null);
			}
		}

		private void Update_ViewModel_IgnorePluginGameVersionRestriction(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj67, obj);
			}
		}

		private void Update_ViewModel_IgnoreConstraintRestrictions(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj68, obj);
			}
		}

		private void Update_ViewModel_IsCaptchaNoticeEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj72, obj);
			}
		}

		private void Update_ViewModel_IsCaptchaPopupDisabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj73, obj);
			}
		}

		private void Update_ViewModel_IsMemoryReleaseEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj74, obj);
			}
		}

		private void Update_ViewModel_CpuUsageWarningThreshold(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj75, obj);
			}
		}

		private void Update_ViewModel_ResetCpuUsageWarningSettingsCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj76, obj, null);
			}
		}

		private void Update_ViewModel_IsCpuUsageWarningEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj77, obj);
			}
		}

		private void Update_ViewModel_AppProcessPriority(AppProcessPriority obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj78, (int)LookupConverter("EnumToIntConverter").Convert(obj, typeof(int), null, null));
			}
		}

		private void Update_ViewModel_WebView2CacheSize(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj79, obj, null);
			}
		}

		private void Update_ViewModel_ClearWebView2CacheCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj80, obj, null);
			}
		}

		private void Update_ViewModel_IsBetterGICloseOnExitEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj81, obj);
			}
		}

		private void Update_ViewModel_BetterGIStartupDelaySeconds(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj82, obj);
			}
		}

		private void Update_ViewModel_IsBetterGIIntegrationEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj83, obj);
			}
		}

		private void Update_ViewModel_IsStartupSoundEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_IsStartupSoundEnabled_Cast_IsStartupSoundEnabled_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj88, obj);
			}
		}

		private void Update_ViewModel_IsStartupSoundEnabled_Cast_IsStartupSoundEnabled_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj84, obj);
			}
		}

		private void Update_ViewModel_SelectStartupSoundCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj85, obj, null);
			}
		}

		private void Update_ViewModel_StartupSoundPath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj86, obj, null);
			}
		}

		private void Update_ViewModel_HasCustomStartupSound(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj86, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj87, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_ClearStartupSoundCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj87, obj, null);
			}
		}

		private void Update_ViewModel_IsStartupEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj89, obj);
			}
		}

		private void Update_ViewModel_IsMinWindowSizeLimitEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj91, obj);
			}
		}

		private void Update_ViewModel_IsSaveWindowSizeEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj92, obj);
			}
		}

		private void Update_ViewModel_MinimizeToTray(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj93, obj);
			}
		}

		private void Update_ViewModel_NavItems(ObservableCollection<NavItemConfig> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj94, obj, null);
			}
		}

		private void Update_ViewModel_IsPluginContentTranslationEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj99, obj);
			}
		}

		private void Update_ViewModel_SelectedLanguage(AppLanguage obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj100, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "4", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj101, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "5", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj102, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "8", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj103, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "13", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj104, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "10", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj105, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "12", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj106, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "14", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj107, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "0", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj108, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "1", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj109, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "2", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj110, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "3", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj111, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "7", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj112, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "9", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj113, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "6", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj114, (bool?)LookupConverter("LanguageEnumToBooleanConverter").Convert(obj, typeof(bool?), "11", null), null);
			}
		}

		private void Update_ViewModel_SwitchLanguageCommand(ICommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj100, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj101, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj102, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj103, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj104, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj105, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj106, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj107, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj108, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj109, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj110, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj111, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj112, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj113, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj114, obj, null);
			}
		}

		private void Update_ViewModel_CheckinOptionsCaption(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj115, obj, null);
			}
		}

		private void Update_ViewModel_IsBatchCheckinEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_IsBatchCheckinEnabled_Cast_IsBatchCheckinEnabled_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj125, obj);
			}
		}

		private void Update_ViewModel_IsBatchCheckinEnabled_Cast_IsBatchCheckinEnabled_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj115, obj);
			}
		}

		private void Update_ViewModel_CheckinGames(ObservableCollection<CheckinGameItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CheckinGames(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj116, obj, null);
			}
		}

		private void Update_ViewModel_CanEditCheckinGames(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj116, obj);
			}
		}

		private void Update_ViewModel_CheckinAccounts(ObservableCollection<CheckinAccountItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CheckinAccounts(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj117, obj, null);
			}
		}

		private void Update_ViewModel_SelectedCheckinAccount(CheckinAccountItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_SelectedCheckinAccount(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj117, obj, null);
			}
		}

		private void Update_ViewModel_IsAutoCheckinEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj126, obj);
			}
		}

		private void Update_ViewModel_CanEditCheckinOptions(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj128, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj129, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj132, obj);
			}
		}

		private void Update_ViewModel_IsCloudGameCheckinEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj128, obj);
			}
		}

		private void Update_ViewModel_IsCommunityCheckinEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj129, obj);
			}
		}

		private void Update_ViewModel_IsGameCheckinEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj132, obj);
			}
		}

		private void Update_QuickFpsKeyChoices(ObservableCollection<VirtualKeyOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj136, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj139, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj142, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj145, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj148, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj150, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj151, obj, null);
			}
		}

		private void Update_ViewModel_ScreenshotSavePath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj157, obj, null);
			}
		}

		private void Update_ViewModel_SelectScreenshotFolderCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj158, obj, null);
			}
		}

		private void Update_ViewModel_ClearScreenshotFolderCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj159, obj, null);
			}
		}

		private void Update_ViewModel_HasScreenshotSavePath(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj159, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_OpenScreenshotFolderCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj160, obj, null);
			}
		}

		private void Update_ViewModel_ScreenshotHotkey(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj162, obj, null);
			}
		}

		private void Update_ViewModel_IsScreenshotEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj163, obj);
			}
		}

		private void Update_ViewModel_LaunchConfiguration(LaunchConfigurationViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_LaunchConfiguration(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_LaunchConfiguration_IsReady(obj.IsReady, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LaunchConfiguration_PostLaunchBehaviorItems(obj.PostLaunchBehaviorItems, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_LaunchConfiguration_SelectedPostLaunchBehaviorItem(obj.SelectedPostLaunchBehaviorItem, phase);
					Update_ViewModel_LaunchConfiguration_IsRedeemCodeNotificationEnabled(obj.IsRedeemCodeNotificationEnabled, phase);
					Update_ViewModel_LaunchConfiguration_IsUsingHoyolabAccount(obj.IsUsingHoyolabAccount, phase);
					Update_ViewModel_LaunchConfiguration_IsPluginConflictCheckEnabled(obj.IsPluginConflictCheckEnabled, phase);
					Update_ViewModel_LaunchConfiguration_IsPluginConflictMainDllOnly(obj.IsPluginConflictMainDllOnly, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LaunchConfiguration_InjectionModules(obj.InjectionModules, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_LaunchConfiguration_SelectedInjectionModule(obj.SelectedInjectionModule, phase);
					Update_ViewModel_LaunchConfiguration_CustomGameExeName(obj.CustomGameExeName, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LaunchConfiguration_ResetGameExeNameCommand(obj.ResetGameExeNameCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_LaunchConfiguration_CustomLaunchParameters(obj.CustomLaunchParameters, phase);
					Update_ViewModel_LaunchConfiguration_AvailableMonitors(obj.AvailableMonitors, phase);
					Update_ViewModel_LaunchConfiguration_SelectedMonitor(obj.SelectedMonitor, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LaunchConfiguration_SetResolutionPresetCommand(obj.SetResolutionPresetCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_LaunchConfiguration_LaunchArgsWidth(obj.LaunchArgsWidth, phase);
					Update_ViewModel_LaunchConfiguration_LaunchArgsHeight(obj.LaunchArgsHeight, phase);
					Update_ViewModel_LaunchConfiguration_IsCustomLaunchParametersEnabled(obj.IsCustomLaunchParametersEnabled, phase);
				}
			}
		}

		private void Update_ViewModel_LaunchConfiguration_IsReady(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj164, obj);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_PostLaunchBehaviorItems(List<LaunchConfigurationViewModel.PostLaunchBehaviorItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj165, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_SelectedPostLaunchBehaviorItem(LaunchConfigurationViewModel.PostLaunchBehaviorItem obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj165, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_IsRedeemCodeNotificationEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj166, obj);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_IsUsingHoyolabAccount(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj167, obj);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_IsPluginConflictCheckEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj168, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj169, obj);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_IsPluginConflictMainDllOnly(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj168, obj);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_InjectionModules(List<LaunchConfigurationViewModel.InjectionModuleItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj170, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_SelectedInjectionModule(LaunchConfigurationViewModel.InjectionModuleItem obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj170, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_CustomGameExeName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj171, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_ResetGameExeNameCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj172, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_CustomLaunchParameters(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj173, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_AvailableMonitors(ObservableCollection<LaunchConfigurationViewModel.MonitorItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_LaunchConfiguration_AvailableMonitors(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj174, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_SelectedMonitor(LaunchConfigurationViewModel.MonitorItem obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj174, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_SetResolutionPresetCommand(IRelayCommand<string> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj177, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj178, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj179, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj180, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj181, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj182, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_LaunchArgsWidth(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj183, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_LaunchArgsHeight(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj184, obj, null);
			}
		}

		private void Update_ViewModel_LaunchConfiguration_IsCustomLaunchParametersEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj185, obj);
			}
		}

		private void Update_ViewModel_IsHamburgerButtonEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj186, obj);
			}
		}

		private void Update_ViewModel_IsPageOverlaySemiTransparentEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				Update_ViewModel_IsPageOverlaySemiTransparentEnabled_Cast_IsPageOverlaySemiTransparentEnabled_To_Visibility((!obj) ? Visibility.Collapsed : Visibility.Visible, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj195, obj);
			}
		}

		private void Update_ViewModel_IsPageOverlaySemiTransparentEnabled_Cast_IsPageOverlaySemiTransparentEnabled_To_Visibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj187, obj);
			}
		}

		private void Update_ViewModel_GlobalBackgroundImageOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj188, obj);
			}
		}

		private void Update_ViewModel_IsBackgroundImageAntialiasEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj189, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj190, obj);
			}
		}

		private void Update_ViewModel_BackgroundImageAntialiasStrength(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj189, obj);
			}
		}

		private void Update_ViewModel_BackgroundQuality(BackgroundImageQuality obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj191, (int)LookupConverter("EnumToIntConverter").Convert(obj, typeof(int), null, null));
			}
		}

		private void Update_ViewModel_ContentFrameBackgroundOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj192, obj);
			}
		}

		private void Update_ViewModel_GlobalBackgroundOverlayOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj193, obj);
			}
		}

		private void Update_ViewModel_PageOverlayTargetOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj194, obj);
			}
		}

		private void Update_ViewModel_IsAcrylicOverlayEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj196, obj);
			}
		}

		private void Update_ViewModel_GameCheckinTextColor(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj198, obj, null);
			}
		}

		private void Update_ViewModel_GameCheckinTextOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj199, obj);
			}
		}

		private void Update_ViewModel_LaunchButtonTextColor(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj200, obj, null);
			}
		}

		private void Update_ViewModel_LaunchButtonTextOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj201, obj);
			}
		}

		private void Update_ViewModel_GameNewsCardTextColor(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj202, obj, null);
			}
		}

		private void Update_ViewModel_GameNewsCardTextOpacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj203, obj);
			}
		}

		private void Update_ViewModel_ShowDailyNoteTransformer(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj204, obj);
			}
		}

		private void Update_ViewModel_ShowDailyNoteExpeditions(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj205, obj);
			}
		}

		private void Update_ViewModel_ShowDailyNoteHomeCoin(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj206, obj);
			}
		}

		private void Update_ViewModel_ShowDailyNoteDailyTasks(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj207, obj);
			}
		}

		private void Update_ViewModel_ShowDailyNoteResin(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj208, obj);
			}
		}

		private void Update_ViewModel_IsHideDailyNoteCardEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj209, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetBBS(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj210, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetVideo(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj211, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetDailyNoteWindow(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj212, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetPlayerRole(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj213, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetInventory(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj214, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetAchievement(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj215, obj);
			}
		}

		private void Update_ViewModel_ShowWidgetGacha(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj216, obj);
			}
		}

		private void Update_ViewModel_AnnouncementViewMode(AnnouncementViewMode obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj217, (int)LookupConverter("EnumToIntConverter").Convert(obj, typeof(int), null, null));
			}
		}

		private void Update_ViewModel_IsShowWidgetCardEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj218, obj);
			}
		}

		private void Update_ViewModel_IsShowPresetCardEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj219, obj);
			}
		}

		private void Update_ViewModel_IsHideCheckinCardEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj220, obj);
			}
		}

		private void Update_ViewModel_IsHideGameNewsCardEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj221, obj);
			}
		}

		private void Update_ViewModel_IsManualThemeColorEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj222, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj223, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj227, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj228, obj);
			}
		}

		private void Update_ViewModel_LaunchButtonOverlayColorObj(Color obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Controls_ColorPickerButton_Color(obj222, obj);
			}
		}

		private void Update_ViewModel_ResetLaunchButtonOverlayColorCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj223, obj, null);
			}
		}

		private void Update_ViewModel_AutoThemeColorPreviewBrush(SolidColorBrush obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj224, obj, null);
			}
		}

		private void Update_ViewModel_AutoThemeColorPreviewVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj224, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj225, obj);
			}
		}

		private void Update_ViewModel_AutoThemeColorPreviewText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj225, obj, null);
			}
		}

		private void Update_ViewModel_IsAutoThemeColorEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj226, obj);
			}
		}

		private void Update_ViewModel_AppThemeColorObj(Color obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Controls_ColorPickerButton_Color(obj227, obj);
			}
		}

		private void Update_ViewModel_ResetAppThemeColorCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj228, obj, null);
			}
		}

		private void Update_ViewModel_SwitchThemeCommand(ICommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj229, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj230, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj231, obj, null);
			}
		}

		private void Update_ViewModel_ElementTheme(ElementTheme obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj229, (bool?)LookupConverter("EnumToBooleanConverter").Convert(obj, typeof(bool?), "Light", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj230, (bool?)LookupConverter("EnumToBooleanConverter").Convert(obj, typeof(bool?), "Dark", null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj231, (bool?)LookupConverter("EnumToBooleanConverter").Convert(obj, typeof(bool?), "Default", null), null);
			}
		}

		private void UpdateTwoWay_67_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IgnorePluginGameVersionRestriction = obj67.IsOn;
			}
		}

		private void UpdateTwoWay_68_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IgnoreConstraintRestrictions = obj68.IsOn;
			}
		}

		private void UpdateTwoWay_72_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCaptchaNoticeEnabled = obj72.IsOn;
			}
		}

		private void UpdateTwoWay_73_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCaptchaPopupDisabled = obj73.IsOn;
			}
		}

		private void UpdateTwoWay_74_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsMemoryReleaseEnabled = obj74.IsOn;
			}
		}

		private void UpdateTwoWay_75_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.CpuUsageWarningThreshold = obj75.Value;
			}
		}

		private void UpdateTwoWay_77_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCpuUsageWarningEnabled = obj77.IsOn;
			}
		}

		private void UpdateTwoWay_78_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AppProcessPriority = (AppProcessPriority)LookupConverter("EnumToIntConverter").ConvertBack(obj78.SelectedIndex, typeof(AppProcessPriority), null, null);
			}
		}

		private void UpdateTwoWay_81_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsBetterGICloseOnExitEnabled = obj81.IsOn;
			}
		}

		private void UpdateTwoWay_82_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.BetterGIStartupDelaySeconds = obj82.Value;
			}
		}

		private void UpdateTwoWay_83_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsBetterGIIntegrationEnabled = obj83.IsOn;
			}
		}

		private void UpdateTwoWay_88_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsStartupSoundEnabled = obj88.IsOn;
			}
		}

		private void UpdateTwoWay_89_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsStartupEnabled = obj89.IsOn;
			}
		}

		private void UpdateTwoWay_91_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsMinWindowSizeLimitEnabled = obj91.IsOn;
			}
		}

		private void UpdateTwoWay_92_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsSaveWindowSizeEnabled = obj92.IsOn;
			}
		}

		private void UpdateTwoWay_93_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.MinimizeToTray = obj93.IsOn;
			}
		}

		private void UpdateTwoWay_99_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsPluginContentTranslationEnabled = obj99.IsOn;
			}
		}

		private void UpdateTwoWay_117_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedCheckinAccount = (CheckinAccountItem)obj117.SelectedItem;
			}
		}

		private void UpdateTwoWay_125_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsBatchCheckinEnabled = obj125.IsOn;
			}
		}

		private void UpdateTwoWay_126_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAutoCheckinEnabled = obj126.IsOn;
			}
		}

		private void UpdateTwoWay_128_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCloudGameCheckinEnabled = obj128.IsOn;
			}
		}

		private void UpdateTwoWay_129_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCommunityCheckinEnabled = obj129.IsOn;
			}
		}

		private void UpdateTwoWay_132_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsGameCheckinEnabled = obj132.IsOn;
			}
		}

		private void UpdateTwoWay_163_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsScreenshotEnabled = obj163.IsOn;
			}
		}

		private void UpdateTwoWay_165_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.SelectedPostLaunchBehaviorItem = (LaunchConfigurationViewModel.PostLaunchBehaviorItem)obj165.SelectedItem;
			}
		}

		private void UpdateTwoWay_166_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.IsRedeemCodeNotificationEnabled = obj166.IsOn;
			}
		}

		private void UpdateTwoWay_167_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.IsUsingHoyolabAccount = obj167.IsOn;
			}
		}

		private void UpdateTwoWay_168_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.IsPluginConflictMainDllOnly = obj168.IsOn;
			}
		}

		private void UpdateTwoWay_169_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.IsPluginConflictCheckEnabled = obj169.IsOn;
			}
		}

		private void UpdateTwoWay_170_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.SelectedInjectionModule = (LaunchConfigurationViewModel.InjectionModuleItem)obj170.SelectedItem;
			}
		}

		private void UpdateTwoWay_171_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.CustomGameExeName = obj171.Text;
			}
		}

		private void UpdateTwoWay_173_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.CustomLaunchParameters = obj173.Text;
			}
		}

		private void UpdateTwoWay_174_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.SelectedMonitor = (LaunchConfigurationViewModel.MonitorItem)obj174.SelectedItem;
			}
		}

		private void UpdateTwoWay_183_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.LaunchArgsWidth = obj183.Text;
			}
		}

		private void UpdateTwoWay_184_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.LaunchArgsHeight = obj184.Text;
			}
		}

		private void UpdateTwoWay_185_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null && dataRoot.ViewModel.LaunchConfiguration != null)
			{
				dataRoot.ViewModel.LaunchConfiguration.IsCustomLaunchParametersEnabled = obj185.IsOn;
			}
		}

		private void UpdateTwoWay_186_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsHamburgerButtonEnabled = obj186.IsOn;
			}
		}

		private void UpdateTwoWay_188_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.GlobalBackgroundImageOpacity = obj188.Value;
			}
		}

		private void UpdateTwoWay_189_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.BackgroundImageAntialiasStrength = obj189.Value;
			}
		}

		private void UpdateTwoWay_190_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsBackgroundImageAntialiasEnabled = obj190.IsOn;
			}
		}

		private void UpdateTwoWay_191_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.BackgroundQuality = (BackgroundImageQuality)LookupConverter("EnumToIntConverter").ConvertBack(obj191.SelectedIndex, typeof(BackgroundImageQuality), null, null);
			}
		}

		private void UpdateTwoWay_192_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ContentFrameBackgroundOpacity = obj192.Value;
			}
		}

		private void UpdateTwoWay_193_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.GlobalBackgroundOverlayOpacity = obj193.Value;
			}
		}

		private void UpdateTwoWay_194_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.PageOverlayTargetOpacity = obj194.Value;
			}
		}

		private void UpdateTwoWay_195_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsPageOverlaySemiTransparentEnabled = obj195.IsOn;
			}
		}

		private void UpdateTwoWay_196_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAcrylicOverlayEnabled = obj196.IsOn;
			}
		}

		private void UpdateTwoWay_198_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.GameCheckinTextColor = obj198.Text;
			}
		}

		private void UpdateTwoWay_199_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.GameCheckinTextOpacity = obj199.Value;
			}
		}

		private void UpdateTwoWay_200_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.LaunchButtonTextColor = obj200.Text;
			}
		}

		private void UpdateTwoWay_201_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.LaunchButtonTextOpacity = obj201.Value;
			}
		}

		private void UpdateTwoWay_202_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.GameNewsCardTextColor = obj202.Text;
			}
		}

		private void UpdateTwoWay_203_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.GameNewsCardTextOpacity = obj203.Value;
			}
		}

		private void UpdateTwoWay_204_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowDailyNoteTransformer = obj204.IsOn;
			}
		}

		private void UpdateTwoWay_205_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowDailyNoteExpeditions = obj205.IsOn;
			}
		}

		private void UpdateTwoWay_206_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowDailyNoteHomeCoin = obj206.IsOn;
			}
		}

		private void UpdateTwoWay_207_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowDailyNoteDailyTasks = obj207.IsOn;
			}
		}

		private void UpdateTwoWay_208_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowDailyNoteResin = obj208.IsOn;
			}
		}

		private void UpdateTwoWay_209_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsHideDailyNoteCardEnabled = obj209.IsOn;
			}
		}

		private void UpdateTwoWay_210_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetBBS = obj210.IsOn;
			}
		}

		private void UpdateTwoWay_211_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetVideo = obj211.IsOn;
			}
		}

		private void UpdateTwoWay_212_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetDailyNoteWindow = obj212.IsOn;
			}
		}

		private void UpdateTwoWay_213_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetPlayerRole = obj213.IsOn;
			}
		}

		private void UpdateTwoWay_214_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetInventory = obj214.IsOn;
			}
		}

		private void UpdateTwoWay_215_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetAchievement = obj215.IsOn;
			}
		}

		private void UpdateTwoWay_216_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ShowWidgetGacha = obj216.IsOn;
			}
		}

		private void UpdateTwoWay_217_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AnnouncementViewMode = (AnnouncementViewMode)LookupConverter("EnumToIntConverter").ConvertBack(obj217.SelectedIndex, typeof(AnnouncementViewMode), null, null);
			}
		}

		private void UpdateTwoWay_218_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsShowWidgetCardEnabled = obj218.IsOn;
			}
		}

		private void UpdateTwoWay_219_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsShowPresetCardEnabled = obj219.IsOn;
			}
		}

		private void UpdateTwoWay_220_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsHideCheckinCardEnabled = obj220.IsOn;
			}
		}

		private void UpdateTwoWay_221_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsHideGameNewsCardEnabled = obj221.IsOn;
			}
		}

		private void UpdateTwoWay_222_Color()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.LaunchButtonOverlayColorObj = obj222.Color;
			}
		}

		private void UpdateTwoWay_226_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAutoThemeColorEnabled = obj226.IsOn;
			}
		}

		private void UpdateTwoWay_227_Color()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AppThemeColorObj = obj227.Color;
			}
		}
	}

	private bool _isSyncingModTrustMode;

	private bool _isModTrustPackageVerified;

	private ModTrustEnforcement _lastEnabledModTrustMode = ModTrustEnforcement.Warn;

	private bool _isSyncingPluginConfigGuard;

	private DispatcherTimer? _pluginConfigGuardTimer;

	private const string PredownloadTargetSettingKey = "PredownloadTargetServer";

	private List<PredownloadTargetChoice>? _predownloadTargetChoices;

	private bool _isRestoringPredownloadTarget;

	private bool _isRefreshingQuickFps;

	private bool _isSyncingTemporaryDevAuth;

	private bool _isVerifyingSsl;

	private Window _easterEggWindow;

	private bool _cpuUsageWarningToggleLoaded;

	private bool _isNavigatingFromMenu;

	private DispatcherTimer? _navLockTimer;

	private static readonly string[] _sectionTags = new string[24]
	{
		"AppearanceItem", "HomeCardsItem", "GameAnnouncementItem", "WidgetsItem", "NotesItem", "HomeTextItem", "ImageSourceItem", "BackgroundItem", "WindowEffectsItem", "LaunchConfigItem",
		"ScreenshotSettingsItem", "QuickFpsItem", "CheckinSettingsItem", "LanguageItem", "WindowBehaviorItem", "StartupItem", "StartupSoundItem", "AdvancedOptionsItem", "StoragePathItem", "UpdateItem",
		"AboutItem", "SecurityAuthItem", "ServiceStatusItem", "McpItem"
	};

	private readonly List<SettingsSearchResult> _searchIndex = new List<SettingsSearchResult>();

	private FrameworkElement? _highlightedRow;

	private Brush? _highlightedRowOriginalBackground;

	private DispatcherTimer? _highlightTimer;

	private bool _isRecordingHotkey;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Page SettingsPageRoot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NavigationView SettingsNavigationView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer SettingsScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AppearanceItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HomeCardsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel GameAnnouncementItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel WidgetsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel NotesItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel HomeTextItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ImageSourceItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel BackgroundItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel WindowEffectsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel LaunchConfigItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ScreenshotSettingsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel QuickFpsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel CheckinSettingsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel LanguageItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel WindowBehaviorItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel StartupItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel StartupSoundItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AdvancedOptionsItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel StoragePathItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel UpdateItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AboutItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel SecurityAuthItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ServiceStatusItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel McpItem;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ModTrustInstallRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ModTrustSyncButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox ModTrustModeComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch LaunchSignatureVerificationToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ModTrustInstallUserButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ModTrustUninstallUserButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ModTrustInstallMachineButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ModTrustUninstallMachineButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ModTrustStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ModTrustRootInfoText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch PluginConfigGuardToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock PluginConfigGuardCaption;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch TemporaryDeveloperAuthToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button EasterEggButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel PredownloadDevPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ApplyPredownloadRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnApplyPredownload;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnPredownloadGame;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox PredownloadTargetCombo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CheckUpdateButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Rectangle DeviceInfoRowDivider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid DeviceInfoRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid NotificationPositionSettingRow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar QuickFpsAdminInfoBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuickFpsSlot5Label;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NumberBox QuickFpsSlot5FpsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsSlot5KeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuickFpsSlot4Label;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NumberBox QuickFpsSlot4FpsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsSlot4KeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuickFpsSlot3Label;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NumberBox QuickFpsSlot3FpsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsSlot3KeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuickFpsSlot2Label;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NumberBox QuickFpsSlot2FpsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsSlot2KeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock QuickFpsSlot1Label;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NumberBox QuickFpsSlot1FpsBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsSlot1KeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private NumberBox QuickFpsStepBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsIncreaseKeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox QuickFpsDecreaseKeyBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch QuickFpsAdjustToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch QuickFpsSwitchToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch QuickFpsGameOnlyToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleSwitch QuickFpsEnabledToggle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock HotkeyRecordingHint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button ScreenshotHotkeyButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ComboBox InjectionModuleComboBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider BgImageOpacitySlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider BackgroundAntialiasStrengthSlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider FrameOpacitySlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider OverlayOpacitySlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Slider PageOverlayOpacitySlider;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ImageSourcePanel ImageSourcePreviewPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AutoSuggestBox SettingsSearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ISettingsPage_Bindings Bindings;

	private CodeSigningTrustService TrustService => App.GetService<CodeSigningTrustService>();

	public ObservableCollection<VirtualKeyOption> QuickFpsKeyChoices { get; } = VirtualKeyCatalog.CreateQuickFpsOptions();

	private static QuickFpsHotkeyService QuickFpsService => App.GetService<QuickFpsHotkeyService>();

	private NumberBox[] QuickFpsSlotFpsBoxes => new NumberBox[5] { QuickFpsSlot1FpsBox, QuickFpsSlot2FpsBox, QuickFpsSlot3FpsBox, QuickFpsSlot4FpsBox, QuickFpsSlot5FpsBox };

	private ComboBox[] QuickFpsSlotKeyBoxes => new ComboBox[5] { QuickFpsSlot1KeyBox, QuickFpsSlot2KeyBox, QuickFpsSlot3KeyBox, QuickFpsSlot4KeyBox, QuickFpsSlot5KeyBox };

	private TextBlock[] QuickFpsSlotLabels => new TextBlock[5] { QuickFpsSlot1Label, QuickFpsSlot2Label, QuickFpsSlot3Label, QuickFpsSlot4Label, QuickFpsSlot5Label };

	public SettingsViewModel ViewModel { get; }

	private async void OnCheckinAccountMoveUpClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: CheckinAccountItem tag })
		{
			await ViewModel.MoveCheckinAccountAsync(tag, -1);
		}
	}

	private async void OnCheckinAccountMoveDownClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: CheckinAccountItem tag })
		{
			await ViewModel.MoveCheckinAccountAsync(tag, 1);
		}
	}

	private void OnOpenHDRSettingsClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement target)
		{
			GenshinHDRSettingPanel.ShowAt(target, FlyoutPlacementMode.BottomEdgeAlignedRight);
		}
	}

	private void OnCloudCredentialClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: string tag }))
		{
			return;
		}
		CloudCredentialWindow obj = new CloudCredentialWindow(tag)
		{
			ExtendsContentIntoTitleBar = true
		};
		Microsoft.UI.WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(obj));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			SizeInt32 size = new SizeInt32(1280, 720);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
		}
		obj.Activate();
	}

	private async void OnRemoveCloudCredentialClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: var tag } && tag is string uid && await new ContentDialog
		{
			Title = "RemoveCloudCredentialConfirmTitle".GetLocalized(),
			Content = "RemoveCloudCredentialConfirmContent".GetLocalized(),
			PrimaryButtonText = "DeleteLabel".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await ViewModel.RemoveCloudCredentialAsync(uid);
		}
	}

	private void OnOpenDeviceInfoWindowClick(object sender, RoutedEventArgs e)
	{
		OpenDeviceInfoWindowAsync();
	}

	private async Task OpenDeviceInfoWindowAsync()
	{
		if (!(await HasDeveloperAccessAsync()))
		{
			await ShowSafeDialogAsync(new ContentDialog
			{
				Title = "ErrorTitle".GetLocalized(),
				Content = "GameUpdate_DevOnly".GetLocalized(),
				CloseButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			});
		}
		else
		{
			new DeviceInfoWindow().Activate();
		}
	}

	private async Task UpdateDeviceInfoRowVisibilityAsync()
	{
		Visibility visibility = ((!(await IsDevFeaturesEnabledAsync())) ? Visibility.Collapsed : Visibility.Visible);
		DeviceInfoRow.Visibility = visibility;
		DeviceInfoRowDivider.Visibility = visibility;
	}

	private static async Task<bool> IsDevFeaturesEnabledAsync()
	{
		DeveloperAuthorizationService service = App.GetService<DeveloperAuthorizationService>();
		if (service != null && service.IsTemporaryAuthorized)
		{
			return true;
		}
		ILocalSettingsService service2 = App.GetService<ILocalSettingsService>();
		if (service2 == null)
		{
			return false;
		}
		object obj = await service2.ReadSettingAsync("IsDevFeaturesEnabled");
		return obj != null && Convert.ToBoolean(obj);
	}

	private static async Task<bool> HasDeveloperAccessAsync()
	{
		DeveloperAuthorizationService authorizationService = App.GetService<DeveloperAuthorizationService>();
		if (authorizationService != null && authorizationService.IsTemporaryAuthorized)
		{
			return true;
		}
		if (!(await IsDevFeaturesEnabledAsync()))
		{
			return false;
		}
		bool flag = authorizationService != null;
		if (flag)
		{
			flag = await authorizationService.IsAuthorizedAsync();
		}
		return flag;
	}

	private void OnScreenshotHotkeyButtonClick(object sender, RoutedEventArgs e)
	{
		if (!_isRecordingHotkey)
		{
			_isRecordingHotkey = true;
			HotkeyRecordingHint.Visibility = Visibility.Visible;
			ScreenshotHotkeyButton.Content = "...";
			ScreenshotHotkeyButton.KeyDown += OnHotkeyRecordKeyDown;
			ScreenshotHotkeyButton.Focus(FocusState.Programmatic);
		}
	}

	private void OnHotkeyRecordKeyDown(object sender, KeyRoutedEventArgs e)
	{
		VirtualKey key = e.Key;
		if (key != VirtualKey.Control && key != VirtualKey.Shift && key != VirtualKey.Menu && key != VirtualKey.LeftControl && key != VirtualKey.RightControl && key != VirtualKey.LeftShift && key != VirtualKey.RightShift && key != VirtualKey.LeftMenu && key != VirtualKey.RightMenu)
		{
			List<string> list = new List<string>();
			CoreVirtualKeyStates keyStateForCurrentThread = InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Control);
			CoreVirtualKeyStates keyStateForCurrentThread2 = InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Shift);
			CoreVirtualKeyStates keyStateForCurrentThread3 = InputKeyboardSource.GetKeyStateForCurrentThread(VirtualKey.Menu);
			if (keyStateForCurrentThread.HasFlag(CoreVirtualKeyStates.Down))
			{
				list.Add("Ctrl");
			}
			if (keyStateForCurrentThread3.HasFlag(CoreVirtualKeyStates.Down))
			{
				list.Add("Alt");
			}
			if (keyStateForCurrentThread2.HasFlag(CoreVirtualKeyStates.Down))
			{
				list.Add("Shift");
			}
			list.Add(key.ToString());
			string text = string.Join("+", list);
			ViewModel.ScreenshotHotkey = text;
			ScreenshotHotkeyButton.Content = text;
			_isRecordingHotkey = false;
			HotkeyRecordingHint.Visibility = Visibility.Collapsed;
			ScreenshotHotkeyButton.KeyDown -= OnHotkeyRecordKeyDown;
			e.Handled = true;
		}
	}

	private async void OnIndependentDeploymentClick(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			Title = "Settings_Disclaimer".GetLocalized(),
			Content = "Settings_IndependentDeploymentDesc".GetLocalized(),
			PrimaryButtonText = "Settings_ContinueVisit".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			Launcher.LaunchUriAsync(new Uri("https://github.com/Marchen-orz/MiyoQian"));
		}
	}

	private void OnIdentifyMonitorsClick(object sender, RoutedEventArgs e)
	{
		MonitorHelper.IdentifyAll();
	}

	private async void OnCloudGameCheckinInfoClick(object sender, RoutedEventArgs e)
	{
		await new ContentDialog
		{
			Title = "Settings_CloudCheckinNote".GetLocalized(),
			Content = "Settings_CloudCheckinNoteDesc".GetLocalized(),
			CloseButtonText = "GotItBtn".GetLocalized(),
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	private async void OnCpuUsageWarningToggled(object sender, RoutedEventArgs e)
	{
		if (!_cpuUsageWarningToggleLoaded)
		{
			_cpuUsageWarningToggleLoaded = true;
		}
		else if (sender is ToggleSwitch { IsOn: false })
		{
			await new ContentDialog
			{
				Title = "Settings_CpuWarningDisabledTitle".GetLocalized(),
				Content = "Settings_CpuWarningDisabledDesc".GetLocalized(),
				CloseButtonText = "GotItBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync();
		}
	}

	private async Task RefreshModTrustUiAsync()
	{
		SelectModTrustMode(ModTrustGate.ReadMode());
		try
		{
			TrustServiceStatus trustServiceStatus = await Task.Run(() => TrustService.GetStatus());
			if (ModTrustStatusText != null)
			{
				ModTrustStatusText.Text = BuildStatusText(trustServiceStatus);
			}
			if (ModTrustRootInfoText != null)
			{
				string text = (trustServiceStatus.PackageVerified ? string.Empty : (trustServiceStatus.PackageError ?? "ModTrust_PackageMissing".GetLocalized()));
				ModTrustRootInfoText.Text = text;
				ModTrustRootInfoText.Visibility = (string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible);
			}
			if (ModTrustModeComboBox != null)
			{
				_isModTrustPackageVerified = trustServiceStatus.PackageVerified;
				ModTrustModeComboBox.IsEnabled = trustServiceStatus.PackageVerified && LaunchSignatureVerificationToggle.IsOn;
			}
			if (ModTrustInstallUserButton != null)
			{
				ModTrustInstallUserButton.IsEnabled = trustServiceStatus.PackageVerified && !trustServiceStatus.MachineProvidesTrust && !trustServiceStatus.UserScopeManaged;
			}
			if (ModTrustUninstallUserButton != null)
			{
				ModTrustUninstallUserButton.IsEnabled = trustServiceStatus.PackageVerified && trustServiceStatus.UserScopeManaged;
			}
			if (ModTrustInstallMachineButton != null)
			{
				ModTrustInstallMachineButton.IsEnabled = trustServiceStatus.PackageVerified && !trustServiceStatus.MachineScopeManaged;
			}
			if (ModTrustUninstallMachineButton != null)
			{
				ModTrustUninstallMachineButton.IsEnabled = trustServiceStatus.PackageVerified && trustServiceStatus.MachineScopeManaged;
			}
			if (ModTrustSyncButton != null)
			{
				ModTrustSyncButton.IsEnabled = false;
			}
		}
		catch (Exception)
		{
		}
	}

	private static string BuildStatusText(TrustServiceStatus status)
	{
		if (!status.PackageVerified)
		{
			return status.PackageError ?? "ModTrust_PackageMissing".GetLocalized();
		}
		string text = string.Format(arg0: (status.UserScopeManaged && status.MachineProvidesTrust) ? "ModTrust_InstalledBoth".GetLocalized() : (status.MachineProvidesTrust ? "ModTrust_InstalledMachineEffective".GetLocalized() : ((!status.UserScopeManaged) ? "ModTrust_NotInstalled".GetLocalized() : "ModTrust_InstalledUser".GetLocalized())), format: "ModTrust_StatusFormat".GetLocalized(), arg1: "本地证书包（不联网同步）");
		if (status.MachineProvidesTrust && !status.UserScopeManaged)
		{
			text = text + Environment.NewLine + "ModTrust_MachineHint".GetLocalized();
		}
		return text;
	}

	private async void OnModTrustRefreshClick(object sender, RoutedEventArgs e)
	{
		await RefreshModTrustUiAsync();
	}

	private async void OnModTrustInstallUserClick(object sender, RoutedEventArgs e)
	{
		await InstallOrUninstallAsync(TrustStoreScope.CurrentUser, install: true);
	}

	private async void OnModTrustUninstallUserClick(object sender, RoutedEventArgs e)
	{
		await InstallOrUninstallAsync(TrustStoreScope.CurrentUser, install: false);
	}

	private async void OnModTrustInstallMachineClick(object sender, RoutedEventArgs e)
	{
		await InstallOrUninstallAsync(TrustStoreScope.LocalMachine, install: true);
	}

	private async void OnModTrustUninstallMachineClick(object sender, RoutedEventArgs e)
	{
		await InstallOrUninstallAsync(TrustStoreScope.LocalMachine, install: false);
	}

	private async void OnModTrustModeSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_isSyncingModTrustMode || !(ModTrustModeComboBox?.SelectedItem is ComboBoxItem { Tag: string tag }) || !Enum.TryParse<ModTrustEnforcement>(tag, ignoreCase: true, out var mode))
		{
			return;
		}
		ModTrustEnforcement current = ModTrustGate.ReadMode();
		if (mode != current)
		{
			if (mode == ModTrustEnforcement.Enforce && await ShowSafeDialogAsync(new ContentDialog
			{
				Title = "ModTrust_StrictTitle".GetLocalized(),
				Content = "ModTrust_StrictConfirm".GetLocalized(),
				PrimaryButtonText = "OkBtn".GetLocalized(),
				CloseButtonText = "CancelBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}) != ContentDialogResult.Primary)
			{
				SelectModTrustMode(current);
			}
			else
			{
				SaveModTrustMode(mode);
			}
		}
	}

	private void OnLaunchSignatureVerificationToggled(object sender, RoutedEventArgs e)
	{
		if (!_isSyncingModTrustMode && sender is ToggleSwitch toggleSwitch)
		{
			ModTrustEnforcement modTrustEnforcement = ModTrustGate.ReadMode();
			ModTrustEnforcement modTrustEnforcement2 = (toggleSwitch.IsOn ? _lastEnabledModTrustMode : ModTrustEnforcement.Off);
			if (modTrustEnforcement2 != modTrustEnforcement)
			{
				SaveModTrustMode(modTrustEnforcement2);
			}
		}
	}

	private void SaveModTrustMode(ModTrustEnforcement mode)
	{
		ModTrustGate.TryWriteMode(mode);
		ModTrustEnforcement mode2 = ModTrustGate.ReadMode();
		SelectModTrustMode(mode2);
	}

	private void SelectModTrustMode(ModTrustEnforcement mode)
	{
		if (ModTrustModeComboBox == null)
		{
			return;
		}
		_isSyncingModTrustMode = true;
		try
		{
			if (mode != ModTrustEnforcement.Off)
			{
				_lastEnabledModTrustMode = mode;
			}
			LaunchSignatureVerificationToggle.IsOn = mode != ModTrustEnforcement.Off;
			ModTrustModeComboBox.IsEnabled = _isModTrustPackageVerified && LaunchSignatureVerificationToggle.IsOn;
			ComboBox modTrustModeComboBox = ModTrustModeComboBox;
			modTrustModeComboBox.SelectedIndex = mode switch
			{
				ModTrustEnforcement.Off => 0, 
				ModTrustEnforcement.Warn => 1, 
				_ => 2, 
			};
		}
		finally
		{
			_isSyncingModTrustMode = false;
		}
	}

	private async Task InstallOrUninstallAsync(TrustStoreScope scope, bool install)
	{
		TrustServiceStatus trustServiceStatus = await Task.Run(() => TrustService.GetStatus());
		if (!trustServiceStatus.PackageVerified)
		{
			await ShowSafeDialogAsync(new ContentDialog
			{
				Title = "ModTrust_Title".GetLocalized(),
				Content = (trustServiceStatus.PackageError ?? "ModTrust_PackageMissing".GetLocalized()),
				CloseButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			});
			return;
		}
		TrustOperationResult trustOperationResult = ((!install) ? (await TrustInstallFlow.UninstallAsync(TrustService, base.XamlRoot, scope)) : (await TrustInstallFlow.InstallAsync(TrustService, base.XamlRoot, scope)));
		TrustOperationResult trustOperationResult2 = trustOperationResult;
		if (trustOperationResult2 != null)
		{
			await ShowSafeDialogAsync(new ContentDialog
			{
				Title = (trustOperationResult2.Ok ? "Success".GetLocalized() : "Failure".GetLocalized()),
				Content = trustOperationResult2.Message,
				CloseButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			});
			await RefreshModTrustUiAsync();
		}
	}

	private void SettingsNavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
	{
		if (_isNavigatingFromMenu || !(args.SelectedItem is NavigationViewItem { Tag: string tag }))
		{
			return;
		}
		ViewModel.RequestSectionAsync(tag);
		_isNavigatingFromMenu = true;
		_navLockTimer?.Stop();
		_navLockTimer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(600.0)
		};
		_navLockTimer.Tick += delegate(object? s, object e)
		{
			((DispatcherTimer)s).Stop();
			_isNavigatingFromMenu = false;
		};
		_navLockTimer.Start();
		FrameworkElement element = FindName(tag) as FrameworkElement;
		if (!(element != null))
		{
			return;
		}
		bool animateScroll = tag != "ImageSourceItem";
		if (element.ActualHeight > 0.0)
		{
			BringElementIntoView(element, animateScroll);
			return;
		}
		RoutedEventHandler loadedHandler = null;
		loadedHandler = delegate
		{
			BringElementIntoView(element, animateScroll);
			element.Loaded -= loadedHandler;
		};
		element.Loaded += loadedHandler;
	}

	private void SettingsScrollViewer_ViewChanged(object sender, ScrollViewerViewChangedEventArgs e)
	{
		if (e.IsIntermediate)
		{
			return;
		}
		if (_isNavigatingFromMenu)
		{
			_navLockTimer?.Stop();
			_isNavigatingFromMenu = false;
			return;
		}
		ScrollViewer scrollViewer = (ScrollViewer)sender;
		double num = scrollViewer.Padding.Top + 1.0;
		string visibleTag = null;
		string[] sectionTags = _sectionTags;
		foreach (string text in sectionTags)
		{
			FrameworkElement frameworkElement = FindName(text) as FrameworkElement;
			if (!(frameworkElement == null) && frameworkElement.TransformToVisual(scrollViewer).TransformPoint(new Point(0f, 0f)).Y <= num)
			{
				visibleTag = text;
			}
		}
		if (visibleTag != null)
		{
			ViewModel.RequestSectionAsync(visibleTag);
			_isNavigatingFromMenu = true;
			NavigationViewItem navigationViewItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == visibleTag);
			if (navigationViewItem != null && (NavigationViewItem)SettingsNavigationView.SelectedItem != navigationViewItem)
			{
				SettingsNavigationView.SelectedItem = navigationViewItem;
			}
			_isNavigatingFromMenu = false;
		}
	}

	private void BringElementIntoView(FrameworkElement element, bool animate = true)
	{
		if (!(element == null))
		{
			BringIntoViewOptions options = new BringIntoViewOptions
			{
				AnimationDesired = animate,
				VerticalAlignmentRatio = 0.0
			};
			element.StartBringIntoView(options);
		}
	}

	public async Task NavigateToUpdateSectionAsync()
	{
		await ViewModel.RequestSectionAsync("UpdateItem");
		NavigationViewItem navigationViewItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "UpdateItem");
		if (navigationViewItem != null)
		{
			SettingsNavigationView.SelectedItem = navigationViewItem;
		}
		await Task.Delay(120);
		if (UpdateItem != null)
		{
			BringElementIntoView(UpdateItem);
		}
		await Task.Delay(120);
		CheckUpdateButton?.Focus(FocusState.Programmatic);
	}

	public async Task NavigateToCheckinSettingsAsync()
	{
		await ViewModel.RequestSectionAsync("CheckinSettingsItem");
		NavigationViewItem navigationViewItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "CheckinSettingsItem");
		if (navigationViewItem != null)
		{
			SettingsNavigationView.SelectedItem = navigationViewItem;
		}
		await Task.Delay(120);
		if (CheckinSettingsItem != null)
		{
			BringElementIntoView(CheckinSettingsItem);
		}
	}

	public async Task NavigateToNotificationPositionAsync()
	{
		await ViewModel.RequestSectionAsync("WindowBehaviorItem");
		NavigationViewItem navigationViewItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "WindowBehaviorItem");
		if (navigationViewItem != null)
		{
			SettingsNavigationView.SelectedItem = navigationViewItem;
		}
		await Task.Delay(120);
		if (NotificationPositionSettingRow != null)
		{
			BringElementIntoView(NotificationPositionSettingRow);
		}
	}

	public async Task NavigateToTrustInstallAsync()
	{
		await ViewModel.RequestSectionAsync("SecurityAuthItem");
		NavigationViewItem navigationViewItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == "SecurityAuthItem");
		if (navigationViewItem != null)
		{
			SettingsNavigationView.SelectedItem = navigationViewItem;
		}
		await Task.Delay(120);
		if (ModTrustInstallRow != null)
		{
			BringElementIntoView(ModTrustInstallRow);
		}
		await Task.Delay(120);
		ModTrustInstallUserButton?.Focus(FocusState.Programmatic);
	}

	private void UpdatePluginConfigGuardUi()
	{
		if (!(PluginConfigGuardToggle == null))
		{
			_isSyncingPluginConfigGuard = true;
			try
			{
				PluginConfigGuardToggle.IsEnabled = !PluginConfigGuard.IsExemptBuild;
				PluginConfigGuardToggle.IsOn = PluginConfigGuard.IsValidationActive;
			}
			finally
			{
				_isSyncingPluginConfigGuard = false;
			}
			UpdatePluginConfigGuardCaption();
			SyncPluginConfigGuardTimer();
		}
	}

	private void UpdatePluginConfigGuardCaption()
	{
		if (!(PluginConfigGuardCaption == null))
		{
			if (PluginConfigGuard.IsExemptBuild)
			{
				PluginConfigGuardCaption.Text = "PluginConfigGuard_CaptionExempt".GetLocalized();
			}
			else if (PluginConfigGuard.IsTemporaryBypassActive)
			{
				TimeSpan temporaryBypassRemaining = PluginConfigGuard.TemporaryBypassRemaining;
				string arg = $"{(int)temporaryBypassRemaining.TotalMinutes:00}:{temporaryBypassRemaining.Seconds:00}";
				PluginConfigGuardCaption.Text = string.Format("PluginConfigGuard_CaptionBypassed".GetLocalized(), arg);
			}
			else
			{
				PluginConfigGuardCaption.Text = "PluginConfigGuard_Caption".GetLocalized();
			}
		}
	}

	private void SyncPluginConfigGuardTimer()
	{
		if (!PluginConfigGuard.IsTemporaryBypassActive)
		{
			_pluginConfigGuardTimer?.Stop();
			_pluginConfigGuardTimer = null;
		}
		else if (!(_pluginConfigGuardTimer != null))
		{
			_pluginConfigGuardTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(1.0)
			};
			_pluginConfigGuardTimer.Tick += OnPluginConfigGuardTimerTick;
			_pluginConfigGuardTimer.Start();
		}
	}

	private void OnPluginConfigGuardTimerTick(object? sender, object e)
	{
		if (!PluginConfigGuard.IsTemporaryBypassActive)
		{
			_pluginConfigGuardTimer?.Stop();
			_pluginConfigGuardTimer = null;
			UpdatePluginConfigGuardUi();
			WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginConfigGuard_Title".GetLocalized(), "PluginConfigGuard_BypassEnded".GetLocalized(), NotificationType.Information));
		}
		else
		{
			UpdatePluginConfigGuardCaption();
		}
	}

	private async void OnPluginConfigGuardToggled(object sender, RoutedEventArgs e)
	{
		if (_isSyncingPluginConfigGuard || !(sender is ToggleSwitch toggleSwitch))
		{
			return;
		}
		if (PluginConfigGuard.IsExemptBuild)
		{
			UpdatePluginConfigGuardUi();
		}
		else if (toggleSwitch.IsOn != PluginConfigGuard.IsValidationActive)
		{
			if (toggleSwitch.IsOn)
			{
				PluginConfigGuard.StopTemporaryBypass();
				UpdatePluginConfigGuardUi();
			}
			else if (!(await IsDeveloperAuthorizedAsync()))
			{
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginConfigGuard_Title".GetLocalized(), "PluginConfigGuard_NeedDevAuth".GetLocalized(), NotificationType.Warning));
				UpdatePluginConfigGuardUi();
			}
			else
			{
				PluginConfigGuard.StartTemporaryBypass();
				UpdatePluginConfigGuardUi();
				WeakReferenceMessenger.Default.Send(new NotificationMessage("PluginConfigGuard_Title".GetLocalized(), "PluginConfigGuard_BypassStarted".GetLocalized(), NotificationType.Information));
			}
		}
	}

	private static async Task<bool> IsDeveloperAuthorizedAsync()
	{
		DeveloperAuthorizationService service = App.GetService<DeveloperAuthorizationService>();
		bool flag = service != null;
		if (flag)
		{
			bool flag2 = service.IsTemporaryAuthorized;
			if (!flag2)
			{
				flag2 = await service.IsAuthorizedAsync();
			}
			flag = flag2;
		}
		return flag;
	}

	private async void OnVerifyPluginSignaturesClick(object sender, RoutedEventArgs e)
	{
		ProgressBar item = new ProgressBar
		{
			IsIndeterminate = true,
			Height = 20.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		TextBlock item2 = new TextBlock
		{
			Text = "PluginSignature_Checking".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Center,
			TextWrapping = TextWrapping.Wrap
		};
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(item2);
		stackPanel.Children.Add(item);
		ContentDialog progressDialog = new ContentDialog
		{
			Title = "Settings_PluginSignature_Title".GetLocalized(),
			Content = stackPanel,
			XamlRoot = base.XamlRoot
		};
		progressDialog.ShowAsync();
		IReadOnlyList<PluginSignatureInfo> results;
		try
		{
			results = await Task.Run((Func<IReadOnlyList<PluginSignatureInfo>>)PluginSignatureVerifier.VerifyInstalledPlugins);
		}
		catch (Exception ex)
		{
			progressDialog.Hide();
			await new ContentDialog
			{
				Title = "ErrorTitle".GetLocalized(),
				Content = string.Format("PluginSignature_Failed".GetLocalized(), ex.Message),
				CloseButtonText = "CloseBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			}.ShowAsync();
			return;
		}
		progressDialog.Hide();
		await ShowPluginSignatureDialogAsync(results);
	}

	private async Task ShowPluginSignatureDialogAsync(IReadOnlyList<PluginSignatureInfo> results)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 8.0
		};
		if (results.Count == 0)
		{
			stackPanel.Children.Add(new TextBlock
			{
				Text = "PluginSignature_NoPlugins".GetLocalized(),
				TextWrapping = TextWrapping.Wrap,
				Opacity = 0.8
			});
		}
		else
		{
			foreach (PluginSignatureInfo result in results)
			{
				stackPanel.Children.Add(BuildPluginSignatureEntry(result));
			}
		}
		ScrollViewer content = new ScrollViewer
		{
			Content = stackPanel,
			MaxHeight = 420.0,
			MinWidth = 420.0,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
			HorizontalScrollMode = ScrollMode.Disabled,
			VerticalScrollMode = ScrollMode.Auto
		};
		await new ContentDialog
		{
			Title = "PluginSignature_DialogTitle".GetLocalized(),
			Content = content,
			CloseButtonText = "CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot,
			Resources = { [(object)"ContentDialogMaxWidth"] = 640.0 }
		}.ShowAsync();
	}

	private static FrameworkElement BuildPluginSignatureEntry(PluginSignatureInfo info)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = info.DisplayName,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis,
			VerticalAlignment = VerticalAlignment.Center
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = (info.IsSigned ? "PluginSignature_Signed".GetLocalized() : "PluginSignature_Unsigned".GetLocalized()),
			FontSize = 12.0,
			Opacity = 0.6,
			VerticalAlignment = VerticalAlignment.Center
		});
		if (!info.IsSigned)
		{
			StackPanel stackPanel2 = new StackPanel
			{
				Spacing = 4.0
			};
			stackPanel2.Children.Add(stackPanel);
			stackPanel2.Children.Add(new TextBlock
			{
				Text = info.TrustStatus,
				FontSize = 12.0,
				TextWrapping = TextWrapping.Wrap,
				Opacity = 0.75
			});
			stackPanel2.Children.Add(new TextBlock
			{
				Text = System.IO.Path.GetFileName(info.FilePath),
				FontSize = 12.0,
				TextWrapping = TextWrapping.Wrap,
				Opacity = 0.5
			});
			return new Border
			{
				CornerRadius = new CornerRadius(6.0),
				Padding = new Thickness(12.0),
				BorderThickness = new Thickness(0.0),
				Child = stackPanel2
			};
		}
		StackPanel stackPanel3 = new StackPanel
		{
			Spacing = 6.0,
			Padding = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		foreach (PluginSignatureDetail detail in info.Details)
		{
			stackPanel3.Children.Add(BuildDetailRow(detail));
		}
		return new Expander
		{
			FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
			Header = stackPanel,
			Content = stackPanel3,
			IsExpanded = false,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			HorizontalContentAlignment = HorizontalAlignment.Stretch
		};
	}

	private static FrameworkElement BuildDetailRow(PluginSignatureDetail detail)
	{
		Grid obj = new Grid
		{
			ColumnSpacing = 8.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(96.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock item = new TextBlock
		{
			Text = detail.Label,
			FontSize = 12.0,
			Opacity = 0.6,
			VerticalAlignment = VerticalAlignment.Top,
			TextWrapping = TextWrapping.Wrap
		};
		TextBlock textBlock = new TextBlock
		{
			Text = detail.Value,
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true
		};
		Grid.SetColumn(textBlock, 1);
		obj.Children.Add(item);
		obj.Children.Add(textBlock);
		return obj;
	}

	private async void OnStartPredownloadClick(object sender, RoutedEventArgs e)
	{
		await StartGameUpdateAsync(GameUpdateOperationKind.Predownload);
	}

	private async void OnApplyPredownloadClick(object sender, RoutedEventArgs e)
	{
		await StartGameUpdateAsync(GameUpdateOperationKind.ApplyPredownload);
	}

	private async void OnPredownloadTargetSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_isRestoringPredownloadTarget && PredownloadTargetCombo.SelectedItem is PredownloadTargetChoice predownloadTargetChoice)
		{
			ILocalSettingsService service = App.GetService<ILocalSettingsService>();
			if (service != null)
			{
				bool? isOversea = predownloadTargetChoice.IsOversea;
				string text = ((!isOversea.HasValue) ? "auto" : ((isOversea != true) ? "chinese" : "oversea"));
				string value = text;
				await service.SaveSettingAsync("PredownloadTargetServer", value);
			}
		}
	}

	private async Task StartGameUpdateAsync(GameUpdateOperationKind kind)
	{
		string gameDir = null;
		IGameConfigService service = App.GetService<IGameConfigService>();
		if (service != null)
		{
			gameDir = await service.GetSavedGamePathAsync();
		}
		if (string.IsNullOrEmpty(gameDir))
		{
			await ShowSafeDialogAsync(new ContentDialog
			{
				Title = "ErrorTitle".GetLocalized(),
				Content = "Err_GamePathNotFound".GetLocalized(),
				CloseButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			});
			return;
		}
		if (File.Exists(gameDir))
		{
			gameDir = System.IO.Path.GetDirectoryName(gameDir) ?? gameDir;
		}
		if (!(await IsDeveloperFeatureEnabledAsync()))
		{
			await ShowSafeDialogAsync(new ContentDialog
			{
				Title = "ErrorTitle".GetLocalized(),
				Content = "GameUpdate_DevOnly".GetLocalized(),
				CloseButtonText = "OkBtn".GetLocalized(),
				XamlRoot = base.XamlRoot
			});
		}
		else
		{
			GameServerScheme schemeOverride = ResolvePredownloadTargetScheme(gameDir);
			new GameUpdateWindow(gameDir, kind, autoStart: false, schemeOverride).Activate();
		}
	}

	private GameServerScheme? ResolvePredownloadTargetScheme(string gameDir)
	{
		if (!(PredownloadTargetCombo.SelectedItem is PredownloadTargetChoice { IsOversea: not null, IsOversea: var isOversea }))
		{
			return null;
		}
		bool value = isOversea.Value;
		GameServerScheme gameServerScheme = App.GetService<GameServerConfigurationService>().TryDetectCurrentScheme(gameDir);
		if (gameServerScheme != null && gameServerScheme.IsOversea == value)
		{
			return gameServerScheme;
		}
		if (!value)
		{
			return GameServerScheme.ChineseOfficialOfficial;
		}
		return GameServerScheme.OverseaOfficialDefault;
	}

	private async Task UpdatePredownloadDevVisibilityAsync()
	{
		bool flag = await IsDeveloperFeatureEnabledAsync();
		PredownloadDevPanel.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		if (flag)
		{
			await EnsurePredownloadTargetChoicesAsync();
		}
	}

	private async Task EnsurePredownloadTargetChoicesAsync()
	{
		if (_predownloadTargetChoices == null)
		{
			_predownloadTargetChoices = new List<PredownloadTargetChoice>(3)
			{
				new PredownloadTargetChoice("GameUpdate_PredownloadTargetAuto".GetLocalized(), null),
				new PredownloadTargetChoice("GameUpdate_PredownloadTargetOversea".GetLocalized(), true),
				new PredownloadTargetChoice("GameUpdate_PredownloadTargetChinese".GetLocalized(), false)
			};
			PredownloadTargetCombo.ItemsSource = _predownloadTargetChoices;
		}
		if (PredownloadTargetCombo.SelectedIndex >= 0)
		{
			return;
		}
		ILocalSettingsService service = App.GetService<ILocalSettingsService>();
		string text = ((service != null) ? (await service.ReadSettingAsync("PredownloadTargetServer")) : null)?.ToString();
		int num = ((text == "oversea") ? 1 : ((text == "chinese") ? 2 : 0));
		int selectedIndex = num;
		_isRestoringPredownloadTarget = true;
		try
		{
			PredownloadTargetCombo.SelectedIndex = selectedIndex;
		}
		finally
		{
			_isRestoringPredownloadTarget = false;
		}
	}

	private async Task<bool> IsDeveloperFeatureEnabledAsync()
	{
		DeveloperAuthorizationService authorizationService = App.GetService<DeveloperAuthorizationService>();
		if (authorizationService == null)
		{
			return false;
		}
		bool flag = authorizationService.IsTemporaryAuthorized;
		if (!flag)
		{
			ILocalSettingsService service = App.GetService<ILocalSettingsService>();
			if (service != null)
			{
				object obj = await service.ReadSettingAsync("IsDevFeaturesEnabled");
				flag = obj != null && Convert.ToBoolean(obj);
			}
		}
		bool flag2 = flag;
		if (flag2)
		{
			flag2 = await authorizationService.IsAuthorizedAsync();
		}
		return flag2;
	}

	private void RefreshQuickFpsSettingsUi()
	{
		if (!base.IsLoaded)
		{
			return;
		}
		QuickFpsSettings settings = QuickFpsService.Settings;
		_isRefreshingQuickFps = true;
		try
		{
			QuickFpsEnabledToggle.IsOn = settings.Enabled;
			QuickFpsGameOnlyToggle.IsOn = settings.ListenOnlyWhileGameRunning;
			QuickFpsSwitchToggle.IsOn = settings.SwitchPresetsEnabled;
			QuickFpsAdjustToggle.IsOn = settings.AdjustEnabled;
			QuickFpsStepBox.Value = settings.AdjustStep;
			QuickFpsIncreaseKeyBox.SelectedValue = settings.IncreaseKey;
			QuickFpsDecreaseKeyBox.SelectedValue = settings.DecreaseKey;
			NumberBox[] quickFpsSlotFpsBoxes = QuickFpsSlotFpsBoxes;
			ComboBox[] quickFpsSlotKeyBoxes = QuickFpsSlotKeyBoxes;
			TextBlock[] quickFpsSlotLabels = QuickFpsSlotLabels;
			for (int i = 0; i < 5; i++)
			{
				quickFpsSlotLabels[i].Text = string.Format(CultureInfo.CurrentCulture, "QuickFpsSlotFormat".GetLocalized(), i + 1);
				quickFpsSlotFpsBoxes[i].Value = settings.SlotFps[i];
				quickFpsSlotKeyBoxes[i].SelectedValue = settings.SlotKeys[i];
			}
		}
		finally
		{
			_isRefreshingQuickFps = false;
		}
		UpdateQuickFpsControlAvailability(settings.Enabled);
	}

	private void UpdateQuickFpsControlAvailability(bool enabled)
	{
		QuickFpsGameOnlyToggle.IsEnabled = enabled;
		QuickFpsSwitchToggle.IsEnabled = enabled;
		QuickFpsAdjustToggle.IsEnabled = enabled;
		QuickFpsStepBox.IsEnabled = enabled;
		QuickFpsIncreaseKeyBox.IsEnabled = enabled;
		QuickFpsDecreaseKeyBox.IsEnabled = enabled;
		NumberBox[] quickFpsSlotFpsBoxes = QuickFpsSlotFpsBoxes;
		ComboBox[] quickFpsSlotKeyBoxes = QuickFpsSlotKeyBoxes;
		for (int i = 0; i < 5; i++)
		{
			quickFpsSlotFpsBoxes[i].IsEnabled = enabled;
			quickFpsSlotKeyBoxes[i].IsEnabled = enabled;
		}
		bool flag = enabled && !SystemEnvironmentHelper.IsRunningAsAdministrator();
		QuickFpsAdminInfoBar.IsOpen = flag;
		QuickFpsAdminInfoBar.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void OnQuickFpsRestartAsAdminClick(object sender, RoutedEventArgs e)
	{
		AppRestartHelper.TryRestart(asAdministrator: true);
	}

	private void OnQuickFpsEnabledToggled(object sender, RoutedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			UpdateQuickFpsControlAvailability(QuickFpsEnabledToggle.IsOn);
			SaveQuickFpsSettingsAsync();
		}
	}

	private void OnQuickFpsGameOnlyToggled(object sender, RoutedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			SaveQuickFpsSettingsAsync();
		}
	}

	private void OnQuickFpsSwitchToggled(object sender, RoutedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			SaveQuickFpsSettingsAsync();
		}
	}

	private void OnQuickFpsAdjustToggled(object sender, RoutedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			SaveQuickFpsSettingsAsync();
		}
	}

	private void OnQuickFpsStepChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
	{
		if (_isRefreshingQuickFps)
		{
			return;
		}
		if (!double.IsFinite(args.NewValue))
		{
			RefreshQuickFpsSettingsUi();
			return;
		}
		int num = ToQuickFpsInt(args.NewValue, 10, 1);
		if (Math.Abs(args.NewValue - (double)num) > 0.001)
		{
			_isRefreshingQuickFps = true;
			try
			{
				sender.Value = num;
			}
			finally
			{
				_isRefreshingQuickFps = false;
			}
		}
		SaveQuickFpsSettingsAsync();
	}

	private void OnQuickFpsSlotFpsChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
	{
		if (_isRefreshingQuickFps)
		{
			return;
		}
		if (!double.IsFinite(args.NewValue))
		{
			RefreshQuickFpsSettingsUi();
			return;
		}
		int num = ToQuickFpsInt(args.NewValue, 60, 1);
		if (Math.Abs(args.NewValue - (double)num) > 0.001)
		{
			_isRefreshingQuickFps = true;
			try
			{
				sender.Value = num;
			}
			finally
			{
				_isRefreshingQuickFps = false;
			}
		}
		SaveQuickFpsSettingsAsync();
	}

	private void OnQuickFpsIncreaseKeyChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			SaveQuickFpsSettingsAsync();
		}
	}

	private void OnQuickFpsDecreaseKeyChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			SaveQuickFpsSettingsAsync();
		}
	}

	private void OnQuickFpsSlotKeyChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_isRefreshingQuickFps)
		{
			SaveQuickFpsSettingsAsync();
		}
	}

	private async Task SaveQuickFpsSettingsAsync()
	{
		if (!base.IsLoaded)
		{
			return;
		}
		QuickFpsSettings quickFpsSettings = new QuickFpsSettings
		{
			Enabled = QuickFpsEnabledToggle.IsOn,
			ListenOnlyWhileGameRunning = QuickFpsGameOnlyToggle.IsOn,
			SwitchPresetsEnabled = QuickFpsSwitchToggle.IsOn,
			AdjustEnabled = QuickFpsAdjustToggle.IsOn,
			AdjustStep = ToQuickFpsInt(QuickFpsStepBox.Value, 10, 1),
			IncreaseKey = ToQuickFpsKey(QuickFpsIncreaseKeyBox.SelectedValue, 38),
			DecreaseKey = ToQuickFpsKey(QuickFpsDecreaseKeyBox.SelectedValue, 40),
			SlotFps = new int[5],
			SlotKeys = new int[5]
		};
		NumberBox[] quickFpsSlotFpsBoxes = QuickFpsSlotFpsBoxes;
		ComboBox[] quickFpsSlotKeyBoxes = QuickFpsSlotKeyBoxes;
		for (int i = 0; i < 5; i++)
		{
			quickFpsSettings.SlotFps[i] = ToQuickFpsInt(quickFpsSlotFpsBoxes[i].Value, 60, 1);
			quickFpsSettings.SlotKeys[i] = ToQuickFpsKey(quickFpsSlotKeyBoxes[i].SelectedValue, 0);
		}
		try
		{
			await QuickFpsService.UpdateSettingsAsync(quickFpsSettings);
		}
		catch (Exception)
		{
		}
	}

	private static int ToQuickFpsInt(double value, int fallback, int minimum)
	{
		if (!double.IsFinite(value))
		{
			return fallback;
		}
		return (int)Math.Clamp(Math.Round(value), minimum, 100000.0);
	}

	private static int ToQuickFpsKey(object? value, int fallback)
	{
		int num = ((value is int num2) ? num2 : ((!(value is double num3) || !double.IsFinite(num3)) ? (-1) : ((int)Math.Round(num3))));
		int num4 = num;
		if (num4 < 0 || num4 >= 256)
		{
			return fallback;
		}
		return num4;
	}

	private void RegisterQuickFpsSettingsListener()
	{
		WeakReferenceMessenger.Default.Register<QuickFpsSettingsChangedMessage>(this, delegate
		{
			base.DispatcherQueue.TryEnqueue(RefreshQuickFpsSettingsUi);
		});
	}

	private void BuildSearchIndex()
	{
		if (_searchIndex.Count > 0)
		{
			return;
		}
		string[] sectionTags = _sectionTags;
		foreach (string text in sectionTags)
		{
			if (FindName(text) is FrameworkElement node)
			{
				string sectionDisplayName = GetSectionDisplayName(text);
				CollectSearchRows(node, text, sectionDisplayName);
			}
		}
	}

	private string GetSectionDisplayName(string tag)
	{
		return SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == tag)?.Content?.ToString() ?? string.Empty;
	}

	private void CollectSearchRows(DependencyObject node, string sectionTag, string sectionName)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(node, i);
			if (child is FrameworkElement { Tag: string tag } frameworkElement && tag == "SettingsRow")
			{
				string text = FindRowTitle(frameworkElement);
				if (!string.IsNullOrWhiteSpace(text))
				{
					_searchIndex.Add(new SettingsSearchResult
					{
						Title = text,
						Section = sectionName,
						SectionTag = sectionTag,
						Element = frameworkElement
					});
				}
			}
			else
			{
				CollectSearchRows(child, sectionTag, sectionName);
			}
		}
	}

	private static string? FindRowTitle(DependencyObject node)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount(node);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(node, i);
			if (child is TextBlock { Tag: string tag } textBlock && tag == "RowTitle")
			{
				return textBlock.Text;
			}
			string text = FindRowTitle(child);
			if (text != null)
			{
				return text;
			}
		}
		return null;
	}

	private void SettingsSearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		if (args.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
		{
			return;
		}
		try
		{
			BuildSearchIndex();
		}
		catch
		{
		}
		string query = sender.Text?.Trim();
		if (string.IsNullOrEmpty(query))
		{
			sender.ItemsSource = null;
			return;
		}
		sender.ItemsSource = (from item in _searchIndex.Where(delegate(SettingsSearchResult item)
			{
				FrameworkElement element = item.Element;
				return (object)element != null && element.Visibility == Visibility.Visible;
			})
			where item.Title.Contains(query, StringComparison.OrdinalIgnoreCase) || item.Section.Contains(query, StringComparison.OrdinalIgnoreCase)
			select item).Take(12).ToList();
	}

	private void SettingsSearchBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
	{
		if (args.SelectedItem is SettingsSearchResult result)
		{
			NavigateToSearchResult(result);
		}
	}

	private void SettingsSearchBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
	{
		if (args.ChosenSuggestion is SettingsSearchResult result)
		{
			NavigateToSearchResult(result);
			return;
		}
		string query = args.QueryText?.Trim();
		if (!string.IsNullOrEmpty(query))
		{
			try
			{
				BuildSearchIndex();
			}
			catch
			{
				return;
			}
			SettingsSearchResult settingsSearchResult = _searchIndex.FirstOrDefault(delegate(SettingsSearchResult item)
			{
				FrameworkElement element = item.Element;
				return (object)element != null && element.Visibility == Visibility.Visible && item.Title.Contains(query, StringComparison.OrdinalIgnoreCase);
			});
			if (settingsSearchResult != null)
			{
				NavigateToSearchResult(settingsSearchResult);
			}
		}
	}

	private void NavigateToSearchResult(SettingsSearchResult result)
	{
		if (!(result.Element == null))
		{
			_isNavigatingFromMenu = true;
			_navLockTimer?.Stop();
			_navLockTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(600.0)
			};
			_navLockTimer.Tick += delegate(object? s, object e)
			{
				((DispatcherTimer)s).Stop();
				_isNavigatingFromMenu = false;
			};
			_navLockTimer.Start();
			NavigationViewItem navigationViewItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault((NavigationViewItem item) => item.Tag?.ToString() == result.SectionTag);
			if (navigationViewItem != null && (NavigationViewItem)SettingsNavigationView.SelectedItem != navigationViewItem)
			{
				SettingsNavigationView.SelectedItem = navigationViewItem;
			}
			result.Element.StartBringIntoView(new BringIntoViewOptions
			{
				AnimationDesired = true,
				VerticalAlignmentRatio = 0.2
			});
			HighlightRow(result.Element);
		}
	}

	private void HighlightRow(FrameworkElement row)
	{
		ClearHighlight();
		if (row is Panel panel)
		{
			_highlightedRow = row;
			_highlightedRowOriginalBackground = panel.Background;
			Color color = ((base.ActualTheme == ElementTheme.Light) ? Color.FromArgb(36, 0, 0, 0) : Color.FromArgb(48, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			panel.Background = new SolidColorBrush(color);
			_highlightTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromSeconds(2.0)
			};
			_highlightTimer.Tick += delegate(object? s, object e)
			{
				((DispatcherTimer)s).Stop();
				ClearHighlight();
			};
			_highlightTimer.Start();
		}
	}

	private void ClearHighlight()
	{
		_highlightTimer?.Stop();
		_highlightTimer = null;
		if (_highlightedRow is Panel panel)
		{
			panel.Background = _highlightedRowOriginalBackground;
		}
		_highlightedRow = null;
		_highlightedRowOriginalBackground = null;
	}

	private void UpdateTemporaryDeveloperAuthUi()
	{
		if (TemporaryDeveloperAuthToggle == null)
		{
			return;
		}
		DeveloperAuthorizationService service = App.GetService<DeveloperAuthorizationService>();
		if (service == null)
		{
			return;
		}
		_isSyncingTemporaryDevAuth = true;
		try
		{
			TemporaryDeveloperAuthToggle.IsOn = service.IsTemporaryAuthorized;
		}
		finally
		{
			_isSyncingTemporaryDevAuth = false;
		}
	}

	private async void OnTemporaryDeveloperAuthToggled(object sender, RoutedEventArgs e)
	{
		if (!_isSyncingTemporaryDevAuth && sender is ToggleSwitch toggleSwitch)
		{
			DeveloperAuthorizationService service = App.GetService<DeveloperAuthorizationService>();
			if (service != null)
			{
				service.IsTemporaryAuthorized = toggleSwitch.IsOn;
			}
			await UpdateDeviceInfoRowVisibilityAsync();
			await UpdatePredownloadDevVisibilityAsync();
		}
	}

	private async void OnVerifySslCertificatesClick(object sender, RoutedEventArgs e)
	{
		if (_isVerifyingSsl || base.XamlRoot == null)
		{
			return;
		}
		_isVerifyingSsl = true;
		try
		{
			TextBlock progressText = new TextBlock
			{
				Text = "SslCheck_CheckingInitial".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			};
			ProgressBar progressBar = new ProgressBar
			{
				IsIndeterminate = true
			};
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 12.0,
				MinWidth = 340.0
			};
			stackPanel.Children.Add(progressText);
			stackPanel.Children.Add(progressBar);
			CancellationTokenSource cts = new CancellationTokenSource();
			try
			{
				bool completed = false;
				ContentDialog progressDialog = new ContentDialog
				{
					Title = "Settings_SslCheck_Title".GetLocalized(),
					Content = stackPanel,
					CloseButtonText = "CancelBtn".GetLocalized(),
					DefaultButton = ContentDialogButton.Close,
					XamlRoot = base.XamlRoot,
					RequestedTheme = base.ActualTheme
				};
				progressDialog.Closing += delegate
				{
					if (!completed)
					{
						cts.Cancel();
					}
				};
				Task<ContentDialogResult> dialogTask = null;
				try
				{
					dialogTask = progressDialog.ShowAsync().AsTask();
				}
				catch
				{
				}
				IReadOnlyList<SslCertificateInfo> results;
				try
				{
					results = await Task.Run(() => SslCertificateVerifier.VerifyAllAsync(delegate(int done, int total, string host)
					{
						base.DispatcherQueue?.TryEnqueue(delegate
						{
							progressBar.IsIndeterminate = false;
							progressBar.Maximum = total;
							progressBar.Value = done;
							progressText.Text = string.Format("SslCheck_CheckingProgress".GetLocalized(), done, total, host);
						});
					}, cts.Token));
				}
				catch (OperationCanceledException)
				{
					completed = true;
					TryHideDialog(progressDialog);
					if (dialogTask != null)
					{
						try
						{
							await dialogTask;
							return;
						}
						catch
						{
							return;
						}
					}
					return;
				}
				catch (Exception ex2)
				{
					completed = true;
					TryHideDialog(progressDialog);
					if (dialogTask != null)
					{
						try
						{
							await dialogTask;
						}
						catch
						{
						}
					}
					await ShowSafeDialogAsync(new ContentDialog
					{
						Title = "ErrorTitle".GetLocalized(),
						Content = string.Format("SslCheck_Failed".GetLocalized(), ex2.Message),
						CloseButtonText = "CloseBtn".GetLocalized(),
						DefaultButton = ContentDialogButton.Close,
						XamlRoot = base.XamlRoot,
						RequestedTheme = base.ActualTheme
					});
					return;
				}
				completed = true;
				TryHideDialog(progressDialog);
				if (dialogTask != null)
				{
					try
					{
						await dialogTask;
					}
					catch
					{
					}
				}
				if (cts.IsCancellationRequested)
				{
					return;
				}
				await ShowSslCheckDialogAsync(results);
			}
			finally
			{
				if (cts != null)
				{
					((IDisposable)cts).Dispose();
				}
			}
		}
		finally
		{
			_isVerifyingSsl = false;
		}
	}

	private async Task ShowSslCheckDialogAsync(IReadOnlyList<SslCertificateInfo> results)
	{
		if (base.XamlRoot == null)
		{
			return;
		}
		object content;
		if (results.Count == 0)
		{
			content = new TextBlock
			{
				Text = "SslCheck_NoEndpoints".GetLocalized(),
				TextWrapping = TextWrapping.Wrap
			};
		}
		else
		{
			int num = results.Sum((SslCertificateInfo r) => r.StackedCount);
			int num2 = results.Count((SslCertificateInfo r) => r.IsValid);
			int num3 = results.Count - num2;
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 8.0
			};
			stackPanel.Children.Add(new TextBlock
			{
				Text = string.Format("SslCheck_SummaryFormat".GetLocalized(), num, results.Count, num2, num3),
				FontSize = 12.0,
				Opacity = 0.7,
				TextWrapping = TextWrapping.Wrap
			});
			StackPanel stackPanel2 = new StackPanel
			{
				Spacing = 8.0
			};
			foreach (SslCertificateInfo result in results)
			{
				stackPanel2.Children.Add(BuildSslEntry(result));
			}
			stackPanel.Children.Add(stackPanel2);
			content = new ScrollViewer
			{
				Content = stackPanel,
				MaxHeight = 420.0,
				MinWidth = 420.0,
				VerticalScrollBarVisibility = ScrollBarVisibility.Auto
			};
		}
		ContentDialog contentDialog = new ContentDialog
		{
			Title = "SslCheck_DialogTitle".GetLocalized(),
			Content = content,
			CloseButtonText = "CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot,
			RequestedTheme = base.ActualTheme
		};
		contentDialog.Resources["ContentDialogMaxWidth"] = 640.0;
		await ShowSafeDialogAsync(contentDialog);
	}

	private static FrameworkElement BuildSslEntry(SslCertificateInfo info)
	{
		string text = ((info.StackedCount > 1) ? string.Format("SslCheck_StackedHostFormat".GetLocalized(), info.DisplayHost, info.StackedCount) : info.DisplayHost);
		string text2 = (info.HasCertificate ? (string.IsNullOrWhiteSpace(info.CertificateSummary) ? info.StatusSummary : (info.StatusSummary + "  ·  " + info.CertificateSummary)) : (string.IsNullOrWhiteSpace(info.ErrorMessage) ? info.StatusSummary : (info.StatusSummary + "  ·  " + info.ErrorMessage)));
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 2.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = text,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = text2,
			FontSize = 12.0,
			Opacity = 0.7,
			TextTrimming = TextTrimming.CharacterEllipsis
		});
		if (info.Details.Count == 0)
		{
			return new Border
			{
				CornerRadius = new CornerRadius(6.0),
				Padding = new Thickness(12.0),
				BorderThickness = new Thickness(0.0),
				Child = stackPanel
			};
		}
		StackPanel stackPanel2 = new StackPanel
		{
			Spacing = 4.0,
			Padding = new Thickness(0.0, 4.0, 0.0, 4.0)
		};
		foreach (SslCertificateDetail detail in info.Details)
		{
			stackPanel2.Children.Add(BuildSslDetailRow(detail));
		}
		return new Expander
		{
			HorizontalAlignment = HorizontalAlignment.Stretch,
			HorizontalContentAlignment = HorizontalAlignment.Stretch,
			Header = stackPanel,
			Content = stackPanel2
		};
	}

	private static FrameworkElement BuildSslDetailRow(SslCertificateDetail detail)
	{
		Grid obj = new Grid
		{
			ColumnSpacing = 12.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(108.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock textBlock = new TextBlock
		{
			Text = detail.Label,
			FontSize = 12.0,
			Opacity = 0.6,
			TextWrapping = TextWrapping.Wrap
		};
		Grid.SetColumn(textBlock, 0);
		TextBlock textBlock2 = new TextBlock
		{
			Text = detail.Value,
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true
		};
		Grid.SetColumn(textBlock2, 1);
		obj.Children.Add(textBlock);
		obj.Children.Add(textBlock2);
		return obj;
	}

	private static void TryHideDialog(ContentDialog dialog)
	{
		try
		{
			dialog.Hide();
		}
		catch
		{
		}
	}

	private async void OnOpenUpdateAnnouncementClick(object sender, RoutedEventArgs e)
	{
		await ShowSafeDialogAsync(new ContentDialog
		{
			Title = "芙芙启动器 · 本地独立版",
			Content = "基于 " + AppVersionHelper.FullVersion + "\n\n离线包已包含祈愿记录组件和校验清单。完整性校验在启动时和调用组件前各执行一次。\n\n本地版不请求芙芙更新、插件分发、开发者认证或云同步服务。游戏更新和米游社签到仍需联网。",
			CloseButtonText = "关闭",
			XamlRoot = base.XamlRoot
		});
	}

	private void OnOpenOfficialBackgroundWindowClick(object sender, RoutedEventArgs e)
	{
		OfficialBackgroundWindow.ShowOrActivate();
	}

	private void OnEasterEggClick(object sender, RoutedEventArgs e)
	{
		if (_easterEggWindow != null)
		{
			_easterEggWindow.Activate();
			return;
		}
		Window window = new Window();
		EasterEggPage page = new EasterEggPage();
		window.Content = page;
		window.ExtendsContentIntoTitleBar = true;
		window.SetTitleBar(page.AppTitleBarElement);
		window.Title = "Philia093";
		Microsoft.UI.WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			SizeInt32 size = new SizeInt32(1300, 850);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
		}
		window.Closed += delegate
		{
			page.Cleanup();
			_easterEggWindow = null;
		};
		_easterEggWindow = window;
		window.Activate();
	}

	private void OnOpenAchievementUpdaterClick(object sender, RoutedEventArgs e)
	{
		AchievementUpdaterWindow obj = new AchievementUpdaterWindow
		{
			ExtendsContentIntoTitleBar = true
		};
		Microsoft.UI.WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(obj));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			SizeInt32 size = new SizeInt32(1100, 750);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
		}
		obj.Activate();
	}

	private void OnOpenDatabaseEditorClick(object sender, RoutedEventArgs e)
	{
		DatabaseEditorWindow obj = new DatabaseEditorWindow
		{
			ExtendsContentIntoTitleBar = true
		};
		Microsoft.UI.WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(obj));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			SizeInt32 size = new SizeInt32(800, 550);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
		}
		obj.Activate();
	}

	private void OnOpenSponsorWindowClick(object sender, RoutedEventArgs e)
	{
		SponsorWindow sponsorWindow = new SponsorWindow();
		Microsoft.UI.WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(sponsorWindow));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			string text = System.IO.Path.Combine(AppContext.BaseDirectory, "Assets/WindowIcon.ico");
			if (File.Exists(text))
			{
				fromWindowId.SetIcon(text);
			}
			SizeInt32 size = new SizeInt32(640, 520);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
			OverlappedPresenter overlappedPresenter = fromWindowId.Presenter as OverlappedPresenter;
			if (overlappedPresenter != null)
			{
				overlappedPresenter.IsMaximizable = false;
				overlappedPresenter.IsResizable = false;
			}
		}
		sponsorWindow.Activate();
	}

	private void OnOpenAboutWindowClick(object sender, RoutedEventArgs e)
	{
		Window window = new Window();
		AboutPage aboutPage = (AboutPage)(window.Content = new AboutPage());
		window.ExtendsContentIntoTitleBar = true;
		window.SetTitleBar(aboutPage.AppTitleBar);
		window.Title = "About_WindowTitle".GetLocalized();
		try
		{
			window.SystemBackdrop = new MicaBackdrop();
		}
		catch
		{
		}
		Microsoft.UI.WindowId windowIdFromWindow = Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(window));
		AppWindow fromWindowId = AppWindow.GetFromWindowId(windowIdFromWindow);
		if (fromWindowId != null)
		{
			fromWindowId.SetIcon("Assets/WindowIcon.ico");
			SizeInt32 size = new SizeInt32(1350, 850);
			fromWindowId.Resize(size);
			DisplayArea fromWindowId2 = DisplayArea.GetFromWindowId(windowIdFromWindow, DisplayAreaFallback.Primary);
			if (fromWindowId2 != null)
			{
				int x = (fromWindowId2.WorkArea.Width - size.Width) / 2;
				int y = (fromWindowId2.WorkArea.Height - size.Height) / 2;
				fromWindowId.Move(new PointInt32(x, y));
			}
			OverlappedPresenter overlappedPresenter = fromWindowId.Presenter as OverlappedPresenter;
			if (overlappedPresenter != null)
			{
				overlappedPresenter.IsMaximizable = false;
				overlappedPresenter.IsResizable = false;
			}
		}
		window.Activate();
	}

	private async void OnOpenServiceStatusWindowClick(object sender, RoutedEventArgs e)
	{
		string[] array = new string[10] { "CN-UserAgreement.txt", "EN-UserAgreement.txt", "Update.json", "config.ini", "constraint.json", "Help/docs.json", "Help/desktop.md", "Help/signin.md", "Help/profile.md", "Help/display.md" };
		string[] array2 = array.Where((string x) => !File.Exists(LocalFiles.Resolve(x))).ToArray();
		string summary = ((array2.Length == 0) ? $"本地资源已就绪（{array.Length} 项）" : ("缺少本地资源 " + string.Join("、", array2)));
		bool result;
		string text = ((bool.TryParse((await App.GetService<ILocalSettingsService>().ReadSettingAsync("IsAutoCheckinEnabled"))?.ToString(), out result) && result) ? "已开启" : "已关闭");
		if (base.IsLoaded)
		{
			ContentDialog contentDialog = new ContentDialog();
			contentDialog.XamlRoot = base.XamlRoot;
			contentDialog.Title = "本地运行状态";
			contentDialog.Content = new TextBlock
			{
				TextWrapping = TextWrapping.Wrap,
				IsTextSelectionEnabled = true,
				Text = summary + "\n启动时自动签到\u3000" + text + "（需要联网及有效登录）\n已移除芙芙公告弹窗。米游社签到和游戏官方公告仍可联网。\n芙芙云同步、插件分发和遥测已停用。目标帧率是设置值，实际帧率以游戏测量为准。\n\n数据目录\n" + AppPaths.DataDir
			};
			contentDialog.CloseButtonText = "关闭";
			await contentDialog.ShowAsync();
		}
	}

	private async void OnOpenServiceOverviewClick(object sender, RoutedEventArgs e)
	{
		try
		{
			Directory.CreateDirectory(RandomBackgroundService.Gallery);
			Directory.CreateDirectory(System.IO.Path.Combine(RandomBackgroundService.Gallery, "Home"));
			Directory.CreateDirectory(System.IO.Path.Combine(RandomBackgroundService.Gallery, "Cg"));
			await Launcher.LaunchFolderPathAsync(RandomBackgroundService.Gallery);
		}
		catch (Exception)
		{
		}
	}

	private void OnOpenMcpWindowClick(object sender, RoutedEventArgs e)
	{
		McpWindow.ShowOrActivate();
	}

	public SettingsPage()
	{
		ViewModel = App.GetService<SettingsViewModel>();
		base.DataContext = ViewModel;
		InitializeComponent();
		ViewModel.SectionLoadCompleted += OnSettingsSectionLoadCompletedAsync;
		RegisterQuickFpsSettingsListener();
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (ViewModel != null)
		{
			await ViewModel.ReloadSettingsAsync();
		}
	}

	private void Page_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		UpdateTemporaryDeveloperAuthUi();
		UpdatePluginConfigGuardUi();
		RefreshQuickFpsSettingsUi();
		_isNavigatingFromMenu = true;
		if (SettingsNavigationView.SelectedItem == null)
		{
			SettingsNavigationView.SelectedItem = SettingsNavigationView.MenuItems.OfType<NavigationViewItem>().FirstOrDefault();
		}
		_isNavigatingFromMenu = false;
	}

	private async Task OnSettingsSectionLoadCompletedAsync(string sectionId)
	{
		_ = 2;
		try
		{
			switch (sectionId)
			{
			case "AdvancedOptionsItem":
				await UpdateDeviceInfoRowVisibilityAsync();
				break;
			case "QuickFpsItem":
				RefreshQuickFpsSettingsUi();
				break;
			case "UpdateItem":
				await UpdatePredownloadDevVisibilityAsync();
				break;
			case "SecurityAuthItem":
				await RefreshModTrustUiAsync();
				UpdateTemporaryDeveloperAuthUi();
				UpdatePluginConfigGuardUi();
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task<ContentDialogResult> ShowSafeDialogAsync(ContentDialog dialog)
	{
		try
		{
			return await dialog.ShowAsync();
		}
		catch (COMException)
		{
			await Task.Delay(300);
			try
			{
				return await dialog.ShowAsync();
			}
			catch
			{
				return ContentDialogResult.None;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/SettingsPage.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			SettingsPageRoot = target.As<Page>();
			SettingsPageRoot.Loaded += Page_Loaded;
			break;
		case 2:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 4:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 5:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 6:
			SettingsNavigationView = target.As<NavigationView>();
			SettingsNavigationView.SelectionChanged += SettingsNavigationView_SelectionChanged;
			break;
		case 7:
			SettingsScrollViewer = target.As<ScrollViewer>();
			SettingsScrollViewer.ViewChanged += SettingsScrollViewer_ViewChanged;
			break;
		case 8:
			AppearanceItem = target.As<StackPanel>();
			break;
		case 9:
			HomeCardsItem = target.As<StackPanel>();
			break;
		case 10:
			GameAnnouncementItem = target.As<StackPanel>();
			break;
		case 11:
			WidgetsItem = target.As<StackPanel>();
			break;
		case 12:
			NotesItem = target.As<StackPanel>();
			break;
		case 13:
			HomeTextItem = target.As<StackPanel>();
			break;
		case 14:
			ImageSourceItem = target.As<StackPanel>();
			break;
		case 15:
			BackgroundItem = target.As<StackPanel>();
			break;
		case 16:
			WindowEffectsItem = target.As<StackPanel>();
			break;
		case 17:
			LaunchConfigItem = target.As<StackPanel>();
			break;
		case 18:
			ScreenshotSettingsItem = target.As<StackPanel>();
			break;
		case 19:
			QuickFpsItem = target.As<StackPanel>();
			break;
		case 20:
			CheckinSettingsItem = target.As<StackPanel>();
			break;
		case 21:
			LanguageItem = target.As<StackPanel>();
			break;
		case 22:
			WindowBehaviorItem = target.As<StackPanel>();
			break;
		case 23:
			StartupItem = target.As<StackPanel>();
			break;
		case 24:
			StartupSoundItem = target.As<StackPanel>();
			break;
		case 25:
			AdvancedOptionsItem = target.As<StackPanel>();
			break;
		case 26:
			StoragePathItem = target.As<StackPanel>();
			break;
		case 27:
			UpdateItem = target.As<StackPanel>();
			break;
		case 28:
			AboutItem = target.As<StackPanel>();
			break;
		case 29:
			SecurityAuthItem = target.As<StackPanel>();
			break;
		case 30:
			ServiceStatusItem = target.As<StackPanel>();
			break;
		case 31:
			McpItem = target.As<StackPanel>();
			break;
		case 32:
			target.As<Button>().Click += OnOpenMcpWindowClick;
			break;
		case 33:
			target.As<Button>().Click += OnOpenServiceOverviewClick;
			break;
		case 34:
			target.As<Button>().Click += OnOpenServiceStatusWindowClick;
			break;
		case 35:
			ModTrustInstallRow = target.As<Grid>();
			break;
		case 36:
			target.As<Button>().Click += OnVerifySslCertificatesClick;
			break;
		case 37:
			ModTrustSyncButton = target.As<Button>();
			break;
		case 38:
			ModTrustModeComboBox = target.As<ComboBox>();
			ModTrustModeComboBox.SelectionChanged += OnModTrustModeSelectionChanged;
			break;
		case 39:
			LaunchSignatureVerificationToggle = target.As<ToggleSwitch>();
			LaunchSignatureVerificationToggle.Toggled += OnLaunchSignatureVerificationToggled;
			break;
		case 40:
			ModTrustInstallUserButton = target.As<Button>();
			ModTrustInstallUserButton.Click += OnModTrustInstallUserClick;
			break;
		case 41:
			ModTrustUninstallUserButton = target.As<Button>();
			ModTrustUninstallUserButton.Click += OnModTrustUninstallUserClick;
			break;
		case 42:
			ModTrustInstallMachineButton = target.As<Button>();
			ModTrustInstallMachineButton.Click += OnModTrustInstallMachineClick;
			break;
		case 43:
			ModTrustUninstallMachineButton = target.As<Button>();
			ModTrustUninstallMachineButton.Click += OnModTrustUninstallMachineClick;
			break;
		case 44:
			target.As<Button>().Click += OnModTrustRefreshClick;
			break;
		case 45:
			ModTrustStatusText = target.As<TextBlock>();
			break;
		case 46:
			ModTrustRootInfoText = target.As<TextBlock>();
			break;
		case 47:
			target.As<Button>().Click += OnVerifyPluginSignaturesClick;
			break;
		case 48:
			PluginConfigGuardToggle = target.As<ToggleSwitch>();
			PluginConfigGuardToggle.Toggled += OnPluginConfigGuardToggled;
			break;
		case 49:
			PluginConfigGuardCaption = target.As<TextBlock>();
			break;
		case 50:
			TemporaryDeveloperAuthToggle = target.As<ToggleSwitch>();
			TemporaryDeveloperAuthToggle.Toggled += OnTemporaryDeveloperAuthToggled;
			break;
		case 51:
			EasterEggButton = target.As<Button>();
			EasterEggButton.Click += OnEasterEggClick;
			break;
		case 52:
			target.As<Button>().Click += OnOpenAboutWindowClick;
			break;
		case 54:
			PredownloadDevPanel = target.As<StackPanel>();
			break;
		case 55:
			ApplyPredownloadRow = target.As<Grid>();
			break;
		case 56:
			BtnApplyPredownload = target.As<Button>();
			BtnApplyPredownload.Click += OnApplyPredownloadClick;
			break;
		case 57:
			BtnPredownloadGame = target.As<Button>();
			BtnPredownloadGame.Click += OnStartPredownloadClick;
			break;
		case 58:
			PredownloadTargetCombo = target.As<ComboBox>();
			PredownloadTargetCombo.SelectionChanged += OnPredownloadTargetSelectionChanged;
			break;
		case 59:
			CheckUpdateButton = target.As<Button>();
			CheckUpdateButton.Click += OnOpenUpdateAnnouncementClick;
			break;
		case 65:
			DeviceInfoRowDivider = target.As<Rectangle>();
			break;
		case 66:
			DeviceInfoRow = target.As<Grid>();
			break;
		case 69:
			target.As<Button>().Click += OnOpenAchievementUpdaterClick;
			break;
		case 70:
			target.As<Button>().Click += OnOpenDatabaseEditorClick;
			break;
		case 71:
			target.As<Button>().Click += OnOpenDeviceInfoWindowClick;
			break;
		case 77:
			target.As<ToggleSwitch>().Toggled += OnCpuUsageWarningToggled;
			break;
		case 90:
			NotificationPositionSettingRow = target.As<Grid>();
			break;
		case 120:
			target.As<Button>().Click += OnCheckinAccountMoveUpClick;
			break;
		case 121:
			target.As<Button>().Click += OnCheckinAccountMoveDownClick;
			break;
		case 122:
			target.As<Button>().Click += OnCloudCredentialClick;
			break;
		case 123:
			target.As<Button>().Click += OnRemoveCloudCredentialClick;
			break;
		case 124:
			target.As<HyperlinkButton>().Click += OnIndependentDeploymentClick;
			break;
		case 127:
			target.As<Button>().Click += OnCloudGameCheckinInfoClick;
			break;
		case 133:
			QuickFpsAdminInfoBar = target.As<InfoBar>();
			break;
		case 134:
			QuickFpsSlot5Label = target.As<TextBlock>();
			break;
		case 135:
			QuickFpsSlot5FpsBox = target.As<NumberBox>();
			QuickFpsSlot5FpsBox.ValueChanged += OnQuickFpsSlotFpsChanged;
			break;
		case 136:
			QuickFpsSlot5KeyBox = target.As<ComboBox>();
			QuickFpsSlot5KeyBox.SelectionChanged += OnQuickFpsSlotKeyChanged;
			break;
		case 137:
			QuickFpsSlot4Label = target.As<TextBlock>();
			break;
		case 138:
			QuickFpsSlot4FpsBox = target.As<NumberBox>();
			QuickFpsSlot4FpsBox.ValueChanged += OnQuickFpsSlotFpsChanged;
			break;
		case 139:
			QuickFpsSlot4KeyBox = target.As<ComboBox>();
			QuickFpsSlot4KeyBox.SelectionChanged += OnQuickFpsSlotKeyChanged;
			break;
		case 140:
			QuickFpsSlot3Label = target.As<TextBlock>();
			break;
		case 141:
			QuickFpsSlot3FpsBox = target.As<NumberBox>();
			QuickFpsSlot3FpsBox.ValueChanged += OnQuickFpsSlotFpsChanged;
			break;
		case 142:
			QuickFpsSlot3KeyBox = target.As<ComboBox>();
			QuickFpsSlot3KeyBox.SelectionChanged += OnQuickFpsSlotKeyChanged;
			break;
		case 143:
			QuickFpsSlot2Label = target.As<TextBlock>();
			break;
		case 144:
			QuickFpsSlot2FpsBox = target.As<NumberBox>();
			QuickFpsSlot2FpsBox.ValueChanged += OnQuickFpsSlotFpsChanged;
			break;
		case 145:
			QuickFpsSlot2KeyBox = target.As<ComboBox>();
			QuickFpsSlot2KeyBox.SelectionChanged += OnQuickFpsSlotKeyChanged;
			break;
		case 146:
			QuickFpsSlot1Label = target.As<TextBlock>();
			break;
		case 147:
			QuickFpsSlot1FpsBox = target.As<NumberBox>();
			QuickFpsSlot1FpsBox.ValueChanged += OnQuickFpsSlotFpsChanged;
			break;
		case 148:
			QuickFpsSlot1KeyBox = target.As<ComboBox>();
			QuickFpsSlot1KeyBox.SelectionChanged += OnQuickFpsSlotKeyChanged;
			break;
		case 149:
			QuickFpsStepBox = target.As<NumberBox>();
			QuickFpsStepBox.ValueChanged += OnQuickFpsStepChanged;
			break;
		case 150:
			QuickFpsIncreaseKeyBox = target.As<ComboBox>();
			QuickFpsIncreaseKeyBox.SelectionChanged += OnQuickFpsIncreaseKeyChanged;
			break;
		case 151:
			QuickFpsDecreaseKeyBox = target.As<ComboBox>();
			QuickFpsDecreaseKeyBox.SelectionChanged += OnQuickFpsDecreaseKeyChanged;
			break;
		case 152:
			QuickFpsAdjustToggle = target.As<ToggleSwitch>();
			QuickFpsAdjustToggle.Toggled += OnQuickFpsAdjustToggled;
			break;
		case 153:
			QuickFpsSwitchToggle = target.As<ToggleSwitch>();
			QuickFpsSwitchToggle.Toggled += OnQuickFpsSwitchToggled;
			break;
		case 154:
			QuickFpsGameOnlyToggle = target.As<ToggleSwitch>();
			QuickFpsGameOnlyToggle.Toggled += OnQuickFpsGameOnlyToggled;
			break;
		case 155:
			target.As<Button>().Click += OnQuickFpsRestartAsAdminClick;
			break;
		case 156:
			QuickFpsEnabledToggle = target.As<ToggleSwitch>();
			QuickFpsEnabledToggle.Toggled += OnQuickFpsEnabledToggled;
			break;
		case 161:
			HotkeyRecordingHint = target.As<TextBlock>();
			break;
		case 162:
			ScreenshotHotkeyButton = target.As<Button>();
			ScreenshotHotkeyButton.Click += OnScreenshotHotkeyButtonClick;
			break;
		case 170:
			InjectionModuleComboBox = target.As<ComboBox>();
			break;
		case 175:
			target.As<Button>().Click += OnIdentifyMonitorsClick;
			break;
		case 176:
			target.As<Button>().Click += OnOpenHDRSettingsClick;
			break;
		case 188:
			BgImageOpacitySlider = target.As<Slider>();
			break;
		case 189:
			BackgroundAntialiasStrengthSlider = target.As<Slider>();
			break;
		case 192:
			FrameOpacitySlider = target.As<Slider>();
			break;
		case 193:
			OverlayOpacitySlider = target.As<Slider>();
			break;
		case 194:
			PageOverlayOpacitySlider = target.As<Slider>();
			break;
		case 197:
			ImageSourcePreviewPanel = target.As<ImageSourcePanel>();
			break;
		case 232:
			SettingsSearchBox = target.As<AutoSuggestBox>();
			SettingsSearchBox.TextChanged += SettingsSearchBox_TextChanged;
			SettingsSearchBox.SuggestionChosen += SettingsSearchBox_SuggestionChosen;
			SettingsSearchBox.QuerySubmitted += SettingsSearchBox_QuerySubmitted;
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
			SettingsPage_obj1_Bindings settingsPage_obj1_Bindings = new SettingsPage_obj1_Bindings();
			result = settingsPage_obj1_Bindings;
			settingsPage_obj1_Bindings.SetDataRoot(this);
			settingsPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = settingsPage_obj1_Bindings;
			obj.Loading += settingsPage_obj1_Bindings.Loading;
			break;
		}
		case 96:
		{
			Grid grid = (Grid)target;
			SettingsPage_obj96_Bindings settingsPage_obj96_Bindings = new SettingsPage_obj96_Bindings();
			result = settingsPage_obj96_Bindings;
			settingsPage_obj96_Bindings.SetDataRoot(grid.DataContext);
			settingsPage_obj96_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += settingsPage_obj96_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, settingsPage_obj96_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, settingsPage_obj96_Bindings);
			break;
		}
		case 131:
		{
			CheckBox checkBox = (CheckBox)target;
			SettingsPage_obj131_Bindings settingsPage_obj131_Bindings = new SettingsPage_obj131_Bindings();
			result = settingsPage_obj131_Bindings;
			settingsPage_obj131_Bindings.SetDataRoot(checkBox.DataContext);
			checkBox.DataContextChanged += settingsPage_obj131_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(checkBox, settingsPage_obj131_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(checkBox, settingsPage_obj131_Bindings);
			break;
		}
		}
		return result;
	}
}
