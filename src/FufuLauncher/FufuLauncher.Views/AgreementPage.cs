using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Helpers;
using FufuLauncher.Services.CodeSigning;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class AgreementPage : Page, IComponentConnector
{
	private enum OnboardingStep
	{
		Agreement,
		IconCheck,
		DataDir,
		Trust,
		Complete
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IAgreementPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IAgreementPage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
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

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class AgreementPage_obj1_Bindings : IComponentConnector, IAgreementPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AgreementPage_obj1_BindingsTracking
		{
			private WeakReference<AgreementPage_obj1_Bindings> weakRefToBindingObj;

			private AgreementViewModel cache_ViewModel;

			public AgreementPage_obj1_BindingsTracking(AgreementPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AgreementPage_obj1_Bindings>(obj);
			}

			public AgreementPage_obj1_Bindings TryGetBindingObject()
			{
				AgreementPage_obj1_Bindings target = null;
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
				AgreementPage_obj1_Bindings agreementPage_obj1_Bindings = TryGetBindingObject();
				if (agreementPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AgreementViewModel agreementViewModel = sender as AgreementViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (agreementViewModel != null)
					{
						agreementPage_obj1_Bindings.Update_ViewModel_AgreementVisibility(agreementViewModel.AgreementVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_IconCheckVisibility(agreementViewModel.IconCheckVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_DataDirVisibility(agreementViewModel.DataDirVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_TrustVisibility(agreementViewModel.TrustVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_CompleteVisibility(agreementViewModel.CompleteVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_IsAgreementChecked(agreementViewModel.IsAgreementChecked, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_PathError(agreementViewModel.PathError, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_PathErrorVisibility(agreementViewModel.PathErrorVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_IsTelemetryEnabled(agreementViewModel.IsTelemetryEnabled, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_CachePath(agreementViewModel.CachePath, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_DataPath(agreementViewModel.DataPath, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_CanAcceptAgreement(agreementViewModel.CanAcceptAgreement, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_HintVisibility(agreementViewModel.HintVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_SkipHintVisibility(agreementViewModel.SkipHintVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_IsAgreementLoading(agreementViewModel.IsAgreementLoading, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_LoadingVisibility(agreementViewModel.LoadingVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_AgreementErrorVisibility(agreementViewModel.AgreementErrorVisibility, 1073741824);
						agreementPage_obj1_Bindings.Update_ViewModel_AgreementText(agreementViewModel.AgreementText, 1073741824);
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
						switch (propertyName[0])
						{
						case 'A':
							if (propertyName == "AgreementVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_AgreementVisibility(agreementViewModel.AgreementVisibility, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IconCheckVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_IconCheckVisibility(agreementViewModel.IconCheckVisibility, 1073741824);
							}
							break;
						case 'P':
							if (propertyName == "PathErrorVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_PathErrorVisibility(agreementViewModel.PathErrorVisibility, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[0])
						{
						case 'D':
							if (propertyName == "DataDirVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_DataDirVisibility(agreementViewModel.DataDirVisibility, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "LoadingVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_LoadingVisibility(agreementViewModel.LoadingVisibility, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[2])
						{
						case 'm':
							if (propertyName == "CompleteVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_CompleteVisibility(agreementViewModel.CompleteVisibility, 1073741824);
							}
							break;
						case 'A':
							if (!(propertyName == "IsAgreementChecked"))
							{
								if (propertyName == "IsAgreementLoading" && agreementViewModel != null)
								{
									agreementPage_obj1_Bindings.Update_ViewModel_IsAgreementLoading(agreementViewModel.IsAgreementLoading, 1073741824);
								}
							}
							else if (agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_IsAgreementChecked(agreementViewModel.IsAgreementChecked, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "IsTelemetryEnabled" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_IsTelemetryEnabled(agreementViewModel.IsTelemetryEnabled, 1073741824);
							}
							break;
						case 'n':
							if (propertyName == "CanAcceptAgreement" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_CanAcceptAgreement(agreementViewModel.CanAcceptAgreement, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "SkipHintVisibility" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_SkipHintVisibility(agreementViewModel.SkipHintVisibility, 1073741824);
							}
							break;
						}
						break;
					case 9:
						switch (propertyName[0])
						{
						case 'P':
							if (propertyName == "PathError" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_PathError(agreementViewModel.PathError, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CachePath" && agreementViewModel != null)
							{
								agreementPage_obj1_Bindings.Update_ViewModel_CachePath(agreementViewModel.CachePath, 1073741824);
							}
							break;
						}
						break;
					case 15:
						if (propertyName == "TrustVisibility" && agreementViewModel != null)
						{
							agreementPage_obj1_Bindings.Update_ViewModel_TrustVisibility(agreementViewModel.TrustVisibility, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "DataPath" && agreementViewModel != null)
						{
							agreementPage_obj1_Bindings.Update_ViewModel_DataPath(agreementViewModel.DataPath, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "HintVisibility" && agreementViewModel != null)
						{
							agreementPage_obj1_Bindings.Update_ViewModel_HintVisibility(agreementViewModel.HintVisibility, 1073741824);
						}
						break;
					case 24:
						if (propertyName == "AgreementErrorVisibility" && agreementViewModel != null)
						{
							agreementPage_obj1_Bindings.Update_ViewModel_AgreementErrorVisibility(agreementViewModel.AgreementErrorVisibility, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "AgreementText" && agreementViewModel != null)
						{
							agreementPage_obj1_Bindings.Update_ViewModel_AgreementText(agreementViewModel.AgreementText, 1073741824);
						}
						break;
					case 10:
					case 11:
					case 12:
					case 16:
					case 20:
					case 21:
					case 22:
					case 23:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(AgreementViewModel obj)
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

			public void RegisterTwoWayListener_21(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_21_IsChecked();
				});
			}

			public void RegisterTwoWayListener_32(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_32_IsChecked();
				});
			}
		}

		private AgreementPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Grid obj2;

		private StackPanel obj3;

		private StackPanel obj4;

		private StackPanel obj5;

		private Grid obj6;

		private Grid obj7;

		private Button obj8;

		private TextBlock obj20;

		private CheckBox obj21;

		private TextBox obj22;

		private Button obj23;

		private TextBox obj24;

		private Button obj25;

		private Button obj26;

		private CheckBox obj32;

		private TextBlock obj33;

		private TextBlock obj34;

		private ProgressRing obj36;

		private StackPanel obj37;

		private TextBlock obj39;

		private AgreementPage_obj1_BindingsTracking bindingsTracking;

		public AgreementPage_obj1_Bindings()
		{
			bindingsTracking = new AgreementPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<Grid>();
				break;
			case 3:
				obj3 = target.As<StackPanel>();
				break;
			case 4:
				obj4 = target.As<StackPanel>();
				break;
			case 5:
				obj5 = target.As<StackPanel>();
				break;
			case 6:
				obj6 = target.As<Grid>();
				break;
			case 7:
				obj7 = target.As<Grid>();
				break;
			case 8:
				obj8 = target.As<Button>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_21(obj21);
				break;
			case 22:
				obj22 = target.As<TextBox>();
				break;
			case 23:
				obj23 = target.As<Button>();
				break;
			case 24:
				obj24 = target.As<TextBox>();
				break;
			case 25:
				obj25 = target.As<Button>();
				break;
			case 26:
				obj26 = target.As<Button>();
				break;
			case 32:
				obj32 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_32(obj32);
				break;
			case 33:
				obj33 = target.As<TextBlock>();
				break;
			case 34:
				obj34 = target.As<TextBlock>();
				break;
			case 36:
				obj36 = target.As<ProgressRing>();
				break;
			case 37:
				obj37 = target.As<StackPanel>();
				break;
			case 39:
				obj39 = target.As<TextBlock>();
				break;
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
			case 35:
			case 38:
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
				dataRoot = newDataRoot.As<AgreementPage>();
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

		private void Update_(AgreementPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(AgreementViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_AgreementVisibility(obj.AgreementVisibility, phase);
					Update_ViewModel_IconCheckVisibility(obj.IconCheckVisibility, phase);
					Update_ViewModel_DataDirVisibility(obj.DataDirVisibility, phase);
					Update_ViewModel_TrustVisibility(obj.TrustVisibility, phase);
					Update_ViewModel_CompleteVisibility(obj.CompleteVisibility, phase);
					Update_ViewModel_IsAgreementChecked(obj.IsAgreementChecked, phase);
					Update_ViewModel_PathError(obj.PathError, phase);
					Update_ViewModel_PathErrorVisibility(obj.PathErrorVisibility, phase);
					Update_ViewModel_IsTelemetryEnabled(obj.IsTelemetryEnabled, phase);
					Update_ViewModel_CachePath(obj.CachePath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_BrowseCachePathCommand(obj.BrowseCachePathCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_DataPath(obj.DataPath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_BrowseDataPathCommand(obj.BrowseDataPathCommand, phase);
					Update_ViewModel_TroubleshootIconsCommand(obj.TroubleshootIconsCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CanAcceptAgreement(obj.CanAcceptAgreement, phase);
					Update_ViewModel_HintVisibility(obj.HintVisibility, phase);
					Update_ViewModel_SkipHintVisibility(obj.SkipHintVisibility, phase);
					Update_ViewModel_IsAgreementLoading(obj.IsAgreementLoading, phase);
					Update_ViewModel_LoadingVisibility(obj.LoadingVisibility, phase);
					Update_ViewModel_AgreementErrorVisibility(obj.AgreementErrorVisibility, phase);
					Update_ViewModel_AgreementText(obj.AgreementText, phase);
				}
			}
		}

		private void Update_ViewModel_AgreementVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj2, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj7, obj);
			}
		}

		private void Update_ViewModel_IconCheckVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj3, obj);
			}
		}

		private void Update_ViewModel_DataDirVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, obj);
			}
		}

		private void Update_ViewModel_TrustVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, obj);
			}
		}

		private void Update_ViewModel_CompleteVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, obj);
			}
		}

		private void Update_ViewModel_IsAgreementChecked(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj8, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj32, obj, null);
			}
		}

		private void Update_ViewModel_PathError(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_ViewModel_PathErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, obj);
			}
		}

		private void Update_ViewModel_IsTelemetryEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj21, obj, null);
			}
		}

		private void Update_ViewModel_CachePath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj22, obj, null);
			}
		}

		private void Update_ViewModel_BrowseCachePathCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj23, obj, null);
			}
		}

		private void Update_ViewModel_DataPath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj24, obj, null);
			}
		}

		private void Update_ViewModel_BrowseDataPathCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj25, obj, null);
			}
		}

		private void Update_ViewModel_TroubleshootIconsCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj26, obj, null);
			}
		}

		private void Update_ViewModel_CanAcceptAgreement(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj32, obj);
			}
		}

		private void Update_ViewModel_HintVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj33, obj);
			}
		}

		private void Update_ViewModel_SkipHintVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj34, obj);
			}
		}

		private void Update_ViewModel_IsAgreementLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj36, obj);
			}
		}

		private void Update_ViewModel_LoadingVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj36, obj);
			}
		}

		private void Update_ViewModel_AgreementErrorVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj37, obj);
			}
		}

		private void Update_ViewModel_AgreementText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj39, obj, null);
			}
		}

		private void UpdateTwoWay_21_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsTelemetryEnabled = obj21.IsChecked.Value;
			}
		}

		private void UpdateTwoWay_32_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAgreementChecked = obj32.IsChecked.Value;
			}
		}
	}

	private const int CompleteBadgeHoldMilliseconds = 1000;

	private readonly OnboardingMotion _motion = new OnboardingMotion();

	private bool _hasEntered;

	private bool _isTransitioning;

	private bool _isFinishing;

	private bool _isRestarting;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel IconCheckSection;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel DataDirSection;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel TrustSection;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid CompleteSection;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AgreementActionBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel CompleteBadgeArea;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel WelcomePanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock WelcomeTitle;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock WelcomeDesc;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RestartButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock RestartStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock CompleteBadgeText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TrustStatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image IconImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock DescText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AgreementArea;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer AgreementScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IAgreementPage_Bindings Bindings;

	public AgreementViewModel ViewModel { get; }

	private OnboardingStep CurrentStep
	{
		get
		{
			if (!ViewModel.IsCompleteMode)
			{
				if (!ViewModel.IsTrustMode)
				{
					if (!ViewModel.IsDataDirMode)
					{
						if (!ViewModel.IsIconCheckMode)
						{
							return OnboardingStep.Agreement;
						}
						return OnboardingStep.IconCheck;
					}
					return OnboardingStep.DataDir;
				}
				return OnboardingStep.Trust;
			}
			return OnboardingStep.Complete;
		}
	}

	public AgreementPage()
	{
		ViewModel = App.GetService<AgreementViewModel>();
		InitializeComponent();
	}

	private IReadOnlyList<FrameworkElement> GetStepItems(OnboardingStep step)
	{
		return step switch
		{
			OnboardingStep.IconCheck => OnboardingMotion.CollectVisible(IconCheckSection), 
			OnboardingStep.DataDir => OnboardingMotion.CollectVisible(DataDirSection), 
			OnboardingStep.Trust => OnboardingMotion.CollectVisible(TrustSection), 
			OnboardingStep.Complete => GetCompleteBadgeItems(), 
			_ => new FrameworkElement[5] { IconImage, TitleText, DescText, AgreementArea, AgreementActionBar }, 
		};
	}

	private IReadOnlyList<FrameworkElement> GetAllMotionItems()
	{
		List<FrameworkElement> list = new List<FrameworkElement>();
		list.Add(IconImage);
		list.Add(TitleText);
		list.Add(DescText);
		list.Add(AgreementArea);
		list.Add(AgreementActionBar);
		list.AddRange(OnboardingMotion.CollectVisible(IconCheckSection));
		list.AddRange(OnboardingMotion.CollectVisible(DataDirSection));
		list.AddRange(OnboardingMotion.CollectVisible(TrustSection));
		list.AddRange(GetCompleteBadgeItems());
		list.AddRange(GetWelcomeItems());
		return list;
	}

	private IReadOnlyList<FrameworkElement> GetCompleteBadgeItems()
	{
		return OnboardingMotion.CollectVisible(CompleteBadgeArea);
	}

	private IReadOnlyList<FrameworkElement> GetWelcomeItems()
	{
		return OnboardingMotion.CollectVisible(WelcomePanel);
	}

	private void OnPageLoaded(object sender, RoutedEventArgs e)
	{
		if (!_hasEntered)
		{
			_hasEntered = true;
			_motion.Prepare(GetAllMotionItems());
			EnterStepAsync(CurrentStep);
			LoadAgreementAsync();
			ViewModel.InitTelemetryChoiceAsync();
		}
	}

	private async void OnReloadAgreementClick(object sender, RoutedEventArgs e)
	{
		await LoadAgreementAsync();
	}

	private async Task LoadAgreementAsync()
	{
		await ViewModel.InitializeAgreementTextAsync();
		if (!string.IsNullOrEmpty(ViewModel.AgreementText))
		{
			AgreementScrollViewer.UpdateLayout();
			if (AgreementScrollViewer.ScrollableHeight <= 0.0)
			{
				ViewModel.HasReadAgreement = true;
			}
		}
	}

	private async Task EnterStepAsync(OnboardingStep step)
	{
		if (step == OnboardingStep.Complete)
		{
			await EnterCompleteStepAsync();
			return;
		}
		IReadOnlyList<FrameworkElement> stepItems = GetStepItems(step);
		_motion.Prepare(stepItems);
		await _motion.EnterAsync(stepItems);
	}

	private async Task EnterCompleteStepAsync()
	{
		if (!_motion.AnimationEnabled)
		{
			ShowWelcomePanel();
			_motion.EnterAsync(GetWelcomeItems());
			return;
		}
		IReadOnlyList<FrameworkElement> badgeItems = GetCompleteBadgeItems();
		_motion.Prepare(badgeItems);
		await _motion.EnterAsync(badgeItems);
		await Task.Delay(1000);
		await _motion.ExitAsync(badgeItems);
		ShowWelcomePanel();
		IReadOnlyList<FrameworkElement> welcomeItems = GetWelcomeItems();
		_motion.Prepare(welcomeItems);
		await _motion.EnterAsync(welcomeItems);
	}

	private void ShowWelcomePanel()
	{
		CompleteBadgeArea.Visibility = Visibility.Collapsed;
		WelcomePanel.Visibility = Visibility.Visible;
	}

	private async Task AdvanceAsync(Action advance)
	{
		if (_isTransitioning)
		{
			return;
		}
		_isTransitioning = true;
		try
		{
			IReadOnlyList<FrameworkElement> stepItems = GetStepItems(CurrentStep);
			_motion.Settle(stepItems);
			await _motion.ExitAsync(stepItems);
			advance();
			await EnterStepAsync(CurrentStep);
		}
		finally
		{
			_isTransitioning = false;
		}
	}

	private async void OnAgreementNextClick(object sender, RoutedEventArgs e)
	{
		if (ViewModel.IsAgreementChecked && ViewModel.CanAcceptAgreement)
		{
			await AdvanceAsync(ViewModel.EnterIconCheckStep);
		}
	}

	private async void OnIconCheckConfirmClick(object sender, RoutedEventArgs e)
	{
		await AdvanceAsync(ViewModel.EnterDataDirStep);
	}

	private async void OnDataDirNextClick(object sender, RoutedEventArgs e)
	{
		if (await ViewModel.TryPrepareDataDirStepAsync())
		{
			await AdvanceAsync(ViewModel.EnterTrustStep);
		}
	}

	private void OnAgreementScrollChanged(object sender, ScrollViewerViewChangedEventArgs e)
	{
		if (!ViewModel.HasReadAgreement)
		{
			ScrollViewer scrollViewer = (ScrollViewer)sender;
			if (scrollViewer.VerticalOffset >= scrollViewer.ScrollableHeight - 10.0)
			{
				ViewModel.HasReadAgreement = true;
			}
		}
	}

	private async void OnTrustInstallClick(object sender, RoutedEventArgs e)
	{
		if (_isFinishing)
		{
			return;
		}
		_isFinishing = true;
		try
		{
			TrustOperationResult trustOperationResult = await TrustInstallFlow.InstallAsync(App.GetService<CodeSigningTrustService>(), base.XamlRoot, TrustStoreScope.CurrentUser);
			if (trustOperationResult == null)
			{
				_isFinishing = false;
				return;
			}
			TrustStatusText.Text = trustOperationResult.Message;
			if (!trustOperationResult.Ok)
			{
				_isFinishing = false;
				return;
			}
		}
		catch (Exception ex)
		{
			TrustStatusText.Text = string.Format("Agreement_InstallFailed_Format".GetLocalized(), ex.Message);
			_isFinishing = false;
			return;
		}
		await FinishTrustStepAsync();
		_isFinishing = false;
	}

	private async void OnTrustSkipClick(object sender, RoutedEventArgs e)
	{
		if (!_isFinishing)
		{
			_isFinishing = true;
			await FinishTrustStepAsync();
			_isFinishing = false;
		}
	}

	private async Task FinishTrustStepAsync()
	{
		if (!(await ViewModel.SaveAgreementAcceptedAsync()))
		{
			TrustStatusText.Text = "Agreement_SaveFailed".GetLocalized();
		}
		else
		{
			await AdvanceAsync(ViewModel.EnterCompleteStep);
		}
	}

	private void OnRestartClick(object sender, RoutedEventArgs e)
	{
		if (!_isRestarting)
		{
			_isRestarting = true;
			RestartButton.IsEnabled = false;
			RestartStatusText.Text = "Agreement_Restarting".GetLocalized();
			if (!ViewModel.TryRestart())
			{
				RestartStatusText.Text = "Agreement_RestartFailed".GetLocalized();
				RestartButton.IsEnabled = true;
				_isRestarting = false;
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/AgreementPage.xaml");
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
			target.As<Page>().Loaded += OnPageLoaded;
			break;
		case 3:
			IconCheckSection = target.As<StackPanel>();
			break;
		case 4:
			DataDirSection = target.As<StackPanel>();
			break;
		case 5:
			TrustSection = target.As<StackPanel>();
			break;
		case 6:
			CompleteSection = target.As<Grid>();
			break;
		case 7:
			AgreementActionBar = target.As<Grid>();
			break;
		case 8:
			target.As<Button>().Click += OnAgreementNextClick;
			break;
		case 9:
			CompleteBadgeArea = target.As<StackPanel>();
			break;
		case 10:
			WelcomePanel = target.As<StackPanel>();
			break;
		case 11:
			WelcomeTitle = target.As<TextBlock>();
			break;
		case 12:
			WelcomeDesc = target.As<TextBlock>();
			break;
		case 13:
			RestartButton = target.As<Button>();
			RestartButton.Click += OnRestartClick;
			break;
		case 14:
			RestartStatusText = target.As<TextBlock>();
			break;
		case 15:
			CompleteBadgeText = target.As<TextBlock>();
			break;
		case 16:
			TrustStatusText = target.As<TextBlock>();
			break;
		case 17:
			target.As<Button>().Click += OnTrustInstallClick;
			break;
		case 18:
			target.As<Button>().Click += OnTrustSkipClick;
			break;
		case 19:
			target.As<Button>().Click += OnDataDirNextClick;
			break;
		case 27:
			target.As<Button>().Click += OnIconCheckConfirmClick;
			break;
		case 28:
			IconImage = target.As<Image>();
			break;
		case 29:
			TitleText = target.As<TextBlock>();
			break;
		case 30:
			DescText = target.As<TextBlock>();
			break;
		case 31:
			AgreementArea = target.As<Grid>();
			break;
		case 35:
			AgreementScrollViewer = target.As<ScrollViewer>();
			AgreementScrollViewer.ViewChanged += OnAgreementScrollChanged;
			break;
		case 38:
			target.As<Button>().Click += OnReloadAgreementClick;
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
			Page obj = (Page)target;
			AgreementPage_obj1_Bindings agreementPage_obj1_Bindings = new AgreementPage_obj1_Bindings();
			result = agreementPage_obj1_Bindings;
			agreementPage_obj1_Bindings.SetDataRoot(this);
			Bindings = agreementPage_obj1_Bindings;
			obj.Loading += agreementPage_obj1_Bindings.Loading;
		}
		return result;
	}
}
