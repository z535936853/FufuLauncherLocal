using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Data.Entities;
using FufuLauncher.Data.Repositories;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.Services.Yae;
using Microsoft.Data.Sqlite;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.Foundation;
using Windows.Storage.Pickers;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Views_AchievementWindowWinRTTypeDetails))]
public sealed class AchievementWindow : Window, INotifyPropertyChanged, IComponentConnector
{
	private class ImportStats
	{
		public int TotalScanned { get; set; }

		public int SkippedIncomplete { get; set; }

		public int UpdatedCount { get; set; }

		public int AlreadyDone { get; set; }

		public int FailedCount { get; set; }

		public List<string> Errors { get; set; } = new List<string>();

		public List<AchievementUpdateData> PendingUpdates { get; set; } = new List<AchievementUpdateData>();
	}

	private class AchievementUpdateData
	{
		public AchievementItem Item { get; set; }

		public bool ShouldComplete { get; set; }

		public int Current { get; set; }

		public int Max { get; set; }
	}

	private class UiafInfo
	{
		[JsonPropertyName("export_app")]
		public string ExportApp { get; set; } = "FufuLauncher";

		[JsonPropertyName("export_app_version")]
		public string ExportAppVersion { get; set; } = "1.0.0";

		[JsonPropertyName("uiaf_version")]
		public string UiafVersion { get; set; } = "v1.1";

		[JsonPropertyName("export_timestamp")]
		public long ExportTimestamp { get; set; }
	}

	private class UiafItem
	{
		[JsonPropertyName("id")]
		public int Id { get; set; }

		[JsonPropertyName("current")]
		public int Current { get; set; }

		[JsonPropertyName("status")]
		public int Status { get; set; }

		[JsonPropertyName("timestamp")]
		public long Timestamp { get; set; }
	}

	private class UiafData
	{
		[JsonPropertyName("info")]
		public UiafInfo Info { get; set; } = new UiafInfo();

		[JsonPropertyName("list")]
		public List<UiafItem> List { get; set; } = new List<UiafItem>();
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IAchievementWindow_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IAchievementWindow_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_UIElement_Visibility(UIElement obj, Visibility value)
		{
			obj.Visibility = value;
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

		public static void Set_Microsoft_UI_Xaml_Controls_AutoSuggestBox_Text(AutoSuggestBox obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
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

		public static void Set_Microsoft_UI_Xaml_UIElement_Opacity(UIElement obj, double value)
		{
			obj.Opacity = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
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
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AchievementWindow_obj3_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAchievementWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AchievementWindow_obj3_BindingsTracking
		{
			private WeakReference<AchievementWindow_obj3_Bindings> weakRefToBindingObj;

			public AchievementWindow_obj3_BindingsTracking(AchievementWindow_obj3_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AchievementWindow_obj3_Bindings>(obj);
			}

			public AchievementWindow_obj3_Bindings TryGetBindingObject()
			{
				AchievementWindow_obj3_Bindings target = null;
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
				AchievementWindow_obj3_Bindings achievementWindow_obj3_Bindings = TryGetBindingObject();
				if (achievementWindow_obj3_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementItem achievementItem = sender as AchievementItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_Opacity(achievementItem.Opacity, 1073741824);
						achievementWindow_obj3_Bindings.Update_IsCompleted(achievementItem.IsCompleted, 1073741824);
						achievementWindow_obj3_Bindings.Update_CompletionTimeVisibility(achievementItem.CompletionTimeVisibility, 1073741824);
						achievementWindow_obj3_Bindings.Update_CompletionTimeText(achievementItem.CompletionTimeText, 1073741824);
						achievementWindow_obj3_Bindings.Update_ProgressVisibility(achievementItem.ProgressVisibility, 1073741824);
						achievementWindow_obj3_Bindings.Update_ProgressText(achievementItem.ProgressText, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "Opacity":
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_Opacity(achievementItem.Opacity, 1073741824);
					}
					break;
				case "IsCompleted":
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_IsCompleted(achievementItem.IsCompleted, 1073741824);
					}
					break;
				case "CompletionTimeVisibility":
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_CompletionTimeVisibility(achievementItem.CompletionTimeVisibility, 1073741824);
					}
					break;
				case "CompletionTimeText":
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_CompletionTimeText(achievementItem.CompletionTimeText, 1073741824);
					}
					break;
				case "ProgressVisibility":
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_ProgressVisibility(achievementItem.ProgressVisibility, 1073741824);
					}
					break;
				case "ProgressText":
					if (achievementItem != null)
					{
						achievementWindow_obj3_Bindings.Update_ProgressText(achievementItem.ProgressText, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(AchievementItem obj)
			{
				AchievementWindow_obj3_Bindings achievementWindow_obj3_Bindings = TryGetBindingObject();
				if (achievementWindow_obj3_Bindings != null)
				{
					if (achievementWindow_obj3_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)achievementWindow_obj3_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						achievementWindow_obj3_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_6(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_6_IsChecked();
				});
			}
		}

		private AchievementItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj3;

		private Image obj4;

		private CheckBox obj6;

		private TextBlock obj7;

		private StackPanel obj8;

		private TextBlock obj9;

		private TextBlock obj10;

		private Border obj11;

		private TextBlock obj12;

		private TextBlock obj13;

		private Image obj14;

		private TextBlock obj15;

		private AchievementWindow_obj3_BindingsTracking bindingsTracking;

		public AchievementWindow_obj3_Bindings()
		{
			bindingsTracking = new AchievementWindow_obj3_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = new WeakReference(target.As<Grid>());
				break;
			case 4:
				obj4 = target.As<Image>();
				break;
			case 6:
				obj6 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_6(obj6);
				break;
			case 7:
				obj7 = target.As<TextBlock>();
				break;
			case 8:
				obj8 = target.As<StackPanel>();
				break;
			case 9:
				obj9 = target.As<TextBlock>();
				break;
			case 10:
				obj10 = target.As<TextBlock>();
				break;
			case 11:
				obj11 = target.As<Border>();
				break;
			case 12:
				obj12 = target.As<TextBlock>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<Image>();
				break;
			case 15:
				obj15 = target.As<TextBlock>();
				break;
			case 5:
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
					Grid grid = obj3.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<AchievementItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<AchievementItem>();
				return true;
			}
			return false;
		}

		private void Update_(AchievementItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_Opacity(obj.Opacity, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_SafeItemIconUrl(obj.SafeItemIconUrl, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_IsCompleted(obj.IsCompleted, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Description(obj.Description, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_CompletionTimeVisibility(obj.CompletionTimeVisibility, phase);
					Update_CompletionTimeText(obj.CompletionTimeText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ProgressVisibility(obj.ProgressVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Version(obj.Version, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ProgressText(obj.ProgressText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_SafePrimogemUrl(obj.SafePrimogemUrl, phase);
					Update_RewardCount(obj.RewardCount, phase);
				}
			}
		}

		private void Update_Opacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj3.Target as Grid != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj3.Target as Grid, obj);
			}
		}

		private void Update_SafeItemIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj4, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_IsCompleted(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj6, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj7, obj, null);
			}
		}

		private void Update_CompletionTimeVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj8, obj);
			}
		}

