using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class LaunchConfigurationPanel : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface ILaunchConfigurationPanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface ILaunchConfigurationPanel_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(Selector obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.SelectedItem = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class LaunchConfigurationPanel_obj1_Bindings : IComponentConnector, ILaunchConfigurationPanel_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class LaunchConfigurationPanel_obj1_BindingsTracking
		{
			private WeakReference<LaunchConfigurationPanel_obj1_Bindings> weakRefToBindingObj;

			private LaunchConfigurationViewModel cache_ViewModel;

			private ObservableCollection<LaunchConfigurationViewModel.MonitorItem> cache_ViewModel_AvailableMonitors;

			public LaunchConfigurationPanel_obj1_BindingsTracking(LaunchConfigurationPanel_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<LaunchConfigurationPanel_obj1_Bindings>(obj);
			}

			public LaunchConfigurationPanel_obj1_Bindings TryGetBindingObject()
			{
				LaunchConfigurationPanel_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_AvailableMonitors(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				LaunchConfigurationPanel_obj1_Bindings launchConfigurationPanel_obj1_Bindings = TryGetBindingObject();
				if (launchConfigurationPanel_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				LaunchConfigurationViewModel launchConfigurationViewModel = sender as LaunchConfigurationViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (launchConfigurationViewModel != null)
					{
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsReady(launchConfigurationViewModel.IsReady, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedPostLaunchBehaviorItem(launchConfigurationViewModel.SelectedPostLaunchBehaviorItem, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsRedeemCodeNotificationEnabled(launchConfigurationViewModel.IsRedeemCodeNotificationEnabled, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsUsingHoyolabAccount(launchConfigurationViewModel.IsUsingHoyolabAccount, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsPluginConflictMainDllOnly(launchConfigurationViewModel.IsPluginConflictMainDllOnly, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsPluginConflictCheckEnabled(launchConfigurationViewModel.IsPluginConflictCheckEnabled, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedInjectionModule(launchConfigurationViewModel.SelectedInjectionModule, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_CustomGameExeName(launchConfigurationViewModel.CustomGameExeName, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_CustomLaunchParameters(launchConfigurationViewModel.CustomLaunchParameters, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_AvailableMonitors(launchConfigurationViewModel.AvailableMonitors, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedMonitor(launchConfigurationViewModel.SelectedMonitor, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_LaunchArgsWidth(launchConfigurationViewModel.LaunchArgsWidth, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_LaunchArgsHeight(launchConfigurationViewModel.LaunchArgsHeight, 1073741824);
						launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsCustomLaunchParametersEnabled(launchConfigurationViewModel.IsCustomLaunchParametersEnabled, 1073741824);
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
								launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsRedeemCodeNotificationEnabled(launchConfigurationViewModel.IsRedeemCodeNotificationEnabled, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "IsCustomLaunchParametersEnabled" && launchConfigurationViewModel != null)
							{
								launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsCustomLaunchParametersEnabled(launchConfigurationViewModel.IsCustomLaunchParametersEnabled, 1073741824);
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
								launchConfigurationPanel_obj1_Bindings.Update_ViewModel_CustomGameExeName(launchConfigurationViewModel.CustomGameExeName, 1073741824);
							}
							break;
						case 'A':
							if (propertyName == "AvailableMonitors" && launchConfigurationViewModel != null)
							{
								launchConfigurationPanel_obj1_Bindings.Update_ViewModel_AvailableMonitors(launchConfigurationViewModel.AvailableMonitors, 1073741824);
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
								launchConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedMonitor(launchConfigurationViewModel.SelectedMonitor, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LaunchArgsWidth" && launchConfigurationViewModel != null)
							{
								launchConfigurationPanel_obj1_Bindings.Update_ViewModel_LaunchArgsWidth(launchConfigurationViewModel.LaunchArgsWidth, 1073741824);
							}
							break;
						}
						break;
					case 7:
						if (propertyName == "IsReady" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsReady(launchConfigurationViewModel.IsReady, 1073741824);
						}
						break;
					case 30:
						if (propertyName == "SelectedPostLaunchBehaviorItem" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedPostLaunchBehaviorItem(launchConfigurationViewModel.SelectedPostLaunchBehaviorItem, 1073741824);
						}
						break;
					case 21:
						if (propertyName == "IsUsingHoyolabAccount" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsUsingHoyolabAccount(launchConfigurationViewModel.IsUsingHoyolabAccount, 1073741824);
						}
						break;
					case 27:
						if (propertyName == "IsPluginConflictMainDllOnly" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsPluginConflictMainDllOnly(launchConfigurationViewModel.IsPluginConflictMainDllOnly, 1073741824);
						}
						break;
					case 28:
						if (propertyName == "IsPluginConflictCheckEnabled" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_IsPluginConflictCheckEnabled(launchConfigurationViewModel.IsPluginConflictCheckEnabled, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "SelectedInjectionModule" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedInjectionModule(launchConfigurationViewModel.SelectedInjectionModule, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "CustomLaunchParameters" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_CustomLaunchParameters(launchConfigurationViewModel.CustomLaunchParameters, 1073741824);
						}
						break;
					case 16:
						if (propertyName == "LaunchArgsHeight" && launchConfigurationViewModel != null)
						{
							launchConfigurationPanel_obj1_Bindings.Update_ViewModel_LaunchArgsHeight(launchConfigurationViewModel.LaunchArgsHeight, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(LaunchConfigurationViewModel obj)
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

			public void PropertyChanged_ViewModel_AvailableMonitors(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AvailableMonitors(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AvailableMonitors(ObservableCollection<LaunchConfigurationViewModel.MonitorItem> obj)
			{
				if (obj != cache_ViewModel_AvailableMonitors)
				{
					if (cache_ViewModel_AvailableMonitors != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AvailableMonitors).PropertyChanged -= PropertyChanged_ViewModel_AvailableMonitors;
						((INotifyCollectionChanged)cache_ViewModel_AvailableMonitors).CollectionChanged -= CollectionChanged_ViewModel_AvailableMonitors;
						cache_ViewModel_AvailableMonitors = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AvailableMonitors = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AvailableMonitors;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AvailableMonitors;
					}
				}
			}

			public void RegisterTwoWayListener_4(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_4_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_5(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_5_IsOn();
				});
			}

			public void RegisterTwoWayListener_6(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_6_IsOn();
				});
			}

			public void RegisterTwoWayListener_7(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_7_IsOn();
				});
			}

			public void RegisterTwoWayListener_8(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_8_IsOn();
				});
			}

			public void RegisterTwoWayListener_9(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_9_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_10(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_10_Text();
				};
			}

			public void RegisterTwoWayListener_12(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_12_Text();
				};
			}

			public void RegisterTwoWayListener_13(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_13_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_17(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_17_Text();
				};
			}

			public void RegisterTwoWayListener_18(TextBox sourceObject)
			{
				sourceObject.LostFocus += delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_18_Text();
				};
			}

			public void RegisterTwoWayListener_19(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_19_IsOn();
				});
			}
		}

		private LaunchConfigurationPanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ContentControl obj3;

		private ComboBox obj4;

		private ToggleSwitch obj5;

		private ToggleSwitch obj6;

		private ToggleSwitch obj7;

		private ToggleSwitch obj8;

		private ComboBox obj9;

		private TextBox obj10;

		private Button obj11;

		private TextBox obj12;

		private ComboBox obj13;

		private TextBox obj17;

		private TextBox obj18;

		private ToggleSwitch obj19;

		private LaunchConfigurationPanel_obj1_BindingsTracking bindingsTracking;

		public LaunchConfigurationPanel_obj1_Bindings()
		{
			bindingsTracking = new LaunchConfigurationPanel_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = target.As<ContentControl>();
				break;
			case 4:
				obj4 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_4(obj4);
				break;
			case 5:
				obj5 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_5(obj5);
				break;
			case 6:
				obj6 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_6(obj6);
				break;
			case 7:
				obj7 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_7(obj7);
				break;
			case 8:
				obj8 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_8(obj8);
				break;
			case 9:
				obj9 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_9(obj9);
				break;
			case 10:
				obj10 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_10(obj10);
				break;
			case 11:
				obj11 = target.As<Button>();
				break;
			case 12:
				obj12 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_12(obj12);
				break;
			case 13:
				obj13 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_13(obj13);
				break;
			case 17:
				obj17 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_17(obj17);
				break;
			case 18:
				obj18 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_18(obj18);
				break;
			case 19:
				obj19 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_19(obj19);
				break;
			case 14:
			case 15:
			case 16:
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
				dataRoot = newDataRoot.As<LaunchConfigurationPanel>();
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

		private void Update_(LaunchConfigurationPanel obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(LaunchConfigurationViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsReady(obj.IsReady, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_PostLaunchBehaviorItems(obj.PostLaunchBehaviorItems, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedPostLaunchBehaviorItem(obj.SelectedPostLaunchBehaviorItem, phase);
					Update_ViewModel_IsRedeemCodeNotificationEnabled(obj.IsRedeemCodeNotificationEnabled, phase);
					Update_ViewModel_IsUsingHoyolabAccount(obj.IsUsingHoyolabAccount, phase);
					Update_ViewModel_IsPluginConflictMainDllOnly(obj.IsPluginConflictMainDllOnly, phase);
					Update_ViewModel_IsPluginConflictCheckEnabled(obj.IsPluginConflictCheckEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_InjectionModules(obj.InjectionModules, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedInjectionModule(obj.SelectedInjectionModule, phase);
					Update_ViewModel_CustomGameExeName(obj.CustomGameExeName, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_ResetGameExeNameCommand(obj.ResetGameExeNameCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CustomLaunchParameters(obj.CustomLaunchParameters, phase);
					Update_ViewModel_AvailableMonitors(obj.AvailableMonitors, phase);
					Update_ViewModel_SelectedMonitor(obj.SelectedMonitor, phase);
					Update_ViewModel_LaunchArgsWidth(obj.LaunchArgsWidth, phase);
					Update_ViewModel_LaunchArgsHeight(obj.LaunchArgsHeight, phase);
					Update_ViewModel_IsCustomLaunchParametersEnabled(obj.IsCustomLaunchParametersEnabled, phase);
				}
			}
		}

		private void Update_ViewModel_IsReady(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj3, obj);
			}
		}

		private void Update_ViewModel_PostLaunchBehaviorItems(List<LaunchConfigurationViewModel.PostLaunchBehaviorItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj4, obj, null);
			}
		}

		private void Update_ViewModel_SelectedPostLaunchBehaviorItem(LaunchConfigurationViewModel.PostLaunchBehaviorItem obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj4, obj, null);
			}
		}

		private void Update_ViewModel_IsRedeemCodeNotificationEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj5, obj);
			}
		}

		private void Update_ViewModel_IsUsingHoyolabAccount(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj6, obj);
			}
		}

		private void Update_ViewModel_IsPluginConflictMainDllOnly(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj7, obj);
			}
		}

		private void Update_ViewModel_IsPluginConflictCheckEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj7, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj8, obj);
			}
		}

		private void Update_ViewModel_InjectionModules(List<LaunchConfigurationViewModel.InjectionModuleItem> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj9, obj, null);
			}
		}

		private void Update_ViewModel_SelectedInjectionModule(LaunchConfigurationViewModel.InjectionModuleItem obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj9, obj, null);
			}
		}

		private void Update_ViewModel_CustomGameExeName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj10, obj, null);
			}
		}

		private void Update_ViewModel_ResetGameExeNameCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj11, obj, null);
			}
		}

		private void Update_ViewModel_CustomLaunchParameters(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj12, obj, null);
			}
		}

		private void Update_ViewModel_AvailableMonitors(ObservableCollection<LaunchConfigurationViewModel.MonitorItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AvailableMonitors(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj13, obj, null);
			}
		}

		private void Update_ViewModel_SelectedMonitor(LaunchConfigurationViewModel.MonitorItem obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj13, obj, null);
			}
		}

		private void Update_ViewModel_LaunchArgsWidth(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj17, obj, null);
			}
		}

		private void Update_ViewModel_LaunchArgsHeight(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj18, obj, null);
			}
		}

		private void Update_ViewModel_IsCustomLaunchParametersEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj19, obj);
			}
		}

		private void UpdateTwoWay_4_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedPostLaunchBehaviorItem = (LaunchConfigurationViewModel.PostLaunchBehaviorItem)obj4.SelectedItem;
			}
		}

		private void UpdateTwoWay_5_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsRedeemCodeNotificationEnabled = obj5.IsOn;
			}
		}

		private void UpdateTwoWay_6_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsUsingHoyolabAccount = obj6.IsOn;
			}
		}

		private void UpdateTwoWay_7_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsPluginConflictMainDllOnly = obj7.IsOn;
			}
		}

		private void UpdateTwoWay_8_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsPluginConflictCheckEnabled = obj8.IsOn;
			}
		}

		private void UpdateTwoWay_9_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedInjectionModule = (LaunchConfigurationViewModel.InjectionModuleItem)obj9.SelectedItem;
			}
		}

		private void UpdateTwoWay_10_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.CustomGameExeName = obj10.Text;
			}
		}

		private void UpdateTwoWay_12_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.CustomLaunchParameters = obj12.Text;
			}
		}

		private void UpdateTwoWay_13_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedMonitor = (LaunchConfigurationViewModel.MonitorItem)obj13.SelectedItem;
			}
		}

		private void UpdateTwoWay_17_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.LaunchArgsWidth = obj17.Text;
			}
		}

		private void UpdateTwoWay_18_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.LaunchArgsHeight = obj18.Text;
			}
		}

		private void UpdateTwoWay_19_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsCustomLaunchParametersEnabled = obj19.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private InfoBar LoadError;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ILaunchConfigurationPanel_Bindings Bindings;

	public LaunchConfigurationViewModel ViewModel { get; }

	public LaunchConfigurationPanel()
	{
		ViewModel = App.GetService<LaunchConfigurationViewModel>();
		base.DataContext = ViewModel;
		InitializeComponent();
	}

	public async Task LoadAsync()
	{
		LoadError.IsOpen = false;
		try
		{
			await ViewModel.LoadAsync();
		}
		catch (Exception ex)
		{
			LoadError.Message = ex.Message;
			LoadError.IsOpen = true;
		}
	}

	private async void OnRetryClick(object sender, RoutedEventArgs e)
	{
		await LoadAsync();
	}

	private void OnResolutionPresetChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: ComboBoxItem { Tag: string tag } } comboBox)
		{
			ViewModel.SetResolutionPresetCommand.Execute(tag);
			comboBox.SelectedIndex = -1;
		}
	}

	private void OnOpenHdrClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement target)
		{
			GenshinHDRSettingPanel.ShowAt(target, FlyoutPlacementMode.BottomEdgeAlignedLeft);
		}
	}

	private void OnIdentifyMonitorsClick(object sender, RoutedEventArgs e)
	{
		MonitorHelper.IdentifyAll();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/LaunchConfigurationPanel.xaml");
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
			LoadError = target.As<InfoBar>();
			break;
		case 14:
			target.As<Button>().Click += OnIdentifyMonitorsClick;
			break;
		case 15:
			target.As<Button>().Click += OnOpenHdrClick;
			break;
		case 16:
			target.As<ComboBox>().SelectionChanged += OnResolutionPresetChanged;
			break;
		case 20:
			target.As<Button>().Click += OnRetryClick;
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		IComponentConnector result = null;
		if (connectionId == 1)
		{
			UserControl obj = (UserControl)target;
			LaunchConfigurationPanel_obj1_Bindings launchConfigurationPanel_obj1_Bindings = new LaunchConfigurationPanel_obj1_Bindings();
			result = launchConfigurationPanel_obj1_Bindings;
			launchConfigurationPanel_obj1_Bindings.SetDataRoot(this);
			Bindings = launchConfigurationPanel_obj1_Bindings;
			obj.Loading += launchConfigurationPanel_obj1_Bindings.Loading;
		}
		return result;
	}
}
