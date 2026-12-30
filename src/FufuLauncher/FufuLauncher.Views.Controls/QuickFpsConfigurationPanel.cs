using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class QuickFpsConfigurationPanel : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IQuickFpsConfigurationPanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IQuickFpsConfigurationPanel_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(InfoBar obj, bool value)
		{
			obj.IsOpen = value;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(ContentControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Content = value;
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

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(DependencyObject obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			AutomationProperties.SetName(obj, value);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class QuickFpsConfigurationPanel_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IQuickFpsConfigurationPanel_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class QuickFpsConfigurationPanel_obj3_BindingsTracking
		{
			private WeakReference<QuickFpsConfigurationPanel_obj3_Bindings> weakRefToBindingObj;

			public QuickFpsConfigurationPanel_obj3_BindingsTracking(QuickFpsConfigurationPanel_obj3_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<QuickFpsConfigurationPanel_obj3_Bindings>(obj);
			}

			public QuickFpsConfigurationPanel_obj3_Bindings TryGetBindingObject()
			{
				QuickFpsConfigurationPanel_obj3_Bindings target = null;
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
				QuickFpsConfigurationPanel_obj3_Bindings quickFpsConfigurationPanel_obj3_Bindings = TryGetBindingObject();
				if (quickFpsConfigurationPanel_obj3_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				QuickFpsSlotItem quickFpsSlotItem = sender as QuickFpsSlotItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (quickFpsSlotItem != null)
					{
						quickFpsConfigurationPanel_obj3_Bindings.Update_Fps(quickFpsSlotItem.Fps, 1073741824);
						quickFpsConfigurationPanel_obj3_Bindings.Update_SelectedKey(quickFpsSlotItem.SelectedKey, 1073741824);
					}
				}
				else if (!(propertyName == "Fps"))
				{
					if (propertyName == "SelectedKey" && quickFpsSlotItem != null)
					{
						quickFpsConfigurationPanel_obj3_Bindings.Update_SelectedKey(quickFpsSlotItem.SelectedKey, 1073741824);
					}
				}
				else if (quickFpsSlotItem != null)
				{
					quickFpsConfigurationPanel_obj3_Bindings.Update_Fps(quickFpsSlotItem.Fps, 1073741824);
				}
			}

			public void UpdateChildListeners_(QuickFpsSlotItem obj)
			{
				QuickFpsConfigurationPanel_obj3_Bindings quickFpsConfigurationPanel_obj3_Bindings = TryGetBindingObject();
				if (quickFpsConfigurationPanel_obj3_Bindings != null)
				{
					if (quickFpsConfigurationPanel_obj3_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)quickFpsConfigurationPanel_obj3_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						quickFpsConfigurationPanel_obj3_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_5(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_5_Value();
				});
			}

			public void RegisterTwoWayListener_6(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_6_SelectedItem();
				});
			}
		}

		private QuickFpsSlotItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private TextBlock obj4;

		private NumberBox obj5;

		private ComboBox obj6;

		private QuickFpsConfigurationPanel_obj3_BindingsTracking bindingsTracking;

		public QuickFpsConfigurationPanel_obj3_Bindings()
		{
			bindingsTracking = new QuickFpsConfigurationPanel_obj3_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<StackPanel>());
				break;
			case 4:
				obj4 = target.As<TextBlock>();
				break;
			case 5:
				obj5 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_5(obj5);
				break;
			case 6:
				obj6 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_6(obj6);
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
					StackPanel stackPanel = obj3.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<QuickFpsSlotItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<QuickFpsSlotItem>();
				return true;
			}
			return false;
		}

		private void Update_(QuickFpsSlotItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_Label(obj.Label, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_Fps(obj.Fps, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_FpsAutomationName(obj.FpsAutomationName, phase);
					Update_KeyChoices(obj.KeyChoices, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_SelectedKey(obj.SelectedKey, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_KeyAutomationName(obj.KeyAutomationName, phase);
				}
			}
		}

		private void Update_Label(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj4, obj, null);
			}
		}

		private void Update_Fps(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj5, obj);
			}
		}

		private void Update_FpsAutomationName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj5, obj, null);
			}
		}

		private void Update_KeyChoices(ObservableCollection<VirtualKeyOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj6, obj, null);
			}
		}

		private void Update_SelectedKey(VirtualKeyOption obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj6, obj, null);
			}
		}

		private void Update_KeyAutomationName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Automation_AutomationProperties_Name(obj6, obj, null);
			}
		}

		private void UpdateTwoWay_5_Value()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.Fps = obj5.Value;
			}
		}

		private void UpdateTwoWay_6_SelectedItem()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.SelectedKey = (VirtualKeyOption)obj6.SelectedItem;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class QuickFpsConfigurationPanel_obj1_Bindings : IComponentConnector, IQuickFpsConfigurationPanel_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class QuickFpsConfigurationPanel_obj1_BindingsTracking
		{
			private WeakReference<QuickFpsConfigurationPanel_obj1_Bindings> weakRefToBindingObj;

			private QuickFpsConfigurationViewModel cache_ViewModel;

			public QuickFpsConfigurationPanel_obj1_BindingsTracking(QuickFpsConfigurationPanel_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<QuickFpsConfigurationPanel_obj1_Bindings>(obj);
			}

			public QuickFpsConfigurationPanel_obj1_Bindings TryGetBindingObject()
			{
				QuickFpsConfigurationPanel_obj1_Bindings target = null;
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
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				QuickFpsConfigurationPanel_obj1_Bindings quickFpsConfigurationPanel_obj1_Bindings = TryGetBindingObject();
				if (quickFpsConfigurationPanel_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				QuickFpsConfigurationViewModel quickFpsConfigurationViewModel = sender as QuickFpsConfigurationViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (quickFpsConfigurationViewModel != null)
					{
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_IsReady(quickFpsConfigurationViewModel.IsReady, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_IsAdminWarningVisible(quickFpsConfigurationViewModel.IsAdminWarningVisible, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_AdminWarningVisibility(quickFpsConfigurationViewModel.AdminWarningVisibility, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_IsEnabled(quickFpsConfigurationViewModel.IsEnabled, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedDecreaseKey(quickFpsConfigurationViewModel.SelectedDecreaseKey, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedIncreaseKey(quickFpsConfigurationViewModel.SelectedIncreaseKey, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_AdjustStep(quickFpsConfigurationViewModel.AdjustStep, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_AdjustEnabled(quickFpsConfigurationViewModel.AdjustEnabled, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_SwitchPresetsEnabled(quickFpsConfigurationViewModel.SwitchPresetsEnabled, 1073741824);
						quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_ListenOnlyWhileGameRunning(quickFpsConfigurationViewModel.ListenOnlyWhileGameRunning, 1073741824);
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
					case 19:
						switch (propertyName[8])
						{
						case 'D':
							if (propertyName == "SelectedDecreaseKey" && quickFpsConfigurationViewModel != null)
							{
								quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedDecreaseKey(quickFpsConfigurationViewModel.SelectedDecreaseKey, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "SelectedIncreaseKey" && quickFpsConfigurationViewModel != null)
							{
								quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_SelectedIncreaseKey(quickFpsConfigurationViewModel.SelectedIncreaseKey, 1073741824);
							}
							break;
						}
						break;
					case 7:
						if (propertyName == "IsReady" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_IsReady(quickFpsConfigurationViewModel.IsReady, 1073741824);
						}
						break;
					case 21:
						if (propertyName == "IsAdminWarningVisible" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_IsAdminWarningVisible(quickFpsConfigurationViewModel.IsAdminWarningVisible, 1073741824);
						}
						break;
					case 22:
						if (propertyName == "AdminWarningVisibility" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_AdminWarningVisibility(quickFpsConfigurationViewModel.AdminWarningVisibility, 1073741824);
						}
						break;
					case 9:
						if (propertyName == "IsEnabled" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_IsEnabled(quickFpsConfigurationViewModel.IsEnabled, 1073741824);
						}
						break;
					case 10:
						if (propertyName == "AdjustStep" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_AdjustStep(quickFpsConfigurationViewModel.AdjustStep, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "AdjustEnabled" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_AdjustEnabled(quickFpsConfigurationViewModel.AdjustEnabled, 1073741824);
						}
						break;
					case 20:
						if (propertyName == "SwitchPresetsEnabled" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_SwitchPresetsEnabled(quickFpsConfigurationViewModel.SwitchPresetsEnabled, 1073741824);
						}
						break;
					case 26:
						if (propertyName == "ListenOnlyWhileGameRunning" && quickFpsConfigurationViewModel != null)
						{
							quickFpsConfigurationPanel_obj1_Bindings.Update_ViewModel_ListenOnlyWhileGameRunning(quickFpsConfigurationViewModel.ListenOnlyWhileGameRunning, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(QuickFpsConfigurationViewModel obj)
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

			public void RegisterTwoWayListener_15(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_15_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_16(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_16_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_17(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_17_Value();
				});
			}

			public void RegisterTwoWayListener_18(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_18_IsOn();
				});
			}

			public void RegisterTwoWayListener_19(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_19_IsOn();
				});
			}

			public void RegisterTwoWayListener_20(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_20_IsOn();
				});
			}

			public void RegisterTwoWayListener_22(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_22_IsOn();
				});
			}
		}

		private QuickFpsConfigurationPanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ContentControl obj7;

		private InfoBar obj8;

		private ContentControl obj9;

		private ContentControl obj10;

		private ContentControl obj11;

		private ContentControl obj12;

		private ContentControl obj13;

		private ContentControl obj14;

		private ComboBox obj15;

		private ComboBox obj16;

		private NumberBox obj17;

		private ToggleSwitch obj18;

		private ToggleSwitch obj19;

		private ToggleSwitch obj20;

		private ToggleSwitch obj22;

		private QuickFpsConfigurationPanel_obj1_BindingsTracking bindingsTracking;

		public QuickFpsConfigurationPanel_obj1_Bindings()
		{
			bindingsTracking = new QuickFpsConfigurationPanel_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 7:
				obj7 = target.As<ContentControl>();
				break;
			case 8:
				obj8 = target.As<InfoBar>();
				break;
			case 9:
				obj9 = target.As<ContentControl>();
				break;
			case 10:
				obj10 = target.As<ContentControl>();
				break;
			case 11:
				obj11 = target.As<ContentControl>();
				break;
			case 12:
				obj12 = target.As<ContentControl>();
				break;
			case 13:
				obj13 = target.As<ContentControl>();
				break;
			case 14:
				obj14 = target.As<ContentControl>();
				break;
			case 15:
				obj15 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_15(obj15);
				break;
			case 16:
				obj16 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_16(obj16);
				break;
			case 17:
				obj17 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_17(obj17);
				break;
			case 18:
				obj18 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_18(obj18);
				break;
			case 19:
				obj19 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_19(obj19);
				break;
			case 20:
				obj20 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_20(obj20);
				break;
			case 22:
				obj22 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_22(obj22);
				break;
			case 21:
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
				dataRoot = newDataRoot.As<QuickFpsConfigurationPanel>();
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

		private void Update_(QuickFpsConfigurationPanel obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(QuickFpsConfigurationViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsReady(obj.IsReady, phase);
					Update_ViewModel_IsAdminWarningVisible(obj.IsAdminWarningVisible, phase);
					Update_ViewModel_AdminWarningVisibility(obj.AdminWarningVisibility, phase);
					Update_ViewModel_IsEnabled(obj.IsEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_Slot1(obj.Slot1, phase);
					Update_ViewModel_Slot2(obj.Slot2, phase);
					Update_ViewModel_Slot3(obj.Slot3, phase);
					Update_ViewModel_Slot4(obj.Slot4, phase);
					Update_ViewModel_Slot5(obj.Slot5, phase);
					Update_ViewModel_KeyChoices(obj.KeyChoices, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedDecreaseKey(obj.SelectedDecreaseKey, phase);
					Update_ViewModel_SelectedIncreaseKey(obj.SelectedIncreaseKey, phase);
					Update_ViewModel_AdjustStep(obj.AdjustStep, phase);
					Update_ViewModel_AdjustEnabled(obj.AdjustEnabled, phase);
					Update_ViewModel_SwitchPresetsEnabled(obj.SwitchPresetsEnabled, phase);
					Update_ViewModel_ListenOnlyWhileGameRunning(obj.ListenOnlyWhileGameRunning, phase);
				}
			}
		}

		private void Update_ViewModel_IsReady(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj7, obj);
			}
		}

		private void Update_ViewModel_IsAdminWarningVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj8, obj);
			}
		}

		private void Update_ViewModel_AdminWarningVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
			}
		}

		private void Update_ViewModel_IsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj9, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj22, obj);
			}
		}

		private void Update_ViewModel_Slot1(QuickFpsSlotItem obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj10, obj, null);
			}
		}

		private void Update_ViewModel_Slot2(QuickFpsSlotItem obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj11, obj, null);
			}
		}

		private void Update_ViewModel_Slot3(QuickFpsSlotItem obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj12, obj, null);
			}
		}

		private void Update_ViewModel_Slot4(QuickFpsSlotItem obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj13, obj, null);
			}
		}

		private void Update_ViewModel_Slot5(QuickFpsSlotItem obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj14, obj, null);
			}
		}

		private void Update_ViewModel_KeyChoices(ObservableCollection<VirtualKeyOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj15, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj16, obj, null);
			}
		}

		private void Update_ViewModel_SelectedDecreaseKey(VirtualKeyOption obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj15, obj, null);
			}
		}

		private void Update_ViewModel_SelectedIncreaseKey(VirtualKeyOption obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj16, obj, null);
			}
		}

		private void Update_ViewModel_AdjustStep(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj17, obj);
			}
		}

		private void Update_ViewModel_AdjustEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj18, obj);
			}
		}

		private void Update_ViewModel_SwitchPresetsEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj19, obj);
			}
		}

		private void Update_ViewModel_ListenOnlyWhileGameRunning(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj20, obj);
			}
		}

		private void UpdateTwoWay_15_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedDecreaseKey = (VirtualKeyOption)obj15.SelectedItem;
			}
		}

		private void UpdateTwoWay_16_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedIncreaseKey = (VirtualKeyOption)obj16.SelectedItem;
			}
		}

		private void UpdateTwoWay_17_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AdjustStep = obj17.Value;
			}
		}

		private void UpdateTwoWay_18_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.AdjustEnabled = obj18.IsOn;
			}
		}

		private void UpdateTwoWay_19_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SwitchPresetsEnabled = obj19.IsOn;
			}
		}

		private void UpdateTwoWay_20_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.ListenOnlyWhileGameRunning = obj20.IsOn;
			}
		}

		private void UpdateTwoWay_22_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsEnabled = obj22.IsOn;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IQuickFpsConfigurationPanel_Bindings Bindings;

	public QuickFpsConfigurationViewModel ViewModel { get; }

	public QuickFpsConfigurationPanel()
	{
		ViewModel = App.GetService<QuickFpsConfigurationViewModel>();
		base.DataContext = ViewModel;
		InitializeComponent();
	}

	public void Load()
	{
		ViewModel.Load();
	}

	private void OnRestartAsAdminClick(object sender, RoutedEventArgs e)
	{
		AppRestartHelper.TryRestart(asAdministrator: true);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/QuickFpsConfigurationPanel.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		if (connectionId == 21)
		{
			target.As<Button>().Click += OnRestartAsAdminClick;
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
			UserControl obj = (UserControl)target;
			QuickFpsConfigurationPanel_obj1_Bindings quickFpsConfigurationPanel_obj1_Bindings = new QuickFpsConfigurationPanel_obj1_Bindings();
			result = quickFpsConfigurationPanel_obj1_Bindings;
			quickFpsConfigurationPanel_obj1_Bindings.SetDataRoot(this);
			Bindings = quickFpsConfigurationPanel_obj1_Bindings;
			obj.Loading += quickFpsConfigurationPanel_obj1_Bindings.Loading;
			break;
		}
		case 3:
		{
			StackPanel stackPanel = (StackPanel)target;
			QuickFpsConfigurationPanel_obj3_Bindings quickFpsConfigurationPanel_obj3_Bindings = new QuickFpsConfigurationPanel_obj3_Bindings();
			result = quickFpsConfigurationPanel_obj3_Bindings;
			quickFpsConfigurationPanel_obj3_Bindings.SetDataRoot(stackPanel.DataContext);
			stackPanel.DataContextChanged += quickFpsConfigurationPanel_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, quickFpsConfigurationPanel_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, quickFpsConfigurationPanel_obj3_Bindings);
			break;
		}
		}
		return result;
	}
}