		private void Update_CompletionTimeText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj9, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj10, obj, null);
			}
		}

		private void Update_ProgressVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, obj);
			}
		}

		private void Update_Version(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj12, obj, null);
			}
		}

		private void Update_ProgressText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_SafePrimogemUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj14, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_RewardCount(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj15, obj, null);
			}
		}

		private void UpdateTwoWay_6_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsCompleted = obj6.IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AchievementWindow_obj47_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAchievementWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AchievementWindow_obj47_BindingsTracking
		{
			private WeakReference<AchievementWindow_obj47_Bindings> weakRefToBindingObj;

			public AchievementWindow_obj47_BindingsTracking(AchievementWindow_obj47_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AchievementWindow_obj47_Bindings>(obj);
			}

			public AchievementWindow_obj47_Bindings TryGetBindingObject()
			{
				AchievementWindow_obj47_Bindings target = null;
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
				AchievementWindow_obj47_Bindings achievementWindow_obj47_Bindings = TryGetBindingObject();
				if (achievementWindow_obj47_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementItem achievementItem = sender as AchievementItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementItem != null)
					{
						achievementWindow_obj47_Bindings.Update_Opacity(achievementItem.Opacity, 1073741824);
						achievementWindow_obj47_Bindings.Update_IsCompleted(achievementItem.IsCompleted, 1073741824);
						achievementWindow_obj47_Bindings.Update_CompletionTimeVisibility(achievementItem.CompletionTimeVisibility, 1073741824);
						achievementWindow_obj47_Bindings.Update_CompletionTimeText(achievementItem.CompletionTimeText, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "Opacity":
					if (achievementItem != null)
					{
						achievementWindow_obj47_Bindings.Update_Opacity(achievementItem.Opacity, 1073741824);
					}
					break;
				case "IsCompleted":
					if (achievementItem != null)
					{
						achievementWindow_obj47_Bindings.Update_IsCompleted(achievementItem.IsCompleted, 1073741824);
					}
					break;
				case "CompletionTimeVisibility":
					if (achievementItem != null)
					{
						achievementWindow_obj47_Bindings.Update_CompletionTimeVisibility(achievementItem.CompletionTimeVisibility, 1073741824);
					}
					break;
				case "CompletionTimeText":
					if (achievementItem != null)
					{
						achievementWindow_obj47_Bindings.Update_CompletionTimeText(achievementItem.CompletionTimeText, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(AchievementItem obj)
			{
				AchievementWindow_obj47_Bindings achievementWindow_obj47_Bindings = TryGetBindingObject();
				if (achievementWindow_obj47_Bindings != null)
				{
					if (achievementWindow_obj47_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)achievementWindow_obj47_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						achievementWindow_obj47_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_49(CheckBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_49_IsChecked();
				});
			}
		}

		private AchievementItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj47;

		private CheckBox obj49;

		private TextBlock obj50;

		private TextBlock obj51;

		private StackPanel obj52;

		private TextBlock obj53;

		private Image obj54;

		private TextBlock obj55;

		private AchievementWindow_obj47_BindingsTracking bindingsTracking;

		public AchievementWindow_obj47_Bindings()
		{
			bindingsTracking = new AchievementWindow_obj47_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 47:
				obj47 = new WeakReference(target.As<Grid>());
				break;
			case 49:
				obj49 = target.As<CheckBox>();
				bindingsTracking.RegisterTwoWayListener_49(obj49);
				break;
			case 50:
				obj50 = target.As<TextBlock>();
				break;
			case 51:
				obj51 = target.As<TextBlock>();
				break;
			case 52:
				obj52 = target.As<StackPanel>();
				break;
			case 53:
				obj53 = target.As<TextBlock>();
				break;
			case 54:
				obj54 = target.As<Image>();
				break;
			case 55:
				obj55 = target.As<TextBlock>();
				break;
			case 48:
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
					Grid grid = obj47.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<AchievementItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<AchievementItem>();
				return true;
			}
			return false;
		}

		private void Update_(AchievementItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_Opacity(obj.Opacity, phase);
					Update_IsCompleted(obj.IsCompleted, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Title(obj.Title, phase);
					Update_Description(obj.Description, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_CompletionTimeVisibility(obj.CompletionTimeVisibility, phase);
					Update_CompletionTimeText(obj.CompletionTimeText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_SafePrimogemUrl(obj.SafePrimogemUrl, phase);
					Update_RewardCount(obj.RewardCount, phase);
				}
			}
		}

		private void Update_Opacity(double obj, int phase)
		{
			if ((phase & -1073741823) != 0 && obj47.Target as Grid != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj47.Target as Grid, obj);
			}
		}

		private void Update_IsCompleted(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj49, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj50, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj51, obj, null);
			}
		}

		private void Update_CompletionTimeVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj52, obj);
			}
		}

		private void Update_CompletionTimeText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj53, obj, null);
			}
		}

		private void Update_SafePrimogemUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj54, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_RewardCount(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj55, obj, null);
			}
		}

		private void UpdateTwoWay_49_IsChecked()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.IsCompleted = obj49.IsChecked.Value;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AchievementWindow_obj36_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAchievementWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AchievementWindow_obj36_BindingsTracking
		{
			private WeakReference<AchievementWindow_obj36_Bindings> weakRefToBindingObj;

			private ObservableCollection<AchievementItem> cache_Children;

			public AchievementWindow_obj36_BindingsTracking(AchievementWindow_obj36_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AchievementWindow_obj36_Bindings>(obj);
			}

			public AchievementWindow_obj36_Bindings TryGetBindingObject()
			{
				AchievementWindow_obj36_Bindings target = null;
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
				UpdateChildListeners_Children(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				AchievementWindow_obj36_Bindings achievementWindow_obj36_Bindings = TryGetBindingObject();
				if (achievementWindow_obj36_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementItem achievementItem = sender as AchievementItem;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_SingleItemVisibility(achievementItem.SingleItemVisibility, 1073741824);
						achievementWindow_obj36_Bindings.Update_GroupVisibility(achievementItem.GroupVisibility, 1073741824);
						achievementWindow_obj36_Bindings.Update_GroupProgressText(achievementItem.GroupProgressText, 1073741824);
						achievementWindow_obj36_Bindings.Update_ProgressVisibility(achievementItem.ProgressVisibility, 1073741824);
						achievementWindow_obj36_Bindings.Update_ProgressText(achievementItem.ProgressText, 1073741824);
						achievementWindow_obj36_Bindings.Update_Children(achievementItem.Children, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "SingleItemVisibility":
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_SingleItemVisibility(achievementItem.SingleItemVisibility, 1073741824);
					}
					break;
				case "GroupVisibility":
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_GroupVisibility(achievementItem.GroupVisibility, 1073741824);
					}
					break;
				case "GroupProgressText":
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_GroupProgressText(achievementItem.GroupProgressText, 1073741824);
					}
					break;
				case "ProgressVisibility":
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_ProgressVisibility(achievementItem.ProgressVisibility, 1073741824);
					}
					break;
				case "ProgressText":
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_ProgressText(achievementItem.ProgressText, 1073741824);
					}
					break;
				case "Children":
					if (achievementItem != null)
					{
						achievementWindow_obj36_Bindings.Update_Children(achievementItem.Children, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(AchievementItem obj)
			{
				AchievementWindow_obj36_Bindings achievementWindow_obj36_Bindings = TryGetBindingObject();
				if (achievementWindow_obj36_Bindings != null)
				{
					if (achievementWindow_obj36_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)achievementWindow_obj36_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						achievementWindow_obj36_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void PropertyChanged_Children(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_Children(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_Children(ObservableCollection<AchievementItem> obj)
			{
				if (obj != cache_Children)
				{
					if (cache_Children != null)
					{
						((INotifyPropertyChanged)cache_Children).PropertyChanged -= PropertyChanged_Children;
						((INotifyCollectionChanged)cache_Children).CollectionChanged -= CollectionChanged_Children;
						cache_Children = null;
					}
					if (obj != null)
					{
						cache_Children = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_Children;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_Children;
					}
				}
			}
		}

		private AchievementItem dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj36;

		private ContentControl obj37;

		private Expander obj38;

		private Image obj39;

		private TextBlock obj40;

		private TextBlock obj41;

		private TextBlock obj42;

		private Run obj43;

		private Run obj44;

		private ItemsControl obj45;

		private AchievementWindow_obj36_BindingsTracking bindingsTracking;

		public AchievementWindow_obj36_Bindings()
		{
			bindingsTracking = new AchievementWindow_obj36_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 36:
				obj36 = new WeakReference(target.As<Grid>());
				break;
			case 37:
				obj37 = target.As<ContentControl>();
				break;
			case 38:
				obj38 = target.As<Expander>();
				break;
			case 39:
				obj39 = target.As<Image>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
				break;
			case 41:
				obj41 = target.As<TextBlock>();
				break;
			case 42:
				obj42 = target.As<TextBlock>();
				break;
			case 43:
				obj43 = target.As<Run>();
				break;
			case 44:
				obj44 = target.As<Run>();
				break;
			case 45:
				obj45 = target.As<ItemsControl>();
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
					Grid grid = obj36.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<AchievementItem>(), 1 << phase);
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
				dataRoot = newDataRoot.As<AchievementItem>();
				return true;
			}
			return false;
		}

		private void Update_(AchievementItem obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_SingleItemVisibility(obj.SingleItemVisibility, phase);
					Update_GroupVisibility(obj.GroupVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_SafeItemIconUrl(obj.SafeItemIconUrl, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_GroupProgressText(obj.GroupProgressText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Description(obj.Description, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ProgressVisibility(obj.ProgressVisibility, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Version(obj.Version, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ProgressText(obj.ProgressText, phase);
					Update_Children(obj.Children, phase);
				}
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj37, obj, null);
			}
		}

		private void Update_SingleItemVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj37, obj);
			}
		}

		private void Update_GroupVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj38, obj);
			}
		}

		private void Update_SafeItemIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj39, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_GroupProgressText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
			}
		}

		private void Update_ProgressVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj42, obj);
			}
		}

		private void Update_Version(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj43, obj, null);
			}
		}

		private void Update_ProgressText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj44, obj, null);
			}
		}

		private void Update_Children(ObservableCollection<AchievementItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_Children(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj45, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AchievementWindow_obj57_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAchievementWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AchievementWindow_obj57_BindingsTracking
		{
			private WeakReference<AchievementWindow_obj57_Bindings> weakRefToBindingObj;

			public AchievementWindow_obj57_BindingsTracking(AchievementWindow_obj57_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AchievementWindow_obj57_Bindings>(obj);
			}

			public AchievementWindow_obj57_Bindings TryGetBindingObject()
			{
				AchievementWindow_obj57_Bindings target = null;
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
				AchievementWindow_obj57_Bindings achievementWindow_obj57_Bindings = TryGetBindingObject();
				if (achievementWindow_obj57_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementCategory achievementCategory = sender as AchievementCategory;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementCategory != null)
					{
						achievementWindow_obj57_Bindings.Update_ProgressDisplay(achievementCategory.ProgressDisplay, 1073741824);
						achievementWindow_obj57_Bindings.Update_ProgressPercentText(achievementCategory.ProgressPercentText, 1073741824);
					}
				}
				else if (!(propertyName == "ProgressDisplay"))
				{
					if (propertyName == "ProgressPercentText" && achievementCategory != null)
					{
						achievementWindow_obj57_Bindings.Update_ProgressPercentText(achievementCategory.ProgressPercentText, 1073741824);
					}
				}
				else if (achievementCategory != null)
				{
					achievementWindow_obj57_Bindings.Update_ProgressDisplay(achievementCategory.ProgressDisplay, 1073741824);
				}
			}

			public void UpdateChildListeners_(AchievementCategory obj)
			{
				AchievementWindow_obj57_Bindings achievementWindow_obj57_Bindings = TryGetBindingObject();
				if (achievementWindow_obj57_Bindings != null)
				{
					if (achievementWindow_obj57_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)achievementWindow_obj57_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						achievementWindow_obj57_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private AchievementCategory dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj57;

		private Image obj58;

		private TextBlock obj59;

		private TextBlock obj60;

		private TextBlock obj61;

		private AchievementWindow_obj57_BindingsTracking bindingsTracking;

		public AchievementWindow_obj57_Bindings()
		{
			bindingsTracking = new AchievementWindow_obj57_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 57:
				obj57 = new WeakReference(target.As<Grid>());
				break;
			case 58:
				obj58 = target.As<Image>();
				break;
			case 59:
				obj59 = target.As<TextBlock>();
				break;
			case 60:
				obj60 = target.As<TextBlock>();
				break;
			case 61:
				obj61 = target.As<TextBlock>();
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
					Grid grid = obj57.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<AchievementCategory>(), 1 << phase);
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
				dataRoot = newDataRoot.As<AchievementCategory>();
				return true;
			}
			return false;
		}

		private void Update_(AchievementCategory obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_SafeIconUrl(obj.SafeIconUrl, phase);
					Update_Name(obj.Name, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ProgressDisplay(obj.ProgressDisplay, phase);
					Update_ProgressPercentText(obj.ProgressPercentText, phase);
				}
			}
		}

		private void Update_SafeIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj58, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj59, obj, null);
			}
		}

		private void Update_ProgressDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}

		private void Update_ProgressPercentText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj61, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AchievementWindow_obj64_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAchievementWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AchievementWindow_obj64_BindingsTracking
		{
			private WeakReference<AchievementWindow_obj64_Bindings> weakRefToBindingObj;

			public AchievementWindow_obj64_BindingsTracking(AchievementWindow_obj64_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AchievementWindow_obj64_Bindings>(obj);
			}

			public AchievementWindow_obj64_Bindings TryGetBindingObject()
			{
				AchievementWindow_obj64_Bindings target = null;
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
				AchievementWindow_obj64_Bindings achievementWindow_obj64_Bindings = TryGetBindingObject();
				if (achievementWindow_obj64_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementCategory achievementCategory = sender as AchievementCategory;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementCategory != null)
					{
						achievementWindow_obj64_Bindings.Update_ProgressPercent(achievementCategory.ProgressPercent, 1073741824);
						achievementWindow_obj64_Bindings.Update_ProgressDisplay(achievementCategory.ProgressDisplay, 1073741824);
						achievementWindow_obj64_Bindings.Update_ProgressPercentText(achievementCategory.ProgressPercentText, 1073741824);
					}
					return;
				}
				switch (propertyName)
				{
				case "ProgressPercent":
					if (achievementCategory != null)
					{
						achievementWindow_obj64_Bindings.Update_ProgressPercent(achievementCategory.ProgressPercent, 1073741824);
					}
					break;
				case "ProgressDisplay":
					if (achievementCategory != null)
					{
						achievementWindow_obj64_Bindings.Update_ProgressDisplay(achievementCategory.ProgressDisplay, 1073741824);
					}
					break;
				case "ProgressPercentText":
					if (achievementCategory != null)
					{
						achievementWindow_obj64_Bindings.Update_ProgressPercentText(achievementCategory.ProgressPercentText, 1073741824);
					}
					break;
				}
			}

			public void UpdateChildListeners_(AchievementCategory obj)
			{
				AchievementWindow_obj64_Bindings achievementWindow_obj64_Bindings = TryGetBindingObject();
				if (achievementWindow_obj64_Bindings != null)
				{
					if (achievementWindow_obj64_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)achievementWindow_obj64_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						achievementWindow_obj64_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private AchievementCategory dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj64;

		private Image obj65;

		private TextBlock obj66;

		private ProgressBar obj67;

		private TextBlock obj68;

		private TextBlock obj69;

		private AchievementWindow_obj64_BindingsTracking bindingsTracking;

		public AchievementWindow_obj64_Bindings()
		{
			bindingsTracking = new AchievementWindow_obj64_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 64:
				obj64 = new WeakReference(target.As<Grid>());
				break;
			case 65:
				obj65 = target.As<Image>();
				break;
			case 66:
				obj66 = target.As<TextBlock>();
				break;
			case 67:
				obj67 = target.As<ProgressBar>();
				break;
			case 68:
				obj68 = target.As<TextBlock>();
				break;
			case 69:
				obj69 = target.As<TextBlock>();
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
					Grid grid = obj64.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<AchievementCategory>(), 1 << phase);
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
				dataRoot = newDataRoot.As<AchievementCategory>();
				return true;
			}
			return false;
		}

		private void Update_(AchievementCategory obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_SafeIconUrl(obj.SafeIconUrl, phase);
					Update_Name(obj.Name, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ProgressPercent(obj.ProgressPercent, phase);
					Update_ProgressDisplay(obj.ProgressDisplay, phase);
					Update_ProgressPercentText(obj.ProgressPercentText, phase);
				}
			}
		}

		private void Update_SafeIconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj65, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj66, obj, null);
			}
		}

		private void Update_ProgressPercent(double obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj67, obj);
			}
		}

		private void Update_ProgressDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj68, obj, null);
			}
		}

		private void Update_ProgressPercentText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj69, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class AchievementWindow_obj1_Bindings : IComponentConnector, IAchievementWindow_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AchievementWindow_obj1_BindingsTracking
		{
			private WeakReference<AchievementWindow_obj1_Bindings> weakRefToBindingObj;

			private AchievementViewModel cache_ViewModel;

			private ObservableCollection<AchievementCategory> cache_ViewModel_Categories;

			private AchievementCategory cache_ViewModel_SelectedCategory;

			private ObservableCollection<AchievementItem> cache_ViewModel_FilteredAchievements;

			private ObservableCollection<string> cache_ViewModel_AvailableVersions;

			public AchievementWindow_obj1_BindingsTracking(AchievementWindow_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AchievementWindow_obj1_Bindings>(obj);
			}

			public AchievementWindow_obj1_Bindings TryGetBindingObject()
			{
				AchievementWindow_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel(null);
				UpdateChildListeners_ViewModel_Categories(null);
				UpdateChildListeners_ViewModel_SelectedCategory(null);
				UpdateChildListeners_ViewModel_FilteredAchievements(null);
				UpdateChildListeners_ViewModel_AvailableVersions(null);
			}

			public void PropertyChanged_(object sender, PropertyChangedEventArgs e)
			{
				AchievementWindow_obj1_Bindings achievementWindow_obj1_Bindings = TryGetBindingObject();
				if (achievementWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementWindow achievementWindow = sender as AchievementWindow;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementWindow != null)
					{
						achievementWindow_obj1_Bindings.Update_CurrentProfileName(achievementWindow.CurrentProfileName, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel(achievementWindow.ViewModel, 1073741824);
					}
				}
				else if (!(propertyName == "CurrentProfileName"))
				{
					if (propertyName == "ViewModel" && achievementWindow != null)
					{
						achievementWindow_obj1_Bindings.Update_ViewModel(achievementWindow.ViewModel, 1073741824);
					}
				}
				else if (achievementWindow != null)
				{
					achievementWindow_obj1_Bindings.Update_CurrentProfileName(achievementWindow.CurrentProfileName, 1073741824);
				}
			}

			public void UpdateChildListeners_(AchievementWindow obj)
			{
				AchievementWindow_obj1_Bindings achievementWindow_obj1_Bindings = TryGetBindingObject();
				if (achievementWindow_obj1_Bindings != null)
				{
					if (achievementWindow_obj1_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)achievementWindow_obj1_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						achievementWindow_obj1_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				AchievementWindow_obj1_Bindings achievementWindow_obj1_Bindings = TryGetBindingObject();
				if (achievementWindow_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AchievementViewModel achievementViewModel = sender as AchievementViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (achievementViewModel != null)
					{
						achievementWindow_obj1_Bindings.Update_ViewModel_CategoryGridVisibility(achievementViewModel.CategoryGridVisibility, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_Categories(achievementViewModel.Categories, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_DetailListVisibility(achievementViewModel.DetailListVisibility, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_SelectedCategory(achievementViewModel.SelectedCategory, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_FilteredAchievements(achievementViewModel.FilteredAchievements, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_SearchText(achievementViewModel.SearchText, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_AvailableVersions(achievementViewModel.AvailableVersions, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_SelectedVersion(achievementViewModel.SelectedVersion, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_HideCompleted(achievementViewModel.HideCompleted, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_ViewToggleIcon(achievementViewModel.ViewToggleIcon, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_ProgressStatText(achievementViewModel.ProgressStatText, 1073741824);
						achievementWindow_obj1_Bindings.Update_ViewModel_PrimogemStatText(achievementViewModel.PrimogemStatText, 1073741824);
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
						case 'C':
							if (propertyName == "Categories" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_Categories(achievementViewModel.Categories, 1073741824);
							}
							break;
						case 'S':
							if (propertyName == "SearchText" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_SearchText(achievementViewModel.SearchText, 1073741824);
							}
							break;
						}
						break;
					case 20:
						switch (propertyName[0])
						{
						case 'D':
							if (propertyName == "DetailListVisibility" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_DetailListVisibility(achievementViewModel.DetailListVisibility, 1073741824);
							}
							break;
						case 'F':
							if (propertyName == "FilteredAchievements" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_FilteredAchievements(achievementViewModel.FilteredAchievements, 1073741824);
							}
							break;
						}
						break;
					case 16:
						switch (propertyName[2])
						{
						case 'l':
							if (propertyName == "SelectedCategory" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_SelectedCategory(achievementViewModel.SelectedCategory, 1073741824);
							}
							break;
						case 'o':
							if (propertyName == "ProgressStatText" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_ProgressStatText(achievementViewModel.ProgressStatText, 1073741824);
							}
							break;
						case 'i':
							if (propertyName == "PrimogemStatText" && achievementViewModel != null)
							{
								achievementWindow_obj1_Bindings.Update_ViewModel_PrimogemStatText(achievementViewModel.PrimogemStatText, 1073741824);
							}
							break;
						}
						break;
					case 22:
						if (propertyName == "CategoryGridVisibility" && achievementViewModel != null)
						{
							achievementWindow_obj1_Bindings.Update_ViewModel_CategoryGridVisibility(achievementViewModel.CategoryGridVisibility, 1073741824);
						}
						break;
					case 17:
						if (propertyName == "AvailableVersions" && achievementViewModel != null)
						{
							achievementWindow_obj1_Bindings.Update_ViewModel_AvailableVersions(achievementViewModel.AvailableVersions, 1073741824);
						}
						break;
					case 15:
						if (propertyName == "SelectedVersion" && achievementViewModel != null)
						{
							achievementWindow_obj1_Bindings.Update_ViewModel_SelectedVersion(achievementViewModel.SelectedVersion, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "HideCompleted" && achievementViewModel != null)
						{
							achievementWindow_obj1_Bindings.Update_ViewModel_HideCompleted(achievementViewModel.HideCompleted, 1073741824);
						}
						break;
					case 14:
						if (propertyName == "ViewToggleIcon" && achievementViewModel != null)
						{
							achievementWindow_obj1_Bindings.Update_ViewModel_ViewToggleIcon(achievementViewModel.ViewToggleIcon, 1073741824);
						}
						break;
					case 11:
					case 12:
					case 18:
					case 19:
					case 21:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(AchievementViewModel obj)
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

			public void PropertyChanged_ViewModel_Categories(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Categories(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Categories(ObservableCollection<AchievementCategory> obj)
			{
				if (obj != cache_ViewModel_Categories)
				{
					if (cache_ViewModel_Categories != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Categories).PropertyChanged -= PropertyChanged_ViewModel_Categories;
						((INotifyCollectionChanged)cache_ViewModel_Categories).CollectionChanged -= CollectionChanged_ViewModel_Categories;
						cache_ViewModel_Categories = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Categories = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Categories;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Categories;
					}
				}
			}

			public void PropertyChanged_ViewModel_SelectedCategory(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void UpdateChildListeners_ViewModel_SelectedCategory(AchievementCategory obj)
			{
				if (obj != cache_ViewModel_SelectedCategory)
				{
					if (cache_ViewModel_SelectedCategory != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_SelectedCategory).PropertyChanged -= PropertyChanged_ViewModel_SelectedCategory;
						cache_ViewModel_SelectedCategory = null;
					}
					if (obj != null)
					{
						cache_ViewModel_SelectedCategory = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_SelectedCategory;
					}
				}
			}

			public void PropertyChanged_ViewModel_FilteredAchievements(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_FilteredAchievements(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_FilteredAchievements(ObservableCollection<AchievementItem> obj)
			{
				if (obj != cache_ViewModel_FilteredAchievements)
				{
					if (cache_ViewModel_FilteredAchievements != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_FilteredAchievements).PropertyChanged -= PropertyChanged_ViewModel_FilteredAchievements;
						((INotifyCollectionChanged)cache_ViewModel_FilteredAchievements).CollectionChanged -= CollectionChanged_ViewModel_FilteredAchievements;
						cache_ViewModel_FilteredAchievements = null;
					}
					if (obj != null)
					{
						cache_ViewModel_FilteredAchievements = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_FilteredAchievements;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_FilteredAchievements;
					}
				}
			}

			public void PropertyChanged_ViewModel_AvailableVersions(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_AvailableVersions(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_AvailableVersions(ObservableCollection<string> obj)
			{
				if (obj != cache_ViewModel_AvailableVersions)
				{
					if (cache_ViewModel_AvailableVersions != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_AvailableVersions).PropertyChanged -= PropertyChanged_ViewModel_AvailableVersions;
						((INotifyCollectionChanged)cache_ViewModel_AvailableVersions).CollectionChanged -= CollectionChanged_ViewModel_AvailableVersions;
						cache_ViewModel_AvailableVersions = null;
					}
					if (obj != null)
					{
						cache_ViewModel_AvailableVersions = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_AvailableVersions;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_AvailableVersions;
					}
				}
			}

			public void RegisterTwoWayListener_33(ListView sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_33_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_71(AutoSuggestBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(AutoSuggestBox.TextProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_71_Text();
				});
			}

			public void RegisterTwoWayListener_72(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedItemProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_72_SelectedItem();
				});
			}

			public void RegisterTwoWayListener_73(ToggleSwitch sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleSwitch.IsOnProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_73_IsOn();
				});
			}
		}

		private AchievementWindow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private TextBlock obj29;

		private GridView obj30;

		private Grid obj31;

		private ListView obj33;

		private ListView obj34;

		private AutoSuggestBox obj71;

		private ComboBox obj72;

		private ToggleSwitch obj73;

		private Button obj74;

		private TextBlock obj75;

		private TextBlock obj76;

		private AchievementWindow_obj1_BindingsTracking bindingsTracking;

		public AchievementWindow_obj1_Bindings()
		{
			bindingsTracking = new AchievementWindow_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 29:
				obj29 = target.As<TextBlock>();
				break;
			case 30:
				obj30 = target.As<GridView>();
				break;
			case 31:
				obj31 = target.As<Grid>();
				break;
			case 33:
				obj33 = target.As<ListView>();
				bindingsTracking.RegisterTwoWayListener_33(obj33);
				break;
			case 34:
				obj34 = target.As<ListView>();
				break;
			case 71:
				obj71 = target.As<AutoSuggestBox>();
				bindingsTracking.RegisterTwoWayListener_71(obj71);
				break;
			case 72:
				obj72 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_72(obj72);
				break;
			case 73:
				obj73 = target.As<ToggleSwitch>();
				bindingsTracking.RegisterTwoWayListener_73(obj73);
				break;
			case 74:
				obj74 = target.As<Button>();
				break;
			case 75:
				obj75 = target.As<TextBlock>();
				break;
			case 76:
				obj76 = target.As<TextBlock>();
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
				dataRoot = newDataRoot.As<AchievementWindow>();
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

		private void Update_(AchievementWindow obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_CurrentProfileName(obj.CurrentProfileName, phase);
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_CurrentProfileName(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}

		private void Update_ViewModel(AchievementViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_CategoryGridVisibility(obj.CategoryGridVisibility, phase);
				Update_ViewModel_Categories(obj.Categories, phase);
				Update_ViewModel_DetailListVisibility(obj.DetailListVisibility, phase);
				Update_ViewModel_SelectedCategory(obj.SelectedCategory, phase);
				Update_ViewModel_FilteredAchievements(obj.FilteredAchievements, phase);
				Update_ViewModel_SearchText(obj.SearchText, phase);
				Update_ViewModel_AvailableVersions(obj.AvailableVersions, phase);
				Update_ViewModel_SelectedVersion(obj.SelectedVersion, phase);
				Update_ViewModel_HideCompleted(obj.HideCompleted, phase);
				Update_ViewModel_ViewToggleIcon(obj.ViewToggleIcon, phase);
				Update_ViewModel_ProgressStatText(obj.ProgressStatText, phase);
				Update_ViewModel_PrimogemStatText(obj.PrimogemStatText, phase);
			}
		}

		private void Update_ViewModel_CategoryGridVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj30, obj);
			}
		}

		private void Update_ViewModel_Categories(ObservableCollection<AchievementCategory> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Categories(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj30, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj33, obj, null);
			}
		}

		private void Update_ViewModel_DetailListVisibility(Visibility obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj31, obj);
			}
		}

		private void Update_ViewModel_SelectedCategory(AchievementCategory obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_SelectedCategory(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj33, obj, null);
			}
		}

		private void Update_ViewModel_FilteredAchievements(ObservableCollection<AchievementItem> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_FilteredAchievements(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj34, obj, null);
			}
		}

		private void Update_ViewModel_SearchText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_AutoSuggestBox_Text(obj71, obj, null);
			}
		}

		private void Update_ViewModel_AvailableVersions(ObservableCollection<string> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_AvailableVersions(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj72, obj, null);
			}
		}

		private void Update_ViewModel_SelectedVersion(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedItem(obj72, obj, null);
			}
		}

		private void Update_ViewModel_HideCompleted(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToggleSwitch_IsOn(obj73, obj);
			}
		}

		private void Update_ViewModel_ViewToggleIcon(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj74, obj, null);
			}
		}

		private void Update_ViewModel_ProgressStatText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj75, obj, null);
			}
		}

		private void Update_ViewModel_PrimogemStatText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj76, obj, null);
			}
		}

		private void UpdateTwoWay_33_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedCategory = (AchievementCategory)obj33.SelectedItem;
			}
		}

		private void UpdateTwoWay_71_Text()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SearchText = obj71.Text;
			}
		}

		private void UpdateTwoWay_72_SelectedItem()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.SelectedVersion = (string)obj72.SelectedItem;
			}
		}

		private void UpdateTwoWay_73_IsOn()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.HideCompleted = obj73.IsOn;
			}
		}
	}

	private static readonly JsonSerializerOptions _achievementReadOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		NumberHandling = JsonNumberHandling.AllowReadingFromString,
		ReadCommentHandling = JsonCommentHandling.Skip,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase
	};

	private static readonly JsonSerializerOptions _achievementWriteOptions = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private const string AchievementDataFileName = "achievements.json";

	private readonly string _workFilePath;

	private readonly string _assetsFilePath;

	private readonly AchievementRepository _achievementRepo;

	private bool _isDataLoaded;

	private Dictionary<AchievementItem, int> _itemUids = new Dictionary<AchievementItem, int>();

	private HttpListener _listener;

	private bool _keepRunning = true;

	private bool _isBatchProcessing;

	private readonly string _archivesDir;

	private readonly string _profileRecordPath;

	private string _currentProfileName = "AchievementWindow_DefaultProfile".GetLocalized();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AchievementLayoutRoot;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualState CompactAchievementLayout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private VisualState WideAchievementLayout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AchievementFilterBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private SplitView AchievementWorkspace;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView CategoryGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid DetailView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform DetailTrans;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform GridTrans;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button AchievementOperationsButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IAchievementWindow_Bindings Bindings;

	public AchievementViewModel ViewModel { get; } = new AchievementViewModel();

	public string CurrentProfileName
	{
		get
		{
			return _currentProfileName;
		}
		set
		{
			if (_currentProfileName != value)
			{
				_currentProfileName = value;
				this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentProfileName"));
				Bindings.Update();
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private async void OnArchiveManageClick(object sender, RoutedEventArgs e)
	{
		if (!File.Exists(_profileRecordPath) || CurrentProfileName == "AchievementWindow_UnnamedProfile".GetLocalized())
		{
			string text = await ShowInputAsync("AchievementWindow_SaveCurrent".GetLocalized(), "AchievementWindow_UnnamedSavePrompt".GetLocalized());
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			SaveData();
			_achievementRepo.ChangeDatabase(_workFilePath);
			SqliteConnection.ClearAllPools();
			string destFileName = Path.Combine(_archivesDir, text + ".db");
			File.Copy(_workFilePath, destFileName, overwrite: true);
			File.WriteAllText(_profileRecordPath, text);
			CurrentProfileName = text;
			await ShowDialogAsync("AchievementWindow_SaveSuccess".GetLocalized(), string.Format("AchievementWindow_SavedAs_Format".GetLocalized(), text));
		}
		else
		{
			SaveData();
			_achievementRepo.ChangeDatabase(_workFilePath);
			SqliteConnection.ClearAllPools();
			string destFileName2 = Path.Combine(_archivesDir, CurrentProfileName + ".db");
			File.Copy(_workFilePath, destFileName2, overwrite: true);
		}
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0,
			MinWidth = 340.0
		};
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Center
		};
		stackPanel2.Children.Add(new FontIcon
		{
			Glyph = "\ue710",
			FontFamily = new FontFamily("Segoe Fluent Icons"),
			FontSize = 12.0
		});
		stackPanel2.Children.Add(new TextBlock
		{
			Text = "AchievementWindow_NewBlank".GetLocalized()
		});
		Button button = new Button
		{
			Content = stackPanel2,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		TextBlock item = new TextBlock
		{
			Text = "AchievementWindow_ExistingProfiles".GetLocalized(),
			Opacity = 0.7,
			FontSize = 12.0,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		StackPanel listContainer = new StackPanel
		{
			Spacing = 8.0
		};
		ScrollViewer item2 = new ScrollViewer
		{
			Content = listContainer,
			MaxHeight = 250.0,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(item);
		stackPanel.Children.Add(item2);
		ContentDialog dialog = new ContentDialog
		{
			Title = "AchievementWindow_ArchiveManagement".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "CloseBtn".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		};
		RefreshList();
		button.Click += async delegate
		{
			dialog.Hide();
			string text2 = await ShowInputAsync("AchievementWindow_NewProfile".GetLocalized(), "AchievementWindow_EnterNewProfilePrompt".GetLocalized());
			if (!string.IsNullOrWhiteSpace(text2))
			{
				if (File.Exists(Path.Combine(_archivesDir, text2 + ".db")))
				{
					await ShowDialogAsync("ErrorTitle".GetLocalized(), "AchievementWindow_DuplicateName".GetLocalized());
				}
				else
				{
					await SwitchToArchive(text2, isNew: true);
				}
			}
		};
		await dialog.ShowAsync();
		void RefreshList()
		{
			listContainer.Children.Clear();
			List<string> list = (from x in Directory.GetFiles(_archivesDir, "*.db").Select(Path.GetFileNameWithoutExtension)
				orderby x
				select x).ToList();
			if (list.Count == 0)
			{
				listContainer.Children.Add(new TextBlock
				{
					Text = "AchievementWindow_NoBackup".GetLocalized(),
					Opacity = 0.5,
					HorizontalAlignment = HorizontalAlignment.Center,
					Margin = new Thickness(0.0, 20.0, 0.0, 0.0)
				});
			}
			foreach (string file in list)
			{
				Grid grid = new Grid
				{
					ColumnDefinitions = 
					{
						new ColumnDefinition
						{
							Width = new GridLength(1.0, GridUnitType.Star)
						},
						new ColumnDefinition
						{
							Width = GridLength.Auto
						}
					},
					Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
				};
				Button button2 = new Button
				{
					HorizontalAlignment = HorizontalAlignment.Stretch,
					HorizontalContentAlignment = HorizontalAlignment.Left,
					Background = new SolidColorBrush(Color.FromArgb(10, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
					BorderThickness = new Thickness(0.0),
					Padding = new Thickness(10.0, 8.0, 10.0, 8.0)
				};
				bool isCurrent = file == CurrentProfileName;
				string text2 = (isCurrent ? (file + "AchievementWindow_CurrentSuffix".GetLocalized()) : file);
				TextBlock textBlock = new TextBlock
				{
					Text = text2,
					VerticalAlignment = VerticalAlignment.Center
				};
				if (isCurrent)
				{
					textBlock.Foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 100, byte.MaxValue, 100));
					textBlock.FontWeight = FontWeights.SemiBold;
				}
				button2.Content = textBlock;
				button2.Click += async delegate
				{
					if (!isCurrent)
					{
						dialog.Hide();
						await SwitchToArchive(file, isNew: false);
					}
				};
				Button button3 = new Button
				{
					Background = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0)),
					BorderThickness = new Thickness(0.0),
					Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
					Margin = new Thickness(4.0, 0.0, 0.0, 0.0)
				};
				ToolTipService.SetToolTip(button3, "AchievementWindow_DeleteArchiveTooltip".GetLocalized());
				button3.Content = new FontIcon
				{
					Glyph = "\ue74d",
					FontFamily = new FontFamily("Segoe Fluent Icons"),
					FontSize = 14.0,
					Foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, byte.MaxValue, 80, 80))
				};
				if (isCurrent)
				{
					button3.IsEnabled = false;
					button3.Opacity = 0.3;
				}
				else
				{
					StackPanel stackPanel3 = new StackPanel
					{
						Spacing = 10.0,
						Padding = new Thickness(10.0)
					};
					stackPanel3.Children.Add(new TextBlock
					{
						Text = "AchievementWindow_ConfirmDeleteMsg".GetLocalized(),
						FontSize = 12.0
					});
					Button button4 = new Button
					{
						Content = "AchievementWindow_ConfirmDelete".GetLocalized(),
						Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 200, 50, 50)),
						Foreground = new SolidColorBrush(Colors.White),
						HorizontalAlignment = HorizontalAlignment.Stretch,
						FontSize = 12.0
					};
					stackPanel3.Children.Add(button4);
					Flyout flyout = new Flyout
					{
						Content = stackPanel3
					};
					button3.Flyout = flyout;
					button4.Click += delegate
					{
						try
						{
							string path = Path.Combine(_archivesDir, file + ".db");
							if (File.Exists(path))
							{
								File.Delete(path);
							}
							flyout.Hide();
							RefreshList();
						}
						catch (Exception)
						{
							flyout.Hide();
						}
					};
				}
				Grid.SetColumn(button2, 0);
				Grid.SetColumn(button3, 1);
				grid.Children.Add(button2);
				grid.Children.Add(button3);
				listContainer.Children.Add(grid);
			}
		}
	}

	private async Task SwitchToArchive(string profileName, bool isNew)
	{
		try
		{
			ViewModel.IsLoading = true;
			ViewModel.StatusMessage = "AchievementWindow_SwitchingProfile".GetLocalized();
			_achievementRepo.ChangeDatabase(_workFilePath);
			SqliteConnection.ClearAllPools();
			_achievementRepo.InvalidateMigrationCache(_workFilePath);
			if (isNew)
			{
				if (File.Exists(_workFilePath))
				{
					File.Delete(_workFilePath);
				}
				EnsureDatabaseExists(_workFilePath);
			}
			else
			{
				string text = Path.Combine(_archivesDir, profileName + ".db");
				if (!File.Exists(text))
				{
					await ShowDialogAsync("ErrorTitle".GetLocalized(), "AchievementWindow_ProfileNotFound".GetLocalized());
					return;
				}
				File.Copy(text, _workFilePath, overwrite: true);
			}
			File.WriteAllText(_profileRecordPath, profileName);
			CurrentProfileName = profileName;
			LoadData();
			if (isNew)
			{
				string destFileName = Path.Combine(_archivesDir, profileName + ".db");
				File.Copy(_workFilePath, destFileName, overwrite: true);
			}
			ViewModel.StatusMessage = string.Format("AchievementWindow_SwitchedTo_Format".GetLocalized(), profileName);
		}
		catch (Exception ex)
		{
			await ShowDialogAsync("AchievementWindow_SwitchFailed".GetLocalized(), ex.Message);
			LoadData();
		}
	}

	private async Task ShowCloudUiafManagerDialogAsync(ICloudSyncService cloudSync)
	{
		string text = cloudSync.SuggestValidSlot(CurrentProfileName, "achievements");
		double num = base.Content.XamlRoot?.Size.Width ?? 0.0;
		double num2 = base.Content.XamlRoot?.Size.Height ?? 0.0;
		double num3 = ((num > 0.0) ? Math.Max(480.0, Math.Min(760.0, num - 64.0)) : 740.0);
		double num4 = Math.Min(680.0, num3);
		double maxWidth = Math.Max(420.0, num3 - 52.0);
		double maxHeight = ((num2 > 0.0) ? Math.Max(180.0, Math.Min(340.0, num2 - 400.0)) : 290.0);
		InfoBar feedbackBar = new InfoBar
		{
			IsOpen = false,
			IsClosable = true,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		TextBox slotBox = new TextBox
		{
			Header = "CloudSync_ArchiveNameHeader".GetLocalized(),
			Text = text,
			MaxLength = 64,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			PlaceholderText = "CloudSync_ArchiveNamePlaceholder".GetLocalized()
		};
		CheckBox overwriteCheck = new CheckBox
		{
			Content = "CloudSync_OverwriteExistingCheck".GetLocalized(),
			IsChecked = true
		};
		Button uploadBtn = new Button
		{
			Content = "CloudSync_AchievementUploadBtn".GetLocalized(),
			Style = (Style)Application.Current.Resources["AccentButtonStyle"],
			HorizontalAlignment = HorizontalAlignment.Left
		};
		TextBlock quotaSummaryText = new TextBlock
		{
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			Text = "CloudSync_LoadingArchivesText".GetLocalized()
		};
		StackPanel listPanel = new StackPanel
		{
			Spacing = 6.0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		ScrollViewer item = new ScrollViewer
		{
			Content = listPanel,
			MaxHeight = maxHeight,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			HorizontalScrollMode = ScrollMode.Disabled,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto
		};
		Button refreshBtn = new Button
		{
			Content = "CloudSync_RefreshListBtn".GetLocalized()
		};
		Button button = new Button
		{
			Content = "CloudSync_OpenCenterBtn".GetLocalized()
		};
		Grid grid = new Grid
		{
			ColumnSpacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		Grid.SetColumn(quotaSummaryText, 0);
		Grid.SetColumn(refreshBtn, 1);
		Grid.SetColumn(button, 2);
		quotaSummaryText.VerticalAlignment = VerticalAlignment.Center;
		grid.Children.Add(quotaSummaryText);
		grid.Children.Add(refreshBtn);
		grid.Children.Add(button);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			MaxWidth = maxWidth
		};
		stackPanel.Children.Add(feedbackBar);
		stackPanel.Children.Add(new TextBlock
		{
			Text = string.Format("CloudSync_AchievementCurrentProfile".GetLocalized(), CurrentProfileName),
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(slotBox);
		stackPanel.Children.Add(overwriteCheck);
		stackPanel.Children.Add(uploadBtn);
		stackPanel.Children.Add(new Border
		{
			Height = 1.0,
			Background = (Brush)Application.Current.Resources["DividerStrokeColorDefaultBrush"],
			Margin = new Thickness(0.0, 4.0, 0.0, 2.0)
		});
		stackPanel.Children.Add(grid);
		stackPanel.Children.Add(item);
		ContentDialog obj = new ContentDialog
		{
			Title = "CloudSync_AchievementTitle".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "CloudSync_CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			MaxWidth = num3,
			XamlRoot = base.Content.XamlRoot,
			Resources = 
			{
				[(object)"ContentDialogMinWidth"] = num4,
				[(object)"ContentDialogMaxWidth"] = num3
			}
		};
		uploadBtn.Click += async delegate
		{
			string slot = slotBox.Text.Trim();
			if (!cloudSync.IsValidSlotName(slot))
			{
				ShowFeedback(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), cloudSync.FormatFriendlyError("INVALID_DATA_SLOT", null, 400));
				return;
			}
			uploadBtn.IsEnabled = false;
			try
			{
				SaveData();
				string jsonContent = BuildStrictCurrentUiafJson();
				CloudApiResult<CloudUploadResultData> cloudApiResult = await cloudSync.UploadArchiveAsync("uiaf", slot, jsonContent, overwriteCheck.IsChecked == true);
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
			}
			finally
			{
				uploadBtn.IsEnabled = true;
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
		async Task LoadCloudListAsync()
		{
			uploadBtn.IsEnabled = false;
			refreshBtn.IsEnabled = false;
			listPanel.Children.Clear();
			CloudApiResult<CloudArchiveListData> cloudApiResult = await cloudSync.ListArchivesAsync("uiaf");
			uploadBtn.IsEnabled = true;
			refreshBtn.IsEnabled = true;
			if (!cloudApiResult.Ok || cloudApiResult.Data == null)
			{
				quotaSummaryText.Text = "CloudSync_ArchivesLoadFailedTitle".GetLocalized();
				ShowFeedback(cloudApiResult.IsAccountLocked ? InfoBarSeverity.Warning : InfoBarSeverity.Error, "CloudSync_ArchivesLoadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
			else
			{
				quotaSummaryText.Text = string.Format("CloudSync_AchievementListSummary".GetLocalized(), cloudApiResult.Data.Archives.Count, cloudApiResult.Data.FileCount, cloudApiResult.Data.FileCountLimit, CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesUsed), CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesLimit));
				if (cloudApiResult.Data.Archives.Count != 0)
				{
					foreach (CloudArchiveItem archive in cloudApiResult.Data.Archives)
					{
						Grid grid2 = new Grid
						{
							ColumnSpacing = 10.0,
							Padding = new Thickness(6.0, 6.0, 6.0, 8.0),
							HorizontalAlignment = HorizontalAlignment.Stretch,
							BorderBrush = (Brush)Application.Current.Resources["DividerStrokeColorDefaultBrush"],
							BorderThickness = new Thickness(0.0, 0.0, 0.0, 1.0)
						};
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = new GridLength(1.0, GridUnitType.Star)
						});
						grid2.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = GridLength.Auto
						});
						StackPanel stackPanel2 = new StackPanel
						{
							VerticalAlignment = VerticalAlignment.Center,
							MinWidth = 0.0
						};
						TextBlock textBlock = new TextBlock
						{
							Text = archive.Slot,
							FontWeight = FontWeights.SemiBold,
							TextTrimming = TextTrimming.CharacterEllipsis
						};
						ToolTipService.SetToolTip(textBlock, archive.Slot);
						stackPanel2.Children.Add(textBlock);
						stackPanel2.Children.Add(new TextBlock
						{
							Text = archive.SizeSummary + " · " + archive.UpdatedAtLocalText,
							FontSize = 11.0,
							TextTrimming = TextTrimming.CharacterEllipsis,
							Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
						});
						StackPanel stackPanel3 = new StackPanel
						{
							Orientation = Orientation.Horizontal,
							Spacing = 4.0,
							VerticalAlignment = VerticalAlignment.Center
						};
						Button button2 = new Button
						{
							Content = "CloudSync_AchievementImportBtn".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
						};
						Button overwriteBtn = new Button
						{
							Content = "CloudSync_BtnOverwrite".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
						};
						Button renameBtn = new Button
						{
							Content = "CloudSync_BtnRename".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0)
						};
						Button deleteBtn = new Button
						{
							Content = "CloudSync_BtnDelete".GetLocalized(),
							FontSize = 12.0,
							Padding = new Thickness(8.0, 4.0, 8.0, 4.0),
							Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"]
						};
						button2.Click += async delegate
						{
							if (!_isBatchProcessing)
							{
								CloudPullResult cloudPullResult = await cloudSync.PullArchiveAsync("uiaf", archive.Slot);
								if (cloudPullResult.Ok)
								{
									try
									{
										_isBatchProcessing = true;
										UiafData uiafData = JsonSerializer.Deserialize<UiafData>(cloudPullResult.JsonContent);
										if (uiafData?.List == null)
										{
											ShowFeedback(InfoBarSeverity.Error, "CloudSync_AchievementImportFailedTitle".GetLocalized(), "CloudSync_AchievementInvalidFormatMsg".GetLocalized());
										}
										else
										{
											int num5 = ApplyUiafData(uiafData);
											ViewModel.StatusMessage = string.Format("CloudSync_AchievementStatusSyncedFormat".GetLocalized(), archive.Slot, num5);
											ShowFeedback(InfoBarSeverity.Success, "CloudSync_AchievementImportSuccessTitle".GetLocalized(), string.Format("CloudSync_AchievementImportedMsg".GetLocalized(), archive.Slot, num5));
										}
										return;
									}
									catch (Exception)
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_AchievementImportFailedTitle".GetLocalized(), "CloudSync_AchievementInvalidFormatMsg".GetLocalized());
										return;
									}
									finally
									{
										_isBatchProcessing = false;
									}
								}
								ShowFeedback(InfoBarSeverity.Error, "CloudSync_DownloadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
							}
						};
						overwriteBtn.Click += delegate
						{
							StackPanel stackPanel4 = new StackPanel
							{
								Spacing = 8.0,
								MaxWidth = 240.0
							};
							stackPanel4.Children.Add(new TextBlock
							{
								Text = string.Format("CloudSync_AchievementConfirmOverwriteMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button3 = new Button
							{
								Content = "CloudSync_ConfirmOverwriteBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel4.Children.Add(button3);
							Flyout flyout = new Flyout
							{
								Content = stackPanel4
							};
							button3.Click += async delegate
							{
								flyout.Hide();
								string jsonContent = BuildStrictCurrentUiafJson();
								CloudApiResult<CloudUploadResultData> cloudApiResult2 = await cloudSync.UploadArchiveAsync("uiaf", archive.Slot, jsonContent);
								if (cloudApiResult2.Ok)
								{
									ShowFeedback(InfoBarSeverity.Success, "CloudSync_OverwriteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgOverwritten".GetLocalized(), archive.Slot));
									await LoadCloudListAsync();
								}
								else
								{
									ShowFeedback(InfoBarSeverity.Error, "CloudSync_OverwriteFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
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
							Button button3 = new Button
							{
								Content = "CloudSync_RenameConfirmBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							StackPanel content = new StackPanel
							{
								Spacing = 8.0,
								Children = 
								{
									(UIElement)newBox,
									(UIElement)button3
								}
							};
							Flyout flyout = new Flyout
							{
								Content = content
							};
							button3.Click += async delegate
							{
								string nextName = newBox.Text.Trim();
								flyout.Hide();
								if (!string.IsNullOrWhiteSpace(nextName) && !(nextName == archive.Slot))
								{
									CloudApiResult<CloudRenameResultData> cloudApiResult2 = await cloudSync.RenameArchiveAsync("uiaf", archive.Slot, nextName);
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
							StackPanel stackPanel4 = new StackPanel
							{
								Spacing = 8.0,
								MaxWidth = 220.0
							};
							stackPanel4.Children.Add(new TextBlock
							{
								Text = string.Format("CloudSync_DeleteArchiveMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button3 = new Button
							{
								Content = "CloudSync_DeleteConfirmBtn".GetLocalized(),
								Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 200, 50, 50)),
								Foreground = new SolidColorBrush(Colors.White),
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel4.Children.Add(button3);
							Flyout flyout = new Flyout
							{
								Content = stackPanel4
							};
							button3.Click += async delegate
							{
								flyout.Hide();
								CloudApiResult<CloudDeleteResultData> cloudApiResult2 = await cloudSync.DeleteArchiveAsync("uiaf", archive.Slot);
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
						stackPanel3.Children.Add(button2);
						stackPanel3.Children.Add(overwriteBtn);
						stackPanel3.Children.Add(renameBtn);
						stackPanel3.Children.Add(deleteBtn);
						Grid.SetColumn(stackPanel2, 0);
						Grid.SetColumn(stackPanel3, 1);
						grid2.Children.Add(stackPanel2);
						grid2.Children.Add(stackPanel3);
						listPanel.Children.Add(grid2);
					}
					return;
				}
				listPanel.Children.Add(new TextBlock
				{
					Text = "CloudSync_AchievementEmptyCloud".GetLocalized(),
					FontSize = 12.0,
					Opacity = 0.65,
					Margin = new Thickness(0.0, 12.0, 0.0, 12.0),
					HorizontalAlignment = HorizontalAlignment.Center
				});
			}
		}
		void ShowFeedback(InfoBarSeverity severity, string title, string msg)
		{
			feedbackBar.Severity = severity;
			feedbackBar.Title = title;
			feedbackBar.Message = msg;
			feedbackBar.IsOpen = true;
		}
	}

	private string BuildStrictCurrentUiafJson()
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		string text = ((!string.IsNullOrWhiteSpace(AppVersionHelper.NumericVersion)) ? AppVersionHelper.NumericVersion : "1.7.3.0");
		if (text.Length > 64)
		{
			text = text.Substring(0, 64);
		}
		List<UiafItem> list = new List<UiafItem>();
		foreach (AchievementCategory category in ViewModel.Categories)
		{
			foreach (AchievementItem achievement in category.Achievements)
			{
				if (achievement.IsGroup)
				{
					foreach (AchievementItem child in achievement.Children)
					{
						UiafItem uiafItem = CreateStrictUiafItem(child, num);
						if (uiafItem != null)
						{
							list.Add(uiafItem);
						}
					}
				}
				else
				{
					UiafItem uiafItem2 = CreateStrictUiafItem(achievement, num);
					if (uiafItem2 != null)
					{
						list.Add(uiafItem2);
					}
				}
			}
		}
		return JsonSerializer.Serialize(new UiafData
		{
			Info = new UiafInfo
			{
				ExportApp = "FufuLauncher",
				ExportAppVersion = text,
				UiafVersion = "v1.1",
				ExportTimestamp = num
			},
			List = list
		}, new JsonSerializerOptions
		{
			WriteIndented = false,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		});
	}

	private UiafItem? CreateStrictUiafItem(AchievementItem item, long defaultTimestamp)
	{
		if (item.Id <= 0)
		{
			return null;
		}
		UiafItem uiafItem = CreateUiafItem(item, defaultTimestamp);
		if (uiafItem == null || uiafItem.Id <= 0)
		{
			return null;
		}
		uiafItem.Current = Math.Max(0, uiafItem.Current);
		uiafItem.Timestamp = Math.Max(0L, uiafItem.Timestamp);
		int status = uiafItem.Status;
		if ((status < 0 || status > 3) ? true : false)
		{
			uiafItem.Status = 1;
		}
		return uiafItem;
	}

	private void LoadData()
	{
		ViewModel.IsLoading = true;
		ViewModel.StatusMessage = "AchievementWindow_ReadingData".GetLocalized();
		_isDataLoaded = false;
		try
		{
			EnsureDatabaseExists(_workFilePath);
			_achievementRepo.ChangeDatabase(_workFilePath);
			List<AchievementCategory> list = new List<AchievementCategory>();
			Dictionary<string, AchievementCategory> dictionary = new Dictionary<string, AchievementCategory>();
			foreach (AchievementCategoryEntity allCategory in _achievementRepo.GetAllCategories())
			{
				AchievementCategory achievementCategory = new AchievementCategory
				{
					Name = allCategory.Name,
					IconUrl = allCategory.IconUrl,
					Achievements = new ObservableCollection<AchievementItem>()
				};
				list.Add(achievementCategory);
				dictionary[achievementCategory.Name] = achievementCategory;
			}
			_itemUids.Clear();
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
			foreach (AchievementEntity allAchievement in _achievementRepo.GetAllAchievements())
			{
				string key = allAchievement.CategoryName ?? "";
				string? json = allAchievement.RawJson ?? "";
				bool isCompleted = allAchievement.IsCompleted == 1;
				int currentProgress = allAchievement.CurrentProgress;
				int maxProgress = allAchievement.MaxProgress;
				long completionTimestamp = allAchievement.CompletionTimestamp;
				AchievementItem achievementItem = JsonSerializer.Deserialize<AchievementItem>(json, options);
				if (achievementItem != null && dictionary.TryGetValue(key, out var value))
				{
					achievementItem.Id = allAchievement.Id;
					achievementItem.IsCompleted = isCompleted;
					achievementItem.CurrentProgress = currentProgress;
					achievementItem.MaxProgress = maxProgress;
					achievementItem.CompletionTimestamp = completionTimestamp;
					value.Achievements.Add(achievementItem);
					_itemUids[achievementItem] = allAchievement.Uid;
				}
			}
			ViewModel.Categories.Clear();
			foreach (AchievementCategory item2 in list)
			{
				ObservableCollection<AchievementItem> observableCollection = new ObservableCollection<AchievementItem>();
				foreach (IGrouping<string, AchievementItem> item3 in from x in item2.Achievements
					group x by string.IsNullOrEmpty(x.SeriesId) ? Guid.NewGuid().ToString() : x.SeriesId)
				{
					List<AchievementItem> list2 = item3.OrderBy((AchievementItem x) => x.StageIndex).ToList();
					if (list2.Count == 1)
					{
						AchievementItem item = list2.First();
						SetupItemEvents(item2, item);
						observableCollection.Add(item);
						continue;
					}
					AchievementItem achievementItem2 = list2.First();
					AchievementItem achievementItem3 = new AchievementItem
					{
						Title = ((!string.IsNullOrEmpty(achievementItem2.SeriesMasterTitle)) ? achievementItem2.SeriesMasterTitle : achievementItem2.Title),
						Description = achievementItem2.Description,
						Version = achievementItem2.Version,
						ItemIconUrl = achievementItem2.ItemIconUrl,
						SeriesId = achievementItem2.SeriesId,
						Children = new ObservableCollection<AchievementItem>(list2)
					};
					foreach (AchievementItem child in achievementItem3.Children)
					{
						SetupItemEvents(item2, child, achievementItem3);
					}
					achievementItem3.RefreshGroupStatus();
					observableCollection.Add(achievementItem3);
				}
				item2.Achievements = observableCollection;
				item2.RefreshProgress();
				ViewModel.Categories.Add(item2);
			}
			ViewModel.RefreshAvailableVersions("AchievementWindow_AllVersions".GetLocalized());
			ViewModel.SelectedCategory = ViewModel.Categories.FirstOrDefault();
			ApplyFilters();
			ViewModel.StatusMessage = string.Format("AchievementWindow_TotalAchievements".GetLocalized(), ViewModel.Categories.Sum((AchievementCategory c) => c.TotalCount));
			CalculateGlobalStats();
			ViewModel.StatusMessage = "AchievementWindow_DataLoaded".GetLocalized();
			_isDataLoaded = true;
		}
		catch (Exception ex)
		{
			ViewModel.StatusMessage = string.Format("AchievementWindow_InitFailed_Format".GetLocalized(), ex.Message);
		}
		finally
		{
			ViewModel.IsLoading = false;
		}
	}

	private void SetupItemEvents(AchievementCategory cat, AchievementItem item, AchievementItem parent = null)
	{
		item.PropertyChanged += delegate(object? s, PropertyChangedEventArgs e)
		{
			if (!_isBatchProcessing && (e.PropertyName == "IsCompleted" || e.PropertyName == "CurrentProgress" || e.PropertyName == "MaxProgress"))
			{
				if (e.PropertyName == "IsCompleted")
				{
					if (item.IsCompleted && item.CompletionTimestamp == 0L)
					{
						item.CompletionTimestamp = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
					}
					else if (!item.IsCompleted)
					{
						item.CompletionTimestamp = 0L;
					}
				}
				parent?.RefreshGroupStatus();
				cat.RefreshProgress();
				CalculateGlobalStats();
				if (ViewModel.HideCompleted)
				{
					ApplyFilters();
				}
				UpdateDbSingleItem(item);
			}
		};
	}

	private void UpdateDbSingleItem(AchievementItem item)
	{
		if (!_isDataLoaded || _isBatchProcessing || !_itemUids.TryGetValue(item, out var value))
		{
			return;
		}
		try
		{
			_achievementRepo.UpdateAchievement(value, item.IsCompleted, item.CurrentProgress, item.MaxProgress, item.CompletionTimestamp);
		}
		catch (Exception)
		{
		}
	}

	private void SaveData()
	{
		if (!_isDataLoaded)
		{
			return;
		}
		try
		{
			Dictionary<int, (bool, int, int, long)> dictionary = new Dictionary<int, (bool, int, int, long)>();
			foreach (AchievementCategory category in ViewModel.Categories)
			{
				foreach (AchievementItem achievement in category.Achievements)
				{
					int value2;
					if (achievement.IsGroup)
					{
						foreach (AchievementItem child in achievement.Children)
						{
							if (_itemUids.TryGetValue(child, out var value))
							{
								dictionary[value] = (child.IsCompleted, child.CurrentProgress, child.MaxProgress, child.CompletionTimestamp);
							}
						}
					}
					else if (_itemUids.TryGetValue(achievement, out value2))
					{
						dictionary[value2] = (achievement.IsCompleted, achievement.CurrentProgress, achievement.MaxProgress, achievement.CompletionTimestamp);
					}
				}
			}
			_achievementRepo.UpdateAchievementsBatch(dictionary);
		}
		catch (Exception)
		{
			ViewModel.StatusMessage = "AchievementWindow_SaveException".GetLocalized();
		}
	}

	private void CalculateGlobalStats()
	{
		if (ViewModel.Categories == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (AchievementCategory category in ViewModel.Categories)
		{
			foreach (AchievementItem achievement in category.Achievements)
			{
				if (achievement.IsGroup)
				{
					foreach (AchievementItem child in achievement.Children)
					{
						num3++;
						num += child.RewardValue;
						if (child.IsCompleted)
						{
							num4++;
							num2 += child.RewardValue;
						}
					}
				}
				else
				{
					num3++;
					num += achievement.RewardValue;
					if (achievement.IsCompleted)
					{
						num4++;
						num2 += achievement.RewardValue;
					}
				}
			}
		}
		ViewModel.PrimogemStatText = $"{num2} / {num}";
		double num5 = ((num3 == 0) ? 0.0 : ((double)num4 / (double)num3 * 100.0));
		ViewModel.ProgressStatText = $"{num4} / {num3} ({num5:F1}%)";
		ViewModel.GlobalProgressPercent = num5;
	}

	private void OnExportClick(object sender, RoutedEventArgs e)
	{
		ViewModel.StatusMessage = "AchievementWindow_Saving".GetLocalized();
		SaveData();
		ViewModel.StatusMessage = "AchievementWindow_SavedToDocs".GetLocalized();
	}

	private void EnsureDatabaseExists(string dbPath)
	{
		if (!File.Exists(dbPath))
		{
			string text = Path.Combine(Path.GetDirectoryName(dbPath), "achievements.json");
			if (File.Exists(text))
			{
				ImportJsonToDb(text, dbPath);
			}
			else if (File.Exists(_assetsFilePath))
			{
				ImportJsonToDb(_assetsFilePath, dbPath);
			}
		}
	}

	private void ImportJsonToDb(string jsonPath, string dbPath)
	{
		string json;
		try
		{
			json = File.ReadAllText(jsonPath);
		}
		catch (IOException)
		{
			return;
		}
		List<AchievementCategory> list;
		try
		{
			list = JsonSerializer.Deserialize<List<AchievementCategory>>(json, _achievementReadOptions);
		}
		catch (JsonException)
		{
			return;
		}
		if (list != null)
		{
			_achievementRepo.ChangeDatabase(dbPath);
			_achievementRepo.SynchronizeCatalog(list.Select((AchievementCategory cat) => (GetCategoryName(cat), IconUrl: cat.IconUrl)), CreateAchievementEntities(list));
		}
	}

	private static List<AchievementEntity> CreateAchievementEntities(IEnumerable<AchievementCategory> categories)
	{
		List<AchievementEntity> list = new List<AchievementEntity>();
		foreach (AchievementCategory category in categories)
		{
			if (category.Achievements == null)
			{
				continue;
			}
			string categoryName = GetCategoryName(category);
			foreach (AchievementItem achievement in category.Achievements)
			{
				list.Add(new AchievementEntity
				{
					Id = achievement.Id,
					Title = (achievement.Title ?? ""),
					CategoryName = categoryName,
					RawJson = JsonSerializer.Serialize(achievement, _achievementWriteOptions),
					IsCompleted = (achievement.IsCompleted ? 1 : 0),
					CurrentProgress = achievement.CurrentProgress,
					MaxProgress = achievement.MaxProgress,
					CompletionTimestamp = achievement.CompletionTimestamp
				});
			}
		}
		return list;
	}

	private async Task SyncWithAssetsDatabase()
	{
		if (_isBatchProcessing)
		{
			return;
		}
		_isBatchProcessing = true;
		ViewModel.IsLoading = true;
		ViewModel.StatusMessage = "AchievementWindow_ComparingDbVersion".GetLocalized();
		try
		{
			if (!File.Exists(_assetsFilePath))
			{
				await ShowDialogAsync("ErrorTitle".GetLocalized(), "AchievementWindow_DbNotFound".GetLocalized());
				return;
			}
			List<AchievementCategory> list = JsonSerializer.Deserialize<List<AchievementCategory>>(await File.ReadAllTextAsync(_assetsFilePath), _achievementReadOptions) ?? throw new JsonException("AchievementWindow_DbInvalidOrEmpty".GetLocalized());
			EnsureDatabaseExists(_workFilePath);
			_achievementRepo.ChangeDatabase(_workFilePath);
			(int, int, int) tuple = _achievementRepo.SynchronizeCatalog(list.Select((AchievementCategory cat) => (GetCategoryName(cat), IconUrl: cat.IconUrl)), CreateAchievementEntities(list));
			LoadData();
			if (tuple.Item1 > 0 || tuple.Item2 > 0 || tuple.Item3 > 0)
			{
				await ShowDialogAsync("AchievementWindow_DbUpdateTitle".GetLocalized(), string.Format("AchievementWindow_DbSyncSuccess_Format".GetLocalized(), tuple.Item1, tuple.Item2, tuple.Item3));
				return;
			}
			ViewModel.StatusMessage = "AchievementWindow_DbUpToDate".GetLocalized();
			await ShowDialogAsync("AchievementWindow_DbUpdateTitle".GetLocalized(), "AchievementWindow_AlreadyLatest".GetLocalized());
		}
		catch (Exception ex)
		{
			await ShowDialogAsync("AchievementWindow_UpdateFailedTitle".GetLocalized(), string.Format("AchievementWindow_SyncError_Format".GetLocalized(), ex.Message));
		}
		finally
		{
			ViewModel.IsLoading = false;
			_isBatchProcessing = false;
			if (_isDataLoaded)
			{
				CalculateGlobalStats();
			}
		}
	}

	private static string GetCategoryName(AchievementCategory category)
	{
		if (!string.IsNullOrWhiteSpace(category.Name))
		{
			return category.Name;
		}
		return "AchievementWindow_UnknownCategory".GetLocalized();
	}

	private async void OnUpdateDbClick(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			Title = "AchievementWindow_UpdateDb".GetLocalized(),
			Content = "AchievementWindow_UpdateDbConfirmContent".GetLocalized(),
			PrimaryButtonText = "AchievementWindow_StartUpdate".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			await SyncWithAssetsDatabase();
		}
	}

	private async Task ShowDialogAsync(string title, string content)
	{
		await new ContentDialog
		{
			Title = title,
			Content = new TextBlock
			{
				Text = content,
				TextWrapping = TextWrapping.Wrap,
				MaxWidth = 400.0
			},
			CloseButtonText = "OkBtn".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	private async Task<string> ShowInputAsync(string title, string instruction)
	{
		TextBox inputTextBox = new TextBox
		{
			PlaceholderText = "AchievementWindow_EnterName".GetLocalized(),
			MaxLength = 20
		};
		if (await new ContentDialog
		{
			Title = title,
			Content = new StackPanel
			{
				Spacing = 10.0,
				Children = 
				{
					(UIElement)new TextBlock
					{
						Text = instruction
					},
					(UIElement)inputTextBox
				}
			},
			PrimaryButtonText = "OkBtn".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			string text = inputTextBox.Text.Trim();
			if (text.IndexOfAny(invalidFileNameChars) >= 0)
			{
				await ShowDialogAsync("AchievementWindow_InvalidName".GetLocalized(), "AchievementWindow_InvalidChars".GetLocalized());
				return null;
			}
			return text;
		}
		return null;
	}

	private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SearchText" || e.PropertyName == "HideCompleted" || e.PropertyName == "SelectedVersion")
		{
			ApplyFilters();
		}
		if (e.PropertyName == "IsCategoryGridMode")
		{
			if (ViewModel.IsCategoryGridMode)
			{
				PlayEntranceAnimation(CategoryGridView);
			}
			else
			{
				PlayEntranceAnimation(DetailView);
			}
		}
	}

	private void PlayEntranceAnimation(UIElement target)
	{
		Storyboard storyboard = new Storyboard();
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 30.0,
			To = 0.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(400.0)),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		};
		Storyboard.SetTarget(doubleAnimation, target.RenderTransform);
		Storyboard.SetTargetProperty(doubleAnimation, "Y");
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = new Duration(TimeSpan.FromMilliseconds(300.0))
		};
		Storyboard.SetTarget(doubleAnimation2, target);
		Storyboard.SetTargetProperty(doubleAnimation2, "Opacity");
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Begin();
	}

	private void ApplyFilters()
	{
		string text = ViewModel.SearchText?.Trim();
		IEnumerable<AchievementItem> achievements;
		if (!string.IsNullOrEmpty(text))
		{
			achievements = ViewModel.Categories.SelectMany((AchievementCategory c) => c.Achievements);
		}
		else
		{
			if (ViewModel.SelectedCategory == null)
			{
				ViewModel.FilteredAchievements.Clear();
				return;
			}
			achievements = ViewModel.SelectedCategory.Achievements;
		}
		string version = ((ViewModel.SelectedVersion == "AchievementWindow_AllVersions".GetLocalized()) ? null : ViewModel.SelectedVersion);
		List<AchievementItem> list = AchievementFilter.Apply(achievements, text, ViewModel.HideCompleted, version);
		ViewModel.FilteredAchievements.Clear();
		foreach (AchievementItem item in list)
		{
			ViewModel.FilteredAchievements.Add(item);
		}
	}

	private void OnCategorySelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		ApplyFilters();
	}

	private void OnToggleViewMode(object sender, RoutedEventArgs e)
	{
		ViewModel.IsCategoryGridMode = !ViewModel.IsCategoryGridMode;
	}

	private void OnToggleOperationsClick(object sender, RoutedEventArgs e)
	{
		AchievementWorkspace.IsPaneOpen = !AchievementWorkspace.IsPaneOpen;
	}

	private void OnCategoryGridItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is AchievementCategory selectedCategory)
		{
			ViewModel.SelectedCategory = selectedCategory;
			ViewModel.IsCategoryGridMode = false;
			ApplyFilters();
		}
	}

	private void OnSearchGuideClick(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AchievementItem dataContext })
		{
			try
			{
				string text = WebUtility.UrlEncode(dataContext.Title);
				string fileName = "https://www.miyoushe.com/ys/search?keyword=" + text;
				Process.Start(new ProcessStartInfo
				{
					FileName = fileName,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				ViewModel.StatusMessage = "AchievementWindow_CannotOpenBrowser".GetLocalized() + ": " + ex.Message;
			}
		}
	}

	private async void StartLocalServer()
	{
		try
		{
			_listener = new HttpListener();
			_listener.Prefixes.Add("http://127.0.0.1:15655/");
			_listener.Start();
			await Task.Run(async delegate
			{
				while (_keepRunning)
				{
					try
					{
						HandleIncomingFile(await _listener.GetContextAsync()).ContinueWith(delegate(Task t)
						{
							_ = t.IsFaulted;
						}, TaskContinuationOptions.OnlyOnFaulted);
					}
					catch
					{
						break;
					}
				}
			});
		}
		catch (Exception)
		{
		}
	}

	private async Task HandleIncomingFile(HttpListenerContext context)
	{
		if (_isBatchProcessing)
		{
			context.Response.StatusCode = 503;
			context.Response.Close();
			return;
		}
		try
		{
			if (!(context.Request.HttpMethod == "POST"))
			{
				return;
			}
			string tempFile = Path.GetTempFileName();
			using (Stream input = context.Request.InputStream)
			{
				using FileStream output = File.Create(tempFile);
				await input.CopyToAsync(output);
			}
			base.DispatcherQueue.TryEnqueue(async delegate
			{
				await RunImportLogic(tempFile);
				try
				{
					File.Delete(tempFile);
				}
				catch
				{
				}
			});
			byte[] array = "Import Started"u8.ToArray();
			context.Response.StatusCode = 200;
			context.Response.OutputStream.Write(array, 0, array.Length);
		}
		catch (Exception)
		{
			context.Response.StatusCode = 500;
		}
		finally
		{
			context.Response.Close();
		}
	}

	private async void OnImportClick(object sender, RoutedEventArgs e)
	{
		string text = await FilePickerService.PickOpenFileAsync(this, new(string, string[])[1] { ("AchievementWindow_CsvTextFilter".GetLocalized(), new string[2] { ".csv", ".txt" }) }, PickerLocationId.Desktop, delegate(string msg)
		{
			ShowDialogAsync("ErrorTitle".GetLocalized(), msg);
		});
		if (!string.IsNullOrEmpty(text))
		{
			await RunImportLogic(text);
		}
	}

	private async Task RunImportLogic(string filePath)
	{
		if (_isBatchProcessing)
		{
			return;
		}
		_isBatchProcessing = true;
		ProgressBar progressBar = new ProgressBar
		{
			Value = 0.0,
			Maximum = 100.0,
			Height = 10.0,
			Margin = new Thickness(0.0, 15.0, 0.0, 5.0)
		};
		TextBlock statusText = new TextBlock
		{
			Text = "AchievementWindow_PreparingRead".GetLocalized(),
			FontSize = 13.0,
			Opacity = 0.8
		};
		StackPanel stackPanel = new StackPanel
		{
			Width = 380.0,
			Spacing = 5.0
		};
		stackPanel.Children.Add(statusText);
		stackPanel.Children.Add(progressBar);
		ContentDialog progressDialog = new ContentDialog
		{
			Title = "AchievementWindow_Importing".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = null,
			XamlRoot = base.Content.XamlRoot
		};
		IAsyncOperation<ContentDialogResult> dialogTask = progressDialog.ShowAsync();
		try
		{
			List<string> lines = new List<string>();
			try
			{
				using FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using StreamReader sr = new StreamReader(fs);
				string text;
				while ((text = await sr.ReadLineAsync()) != null)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						lines.Add(text);
					}
				}
			}
			catch (Exception ex)
			{
				progressDialog.Hide();
				await ShowDialogAsync("AchievementWindow_ReadFailed".GetLocalized(), string.Format("AchievementWindow_FileUnreadable_Format".GetLocalized(), ex.Message));
				return;
			}
			if (lines.Count == 0)
			{
				progressDialog.Hide();
				await ShowDialogAsync("AchievementWindow_EmptyFile".GetLocalized(), "AchievementWindow_EmptyContent".GetLocalized());
				return;
			}
			ImportStats result = await Task.Run(() => ParseAndImport(lines, delegate(double percent, string msg)
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					progressBar.Value = percent;
					statusText.Text = msg;
				});
			}));
			if (result.PendingUpdates.Count > 0)
			{
				statusText.Text = "AchievementWindow_ApplyingChanges".GetLocalized();
				foreach (AchievementUpdateData pendingUpdate in result.PendingUpdates)
				{
					pendingUpdate.Item.CurrentProgress = pendingUpdate.Current;
					pendingUpdate.Item.MaxProgress = pendingUpdate.Max;
					if (pendingUpdate.ShouldComplete)
					{
						pendingUpdate.Item.IsCompleted = true;
						if (pendingUpdate.Item.CompletionTimestamp == 0L)
						{
							pendingUpdate.Item.CompletionTimestamp = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
						}
					}
				}
				foreach (AchievementCategory category in ViewModel.Categories)
				{
					category.RefreshProgress();
				}
				CalculateGlobalStats();
				SaveData();
				ApplyFilters();
				ViewModel.StatusMessage = string.Format("AchievementWindow_ImportSynced_Format".GetLocalized(), result.UpdatedCount);
			}
			else
			{
				ViewModel.StatusMessage = "AchievementWindow_ImportNoChanges".GetLocalized();
			}
			progressDialog.Hide();
			await dialogTask;
			string content = string.Format("AchievementWindow_ImportStats_Format".GetLocalized(), result.TotalScanned, result.SkippedIncomplete, result.UpdatedCount, result.AlreadyDone, result.FailedCount) + (result.Errors.Any() ? ("\n\n" + "AchievementWindow_ImportPartialUnrecognizedHeader".GetLocalized() + "\n" + string.Join("\n", result.Errors.Take(3))) : "");
			await ShowDialogAsync("AchievementWindow_ImportData".GetLocalized(), content);
		}
		catch (Exception ex2)
		{
			progressDialog.Hide();
			await ShowDialogAsync("ErrorTitle".GetLocalized(), string.Format("AchievementWindow_ImportException_Format".GetLocalized(), ex2.Message));
		}
		finally
		{
			_isBatchProcessing = false;
		}
	}

	private ImportStats ParseAndImport(List<string> lines, Action<double, string> reportProgress)
	{
		ImportStats importStats = new ImportStats();
		int count = lines.Count;
		Dictionary<int, AchievementItem> dictionary = new Dictionary<int, AchievementItem>();
		foreach (AchievementCategory category in ViewModel.Categories)
		{
			foreach (AchievementItem achievement in category.Achievements)
			{
				if (achievement.IsGroup)
				{
					foreach (AchievementItem child in achievement.Children)
					{
						dictionary[child.Id] = child;
					}
				}
				else
				{
					dictionary[achievement.Id] = achievement;
				}
			}
		}
		reportProgress(10.0, "AchievementWindow_AnalyzingProgress".GetLocalized());
		for (int i = 0; i < count; i++)
		{
			if (i % 100 == 0)
			{
				reportProgress(10.0 + (double)i / (double)count * 80.0, string.Format("AchievementWindow_ProcessingLine_Format".GetLocalized(), i, count));
			}
			string text = lines[i];
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			string[] array = ((!text.Contains('\t')) ? text.Split(',') : text.Split('\t'));
			if (array.Length < 7 || !int.TryParse(array[0], out var result))
			{
				continue;
			}
			importStats.TotalScanned++;
			int.TryParse(array[5], out var result2);
			int.TryParse(array[6], out var result3);
			bool flag = array[1].Trim() == "已完成";
			if (dictionary.TryGetValue(result, out var value))
			{
				bool flag2 = false;
				if (result2 > value.CurrentProgress)
				{
					flag2 = true;
				}
				if (flag && !value.IsCompleted)
				{
					flag2 = true;
				}
				if (flag2)
				{
					importStats.PendingUpdates.Add(new AchievementUpdateData
					{
						Item = value,
						ShouldComplete = flag,
						Current = result2,
						Max = ((value.MaxProgress > 0) ? value.MaxProgress : result3)
					});
					importStats.UpdatedCount++;
				}
				else
				{
					importStats.AlreadyDone++;
				}
			}
			else
			{
				importStats.FailedCount++;
				if (importStats.Errors.Count < 5)
				{
					importStats.Errors.Add(string.Format("AchievementWindow_IdNotFoundInDb_Format".GetLocalized(), result));
				}
			}
		}
		reportProgress(95.0, "AchievementWindow_RefreshingUI".GetLocalized());
		return importStats;
	}

	private async void OnYaeImportClick(object sender, RoutedEventArgs e)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 12.0,
			MaxWidth = 400.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = "AchievementWindow_FollowSteps".GetLocalized(),
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(new TextBlock
		{
			Text = "AchievementWindow_YaeGuideSteps".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			Foreground = new SolidColorBrush(Colors.LightGray)
		});
		await new ContentDialog
		{
			Title = "AchievementWindow_YaeGuideTitle".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "GotItBtn".GetLocalized(),
			XamlRoot = base.Content.XamlRoot
		}.ShowAsync();
	}

	private async void OnUiafImportClick(object sender, RoutedEventArgs e)
	{
		string text = await FilePickerService.PickOpenFileAsync(this, new(string, string[])[1] { ("Common_JsonFile".GetLocalized(), new string[1] { ".json" }) }, PickerLocationId.Desktop, delegate(string msg)
		{
			ShowDialogAsync("ErrorTitle".GetLocalized(), msg);
		});
		if (string.IsNullOrEmpty(text) || _isBatchProcessing)
		{
			return;
		}
		_isBatchProcessing = true;
		ViewModel.StatusMessage = "AchievementWindow_ReadingUIAF".GetLocalized();
		try
		{
			UiafData uiafData = JsonSerializer.Deserialize<UiafData>(await File.ReadAllTextAsync(text));
			if (uiafData == null || uiafData.List == null)
			{
				await ShowDialogAsync("ErrorTitle".GetLocalized(), "AchievementWindow_InvalidUiafFormat".GetLocalized());
				return;
			}
			int num = ApplyUiafData(uiafData);
			ViewModel.StatusMessage = string.Format("AchievementWindow_UiafDoneStatus_Format".GetLocalized(), num);
			await ShowDialogAsync("AchievementWindow_ImportData".GetLocalized(), string.Format("AchievementWindow_UiafSuccessDialog_Format".GetLocalized(), num));
		}
		catch (Exception ex)
		{
			await ShowDialogAsync("AchievementWindow_ImportFailed".GetLocalized(), string.Format("AchievementWindow_UiafParseException_Format".GetLocalized(), ex.Message));
		}
		finally
		{
			_isBatchProcessing = false;
		}
	}

	private int ApplyUiafData(UiafData uiafData)
	{
		Dictionary<int, AchievementItem> dictionary = new Dictionary<int, AchievementItem>();
		foreach (AchievementCategory category in ViewModel.Categories)
		{
			foreach (AchievementItem achievement in category.Achievements)
			{
				if (achievement.IsGroup)
				{
					foreach (AchievementItem child in achievement.Children)
					{
						dictionary[child.Id] = child;
					}
				}
				else
				{
					dictionary[achievement.Id] = achievement;
				}
			}
		}
		int num = 0;
		foreach (UiafItem item in uiafData.List)
		{
			if (!dictionary.TryGetValue(item.Id, out var value))
			{
				continue;
			}
			bool flag = item.Status == 2 || item.Status == 3;
			if (item.Current <= value.CurrentProgress && (!flag || value.IsCompleted))
			{
				continue;
			}
			value.CurrentProgress = item.Current;
			if (flag)
			{
				value.IsCompleted = true;
				if (item.Timestamp > 0)
				{
					value.CompletionTimestamp = item.Timestamp;
				}
				else if (value.CompletionTimestamp == 0L)
				{
					value.CompletionTimestamp = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
				}
			}
			num++;
		}
		foreach (AchievementCategory category2 in ViewModel.Categories)
		{
			category2.RefreshProgress();
		}
		CalculateGlobalStats();
		SaveData();
		ApplyFilters();
		return num;
	}

	private async void OnYaeReadClick(object sender, RoutedEventArgs e)
	{
		if (_isBatchProcessing)
		{
			return;
		}
		string text = (await App.GetService<ILocalSettingsService>().ReadSettingAsync("GameInstallationPath")) as string;
		string gameExe = null;
		if (!string.IsNullOrWhiteSpace(text))
		{
			string directory = text.Trim().Trim('"');
			if (Directory.Exists(directory))
			{
				foreach (string item in await GameExeManager.GetExeNamesAsync())
				{
					string text2 = Path.Combine(directory, item);
					if (File.Exists(text2))
					{
						gameExe = text2;
						break;
					}
				}
			}
		}
		if (!string.IsNullOrEmpty(gameExe))
		{
			_isBatchProcessing = true;
			ViewModel.StatusMessage = "AchievementWindow_ReadingFromGame".GetLocalized();
			try
			{
				try
				{
					YaeUiafResult yaeUiafResult = await YaeAchievementReader.ReadAchievementsAsync(gameExe);
					if (yaeUiafResult == null || yaeUiafResult.List.Count == 0)
					{
						ViewModel.StatusMessage = "AchievementWindow_YaeEmptyResult".GetLocalized();
						await ShowDialogAsync("AchievementWindow_ImportResultTitle".GetLocalized(), "AchievementWindow_YaeEmptyResult".GetLocalized());
						return;
					}
					UiafData uiafData = new UiafData
					{
						Info = new UiafInfo
						{
							ExportApp = (yaeUiafResult.Info?.ExportApp ?? "FufuLauncher"),
							ExportAppVersion = (yaeUiafResult.Info?.ExportAppVersion ?? "1.0.0"),
							UiafVersion = "v1.1",
							ExportTimestamp = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds()
						},
						List = yaeUiafResult.List.Select((YaeUiafItem item) => new UiafItem
						{
							Id = item.Id,
							Current = item.Current,
							Status = item.Status,
							Timestamp = item.Timestamp
						}).ToList()
					};
					int num = ApplyUiafData(uiafData);
					ViewModel.StatusMessage = string.Format("AchievementWindow_YaeReadDone".GetLocalized(), yaeUiafResult.List.Count, num);
					await ShowDialogAsync("AchievementWindow_ImportSuccessTitle".GetLocalized(), string.Format("AchievementWindow_YaeReadDone".GetLocalized(), yaeUiafResult.List.Count, num));
				}
				catch (Exception ex)
				{
					ViewModel.StatusMessage = "AchievementWindow_YaeReadFailed".GetLocalized();
					await ShowDialogAsync("AchievementWindow_ImportFailed".GetLocalized(), ex.Message);
				}
				return;
			}
			finally
			{
				_isBatchProcessing = false;
			}
		}
		await ShowDialogAsync("ErrorTitle".GetLocalized(), "AchievementWindow_YaeNoGamePath".GetLocalized());
	}

	private async void OnUiafExportClick(object sender, RoutedEventArgs e)
	{
		string text = await FilePickerService.PickSaveFileAsync(this, new(string, string[])[1] { ("Common_JsonFile".GetLocalized(), new string[1] { ".json" }) }, $"UIAF_Export_{DateTime.Now:yyyyMMdd_HHmmss}", PickerLocationId.Desktop, delegate(string msg)
		{
			ShowDialogAsync("ErrorTitle".GetLocalized(), msg);
		});
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		ViewModel.StatusMessage = "AchievementWindow_GeneratingUIAF".GetLocalized();
		try
		{
			long num = ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds();
			UiafData uiafData = new UiafData
			{
				Info = new UiafInfo
				{
					ExportApp = "FufuLauncher",
					ExportAppVersion = $"{Assembly.GetEntryAssembly()?.GetName().Version}",
					UiafVersion = "v1.1",
					ExportTimestamp = num
				},
				List = new List<UiafItem>()
			};
			foreach (AchievementCategory category in ViewModel.Categories)
			{
				foreach (AchievementItem achievement in category.Achievements)
				{
					if (achievement.IsGroup)
					{
						foreach (AchievementItem child in achievement.Children)
						{
							UiafItem uiafItem = CreateUiafItem(child, num);
							if (uiafItem != null)
							{
								uiafData.List.Add(uiafItem);
							}
						}
					}
					else
					{
						UiafItem uiafItem2 = CreateUiafItem(achievement, num);
						if (uiafItem2 != null)
						{
							uiafData.List.Add(uiafItem2);
						}
					}
				}
			}
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				WriteIndented = true
			};
			string contents = JsonSerializer.Serialize(uiafData, options);
			await File.WriteAllTextAsync(text, contents);
			ViewModel.StatusMessage = "AchievementWindow_UIAFExportDone".GetLocalized();
			await ShowDialogAsync("AchievementWindow_ExportSuccess".GetLocalized(), "AchievementWindow_UiafExportSuccessMsg".GetLocalized());
		}
		catch (Exception ex)
		{
			await ShowDialogAsync("AchievementWindow_ExportFailed".GetLocalized(), string.Format("AchievementWindow_UiafExportError_Format".GetLocalized(), ex.Message));
		}
	}

	private UiafItem CreateUiafItem(AchievementItem item, long defaultTimestamp)
	{
		int num = 1;
		if (item.IsCompleted)
		{
			num = 3;
		}
		else if (item.CurrentProgress >= item.MaxProgress && item.MaxProgress > 0)
		{
			num = 2;
		}
		if (num == 1 && item.CurrentProgress == 0)
		{
			return null;
		}
		return new UiafItem
		{
			Id = item.Id,
			Current = item.CurrentProgress,
			Status = num,
			Timestamp = ((item.CompletionTimestamp > 0) ? item.CompletionTimestamp : defaultTimestamp)
		};
	}

	public AchievementWindow()
	{
		InitializeComponent();
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		string dataDir = AppPaths.DataDir;
		_archivesDir = Path.Combine(dataDir, "archives");
		try
		{
			if (!Directory.Exists(_archivesDir))
			{
				Directory.CreateDirectory(_archivesDir);
			}
		}
		catch (Exception)
		{
			_archivesDir = dataDir;
		}
		_profileRecordPath = Path.Combine(dataDir, "current_profile.txt");
		if (File.Exists(_profileRecordPath))
		{
			CurrentProfileName = File.ReadAllText(_profileRecordPath).Trim();
		}
		else
		{
			CurrentProfileName = "AchievementWindow_UnnamedProfile".GetLocalized();
		}
		_workFilePath = Path.Combine(dataDir, "achievements.db");
		_assetsFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "achievements.json");
		_achievementRepo = App.GetService<AchievementRepository>();
		LoadData();
		StartLocalServer();
		base.Closed += delegate
		{
			_keepRunning = false;
			_listener?.Close();
		};
		ViewModel.PropertyChanged += ViewModel_PropertyChanged;
	}

	[DllImport("user32.dll")]
	private static extern bool SetWindowText(nint hWnd, string text);

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/AchievementWindow.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 5:
			target.As<Button>().Click += OnSearchGuideClick;
			break;
		case 16:
			AchievementLayoutRoot = target.As<Grid>();
			break;
		case 17:
			CompactAchievementLayout = target.As<VisualState>();
			break;
		case 18:
			WideAchievementLayout = target.As<VisualState>();
			break;
		case 19:
			AppTitleBar = target.As<Grid>();
			break;
		case 20:
			AchievementFilterBar = target.As<Grid>();
			break;
		case 21:
			AchievementWorkspace = target.As<SplitView>();
			break;
		case 22:
			target.As<Button>().Click += OnYaeReadClick;
			break;
		case 23:
			target.As<Button>().Click += OnImportClick;
			break;
		case 24:
			target.As<Button>().Click += OnUiafImportClick;
			break;
		case 25:
			target.As<Button>().Click += OnUiafExportClick;
			break;
		case 26:
			target.As<Button>().Click += OnExportClick;
			break;
		case 27:
			target.As<Button>().Click += OnArchiveManageClick;
			break;
		case 28:
			target.As<Button>().Click += OnUpdateDbClick;
			break;
		case 30:
			CategoryGridView = target.As<GridView>();
			CategoryGridView.ItemClick += OnCategoryGridItemClick;
			break;
		case 31:
			DetailView = target.As<Grid>();
			break;
		case 32:
			DetailTrans = target.As<TranslateTransform>();
			break;
		case 33:
			target.As<ListView>().SelectionChanged += OnCategorySelectionChanged;
			break;
		case 48:
			target.As<Button>().Click += OnSearchGuideClick;
			break;
		case 62:
			GridTrans = target.As<TranslateTransform>();
			break;
		case 70:
			AchievementOperationsButton = target.As<Button>();
			AchievementOperationsButton.Click += OnToggleOperationsClick;
			break;
		case 74:
			target.As<Button>().Click += OnToggleViewMode;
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
			AchievementWindow_obj1_Bindings achievementWindow_obj1_Bindings = new AchievementWindow_obj1_Bindings();
			result = achievementWindow_obj1_Bindings;
			achievementWindow_obj1_Bindings.SetDataRoot(this);
			Bindings = achievementWindow_obj1_Bindings;
			obj.Activated += achievementWindow_obj1_Bindings.Activated;
			break;
		}
		case 3:
		{
			Grid grid5 = (Grid)target;
			AchievementWindow_obj3_Bindings achievementWindow_obj3_Bindings = new AchievementWindow_obj3_Bindings();
			result = achievementWindow_obj3_Bindings;
			achievementWindow_obj3_Bindings.SetDataRoot(grid5.DataContext);
			grid5.DataContextChanged += achievementWindow_obj3_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid5, achievementWindow_obj3_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid5, achievementWindow_obj3_Bindings);
			break;
		}
		case 36:
		{
			Grid grid4 = (Grid)target;
			AchievementWindow_obj36_Bindings achievementWindow_obj36_Bindings = new AchievementWindow_obj36_Bindings();
			result = achievementWindow_obj36_Bindings;
			achievementWindow_obj36_Bindings.SetDataRoot(grid4.DataContext);
			grid4.DataContextChanged += achievementWindow_obj36_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid4, achievementWindow_obj36_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid4, achievementWindow_obj36_Bindings);
			break;
		}
		case 47:
		{
			Grid grid3 = (Grid)target;
			AchievementWindow_obj47_Bindings achievementWindow_obj47_Bindings = new AchievementWindow_obj47_Bindings();
			result = achievementWindow_obj47_Bindings;
			achievementWindow_obj47_Bindings.SetDataRoot(grid3.DataContext);
			grid3.DataContextChanged += achievementWindow_obj47_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid3, achievementWindow_obj47_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid3, achievementWindow_obj47_Bindings);
			break;
		}
		case 57:
		{
			Grid grid2 = (Grid)target;
			AchievementWindow_obj57_Bindings achievementWindow_obj57_Bindings = new AchievementWindow_obj57_Bindings();
			result = achievementWindow_obj57_Bindings;
			achievementWindow_obj57_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += achievementWindow_obj57_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, achievementWindow_obj57_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, achievementWindow_obj57_Bindings);
			break;
		}
		case 64:
		{
			Grid grid = (Grid)target;
			AchievementWindow_obj64_Bindings achievementWindow_obj64_Bindings = new AchievementWindow_obj64_Bindings();
			result = achievementWindow_obj64_Bindings;
			achievementWindow_obj64_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += achievementWindow_obj64_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, achievementWindow_obj64_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, achievementWindow_obj64_Bindings);
			break;
		}
		}
		return result;
	}
}
