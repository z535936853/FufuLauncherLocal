using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using FufuLauncher.Views.Controls.CycleChallenge;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.Web.WebView2.Core;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class DataPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IDataPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IDataPage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(Control obj, bool value)
		{
			obj.IsEnabled = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.IconUrl = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(AvatarCard obj, int value)
		{
			obj.Rarity = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Border_Background(Border obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Background = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(Selector obj, int value)
		{
			obj.SelectedIndex = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(DependencyObject obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			ToolTipService.SetToolTip(obj, value);
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(RangeBase obj, double value)
		{
			obj.Value = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Control_Foreground(Control obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Foreground = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(TextBlock obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Foreground = value;
		}

		public static void Set_Microsoft_UI_Xaml_Media_ImageBrush_ImageSource(ImageBrush obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.ImageSource = value;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.CharacterName = value ?? string.Empty;
		}

		public static void Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Caption(AvatarCard obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Caption = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(IconElement obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Foreground = value;
		}

		public static void Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(Shape obj, Brush value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Brush)XamlBindingHelper.ConvertValue(typeof(Brush), targetNullValue);
			}
			obj.Fill = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj8_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcCharacterDetail dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj8;

		private GridView obj9;

		private StackPanel obj10;

		private StackPanel obj11;

		private StackPanel obj12;

		private TextBlock obj13;

		private TextBlock obj14;

		private GridView obj15;

		private GridView obj16;

		private ItemsControl obj17;

		private StackPanel obj18;

		private StackPanel obj19;

		private ItemsControl obj20;

		private ItemsControl obj21;

		private ItemsControl obj22;

		private AvatarCard obj23;

		private Border obj24;

		private Border obj25;

		private TextBlock obj26;

		private TextBlock obj27;

		private TextBlock obj28;

		private TextBlock obj29;

		private TextBlock obj30;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 8:
				obj8 = new WeakReference(target.As<ScrollViewer>());
				break;
			case 9:
				obj9 = target.As<GridView>();
				break;
			case 10:
				obj10 = target.As<StackPanel>();
				break;
			case 11:
				obj11 = target.As<StackPanel>();
				break;
			case 12:
				obj12 = target.As<StackPanel>();
				break;
			case 13:
				obj13 = target.As<TextBlock>();
				break;
			case 14:
				obj14 = target.As<TextBlock>();
				break;
			case 15:
				obj15 = target.As<GridView>();
				break;
			case 16:
				obj16 = target.As<GridView>();
				break;
			case 17:
				obj17 = target.As<ItemsControl>();
				break;
			case 18:
				obj18 = target.As<StackPanel>();
				break;
			case 19:
				obj19 = target.As<StackPanel>();
				break;
			case 20:
				obj20 = target.As<ItemsControl>();
				break;
			case 21:
				obj21 = target.As<ItemsControl>();
				break;
			case 22:
				obj22 = target.As<ItemsControl>();
				break;
			case 23:
				obj23 = target.As<AvatarCard>();
				break;
			case 24:
				obj24 = target.As<Border>();
				break;
			case 25:
				obj25 = target.As<Border>();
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
			case 30:
				obj30 = target.As<TextBlock>();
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
					ScrollViewer scrollViewer = obj8.Target as ScrollViewer;
					if (scrollViewer != null)
					{
						scrollViewer.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcCharacterDetail>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcCharacterDetail>();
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

		private void Update_(DcCharacterDetail obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Metrics(obj.Metrics, phase);
				Update_HasInsights(obj.HasInsights, phase);
				Update_HasConstellations(obj.HasConstellations, phase);
				Update_HasTeams(obj.HasTeams, phase);
				Update_WishSummary(obj.WishSummary, phase);
				Update_HasWishSummary(obj.HasWishSummary, phase);
				Update_RerunSummary(obj.RerunSummary, phase);
				Update_HasRerunSummary(obj.HasRerunSummary, phase);
				Update_BannerHistory(obj.BannerHistory, phase);
				Update_HasBannerHistory(obj.HasBannerHistory, phase);
				Update_Teams(obj.Teams, phase);
				Update_Constellations(obj.Constellations, phase);
				Update_HasWeapons(obj.HasWeapons, phase);
				Update_HasArtifacts(obj.HasArtifacts, phase);
				Update_Artifacts(obj.Artifacts, phase);
				Update_Weapons(obj.Weapons, phase);
				Update_Insights(obj.Insights, phase);
				Update_Avatar(obj.Avatar, phase);
				Update_Star(obj.Star, phase);
				Update_StarTag(obj.StarTag, phase);
				Update_TierTag(obj.TierTag, phase);
				Update_MetaScoreText(obj.MetaScoreText, phase);
				Update_TierText(obj.TierText, phase);
				Update_StarText(obj.StarText, phase);
				Update_Name(obj.Name, phase);
				Update_SubtitleText(obj.SubtitleText, phase);
			}
		}

		private void Update_Metrics(List<DcKpiTile> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj9, obj, null);
			}
		}

		private void Update_HasInsights(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj10, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasConstellations(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj11, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasTeams(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj12, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_WishSummary(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj13, obj, null);
			}
		}

		private void Update_HasWishSummary(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj13, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_RerunSummary(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj14, obj, null);
			}
		}

		private void Update_HasRerunSummary(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj14, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_BannerHistory(List<DcNamedIcon> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj15, obj, null);
			}
		}

		private void Update_HasBannerHistory(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj15, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Teams(List<DcTeamCard> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj16, obj, null);
			}
		}

		private void Update_Constellations(List<DcBar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj17, obj, null);
			}
		}

		private void Update_HasWeapons(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj18, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HasArtifacts(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj19, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Artifacts(List<DcRateRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj20, obj, null);
			}
		}

		private void Update_Weapons(List<DcRateRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj21, obj, null);
			}
		}

		private void Update_Insights(List<DcInsight> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj22, obj, null);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj23, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj23, obj);
			}
		}

		private void Update_StarTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj24, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_TierTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj25, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_MetaScoreText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj26, obj, null);
			}
		}

		private void Update_TierText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_StarText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj28, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}

		private void Update_SubtitleText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj30, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj32_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class DataPage_obj32_BindingsTracking
		{
			private WeakReference<DataPage_obj32_Bindings> weakRefToBindingObj;

			public DataPage_obj32_BindingsTracking(DataPage_obj32_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<DataPage_obj32_Bindings>(obj);
			}

			public DataPage_obj32_Bindings TryGetBindingObject()
			{
				DataPage_obj32_Bindings target = null;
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
				DataPage_obj32_Bindings dataPage_obj32_Bindings = TryGetBindingObject();
				if (dataPage_obj32_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				DcAbyssSection dcAbyssSection = sender as DcAbyssSection;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (dcAbyssSection != null)
					{
						dataPage_obj32_Bindings.Update_HasMovers(dcAbyssSection.HasMovers, 1073741824);
						dataPage_obj32_Bindings.Update_ShowTier(dcAbyssSection.ShowTier, 1073741824);
						dataPage_obj32_Bindings.Update_ShowRank(dcAbyssSection.ShowRank, 1073741824);
						dataPage_obj32_Bindings.Update_ShowTeam(dcAbyssSection.ShowTeam, 1073741824);
						dataPage_obj32_Bindings.Update_TeamCountText(dcAbyssSection.TeamCountText, 1073741824);
						dataPage_obj32_Bindings.Update_TeamMoreText(dcAbyssSection.TeamMoreText, 1073741824);
						dataPage_obj32_Bindings.Update_HasMoreTeams(dcAbyssSection.HasMoreTeams, 1073741824);
						dataPage_obj32_Bindings.Update_SelectedTeamFilterIndex(dcAbyssSection.SelectedTeamFilterIndex, 1073741824);
						dataPage_obj32_Bindings.Update_ShowRestartDistribution(dcAbyssSection.ShowRestartDistribution, 1073741824);
						dataPage_obj32_Bindings.Update_SelectedVersionIndex(dcAbyssSection.SelectedVersionIndex, 1073741824);
						dataPage_obj32_Bindings.Update_Headline(dcAbyssSection.Headline, 1073741824);
						dataPage_obj32_Bindings.Update_Tips(dcAbyssSection.Tips, 1073741824);
						dataPage_obj32_Bindings.Update_HasTips(dcAbyssSection.HasTips, 1073741824);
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
					case 8:
						switch (propertyName[7])
						{
						case 'r':
							if (propertyName == "ShowTier" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_ShowTier(dcAbyssSection.ShowTier, 1073741824);
							}
							break;
						case 'k':
							if (propertyName == "ShowRank" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_ShowRank(dcAbyssSection.ShowRank, 1073741824);
							}
							break;
						case 'm':
							if (propertyName == "ShowTeam" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_ShowTeam(dcAbyssSection.ShowTeam, 1073741824);
							}
							break;
						case 'e':
							if (propertyName == "Headline" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_Headline(dcAbyssSection.Headline, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[0])
						{
						case 'T':
							if (propertyName == "TeamMoreText" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_TeamMoreText(dcAbyssSection.TeamMoreText, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HasMoreTeams" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_HasMoreTeams(dcAbyssSection.HasMoreTeams, 1073741824);
							}
							break;
						}
						break;
					case 23:
						switch (propertyName[1])
						{
						case 'e':
							if (propertyName == "SelectedTeamFilterIndex" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_SelectedTeamFilterIndex(dcAbyssSection.SelectedTeamFilterIndex, 1073741824);
							}
							break;
						case 'h':
							if (propertyName == "ShowRestartDistribution" && dcAbyssSection != null)
							{
								dataPage_obj32_Bindings.Update_ShowRestartDistribution(dcAbyssSection.ShowRestartDistribution, 1073741824);
							}
							break;
						}
						break;
					case 9:
						if (propertyName == "HasMovers" && dcAbyssSection != null)
						{
							dataPage_obj32_Bindings.Update_HasMovers(dcAbyssSection.HasMovers, 1073741824);
						}
						break;
					case 13:
						if (propertyName == "TeamCountText" && dcAbyssSection != null)
						{
							dataPage_obj32_Bindings.Update_TeamCountText(dcAbyssSection.TeamCountText, 1073741824);
						}
						break;
					case 20:
						if (propertyName == "SelectedVersionIndex" && dcAbyssSection != null)
						{
							dataPage_obj32_Bindings.Update_SelectedVersionIndex(dcAbyssSection.SelectedVersionIndex, 1073741824);
						}
						break;
					case 4:
						if (propertyName == "Tips" && dcAbyssSection != null)
						{
							dataPage_obj32_Bindings.Update_Tips(dcAbyssSection.Tips, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "HasTips" && dcAbyssSection != null)
						{
							dataPage_obj32_Bindings.Update_HasTips(dcAbyssSection.HasTips, 1073741824);
						}
						break;
					}
				}
			}

			public void UpdateChildListeners_(DcAbyssSection obj)
			{
				DataPage_obj32_Bindings dataPage_obj32_Bindings = TryGetBindingObject();
				if (dataPage_obj32_Bindings != null)
				{
					if (dataPage_obj32_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)dataPage_obj32_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						dataPage_obj32_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}

			public void RegisterTwoWayListener_41(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_41_SelectedIndex();
				});
			}

			public void RegisterTwoWayListener_51(ComboBox sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(Selector.SelectedIndexProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_51_SelectedIndex();
				});
			}
		}

		private DcAbyssSection dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj32;

		private StackPanel obj33;

		private ItemsControl obj34;

		private ItemsControl obj35;

		private StackPanel obj36;

		private TextBlock obj37;

		private GridView obj38;

		private Button obj39;

		private ComboBox obj40;

		private ComboBox obj41;

		private ToggleButton obj42;

		private ToggleButton obj43;

		private ToggleButton obj44;

		private ItemsControl obj45;

		private ItemsControl obj46;

		private GridView obj47;

		private Rectangle obj48;

		private StackPanel obj49;

		private ItemsControl obj50;

		private ComboBox obj51;

		private TextBlock obj52;

		private TextBlock obj53;

		private DataPage_obj32_BindingsTracking bindingsTracking;

		public DataPage_obj32_Bindings()
		{
			bindingsTracking = new DataPage_obj32_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 32:
				obj32 = new WeakReference(target.As<StackPanel>());
				break;
			case 33:
				obj33 = target.As<StackPanel>();
				break;
			case 34:
				obj34 = target.As<ItemsControl>();
				break;
			case 35:
				obj35 = target.As<ItemsControl>();
				break;
			case 36:
				obj36 = target.As<StackPanel>();
				break;
			case 37:
				obj37 = target.As<TextBlock>();
				break;
			case 38:
				obj38 = target.As<GridView>();
				break;
			case 39:
				obj39 = target.As<Button>();
				break;
			case 40:
				obj40 = target.As<ComboBox>();
				break;
			case 41:
				obj41 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_41(obj41);
				break;
			case 42:
				obj42 = target.As<ToggleButton>();
				break;
			case 43:
				obj43 = target.As<ToggleButton>();
				break;
			case 44:
				obj44 = target.As<ToggleButton>();
				break;
			case 45:
				obj45 = target.As<ItemsControl>();
				break;
			case 46:
				obj46 = target.As<ItemsControl>();
				break;
			case 47:
				obj47 = target.As<GridView>();
				break;
			case 48:
				obj48 = target.As<Rectangle>();
				break;
			case 49:
				obj49 = target.As<StackPanel>();
				break;
			case 50:
				obj50 = target.As<ItemsControl>();
				break;
			case 51:
				obj51 = target.As<ComboBox>();
				bindingsTracking.RegisterTwoWayListener_51(obj51);
				break;
			case 52:
				obj52 = target.As<TextBlock>();
				break;
			case 53:
				obj53 = target.As<TextBlock>();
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
					StackPanel stackPanel = obj32.Target as StackPanel;
					if (stackPanel != null)
					{
						stackPanel.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcAbyssSection>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcAbyssSection>();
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

		private void Update_(DcAbyssSection obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_HasMovers(obj.HasMovers, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Tiers(obj.Tiers, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ShowTier(obj.ShowTier, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Ranks(obj.Ranks, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ShowRank(obj.ShowRank, phase);
					Update_ShowTeam(obj.ShowTeam, phase);
					Update_TeamCountText(obj.TeamCountText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Teams(obj.Teams, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_TeamMoreText(obj.TeamMoreText, phase);
					Update_HasMoreTeams(obj.HasMoreTeams, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_RankSortOptions(obj.RankSortOptions, phase);
					Update_TeamFilters(obj.TeamFilters, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_SelectedTeamFilterIndex(obj.SelectedTeamFilterIndex, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_Fallers(obj.Fallers, phase);
					Update_Risers(obj.Risers, phase);
					Update_Kpis(obj.Kpis, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ShowRestartDistribution(obj.ShowRestartDistribution, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_RestartDistribution(obj.RestartDistribution, phase);
					Update_Versions(obj.Versions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_SelectedVersionIndex(obj.SelectedVersionIndex, phase);
					Update_Headline(obj.Headline, phase);
					Update_Tips(obj.Tips, phase);
					Update_HasTips(obj.HasTips, phase);
				}
			}
		}

		private void Update_HasMovers(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj33, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Tiers(ObservableCollection<DcTierGroup> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj34, obj, null);
			}
		}

		private void Update_ShowTier(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj34, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj42, obj, null);
			}
		}

		private void Update_Ranks(ObservableCollection<DcRankRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj35, obj, null);
			}
		}

		private void Update_ShowRank(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj35, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj40, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj43, obj, null);
			}
		}

		private void Update_ShowTeam(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj36, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj41, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj44, obj, null);
			}
		}

		private void Update_TeamCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj37, obj, null);
			}
		}

		private void Update_Teams(ObservableCollection<DcTeamCard> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj38, obj, null);
			}
		}

		private void Update_TeamMoreText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj39, obj, null);
			}
		}

		private void Update_HasMoreTeams(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj39, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_RankSortOptions(List<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj40, obj, null);
			}
		}

		private void Update_TeamFilters(ObservableCollection<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj41, obj, null);
			}
		}

		private void Update_SelectedTeamFilterIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj41, obj);
			}
		}

		private void Update_Fallers(ObservableCollection<DcMoverRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj45, obj, null);
			}
		}

		private void Update_Risers(ObservableCollection<DcMoverRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj46, obj, null);
			}
		}

		private void Update_Kpis(ObservableCollection<DcKpiTile> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj47, obj, null);
			}
		}

		private void Update_ShowRestartDistribution(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj48, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj49, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_RestartDistribution(ObservableCollection<DcBar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj50, obj, null);
			}
		}

		private void Update_Versions(ObservableCollection<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj51, obj, null);
			}
		}

		private void Update_SelectedVersionIndex(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_Selector_SelectedIndex(obj51, obj);
			}
		}

		private void Update_Headline(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj52, obj, null);
			}
		}

		private void Update_Tips(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj53, obj, null);
			}
		}

		private void Update_HasTips(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj53, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void UpdateTwoWay_41_SelectedIndex()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.SelectedTeamFilterIndex = obj41.SelectedIndex;
			}
		}

		private void UpdateTwoWay_51_SelectedIndex()
		{
			if (initialized && dataRoot != null)
			{
				dataRoot.SelectedVersionIndex = obj51.SelectedIndex;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj55_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcCharacterCard dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj55;

		private TextBlock obj56;

		private ItemsControl obj57;

		private TextBlock obj58;

		private TextBlock obj59;

		private TextBlock obj60;

		private TextBlock obj61;

		private TextBlock obj62;

		private TextBlock obj63;

		private TextBlock obj64;

		private AvatarCard obj65;

		private Border obj66;

		private TextBlock obj67;

		private TextBlock obj68;

		private TextBlock obj69;

		private TextBlock obj70;

		private Border obj71;

		private TextBlock obj72;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 55:
				obj55 = new WeakReference(target.As<Border>());
				break;
			case 56:
				obj56 = target.As<TextBlock>();
				break;
			case 57:
				obj57 = target.As<ItemsControl>();
				break;
			case 58:
				obj58 = target.As<TextBlock>();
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
			case 62:
				obj62 = target.As<TextBlock>();
				break;
			case 63:
				obj63 = target.As<TextBlock>();
				break;
			case 64:
				obj64 = target.As<TextBlock>();
				break;
			case 65:
				obj65 = target.As<AvatarCard>();
				break;
			case 66:
				obj66 = target.As<Border>();
				break;
			case 67:
				obj67 = target.As<TextBlock>();
				break;
			case 68:
				obj68 = target.As<TextBlock>();
				break;
			case 69:
				obj69 = target.As<TextBlock>();
				break;
			case 70:
				obj70 = target.As<TextBlock>();
				break;
			case 71:
				obj71 = target.As<Border>();
				break;
			case 72:
				obj72 = target.As<TextBlock>();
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
					Border border = obj55.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcCharacterCard>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcCharacterCard>();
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

		private void Update_(DcCharacterCard obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_SampleText(obj.SampleText, phase);
				Update_TopWeapons(obj.TopWeapons, phase);
				Update_DamageName(obj.DamageName, phase);
				Update_DamageText(obj.DamageText, phase);
				Update_ConstellationText(obj.ConstellationText, phase);
				Update_LevelText(obj.LevelText, phase);
				Update_OwnRateText(obj.OwnRateText, phase);
				Update_StygianRateText(obj.StygianRateText, phase);
				Update_AbyssRateText(obj.AbyssRateText, phase);
				Update_Avatar(obj.Avatar, phase);
				Update_Star(obj.Star, phase);
				Update_TierTag(obj.TierTag, phase);
				Update_MetaScoreText(obj.MetaScoreText, phase);
				Update_TierText(obj.TierText, phase);
				Update_Name(obj.Name, phase);
				Update_Ename(obj.Ename, phase);
				Update_HeadlineTag(obj.HeadlineTag, phase);
				Update_HasHeadline(obj.HasHeadline, phase);
				Update_HeadlineText(obj.HeadlineText, phase);
			}
		}

		private void Update_SampleText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj56, obj, null);
			}
		}

		private void Update_TopWeapons(List<DcRateRow> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj57, obj, null);
			}
		}

		private void Update_DamageName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj58, obj, null);
			}
		}

		private void Update_DamageText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj59, obj, null);
			}
		}

		private void Update_ConstellationText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}

		private void Update_LevelText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj61, obj, null);
			}
		}

		private void Update_OwnRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj62, obj, null);
			}
		}

		private void Update_StygianRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj63, obj, null);
			}
		}

		private void Update_AbyssRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj64, obj, null);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj65, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj65, obj);
			}
		}

		private void Update_TierTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj66, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_MetaScoreText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj67, obj, null);
			}
		}

		private void Update_TierText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj68, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj69, obj, null);
			}
		}

		private void Update_Ename(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj70, obj, null);
			}
		}

		private void Update_HeadlineTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj71, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_HasHeadline(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj71, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HeadlineText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj72, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj74_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcRerunCard dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj74;

		private StackPanel obj75;

		private TextBlock obj76;

		private TextBlock obj77;

		private TextBlock obj78;

		private ProgressBar obj79;

		private TextBlock obj80;

		private TextBlock obj81;

		private TextBlock obj82;

		private AvatarCard obj83;

		private Border obj84;

		private TextBlock obj85;

		private TextBlock obj86;

		private TextBlock obj87;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 74:
				obj74 = new WeakReference(target.As<Border>());
				break;
			case 75:
				obj75 = target.As<StackPanel>();
				break;
			case 76:
				obj76 = target.As<TextBlock>();
				break;
			case 77:
				obj77 = target.As<TextBlock>();
				break;
			case 78:
				obj78 = target.As<TextBlock>();
				break;
			case 79:
				obj79 = target.As<ProgressBar>();
				break;
			case 80:
				obj80 = target.As<TextBlock>();
				break;
			case 81:
				obj81 = target.As<TextBlock>();
				break;
			case 82:
				obj82 = target.As<TextBlock>();
				break;
			case 83:
				obj83 = target.As<AvatarCard>();
				break;
			case 84:
				obj84 = target.As<Border>();
				break;
			case 85:
				obj85 = target.As<TextBlock>();
				break;
			case 86:
				obj86 = target.As<TextBlock>();
				break;
			case 87:
				obj87 = target.As<TextBlock>();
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
					Border border = obj74.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcRerunCard>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcRerunCard>();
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

		private void Update_(DcRerunCard obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_HasHistory(obj.HasHistory, phase);
				Update_HistoryText(obj.HistoryText, phase);
				Update_MaxGapText(obj.MaxGapText, phase);
				Update_MinGapText(obj.MinGapText, phase);
				Update_AvgDaysText(obj.AvgDaysText, phase);
				Update_ProgressValue(obj.ProgressValue, phase);
				Update_UrgencyTag(obj.UrgencyTag, phase);
				Update_ForecastText(obj.ForecastText, phase);
				Update_DaysText(obj.DaysText, phase);
				Update_DaysCaption(obj.DaysCaption, phase);
				Update_Avatar(obj.Avatar, phase);
				Update_Star(obj.Star, phase);
				Update_UrgencyText(obj.UrgencyText, phase);
				Update_Name(obj.Name, phase);
				Update_UpTimesText(obj.UpTimesText, phase);
			}
		}

		private void Update_HasHistory(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj75, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_HistoryText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj76, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj76, obj, null);
			}
		}

		private void Update_MaxGapText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj77, obj, null);
			}
		}

		private void Update_MinGapText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ToolTipService_ToolTip(obj77, obj, null);
			}
		}

		private void Update_AvgDaysText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj78, obj, null);
			}
		}

		private void Update_ProgressValue(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj79, obj);
			}
		}

		private void Update_UrgencyTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_Foreground(obj79, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(obj81, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj84, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_ForecastText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj80, obj, null);
			}
		}

		private void Update_DaysText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj81, obj, null);
			}
		}

		private void Update_DaysCaption(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj82, obj, null);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj83, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj83, obj);
			}
		}

		private void Update_UrgencyText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj85, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj86, obj, null);
			}
		}

		private void Update_UpTimesText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj87, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj89_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcWishBanner dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj89;

		private ItemsControl obj90;

		private ItemsControl obj91;

		private TextBlock obj92;

		private TextBlock obj93;

		private TextBlock obj94;

		private Border obj96;

		private TextBlock obj97;

		private ImageBrush obj98;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 89:
				obj89 = new WeakReference(target.As<Border>());
				break;
			case 90:
				obj90 = target.As<ItemsControl>();
				break;
			case 91:
				obj91 = target.As<ItemsControl>();
				break;
			case 92:
				obj92 = target.As<TextBlock>();
				break;
			case 93:
				obj93 = target.As<TextBlock>();
				break;
			case 94:
				obj94 = target.As<TextBlock>();
				break;
			case 96:
				obj96 = target.As<Border>();
				break;
			case 97:
				obj97 = target.As<TextBlock>();
				break;
			case 98:
				obj98 = target.As<ImageBrush>();
				break;
			case 95:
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
					Border border = obj89.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcWishBanner>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcWishBanner>();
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

		private void Update_(DcWishBanner obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Star5(obj.Star5, phase);
				Update_Star4(obj.Star4, phase);
				Update_HasStar4(obj.HasStar4, phase);
				Update_RelativeText(obj.RelativeText, phase);
				Update_Version(obj.Version, phase);
				Update_TimeText(obj.TimeText, phase);
				Update_StatusTag(obj.StatusTag, phase);
				Update_HasStatus(obj.HasStatus, phase);
				Update_StatusText(obj.StatusText, phase);
				Update_Avatar(obj.Avatar, phase);
			}
		}

		private void Update_Star5(List<DcNamedIcon> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj90, obj, null);
			}
		}

		private void Update_Star4(List<DcNamedIcon> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj91, obj, null);
			}
		}

		private void Update_HasStar4(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj91, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_RelativeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj92, obj, null);
			}
		}

		private void Update_Version(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj93, obj, null);
			}
		}

		private void Update_TimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj94, obj, null);
			}
		}

		private void Update_StatusTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj96, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_HasStatus(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj96, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_StatusText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj97, obj, null);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Media_ImageBrush_ImageSource(obj98, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj100_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcNamedIcon dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj100;

		private TextBlock obj101;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 100:
				obj100 = new WeakReference(target.As<Border>());
				break;
			case 101:
				obj101 = target.As<TextBlock>();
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
					Border border = obj100.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcNamedIcon>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcNamedIcon>();
				return true;
			}
			return false;
		}

		private void Update_(DcNamedIcon obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Name(obj.Name, phase);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj101, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj103_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcNamedIcon dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj103;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 103)
			{
				obj103 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj103.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcNamedIcon>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcNamedIcon>();
				return true;
			}
			return false;
		}

		private void Update_(DcNamedIcon obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Icon(obj.Icon, phase);
				Update_Name(obj.Name, phase);
				Update_Star(obj.Star, phase);
			}
		}

		private void Update_Icon(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj103.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj103.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj103.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj103.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj103.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj103.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj105_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcTeamCard dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj105;

		private ItemsControl obj106;

		private ItemsControl obj107;

		private StackPanel obj108;

		private TextBlock obj109;

		private TextBlock obj110;

		private TextBlock obj111;

		private TextBlock obj112;

		private TextBlock obj113;

		private TextBlock obj114;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 105:
				obj105 = new WeakReference(target.As<Border>());
				break;
			case 106:
				obj106 = target.As<ItemsControl>();
				break;
			case 107:
				obj107 = target.As<ItemsControl>();
				break;
			case 108:
				obj108 = target.As<StackPanel>();
				break;
			case 109:
				obj109 = target.As<TextBlock>();
				break;
			case 110:
				obj110 = target.As<TextBlock>();
				break;
			case 111:
				obj111 = target.As<TextBlock>();
				break;
			case 112:
				obj112 = target.As<TextBlock>();
				break;
			case 113:
				obj113 = target.As<TextBlock>();
				break;
			case 114:
				obj114 = target.As<TextBlock>();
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
					Border border = obj105.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcTeamCard>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcTeamCard>();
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

		private void Update_(DcTeamCard obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Members(obj.Members, phase);
				Update_HalfSplit(obj.HalfSplit, phase);
				Update_HasClearTime(obj.HasClearTime, phase);
				Update_ClearTimeText(obj.ClearTimeText, phase);
				Update_AttendRateText(obj.AttendRateText, phase);
				Update_HasRateText(obj.HasRateText, phase);
				Update_UseRateText(obj.UseRateText, phase);
				Update_UseCountText(obj.UseCountText, phase);
				Update_PositionText(obj.PositionText, phase);
			}
		}

		private void Update_Members(List<DcTeamMember> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj106, obj, null);
			}
		}

		private void Update_HalfSplit(List<DcBar> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj107, obj, null);
			}
		}

		private void Update_HasClearTime(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj108, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ClearTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj109, obj, null);
			}
		}

		private void Update_AttendRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj110, obj, null);
			}
		}

		private void Update_HasRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj111, obj, null);
			}
		}

		private void Update_UseRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj112, obj, null);
			}
		}

		private void Update_UseCountText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj113, obj, null);
			}
		}

		private void Update_PositionText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj114, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj116_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcTeamMember dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj116;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 116)
			{
				obj116 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj116.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcTeamMember>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcTeamMember>();
				return true;
			}
			return false;
		}

		private void Update_(DcTeamMember obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Avatar(obj.Avatar, phase);
				Update_Name(obj.Name, phase);
				Update_Star(obj.Star, phase);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj116.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj116.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj116.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj116.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj116.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj116.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj118_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcTierGroup dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj118;

		private GridView obj119;

		private Border obj120;

		private TextBlock obj121;

		private TextBlock obj122;

		private TextBlock obj123;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 118:
				obj118 = new WeakReference(target.As<Border>());
				break;
			case 119:
				obj119 = target.As<GridView>();
				break;
			case 120:
				obj120 = target.As<Border>();
				break;
			case 121:
				obj121 = target.As<TextBlock>();
				break;
			case 122:
				obj122 = target.As<TextBlock>();
				break;
			case 123:
				obj123 = target.As<TextBlock>();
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
					Border border = obj118.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcTierGroup>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcTierGroup>();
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

		private void Update_(DcTierGroup obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Members(obj.Members, phase);
				Update_TierTag(obj.TierTag, phase);
				Update_Description(obj.Description, phase);
				Update_CountText(obj.CountText, phase);
				Update_RankName(obj.RankName, phase);
			}
		}

		private void Update_Members(List<DcTierMember> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj119, obj, null);
			}
		}

		private void Update_TierTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj120, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_Description(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj121, obj, null);
			}
		}

		private void Update_CountText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj122, obj, null);
			}
		}

		private void Update_RankName(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj123, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj125_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcTierMember dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj125;

		public void Connect(int connectionId, object target)
		{
			if (connectionId == 125)
			{
				obj125 = new WeakReference(target.As<AvatarCard>());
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
					AvatarCard avatarCard = obj125.Target as AvatarCard;
					if (avatarCard != null)
					{
						avatarCard.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcTierMember>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcTierMember>();
				return true;
			}
			return false;
		}

		private void Update_(DcTierMember obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Avatar(obj.Avatar, phase);
				Update_Name(obj.Name, phase);
				Update_UseRateText(obj.UseRateText, phase);
				Update_Star(obj.Star, phase);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj125.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj125.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj125.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_CharacterName(obj125.Target as AvatarCard, obj, null);
			}
		}

		private void Update_UseRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj125.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Caption(obj125.Target as AvatarCard, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0 && obj125.Target as AvatarCard != null)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj125.Target as AvatarCard, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj127_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcRankRow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj127;

		private TextBlock obj128;

		private AvatarCard obj129;

		private StackPanel obj130;

		private FontIcon obj131;

		private TextBlock obj132;

		private TextBlock obj133;

		private TextBlock obj134;

		private TextBlock obj135;

		private TextBlock obj136;

		private ProgressBar obj137;

		private TextBlock obj138;

		private Border obj139;

		private TextBlock obj140;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 127:
				obj127 = new WeakReference(target.As<Grid>());
				break;
			case 128:
				obj128 = target.As<TextBlock>();
				break;
			case 129:
				obj129 = target.As<AvatarCard>();
				break;
			case 130:
				obj130 = target.As<StackPanel>();
				break;
			case 131:
				obj131 = target.As<FontIcon>();
				break;
			case 132:
				obj132 = target.As<TextBlock>();
				break;
			case 133:
				obj133 = target.As<TextBlock>();
				break;
			case 134:
				obj134 = target.As<TextBlock>();
				break;
			case 135:
				obj135 = target.As<TextBlock>();
				break;
			case 136:
				obj136 = target.As<TextBlock>();
				break;
			case 137:
				obj137 = target.As<ProgressBar>();
				break;
			case 138:
				obj138 = target.As<TextBlock>();
				break;
			case 139:
				obj139 = target.As<Border>();
				break;
			case 140:
				obj140 = target.As<TextBlock>();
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
					Grid grid = obj127.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcRankRow>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcRankRow>();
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

		private void Update_(DcRankRow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_PositionText(obj.PositionText, phase);
				Update_Avatar(obj.Avatar, phase);
				Update_Star(obj.Star, phase);
				Update_HasClearTime(obj.HasClearTime, phase);
				Update_ChangeGlyph(obj.ChangeGlyph, phase);
				Update_ChangeTag(obj.ChangeTag, phase);
				Update_ChangeText(obj.ChangeText, phase);
				Update_ClearTimeText(obj.ClearTimeText, phase);
				Update_ConstellationText(obj.ConstellationText, phase);
				Update_OwnRateText(obj.OwnRateText, phase);
				Update_UseRateText(obj.UseRateText, phase);
				Update_UseRate(obj.UseRate, phase);
				Update_Name(obj.Name, phase);
				Update_TierTag(obj.TierTag, phase);
				Update_TierText(obj.TierText, phase);
			}
		}

		private void Update_PositionText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj128, obj, null);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj129, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj129, obj);
			}
		}

		private void Update_HasClearTime(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj130, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ChangeGlyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj131, obj, null);
			}
		}

		private void Update_ChangeTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(obj131, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(obj132, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_ChangeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj132, obj, null);
			}
		}

		private void Update_ClearTimeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj133, obj, null);
			}
		}

		private void Update_ConstellationText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj134, obj, null);
			}
		}

		private void Update_OwnRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj135, obj, null);
			}
		}

		private void Update_UseRateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj136, obj, null);
			}
		}

		private void Update_UseRate(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj137, obj);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj138, obj, null);
			}
		}

		private void Update_TierTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Border_Background(obj139, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_TierText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj140, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj142_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcCountRow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj142;

		private TextBlock obj143;

		private AvatarCard obj144;

		private TextBlock obj145;

		private TextBlock obj146;

		private TextBlock obj147;

		private ProgressBar obj148;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 142:
				obj142 = new WeakReference(target.As<Grid>());
				break;
			case 143:
				obj143 = target.As<TextBlock>();
				break;
			case 144:
				obj144 = target.As<AvatarCard>();
				break;
			case 145:
				obj145 = target.As<TextBlock>();
				break;
			case 146:
				obj146 = target.As<TextBlock>();
				break;
			case 147:
				obj147 = target.As<TextBlock>();
				break;
			case 148:
				obj148 = target.As<ProgressBar>();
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
					Grid grid = obj142.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcCountRow>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcCountRow>();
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

		private void Update_(DcCountRow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_PositionText(obj.PositionText, phase);
				Update_HasIcon(obj.HasIcon, phase);
				Update_Icon(obj.Icon, phase);
				Update_Star(obj.Star, phase);
				Update_CountText(obj.CountText, phase);
				Update_DetailText(obj.DetailText, phase);
				Update_Name(obj.Name, phase);
				Update_Ratio(obj.Ratio, phase);
			}
		}

		private void Update_PositionText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj143, obj, null);
			}
		}

		private void Update_HasIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj144, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Icon(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj144, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj144, obj);
			}
		}

		private void Update_CountText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj145, obj, null);
			}
		}

		private void Update_DetailText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj146, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj147, obj, null);
			}
		}

		private void Update_Ratio(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj148, obj);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj150_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcMoverRow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj150;

		private AvatarCard obj151;

		private FontIcon obj152;

		private TextBlock obj153;

		private TextBlock obj154;

		private TextBlock obj155;

		private TextBlock obj156;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 150:
				obj150 = new WeakReference(target.As<Grid>());
				break;
			case 151:
				obj151 = target.As<AvatarCard>();
				break;
			case 152:
				obj152 = target.As<FontIcon>();
				break;
			case 153:
				obj153 = target.As<TextBlock>();
				break;
			case 154:
				obj154 = target.As<TextBlock>();
				break;
			case 155:
				obj155 = target.As<TextBlock>();
				break;
			case 156:
				obj156 = target.As<TextBlock>();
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
					Grid grid = obj150.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcMoverRow>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcMoverRow>();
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

		private void Update_(DcMoverRow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Avatar(obj.Avatar, phase);
				Update_Star(obj.Star, phase);
				Update_ChangeGlyph(obj.ChangeGlyph, phase);
				Update_ChangeTag(obj.ChangeTag, phase);
				Update_ChangeText(obj.ChangeText, phase);
				Update_Name(obj.Name, phase);
				Update_PreviousText(obj.PreviousText, phase);
				Update_CurrentText(obj.CurrentText, phase);
			}
		}

		private void Update_Avatar(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_IconUrl(obj151, obj, null);
			}
		}

		private void Update_Star(int obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_FufuLauncher_Views_Controls_CycleChallenge_AvatarCard_Rarity(obj151, obj);
			}
		}

		private void Update_ChangeGlyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj152, obj, null);
			}
		}

		private void Update_ChangeTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(obj152, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(obj153, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_ChangeText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj153, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj154, obj, null);
			}
		}

		private void Update_PreviousText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj155, obj, null);
			}
		}

		private void Update_CurrentText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj156, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj158_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcInsight dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj158;

		private Rectangle obj159;

		private FontIcon obj160;

		private TextBlock obj161;

		private TextBlock obj162;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 158:
				obj158 = new WeakReference(target.As<Grid>());
				break;
			case 159:
				obj159 = target.As<Rectangle>();
				break;
			case 160:
				obj160 = target.As<FontIcon>();
				break;
			case 161:
				obj161 = target.As<TextBlock>();
				break;
			case 162:
				obj162 = target.As<TextBlock>();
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
					Grid grid = obj158.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcInsight>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcInsight>();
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

		private void Update_(DcInsight obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_ColorTag(obj.ColorTag, phase);
				Update_Glyph(obj.Glyph, phase);
				Update_Title(obj.Title, phase);
				Update_Body(obj.Body, phase);
			}
		}

		private void Update_ColorTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Shapes_Shape_Fill(obj159, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(obj160, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj160, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj161, obj, null);
			}
		}

		private void Update_Body(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj162, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj164_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcBar dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj164;

		private TextBlock obj165;

		private ProgressBar obj166;

		private TextBlock obj167;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 164:
				obj164 = new WeakReference(target.As<Grid>());
				break;
			case 165:
				obj165 = target.As<TextBlock>();
				break;
			case 166:
				obj166 = target.As<ProgressBar>();
				break;
			case 167:
				obj167 = target.As<TextBlock>();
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
					Grid grid = obj164.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcBar>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcBar>();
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

		private void Update_(DcBar obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Label(obj.Label, phase);
				Update_Value(obj.Value, phase);
				Update_ColorTag(obj.ColorTag, phase);
				Update_ValueText(obj.ValueText, phase);
			}
		}

		private void Update_Label(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj165, obj, null);
			}
		}

		private void Update_Value(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj166, obj);
			}
		}

		private void Update_ColorTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_Foreground(obj166, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_ValueText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj167, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj169_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcRateRow dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj169;

		private Border obj170;

		private TextBlock obj171;

		private TextBlock obj172;

		private ProgressBar obj173;

		private ImageBrush obj174;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 169:
				obj169 = new WeakReference(target.As<Grid>());
				break;
			case 170:
				obj170 = target.As<Border>();
				break;
			case 171:
				obj171 = target.As<TextBlock>();
				break;
			case 172:
				obj172 = target.As<TextBlock>();
				break;
			case 173:
				obj173 = target.As<ProgressBar>();
				break;
			case 174:
				obj174 = target.As<ImageBrush>();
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
					Grid grid = obj169.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcRateRow>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcRateRow>();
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

		private void Update_(DcRateRow obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_HasIcon(obj.HasIcon, phase);
				Update_RateText(obj.RateText, phase);
				Update_Name(obj.Name, phase);
				Update_Rate(obj.Rate, phase);
				Update_ColorTag(obj.ColorTag, phase);
				Update_Icon(obj.Icon, phase);
			}
		}

		private void Update_HasIcon(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj170, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_RateText(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj171, obj, null);
			}
		}

		private void Update_Name(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj172, obj, null);
			}
		}

		private void Update_Rate(double obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_RangeBase_Value(obj173, obj);
			}
		}

		private void Update_ColorTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_Foreground(obj173, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_Icon(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Media_ImageBrush_ImageSource(obj174, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class DataPage_obj176_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IDataPage_Bindings
	{
		private DcKpiTile dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private bool removedDataContextHandler;

		private WeakReference obj176;

		private TextBlock obj177;

		private TextBlock obj178;

		private FontIcon obj179;

		private TextBlock obj180;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 176:
				obj176 = new WeakReference(target.As<Border>());
				break;
			case 177:
				obj177 = target.As<TextBlock>();
				break;
			case 178:
				obj178 = target.As<TextBlock>();
				break;
			case 179:
				obj179 = target.As<FontIcon>();
				break;
			case 180:
				obj180 = target.As<TextBlock>();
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
					Border border = obj176.Target as Border;
					if (border != null)
					{
						border.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<DcKpiTile>(), 1 << phase);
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
				dataRoot = newDataRoot.As<DcKpiTile>();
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

		private void Update_(DcKpiTile obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_Value(obj.Value, phase);
				Update_ColorTag(obj.ColorTag, phase);
				Update_Caption(obj.Caption, phase);
				Update_HasCaption(obj.HasCaption, phase);
				Update_Glyph(obj.Glyph, phase);
				Update_Title(obj.Title, phase);
			}
		}

		private void Update_Value(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj177, obj, null);
			}
		}

		private void Update_ColorTag(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Foreground(obj177, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_IconElement_Foreground(obj179, (Brush)LookupConverter("TagBrush").Convert(obj, typeof(Brush), null, null), null);
			}
		}

		private void Update_Caption(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj178, obj, null);
			}
		}

		private void Update_HasCaption(bool obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj178, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_Glyph(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj179, obj, null);
			}
		}

		private void Update_Title(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj180, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class DataPage_obj1_Bindings : IComponentConnector, IDataPage_Bindings
	{
		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class DataPage_obj1_BindingsTracking
		{
			private WeakReference<DataPage_obj1_Bindings> weakRefToBindingObj;

			private DataViewModel cache_ViewModel;

			private ObservableCollection<DcRerunCard> cache_ViewModel_RerunCards;

			private ObservableCollection<DcCountRow> cache_ViewModel_WishTopCompanions;

			private ObservableCollection<DcCountRow> cache_ViewModel_WishTopReruns;

			private ObservableCollection<DcWishBanner> cache_ViewModel_WishBanners;

			private ObservableCollection<DcCharacterCard> cache_ViewModel_Characters;

			private ObservableCollection<DcRerunCard> cache_ViewModel_OverviewOverdue;

			private ObservableCollection<DcCountRow> cache_ViewModel_OverviewValuePicks;

			private ObservableCollection<DcRankRow> cache_ViewModel_OverviewTopTier;

			private ObservableCollection<DcMoverRow> cache_ViewModel_OverviewFallers;

			private ObservableCollection<DcMoverRow> cache_ViewModel_OverviewRisers;

			private ObservableCollection<DcWishBanner> cache_ViewModel_OverviewBanners;

			private ObservableCollection<DcInsight> cache_ViewModel_OverviewInsights;

			private ObservableCollection<DcKpiTile> cache_ViewModel_OverviewKpis;

			public DataPage_obj1_BindingsTracking(DataPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<DataPage_obj1_Bindings>(obj);
			}

			public DataPage_obj1_Bindings TryGetBindingObject()
			{
				DataPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ViewModel_RerunCards(null);
				UpdateChildListeners_ViewModel_WishTopCompanions(null);
				UpdateChildListeners_ViewModel_WishTopReruns(null);
				UpdateChildListeners_ViewModel_WishBanners(null);
				UpdateChildListeners_ViewModel_Characters(null);
				UpdateChildListeners_ViewModel_OverviewOverdue(null);
				UpdateChildListeners_ViewModel_OverviewValuePicks(null);
				UpdateChildListeners_ViewModel_OverviewTopTier(null);
				UpdateChildListeners_ViewModel_OverviewFallers(null);
				UpdateChildListeners_ViewModel_OverviewRisers(null);
				UpdateChildListeners_ViewModel_OverviewBanners(null);
				UpdateChildListeners_ViewModel_OverviewInsights(null);
				UpdateChildListeners_ViewModel_OverviewKpis(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				DataPage_obj1_Bindings dataPage_obj1_Bindings = TryGetBindingObject();
				if (dataPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				DataViewModel dataViewModel = sender as DataViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (dataViewModel != null)
					{
						dataPage_obj1_Bindings.Update_ViewModel_IsScrollContentVisible(dataViewModel.IsScrollContentVisible, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsTimeline(dataViewModel.IsTimeline, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_ShowInitialSkeleton(dataViewModel.ShowInitialSkeleton, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_HasError(dataViewModel.HasError, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_ErrorMessage(dataViewModel.ErrorMessage, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsOverview(dataViewModel.IsOverview, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsCharacters(dataViewModel.IsCharacters, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsSpiralAbyss(dataViewModel.IsSpiralAbyss, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsStygian(dataViewModel.IsStygian, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsWish(dataViewModel.IsWish, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsRerun(dataViewModel.IsRerun, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_RerunCards(dataViewModel.RerunCards, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_RerunHasNone(dataViewModel.RerunHasNone, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_RerunCountText(dataViewModel.RerunCountText, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishTopCompanions(dataViewModel.WishTopCompanions, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishTopReruns(dataViewModel.WishTopReruns, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishBanners(dataViewModel.WishBanners, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishMoreText(dataViewModel.WishMoreText, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishHasMore(dataViewModel.WishHasMore, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishHasNone(dataViewModel.WishHasNone, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishCountText(dataViewModel.WishCountText, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishShowCharacters(dataViewModel.WishShowCharacters, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_WishShowWeapons(dataViewModel.WishShowWeapons, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_Characters(dataViewModel.Characters, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_CharacterMoreText(dataViewModel.CharacterMoreText, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_HasMoreCharacters(dataViewModel.HasMoreCharacters, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_HasNoCharacters(dataViewModel.HasNoCharacters, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_CharacterCountText(dataViewModel.CharacterCountText, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_HasOverviewBanners(dataViewModel.HasOverviewBanners, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_HasOverviewMovers(dataViewModel.HasOverviewMovers, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewOverdue(dataViewModel.OverviewOverdue, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewValuePicks(dataViewModel.OverviewValuePicks, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewTopTier(dataViewModel.OverviewTopTier, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewFallers(dataViewModel.OverviewFallers, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewRisers(dataViewModel.OverviewRisers, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewBanners(dataViewModel.OverviewBanners, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewInsights(dataViewModel.OverviewInsights, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_OverviewKpis(dataViewModel.OverviewKpis, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_StatusMessage(dataViewModel.StatusMessage, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_DataSourceText(dataViewModel.DataSourceText, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_CanExportPdf(dataViewModel.CanExportPdf, 1073741824);
						dataPage_obj1_Bindings.Update_ViewModel_IsLoading(dataViewModel.IsLoading, 1073741824);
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
						switch (propertyName[2])
						{
						case 'T':
							if (propertyName == "IsTimeline" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_IsTimeline(dataViewModel.IsTimeline, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "IsOverview" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_IsOverview(dataViewModel.IsOverview, 1073741824);
							}
							break;
						case 'r':
							if (propertyName == "RerunCards" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_RerunCards(dataViewModel.RerunCards, 1073741824);
							}
							break;
						case 'a':
							if (propertyName == "Characters" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_Characters(dataViewModel.Characters, 1073741824);
							}
							break;
						}
						break;
					case 12:
						switch (propertyName[0])
						{
						case 'E':
							if (propertyName == "ErrorMessage" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_ErrorMessage(dataViewModel.ErrorMessage, 1073741824);
							}
							break;
						case 'I':
							if (propertyName == "IsCharacters" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_IsCharacters(dataViewModel.IsCharacters, 1073741824);
							}
							break;
						case 'R':
							if (propertyName == "RerunHasNone" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_RerunHasNone(dataViewModel.RerunHasNone, 1073741824);
							}
							break;
						case 'W':
							if (propertyName == "WishMoreText" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishMoreText(dataViewModel.WishMoreText, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "OverviewKpis" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewKpis(dataViewModel.OverviewKpis, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CanExportPdf" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_CanExportPdf(dataViewModel.CanExportPdf, 1073741824);
							}
							break;
						}
						break;
					case 13:
						switch (propertyName[4])
						{
						case 'i':
							if (propertyName == "IsSpiralAbyss" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_IsSpiralAbyss(dataViewModel.IsSpiralAbyss, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "WishTopReruns" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishTopReruns(dataViewModel.WishTopReruns, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "WishCountText" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishCountText(dataViewModel.WishCountText, 1073741824);
							}
							break;
						case 'u':
							if (propertyName == "StatusMessage" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_StatusMessage(dataViewModel.StatusMessage, 1073741824);
							}
							break;
						}
						break;
					case 9:
						switch (propertyName[2])
						{
						case 'S':
							if (propertyName == "IsStygian" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_IsStygian(dataViewModel.IsStygian, 1073741824);
							}
							break;
						case 'L':
							if (propertyName == "IsLoading" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_IsLoading(dataViewModel.IsLoading, 1073741824);
							}
							break;
						}
						break;
					case 14:
						switch (propertyName[0])
						{
						case 'R':
							if (propertyName == "RerunCountText" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_RerunCountText(dataViewModel.RerunCountText, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "OverviewRisers" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewRisers(dataViewModel.OverviewRisers, 1073741824);
							}
							break;
						case 'D':
							if (propertyName == "DataSourceText" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_DataSourceText(dataViewModel.DataSourceText, 1073741824);
							}
							break;
						}
						break;
					case 17:
						switch (propertyName[3])
						{
						case 'h':
							if (propertyName == "WishTopCompanions" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishTopCompanions(dataViewModel.WishTopCompanions, 1073741824);
							}
							break;
						case 'r':
							if (propertyName == "CharacterMoreText" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_CharacterMoreText(dataViewModel.CharacterMoreText, 1073741824);
							}
							break;
						case 'M':
							if (propertyName == "HasMoreCharacters" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_HasMoreCharacters(dataViewModel.HasMoreCharacters, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "HasOverviewMovers" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_HasOverviewMovers(dataViewModel.HasOverviewMovers, 1073741824);
							}
							break;
						}
						break;
					case 11:
						switch (propertyName[7])
						{
						case 'n':
							if (propertyName == "WishBanners" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishBanners(dataViewModel.WishBanners, 1073741824);
							}
							break;
						case 'M':
							if (propertyName == "WishHasMore" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishHasMore(dataViewModel.WishHasMore, 1073741824);
							}
							break;
						case 'N':
							if (propertyName == "WishHasNone" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishHasNone(dataViewModel.WishHasNone, 1073741824);
							}
							break;
						}
						break;
					case 18:
						switch (propertyName[0])
						{
						case 'W':
							if (propertyName == "WishShowCharacters" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishShowCharacters(dataViewModel.WishShowCharacters, 1073741824);
							}
							break;
						case 'C':
							if (propertyName == "CharacterCountText" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_CharacterCountText(dataViewModel.CharacterCountText, 1073741824);
							}
							break;
						case 'H':
							if (propertyName == "HasOverviewBanners" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_HasOverviewBanners(dataViewModel.HasOverviewBanners, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "OverviewValuePicks" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewValuePicks(dataViewModel.OverviewValuePicks, 1073741824);
							}
							break;
						}
						break;
					case 15:
						switch (propertyName[8])
						{
						case 'W':
							if (propertyName == "WishShowWeapons" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_WishShowWeapons(dataViewModel.WishShowWeapons, 1073741824);
							}
							break;
						case 'r':
							if (propertyName == "HasNoCharacters" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_HasNoCharacters(dataViewModel.HasNoCharacters, 1073741824);
							}
							break;
						case 'O':
							if (propertyName == "OverviewOverdue" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewOverdue(dataViewModel.OverviewOverdue, 1073741824);
							}
							break;
						case 'T':
							if (propertyName == "OverviewTopTier" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewTopTier(dataViewModel.OverviewTopTier, 1073741824);
							}
							break;
						case 'F':
							if (propertyName == "OverviewFallers" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewFallers(dataViewModel.OverviewFallers, 1073741824);
							}
							break;
						case 'B':
							if (propertyName == "OverviewBanners" && dataViewModel != null)
							{
								dataPage_obj1_Bindings.Update_ViewModel_OverviewBanners(dataViewModel.OverviewBanners, 1073741824);
							}
							break;
						}
						break;
					case 22:
						if (propertyName == "IsScrollContentVisible" && dataViewModel != null)
						{
							dataPage_obj1_Bindings.Update_ViewModel_IsScrollContentVisible(dataViewModel.IsScrollContentVisible, 1073741824);
						}
						break;
					case 19:
						if (propertyName == "ShowInitialSkeleton" && dataViewModel != null)
						{
							dataPage_obj1_Bindings.Update_ViewModel_ShowInitialSkeleton(dataViewModel.ShowInitialSkeleton, 1073741824);
						}
						break;
					case 8:
						if (propertyName == "HasError" && dataViewModel != null)
						{
							dataPage_obj1_Bindings.Update_ViewModel_HasError(dataViewModel.HasError, 1073741824);
						}
						break;
					case 6:
						if (propertyName == "IsWish" && dataViewModel != null)
						{
							dataPage_obj1_Bindings.Update_ViewModel_IsWish(dataViewModel.IsWish, 1073741824);
						}
						break;
					case 7:
						if (propertyName == "IsRerun" && dataViewModel != null)
						{
							dataPage_obj1_Bindings.Update_ViewModel_IsRerun(dataViewModel.IsRerun, 1073741824);
						}
						break;
					case 16:
						if (propertyName == "OverviewInsights" && dataViewModel != null)
						{
							dataPage_obj1_Bindings.Update_ViewModel_OverviewInsights(dataViewModel.OverviewInsights, 1073741824);
						}
						break;
					case 20:
					case 21:
						break;
					}
				}
			}

			public void UpdateChildListeners_ViewModel(DataViewModel obj)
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

			public void PropertyChanged_ViewModel_RerunCards(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_RerunCards(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_RerunCards(ObservableCollection<DcRerunCard> obj)
			{
				if (obj != cache_ViewModel_RerunCards)
				{
					if (cache_ViewModel_RerunCards != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_RerunCards).PropertyChanged -= PropertyChanged_ViewModel_RerunCards;
						((INotifyCollectionChanged)cache_ViewModel_RerunCards).CollectionChanged -= CollectionChanged_ViewModel_RerunCards;
						cache_ViewModel_RerunCards = null;
					}
					if (obj != null)
					{
						cache_ViewModel_RerunCards = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_RerunCards;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_RerunCards;
					}
				}
			}

			public void PropertyChanged_ViewModel_WishTopCompanions(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_WishTopCompanions(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_WishTopCompanions(ObservableCollection<DcCountRow> obj)
			{
				if (obj != cache_ViewModel_WishTopCompanions)
				{
					if (cache_ViewModel_WishTopCompanions != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_WishTopCompanions).PropertyChanged -= PropertyChanged_ViewModel_WishTopCompanions;
						((INotifyCollectionChanged)cache_ViewModel_WishTopCompanions).CollectionChanged -= CollectionChanged_ViewModel_WishTopCompanions;
						cache_ViewModel_WishTopCompanions = null;
					}
					if (obj != null)
					{
						cache_ViewModel_WishTopCompanions = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_WishTopCompanions;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_WishTopCompanions;
					}
				}
			}

			public void PropertyChanged_ViewModel_WishTopReruns(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_WishTopReruns(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_WishTopReruns(ObservableCollection<DcCountRow> obj)
			{
				if (obj != cache_ViewModel_WishTopReruns)
				{
					if (cache_ViewModel_WishTopReruns != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_WishTopReruns).PropertyChanged -= PropertyChanged_ViewModel_WishTopReruns;
						((INotifyCollectionChanged)cache_ViewModel_WishTopReruns).CollectionChanged -= CollectionChanged_ViewModel_WishTopReruns;
						cache_ViewModel_WishTopReruns = null;
					}
					if (obj != null)
					{
						cache_ViewModel_WishTopReruns = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_WishTopReruns;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_WishTopReruns;
					}
				}
			}

			public void PropertyChanged_ViewModel_WishBanners(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_WishBanners(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_WishBanners(ObservableCollection<DcWishBanner> obj)
			{
				if (obj != cache_ViewModel_WishBanners)
				{
					if (cache_ViewModel_WishBanners != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_WishBanners).PropertyChanged -= PropertyChanged_ViewModel_WishBanners;
						((INotifyCollectionChanged)cache_ViewModel_WishBanners).CollectionChanged -= CollectionChanged_ViewModel_WishBanners;
						cache_ViewModel_WishBanners = null;
					}
					if (obj != null)
					{
						cache_ViewModel_WishBanners = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_WishBanners;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_WishBanners;
					}
				}
			}

			public void PropertyChanged_ViewModel_Characters(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_Characters(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_Characters(ObservableCollection<DcCharacterCard> obj)
			{
				if (obj != cache_ViewModel_Characters)
				{
					if (cache_ViewModel_Characters != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_Characters).PropertyChanged -= PropertyChanged_ViewModel_Characters;
						((INotifyCollectionChanged)cache_ViewModel_Characters).CollectionChanged -= CollectionChanged_ViewModel_Characters;
						cache_ViewModel_Characters = null;
					}
					if (obj != null)
					{
						cache_ViewModel_Characters = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_Characters;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_Characters;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewOverdue(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewOverdue(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewOverdue(ObservableCollection<DcRerunCard> obj)
			{
				if (obj != cache_ViewModel_OverviewOverdue)
				{
					if (cache_ViewModel_OverviewOverdue != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewOverdue).PropertyChanged -= PropertyChanged_ViewModel_OverviewOverdue;
						((INotifyCollectionChanged)cache_ViewModel_OverviewOverdue).CollectionChanged -= CollectionChanged_ViewModel_OverviewOverdue;
						cache_ViewModel_OverviewOverdue = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewOverdue = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewOverdue;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewOverdue;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewValuePicks(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewValuePicks(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewValuePicks(ObservableCollection<DcCountRow> obj)
			{
				if (obj != cache_ViewModel_OverviewValuePicks)
				{
					if (cache_ViewModel_OverviewValuePicks != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewValuePicks).PropertyChanged -= PropertyChanged_ViewModel_OverviewValuePicks;
						((INotifyCollectionChanged)cache_ViewModel_OverviewValuePicks).CollectionChanged -= CollectionChanged_ViewModel_OverviewValuePicks;
						cache_ViewModel_OverviewValuePicks = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewValuePicks = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewValuePicks;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewValuePicks;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewTopTier(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewTopTier(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewTopTier(ObservableCollection<DcRankRow> obj)
			{
				if (obj != cache_ViewModel_OverviewTopTier)
				{
					if (cache_ViewModel_OverviewTopTier != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewTopTier).PropertyChanged -= PropertyChanged_ViewModel_OverviewTopTier;
						((INotifyCollectionChanged)cache_ViewModel_OverviewTopTier).CollectionChanged -= CollectionChanged_ViewModel_OverviewTopTier;
						cache_ViewModel_OverviewTopTier = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewTopTier = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewTopTier;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewTopTier;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewFallers(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewFallers(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewFallers(ObservableCollection<DcMoverRow> obj)
			{
				if (obj != cache_ViewModel_OverviewFallers)
				{
					if (cache_ViewModel_OverviewFallers != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewFallers).PropertyChanged -= PropertyChanged_ViewModel_OverviewFallers;
						((INotifyCollectionChanged)cache_ViewModel_OverviewFallers).CollectionChanged -= CollectionChanged_ViewModel_OverviewFallers;
						cache_ViewModel_OverviewFallers = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewFallers = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewFallers;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewFallers;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewRisers(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewRisers(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewRisers(ObservableCollection<DcMoverRow> obj)
			{
				if (obj != cache_ViewModel_OverviewRisers)
				{
					if (cache_ViewModel_OverviewRisers != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewRisers).PropertyChanged -= PropertyChanged_ViewModel_OverviewRisers;
						((INotifyCollectionChanged)cache_ViewModel_OverviewRisers).CollectionChanged -= CollectionChanged_ViewModel_OverviewRisers;
						cache_ViewModel_OverviewRisers = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewRisers = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewRisers;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewRisers;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewBanners(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewBanners(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewBanners(ObservableCollection<DcWishBanner> obj)
			{
				if (obj != cache_ViewModel_OverviewBanners)
				{
					if (cache_ViewModel_OverviewBanners != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewBanners).PropertyChanged -= PropertyChanged_ViewModel_OverviewBanners;
						((INotifyCollectionChanged)cache_ViewModel_OverviewBanners).CollectionChanged -= CollectionChanged_ViewModel_OverviewBanners;
						cache_ViewModel_OverviewBanners = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewBanners = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewBanners;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewBanners;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewInsights(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewInsights(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewInsights(ObservableCollection<DcInsight> obj)
			{
				if (obj != cache_ViewModel_OverviewInsights)
				{
					if (cache_ViewModel_OverviewInsights != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewInsights).PropertyChanged -= PropertyChanged_ViewModel_OverviewInsights;
						((INotifyCollectionChanged)cache_ViewModel_OverviewInsights).CollectionChanged -= CollectionChanged_ViewModel_OverviewInsights;
						cache_ViewModel_OverviewInsights = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewInsights = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewInsights;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewInsights;
					}
				}
			}

			public void PropertyChanged_ViewModel_OverviewKpis(object sender, PropertyChangedEventArgs e)
			{
				if (TryGetBindingObject() != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
				}
			}

			public void CollectionChanged_ViewModel_OverviewKpis(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject();
			}

			public void UpdateChildListeners_ViewModel_OverviewKpis(ObservableCollection<DcKpiTile> obj)
			{
				if (obj != cache_ViewModel_OverviewKpis)
				{
					if (cache_ViewModel_OverviewKpis != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_OverviewKpis).PropertyChanged -= PropertyChanged_ViewModel_OverviewKpis;
						((INotifyCollectionChanged)cache_ViewModel_OverviewKpis).CollectionChanged -= CollectionChanged_ViewModel_OverviewKpis;
						cache_ViewModel_OverviewKpis = null;
					}
					if (obj != null)
					{
						cache_ViewModel_OverviewKpis = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_OverviewKpis;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_OverviewKpis;
					}
				}
			}
		}

		private DataPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private ScrollViewer obj199;

		private Grid obj200;

		private Grid obj201;

		private StackPanel obj202;

		private TextBlock obj203;

		private StackPanel obj209;

		private StackPanel obj210;

		private ContentControl obj211;

		private ContentControl obj212;

		private StackPanel obj213;

		private StackPanel obj214;

		private GridView obj215;

		private TextBlock obj216;

		private TextBlock obj217;

		private ComboBox obj219;

		private ComboBox obj220;

		private ItemsControl obj221;

		private ItemsControl obj222;

		private GridView obj223;

		private Button obj224;

		private TextBlock obj225;

		private TextBlock obj226;

		private ToggleButton obj228;

		private ToggleButton obj229;

		private GridView obj230;

		private Button obj231;

		private StackPanel obj232;

		private TextBlock obj233;

		private ComboBox obj235;

		private ComboBox obj236;

		private StackPanel obj237;

		private StackPanel obj238;

		private GridView obj239;

		private ItemsControl obj240;

		private ItemsControl obj241;

		private ItemsControl obj242;

		private ItemsControl obj243;

		private ItemsControl obj244;

		private GridView obj245;

		private ItemsControl obj246;

		private GridView obj247;

		private TextBlock obj248;

		private TextBlock obj249;

		private Button obj250;

		private Button obj251;

		private ToggleButton obj254;

		private ToggleButton obj255;

		private ToggleButton obj256;

		private ToggleButton obj257;

		private ToggleButton obj258;

		private ToggleButton obj259;

		private ToggleButton obj260;

		private DataPage_obj1_BindingsTracking bindingsTracking;

		public DataPage_obj1_Bindings()
		{
			bindingsTracking = new DataPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 199:
				obj199 = target.As<ScrollViewer>();
				break;
			case 200:
				obj200 = target.As<Grid>();
				break;
			case 201:
				obj201 = target.As<Grid>();
				break;
			case 202:
				obj202 = target.As<StackPanel>();
				break;
			case 203:
				obj203 = target.As<TextBlock>();
				break;
			case 209:
				obj209 = target.As<StackPanel>();
				break;
			case 210:
				obj210 = target.As<StackPanel>();
				break;
			case 211:
				obj211 = target.As<ContentControl>();
				break;
			case 212:
				obj212 = target.As<ContentControl>();
				break;
			case 213:
				obj213 = target.As<StackPanel>();
				break;
			case 214:
				obj214 = target.As<StackPanel>();
				break;
			case 215:
				obj215 = target.As<GridView>();
				break;
			case 216:
				obj216 = target.As<TextBlock>();
				break;
			case 217:
				obj217 = target.As<TextBlock>();
				break;
			case 219:
				obj219 = target.As<ComboBox>();
				break;
			case 220:
				obj220 = target.As<ComboBox>();
				break;
			case 221:
				obj221 = target.As<ItemsControl>();
				break;
			case 222:
				obj222 = target.As<ItemsControl>();
				break;
			case 223:
				obj223 = target.As<GridView>();
				break;
			case 224:
				obj224 = target.As<Button>();
				break;
			case 225:
				obj225 = target.As<TextBlock>();
				break;
			case 226:
				obj226 = target.As<TextBlock>();
				break;
			case 228:
				obj228 = target.As<ToggleButton>();
				break;
			case 229:
				obj229 = target.As<ToggleButton>();
				break;
			case 230:
				obj230 = target.As<GridView>();
				break;
			case 231:
				obj231 = target.As<Button>();
				break;
			case 232:
				obj232 = target.As<StackPanel>();
				break;
			case 233:
				obj233 = target.As<TextBlock>();
				break;
			case 235:
				obj235 = target.As<ComboBox>();
				break;
			case 236:
				obj236 = target.As<ComboBox>();
				break;
			case 237:
				obj237 = target.As<StackPanel>();
				break;
			case 238:
				obj238 = target.As<StackPanel>();
				break;
			case 239:
				obj239 = target.As<GridView>();
				break;
			case 240:
				obj240 = target.As<ItemsControl>();
				break;
			case 241:
				obj241 = target.As<ItemsControl>();
				break;
			case 242:
				obj242 = target.As<ItemsControl>();
				break;
			case 243:
				obj243 = target.As<ItemsControl>();
				break;
			case 244:
				obj244 = target.As<ItemsControl>();
				break;
			case 245:
				obj245 = target.As<GridView>();
				break;
			case 246:
				obj246 = target.As<ItemsControl>();
				break;
			case 247:
				obj247 = target.As<GridView>();
				break;
			case 248:
				obj248 = target.As<TextBlock>();
				break;
			case 249:
				obj249 = target.As<TextBlock>();
				break;
			case 250:
				obj250 = target.As<Button>();
				break;
			case 251:
				obj251 = target.As<Button>();
				break;
			case 254:
				obj254 = target.As<ToggleButton>();
				break;
			case 255:
				obj255 = target.As<ToggleButton>();
				break;
			case 256:
				obj256 = target.As<ToggleButton>();
				break;
			case 257:
				obj257 = target.As<ToggleButton>();
				break;
			case 258:
				obj258 = target.As<ToggleButton>();
				break;
			case 259:
				obj259 = target.As<ToggleButton>();
				break;
			case 260:
				obj260 = target.As<ToggleButton>();
				break;
			case 204:
			case 205:
			case 206:
			case 207:
			case 208:
			case 218:
			case 227:
			case 234:
			case 252:
			case 253:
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
				dataRoot = newDataRoot.As<DataPage>();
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

		private void Update_(DataPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
			}
		}

		private void Update_ViewModel(DataViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsScrollContentVisible(obj.IsScrollContentVisible, phase);
					Update_ViewModel_IsTimeline(obj.IsTimeline, phase);
					Update_ViewModel_ShowInitialSkeleton(obj.ShowInitialSkeleton, phase);
					Update_ViewModel_HasError(obj.HasError, phase);
					Update_ViewModel_ErrorMessage(obj.ErrorMessage, phase);
					Update_ViewModel_IsOverview(obj.IsOverview, phase);
					Update_ViewModel_IsCharacters(obj.IsCharacters, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_Spiral(obj.Spiral, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsSpiralAbyss(obj.IsSpiralAbyss, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_Stygian(obj.Stygian, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsStygian(obj.IsStygian, phase);
					Update_ViewModel_IsWish(obj.IsWish, phase);
					Update_ViewModel_IsRerun(obj.IsRerun, phase);
					Update_ViewModel_RerunCards(obj.RerunCards, phase);
					Update_ViewModel_RerunHasNone(obj.RerunHasNone, phase);
					Update_ViewModel_RerunCountText(obj.RerunCountText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_RerunGroupOptions(obj.RerunGroupOptions, phase);
					Update_ViewModel_RerunSortOptions(obj.RerunSortOptions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_WishTopCompanions(obj.WishTopCompanions, phase);
					Update_ViewModel_WishTopReruns(obj.WishTopReruns, phase);
					Update_ViewModel_WishBanners(obj.WishBanners, phase);
					Update_ViewModel_WishMoreText(obj.WishMoreText, phase);
					Update_ViewModel_WishHasMore(obj.WishHasMore, phase);
					Update_ViewModel_WishHasNone(obj.WishHasNone, phase);
					Update_ViewModel_WishCountText(obj.WishCountText, phase);
					Update_ViewModel_WishShowCharacters(obj.WishShowCharacters, phase);
					Update_ViewModel_WishShowWeapons(obj.WishShowWeapons, phase);
					Update_ViewModel_Characters(obj.Characters, phase);
					Update_ViewModel_CharacterMoreText(obj.CharacterMoreText, phase);
					Update_ViewModel_HasMoreCharacters(obj.HasMoreCharacters, phase);
					Update_ViewModel_HasNoCharacters(obj.HasNoCharacters, phase);
					Update_ViewModel_CharacterCountText(obj.CharacterCountText, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_StarFilterOptions(obj.StarFilterOptions, phase);
					Update_ViewModel_CharacterSortOptions(obj.CharacterSortOptions, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasOverviewBanners(obj.HasOverviewBanners, phase);
					Update_ViewModel_HasOverviewMovers(obj.HasOverviewMovers, phase);
					Update_ViewModel_OverviewOverdue(obj.OverviewOverdue, phase);
					Update_ViewModel_OverviewValuePicks(obj.OverviewValuePicks, phase);
					Update_ViewModel_OverviewTopTier(obj.OverviewTopTier, phase);
					Update_ViewModel_OverviewFallers(obj.OverviewFallers, phase);
					Update_ViewModel_OverviewRisers(obj.OverviewRisers, phase);
					Update_ViewModel_OverviewBanners(obj.OverviewBanners, phase);
					Update_ViewModel_OverviewInsights(obj.OverviewInsights, phase);
					Update_ViewModel_OverviewKpis(obj.OverviewKpis, phase);
					Update_ViewModel_StatusMessage(obj.StatusMessage, phase);
					Update_ViewModel_DataSourceText(obj.DataSourceText, phase);
					Update_ViewModel_CanExportPdf(obj.CanExportPdf, phase);
					Update_ViewModel_IsLoading(obj.IsLoading, phase);
				}
			}
		}

		private void Update_ViewModel_IsScrollContentVisible(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj199, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsTimeline(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj200, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj260, obj, null);
			}
		}

		private void Update_ViewModel_ShowInitialSkeleton(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj201, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_HasError(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj202, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_ErrorMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj203, obj, null);
			}
		}

		private void Update_ViewModel_IsOverview(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj209, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj254, obj, null);
			}
		}

		private void Update_ViewModel_IsCharacters(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj210, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj255, obj, null);
			}
		}

		private void Update_ViewModel_Spiral(DcAbyssSection obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj211, obj, null);
			}
		}

		private void Update_ViewModel_IsSpiralAbyss(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj211, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj256, obj, null);
			}
		}

		private void Update_ViewModel_Stygian(DcAbyssSection obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj212, obj, null);
			}
		}

		private void Update_ViewModel_IsStygian(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj212, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj257, obj, null);
			}
		}

		private void Update_ViewModel_IsWish(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj213, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj258, obj, null);
			}
		}

		private void Update_ViewModel_IsRerun(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj214, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj259, obj, null);
			}
		}

		private void Update_ViewModel_RerunCards(ObservableCollection<DcRerunCard> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_RerunCards(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj215, obj, null);
			}
		}

		private void Update_ViewModel_RerunHasNone(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj216, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_RerunCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj217, obj, null);
			}
		}

		private void Update_ViewModel_RerunGroupOptions(List<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj219, obj, null);
			}
		}

		private void Update_ViewModel_RerunSortOptions(List<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj220, obj, null);
			}
		}

		private void Update_ViewModel_WishTopCompanions(ObservableCollection<DcCountRow> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_WishTopCompanions(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj221, obj, null);
			}
		}

		private void Update_ViewModel_WishTopReruns(ObservableCollection<DcCountRow> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_WishTopReruns(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj222, obj, null);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj240, obj, null);
			}
		}

		private void Update_ViewModel_WishBanners(ObservableCollection<DcWishBanner> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_WishBanners(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj223, obj, null);
			}
		}

		private void Update_ViewModel_WishMoreText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj224, obj, null);
			}
		}

		private void Update_ViewModel_WishHasMore(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj224, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_WishHasNone(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj225, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_WishCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj226, obj, null);
			}
		}

		private void Update_ViewModel_WishShowCharacters(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj228, obj, null);
			}
		}

		private void Update_ViewModel_WishShowWeapons(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj229, obj, null);
			}
		}

		private void Update_ViewModel_Characters(ObservableCollection<DcCharacterCard> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_Characters(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj230, obj, null);
			}
		}

		private void Update_ViewModel_CharacterMoreText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ContentControl_Content(obj231, obj, null);
			}
		}

		private void Update_ViewModel_HasMoreCharacters(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj231, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_HasNoCharacters(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj232, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_CharacterCountText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj233, obj, null);
			}
		}

		private void Update_ViewModel_StarFilterOptions(List<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj235, obj, null);
			}
		}

		private void Update_ViewModel_CharacterSortOptions(List<DcOption> obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj236, obj, null);
			}
		}

		private void Update_ViewModel_HasOverviewBanners(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj237, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_HasOverviewMovers(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj238, (Visibility)LookupConverter("BoolToVis").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_OverviewOverdue(ObservableCollection<DcRerunCard> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewOverdue(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj239, obj, null);
			}
		}

		private void Update_ViewModel_OverviewValuePicks(ObservableCollection<DcCountRow> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewValuePicks(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj241, obj, null);
			}
		}

		private void Update_ViewModel_OverviewTopTier(ObservableCollection<DcRankRow> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewTopTier(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj242, obj, null);
			}
		}

		private void Update_ViewModel_OverviewFallers(ObservableCollection<DcMoverRow> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewFallers(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj243, obj, null);
			}
		}

		private void Update_ViewModel_OverviewRisers(ObservableCollection<DcMoverRow> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewRisers(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj244, obj, null);
			}
		}

		private void Update_ViewModel_OverviewBanners(ObservableCollection<DcWishBanner> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewBanners(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj245, obj, null);
			}
		}

		private void Update_ViewModel_OverviewInsights(ObservableCollection<DcInsight> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewInsights(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj246, obj, null);
			}
		}

		private void Update_ViewModel_OverviewKpis(ObservableCollection<DcKpiTile> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_OverviewKpis(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj247, obj, null);
			}
		}

		private void Update_ViewModel_StatusMessage(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj248, obj, null);
			}
		}

		private void Update_ViewModel_DataSourceText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj249, obj, null);
			}
		}

		private void Update_ViewModel_CanExportPdf(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj250, obj);
			}
		}

		private void Update_ViewModel_IsLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Control_IsEnabled(obj251, (bool)LookupConverter("InverseBool").Convert(obj, typeof(bool), null, null));
			}
		}
	}

	private bool _isSubscribed;

	private bool _hasShownInitialSkeleton;

	private Window? _hostWindow;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard SkeletonPulseStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard DataContentEntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard RefreshSpinStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform RootLayoutTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer DataContentHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid InitialSkeletonHost;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel InitialSkeletonContent;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private WebView2 TimelineWebView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel TimelineLoadingTip;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform DataContentTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private GridView CharacterGridView;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private AutoSuggestBox CharacterSearchBox;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private FontIcon RefreshIcon;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private RotateTransform RefreshIconRotate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IDataPage_Bindings Bindings;

	public DataViewModel ViewModel { get; }

	public DataPage()
	{
		ViewModel = App.GetService<DataViewModel>();
		InitializeComponent();
		base.Loaded += OnPageLoaded;
		base.Unloaded += OnPageUnloaded;
	}

	private void OnPageLoaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		SubscribeViewModel();
		UpdateInitialLoadingAnimations();
	}

	private void OnPageUnloaded(object sender, RoutedEventArgs e)
	{
		UnsubscribeViewModel();
		StopLoadingAnimations();
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		_hostWindow = (e.Parameter as Window) ?? App.MainWindow;
		await ViewModel.InitializeAsync();
	}

	protected override void OnNavigatedFrom(NavigationEventArgs e)
	{
		UnsubscribeViewModel();
		StopLoadingAnimations();
		base.OnNavigatedFrom(e);
	}

	private void SubscribeViewModel()
	{
		if (!_isSubscribed)
		{
			ViewModel.PropertyChanged += OnViewModelPropertyChanged;
			_isSubscribed = true;
		}
	}

	private void UnsubscribeViewModel()
	{
		if (_isSubscribed)
		{
			ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
			_isSubscribed = false;
		}
	}

	private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if ((propertyName == "ShowInitialSkeleton" || propertyName == "IsLoading") ? true : false)
		{
			UpdateInitialLoadingAnimations();
		}
	}

	private void UpdateInitialLoadingAnimations()
	{
		if (ViewModel.ShowInitialSkeleton)
		{
			_hasShownInitialSkeleton = true;
			DataContentEntranceStoryboard.Stop();
			DataContentHost.Opacity = 0.0;
			DataContentTranslate.Y = 12.0;
			SkeletonPulseStoryboard.Begin();
		}
		else
		{
			SkeletonPulseStoryboard.Stop();
			if (_hasShownInitialSkeleton && !ViewModel.IsLoading && !ViewModel.HasError)
			{
				DataContentEntranceStoryboard.Begin();
				_hasShownInitialSkeleton = false;
			}
		}
	}

	private void StopLoadingAnimations()
	{
		SkeletonPulseStoryboard.Stop();
		DataContentEntranceStoryboard.Stop();
		RefreshSpinStoryboard.Stop();
		RefreshIconRotate.Angle = 0.0;
	}

	private void OnTabClick(object sender, RoutedEventArgs e)
	{
		if (!(sender is ToggleButton toggleButton))
		{
			return;
		}
		toggleButton.IsChecked = true;
		if (int.TryParse(toggleButton.Tag?.ToString(), out var result))
		{
			DataCenterView dataCenterView = (DataCenterView)result;
			ViewModel.SetView(dataCenterView);
			if (dataCenterView == DataCenterView.Timeline)
			{
				EnsureTimelineLoaded();
			}
		}
	}

	private async void OnExportPdfClick(object sender, RoutedEventArgs e)
	{
		await ViewModel.ExportPdfAsync(_hostWindow);
	}

	private async void OnRefreshClick(object sender, RoutedEventArgs e)
	{
		RefreshSpinStoryboard.Begin();
		try
		{
			await ViewModel.RefreshAsync();
		}
		finally
		{
			RefreshSpinStoryboard.Stop();
			RefreshIconRotate.Angle = 0.0;
		}
	}

	private void OnCharacterSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		if (args.Reason != AutoSuggestionBoxTextChangeReason.ProgrammaticChange)
		{
			ViewModel.SearchCharacters(sender.Text);
		}
	}

	private void OnCharacterStarFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem } && int.TryParse(selectedItem.Value, out var result))
		{
			ViewModel.SetCharacterStarFilter(result);
		}
	}

	private void OnCharacterSortChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem })
		{
			ViewModel.SetCharacterSort(selectedItem.Value);
		}
	}

	private void OnShowMoreCharactersClick(object sender, RoutedEventArgs e)
	{
		ViewModel.ShowMoreCharacters();
	}

	private async void OnCharacterItemClick(object sender, ItemClickEventArgs e)
	{
		if (e.ClickedItem is DcCharacterCard card)
		{
			ViewModel.SelectCharacter(card);
			if (ViewModel.SelectedCharacter != null)
			{
				ContentControl content = new ContentControl
				{
					ContentTemplate = (DataTemplate)base.Resources["CharacterDetailTemplate"],
					Content = ViewModel.SelectedCharacter,
					HorizontalContentAlignment = HorizontalAlignment.Stretch,
					VerticalContentAlignment = VerticalAlignment.Stretch
				};
				await new ContentDialog
				{
					XamlRoot = base.XamlRoot,
					Title = ViewModel.SelectedCharacterTitle,
					Content = content,
					CloseButtonText = "DataPage_Close".GetLocalized(),
					DefaultButton = ContentDialogButton.Close,
					Resources = { [(object)"ContentDialogMaxWidth"] = 900.0 }
				}.ShowAsync();
			}
		}
	}

	private void OnAbyssSubViewClick(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton toggleButton)
		{
			toggleButton.IsChecked = true;
			if (toggleButton.DataContext is DcAbyssSection section && int.TryParse(toggleButton.Tag?.ToString(), out var result))
			{
				ViewModel.SetAbyssSubView(section, result);
			}
		}
	}

	private void OnAbyssRankSortChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem, DataContext: DcAbyssSection dataContext })
		{
			ViewModel.SetAbyssRankSort(dataContext, selectedItem.Value);
		}
	}

	private async void OnAbyssVersionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem, DataContext: DcAbyssSection dataContext } && !string.Equals(selectedItem.Value, dataContext.LoadedVersion, StringComparison.Ordinal))
		{
			dataContext.LoadedVersion = selectedItem.Value;
			await ViewModel.ChangeAbyssVersionAsync(dataContext, selectedItem.Value);
		}
	}

	private async void OnAbyssTeamFilterChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem, DataContext: DcAbyssSection dataContext } && !string.Equals(selectedItem.Value, dataContext.LoadedTeamFilter, StringComparison.Ordinal))
		{
			dataContext.LoadedTeamFilter = selectedItem.Value;
			await ViewModel.ChangeTeamFilterAsync(dataContext, selectedItem.Value);
		}
	}

	private void OnShowMoreTeamsClick(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: DcAbyssSection dataContext })
		{
			ViewModel.ShowMoreTeams(dataContext);
		}
	}

	private void OnWishCategoryClick(object sender, RoutedEventArgs e)
	{
		if (sender is ToggleButton toggleButton)
		{
			toggleButton.IsChecked = true;
			ViewModel.SetWishCategory(toggleButton.Tag?.ToString() == "1");
		}
	}

	private void OnWishSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		if (args.Reason != AutoSuggestionBoxTextChangeReason.ProgrammaticChange)
		{
			ViewModel.SearchWish(sender.Text);
		}
	}

	private void OnShowMoreWishClick(object sender, RoutedEventArgs e)
	{
		ViewModel.ShowMoreWish();
	}

	private async void OnWishImageTapped(object sender, TappedRoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: DcWishBanner dataContext } && !string.IsNullOrEmpty(dataContext.Avatar) && Uri.TryCreate(dataContext.Avatar, UriKind.Absolute, out Uri result))
		{
			Image content = new Image
			{
				Source = new BitmapImage(result),
				Stretch = Stretch.Uniform
			};
			await new ContentDialog
			{
				XamlRoot = base.XamlRoot,
				Title = dataContext.Version + "WishBannerImage".GetLocalized(),
				Content = content,
				CloseButtonText = "CloseBtn".GetLocalized(),
				DefaultButton = ContentDialogButton.Close,
				MaxWidth = double.PositiveInfinity
			}.ShowAsync();
		}
	}

	private void OnRerunGroupChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem } && int.TryParse(selectedItem.Value, out var result))
		{
			ViewModel.SetRerunGroup(result);
		}
	}

	private void OnRerunSortChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: DcOption selectedItem })
		{
			ViewModel.SetRerunSort(selectedItem.Value);
		}
	}

	private void OnRerunSearchTextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
	{
		if (args.Reason != AutoSuggestionBoxTextChangeReason.ProgrammaticChange)
		{
			ViewModel.SearchRerun(sender.Text);
		}
	}

	private void EnsureTimelineLoaded()
	{
		if (TimelineWebView.Source != null)
		{
			TimelineWebView.Opacity = 1.0;
			TimelineLoadingTip.Visibility = Visibility.Collapsed;
			return;
		}
		TimelineLoadingTip.Visibility = Visibility.Visible;
		TimelineWebView.Opacity = 0.0;
		TimelineWebView.DefaultBackgroundColor = Color.FromArgb(byte.MaxValue, 28, 28, 34);
		TimelineWebView.NavigationCompleted += TimelineWebView_NavigationCompleted;
		TimelineWebView.WebMessageReceived += TimelineWebView_WebMessageReceived;
		TimelineWebView.Source = new Uri("https://paimon.moe/timeline");
	}

	private void TimelineWebView_WebMessageReceived(WebView2 sender, CoreWebView2WebMessageReceivedEventArgs args)
	{
		if (!(args.TryGetWebMessageAsString() != "TimelineReady"))
		{
			TimelineLoadingTip.Visibility = Visibility.Collapsed;
			TimelineWebView.Opacity = 1.0;
		}
	}

	private async void TimelineWebView_NavigationCompleted(WebView2 sender, CoreWebView2NavigationCompletedEventArgs args)
	{
		if (!args.IsSuccess)
		{
			TimelineLoadingTip.Visibility = Visibility.Collapsed;
		}
		else
		{
			await sender.ExecuteScriptAsync("(function () {\n    var maxRetries = 50;\n    var attempts = 0;\n    var checkExist = setInterval(function () {\n        var target = document.querySelector('div.w-full.overflow-x-auto.px-4.md\\\\:px-8.svelte-1ga4ett');\n        if (target) {\n            clearInterval(checkExist);\n            document.body.innerHTML = '';\n            document.body.appendChild(target);\n            document.body.style.backgroundColor = '#1c1c22';\n            document.body.style.paddingTop = '20px';\n            target.style.display = 'block';\n            target.style.width = '100%';\n            setTimeout(function () {\n                window.chrome.webview.postMessage('TimelineReady');\n            }, 50);\n        } else {\n            attempts++;\n            if (attempts >= maxRetries) {\n                clearInterval(checkExist);\n                window.chrome.webview.postMessage('TimelineReady');\n            }\n        }\n    }, 100);\n})();");
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/DataPage.xaml");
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
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			SkeletonPulseStoryboard = target.As<Storyboard>();
			break;
		case 4:
			DataContentEntranceStoryboard = target.As<Storyboard>();
			break;
		case 5:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 6:
			RefreshSpinStoryboard = target.As<Storyboard>();
			break;
		case 39:
			target.As<Button>().Click += OnShowMoreTeamsClick;
			break;
		case 40:
			target.As<ComboBox>().SelectionChanged += OnAbyssRankSortChanged;
			break;
		case 41:
			target.As<ComboBox>().SelectionChanged += OnAbyssTeamFilterChanged;
			break;
		case 42:
			target.As<ToggleButton>().Click += OnAbyssSubViewClick;
			break;
		case 43:
			target.As<ToggleButton>().Click += OnAbyssSubViewClick;
			break;
		case 44:
			target.As<ToggleButton>().Click += OnAbyssSubViewClick;
			break;
		case 51:
			target.As<ComboBox>().SelectionChanged += OnAbyssVersionChanged;
			break;
		case 95:
			target.As<Border>().Tapped += OnWishImageTapped;
			break;
		case 197:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 198:
			RootLayoutTranslate = target.As<TranslateTransform>();
			break;
		case 199:
			DataContentHost = target.As<ScrollViewer>();
			break;
		case 201:
			InitialSkeletonHost = target.As<Grid>();
			break;
		case 204:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 205:
			InitialSkeletonContent = target.As<StackPanel>();
			break;
		case 206:
			TimelineWebView = target.As<WebView2>();
			break;
		case 207:
			TimelineLoadingTip = target.As<StackPanel>();
			break;
		case 208:
			DataContentTranslate = target.As<TranslateTransform>();
			break;
		case 218:
			target.As<AutoSuggestBox>().TextChanged += OnRerunSearchTextChanged;
			break;
		case 219:
			target.As<ComboBox>().SelectionChanged += OnRerunGroupChanged;
			break;
		case 220:
			target.As<ComboBox>().SelectionChanged += OnRerunSortChanged;
			break;
		case 224:
			target.As<Button>().Click += OnShowMoreWishClick;
			break;
		case 227:
			target.As<AutoSuggestBox>().TextChanged += OnWishSearchTextChanged;
			break;
		case 228:
			target.As<ToggleButton>().Click += OnWishCategoryClick;
			break;
		case 229:
			target.As<ToggleButton>().Click += OnWishCategoryClick;
			break;
		case 230:
			CharacterGridView = target.As<GridView>();
			CharacterGridView.ItemClick += OnCharacterItemClick;
			break;
		case 231:
			target.As<Button>().Click += OnShowMoreCharactersClick;
			break;
		case 234:
			CharacterSearchBox = target.As<AutoSuggestBox>();
			CharacterSearchBox.TextChanged += OnCharacterSearchTextChanged;
			break;
		case 235:
			target.As<ComboBox>().SelectionChanged += OnCharacterStarFilterChanged;
			break;
		case 236:
			target.As<ComboBox>().SelectionChanged += OnCharacterSortChanged;
			break;
		case 250:
			target.As<Button>().Click += OnExportPdfClick;
			break;
		case 251:
			target.As<Button>().Click += OnRefreshClick;
			break;
		case 252:
			RefreshIcon = target.As<FontIcon>();
			break;
		case 253:
			RefreshIconRotate = target.As<RotateTransform>();
			break;
		case 254:
			target.As<ToggleButton>().Click += OnTabClick;
			break;
		case 255:
			target.As<ToggleButton>().Click += OnTabClick;
			break;
		case 256:
			target.As<ToggleButton>().Click += OnTabClick;
			break;
		case 257:
			target.As<ToggleButton>().Click += OnTabClick;
			break;
		case 258:
			target.As<ToggleButton>().Click += OnTabClick;
			break;
		case 259:
			target.As<ToggleButton>().Click += OnTabClick;
			break;
		case 260:
			target.As<ToggleButton>().Click += OnTabClick;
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
			DataPage_obj1_Bindings dataPage_obj1_Bindings = new DataPage_obj1_Bindings();
			result = dataPage_obj1_Bindings;
			dataPage_obj1_Bindings.SetDataRoot(this);
			dataPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = dataPage_obj1_Bindings;
			obj.Loading += dataPage_obj1_Bindings.Loading;
			break;
		}
		case 8:
		{
			ScrollViewer scrollViewer = (ScrollViewer)target;
			DataPage_obj8_Bindings dataPage_obj8_Bindings = new DataPage_obj8_Bindings();
			result = dataPage_obj8_Bindings;
			dataPage_obj8_Bindings.SetDataRoot(scrollViewer.DataContext);
			dataPage_obj8_Bindings.SetConverterLookupRoot(this);
			scrollViewer.DataContextChanged += dataPage_obj8_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(scrollViewer, dataPage_obj8_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(scrollViewer, dataPage_obj8_Bindings);
			break;
		}
		case 32:
		{
			StackPanel stackPanel = (StackPanel)target;
			DataPage_obj32_Bindings dataPage_obj32_Bindings = new DataPage_obj32_Bindings();
			result = dataPage_obj32_Bindings;
			dataPage_obj32_Bindings.SetDataRoot(stackPanel.DataContext);
			dataPage_obj32_Bindings.SetConverterLookupRoot(this);
			stackPanel.DataContextChanged += dataPage_obj32_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(stackPanel, dataPage_obj32_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(stackPanel, dataPage_obj32_Bindings);
			break;
		}
		case 55:
		{
			Border border7 = (Border)target;
			DataPage_obj55_Bindings dataPage_obj55_Bindings = new DataPage_obj55_Bindings();
			result = dataPage_obj55_Bindings;
			dataPage_obj55_Bindings.SetDataRoot(border7.DataContext);
			dataPage_obj55_Bindings.SetConverterLookupRoot(this);
			border7.DataContextChanged += dataPage_obj55_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border7, dataPage_obj55_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border7, dataPage_obj55_Bindings);
			break;
		}
		case 74:
		{
			Border border6 = (Border)target;
			DataPage_obj74_Bindings dataPage_obj74_Bindings = new DataPage_obj74_Bindings();
			result = dataPage_obj74_Bindings;
			dataPage_obj74_Bindings.SetDataRoot(border6.DataContext);
			dataPage_obj74_Bindings.SetConverterLookupRoot(this);
			border6.DataContextChanged += dataPage_obj74_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border6, dataPage_obj74_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border6, dataPage_obj74_Bindings);
			break;
		}
		case 89:
		{
			Border border5 = (Border)target;
			DataPage_obj89_Bindings dataPage_obj89_Bindings = new DataPage_obj89_Bindings();
			result = dataPage_obj89_Bindings;
			dataPage_obj89_Bindings.SetDataRoot(border5.DataContext);
			dataPage_obj89_Bindings.SetConverterLookupRoot(this);
			border5.DataContextChanged += dataPage_obj89_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border5, dataPage_obj89_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border5, dataPage_obj89_Bindings);
			break;
		}
		case 100:
		{
			Border border4 = (Border)target;
			DataPage_obj100_Bindings dataPage_obj100_Bindings = new DataPage_obj100_Bindings();
			result = dataPage_obj100_Bindings;
			dataPage_obj100_Bindings.SetDataRoot(border4.DataContext);
			border4.DataContextChanged += dataPage_obj100_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border4, dataPage_obj100_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border4, dataPage_obj100_Bindings);
			break;
		}
		case 103:
		{
			AvatarCard avatarCard3 = (AvatarCard)target;
			DataPage_obj103_Bindings dataPage_obj103_Bindings = new DataPage_obj103_Bindings();
			result = dataPage_obj103_Bindings;
			dataPage_obj103_Bindings.SetDataRoot(avatarCard3.DataContext);
			avatarCard3.DataContextChanged += dataPage_obj103_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard3, dataPage_obj103_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard3, dataPage_obj103_Bindings);
			break;
		}
		case 105:
		{
			Border border3 = (Border)target;
			DataPage_obj105_Bindings dataPage_obj105_Bindings = new DataPage_obj105_Bindings();
			result = dataPage_obj105_Bindings;
			dataPage_obj105_Bindings.SetDataRoot(border3.DataContext);
			dataPage_obj105_Bindings.SetConverterLookupRoot(this);
			border3.DataContextChanged += dataPage_obj105_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border3, dataPage_obj105_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border3, dataPage_obj105_Bindings);
			break;
		}
		case 116:
		{
			AvatarCard avatarCard2 = (AvatarCard)target;
			DataPage_obj116_Bindings dataPage_obj116_Bindings = new DataPage_obj116_Bindings();
			result = dataPage_obj116_Bindings;
			dataPage_obj116_Bindings.SetDataRoot(avatarCard2.DataContext);
			avatarCard2.DataContextChanged += dataPage_obj116_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard2, dataPage_obj116_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard2, dataPage_obj116_Bindings);
			break;
		}
		case 118:
		{
			Border border2 = (Border)target;
			DataPage_obj118_Bindings dataPage_obj118_Bindings = new DataPage_obj118_Bindings();
			result = dataPage_obj118_Bindings;
			dataPage_obj118_Bindings.SetDataRoot(border2.DataContext);
			dataPage_obj118_Bindings.SetConverterLookupRoot(this);
			border2.DataContextChanged += dataPage_obj118_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border2, dataPage_obj118_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border2, dataPage_obj118_Bindings);
			break;
		}
		case 125:
		{
			AvatarCard avatarCard = (AvatarCard)target;
			DataPage_obj125_Bindings dataPage_obj125_Bindings = new DataPage_obj125_Bindings();
			result = dataPage_obj125_Bindings;
			dataPage_obj125_Bindings.SetDataRoot(avatarCard.DataContext);
			avatarCard.DataContextChanged += dataPage_obj125_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(avatarCard, dataPage_obj125_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(avatarCard, dataPage_obj125_Bindings);
			break;
		}
		case 127:
		{
			Grid grid6 = (Grid)target;
			DataPage_obj127_Bindings dataPage_obj127_Bindings = new DataPage_obj127_Bindings();
			result = dataPage_obj127_Bindings;
			dataPage_obj127_Bindings.SetDataRoot(grid6.DataContext);
			dataPage_obj127_Bindings.SetConverterLookupRoot(this);
			grid6.DataContextChanged += dataPage_obj127_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid6, dataPage_obj127_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid6, dataPage_obj127_Bindings);
			break;
		}
		case 142:
		{
			Grid grid5 = (Grid)target;
			DataPage_obj142_Bindings dataPage_obj142_Bindings = new DataPage_obj142_Bindings();
			result = dataPage_obj142_Bindings;
			dataPage_obj142_Bindings.SetDataRoot(grid5.DataContext);
			dataPage_obj142_Bindings.SetConverterLookupRoot(this);
			grid5.DataContextChanged += dataPage_obj142_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid5, dataPage_obj142_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid5, dataPage_obj142_Bindings);
			break;
		}
		case 150:
		{
			Grid grid4 = (Grid)target;
			DataPage_obj150_Bindings dataPage_obj150_Bindings = new DataPage_obj150_Bindings();
			result = dataPage_obj150_Bindings;
			dataPage_obj150_Bindings.SetDataRoot(grid4.DataContext);
			dataPage_obj150_Bindings.SetConverterLookupRoot(this);
			grid4.DataContextChanged += dataPage_obj150_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid4, dataPage_obj150_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid4, dataPage_obj150_Bindings);
			break;
		}
		case 158:
		{
			Grid grid3 = (Grid)target;
			DataPage_obj158_Bindings dataPage_obj158_Bindings = new DataPage_obj158_Bindings();
			result = dataPage_obj158_Bindings;
			dataPage_obj158_Bindings.SetDataRoot(grid3.DataContext);
			dataPage_obj158_Bindings.SetConverterLookupRoot(this);
			grid3.DataContextChanged += dataPage_obj158_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid3, dataPage_obj158_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid3, dataPage_obj158_Bindings);
			break;
		}
		case 164:
		{
			Grid grid2 = (Grid)target;
			DataPage_obj164_Bindings dataPage_obj164_Bindings = new DataPage_obj164_Bindings();
			result = dataPage_obj164_Bindings;
			dataPage_obj164_Bindings.SetDataRoot(grid2.DataContext);
			dataPage_obj164_Bindings.SetConverterLookupRoot(this);
			grid2.DataContextChanged += dataPage_obj164_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, dataPage_obj164_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, dataPage_obj164_Bindings);
			break;
		}
		case 169:
		{
			Grid grid = (Grid)target;
			DataPage_obj169_Bindings dataPage_obj169_Bindings = new DataPage_obj169_Bindings();
			result = dataPage_obj169_Bindings;
			dataPage_obj169_Bindings.SetDataRoot(grid.DataContext);
			dataPage_obj169_Bindings.SetConverterLookupRoot(this);
			grid.DataContextChanged += dataPage_obj169_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, dataPage_obj169_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, dataPage_obj169_Bindings);
			break;
		}
		case 176:
		{
			Border border = (Border)target;
			DataPage_obj176_Bindings dataPage_obj176_Bindings = new DataPage_obj176_Bindings();
			result = dataPage_obj176_Bindings;
			dataPage_obj176_Bindings.SetDataRoot(border.DataContext);
			dataPage_obj176_Bindings.SetConverterLookupRoot(this);
			border.DataContextChanged += dataPage_obj176_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(border, dataPage_obj176_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(border, dataPage_obj176_Bindings);
			break;
		}
		}
		return result;
	}
}
