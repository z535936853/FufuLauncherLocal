using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Models.CycleChallenge.Mapping;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views.Controls.CycleChallenge;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_Controls_CycleChallenge_SpiralAbyssPanelWinRTTypeDetails))]
public sealed class StygianPanel : UserControl, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IStygianPanel_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IStygianPanel_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(ItemsRepeater obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(RemoteImage obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Source = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(AvatarCard obj, int value)
		{
			obj.AvatarId = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.CharacterName = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.IconUrl = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_UIElement_Opacity(UIElement obj, double value)
		{
			obj.Opacity = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(AvatarCard obj, int value)
		{
			obj.Rarity = value;
		}

		public static void Set_Microsoft_UI_Xaml_FrameworkElement_Tag(FrameworkElement obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.Tag = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(AvatarCard obj, int value)
		{
			obj.Level = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class StygianPanel_obj9_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IStygianPanel_Bindings
	{
		private StygianBling dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj9;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 9)
			{
				obj9 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj9.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<StygianBling>(), 1 << phase);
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
				dataRoot = newDataRoot.As<StygianBling>();
				return true;
			}
			return false;
		}

		private void Update_(StygianBling obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_IconOpacity(obj.IconOpacity, phase);
				Update_Rarity(obj.Rarity, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj9.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj9.Target as AvatarCard, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj9.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj9.Target as AvatarCard, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj9.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj9.Target as AvatarCard, obj, null);
			}
		}

		private void Update_IconOpacity(double obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj9.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Opacity(obj9.Target as AvatarCard, obj);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj9.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj9.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class StygianPanel_obj18_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IStygianPanel_Bindings
	{
		private StygianBestAvatar dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj18;

		private AvatarCard obj19;

		private TextBlock obj20;

		private TextBlock obj21;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 18:
				obj18 = new WeakReference(target.As<StackPanel>());
				break;
			case 19:
				obj19 = target.As<AvatarCard>();
				break;
			case 20:
				obj20 = target.As<TextBlock>();
				break;
			case 21:
				obj21 = target.As<TextBlock>();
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
					StackPanel stackPanel = obj18.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<StygianBestAvatar>(), 1 << phase);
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
				dataRoot = newDataRoot.As<StygianBestAvatar>();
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

		private void Update_(StygianBestAvatar obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_TypeText(obj.TypeText, phase);
				Update_HasTypeText(obj.HasTypeText, phase);
				Update_ValueText(obj.ValueText, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj19, obj);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj19, obj, null);
			}
		}

		private void Update_TypeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj20, obj, null);
			}
		}

		private void Update_HasTypeText(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj20, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj21, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class StygianPanel_obj24_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IStygianPanel_Bindings
	{
		private StygianAvatar dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj24;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 24)
			{
				obj24 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj24.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<StygianAvatar>(), 1 << phase);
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
				dataRoot = newDataRoot.As<StygianAvatar>();
				return true;
			}
			return false;
		}

		private void Update_(StygianAvatar obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_AvatarId(obj.AvatarId, phase);
				Update_DisplayName(obj.DisplayName, phase);
				Update_IconUrl(obj.IconUrl, phase);
				Update_Level(obj.Level, phase);
				Update_Rarity(obj.Rarity, phase);
			}
		}

		private void Update_AvatarId(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj24.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_AvatarId(obj24.Target as AvatarCard, obj);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj24.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj24.Target as AvatarCard, obj, null);
			}
		}

		private void Update_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj24.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj24.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Level(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj24.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Level(obj24.Target as AvatarCard, obj);
			}
		}

		private void Update_Rarity(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj24.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj24.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class StygianPanel_obj12_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IStygianPanel_Bindings
	{
		private StygianChallenge dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj12;

		private RichTextBlock obj13;

		private StackPanel obj14;

		private StackPanel obj15;

		private ItemsControl obj16;

		private ItemsControl obj22;

		private RemoteImage obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private TextBlock obj28;

		private TextBlock obj29;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 12:
				obj12 = new WeakReference(target.As<Border>());
				break;
			case 13:
				obj13 = target.As<RichTextBlock>();
				break;
			case 14:
				obj14 = target.As<StackPanel>();
				break;
			case 15:
				obj15 = target.As<StackPanel>();
				break;
			case 16:
				obj16 = target.As<ItemsControl>();
				break;
			case 22:
				obj22 = target.As<ItemsControl>();
				break;
			case 25:
				obj25 = target.As<RemoteImage>();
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
				obj29 = target.As<TextBlock>();
				break;
			case 17:
			case 18:
			case 19:
			case 20:
			case 21:
			case 23:
			case 24:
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
					Border border = obj12.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<StygianChallenge>(), 1 << phase);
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
				dataRoot = newDataRoot.As<StygianChallenge>();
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

		private void Update_(StygianChallenge obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Monster(obj.Monster, phase);
				Update_HasTeam(obj.HasTeam, phase);
				Update_HasBestAvatars(obj.HasBestAvatars, phase);
				Update_BestAvatars(obj.BestAvatars, phase);
				Update_Team(obj.Team, phase);
				Update_TimeText(obj.TimeText, phase);
				Update_DisplayName(obj.DisplayName, phase);
			}
		}

		private void Update_Monster(StygianMonster obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Monster_HasDescriptions(obj.HasDescriptions, phase);
				Update_Monster_IconUrl(obj.IconUrl, phase);
				Update_Monster_IsPresent(obj.IsPresent, phase);
				Update_Monster_DisplayName(obj.DisplayName, phase);
				Update_Monster_LevelText(obj.LevelText, phase);
				Update_Monster_HasLevel(obj.HasLevel, phase);
			}
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_FrameworkElement_Tag(obj13, obj, null);
			}
		}

		private void Update_Monster_HasDescriptions(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasTeam(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasBestAvatars(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_BestAvatars(IReadOnlyList<StygianBestAvatar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj16, obj, null);
			}
		}

		private void Update_Team(IReadOnlyList<StygianAvatar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj22, obj, null);
			}
		}

		private void Update_Monster_IconUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj25, obj, null);
			}
		}

		private void Update_Monster_IsPresent(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj25, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_TimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_Monster_DisplayName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj28, obj, null);
			}
		}

		private void Update_Monster_LevelText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}

		private void Update_Monster_HasLevel(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj29, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class StygianPanel_obj1_Bindings : IComponentConnector, IStygianPanel_Bindings
	{
		private StygianPanel dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private StackPanel obj2;

		private StackPanel obj3;

		private TextBlock obj4;

		private StackPanel obj5;

		private Border obj6;

		private ItemsControl obj7;

		private ItemsRepeater obj10;

		private TextBlock obj30;

		private TextBlock obj31;

		private RemoteImage obj32;

		private TextBlock obj33;

		private ToggleButton obj34;

		private ToggleButton obj35;

		private TextBlock obj36;

		private StackPanel obj37;

		private TextBlock obj38;

		private TextBlock obj39;

		private TextBlock obj40;

		private TextBlock obj41;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 2:
				obj2 = target.As<StackPanel>();
				break;
			case 3:
				obj3 = target.As<StackPanel>();
				break;
			case 4:
				obj4 = target.As<TextBlock>();
				break;
			case 5:
				obj5 = target.As<StackPanel>();
				break;
			case 6:
				obj6 = target.As<Border>();
				break;
			case 7:
				obj7 = target.As<ItemsControl>();
				break;
			case 10:
				obj10 = target.As<ItemsRepeater>();
				break;
			case 30:
				obj30 = target.As<TextBlock>();
				break;
			case 31:
				obj31 = target.As<TextBlock>();
				break;
			case 32:
				obj32 = target.As<RemoteImage>();
				break;
			case 33:
				obj33 = target.As<TextBlock>();
				break;
			case 34:
				obj34 = target.As<ToggleButton>();
				break;
			case 35:
				obj35 = target.As<ToggleButton>();
				break;
			case 36:
				obj36 = target.As<TextBlock>();
				break;
			case 37:
				obj37 = target.As<StackPanel>();
				break;
			case 38:
				obj38 = target.As<TextBlock>();
				break;
			case 39:
				obj39 = target.As<TextBlock>();
				break;
			case 40:
				obj40 = target.As<TextBlock>();
				break;
			case 41:
				obj41 = target.As<TextBlock>();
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
		}

		public void DisconnectUnloadedObject(int connectionId)
		{
			throw new ArgumentException("No unloadable elements to disconnect.");
		}

		public bool SetDataRoot(object newDataRoot)
		{
			if (newDataRoot != null)
			{
				dataRoot = newDataRoot.As<StygianPanel>();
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

		private void Update_(StygianPanel obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Display(obj.Display, phase);
				Update_Mode(obj.Mode, phase);
				Update_ShowModeEmpty(obj.ShowModeEmpty, phase);
				Update_IsSoloSelected(obj.IsSoloSelected, phase);
				Update_IsCoopSelected(obj.IsCoopSelected, phase);
				Update_ShowNoCoopHint(obj.ShowNoCoopHint, phase);
			}
		}

		private void Update_Display(HardChallengeDisplay obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Display_HasState(obj.HasState, phase);
				Update_Display_ShowContent(obj.ShowContent, phase);
				Update_Display_HasBlings(obj.HasBlings, phase);
				Update_Display_Blings(obj.Blings, phase);
				Update_Display_HasScheduleName(obj.HasScheduleName, phase);
				Update_Display_PeriodText(obj.PeriodText, phase);
				Update_Display_HasPeriod(obj.HasPeriod, phase);
				Update_Display_ScheduleName(obj.ScheduleName, phase);
				Update_Display_StateTitle(obj.StateTitle, phase);
				Update_Display_StateDetail(obj.StateDetail, phase);
				Update_Display_HasStateDetail(obj.HasStateDetail, phase);
			}
		}

		private void Update_Display_HasState(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj2, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_ShowContent(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj3, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Mode(StygianMode obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Mode_EmptyText(obj.EmptyText, phase);
				Update_Mode_HasChallenges(obj.HasChallenges, phase);
				Update_Mode_Challenges(obj.Challenges, phase);
				Update_Mode_ExtremeValueText(obj.ExtremeValueText, phase);
				Update_Mode_BestTimeText(obj.BestTimeText, phase);
				Update_Mode_DifficultyIconPath(obj.DifficultyIconPath, phase);
				Update_Mode_HasDifficultyIcon(obj.HasDifficultyIcon, phase);
				Update_Mode_DifficultyName(obj.DifficultyName, phase);
			}
		}

		private void Update_Mode_EmptyText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj4, obj, null);
			}
		}

		private void Update_ShowModeEmpty(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj4, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Mode_HasChallenges(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj5, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasBlings(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj6, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_Blings(IReadOnlyList<StygianBling> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj7, obj, null);
			}
		}

		private void Update_Mode_Challenges(IReadOnlyList<StygianChallenge> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsRepeater_ItemsSource(obj10, obj, null);
			}
		}

		private void Update_Mode_ExtremeValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj30, obj, null);
			}
		}

		private void Update_Mode_BestTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
			}
		}

		private void Update_Mode_DifficultyIconPath(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_RemoteImage_Source(obj32, obj, null);
			}
		}

		private void Update_Mode_HasDifficultyIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Mode_DifficultyName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj33, obj, null);
			}
		}

		private void Update_IsSoloSelected(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj34, obj, null);
			}
		}

		private void Update_IsCoopSelected(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj35, obj, null);
			}
		}

		private void Update_ShowNoCoopHint(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj36, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_HasScheduleName(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj37, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_PeriodText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj38, obj, null);
			}
		}

		private void Update_Display_HasPeriod(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj38, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Display_ScheduleName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj39, obj, null);
			}
		}

		private void Update_Display_StateTitle(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj40, obj, null);
			}
		}

		private void Update_Display_StateDetail(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
			}
		}

		private void Update_Display_HasStateDetail(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj41, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}
	}

	private HardChallengeDisplay _display = HardChallengeDisplay.CreateState(StygianDisplayState.NotParticipated);

	private bool _showCoop;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton SoloChip;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ToggleButton CoopChip;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IStygianPanel_Bindings Bindings;

	public HardChallengeDisplay Display => _display;

	public string? Region { get; set; }

	public StygianMode Mode
	{
		get
		{
			if (!_showCoop)
			{
				return _display.Solo;
			}
			return _display.Coop;
		}
	}

	public bool IsSoloSelected
	{
		get
		{
			if (_display.ShowContent)
			{
				return !_showCoop;
			}
			return false;
		}
	}

	public bool IsCoopSelected
	{
		get
		{
			if (_display.ShowContent)
			{
				return _showCoop;
			}
			return false;
		}
	}

	public bool ShowNoCoopHint
	{
		get
		{
			if (_display.ShowContent)
			{
				return !_display.HasCoopData;
			}
			return false;
		}
	}

	public bool ShowModeEmpty
	{
		get
		{
			if (_display.ShowContent)
			{
				return !Mode.HasData;
			}
			return false;
		}
	}

	public StygianPanel()
	{
		InitializeComponent();
	}

	public void Show(string payloadJson)
	{
		HardChallengeDisplay display;
		try
		{
			display = HardChallengeMapper.Parse(payloadJson, Region);
		}
		catch (Exception ex)
		{
			display = HardChallengeDisplay.CreateError(ex.Message);
		}
		SetDisplay(display);
	}

	private void SetDisplay(HardChallengeDisplay display)
	{
		_display = display;
		_showCoop = !display.Solo.HasData && display.Coop.HasData;
		SoloChip.IsEnabled = display.Solo.HasData;
		CoopChip.IsEnabled = display.Coop.HasData;
		ToolTipService.SetToolTip(CoopChip, display.HasCoopData ? null : "Stygian_NoCoopData".GetLocalized());
		RefreshBindings();
	}

	private void RefreshBindings()
	{
		try
		{
			Bindings.Update();
		}
		catch (Exception)
		{
		}
		SoloChip.IsChecked = IsSoloSelected;
		CoopChip.IsChecked = IsCoopSelected;
	}

	private void OnSoloChipClick(object sender, RoutedEventArgs e)
	{
		if (!_display.Solo.HasData)
		{
			RefreshBindings();
			return;
		}
		_showCoop = false;
		RefreshBindings();
	}

	private void OnCoopChipClick(object sender, RoutedEventArgs e)
	{
		if (!_display.HasCoopData)
		{
			RefreshBindings();
			return;
		}
		_showCoop = true;
		RefreshBindings();
	}

	private void OnMonsterDescriptionLoaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is RichTextBlock { Tag: StygianMonster tag } richTextBlock))
		{
			return;
		}
		try
		{
			CycleChallengeRichTextParser.Apply(richTextBlock, tag.Descriptions);
		}
		catch (Exception)
		{
			richTextBlock.Blocks.Clear();
			Paragraph paragraph = new Paragraph();
			paragraph.Inlines.Add(new Run
			{
				Text = string.Join(Environment.NewLine, tag.Descriptions)
			});
			richTextBlock.Blocks.Add(paragraph);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Controls/CycleChallenge/StygianPanel.xaml");
			Application.LoadComponent(this, resourceLocator, ComponentResourceLocation.Application);
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 13:
			target.As<RichTextBlock>().Loaded += OnMonsterDescriptionLoaded;
			break;
		case 34:
			SoloChip = target.As<ToggleButton>();
			SoloChip.Click += OnSoloChipClick;
			break;
		case 35:
			CoopChip = target.As<ToggleButton>();
			CoopChip.Click += OnCoopChipClick;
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
			UserControl obj = (UserControl)target;
			StygianPanel_obj1_Bindings stygianPanel_obj1_Bindings = new StygianPanel_obj1_Bindings();
			result = stygianPanel_obj1_Bindings;
			stygianPanel_obj1_Bindings.SetDataRoot(this);
			stygianPanel_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = stygianPanel_obj1_Bindings;
			obj.Loading += stygianPanel_obj1_Bindings.Loading;
			break;
		}
		case 9:
		{
			AvatarCard avatarCard2 = (AvatarCard)target;
			StygianPanel_obj9_Bindings stygianPanel_obj9_Bindings = new StygianPanel_obj9_Bindings();
			result = stygianPanel_obj9_Bindings;
			stygianPanel_obj9_Bindings.SetDataRoot(avatarCard2.DataContext);
			avatarCard2.DataContextChanged += stygianPanel_obj9_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard2, stygianPanel_obj9_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard2, stygianPanel_obj9_Bindings);
			break;
		}
		case 12:
		{
			Border border = (Border)target;
			StygianPanel_obj12_Bindings stygianPanel_obj12_Bindings = new StygianPanel_obj12_Bindings();
			result = stygianPanel_obj12_Bindings;
			stygianPanel_obj12_Bindings.SetDataRoot(border.DataContext);
			stygianPanel_obj12_Bindings.SetConverterLookupRoot(this);
			border.DataContextChanged += stygianPanel_obj12_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, stygianPanel_obj12_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, stygianPanel_obj12_Bindings);
			break;
		}
		case 18:
		{
			StackPanel stackPanel = (StackPanel)target;
			StygianPanel_obj18_Bindings stygianPanel_obj18_Bindings = new StygianPanel_obj18_Bindings();
			result = stygianPanel_obj18_Bindings;
			stygianPanel_obj18_Bindings.SetDataRoot(stackPanel.DataContext);
			stygianPanel_obj18_Bindings.SetConverterLookupRoot(this);
			stackPanel.DataContextChanged += stygianPanel_obj18_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, stygianPanel_obj18_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, stygianPanel_obj18_Bindings);
			break;
		}
		case 24:
		{
			AvatarCard avatarCard = (AvatarCard)target;
			StygianPanel_obj24_Bindings stygianPanel_obj24_Bindings = new StygianPanel_obj24_Bindings();
			result = stygianPanel_obj24_Bindings;
			stygianPanel_obj24_Bindings.SetDataRoot(avatarCard.DataContext);
			avatarCard.DataContextChanged += stygianPanel_obj24_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard, stygianPanel_obj24_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard, stygianPanel_obj24_Bindings);
			break;
		}
		}
		return result;
	}
}
