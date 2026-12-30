using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Models;
using FufuLauncher.Services.Background;
using FufuLauncher.ViewModels;
using FufuLauncher.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;

namespace FufuLauncher.Controls;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class ImageSourcePanel : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IImageSourcePanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IImageSourcePanel_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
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

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(NumberBox obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(ToggleSwitch obj, bool value)
		{
			obj.IsOn = value;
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

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
		{
			obj.SelectedIndex = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBox_Text(TextBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class ImageSourcePanel_obj1_Bindings : IComponentConnector, IImageSourcePanel_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class ImageSourcePanel_obj1_BindingsTracking
		{
			private WeakReference<ImageSourcePanel_obj1_Bindings> weakRefToBindingObj;

			private ImageSourceViewModel cache_ViewModel;

			public ImageSourcePanel_obj1_BindingsTracking(ImageSourcePanel_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<ImageSourcePanel_obj1_Bindings>(obj);
			}

			public ImageSourcePanel_obj1_Bindings TryGetBindingObject()
			{
				ImageSourcePanel_obj1_Bindings target = null;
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
				ImageSourcePanel_obj1_Bindings imageSourcePanel_obj1_Bindings = TryGetBindingObject();
				if (imageSourcePanel_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ImageSourceViewModel imageSourceViewModel = sender as ImageSourceViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (imageSourceViewModel != null)
					{
						imageSourcePanel_obj1_Bindings.Update_ViewModel_HasStatus(imageSourceViewModel.HasStatus, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_StatusText(imageSourceViewModel.StatusText, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsOfficialSelected(imageSourceViewModel.IsOfficialSelected, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsRandomSelected(imageSourceViewModel.IsRandomSelected, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsBingSelected(imageSourceViewModel.IsBingSelected, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsCustomSelected(imageSourceViewModel.IsCustomSelected, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsSlideshowSelected(imageSourceViewModel.IsSlideshowSelected, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_SlideshowFolder(imageSourceViewModel.SlideshowFolder, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_HasSlideshowFolder(imageSourceViewModel.HasSlideshowFolder, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_SlideshowInterval(imageSourceViewModel.SlideshowInterval, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_CustomPath(imageSourceViewModel.CustomPath, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_HasCustomBackground(imageSourceViewModel.HasCustomBackground, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_BingCopyright(imageSourceViewModel.BingCopyright, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_BingChangeOnStartup(imageSourceViewModel.BingChangeOnStartup, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_SelectedBingYearOption(imageSourceViewModel.SelectedBingYearOption, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsBingOfficial(imageSourceViewModel.IsBingOfficial, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_IsRandomBackgroundPinned(imageSourceViewModel.IsRandomBackgroundPinned, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_RandomType(imageSourceViewModel.RandomType, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_CustomBackgroundApiUrl(imageSourceViewModel.CustomBackgroundApiUrl, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_CurrentBackgroundApiUrl(imageSourceViewModel.CurrentBackgroundApiUrl, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_SelectedServer(imageSourceViewModel.SelectedServer, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_CanStep(imageSourceViewModel.CanStep, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_PreviewGlyph(imageSourceViewModel.PreviewGlyph, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_SourceTitle(imageSourceViewModel.SourceTitle, 1073741824);
						imageSourcePanel_obj1_Bindings.Update_ViewModel_SourceCaption(imageSourceViewModel.SourceCaption, 1073741824);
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
					case 10:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "StatusText" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_StatusText(imageSourceViewModel.StatusText, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CustomPath" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_CustomPath(imageSourceViewModel.CustomPath, 1073741824);
							}
							break;
						case 'R':
							if (propertyName == "RandomType" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_RandomType(imageSourceViewModel.RandomType, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsOfficialSelected" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_IsOfficialSelected(imageSourceViewModel.IsOfficialSelected, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HasSlideshowFolder" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_HasSlideshowFolder(imageSourceViewModel.HasSlideshowFolder, 1073741824);
							}
							break;
						}
						break;
					case 16:
						switch (propertyName[2])
						{
						case 'R':
							if (propertyName == "IsRandomSelected" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_IsRandomSelected(imageSourceViewModel.IsRandomSelected, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "IsCustomSelected" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_IsCustomSelected(imageSourceViewModel.IsCustomSelected, 1073741824);
							}
							break;
						}
						break;
					case 14:
						switch (propertyName[6])
						{
						case 'S':
							if (propertyName == "IsBingSelected" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_IsBingSelected(imageSourceViewModel.IsBingSelected, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "IsBingOfficial" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_IsBingOfficial(imageSourceViewModel.IsBingOfficial, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "SelectedServer" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_SelectedServer(imageSourceViewModel.SelectedServer, 1073741824);
							}
							break;
						}
						break;
					case 19:
						switch (propertyName[0])
						{
						case 'I':
							if (propertyName == "IsSlideshowSelected" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_IsSlideshowSelected(imageSourceViewModel.IsSlideshowSelected, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HasCustomBackground" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_HasCustomBackground(imageSourceViewModel.HasCustomBackground, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "BingChangeOnStartup" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_BingChangeOnStartup(imageSourceViewModel.BingChangeOnStartup, 1073741824);
							}
							break;
						}
						break;
					case 13:
						switch (propertyName[0])
						{
						case 'B':
							if (propertyName == "BingCopyright" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_BingCopyright(imageSourceViewModel.BingCopyright, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SourceCaption" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_SourceCaption(imageSourceViewModel.SourceCaption, 1073741824);
							}
							break;
						}
						break;
					case 22:
						switch (propertyName[0])
						{
						case 'S':
							if (propertyName == "SelectedBingYearOption" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_SelectedBingYearOption(imageSourceViewModel.SelectedBingYearOption, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CustomBackgroundApiUrl" && imageSourceViewModel != null)
							{
								imageSourcePanel_obj1_Bindings.Update_ViewModel_CustomBackgroundApiUrl(imageSourceViewModel.CustomBackgroundApiUrl, 1073741824);
							}
							break;
						}
						break;
					case 9:
						if (propertyName == "HasStatus" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_HasStatus(imageSourceViewModel.HasStatus, 1073741824);
						}
						break;
					case 15:
						if (propertyName == "SlideshowFolder" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_SlideshowFolder(imageSourceViewModel.SlideshowFolder, 1073741824);
						}
						break;
					case 17:
						if (propertyName == "SlideshowInterval" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_SlideshowInterval(imageSourceViewModel.SlideshowInterval, 1073741824);
						}
						break;
					case 24:
						if (propertyName == "IsRandomBackgroundPinned" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_IsRandomBackgroundPinned(imageSourceViewModel.IsRandomBackgroundPinned, 1073741824);
						}
						break;
					case 23:
						if (propertyName == "CurrentBackgroundApiUrl" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_CurrentBackgroundApiUrl(imageSourceViewModel.CurrentBackgroundApiUrl, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "CanStep" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_CanStep(imageSourceViewModel.CanStep, 1073741824);
						}
						break;
					case 12:
						if (propertyName == "PreviewGlyph" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_PreviewGlyph(imageSourceViewModel.PreviewGlyph, 1073741824);
						}
						break;
					case 11:
						if (propertyName == "SourceTitle" && imageSourceViewModel != null)
						{
							imageSourcePanel_obj1_Bindings.Update_ViewModel_SourceTitle(imageSourceViewModel.SourceTitle, 1073741824);
						}
						break;
					case 8:
					case 20:
					case 21:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(ImageSourceViewModel obj)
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

			public void RegisterTwoWayListener_12(NumberBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(NumberBox.ValueProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_12_Value();
				});
			}

			public void RegisterTwoWayListener_17(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_17_IsOn();
				});
			}

			public void RegisterTwoWayListener_18(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_18_SelectedItem();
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

			public void RegisterTwoWayListener_21(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_21_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_22(TextBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(TextBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_22_Text();
				});
			}

			public void RegisterTwoWayListener_26(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_26_SelectedIndex();
				});
			}
		}

		private ImageSourcePanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private InfoBar obj3;

		private StackPanel obj4;

		private StackPanel obj5;

		private StackPanel obj6;

		private StackPanel obj7;

		private StackPanel obj8;

		private TextBlock obj9;

		private Button obj10;

		private Button obj11;

		private NumberBox obj12;

		private TextBlock obj13;

		private Button obj14;

		private Button obj15;

		private TextBlock obj16;

		private ToggleSwitch obj17;

		private ComboBox obj18;

		private ToggleSwitch obj19;

		private ToggleSwitch obj20;

		private ComboBox obj21;

		private TextBox obj22;

		private TextBlock obj23;

		private Button obj24;

		private Button obj25;

		private ComboBox obj26;

		private Button obj29;

		private Button obj30;

		private FontIcon obj36;

		private FontIcon obj42;

		private Button obj45;

		private TextBlock obj46;

		private TextBlock obj47;

		private ImageSourcePanel_obj1_BindingsTracking bindingsTracking;

		public ImageSourcePanel_obj1_Bindings()
		{
			bindingsTracking = new ImageSourcePanel_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = target.As<InfoBar>();
				break;
			case 4:
				obj4 = target.As<StackPanel>();
				break;
			case 5:
				obj5 = target.As<StackPanel>();
				break;
			case 6:
				obj6 = target.As<StackPanel>();
				break;
			case 7:
				obj7 = target.As<StackPanel>();
				break;
			case 8:
				obj8 = target.As<StackPanel>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<Button>();
				break;
			case 11:
				obj11 = target.As<Button>();
				break;
			case 12:
				obj12 = target.As<NumberBox>();
				bindingsTracking.RegisterTwoWayListener_12(obj12);
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<Button>();
				break;
			case 15:
				obj15 = target.As<Button>();
				break;
			case 16:
				obj16 = target.As<TextBlock>();
				break;
			case 17:
				obj17 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_17(obj17);
				break;
			case 18:
				obj18 = target.As<ComboBox>();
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
			case 21:
				obj21 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_21(obj21);
				break;
			case 22:
				obj22 = target.As<TextBox>();
				bindingsTracking.RegisterTwoWayListener_22(obj22);
				break;
			case 23:
				obj23 = target.As<TextBlock>();
				break;
			case 24:
				obj24 = target.As<Button>();
				break;
			case 25:
				obj25 = target.As<Button>();
				break;
			case 26:
				obj26 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_26(obj26);
				break;
			case 29:
				obj29 = target.As<Button>();
				break;
			case 30:
				obj30 = target.As<Button>();
				break;
			case 36:
				obj36 = target.As<FontIcon>();
				break;
			case 42:
				obj42 = target.As<FontIcon>();
				break;
			case 45:
				obj45 = target.As<Button>();
				break;
			case 46:
				obj46 = target.As<TextBlock>();
				break;
			case 47:
				obj47 = target.As<TextBlock>();
				break;
			case 27:
			case 28:
			case 31:
			case 32:
			case 33:
			case 34:
			case 35:
			case 37:
			case 38:
			case 39:
			case 40:
			case 41:
			case 43:
			case 44:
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
				dataRoot = newDataRoot.As<ImageSourcePanel>();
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

		private void Update_(ImageSourcePanel obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(ImageSourceViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasStatus(obj.HasStatus, phase);
					Update_ViewModel_StatusText(obj.StatusText, phase);
					Update_ViewModel_IsOfficialSelected(obj.IsOfficialSelected, phase);
					Update_ViewModel_IsRandomSelected(obj.IsRandomSelected, phase);
					Update_ViewModel_IsBingSelected(obj.IsBingSelected, phase);
					Update_ViewModel_IsCustomSelected(obj.IsCustomSelected, phase);
					Update_ViewModel_IsSlideshowSelected(obj.IsSlideshowSelected, phase);
					Update_ViewModel_SlideshowFolder(obj.SlideshowFolder, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SelectSlideshowFolderCommand(obj.SelectSlideshowFolderCommand, phase);
					Update_ViewModel_ClearSlideshowFolderCommand(obj.ClearSlideshowFolderCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasSlideshowFolder(obj.HasSlideshowFolder, phase);
					Update_ViewModel_SlideshowInterval(obj.SlideshowInterval, phase);
					Update_ViewModel_CustomPath(obj.CustomPath, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SelectCustomBackgroundCommand(obj.SelectCustomBackgroundCommand, phase);
					Update_ViewModel_ClearCustomBackgroundCommand(obj.ClearCustomBackgroundCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasCustomBackground(obj.HasCustomBackground, phase);
					Update_ViewModel_BingCopyright(obj.BingCopyright, phase);
					Update_ViewModel_BingChangeOnStartup(obj.BingChangeOnStartup, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_BingYearOptions(obj.BingYearOptions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedBingYearOption(obj.SelectedBingYearOption, phase);
					Update_ViewModel_IsBingOfficial(obj.IsBingOfficial, phase);
					Update_ViewModel_IsRandomBackgroundPinned(obj.IsRandomBackgroundPinned, phase);
					Update_ViewModel_RandomType(obj.RandomType, phase);
					Update_ViewModel_CustomBackgroundApiUrl(obj.CustomBackgroundApiUrl, phase);
					Update_ViewModel_CurrentBackgroundApiUrl(obj.CurrentBackgroundApiUrl, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_SaveBackgroundApiCommand(obj.SaveBackgroundApiCommand, phase);
					Update_ViewModel_ResetBackgroundApiCommand(obj.ResetBackgroundApiCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_SelectedServer(obj.SelectedServer, phase);
					Update_ViewModel_CanStep(obj.CanStep, phase);
					Update_ViewModel_PreviewGlyph(obj.PreviewGlyph, phase);
					Update_ViewModel_SourceTitle(obj.SourceTitle, phase);
					Update_ViewModel_SourceCaption(obj.SourceCaption, phase);
				}
			}
		}

		private void Update_ViewModel_HasStatus(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_IsOpen(obj3, obj);
			}
		}

		private void Update_ViewModel_StatusText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_InfoBar_Message(obj3, obj, null);
			}
		}

		private void Update_ViewModel_IsOfficialSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsRandomSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsBingSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsCustomSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj7, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsSlideshowSelected(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_SlideshowFolder(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj9, obj, null);
			}
		}

		private void Update_ViewModel_SelectSlideshowFolderCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj10, obj, null);
			}
		}

		private void Update_ViewModel_ClearSlideshowFolderCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj11, obj, null);
			}
		}

		private void Update_ViewModel_HasSlideshowFolder(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_SlideshowInterval(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_NumberBox_Value(obj12, obj);
			}
		}

		private void Update_ViewModel_CustomPath(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj13, obj, null);
			}
		}

		private void Update_ViewModel_SelectCustomBackgroundCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj14, obj, null);
			}
		}

		private void Update_ViewModel_ClearCustomBackgroundCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj15, obj, null);
			}
		}

		private void Update_ViewModel_HasCustomBackground(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_BingCopyright(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj16, obj, null);
			}
		}

		private void Update_ViewModel_BingChangeOnStartup(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj17, obj);
			}
		}

		private void Update_ViewModel_BingYearOptions(IReadOnlyList<BingYearOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj18, obj, null);
			}
		}

		private void Update_ViewModel_SelectedBingYearOption(BingYearOption obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj18, obj, null);
			}
		}

		private void Update_ViewModel_IsBingOfficial(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj18, (bool)LookupConverter("BoolNegationConverter").Convert(obj, typeof(bool), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj19, obj);
			}
		}

		private void Update_ViewModel_IsRandomBackgroundPinned(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj20, obj);
			}
		}

		private void Update_ViewModel_RandomType(RandomBackgroundType obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj21, (int)LookupConverter("EnumToIntConverter").Convert(obj, typeof(int), null, null));
			}
		}

		private void Update_ViewModel_CustomBackgroundApiUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBox_Text(obj22, obj, null);
			}
		}

		private void Update_ViewModel_CurrentBackgroundApiUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj23, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj23, obj, null);
			}
		}

		private void Update_ViewModel_SaveBackgroundApiCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj24, obj, null);
			}
		}

		private void Update_ViewModel_ResetBackgroundApiCommand(IAsyncRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj25, obj, null);
			}
		}

		private void Update_ViewModel_SelectedServer(ServerType obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj26, (int)LookupConverter("EnumToIntConverter").Convert(obj, typeof(int), null, null));
			}
		}

		private void Update_ViewModel_CanStep(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj29, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj29, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj30, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj30, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj45, obj);
			}
		}

		private void Update_ViewModel_PreviewGlyph(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj36, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj42, obj, null);
			}
		}

		private void Update_ViewModel_SourceTitle(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj46, obj, null);
			}
		}

		private void Update_ViewModel_SourceCaption(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj47, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj47, obj, null);
			}
		}

		private void UpdateTwoWay_12_Value()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SlideshowInterval = (int)obj12.Value;
			}
		}

		private void UpdateTwoWay_17_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.BingChangeOnStartup = obj17.IsOn;
			}
		}

		private void UpdateTwoWay_18_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedBingYearOption = (BingYearOption)obj18.SelectedItem;
			}
		}

		private void UpdateTwoWay_19_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsBingOfficial = obj19.IsOn;
			}
		}

		private void UpdateTwoWay_20_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsRandomBackgroundPinned = obj20.IsOn;
			}
		}

		private void UpdateTwoWay_21_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.RandomType = (RandomBackgroundType)LookupConverter("EnumToIntConverter").ConvertBack(obj21.SelectedIndex, typeof(RandomBackgroundType), null, null);
			}
		}

		private void UpdateTwoWay_22_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.CustomBackgroundApiUrl = obj22.Text;
			}
		}

		private void UpdateTwoWay_26_SelectedIndex()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedServer = (ServerType)LookupConverter("EnumToIntConverter").ConvertBack(obj26.SelectedIndex, typeof(ServerType), null, null);
			}
		}
	}

	private const double TabStep = 40.0;

	private const double PreviewFrameWidth = 360.0;

	private const double DefaultWindowWidth = 1360.0;

	private const double DefaultWindowHeight = 768.0;

	private const double PreviewSwipeThreshold = 42.0;

	private const double PreviewAnimationMs = 360.0;

	private const double PreviewInitialFadeMs = 480.0;

	private const double PreviewInitialZoom = 1.08;

	private const float PreviewClipCornerRadius = 12f;

	private MainWindow? _mainWindow;

	private bool _initialized;

	private ImageSource? _displayedPreviewSource;

	private ImageSource? _displayedOriginalSource;

	private ImageSource? _pendingPreviewSource;

	private bool _isPreviewTransitioning;

	private bool _isPreviewPointerPressed;

	private bool _isPreviewInViewport;

	private bool _entryFadePending;

	private int _previewDirection = 1;

	private int _previewTransitionId;

	private Storyboard? _initialFadeStoryboard;

	private Storyboard? _previewTransitionStoryboard;

	private DispatcherTimer? _entryFadeTimer;

	private DispatcherTimer? _previewTransitionTimer;

	private DispatcherTimer? _previewSyncTimer;

	private DispatcherTimer? _uiHeartbeatTimer;

	private long _lastUiHeartbeat;

	private long _previewSourceSetTick;

	private bool _uiFrameHookAttached;

	private bool _previewFirstFrameSeen;

	private Point _previewPointerPressedPoint;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PreviewHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PreviewViewport;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button PreviousImageButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button NextImageButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PreviewCurrentLayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PreviewIncomingLayer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform PreviewIncomingTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PreviewIncomingImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PreviewIncomingPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform PreviewIncomingScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ImageBrush PreviewIncomingBrush;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform PreviewCurrentTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PreviewCurrentImage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid PreviewCurrentPlaceholder;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform PreviewCurrentScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ImageBrush PreviewCurrentBrush;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border TabSelectionIndicator;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel TabButtonPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button OfficialTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RandomTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BingTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button CustomTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button SlideshowTabButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform TabSelectionTransform;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IImageSourcePanel_Bindings Bindings;

	public ImageSourceViewModel ViewModel { get; }

	public ImageSourcePanel()
	{
		ViewModel = App.GetService<ImageSourceViewModel>();
		base.DataContext = ViewModel;
		InitializeComponent();
		PreviewCurrentBrush.ImageOpened += delegate
		{
		};
		PreviewCurrentBrush.ImageFailed += delegate
		{
			SetPreviewPlaceholder(PreviewCurrentImage, isVisible: true);
		};
		PreviewIncomingBrush.ImageOpened += delegate
		{
		};
		PreviewIncomingBrush.ImageFailed += delegate
		{
			SetPreviewPlaceholder(PreviewIncomingImage, isVisible: true);
		};
	}

	private void Panel_Loaded(object sender, RoutedEventArgs e)
	{
		if (_mainWindow != null)
		{
			_mainWindow.GlobalBackgroundApplied -= OnGlobalBackgroundApplied;
			_mainWindow.GlobalBackgroundImageAvailable -= OnGlobalBackgroundImageAvailable;
			_mainWindow.SizeChanged -= OnMainWindowSizeChanged;
		}
		if (App.MainWindow is MainWindow mainWindow)
		{
			_mainWindow = mainWindow;
			_mainWindow.GlobalBackgroundApplied += OnGlobalBackgroundApplied;
			_mainWindow.GlobalBackgroundImageAvailable += OnGlobalBackgroundImageAvailable;
			_mainWindow.SizeChanged += OnMainWindowSizeChanged;
		}
		UpdatePreviewFrameSize();
		ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
		ViewModel.PropertyChanged += OnViewModelPropertyChanged;
		ShowPreview(_mainWindow?.CurrentGlobalBackground, forceEntrance: true);
		UpdateTabSelection(ViewModel.SelectedTab, animate: false);
		if ((object)_previewSyncTimer == null)
		{
			_previewSyncTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(250.0)
			};
		}
		_previewSyncTimer.Tick -= OnPreviewSyncTimerTick;
		_previewSyncTimer.Tick += OnPreviewSyncTimerTick;
		_previewSyncTimer.Start();
		if ((object)_uiHeartbeatTimer == null)
		{
			_uiHeartbeatTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(250.0)
			};
		}
		_uiHeartbeatTimer.Tick -= OnUiHeartbeatTick;
		_uiHeartbeatTimer.Tick += OnUiHeartbeatTick;
		_lastUiHeartbeat = Environment.TickCount64;
		_uiHeartbeatTimer.Start();
		if (_initialized)
		{
			return;
		}
		_initialized = true;
		base.DispatcherQueue.TryEnqueue(async delegate
		{
			try
			{
				await InitializePanelAsync();
			}
			catch (Exception)
			{
			}
		});
	}

	private void OnPreviewSyncTimerTick(object? sender, object e)
	{
		if ((ViewModel.SelectedTab != ImageSourceTab.Custom || ViewModel.HasCustomBackground) && (ViewModel.SelectedTab != ImageSourceTab.Slideshow || ViewModel.HasSlideshowFolder))
		{
			BackgroundRenderResult backgroundRenderResult = _mainWindow?.CurrentGlobalBackground;
			if (backgroundRenderResult?.ImageSource != null && (object)backgroundRenderResult.ImageSource != _displayedOriginalSource)
			{
				ShowPreview(backgroundRenderResult);
			}
		}
	}

	private async Task InitializePanelAsync()
	{
		await ViewModel.InitializeAsync();
		if (base.IsLoaded)
		{
			UpdateTabSelection(ViewModel.SelectedTab, animate: false);
			bool num = ViewModel.SelectedTab == ImageSourceTab.Custom && !ViewModel.HasCustomBackground;
			bool flag = ViewModel.SelectedTab == ImageSourceTab.Slideshow && !ViewModel.HasSlideshowFolder;
			if (num || flag)
			{
				ShowFallback();
			}
			else if (_displayedPreviewSource == null)
			{
				ShowPreview(_mainWindow?.CurrentGlobalBackground);
			}
		}
	}

	private void Panel_Unloaded(object sender, RoutedEventArgs e)
	{
		_isPreviewInViewport = false;
		_previewSyncTimer?.Stop();
		_uiHeartbeatTimer?.Stop();
		_entryFadeTimer?.Stop();
		if (_mainWindow != null)
		{
			_mainWindow.GlobalBackgroundImageAvailable -= OnGlobalBackgroundImageAvailable;
		}
		ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
		if (_mainWindow != null)
		{
			_mainWindow.GlobalBackgroundApplied -= OnGlobalBackgroundApplied;
			_mainWindow.SizeChanged -= OnMainWindowSizeChanged;
			_mainWindow = null;
		}
	}

	private void OnUiHeartbeatTick(object? sender, object e)
	{
		long tickCount = Environment.TickCount64;
		if (_lastUiHeartbeat > 0)
		{
			_ = tickCount - _lastUiHeartbeat;
			_ = 800;
		}
		_lastUiHeartbeat = tickCount;
	}

	private void OnMainWindowSizeChanged(object sender, WindowSizeChangedEventArgs args)
	{
		UpdatePreviewFrameSize(args.Size.Width, args.Size.Height);
	}

	private void UpdatePreviewFrameSize()
	{
		UpdatePreviewFrameSize(_mainWindow?.Width ?? 0.0, _mainWindow?.Height ?? 0.0);
	}

	private void UpdatePreviewFrameSize(double windowWidth, double windowHeight)
	{
		if (!double.IsFinite(windowWidth) || !double.IsFinite(windowHeight) || windowWidth <= 0.0 || windowHeight <= 0.0)
		{
			windowWidth = 1360.0;
			windowHeight = 768.0;
		}
		PreviewHost.Width = 360.0;
		PreviewHost.Height = Math.Round(360.0 * windowHeight / windowWidth);
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsPreviewFallback" && ViewModel.IsPreviewFallback)
		{
			ShowFallback();
		}
		else if (e.PropertyName == "SelectedTab")
		{
			UpdateTabSelection(ViewModel.SelectedTab, animate: false);
		}
	}

	private async void OnTabClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag } && Enum.TryParse<ImageSourceTab>(tag, ignoreCase: true, out var result))
		{
			UpdateTabSelection(result, animate: true);
			await ViewModel.SelectTabAsync(result);
		}
	}

	private void OnOpenOfficialBackgroundWindowClick(object sender, RoutedEventArgs e)
	{
		OfficialBackgroundWindow.ShowOrActivate();
	}

	private void OnPreviousClick(object sender, RoutedEventArgs e)
	{
		StepPreview(-1);
	}

	private void OnNextClick(object sender, RoutedEventArgs e)
	{
		StepPreview(1);
	}

	private void StepPreview(int direction)
	{
		_previewDirection = direction;
		IAsyncRelayCommand asyncRelayCommand = ((direction < 0) ? ViewModel.PreviousCommand : ViewModel.NextCommand);
		if (asyncRelayCommand.CanExecute(null))
		{
			asyncRelayCommand.Execute(null);
		}
	}

	private void OnGlobalBackgroundImageAvailable(ImageSource source)
	{
		if (!base.DispatcherQueue.HasThreadAccess)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				ShowImage(source);
			});
		}
		else
		{
			ShowImage(source);
		}
	}

	private void OnGlobalBackgroundApplied(BackgroundRenderResult result)
	{
		if (!base.DispatcherQueue.HasThreadAccess)
		{
			base.DispatcherQueue.TryEnqueue(delegate
			{
				ApplyBackgroundResult(result);
			});
		}
		else
		{
			ApplyBackgroundResult(result);
		}
	}

	private void ApplyBackgroundResult(BackgroundRenderResult result)
	{
		ViewModel.ApplyBackgroundResult(result);
		if (ViewModel.SelectedTab == ImageSourceTab.Custom && !ViewModel.HasCustomBackground)
		{
			ShowFallback();
		}
		else if (ViewModel.SelectedTab == ImageSourceTab.Slideshow && !ViewModel.HasSlideshowFolder)
		{
			ShowFallback();
		}
		else
		{
			ShowPreview(result);
		}
	}

	private void ShowPreview(BackgroundRenderResult? result, bool forceEntrance = false)
	{
		if (result == null || result.IsFallback || result.ImageSource == null)
		{
			ShowFallback();
		}
		else
		{
			ShowImage(result.ImageSource, forceEntrance);
		}
	}

	private void ShowFallback()
	{
		_displayedPreviewSource = null;
		_displayedOriginalSource = null;
		_pendingPreviewSource = null;
		_entryFadePending = false;
		_entryFadeTimer?.Stop();
		_entryFadeTimer = null;
		_isPreviewTransitioning = false;
		_previewTransitionId++;
		_previewTransitionTimer?.Stop();
		_previewTransitionTimer = null;
		try
		{
			_initialFadeStoryboard?.Stop();
			_previewTransitionStoryboard?.Stop();
		}
		catch
		{
		}
		_initialFadeStoryboard = null;
		_previewTransitionStoryboard = null;
		PreviewCurrentBrush.ImageSource = null;
		PreviewIncomingBrush.ImageSource = null;
		ResetPreviewLayers();
		PreviewCurrentLayer.Opacity = 1.0;
		PreviewIncomingLayer.Opacity = 0.0;
		PreviewCurrentPlaceholder.Visibility = Visibility.Visible;
		PreviewIncomingPlaceholder.Visibility = Visibility.Visible;
	}

	private void ShowImage(ImageSource source, bool forceEntrance = false)
	{
		if (!forceEntrance && (object)_displayedOriginalSource == source && PreviewCurrentBrush.ImageSource != null)
		{
			return;
		}
		if (_isPreviewTransitioning)
		{
			_pendingPreviewSource = source;
			return;
		}
		ImageSource source2 = CreatePreviewSource(source);
		_displayedOriginalSource = source;
		if (_displayedPreviewSource == null || PreviewCurrentBrush.ImageSource == null || forceEntrance || !_isPreviewInViewport)
		{
			ShowInitialPreview(source2);
		}
		else
		{
			StartPreviewTransition(source2, _previewDirection);
		}
	}

	private static ImageSource CreatePreviewSource(ImageSource source)
	{
		_ = Environment.TickCount64;
		try
		{
			return BackgroundImageLoader.CreatePreviewThumbnail(source, 640);
		}
		catch (Exception)
		{
			return source;
		}
	}

	private static string Describe(ImageSource? source)
	{
		if (source is WriteableBitmap writeableBitmap)
		{
			return $"{writeableBitmap.PixelWidth}x{writeableBitmap.PixelHeight}";
		}
		return source?.GetType().Name ?? "null";
	}

	private void ShowInitialPreview(ImageSource source)
	{
		_displayedPreviewSource = source;
		_pendingPreviewSource = null;
		ResetPreviewLayers();
		PreviewCurrentLayer.Opacity = 0.6;
		PreviewCurrentScale.ScaleX = 1.08;
		PreviewCurrentScale.ScaleY = 1.08;
		SetPreviewImage(PreviewCurrentImage, source);
		_entryFadePending = true;
		_entryFadeTimer?.Stop();
		DispatcherTimer timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(180.0)
		};
		timer.Tick += delegate
		{
			timer.Stop();
			TryStartEntryFade();
		};
		_entryFadeTimer = timer;
		timer.Start();
	}

	private void TryStartEntryFade()
	{
		if (_entryFadePending)
		{
			_entryFadePending = false;
			_entryFadeTimer?.Stop();
			FadeInInitialPreview();
		}
	}

	private void FadeInInitialPreview()
	{
		PreviewIncomingLayer.Opacity = 0.0;
		PreviewCurrentLayer.Opacity = 0.6;
		PreviewCurrentScale.ScaleX = 1.08;
		PreviewCurrentScale.ScaleY = 1.08;
		Storyboard storyboard = new Storyboard();
		CubicEase easing = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		Duration duration = new Duration(TimeSpan.FromMilliseconds(480.0));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentLayer, "Opacity", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentScale, "ScaleX", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentScale, "ScaleY", 1.0, duration, easing));
		try
		{
			_initialFadeStoryboard?.Stop();
		}
		catch
		{
		}
		_initialFadeStoryboard = storyboard;
		storyboard.Completed += delegate
		{
		};
		storyboard.Begin();
	}

	private void PreviewHost_EffectiveViewportChanged(FrameworkElement sender, EffectiveViewportChangedEventArgs args)
	{
		_ = _isPreviewInViewport;
		_isPreviewInViewport = args.EffectiveViewport.Width > 0.0 && args.EffectiveViewport.Height > 0.0;
		_ = _isPreviewInViewport;
		if (_isPreviewInViewport && _entryFadePending)
		{
			TryStartEntryFade();
		}
	}

	private bool IsPreviewVisibleInWindow()
	{
		try
		{
			if (base.XamlRoot == null || PreviewHost.ActualWidth <= 0.0 || PreviewHost.ActualHeight <= 0.0)
			{
				return false;
			}
			Rect rect = PreviewHost.TransformToVisual(null).TransformBounds(new Rect(0.0, 0.0, PreviewHost.ActualWidth, PreviewHost.ActualHeight));
			Size size = base.XamlRoot.Size;
			return rect.Bottom > 0.0 && rect.Top < size.Height && rect.Right > 0.0 && rect.Left < size.Width;
		}
		catch
		{
			return false;
		}
	}

	private void StartPreviewTransition(ImageSource source, int direction)
	{
		try
		{
			_initialFadeStoryboard?.Stop();
		}
		catch
		{
		}
		_initialFadeStoryboard = null;
		_entryFadePending = false;
		_entryFadeTimer?.Stop();
		double num = Math.Max(PreviewViewport.ActualWidth, 1.0) * 0.18 * (double)direction;
		SetPreviewImage(PreviewIncomingImage, source);
		PreviewIncomingTranslate.X = num;
		PreviewIncomingLayer.Opacity = 0.0;
		PreviewIncomingScale.ScaleX = 1.015;
		PreviewIncomingScale.ScaleY = 1.015;
		PreviewCurrentTranslate.X = 0.0;
		PreviewCurrentLayer.Opacity = 1.0;
		PreviewCurrentScale.ScaleX = 1.0;
		PreviewCurrentScale.ScaleY = 1.0;
		Storyboard storyboard = new Storyboard();
		SineEase easing = new SineEase
		{
			EasingMode = EasingMode.EaseInOut
		};
		Duration duration = new Duration(TimeSpan.FromMilliseconds(360.0));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentTranslate, "X", 0.0 - num, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentLayer, "Opacity", 0.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentScale, "ScaleX", 0.985, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewCurrentScale, "ScaleY", 0.985, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewIncomingTranslate, "X", 0.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewIncomingLayer, "Opacity", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewIncomingScale, "ScaleX", 1.0, duration, easing));
		storyboard.Children.Add(CreateDoubleAnimation(PreviewIncomingScale, "ScaleY", 1.0, duration, easing));
		_isPreviewTransitioning = true;
		int transitionId = ++_previewTransitionId;
		storyboard.Completed += delegate
		{
			CompletePreviewTransition(source, transitionId);
		};
		try
		{
			_previewTransitionStoryboard?.Stop();
		}
		catch
		{
		}
		_previewTransitionStoryboard = storyboard;
		storyboard.Begin();
		_previewTransitionTimer?.Stop();
		DispatcherTimer timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(560.0)
		};
		timer.Tick += delegate
		{
			timer.Stop();
			CompletePreviewTransition(source, transitionId);
		};
		_previewTransitionTimer = timer;
		timer.Start();
	}

	private void CompletePreviewTransition(ImageSource source, int transitionId)
	{
		if (_isPreviewTransitioning && transitionId == _previewTransitionId)
		{
			_previewTransitionTimer?.Stop();
			_previewTransitionTimer = null;
			try
			{
				_previewTransitionStoryboard?.Stop();
			}
			catch
			{
			}
			_previewTransitionStoryboard = null;
			SwapPreviewLayers(source);
			MakeCurrentPreviewVisible();
			_isPreviewTransitioning = false;
			if (_pendingPreviewSource != null && (object)_pendingPreviewSource != _displayedOriginalSource)
			{
				ImageSource pendingPreviewSource = _pendingPreviewSource;
				_pendingPreviewSource = null;
				ShowImage(pendingPreviewSource);
			}
			else
			{
				_pendingPreviewSource = null;
			}
		}
	}

	private void SwapPreviewLayers(ImageSource displayedSource)
	{
		PreviewCurrentBrush.ImageSource = PreviewIncomingBrush.ImageSource;
		PreviewCurrentPlaceholder.Visibility = PreviewIncomingPlaceholder.Visibility;
		_displayedPreviewSource = displayedSource;
		ResetPreviewLayers();
	}

	private void ResetPreviewLayers()
	{
		PreviewCurrentTranslate.X = 0.0;
		PreviewIncomingTranslate.X = 0.0;
		PreviewCurrentLayer.Opacity = 1.0;
		PreviewIncomingLayer.Opacity = 0.0;
		PreviewCurrentScale.ScaleX = 1.0;
		PreviewCurrentScale.ScaleY = 1.0;
		PreviewIncomingScale.ScaleX = 1.0;
		PreviewIncomingScale.ScaleY = 1.0;
	}

	private void MakeCurrentPreviewVisible()
	{
		PreviewHost.Visibility = Visibility.Visible;
		PreviewCurrentLayer.Visibility = Visibility.Visible;
		PreviewCurrentLayer.Opacity = 1.0;
		PreviewCurrentImage.Visibility = Visibility.Visible;
		PreviewCurrentImage.Opacity = 1.0;
		PreviewCurrentScale.ScaleX = 1.0;
		PreviewCurrentScale.ScaleY = 1.0;
		PreviewCurrentTranslate.X = 0.0;
		PreviewCurrentPlaceholder.Visibility = Visibility.Collapsed;
		PreviewIncomingLayer.Opacity = 0.0;
		PreviewIncomingPlaceholder.Visibility = Visibility.Collapsed;
		ForcePreviewRender("MakeCurrentPreviewVisible");
	}

	private void SetPreviewImage(Border imageControl, ImageSource? source)
	{
		(((object)imageControl == PreviewCurrentImage) ? PreviewCurrentBrush : PreviewIncomingBrush).ImageSource = source;
		SetPreviewPlaceholder(imageControl, source == null);
		if (!(source == null))
		{
			HookFirstFrame(imageControl.Name);
			ForcePreviewRender(imageControl.Name);
		}
	}

	private void ForcePreviewRender(string reason)
	{
		try
		{
			PreviewCurrentImage.InvalidateMeasure();
			PreviewIncomingImage.InvalidateMeasure();
			PreviewHost.InvalidateMeasure();
			PreviewHost.InvalidateArrange();
			PreviewHost.UpdateLayout();
		}
		catch (Exception)
		{
		}
	}

	private void HookFirstFrame(string imageName)
	{
		if (!_uiFrameHookAttached)
		{
			_uiFrameHookAttached = true;
			_previewSourceSetTick = Environment.TickCount64;
			CompositionTarget.Rendering += OnFirstFrameRendering;
		}
		void OnFirstFrameRendering(object? sender, object e)
		{
			CompositionTarget.Rendering -= OnFirstFrameRendering;
			_uiFrameHookAttached = false;
			_previewFirstFrameSeen = true;
		}
	}

	private void SetPreviewPlaceholder(Border imageControl, bool isVisible)
	{
		(((object)imageControl == PreviewCurrentImage) ? PreviewCurrentPlaceholder : PreviewIncomingPlaceholder).Visibility = ((!isVisible) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void PreviewHost_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		AnimateArrowsOpacity(1.0);
	}

	private void PreviewHost_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		AnimateArrowsOpacity(0.0);
	}

	private void PreviewViewport_PointerPressed(object sender, PointerRoutedEventArgs e)
	{
		_isPreviewPointerPressed = true;
		_previewPointerPressedPoint = e.GetCurrentPoint(PreviewViewport).Position;
		PreviewViewport.CapturePointer(e.Pointer);
	}

	private void PreviewViewport_PointerReleased(object sender, PointerRoutedEventArgs e)
	{
		if (_isPreviewPointerPressed)
		{
			double num = e.GetCurrentPoint(PreviewViewport).Position.X - _previewPointerPressedPoint.X;
			_isPreviewPointerPressed = false;
			PreviewViewport.ReleasePointerCapture(e.Pointer);
			if (!(Math.Abs(num) < 42.0))
			{
				StepPreview((num < 0.0) ? 1 : (-1));
			}
		}
	}

	private void PreviewViewport_PointerCanceled(object sender, PointerRoutedEventArgs e)
	{
		_isPreviewPointerPressed = false;
	}

	private void AnimateArrowsOpacity(double toOpacity)
	{
		if (!(PreviousImageButton == null) && !(NextImageButton == null))
		{
			Duration duration = new Duration(TimeSpan.FromMilliseconds(200.0));
			Storyboard storyboard = new Storyboard();
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				To = toOpacity,
				Duration = duration,
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation, PreviousImageButton);
			Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
			storyboard.Children.Add(doubleAnimation);
			DoubleAnimation doubleAnimation2 = new DoubleAnimation
			{
				To = toOpacity,
				Duration = duration,
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation2, NextImageButton);
			Storyboard.SetTargetProperty(doubleAnimation2, "Opacity");
			storyboard.Children.Add(doubleAnimation2);
			PreviousImageButton.IsHitTestVisible = toOpacity > 0.0;
			NextImageButton.IsHitTestVisible = toOpacity > 0.0;
			storyboard.Begin();
		}
	}

	private void UpdateTabSelection(ImageSourceTab tab, bool animate)
	{
		double num = (double)Math.Clamp((int)tab, 0, TabButtonPanel.Children.Count - 1) * 40.0;
		if (animate)
		{
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = TabSelectionTransform.Y,
				To = num,
				Duration = new Duration(TimeSpan.FromMilliseconds(240.0)),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				},
				EnableDependentAnimation = true
			};
			Storyboard.SetTarget(doubleAnimation, TabSelectionTransform);
			Storyboard.SetTargetProperty(doubleAnimation, "Y");
			Storyboard storyboard = new Storyboard();
			storyboard.Children.Add(doubleAnimation);
			storyboard.Begin();
		}
		else
		{
			TabSelectionTransform.Y = num;
		}
		for (int i = 0; i < TabButtonPanel.Children.Count; i++)
		{
			if (TabButtonPanel.Children[i] is Button { Content: FrameworkElement content })
			{
				content.Opacity = ((i == (int)tab) ? 1.0 : 0.55);
			}
		}
	}

	private void PreviewHost_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (_entryFadePending)
		{
			TryStartEntryFade();
		}
	}

	private static DoubleAnimation CreateDoubleAnimation(DependencyObject target, string property, double to, Duration duration, EasingFunctionBase easing)
	{
		DoubleAnimation obj = new DoubleAnimation
		{
			To = to,
			Duration = duration,
			EasingFunction = easing,
			EnableDependentAnimation = true
		};
		Storyboard.SetTarget(obj, target);
		Storyboard.SetTargetProperty(obj, property);
		return obj;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Controls/ImageSourcePanel.xaml");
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
		{
			UserControl userControl = target.As<UserControl>();
			userControl.Loaded += Panel_Loaded;
			userControl.Unloaded += Panel_Unloaded;
			break;
		}
		case 2:
			PreviewHost = target.As<Grid>();
			PreviewHost.EffectiveViewportChanged += PreviewHost_EffectiveViewportChanged;
			PreviewHost.PointerEntered += PreviewHost_PointerEntered;
			PreviewHost.PointerExited += PreviewHost_PointerExited;
			PreviewHost.SizeChanged += PreviewHost_SizeChanged;
			break;
		case 27:
			target.As<Button>().Click += OnOpenOfficialBackgroundWindowClick;
			break;
		case 28:
			PreviewViewport = target.As<Grid>();
			PreviewViewport.PointerCanceled += PreviewViewport_PointerCanceled;
			PreviewViewport.PointerExited += PreviewViewport_PointerCanceled;
			PreviewViewport.PointerPressed += PreviewViewport_PointerPressed;
			PreviewViewport.PointerReleased += PreviewViewport_PointerReleased;
			break;
		case 29:
			PreviousImageButton = target.As<Button>();
			PreviousImageButton.Click += OnPreviousClick;
			break;
		case 30:
			NextImageButton = target.As<Button>();
			NextImageButton.Click += OnNextClick;
			break;
		case 31:
			PreviewCurrentLayer = target.As<Grid>();
			break;
		case 32:
			PreviewIncomingLayer = target.As<Grid>();
			break;
		case 33:
			PreviewIncomingTranslate = target.As<TranslateTransform>();
			break;
		case 34:
			PreviewIncomingImage = target.As<Border>();
			break;
		case 35:
			PreviewIncomingPlaceholder = target.As<Grid>();
			break;
		case 37:
			PreviewIncomingScale = target.As<ScaleTransform>();
			break;
		case 38:
			PreviewIncomingBrush = target.As<ImageBrush>();
			break;
		case 39:
			PreviewCurrentTranslate = target.As<TranslateTransform>();
			break;
		case 40:
			PreviewCurrentImage = target.As<Border>();
			break;
		case 41:
			PreviewCurrentPlaceholder = target.As<Grid>();
			break;
		case 43:
			PreviewCurrentScale = target.As<ScaleTransform>();
			break;
		case 44:
			PreviewCurrentBrush = target.As<ImageBrush>();
			break;
		case 45:
			target.As<Button>().Click += OnNextClick;
			break;
		case 48:
			TabSelectionIndicator = target.As<Border>();
			break;
		case 49:
			TabButtonPanel = target.As<StackPanel>();
			break;
		case 50:
			OfficialTabButton = target.As<Button>();
			OfficialTabButton.Click += OnTabClick;
			break;
		case 51:
			RandomTabButton = target.As<Button>();
			RandomTabButton.Click += OnTabClick;
			break;
		case 52:
			BingTabButton = target.As<Button>();
			BingTabButton.Click += OnTabClick;
			break;
		case 53:
			CustomTabButton = target.As<Button>();
			CustomTabButton.Click += OnTabClick;
			break;
		case 54:
			SlideshowTabButton = target.As<Button>();
			SlideshowTabButton.Click += OnTabClick;
			break;
		case 55:
			TabSelectionTransform = target.As<TranslateTransform>();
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
			ImageSourcePanel_obj1_Bindings imageSourcePanel_obj1_Bindings = new ImageSourcePanel_obj1_Bindings();
			result = imageSourcePanel_obj1_Bindings;
			imageSourcePanel_obj1_Bindings.SetDataRoot(this);
			imageSourcePanel_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = imageSourcePanel_obj1_Bindings;
			obj.Loading += imageSourcePanel_obj1_Bindings.Loading;
		}
		return result;
	}
}
