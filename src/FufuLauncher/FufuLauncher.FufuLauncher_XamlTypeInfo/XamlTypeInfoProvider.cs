using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Controls;
using FufuLauncher.Converters;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Models.CycleChallenge;
using FufuLauncher.Models.Miyoushe;
using FufuLauncher.Selectors;
using FufuLauncher.Services;
using FufuLauncher.Services.Background;
using FufuLauncher.Tray;
using FufuLauncher.ViewModels;
using FufuLauncher.Views;
using FufuLauncher.Views.Controls;
using FufuLauncher.Views.Controls.CycleChallenge;
using H.NotifyIcon;
using H.NotifyIcon.Core;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.UI.Xaml;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.XamlTypeInfo;
using Microsoft.Web.WebView2.Core;
using MihoyoBBS;
using WinUIEx;
using WinUIEx.WinUIEx_XamlTypeInfo;
using Windows.ApplicationModel.Contacts;
using Windows.Foundation;
using Windows.Globalization.NumberFormatting;
using Windows.UI;

namespace FufuLauncher.FufuLauncher_XamlTypeInfo;

[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
[DebuggerNonUserCode]
internal class XamlTypeInfoProvider
{
	private Dictionary<string, IXamlType> _xamlTypeCacheByName = new Dictionary<string, IXamlType>();

	private Dictionary<Type, IXamlType> _xamlTypeCacheByType = new Dictionary<Type, IXamlType>();

	private Dictionary<string, IXamlMember> _xamlMembers = new Dictionary<string, IXamlMember>();

	private string[] _typeNameTable;

	private Type[] _typeTable;

	private List<IXamlMetadataProvider> _otherProviders;

	private List<IXamlMetadataProvider> OtherProviders
	{
		get
		{
			if (_otherProviders == null)
			{
				List<IXamlMetadataProvider> list = new List<IXamlMetadataProvider>();
				IXamlMetadataProvider item = new XamlControlsXamlMetaDataProvider();
				list.Add(item);
				item = new WinUIEx.WinUIEx_XamlTypeInfo.XamlMetaDataProvider();
				list.Add(item);
				_otherProviders = list;
			}
			return _otherProviders;
		}
	}

	public IXamlType GetXamlTypeByType(Type type)
	{
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByType.TryGetValue(type, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByType(type);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForType(type);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlType GetXamlTypeByName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		IXamlType value;
		lock (_xamlTypeCacheByType)
		{
			if (_xamlTypeCacheByName.TryGetValue(typeName, out value))
			{
				return value;
			}
			int num = LookupTypeIndexByName(typeName);
			if (num != -1)
			{
				value = CreateXamlType(num);
			}
			XamlUserType xamlUserType = value as XamlUserType;
			if (value == null || (xamlUserType != null && xamlUserType.IsReturnTypeStub && !xamlUserType.IsLocalType))
			{
				IXamlType xamlType = CheckOtherMetadataProvidersForName(typeName);
				if (xamlType != null && (xamlType.IsConstructible || value == null))
				{
					value = xamlType;
				}
			}
			if (value != null)
			{
				_xamlTypeCacheByName.Add(value.FullName, value);
				_xamlTypeCacheByType.Add(value.UnderlyingType, value);
			}
		}
		return value;
	}

	public IXamlMember GetMemberByLongName(string longMemberName)
	{
		if (string.IsNullOrEmpty(longMemberName))
		{
			return null;
		}
		IXamlMember value;
		lock (_xamlMembers)
		{
			if (_xamlMembers.TryGetValue(longMemberName, out value))
			{
				return value;
			}
			value = CreateXamlMember(longMemberName);
			if (value != null)
			{
				_xamlMembers.Add(longMemberName, value);
			}
		}
		return value;
	}

	private void InitTypeTables()
	{
		_typeNameTable = new string[343];
		_typeNameTable[0] = "Microsoft.UI.Xaml.Controls.XamlControlsResources";
		_typeNameTable[1] = "Microsoft.UI.Xaml.ResourceDictionary";
		_typeNameTable[2] = "Object";
		_typeNameTable[3] = "Boolean";
		_typeNameTable[4] = "FufuLauncher.Helpers.TrimmedToolTip";
		_typeNameTable[5] = "Microsoft.UI.Xaml.DependencyObject";
		_typeNameTable[6] = "Microsoft.UI.Xaml.Controls.NavigationViewItemHeader";
		_typeNameTable[7] = "Microsoft.UI.Xaml.Controls.NavigationViewItemBase";
		_typeNameTable[8] = "Microsoft.UI.Xaml.Controls.ContentControl";
		_typeNameTable[9] = "FufuLauncher.Helpers.ImageFadeInHelper";
		_typeNameTable[10] = "FufuLauncher.Helpers.DateTimeConverter";
		_typeNameTable[11] = "FufuLauncher.Helpers.BoolNegationConverter";
		_typeNameTable[12] = "FufuLauncher.Helpers.BoolToVisibilityConverter";
		_typeNameTable[13] = "FufuLauncher.Helpers.BoolToGlyphConverter";
		_typeNameTable[14] = "FufuLauncher.Helpers.NullToVisibilityConverter";
		_typeNameTable[15] = "FufuLauncher.Helpers.IntToVisibilityConverter";
		_typeNameTable[16] = "FufuLauncher.Helpers.Loc";
		_typeNameTable[17] = "Microsoft.UI.Xaml.Markup.MarkupExtension";
		_typeNameTable[18] = "String";
		_typeNameTable[19] = "FufuLauncher.Controls.ColorPickerButton";
		_typeNameTable[20] = "Microsoft.UI.Xaml.Controls.UserControl";
		_typeNameTable[21] = "Windows.UI.Color";
		_typeNameTable[22] = "System.ValueType";
		_typeNameTable[23] = "Microsoft.UI.Xaml.Media.AcrylicBrush";
		_typeNameTable[24] = "Microsoft.UI.Xaml.Media.XamlCompositionBrushBase";
		_typeNameTable[25] = "Double";
		_typeNameTable[26] = "System.Nullable`1<Double>";
		_typeNameTable[27] = "TimeSpan";
		_typeNameTable[28] = "FufuLauncher.Helpers.EnumToIntConverter";
		_typeNameTable[29] = "Microsoft.UI.Xaml.Controls.InfoBar";
		_typeNameTable[30] = "Microsoft.UI.Xaml.Controls.Control";
		_typeNameTable[31] = "Microsoft.UI.Xaml.Controls.InfoBarSeverity";
		_typeNameTable[32] = "System.Enum";
		_typeNameTable[33] = "Microsoft.UI.Xaml.Controls.Primitives.ButtonBase";
		_typeNameTable[34] = "System.Windows.Input.ICommand";
		_typeNameTable[35] = "Microsoft.UI.Xaml.Style";
		_typeNameTable[36] = "Microsoft.UI.Xaml.DataTemplate";
		_typeNameTable[37] = "Microsoft.UI.Xaml.Controls.IconSource";
		_typeNameTable[38] = "Microsoft.UI.Xaml.Controls.InfoBarTemplateSettings";
		_typeNameTable[39] = "Microsoft.UI.Xaml.Controls.NumberBox";
		_typeNameTable[40] = "Microsoft.UI.Xaml.Controls.NumberBoxSpinButtonPlacementMode";
		_typeNameTable[41] = "Windows.Globalization.NumberFormatting.INumberFormatter2";
		_typeNameTable[42] = "Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase";
		_typeNameTable[43] = "Microsoft.UI.Xaml.Media.SolidColorBrush";
		_typeNameTable[44] = "Microsoft.UI.Xaml.TextReadingOrder";
		_typeNameTable[45] = "Microsoft.UI.Xaml.Controls.NumberBoxValidationMode";
		_typeNameTable[46] = "Microsoft.UI.Xaml.Controls.Expander";
		_typeNameTable[47] = "Microsoft.UI.Xaml.Controls.ExpandDirection";
		_typeNameTable[48] = "Microsoft.UI.Xaml.Controls.DataTemplateSelector";
		_typeNameTable[49] = "Microsoft.UI.Xaml.Controls.ExpanderTemplateSettings";
		_typeNameTable[50] = "FufuLauncher.Controls.ImageSourcePanel";
		_typeNameTable[51] = "FufuLauncher.ViewModels.ImageSourceViewModel";
		_typeNameTable[52] = "CommunityToolkit.Mvvm.ComponentModel.ObservableObject";
		_typeNameTable[53] = "FufuLauncher.Controls.ServiceResponseTimeGraph";
		_typeNameTable[54] = "FufuLauncher.Controls.ServiceUptimeGraph";
		_typeNameTable[55] = "FufuLauncher.Controls.SpeedGraph";
		_typeNameTable[56] = "FufuLauncher.Controls.SpeedGraphBackgroundMode";
		_typeNameTable[57] = "Int32";
		_typeNameTable[58] = "Microsoft.UI.Xaml.Visibility";
		_typeNameTable[59] = "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl";
		_typeNameTable[60] = "Microsoft.Graphics.Canvas.CanvasDevice";
		_typeNameTable[61] = "Single";
		_typeNameTable[62] = "Windows.Foundation.Size";
		_typeNameTable[63] = "WinUIEx.WindowEx";
		_typeNameTable[64] = "Microsoft.UI.Xaml.Window";
		_typeNameTable[65] = "Microsoft.UI.Windowing.AppWindow";
		_typeNameTable[66] = "WinUIEx.Icon";
		_typeNameTable[67] = "WinUIEx.WindowState";
		_typeNameTable[68] = "Microsoft.UI.Windowing.AppWindowPresenter";
		_typeNameTable[69] = "Microsoft.UI.Windowing.AppWindowPresenterKind";
		_typeNameTable[70] = "WinUIEx.SystemBackdrop";
		_typeNameTable[71] = "H.NotifyIcon.TaskbarIcon";
		_typeNameTable[72] = "Microsoft.UI.Xaml.FrameworkElement";
		_typeNameTable[73] = "Microsoft.UI.Xaml.Media.ImageSource";
		_typeNameTable[74] = "H.NotifyIcon.Core.TrayIcon";
		_typeNameTable[75] = "H.NotifyIcon.Core.PopupActivationMode";
		_typeNameTable[76] = "H.NotifyIcon.ContextMenuMode";
		_typeNameTable[77] = "Microsoft.UI.Xaml.UIElement";
		_typeNameTable[78] = "Microsoft.UI.Xaml.Controls.Primitives.Popup";
		_typeNameTable[79] = "Microsoft.UI.Xaml.Controls.Primitives.PlacementMode";
		_typeNameTable[80] = "Microsoft.UI.Xaml.Thickness";
		_typeNameTable[81] = "Guid";
		_typeNameTable[82] = "System.Drawing.Icon";
		_typeNameTable[83] = "System.MarshalByRefObject";
		_typeNameTable[84] = "Microsoft.UI.Xaml.Controls.ToolTip";
		_typeNameTable[85] = "Microsoft.UI.Xaml.Controls.NavigationView";
		_typeNameTable[86] = "Microsoft.UI.Xaml.Controls.NavigationViewPaneDisplayMode";
		_typeNameTable[87] = "Microsoft.UI.Xaml.Controls.NavigationViewBackButtonVisible";
		_typeNameTable[88] = "System.Collections.Generic.IList`1<Object>";
		_typeNameTable[89] = "Microsoft.UI.Xaml.Controls.AutoSuggestBox";
		_typeNameTable[90] = "Microsoft.UI.Xaml.Controls.NavigationViewDisplayMode";
		_typeNameTable[91] = "Microsoft.UI.Xaml.Controls.StyleSelector";
		_typeNameTable[92] = "Microsoft.UI.Xaml.Controls.NavigationViewOverflowLabelMode";
		_typeNameTable[93] = "Microsoft.UI.Xaml.Controls.NavigationViewSelectionFollowsFocus";
		_typeNameTable[94] = "Microsoft.UI.Xaml.Controls.NavigationViewShoulderNavigationEnabled";
		_typeNameTable[95] = "Microsoft.UI.Xaml.Controls.NavigationViewTemplateSettings";
		_typeNameTable[96] = "Microsoft.UI.Xaml.CornerRadius";
		_typeNameTable[97] = "Microsoft.UI.Xaml.Controls.NavigationViewItem";
		_typeNameTable[98] = "Microsoft.UI.Xaml.Controls.IconElement";
		_typeNameTable[99] = "Microsoft.UI.Xaml.Controls.InfoBadge";
		_typeNameTable[100] = "Microsoft.UI.Xaml.Controls.PersonPicture";
		_typeNameTable[101] = "Windows.ApplicationModel.Contacts.Contact";
		_typeNameTable[102] = "Microsoft.UI.Xaml.Controls.PersonPictureTemplateSettings";
		_typeNameTable[103] = "FufuLauncher.MainWindow";
		_typeNameTable[104] = "FufuLauncher.Services.Background.BackgroundRenderResult";
		_typeNameTable[105] = "CommunityToolkit.Mvvm.Input.IRelayCommand";
		_typeNameTable[106] = "FufuLauncher.Controls.ItemRarityBackground";
		_typeNameTable[107] = "Microsoft.UI.Xaml.Media.Brush";
		_typeNameTable[108] = "Microsoft.UI.Xaml.Controls.GridViewHeaderItem";
		_typeNameTable[109] = "Microsoft.UI.Xaml.Controls.GridViewItem";
		_typeNameTable[110] = "FufuLauncher.Tray.InputActiveDesktopAcrylicBackdrop";
		_typeNameTable[111] = "Microsoft.UI.Xaml.Media.SystemBackdrop";
		_typeNameTable[112] = "FufuLauncher.Tray.TrayContextMenu";
		_typeNameTable[113] = "Microsoft.UI.Xaml.Controls.Flyout";
		_typeNameTable[114] = "FufuLauncher.Views.CloudPasswordInput";
		_typeNameTable[115] = "FufuLauncher.Views.Controls.CycleChallenge.RemoteImage";
		_typeNameTable[116] = "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard";
		_typeNameTable[117] = "Microsoft.UI.Xaml.Controls.ItemsRepeater";
		_typeNameTable[118] = "Microsoft.UI.Xaml.Controls.Layout";
		_typeNameTable[119] = "Microsoft.UI.Xaml.Controls.ItemCollectionTransitionProvider";
		_typeNameTable[120] = "Microsoft.UI.Xaml.Controls.ItemsSourceView";
		_typeNameTable[121] = "Microsoft.UI.Xaml.Controls.StackLayout";
		_typeNameTable[122] = "Microsoft.UI.Xaml.Controls.VirtualizingLayout";
		_typeNameTable[123] = "Microsoft.UI.Xaml.Controls.Orientation";
		_typeNameTable[124] = "Microsoft.UI.Xaml.Controls.IndexBasedLayoutOrientation";
		_typeNameTable[125] = "Microsoft.UI.Xaml.Controls.UniformGridLayout";
		_typeNameTable[126] = "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsStretch";
		_typeNameTable[127] = "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsJustification";
		_typeNameTable[128] = "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel";
		_typeNameTable[129] = "FufuLauncher.Models.CycleChallenge.SpiralAbyssDisplay";
		_typeNameTable[130] = "System.Collections.Generic.IReadOnlyList`1<FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssKpiCard>";
		_typeNameTable[131] = "System.Collections.Generic.IReadOnlyList`1<FufuLauncher.Models.CycleChallenge.SpiralAbyssFloor>";
		_typeNameTable[132] = "System.Collections.Generic.IReadOnlyList`1<FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssRankSectionView>";
		_typeNameTable[133] = "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel";
		_typeNameTable[134] = "FufuLauncher.Models.CycleChallenge.HardChallengeDisplay";
		_typeNameTable[135] = "FufuLauncher.Models.CycleChallenge.StygianMode";
		_typeNameTable[136] = "FufuLauncher.Views.Controls.CycleChallenge.TheaterPanel";
		_typeNameTable[137] = "FufuLauncher.Models.CycleChallenge.RoleCombatDisplay";
		_typeNameTable[138] = "FufuLauncher.Views.GameAnnouncementBanner";
		_typeNameTable[139] = "FufuLauncher.Views.GameRoleSelector";
		_typeNameTable[140] = "FufuLauncher.Services.GameRoleScope";
		_typeNameTable[141] = "FufuLauncher.Views.GenshinHDRSettingPanel";
		_typeNameTable[142] = "FufuLauncher.Helpers.WindowModeEnumToBooleanConverter";
		_typeNameTable[143] = "FufuLauncher.Views.Controls.LaunchConfigurationPanel";
		_typeNameTable[144] = "FufuLauncher.ViewModels.LaunchConfigurationViewModel";
		_typeNameTable[145] = "FufuLauncher.Views.MiyousheImageConverter";
		_typeNameTable[146] = "Microsoft.UI.Xaml.Controls.ProgressBar";
		_typeNameTable[147] = "Microsoft.UI.Xaml.Controls.Primitives.RangeBase";
		_typeNameTable[148] = "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings";
		_typeNameTable[149] = "Microsoft.UI.Xaml.Controls.Primitives.Thumb";
		_typeNameTable[150] = "FufuLauncher.Views.MiyousheShopView";
		_typeNameTable[151] = "FufuLauncher.Views.Controls.QuickFpsConfigurationPanel";
		_typeNameTable[152] = "FufuLauncher.ViewModels.QuickFpsConfigurationViewModel";
		_typeNameTable[153] = "Microsoft.UI.Xaml.Controls.ProgressRing";
		_typeNameTable[154] = "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings";
		_typeNameTable[155] = "FufuLauncher.Views.GachaDialog";
		_typeNameTable[156] = "Microsoft.UI.Xaml.Controls.ContentDialog";
		_typeNameTable[157] = "FufuLauncher.ViewModels.GachaViewModel";
		_typeNameTable[158] = "CommunityToolkit.Mvvm.ComponentModel.ObservableRecipient";
		_typeNameTable[159] = "FufuLauncher.Views.MobileCaptchaDialog";
		_typeNameTable[160] = "FufuLauncher.Views.OverseaEmailVerificationDialog";
		_typeNameTable[161] = "FufuLauncher.Views.OverseaPasswordLoginDialog";
		_typeNameTable[162] = "FufuLauncher.Views.AboutPage";
		_typeNameTable[163] = "Microsoft.UI.Xaml.Controls.Page";
		_typeNameTable[164] = "FufuLauncher.Helpers.NullToOpacityConverter";
		_typeNameTable[165] = "FufuLauncher.Helpers.DictionarySafeConverter";
		_typeNameTable[166] = "FufuLauncher.Converters.EmptyCountToVisibilityConverter";
		_typeNameTable[167] = "Microsoft.UI.Xaml.Controls.Button";
		_typeNameTable[168] = "Microsoft.UI.Xaml.Controls.Primitives.ToggleButton";
		_typeNameTable[169] = "FufuLauncher.Views.AccountPage";
		_typeNameTable[170] = "FufuLauncher.ViewModels.AccountViewModel";
		_typeNameTable[171] = "FufuLauncher.ViewModels.ControlPanelViewModel";
		_typeNameTable[172] = "FufuLauncher.Views.AdvancedServerSwitchPage";
		_typeNameTable[173] = "FufuLauncher.Views.AgreementPage";
		_typeNameTable[174] = "FufuLauncher.ViewModels.AgreementViewModel";
		_typeNameTable[175] = "Microsoft.UI.Xaml.Controls.WebView2";
		_typeNameTable[176] = "Microsoft.Web.WebView2.Core.CoreWebView2";
		_typeNameTable[177] = "System.Uri";
		_typeNameTable[178] = "FufuLauncher.Views.AnnouncementPage";
		_typeNameTable[179] = "FufuLauncher.Views.ControlPanelPage";
		_typeNameTable[180] = "FufuLauncher.ViewModels.MainViewModel";
		_typeNameTable[181] = "Microsoft.UI.Xaml.Controls.ListViewItem";
		_typeNameTable[182] = "FufuLauncher.Views.CycleChallengePage";
		_typeNameTable[183] = "FufuLauncher.ViewModels.CycleChallengeViewModel";
		_typeNameTable[184] = "FufuLauncher.Views.BooleanToVisibilityConverter";
		_typeNameTable[185] = "FufuLauncher.Views.DataCenterBrushConverter";
		_typeNameTable[186] = "FufuLauncher.Helpers.InverseBoolConverter";
		_typeNameTable[187] = "FufuLauncher.Views.DataPage";
		_typeNameTable[188] = "FufuLauncher.ViewModels.DataViewModel";
		_typeNameTable[189] = "FufuLauncher.Views.EasterEggPage";
		_typeNameTable[190] = "FufuLauncher.Views.GameAnnouncementContentPage";
		_typeNameTable[191] = "FufuLauncher.Views.GameAnnouncementListPage";
		_typeNameTable[192] = "FufuLauncher.ViewModels.GameAnnouncementViewModel";
		_typeNameTable[193] = "FufuLauncher.Views.StringToInitialConverter";
		_typeNameTable[194] = "FufuLauncher.Views.GameSettingsPage";
		_typeNameTable[195] = "Microsoft.UI.Xaml.Controls.TreeView";
		_typeNameTable[196] = "Microsoft.UI.Xaml.Controls.TreeViewSelectionMode";
		_typeNameTable[197] = "Microsoft.UI.Xaml.Media.Animation.TransitionCollection";
		_typeNameTable[198] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>";
		_typeNameTable[199] = "Microsoft.UI.Xaml.Controls.TreeViewNode";
		_typeNameTable[200] = "FufuLauncher.Views.HelpPage";
		_typeNameTable[201] = "FufuLauncher.ViewModels.HelpViewModel";
		_typeNameTable[202] = "FufuLauncher.Views.HiddenPage";
		_typeNameTable[203] = "FufuLauncher.Helpers.StringToImageSourceConverter";
		_typeNameTable[204] = "FufuLauncher.Views.LanguageSelectionPage";
		_typeNameTable[205] = "FufuLauncher.ViewModels.LanguageSelectionViewModel";
		_typeNameTable[206] = "FufuLauncher.Views.MainPage";
		_typeNameTable[207] = "Microsoft.UI.Xaml.Input.XamlUICommand";
		_typeNameTable[208] = "FufuLauncher.Views.MapPage";
		_typeNameTable[209] = "FufuLauncher.Views.OtherPage";
		_typeNameTable[210] = "FufuLauncher.ViewModels.OtherViewModel";
		_typeNameTable[211] = "FufuLauncher.Selectors.PluginConfigTemplateSelector";
		_typeNameTable[212] = "FufuLauncher.Views.PluginConfigPage";
		_typeNameTable[213] = "FufuLauncher.Converters.BoolInverter";
		_typeNameTable[214] = "FufuLauncher.Views.PluginPage";
		_typeNameTable[215] = "FufuLauncher.ViewModels.PluginViewModel";
		_typeNameTable[216] = "FufuLauncher.Selectors.SettingTemplateSelector";
		_typeNameTable[217] = "FufuLauncher.Views.PluginSettingsPage";
		_typeNameTable[218] = "FufuLauncher.ViewModels.PluginSettingsViewModel";
		_typeNameTable[219] = "FufuLauncher.Converters.StringToImageSourceConverter";
		_typeNameTable[220] = "Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem";
		_typeNameTable[221] = "Microsoft.UI.Xaml.Controls.MenuFlyoutItem";
		_typeNameTable[222] = "Microsoft.UI.Xaml.Controls.MenuFlyoutSubItem";
		_typeNameTable[223] = "FufuLauncher.Views.PluginStorePage";
		_typeNameTable[224] = "FufuLauncher.ViewModels.PluginStoreViewModel";
		_typeNameTable[225] = "System.Collections.Generic.IReadOnlyList`1<Int32>";
		_typeNameTable[226] = "FufuLauncher.Helpers.EnumToBooleanConverter";
		_typeNameTable[227] = "FufuLauncher.Helpers.LanguageEnumToBooleanConverter";
		_typeNameTable[228] = "FufuLauncher.Helpers.StringFormatConverter";
		_typeNameTable[229] = "FufuLauncher.Views.SettingsPage";
		_typeNameTable[230] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.ViewModels.VirtualKeyOption>";
		_typeNameTable[231] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.ViewModels.VirtualKeyOption>";
		_typeNameTable[232] = "FufuLauncher.ViewModels.VirtualKeyOption";
		_typeNameTable[233] = "FufuLauncher.ViewModels.SettingsViewModel";
		_typeNameTable[234] = "FufuLauncher.Views.VerifyGamePage";
		_typeNameTable[235] = "FufuLauncher.Views.AchievementUpdaterWindow";
		_typeNameTable[236] = "Microsoft.UI.Xaml.Media.MicaBackdrop";
		_typeNameTable[237] = "Microsoft.UI.Composition.SystemBackdrops.MicaKind";
		_typeNameTable[238] = "FufuLauncher.Views.AchievementWindow";
		_typeNameTable[239] = "FufuLauncher.Models.AchievementViewModel";
		_typeNameTable[240] = "FufuLauncher.Views.AgreementWindow";
		_typeNameTable[241] = "FufuLauncher.Views.AnnouncementWindow";
		_typeNameTable[242] = "FufuLauncher.Views.BackgroundInitWindow";
		_typeNameTable[243] = "FufuLauncher.Views.BBSWindow";
		_typeNameTable[244] = "FufuLauncher.Views.BrowserWindow";
		_typeNameTable[245] = "FufuLauncher.Views.CalculatorWindow";
		_typeNameTable[246] = "FufuLauncher.Views.CheckinCalendarWindow";
		_typeNameTable[247] = "System.Collections.ObjectModel.ObservableCollection`1<MihoyoBBS.CalendarRewardItem>";
		_typeNameTable[248] = "System.Collections.ObjectModel.Collection`1<MihoyoBBS.CalendarRewardItem>";
		_typeNameTable[249] = "MihoyoBBS.CalendarRewardItem";
		_typeNameTable[250] = "FufuLauncher.Views.CloudCaptchaWindow";
		_typeNameTable[251] = "FufuLauncher.Views.CloudCredentialWindow";
		_typeNameTable[252] = "Microsoft.UI.Xaml.Controls.RadioButtons";
		_typeNameTable[253] = "Microsoft.UI.Xaml.Controls.SelectorBar";
		_typeNameTable[254] = "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.SelectorBarItem>";
		_typeNameTable[255] = "Microsoft.UI.Xaml.Controls.SelectorBarItem";
		_typeNameTable[256] = "Microsoft.UI.Xaml.Controls.ItemContainer";
		_typeNameTable[257] = "FufuLauncher.Views.CloudSyncWindow";
		_typeNameTable[258] = "FufuLauncher.Views.CommunityWindow";
		_typeNameTable[259] = "FufuLauncher.Views.CutscenePlayerWindow";
		_typeNameTable[260] = "Microsoft.UI.Xaml.Controls.DropDownButton";
		_typeNameTable[261] = "FufuLauncher.Views.CutsceneResourcesWindow";
		_typeNameTable[262] = "FufuLauncher.Views.CycleChallengeWindow";
		_typeNameTable[263] = "FufuLauncher.Views.DailyNoteWindow";
		_typeNameTable[264] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.MaterialGroup>";
		_typeNameTable[265] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.MaterialGroup>";
		_typeNameTable[266] = "FufuLauncher.Views.MaterialGroup";
		_typeNameTable[267] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.MaterialItem>";
		_typeNameTable[268] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.MaterialItem>";
		_typeNameTable[269] = "FufuLauncher.Views.MaterialItem";
		_typeNameTable[270] = "System.Collections.Generic.List`1<Microsoft.UI.Xaml.Media.ImageSource>";
		_typeNameTable[271] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.ActivityItem>";
		_typeNameTable[272] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.ActivityItem>";
		_typeNameTable[273] = "FufuLauncher.Views.ActivityItem";
		_typeNameTable[274] = "FufuLauncher.Views.DatabaseEditorWindow";
		_typeNameTable[275] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.SettingItem>";
		_typeNameTable[276] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.SettingItem>";
		_typeNameTable[277] = "FufuLauncher.Views.SettingItem";
		_typeNameTable[278] = "FufuLauncher.Views.DataCenterWindow";
		_typeNameTable[279] = "FufuLauncher.Views.DeviceInfoWindow";
		_typeNameTable[280] = "FufuLauncher.Views.DiagnosticsWindow";
		_typeNameTable[281] = "FufuLauncher.ViewModels.DiagnosticsViewModel";
		_typeNameTable[282] = "FufuLauncher.Views.DownloadWindow";
		_typeNameTable[283] = "FufuLauncher.Views.FeedbackWindow";
		_typeNameTable[284] = "FufuLauncher.Converters.GachaUidDisplayConverter";
		_typeNameTable[285] = "FufuLauncher.Converters.CountToColorConverter";
		_typeNameTable[286] = "FufuLauncher.Converters.TotalToPrimogemsConverter";
		_typeNameTable[287] = "FufuLauncher.Converters.PityStatusToVisibilityConverter";
		_typeNameTable[288] = "FufuLauncher.Converters.GachaTabForegroundConverter";
		_typeNameTable[289] = "FufuLauncher.Converters.GachaChartBrushConverter";
		_typeNameTable[290] = "FufuLauncher.Converters.GachaPieGeometryConverter";
		_typeNameTable[291] = "FufuLauncher.Views.GachaChartPanel";
		_typeNameTable[292] = "Microsoft.UI.Xaml.Controls.Panel";
		_typeNameTable[293] = "FufuLauncher.Views.GachaKpiPanel";
		_typeNameTable[294] = "FufuLauncher.Views.GachaAnalysisWindow";
		_typeNameTable[295] = "FufuLauncher.ViewModels.GachaAnalysisViewModel";
		_typeNameTable[296] = "FufuLauncher.Views.GameAnnouncementWindow";
		_typeNameTable[297] = "FufuLauncher.Views.GameUpdateWindow";
		_typeNameTable[298] = "FufuLauncher.Views.GenshinDataWindow";
		_typeNameTable[299] = "FufuLauncher.ViewModels.GenshinViewModel";
		_typeNameTable[300] = "FufuLauncher.Views.HighCpuUsageWarningWindow";
		_typeNameTable[301] = "FufuLauncher.Views.HoyolabCheckinWindow";
		_typeNameTable[302] = "FufuLauncher.Views.InventoryWindow";
		_typeNameTable[303] = "FufuLauncher.Views.LoginQrWindow";
		_typeNameTable[304] = "FufuLauncher.Views.McpAuditWindow";
		_typeNameTable[305] = "FufuLauncher.ViewModels.McpAuditViewModel";
		_typeNameTable[306] = "FufuLauncher.Views.McpWindow";
		_typeNameTable[307] = "FufuLauncher.ViewModels.McpSettingsViewModel";
		_typeNameTable[308] = "FufuLauncher.Views.MiyousheQrWindow";
		_typeNameTable[309] = "Microsoft.UI.Xaml.Controls.RadioButton";
		_typeNameTable[310] = "FufuLauncher.Views.MiyousheAvatar";
		_typeNameTable[311] = "FufuLauncher.Views.MiyousheWrapPanel";
		_typeNameTable[312] = "FufuLauncher.Views.MiyoushePostCounters";
		_typeNameTable[313] = "FufuLauncher.Models.Miyoushe.CommunityPost";
		_typeNameTable[314] = "FufuLauncher.Views.MiyousheIcon";
		_typeNameTable[315] = "FufuLauncher.Views.MiyousheWindow";
		_typeNameTable[316] = "FufuLauncher.Views.OfficialBackgroundWindow";
		_typeNameTable[317] = "FufuLauncher.ViewModels.OfficialBackgroundViewModel";
		_typeNameTable[318] = "FufuLauncher.Views.OverseaOAuthWindow";
		_typeNameTable[319] = "FufuLauncher.Views.PlayerInfoWindow";
		_typeNameTable[320] = "FufuLauncher.Models.RoleData";
		_typeNameTable[321] = "FufuLauncher.Views.PluginInstallWindow";
		_typeNameTable[322] = "FufuLauncher.Views.PluginMirrorDownloadWindow";
		_typeNameTable[323] = "System.Threading.Tasks.Task`1<Boolean>";
		_typeNameTable[324] = "System.Threading.Tasks.Task";
		_typeNameTable[325] = "FufuLauncher.Views.PresetManagerWindow";
		_typeNameTable[326] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.PresetWrapper>";
		_typeNameTable[327] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.PresetWrapper>";
		_typeNameTable[328] = "FufuLauncher.Views.PresetWrapper";
		_typeNameTable[329] = "FufuLauncher.Views.ScreenshotGalleryWindow";
		_typeNameTable[330] = "FufuLauncher.Views.SecurityWebWindow";
		_typeNameTable[331] = "FufuLauncher.Views.ServiceMonitorDetailWindow";
		_typeNameTable[332] = "FufuLauncher.ViewModels.ServiceMonitorDetailViewModel";
		_typeNameTable[333] = "FufuLauncher.Views.ServiceOverviewWebWindow";
		_typeNameTable[334] = "FufuLauncher.Views.ServiceStatusWindow";
		_typeNameTable[335] = "FufuLauncher.ViewModels.ServiceStatusViewModel";
		_typeNameTable[336] = "FufuLauncher.Views.SponsorWindow";
		_typeNameTable[337] = "FufuLauncher.Views.StarPromptWindow";
		_typeNameTable[338] = "FufuLauncher.Views.UpdateNotificationWindow";
		_typeNameTable[339] = "FufuLauncher.Views.VideoResourcesWindow";
		_typeNameTable[340] = "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.VideoItem>";
		_typeNameTable[341] = "System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.VideoItem>";
		_typeNameTable[342] = "FufuLauncher.Views.VideoItem";
		_typeTable = new Type[343];
		_typeTable[0] = typeof(XamlControlsResources);
		_typeTable[1] = typeof(ResourceDictionary);
		_typeTable[2] = typeof(object);
		_typeTable[3] = typeof(bool);
		_typeTable[4] = typeof(TrimmedToolTip);
		_typeTable[5] = typeof(DependencyObject);
		_typeTable[6] = typeof(NavigationViewItemHeader);
		_typeTable[7] = typeof(NavigationViewItemBase);
		_typeTable[8] = typeof(ContentControl);
		_typeTable[9] = typeof(ImageFadeInHelper);
		_typeTable[10] = typeof(DateTimeConverter);
		_typeTable[11] = typeof(BoolNegationConverter);
		_typeTable[12] = typeof(FufuLauncher.Helpers.BoolToVisibilityConverter);
		_typeTable[13] = typeof(BoolToGlyphConverter);
		_typeTable[14] = typeof(NullToVisibilityConverter);
		_typeTable[15] = typeof(IntToVisibilityConverter);
		_typeTable[16] = typeof(Loc);
		_typeTable[17] = typeof(MarkupExtension);
		_typeTable[18] = typeof(string);
		_typeTable[19] = typeof(ColorPickerButton);
		_typeTable[20] = typeof(UserControl);
		_typeTable[21] = typeof(Windows.UI.Color);
		_typeTable[22] = typeof(ValueType);
		_typeTable[23] = typeof(AcrylicBrush);
		_typeTable[24] = typeof(XamlCompositionBrushBase);
		_typeTable[25] = typeof(double);
		_typeTable[26] = typeof(double?);
		_typeTable[27] = typeof(TimeSpan);
		_typeTable[28] = typeof(EnumToIntConverter);
		_typeTable[29] = typeof(InfoBar);
		_typeTable[30] = typeof(Control);
		_typeTable[31] = typeof(InfoBarSeverity);
		_typeTable[32] = typeof(Enum);
		_typeTable[33] = typeof(ButtonBase);
		_typeTable[34] = typeof(ICommand);
		_typeTable[35] = typeof(Style);
		_typeTable[36] = typeof(DataTemplate);
		_typeTable[37] = typeof(IconSource);
		_typeTable[38] = typeof(InfoBarTemplateSettings);
		_typeTable[39] = typeof(NumberBox);
		_typeTable[40] = typeof(NumberBoxSpinButtonPlacementMode);
		_typeTable[41] = typeof(INumberFormatter2);
		_typeTable[42] = typeof(FlyoutBase);
		_typeTable[43] = typeof(SolidColorBrush);
		_typeTable[44] = typeof(TextReadingOrder);
		_typeTable[45] = typeof(NumberBoxValidationMode);
		_typeTable[46] = typeof(Expander);
		_typeTable[47] = typeof(ExpandDirection);
		_typeTable[48] = typeof(DataTemplateSelector);
		_typeTable[49] = typeof(ExpanderTemplateSettings);
		_typeTable[50] = typeof(ImageSourcePanel);
		_typeTable[51] = typeof(ImageSourceViewModel);
		_typeTable[52] = typeof(ObservableObject);
		_typeTable[53] = typeof(ServiceResponseTimeGraph);
		_typeTable[54] = typeof(ServiceUptimeGraph);
		_typeTable[55] = typeof(SpeedGraph);
		_typeTable[56] = typeof(SpeedGraphBackgroundMode);
		_typeTable[57] = typeof(int);
		_typeTable[58] = typeof(Visibility);
		_typeTable[59] = typeof(CanvasControl);
		_typeTable[60] = typeof(CanvasDevice);
		_typeTable[61] = typeof(float);
		_typeTable[62] = typeof(Windows.Foundation.Size);
		_typeTable[63] = typeof(WindowEx);
		_typeTable[64] = typeof(Window);
		_typeTable[65] = typeof(AppWindow);
		_typeTable[66] = typeof(WinUIEx.Icon);
		_typeTable[67] = typeof(WindowState);
		_typeTable[68] = typeof(AppWindowPresenter);
		_typeTable[69] = typeof(AppWindowPresenterKind);
		_typeTable[70] = typeof(WinUIEx.SystemBackdrop);
		_typeTable[71] = typeof(TaskbarIcon);
		_typeTable[72] = typeof(FrameworkElement);
		_typeTable[73] = typeof(ImageSource);
		_typeTable[74] = typeof(H.NotifyIcon.Core.TrayIcon);
		_typeTable[75] = typeof(PopupActivationMode);
		_typeTable[76] = typeof(ContextMenuMode);
		_typeTable[77] = typeof(UIElement);
		_typeTable[78] = typeof(Popup);
		_typeTable[79] = typeof(PlacementMode);
		_typeTable[80] = typeof(Thickness);
		_typeTable[81] = typeof(Guid);
		_typeTable[82] = typeof(System.Drawing.Icon);
		_typeTable[83] = typeof(MarshalByRefObject);
		_typeTable[84] = typeof(ToolTip);
		_typeTable[85] = typeof(NavigationView);
		_typeTable[86] = typeof(NavigationViewPaneDisplayMode);
		_typeTable[87] = typeof(NavigationViewBackButtonVisible);
		_typeTable[88] = typeof(IList<object>);
		_typeTable[89] = typeof(AutoSuggestBox);
		_typeTable[90] = typeof(NavigationViewDisplayMode);
		_typeTable[91] = typeof(StyleSelector);
		_typeTable[92] = typeof(NavigationViewOverflowLabelMode);
		_typeTable[93] = typeof(NavigationViewSelectionFollowsFocus);
		_typeTable[94] = typeof(NavigationViewShoulderNavigationEnabled);
		_typeTable[95] = typeof(NavigationViewTemplateSettings);
		_typeTable[96] = typeof(CornerRadius);
		_typeTable[97] = typeof(NavigationViewItem);
		_typeTable[98] = typeof(IconElement);
		_typeTable[99] = typeof(InfoBadge);
		_typeTable[100] = typeof(PersonPicture);
		_typeTable[101] = typeof(Contact);
		_typeTable[102] = typeof(PersonPictureTemplateSettings);
		_typeTable[103] = typeof(MainWindow);
		_typeTable[104] = typeof(BackgroundRenderResult);
		_typeTable[105] = typeof(IRelayCommand);
		_typeTable[106] = typeof(ItemRarityBackground);
		_typeTable[107] = typeof(Microsoft.UI.Xaml.Media.Brush);
		_typeTable[108] = typeof(GridViewHeaderItem);
		_typeTable[109] = typeof(GridViewItem);
		_typeTable[110] = typeof(InputActiveDesktopAcrylicBackdrop);
		_typeTable[111] = typeof(Microsoft.UI.Xaml.Media.SystemBackdrop);
		_typeTable[112] = typeof(TrayContextMenu);
		_typeTable[113] = typeof(Flyout);
		_typeTable[114] = typeof(CloudPasswordInput);
		_typeTable[115] = typeof(RemoteImage);
		_typeTable[116] = typeof(AvatarCard);
		_typeTable[117] = typeof(ItemsRepeater);
		_typeTable[118] = typeof(Layout);
		_typeTable[119] = typeof(ItemCollectionTransitionProvider);
		_typeTable[120] = typeof(ItemsSourceView);
		_typeTable[121] = typeof(StackLayout);
		_typeTable[122] = typeof(VirtualizingLayout);
		_typeTable[123] = typeof(Orientation);
		_typeTable[124] = typeof(IndexBasedLayoutOrientation);
		_typeTable[125] = typeof(UniformGridLayout);
		_typeTable[126] = typeof(UniformGridLayoutItemsStretch);
		_typeTable[127] = typeof(UniformGridLayoutItemsJustification);
		_typeTable[128] = typeof(SpiralAbyssPanel);
		_typeTable[129] = typeof(SpiralAbyssDisplay);
		_typeTable[130] = typeof(IReadOnlyList<SpiralAbyssKpiCard>);
		_typeTable[131] = typeof(IReadOnlyList<SpiralAbyssFloor>);
		_typeTable[132] = typeof(IReadOnlyList<SpiralAbyssRankSectionView>);
		_typeTable[133] = typeof(StygianPanel);
		_typeTable[134] = typeof(HardChallengeDisplay);
		_typeTable[135] = typeof(StygianMode);
		_typeTable[136] = typeof(TheaterPanel);
		_typeTable[137] = typeof(RoleCombatDisplay);
		_typeTable[138] = typeof(GameAnnouncementBanner);
		_typeTable[139] = typeof(GameRoleSelector);
		_typeTable[140] = typeof(GameRoleScope);
		_typeTable[141] = typeof(GenshinHDRSettingPanel);
		_typeTable[142] = typeof(WindowModeEnumToBooleanConverter);
		_typeTable[143] = typeof(LaunchConfigurationPanel);
		_typeTable[144] = typeof(LaunchConfigurationViewModel);
		_typeTable[145] = typeof(MiyousheImageConverter);
		_typeTable[146] = typeof(ProgressBar);
		_typeTable[147] = typeof(RangeBase);
		_typeTable[148] = typeof(ProgressBarTemplateSettings);
		_typeTable[149] = typeof(Thumb);
		_typeTable[150] = typeof(MiyousheShopView);
		_typeTable[151] = typeof(QuickFpsConfigurationPanel);
		_typeTable[152] = typeof(QuickFpsConfigurationViewModel);
		_typeTable[153] = typeof(ProgressRing);
		_typeTable[154] = typeof(ProgressRingTemplateSettings);
		_typeTable[155] = typeof(GachaDialog);
		_typeTable[156] = typeof(ContentDialog);
		_typeTable[157] = typeof(GachaViewModel);
		_typeTable[158] = typeof(ObservableRecipient);
		_typeTable[159] = typeof(MobileCaptchaDialog);
		_typeTable[160] = typeof(OverseaEmailVerificationDialog);
		_typeTable[161] = typeof(OverseaPasswordLoginDialog);
		_typeTable[162] = typeof(AboutPage);
		_typeTable[163] = typeof(Page);
		_typeTable[164] = typeof(NullToOpacityConverter);
		_typeTable[165] = typeof(DictionarySafeConverter);
		_typeTable[166] = typeof(EmptyCountToVisibilityConverter);
		_typeTable[167] = typeof(Button);
		_typeTable[168] = typeof(ToggleButton);
		_typeTable[169] = typeof(AccountPage);
		_typeTable[170] = typeof(AccountViewModel);
		_typeTable[171] = typeof(ControlPanelViewModel);
		_typeTable[172] = typeof(AdvancedServerSwitchPage);
		_typeTable[173] = typeof(AgreementPage);
		_typeTable[174] = typeof(AgreementViewModel);
		_typeTable[175] = typeof(WebView2);
		_typeTable[176] = typeof(CoreWebView2);
		_typeTable[177] = typeof(Uri);
		_typeTable[178] = typeof(AnnouncementPage);
		_typeTable[179] = typeof(ControlPanelPage);
		_typeTable[180] = typeof(MainViewModel);
		_typeTable[181] = typeof(ListViewItem);
		_typeTable[182] = typeof(CycleChallengePage);
		_typeTable[183] = typeof(CycleChallengeViewModel);
		_typeTable[184] = typeof(BooleanToVisibilityConverter);
		_typeTable[185] = typeof(DataCenterBrushConverter);
		_typeTable[186] = typeof(InverseBoolConverter);
		_typeTable[187] = typeof(DataPage);
		_typeTable[188] = typeof(DataViewModel);
		_typeTable[189] = typeof(EasterEggPage);
		_typeTable[190] = typeof(GameAnnouncementContentPage);
		_typeTable[191] = typeof(GameAnnouncementListPage);
		_typeTable[192] = typeof(GameAnnouncementViewModel);
		_typeTable[193] = typeof(StringToInitialConverter);
		_typeTable[194] = typeof(GameSettingsPage);
		_typeTable[195] = typeof(TreeView);
		_typeTable[196] = typeof(TreeViewSelectionMode);
		_typeTable[197] = typeof(TransitionCollection);
		_typeTable[198] = typeof(IList<TreeViewNode>);
		_typeTable[199] = typeof(TreeViewNode);
		_typeTable[200] = typeof(HelpPage);
		_typeTable[201] = typeof(HelpViewModel);
		_typeTable[202] = typeof(HiddenPage);
		_typeTable[203] = typeof(FufuLauncher.Helpers.StringToImageSourceConverter);
		_typeTable[204] = typeof(LanguageSelectionPage);
		_typeTable[205] = typeof(LanguageSelectionViewModel);
		_typeTable[206] = typeof(MainPage);
		_typeTable[207] = typeof(XamlUICommand);
		_typeTable[208] = typeof(MapPage);
		_typeTable[209] = typeof(OtherPage);
		_typeTable[210] = typeof(OtherViewModel);
		_typeTable[211] = typeof(PluginConfigTemplateSelector);
		_typeTable[212] = typeof(PluginConfigPage);
		_typeTable[213] = typeof(BoolInverter);
		_typeTable[214] = typeof(PluginPage);
		_typeTable[215] = typeof(PluginViewModel);
		_typeTable[216] = typeof(SettingTemplateSelector);
		_typeTable[217] = typeof(PluginSettingsPage);
		_typeTable[218] = typeof(PluginSettingsViewModel);
		_typeTable[219] = typeof(FufuLauncher.Converters.StringToImageSourceConverter);
		_typeTable[220] = typeof(RadioMenuFlyoutItem);
		_typeTable[221] = typeof(MenuFlyoutItem);
		_typeTable[222] = typeof(MenuFlyoutSubItem);
		_typeTable[223] = typeof(PluginStorePage);
		_typeTable[224] = typeof(PluginStoreViewModel);
		_typeTable[225] = typeof(IReadOnlyList<int>);
		_typeTable[226] = typeof(EnumToBooleanConverter);
		_typeTable[227] = typeof(LanguageEnumToBooleanConverter);
		_typeTable[228] = typeof(FufuLauncher.Helpers.StringFormatConverter);
		_typeTable[229] = typeof(SettingsPage);
		_typeTable[230] = typeof(ObservableCollection<VirtualKeyOption>);
		_typeTable[231] = typeof(Collection<VirtualKeyOption>);
		_typeTable[232] = typeof(VirtualKeyOption);
		_typeTable[233] = typeof(SettingsViewModel);
		_typeTable[234] = typeof(VerifyGamePage);
		_typeTable[235] = typeof(AchievementUpdaterWindow);
		_typeTable[236] = typeof(MicaBackdrop);
		_typeTable[237] = typeof(MicaKind);
		_typeTable[238] = typeof(AchievementWindow);
		_typeTable[239] = typeof(AchievementViewModel);
		_typeTable[240] = typeof(AgreementWindow);
		_typeTable[241] = typeof(AnnouncementWindow);
		_typeTable[242] = typeof(BackgroundInitWindow);
		_typeTable[243] = typeof(BBSWindow);
		_typeTable[244] = typeof(BrowserWindow);
		_typeTable[245] = typeof(CalculatorWindow);
		_typeTable[246] = typeof(CheckinCalendarWindow);
		_typeTable[247] = typeof(ObservableCollection<CalendarRewardItem>);
		_typeTable[248] = typeof(Collection<CalendarRewardItem>);
		_typeTable[249] = typeof(CalendarRewardItem);
		_typeTable[250] = typeof(CloudCaptchaWindow);
		_typeTable[251] = typeof(CloudCredentialWindow);
		_typeTable[252] = typeof(RadioButtons);
		_typeTable[253] = typeof(SelectorBar);
		_typeTable[254] = typeof(IList<SelectorBarItem>);
		_typeTable[255] = typeof(SelectorBarItem);
		_typeTable[256] = typeof(ItemContainer);
		_typeTable[257] = typeof(CloudSyncWindow);
		_typeTable[258] = typeof(CommunityWindow);
		_typeTable[259] = typeof(CutscenePlayerWindow);
		_typeTable[260] = typeof(DropDownButton);
		_typeTable[261] = typeof(CutsceneResourcesWindow);
		_typeTable[262] = typeof(CycleChallengeWindow);
		_typeTable[263] = typeof(DailyNoteWindow);
		_typeTable[264] = typeof(ObservableCollection<MaterialGroup>);
		_typeTable[265] = typeof(Collection<MaterialGroup>);
		_typeTable[266] = typeof(MaterialGroup);
		_typeTable[267] = typeof(ObservableCollection<MaterialItem>);
		_typeTable[268] = typeof(Collection<MaterialItem>);
		_typeTable[269] = typeof(MaterialItem);
		_typeTable[270] = typeof(List<ImageSource>);
		_typeTable[271] = typeof(ObservableCollection<ActivityItem>);
		_typeTable[272] = typeof(Collection<ActivityItem>);
		_typeTable[273] = typeof(ActivityItem);
		_typeTable[274] = typeof(DatabaseEditorWindow);
		_typeTable[275] = typeof(ObservableCollection<SettingItem>);
		_typeTable[276] = typeof(Collection<SettingItem>);
		_typeTable[277] = typeof(SettingItem);
		_typeTable[278] = typeof(DataCenterWindow);
		_typeTable[279] = typeof(DeviceInfoWindow);
		_typeTable[280] = typeof(DiagnosticsWindow);
		_typeTable[281] = typeof(DiagnosticsViewModel);
		_typeTable[282] = typeof(DownloadWindow);
		_typeTable[283] = typeof(FeedbackWindow);
		_typeTable[284] = typeof(GachaUidDisplayConverter);
		_typeTable[285] = typeof(CountToColorConverter);
		_typeTable[286] = typeof(TotalToPrimogemsConverter);
		_typeTable[287] = typeof(PityStatusToVisibilityConverter);
		_typeTable[288] = typeof(GachaTabForegroundConverter);
		_typeTable[289] = typeof(GachaChartBrushConverter);
		_typeTable[290] = typeof(GachaPieGeometryConverter);
		_typeTable[291] = typeof(GachaChartPanel);
		_typeTable[292] = typeof(Panel);
		_typeTable[293] = typeof(GachaKpiPanel);
		_typeTable[294] = typeof(GachaAnalysisWindow);
		_typeTable[295] = typeof(GachaAnalysisViewModel);
		_typeTable[296] = typeof(GameAnnouncementWindow);
		_typeTable[297] = typeof(GameUpdateWindow);
		_typeTable[298] = typeof(GenshinDataWindow);
		_typeTable[299] = typeof(GenshinViewModel);
		_typeTable[300] = typeof(HighCpuUsageWarningWindow);
		_typeTable[301] = typeof(HoyolabCheckinWindow);
		_typeTable[302] = typeof(InventoryWindow);
		_typeTable[303] = typeof(LoginQrWindow);
		_typeTable[304] = typeof(McpAuditWindow);
		_typeTable[305] = typeof(McpAuditViewModel);
		_typeTable[306] = typeof(McpWindow);
		_typeTable[307] = typeof(McpSettingsViewModel);
		_typeTable[308] = typeof(MiyousheQrWindow);
		_typeTable[309] = typeof(RadioButton);
		_typeTable[310] = typeof(MiyousheAvatar);
		_typeTable[311] = typeof(MiyousheWrapPanel);
		_typeTable[312] = typeof(MiyoushePostCounters);
		_typeTable[313] = typeof(CommunityPost);
		_typeTable[314] = typeof(MiyousheIcon);
		_typeTable[315] = typeof(MiyousheWindow);
		_typeTable[316] = typeof(OfficialBackgroundWindow);
		_typeTable[317] = typeof(OfficialBackgroundViewModel);
		_typeTable[318] = typeof(OverseaOAuthWindow);
		_typeTable[319] = typeof(PlayerInfoWindow);
		_typeTable[320] = typeof(RoleData);
		_typeTable[321] = typeof(PluginInstallWindow);
		_typeTable[322] = typeof(PluginMirrorDownloadWindow);
		_typeTable[323] = typeof(Task<bool>);
		_typeTable[324] = typeof(Task);
		_typeTable[325] = typeof(PresetManagerWindow);
		_typeTable[326] = typeof(ObservableCollection<PresetWrapper>);
		_typeTable[327] = typeof(Collection<PresetWrapper>);
		_typeTable[328] = typeof(PresetWrapper);
		_typeTable[329] = typeof(ScreenshotGalleryWindow);
		_typeTable[330] = typeof(SecurityWebWindow);
		_typeTable[331] = typeof(ServiceMonitorDetailWindow);
		_typeTable[332] = typeof(ServiceMonitorDetailViewModel);
		_typeTable[333] = typeof(ServiceOverviewWebWindow);
		_typeTable[334] = typeof(ServiceStatusWindow);
		_typeTable[335] = typeof(ServiceStatusViewModel);
		_typeTable[336] = typeof(SponsorWindow);
		_typeTable[337] = typeof(StarPromptWindow);
		_typeTable[338] = typeof(UpdateNotificationWindow);
		_typeTable[339] = typeof(VideoResourcesWindow);
		_typeTable[340] = typeof(ObservableCollection<VideoItem>);
		_typeTable[341] = typeof(Collection<VideoItem>);
		_typeTable[342] = typeof(VideoItem);
	}

	private int LookupTypeIndexByName(string typeName)
	{
		if (_typeNameTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeNameTable.Length; i++)
		{
			if (string.CompareOrdinal(_typeNameTable[i], typeName) == 0)
			{
				return i;
			}
		}
		return -1;
	}

	private int LookupTypeIndexByType(Type type)
	{
		if (_typeTable == null)
		{
			InitTypeTables();
		}
		for (int i = 0; i < _typeTable.Length; i++)
		{
			if (type == _typeTable[i])
			{
				return i;
			}
		}
		return -1;
	}

	private object Activate_0_XamlControlsResources()
	{
		return new XamlControlsResources();
	}

	private object Activate_6_NavigationViewItemHeader()
	{
		return new NavigationViewItemHeader();
	}

	private object Activate_10_DateTimeConverter()
	{
		return new DateTimeConverter();
	}

	private object Activate_11_BoolNegationConverter()
	{
		return new BoolNegationConverter();
	}

	private object Activate_12_BoolToVisibilityConverter()
	{
		return new FufuLauncher.Helpers.BoolToVisibilityConverter();
	}

	private object Activate_13_BoolToGlyphConverter()
	{
		return new BoolToGlyphConverter();
	}

	private object Activate_14_NullToVisibilityConverter()
	{
		return new NullToVisibilityConverter();
	}

	private object Activate_15_IntToVisibilityConverter()
	{
		return new IntToVisibilityConverter();
	}

	private object Activate_16_Loc()
	{
		return new Loc();
	}

	private object Activate_19_ColorPickerButton()
	{
		return new ColorPickerButton();
	}

	private object Activate_23_AcrylicBrush()
	{
		return new AcrylicBrush();
	}

	private object Activate_28_EnumToIntConverter()
	{
		return new EnumToIntConverter();
	}

	private object Activate_29_InfoBar()
	{
		return new InfoBar();
	}

	private object Activate_38_InfoBarTemplateSettings()
	{
		return new InfoBarTemplateSettings();
	}

	private object Activate_39_NumberBox()
	{
		return new NumberBox();
	}

	private object Activate_46_Expander()
	{
		return new Expander();
	}

	private object Activate_50_ImageSourcePanel()
	{
		return new ImageSourcePanel();
	}

	private object Activate_53_ServiceResponseTimeGraph()
	{
		return new ServiceResponseTimeGraph();
	}

	private object Activate_54_ServiceUptimeGraph()
	{
		return new ServiceUptimeGraph();
	}

	private object Activate_55_SpeedGraph()
	{
		return new SpeedGraph();
	}

	private object Activate_59_CanvasControl()
	{
		return new CanvasControl();
	}

	private object Activate_60_CanvasDevice()
	{
		return new CanvasDevice();
	}

	private object Activate_63_WindowEx()
	{
		return new WindowEx();
	}

	private object Activate_71_TaskbarIcon()
	{
		return new TaskbarIcon();
	}

	private object Activate_74_TrayIcon()
	{
		return new H.NotifyIcon.Core.TrayIcon();
	}

	private object Activate_85_NavigationView()
	{
		return new NavigationView();
	}

	private object Activate_95_NavigationViewTemplateSettings()
	{
		return new NavigationViewTemplateSettings();
	}

	private object Activate_97_NavigationViewItem()
	{
		return new NavigationViewItem();
	}

	private object Activate_99_InfoBadge()
	{
		return new InfoBadge();
	}

	private object Activate_100_PersonPicture()
	{
		return new PersonPicture();
	}

	private object Activate_101_Contact()
	{
		return new Contact();
	}

	private object Activate_103_MainWindow()
	{
		return new MainWindow();
	}

	private object Activate_104_BackgroundRenderResult()
	{
		return new BackgroundRenderResult();
	}

	private object Activate_106_ItemRarityBackground()
	{
		return new ItemRarityBackground();
	}

	private object Activate_110_InputActiveDesktopAcrylicBackdrop()
	{
		return new InputActiveDesktopAcrylicBackdrop();
	}

	private object Activate_114_CloudPasswordInput()
	{
		return new CloudPasswordInput();
	}

	private object Activate_115_RemoteImage()
	{
		return new RemoteImage();
	}

	private object Activate_116_AvatarCard()
	{
		return new AvatarCard();
	}

	private object Activate_117_ItemsRepeater()
	{
		return new ItemsRepeater();
	}

	private object Activate_119_ItemCollectionTransitionProvider()
	{
		return new ItemCollectionTransitionProvider();
	}

	private object Activate_121_StackLayout()
	{
		return new StackLayout();
	}

	private object Activate_122_VirtualizingLayout()
	{
		return new VirtualizingLayout();
	}

	private object Activate_125_UniformGridLayout()
	{
		return new UniformGridLayout();
	}

	private object Activate_128_SpiralAbyssPanel()
	{
		return new SpiralAbyssPanel();
	}

	private object Activate_133_StygianPanel()
	{
		return new StygianPanel();
	}

	private object Activate_134_HardChallengeDisplay()
	{
		return new HardChallengeDisplay();
	}

	private object Activate_136_TheaterPanel()
	{
		return new TheaterPanel();
	}

	private object Activate_137_RoleCombatDisplay()
	{
		return new RoleCombatDisplay();
	}

	private object Activate_138_GameAnnouncementBanner()
	{
		return new GameAnnouncementBanner();
	}

	private object Activate_139_GameRoleSelector()
	{
		return new GameRoleSelector();
	}

	private object Activate_140_GameRoleScope()
	{
		return new GameRoleScope();
	}

	private object Activate_141_GenshinHDRSettingPanel()
	{
		return new GenshinHDRSettingPanel();
	}

	private object Activate_142_WindowModeEnumToBooleanConverter()
	{
		return new WindowModeEnumToBooleanConverter();
	}

	private object Activate_143_LaunchConfigurationPanel()
	{
		return new LaunchConfigurationPanel();
	}

	private object Activate_145_MiyousheImageConverter()
	{
		return new MiyousheImageConverter();
	}

	private object Activate_146_ProgressBar()
	{
		return new ProgressBar();
	}

	private object Activate_150_MiyousheShopView()
	{
		return new MiyousheShopView();
	}

	private object Activate_151_QuickFpsConfigurationPanel()
	{
		return new QuickFpsConfigurationPanel();
	}

	private object Activate_153_ProgressRing()
	{
		return new ProgressRing();
	}

	private object Activate_155_GachaDialog()
	{
		return new GachaDialog();
	}

	private object Activate_159_MobileCaptchaDialog()
	{
		return new MobileCaptchaDialog();
	}

	private object Activate_160_OverseaEmailVerificationDialog()
	{
		return new OverseaEmailVerificationDialog();
	}

	private object Activate_161_OverseaPasswordLoginDialog()
	{
		return new OverseaPasswordLoginDialog();
	}

	private object Activate_162_AboutPage()
	{
		return new AboutPage();
	}

	private object Activate_164_NullToOpacityConverter()
	{
		return new NullToOpacityConverter();
	}

	private object Activate_165_DictionarySafeConverter()
	{
		return new DictionarySafeConverter();
	}

	private object Activate_166_EmptyCountToVisibilityConverter()
	{
		return new EmptyCountToVisibilityConverter();
	}

	private object Activate_169_AccountPage()
	{
		return new AccountPage();
	}

	private object Activate_172_AdvancedServerSwitchPage()
	{
		return new AdvancedServerSwitchPage();
	}

	private object Activate_173_AgreementPage()
	{
		return new AgreementPage();
	}

	private object Activate_175_WebView2()
	{
		return new WebView2();
	}

	private object Activate_178_AnnouncementPage()
	{
		return new AnnouncementPage();
	}

	private object Activate_179_ControlPanelPage()
	{
		return new ControlPanelPage();
	}

	private object Activate_182_CycleChallengePage()
	{
		return new CycleChallengePage();
	}

	private object Activate_184_BooleanToVisibilityConverter()
	{
		return new BooleanToVisibilityConverter();
	}

	private object Activate_185_DataCenterBrushConverter()
	{
		return new DataCenterBrushConverter();
	}

	private object Activate_186_InverseBoolConverter()
	{
		return new InverseBoolConverter();
	}

	private object Activate_187_DataPage()
	{
		return new DataPage();
	}

	private object Activate_189_EasterEggPage()
	{
		return new EasterEggPage();
	}

	private object Activate_190_GameAnnouncementContentPage()
	{
		return new GameAnnouncementContentPage();
	}

	private object Activate_191_GameAnnouncementListPage()
	{
		return new GameAnnouncementListPage();
	}

	private object Activate_193_StringToInitialConverter()
	{
		return new StringToInitialConverter();
	}

	private object Activate_194_GameSettingsPage()
	{
		return new GameSettingsPage();
	}

	private object Activate_195_TreeView()
	{
		return new TreeView();
	}

	private object Activate_199_TreeViewNode()
	{
		return new TreeViewNode();
	}

	private object Activate_200_HelpPage()
	{
		return new HelpPage();
	}

	private object Activate_201_HelpViewModel()
	{
		return new HelpViewModel();
	}

	private object Activate_202_HiddenPage()
	{
		return new HiddenPage();
	}

	private object Activate_203_StringToImageSourceConverter()
	{
		return new FufuLauncher.Helpers.StringToImageSourceConverter();
	}

	private object Activate_204_LanguageSelectionPage()
	{
		return new LanguageSelectionPage();
	}

	private object Activate_206_MainPage()
	{
		return new MainPage();
	}

	private object Activate_208_MapPage()
	{
		return new MapPage();
	}

	private object Activate_209_OtherPage()
	{
		return new OtherPage();
	}

	private object Activate_211_PluginConfigTemplateSelector()
	{
		return new PluginConfigTemplateSelector();
	}

	private object Activate_212_PluginConfigPage()
	{
		return new PluginConfigPage();
	}

	private object Activate_213_BoolInverter()
	{
		return new BoolInverter();
	}

	private object Activate_214_PluginPage()
	{
		return new PluginPage();
	}

	private object Activate_215_PluginViewModel()
	{
		return new PluginViewModel();
	}

	private object Activate_216_SettingTemplateSelector()
	{
		return new SettingTemplateSelector();
	}

	private object Activate_217_PluginSettingsPage()
	{
		return new PluginSettingsPage();
	}

	private object Activate_219_StringToImageSourceConverter()
	{
		return new FufuLauncher.Converters.StringToImageSourceConverter();
	}

	private object Activate_220_RadioMenuFlyoutItem()
	{
		return new RadioMenuFlyoutItem();
	}

	private object Activate_223_PluginStorePage()
	{
		return new PluginStorePage();
	}

	private object Activate_226_EnumToBooleanConverter()
	{
		return new EnumToBooleanConverter();
	}

	private object Activate_227_LanguageEnumToBooleanConverter()
	{
		return new LanguageEnumToBooleanConverter();
	}

	private object Activate_228_StringFormatConverter()
	{
		return new FufuLauncher.Helpers.StringFormatConverter();
	}

	private object Activate_229_SettingsPage()
	{
		return new SettingsPage();
	}

	private object Activate_230_ObservableCollection()
	{
		return new ObservableCollection<VirtualKeyOption>();
	}

	private object Activate_231_Collection()
	{
		return new Collection<VirtualKeyOption>();
	}

	private object Activate_232_VirtualKeyOption()
	{
		return new VirtualKeyOption();
	}

	private object Activate_234_VerifyGamePage()
	{
		return new VerifyGamePage();
	}

	private object Activate_235_AchievementUpdaterWindow()
	{
		return new AchievementUpdaterWindow();
	}

	private object Activate_236_MicaBackdrop()
	{
		return new MicaBackdrop();
	}

	private object Activate_238_AchievementWindow()
	{
		return new AchievementWindow();
	}

	private object Activate_239_AchievementViewModel()
	{
		return new AchievementViewModel();
	}

	private object Activate_240_AgreementWindow()
	{
		return new AgreementWindow();
	}

	private object Activate_241_AnnouncementWindow()
	{
		return new AnnouncementWindow();
	}

	private object Activate_242_BackgroundInitWindow()
	{
		return new BackgroundInitWindow();
	}

	private object Activate_243_BBSWindow()
	{
		return new BBSWindow();
	}

	private object Activate_244_BrowserWindow()
	{
		return new BrowserWindow();
	}

	private object Activate_245_CalculatorWindow()
	{
		return new CalculatorWindow();
	}

	private object Activate_247_ObservableCollection()
	{
		return new ObservableCollection<CalendarRewardItem>();
	}

	private object Activate_248_Collection()
	{
		return new Collection<CalendarRewardItem>();
	}

	private object Activate_249_CalendarRewardItem()
	{
		return new CalendarRewardItem();
	}

	private object Activate_252_RadioButtons()
	{
		return new RadioButtons();
	}

	private object Activate_253_SelectorBar()
	{
		return new SelectorBar();
	}

	private object Activate_255_SelectorBarItem()
	{
		return new SelectorBarItem();
	}

	private object Activate_256_ItemContainer()
	{
		return new ItemContainer();
	}

	private object Activate_257_CloudSyncWindow()
	{
		return new CloudSyncWindow();
	}

	private object Activate_258_CommunityWindow()
	{
		return new CommunityWindow();
	}

	private object Activate_260_DropDownButton()
	{
		return new DropDownButton();
	}

	private object Activate_262_CycleChallengeWindow()
	{
		return new CycleChallengeWindow();
	}

	private object Activate_263_DailyNoteWindow()
	{
		return new DailyNoteWindow();
	}

	private object Activate_264_ObservableCollection()
	{
		return new ObservableCollection<MaterialGroup>();
	}

	private object Activate_265_Collection()
	{
		return new Collection<MaterialGroup>();
	}

	private object Activate_266_MaterialGroup()
	{
		return new MaterialGroup();
	}

	private object Activate_267_ObservableCollection()
	{
		return new ObservableCollection<MaterialItem>();
	}

	private object Activate_268_Collection()
	{
		return new Collection<MaterialItem>();
	}

	private object Activate_269_MaterialItem()
	{
		return new MaterialItem();
	}

	private object Activate_270_List()
	{
		return new List<ImageSource>();
	}

	private object Activate_271_ObservableCollection()
	{
		return new ObservableCollection<ActivityItem>();
	}

	private object Activate_272_Collection()
	{
		return new Collection<ActivityItem>();
	}

	private object Activate_273_ActivityItem()
	{
		return new ActivityItem();
	}

	private object Activate_274_DatabaseEditorWindow()
	{
		return new DatabaseEditorWindow();
	}

	private object Activate_275_ObservableCollection()
	{
		return new ObservableCollection<SettingItem>();
	}

	private object Activate_276_Collection()
	{
		return new Collection<SettingItem>();
	}

	private object Activate_277_SettingItem()
	{
		return new SettingItem();
	}

	private object Activate_278_DataCenterWindow()
	{
		return new DataCenterWindow();
	}

	private object Activate_279_DeviceInfoWindow()
	{
		return new DeviceInfoWindow();
	}

	private object Activate_280_DiagnosticsWindow()
	{
		return new DiagnosticsWindow();
	}

	private object Activate_281_DiagnosticsViewModel()
	{
		return new DiagnosticsViewModel();
	}

	private object Activate_283_FeedbackWindow()
	{
		return new FeedbackWindow();
	}

	private object Activate_284_GachaUidDisplayConverter()
	{
		return new GachaUidDisplayConverter();
	}

	private object Activate_285_CountToColorConverter()
	{
		return new CountToColorConverter();
	}

	private object Activate_286_TotalToPrimogemsConverter()
	{
		return new TotalToPrimogemsConverter();
	}

	private object Activate_287_PityStatusToVisibilityConverter()
	{
		return new PityStatusToVisibilityConverter();
	}

	private object Activate_288_GachaTabForegroundConverter()
	{
		return new GachaTabForegroundConverter();
	}

	private object Activate_289_GachaChartBrushConverter()
	{
		return new GachaChartBrushConverter();
	}

	private object Activate_290_GachaPieGeometryConverter()
	{
		return new GachaPieGeometryConverter();
	}

	private object Activate_291_GachaChartPanel()
	{
		return new GachaChartPanel();
	}

	private object Activate_293_GachaKpiPanel()
	{
		return new GachaKpiPanel();
	}

	private object Activate_294_GachaAnalysisWindow()
	{
		return new GachaAnalysisWindow();
	}

	private object Activate_296_GameAnnouncementWindow()
	{
		return new GameAnnouncementWindow();
	}

	private object Activate_298_GenshinDataWindow()
	{
		return new GenshinDataWindow();
	}

	private object Activate_302_InventoryWindow()
	{
		return new InventoryWindow();
	}

	private object Activate_303_LoginQrWindow()
	{
		return new LoginQrWindow();
	}

	private object Activate_304_McpAuditWindow()
	{
		return new McpAuditWindow();
	}

	private object Activate_306_McpWindow()
	{
		return new McpWindow();
	}

	private object Activate_308_MiyousheQrWindow()
	{
		return new MiyousheQrWindow();
	}

	private object Activate_310_MiyousheAvatar()
	{
		return new MiyousheAvatar();
	}

	private object Activate_311_MiyousheWrapPanel()
	{
		return new MiyousheWrapPanel();
	}

	private object Activate_312_MiyoushePostCounters()
	{
		return new MiyoushePostCounters();
	}

	private object Activate_313_CommunityPost()
	{
		return new CommunityPost();
	}

	private object Activate_314_MiyousheIcon()
	{
		return new MiyousheIcon();
	}

	private object Activate_315_MiyousheWindow()
	{
		return new MiyousheWindow();
	}

	private object Activate_316_OfficialBackgroundWindow()
	{
		return new OfficialBackgroundWindow();
	}

	private object Activate_319_PlayerInfoWindow()
	{
		return new PlayerInfoWindow();
	}

	private object Activate_320_RoleData()
	{
		return new RoleData();
	}

	private object Activate_325_PresetManagerWindow()
	{
		return new PresetManagerWindow();
	}

	private object Activate_326_ObservableCollection()
	{
		return new ObservableCollection<PresetWrapper>();
	}

	private object Activate_327_Collection()
	{
		return new Collection<PresetWrapper>();
	}

	private object Activate_328_PresetWrapper()
	{
		return new PresetWrapper();
	}

	private object Activate_333_ServiceOverviewWebWindow()
	{
		return new ServiceOverviewWebWindow();
	}

	private object Activate_334_ServiceStatusWindow()
	{
		return new ServiceStatusWindow();
	}

	private object Activate_335_ServiceStatusViewModel()
	{
		return new ServiceStatusViewModel();
	}

	private object Activate_336_SponsorWindow()
	{
		return new SponsorWindow();
	}

	private object Activate_339_VideoResourcesWindow()
	{
		return new VideoResourcesWindow();
	}

	private object Activate_340_ObservableCollection()
	{
		return new ObservableCollection<VideoItem>();
	}

	private object Activate_341_Collection()
	{
		return new Collection<VideoItem>();
	}

	private object Activate_342_VideoItem()
	{
		return new VideoItem();
	}

	private void StaticInitializer_0_XamlControlsResources()
	{
		RuntimeHelpers.RunClassConstructor(typeof(XamlControlsResources).TypeHandle);
	}

	private void StaticInitializer_4_TrimmedToolTip()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TrimmedToolTip).TypeHandle);
	}

	private void StaticInitializer_6_NavigationViewItemHeader()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewItemHeader).TypeHandle);
	}

	private void StaticInitializer_7_NavigationViewItemBase()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewItemBase).TypeHandle);
	}

	private void StaticInitializer_9_ImageFadeInHelper()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ImageFadeInHelper).TypeHandle);
	}

	private void StaticInitializer_10_DateTimeConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DateTimeConverter).TypeHandle);
	}

	private void StaticInitializer_11_BoolNegationConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BoolNegationConverter).TypeHandle);
	}

	private void StaticInitializer_12_BoolToVisibilityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(FufuLauncher.Helpers.BoolToVisibilityConverter).TypeHandle);
	}

	private void StaticInitializer_13_BoolToGlyphConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BoolToGlyphConverter).TypeHandle);
	}

	private void StaticInitializer_14_NullToVisibilityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NullToVisibilityConverter).TypeHandle);
	}

	private void StaticInitializer_15_IntToVisibilityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IntToVisibilityConverter).TypeHandle);
	}

	private void StaticInitializer_16_Loc()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Loc).TypeHandle);
	}

	private void StaticInitializer_19_ColorPickerButton()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ColorPickerButton).TypeHandle);
	}

	private void StaticInitializer_21_Color()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Windows.UI.Color).TypeHandle);
	}

	private void StaticInitializer_22_ValueType()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ValueType).TypeHandle);
	}

	private void StaticInitializer_23_AcrylicBrush()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AcrylicBrush).TypeHandle);
	}

	private void StaticInitializer_26_Nullable()
	{
		RuntimeHelpers.RunClassConstructor(typeof(double?).TypeHandle);
	}

	private void StaticInitializer_27_TimeSpan()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TimeSpan).TypeHandle);
	}

	private void StaticInitializer_28_EnumToIntConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(EnumToIntConverter).TypeHandle);
	}

	private void StaticInitializer_29_InfoBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBar).TypeHandle);
	}

	private void StaticInitializer_31_InfoBarSeverity()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBarSeverity).TypeHandle);
	}

	private void StaticInitializer_32_Enum()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Enum).TypeHandle);
	}

	private void StaticInitializer_34_ICommand()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ICommand).TypeHandle);
	}

	private void StaticInitializer_38_InfoBarTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBarTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_39_NumberBox()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBox).TypeHandle);
	}

	private void StaticInitializer_40_NumberBoxSpinButtonPlacementMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBoxSpinButtonPlacementMode).TypeHandle);
	}

	private void StaticInitializer_41_INumberFormatter2()
	{
		RuntimeHelpers.RunClassConstructor(typeof(INumberFormatter2).TypeHandle);
	}

	private void StaticInitializer_45_NumberBoxValidationMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NumberBoxValidationMode).TypeHandle);
	}

	private void StaticInitializer_46_Expander()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Expander).TypeHandle);
	}

	private void StaticInitializer_47_ExpandDirection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ExpandDirection).TypeHandle);
	}

	private void StaticInitializer_49_ExpanderTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ExpanderTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_50_ImageSourcePanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ImageSourcePanel).TypeHandle);
	}

	private void StaticInitializer_51_ImageSourceViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ImageSourceViewModel).TypeHandle);
	}

	private void StaticInitializer_52_ObservableObject()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableObject).TypeHandle);
	}

	private void StaticInitializer_53_ServiceResponseTimeGraph()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceResponseTimeGraph).TypeHandle);
	}

	private void StaticInitializer_54_ServiceUptimeGraph()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceUptimeGraph).TypeHandle);
	}

	private void StaticInitializer_55_SpeedGraph()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SpeedGraph).TypeHandle);
	}

	private void StaticInitializer_56_SpeedGraphBackgroundMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SpeedGraphBackgroundMode).TypeHandle);
	}

	private void StaticInitializer_59_CanvasControl()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CanvasControl).TypeHandle);
	}

	private void StaticInitializer_60_CanvasDevice()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CanvasDevice).TypeHandle);
	}

	private void StaticInitializer_63_WindowEx()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WindowEx).TypeHandle);
	}

	private void StaticInitializer_65_AppWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AppWindow).TypeHandle);
	}

	private void StaticInitializer_66_Icon()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WinUIEx.Icon).TypeHandle);
	}

	private void StaticInitializer_67_WindowState()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WindowState).TypeHandle);
	}

	private void StaticInitializer_68_AppWindowPresenter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AppWindowPresenter).TypeHandle);
	}

	private void StaticInitializer_69_AppWindowPresenterKind()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AppWindowPresenterKind).TypeHandle);
	}

	private void StaticInitializer_70_SystemBackdrop()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WinUIEx.SystemBackdrop).TypeHandle);
	}

	private void StaticInitializer_71_TaskbarIcon()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TaskbarIcon).TypeHandle);
	}

	private void StaticInitializer_74_TrayIcon()
	{
		RuntimeHelpers.RunClassConstructor(typeof(H.NotifyIcon.Core.TrayIcon).TypeHandle);
	}

	private void StaticInitializer_75_PopupActivationMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PopupActivationMode).TypeHandle);
	}

	private void StaticInitializer_76_ContextMenuMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ContextMenuMode).TypeHandle);
	}

	private void StaticInitializer_80_Thickness()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Thickness).TypeHandle);
	}

	private void StaticInitializer_81_Guid()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Guid).TypeHandle);
	}

	private void StaticInitializer_82_Icon()
	{
		RuntimeHelpers.RunClassConstructor(typeof(System.Drawing.Icon).TypeHandle);
	}

	private void StaticInitializer_83_MarshalByRefObject()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MarshalByRefObject).TypeHandle);
	}

	private void StaticInitializer_85_NavigationView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationView).TypeHandle);
	}

	private void StaticInitializer_86_NavigationViewPaneDisplayMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewPaneDisplayMode).TypeHandle);
	}

	private void StaticInitializer_87_NavigationViewBackButtonVisible()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewBackButtonVisible).TypeHandle);
	}

	private void StaticInitializer_88_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<object>).TypeHandle);
	}

	private void StaticInitializer_90_NavigationViewDisplayMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewDisplayMode).TypeHandle);
	}

	private void StaticInitializer_92_NavigationViewOverflowLabelMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewOverflowLabelMode).TypeHandle);
	}

	private void StaticInitializer_93_NavigationViewSelectionFollowsFocus()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewSelectionFollowsFocus).TypeHandle);
	}

	private void StaticInitializer_94_NavigationViewShoulderNavigationEnabled()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewShoulderNavigationEnabled).TypeHandle);
	}

	private void StaticInitializer_95_NavigationViewTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_96_CornerRadius()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CornerRadius).TypeHandle);
	}

	private void StaticInitializer_97_NavigationViewItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NavigationViewItem).TypeHandle);
	}

	private void StaticInitializer_99_InfoBadge()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InfoBadge).TypeHandle);
	}

	private void StaticInitializer_100_PersonPicture()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PersonPicture).TypeHandle);
	}

	private void StaticInitializer_101_Contact()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Contact).TypeHandle);
	}

	private void StaticInitializer_102_PersonPictureTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PersonPictureTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_103_MainWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MainWindow).TypeHandle);
	}

	private void StaticInitializer_104_BackgroundRenderResult()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BackgroundRenderResult).TypeHandle);
	}

	private void StaticInitializer_105_IRelayCommand()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IRelayCommand).TypeHandle);
	}

	private void StaticInitializer_106_ItemRarityBackground()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemRarityBackground).TypeHandle);
	}

	private void StaticInitializer_110_InputActiveDesktopAcrylicBackdrop()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InputActiveDesktopAcrylicBackdrop).TypeHandle);
	}

	private void StaticInitializer_112_TrayContextMenu()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TrayContextMenu).TypeHandle);
	}

	private void StaticInitializer_114_CloudPasswordInput()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CloudPasswordInput).TypeHandle);
	}

	private void StaticInitializer_115_RemoteImage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(RemoteImage).TypeHandle);
	}

	private void StaticInitializer_116_AvatarCard()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AvatarCard).TypeHandle);
	}

	private void StaticInitializer_117_ItemsRepeater()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemsRepeater).TypeHandle);
	}

	private void StaticInitializer_118_Layout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Layout).TypeHandle);
	}

	private void StaticInitializer_119_ItemCollectionTransitionProvider()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemCollectionTransitionProvider).TypeHandle);
	}

	private void StaticInitializer_120_ItemsSourceView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemsSourceView).TypeHandle);
	}

	private void StaticInitializer_121_StackLayout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StackLayout).TypeHandle);
	}

	private void StaticInitializer_122_VirtualizingLayout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(VirtualizingLayout).TypeHandle);
	}

	private void StaticInitializer_124_IndexBasedLayoutOrientation()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IndexBasedLayoutOrientation).TypeHandle);
	}

	private void StaticInitializer_125_UniformGridLayout()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UniformGridLayout).TypeHandle);
	}

	private void StaticInitializer_126_UniformGridLayoutItemsStretch()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UniformGridLayoutItemsStretch).TypeHandle);
	}

	private void StaticInitializer_127_UniformGridLayoutItemsJustification()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UniformGridLayoutItemsJustification).TypeHandle);
	}

	private void StaticInitializer_128_SpiralAbyssPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SpiralAbyssPanel).TypeHandle);
	}

	private void StaticInitializer_129_SpiralAbyssDisplay()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SpiralAbyssDisplay).TypeHandle);
	}

	private void StaticInitializer_130_IReadOnlyList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IReadOnlyList<SpiralAbyssKpiCard>).TypeHandle);
	}

	private void StaticInitializer_131_IReadOnlyList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IReadOnlyList<SpiralAbyssFloor>).TypeHandle);
	}

	private void StaticInitializer_132_IReadOnlyList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IReadOnlyList<SpiralAbyssRankSectionView>).TypeHandle);
	}

	private void StaticInitializer_133_StygianPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StygianPanel).TypeHandle);
	}

	private void StaticInitializer_134_HardChallengeDisplay()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HardChallengeDisplay).TypeHandle);
	}

	private void StaticInitializer_135_StygianMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StygianMode).TypeHandle);
	}

	private void StaticInitializer_136_TheaterPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TheaterPanel).TypeHandle);
	}

	private void StaticInitializer_137_RoleCombatDisplay()
	{
		RuntimeHelpers.RunClassConstructor(typeof(RoleCombatDisplay).TypeHandle);
	}

	private void StaticInitializer_138_GameAnnouncementBanner()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameAnnouncementBanner).TypeHandle);
	}

	private void StaticInitializer_139_GameRoleSelector()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameRoleSelector).TypeHandle);
	}

	private void StaticInitializer_140_GameRoleScope()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameRoleScope).TypeHandle);
	}

	private void StaticInitializer_141_GenshinHDRSettingPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GenshinHDRSettingPanel).TypeHandle);
	}

	private void StaticInitializer_142_WindowModeEnumToBooleanConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WindowModeEnumToBooleanConverter).TypeHandle);
	}

	private void StaticInitializer_143_LaunchConfigurationPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LaunchConfigurationPanel).TypeHandle);
	}

	private void StaticInitializer_144_LaunchConfigurationViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LaunchConfigurationViewModel).TypeHandle);
	}

	private void StaticInitializer_145_MiyousheImageConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheImageConverter).TypeHandle);
	}

	private void StaticInitializer_146_ProgressBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressBar).TypeHandle);
	}

	private void StaticInitializer_148_ProgressBarTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressBarTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_150_MiyousheShopView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheShopView).TypeHandle);
	}

	private void StaticInitializer_151_QuickFpsConfigurationPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(QuickFpsConfigurationPanel).TypeHandle);
	}

	private void StaticInitializer_152_QuickFpsConfigurationViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(QuickFpsConfigurationViewModel).TypeHandle);
	}

	private void StaticInitializer_153_ProgressRing()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressRing).TypeHandle);
	}

	private void StaticInitializer_154_ProgressRingTemplateSettings()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ProgressRingTemplateSettings).TypeHandle);
	}

	private void StaticInitializer_155_GachaDialog()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaDialog).TypeHandle);
	}

	private void StaticInitializer_157_GachaViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaViewModel).TypeHandle);
	}

	private void StaticInitializer_158_ObservableRecipient()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableRecipient).TypeHandle);
	}

	private void StaticInitializer_159_MobileCaptchaDialog()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MobileCaptchaDialog).TypeHandle);
	}

	private void StaticInitializer_160_OverseaEmailVerificationDialog()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OverseaEmailVerificationDialog).TypeHandle);
	}

	private void StaticInitializer_161_OverseaPasswordLoginDialog()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OverseaPasswordLoginDialog).TypeHandle);
	}

	private void StaticInitializer_162_AboutPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AboutPage).TypeHandle);
	}

	private void StaticInitializer_164_NullToOpacityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(NullToOpacityConverter).TypeHandle);
	}

	private void StaticInitializer_165_DictionarySafeConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DictionarySafeConverter).TypeHandle);
	}

	private void StaticInitializer_166_EmptyCountToVisibilityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(EmptyCountToVisibilityConverter).TypeHandle);
	}

	private void StaticInitializer_169_AccountPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AccountPage).TypeHandle);
	}

	private void StaticInitializer_170_AccountViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AccountViewModel).TypeHandle);
	}

	private void StaticInitializer_171_ControlPanelViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ControlPanelViewModel).TypeHandle);
	}

	private void StaticInitializer_172_AdvancedServerSwitchPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AdvancedServerSwitchPage).TypeHandle);
	}

	private void StaticInitializer_173_AgreementPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AgreementPage).TypeHandle);
	}

	private void StaticInitializer_174_AgreementViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AgreementViewModel).TypeHandle);
	}

	private void StaticInitializer_175_WebView2()
	{
		RuntimeHelpers.RunClassConstructor(typeof(WebView2).TypeHandle);
	}

	private void StaticInitializer_176_CoreWebView2()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CoreWebView2).TypeHandle);
	}

	private void StaticInitializer_177_Uri()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Uri).TypeHandle);
	}

	private void StaticInitializer_178_AnnouncementPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AnnouncementPage).TypeHandle);
	}

	private void StaticInitializer_179_ControlPanelPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ControlPanelPage).TypeHandle);
	}

	private void StaticInitializer_180_MainViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MainViewModel).TypeHandle);
	}

	private void StaticInitializer_182_CycleChallengePage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CycleChallengePage).TypeHandle);
	}

	private void StaticInitializer_183_CycleChallengeViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CycleChallengeViewModel).TypeHandle);
	}

	private void StaticInitializer_184_BooleanToVisibilityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BooleanToVisibilityConverter).TypeHandle);
	}

	private void StaticInitializer_185_DataCenterBrushConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DataCenterBrushConverter).TypeHandle);
	}

	private void StaticInitializer_186_InverseBoolConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InverseBoolConverter).TypeHandle);
	}

	private void StaticInitializer_187_DataPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DataPage).TypeHandle);
	}

	private void StaticInitializer_188_DataViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DataViewModel).TypeHandle);
	}

	private void StaticInitializer_189_EasterEggPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(EasterEggPage).TypeHandle);
	}

	private void StaticInitializer_190_GameAnnouncementContentPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameAnnouncementContentPage).TypeHandle);
	}

	private void StaticInitializer_191_GameAnnouncementListPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameAnnouncementListPage).TypeHandle);
	}

	private void StaticInitializer_192_GameAnnouncementViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameAnnouncementViewModel).TypeHandle);
	}

	private void StaticInitializer_193_StringToInitialConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StringToInitialConverter).TypeHandle);
	}

	private void StaticInitializer_194_GameSettingsPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameSettingsPage).TypeHandle);
	}

	private void StaticInitializer_195_TreeView()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TreeView).TypeHandle);
	}

	private void StaticInitializer_196_TreeViewSelectionMode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TreeViewSelectionMode).TypeHandle);
	}

	private void StaticInitializer_198_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<TreeViewNode>).TypeHandle);
	}

	private void StaticInitializer_199_TreeViewNode()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TreeViewNode).TypeHandle);
	}

	private void StaticInitializer_200_HelpPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HelpPage).TypeHandle);
	}

	private void StaticInitializer_201_HelpViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HelpViewModel).TypeHandle);
	}

	private void StaticInitializer_202_HiddenPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HiddenPage).TypeHandle);
	}

	private void StaticInitializer_203_StringToImageSourceConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(FufuLauncher.Helpers.StringToImageSourceConverter).TypeHandle);
	}

	private void StaticInitializer_204_LanguageSelectionPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LanguageSelectionPage).TypeHandle);
	}

	private void StaticInitializer_205_LanguageSelectionViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LanguageSelectionViewModel).TypeHandle);
	}

	private void StaticInitializer_206_MainPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MainPage).TypeHandle);
	}

	private void StaticInitializer_208_MapPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MapPage).TypeHandle);
	}

	private void StaticInitializer_209_OtherPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OtherPage).TypeHandle);
	}

	private void StaticInitializer_210_OtherViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OtherViewModel).TypeHandle);
	}

	private void StaticInitializer_211_PluginConfigTemplateSelector()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginConfigTemplateSelector).TypeHandle);
	}

	private void StaticInitializer_212_PluginConfigPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginConfigPage).TypeHandle);
	}

	private void StaticInitializer_213_BoolInverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BoolInverter).TypeHandle);
	}

	private void StaticInitializer_214_PluginPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginPage).TypeHandle);
	}

	private void StaticInitializer_215_PluginViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginViewModel).TypeHandle);
	}

	private void StaticInitializer_216_SettingTemplateSelector()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SettingTemplateSelector).TypeHandle);
	}

	private void StaticInitializer_217_PluginSettingsPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginSettingsPage).TypeHandle);
	}

	private void StaticInitializer_218_PluginSettingsViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginSettingsViewModel).TypeHandle);
	}

	private void StaticInitializer_219_StringToImageSourceConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(FufuLauncher.Converters.StringToImageSourceConverter).TypeHandle);
	}

	private void StaticInitializer_220_RadioMenuFlyoutItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(RadioMenuFlyoutItem).TypeHandle);
	}

	private void StaticInitializer_223_PluginStorePage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginStorePage).TypeHandle);
	}

	private void StaticInitializer_224_PluginStoreViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginStoreViewModel).TypeHandle);
	}

	private void StaticInitializer_225_IReadOnlyList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IReadOnlyList<int>).TypeHandle);
	}

	private void StaticInitializer_226_EnumToBooleanConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(EnumToBooleanConverter).TypeHandle);
	}

	private void StaticInitializer_227_LanguageEnumToBooleanConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LanguageEnumToBooleanConverter).TypeHandle);
	}

	private void StaticInitializer_228_StringFormatConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(FufuLauncher.Helpers.StringFormatConverter).TypeHandle);
	}

	private void StaticInitializer_229_SettingsPage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SettingsPage).TypeHandle);
	}

	private void StaticInitializer_230_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<VirtualKeyOption>).TypeHandle);
	}

	private void StaticInitializer_231_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<VirtualKeyOption>).TypeHandle);
	}

	private void StaticInitializer_232_VirtualKeyOption()
	{
		RuntimeHelpers.RunClassConstructor(typeof(VirtualKeyOption).TypeHandle);
	}

	private void StaticInitializer_233_SettingsViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SettingsViewModel).TypeHandle);
	}

	private void StaticInitializer_234_VerifyGamePage()
	{
		RuntimeHelpers.RunClassConstructor(typeof(VerifyGamePage).TypeHandle);
	}

	private void StaticInitializer_235_AchievementUpdaterWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AchievementUpdaterWindow).TypeHandle);
	}

	private void StaticInitializer_236_MicaBackdrop()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MicaBackdrop).TypeHandle);
	}

	private void StaticInitializer_237_MicaKind()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MicaKind).TypeHandle);
	}

	private void StaticInitializer_238_AchievementWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AchievementWindow).TypeHandle);
	}

	private void StaticInitializer_239_AchievementViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AchievementViewModel).TypeHandle);
	}

	private void StaticInitializer_240_AgreementWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AgreementWindow).TypeHandle);
	}

	private void StaticInitializer_241_AnnouncementWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(AnnouncementWindow).TypeHandle);
	}

	private void StaticInitializer_242_BackgroundInitWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BackgroundInitWindow).TypeHandle);
	}

	private void StaticInitializer_243_BBSWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BBSWindow).TypeHandle);
	}

	private void StaticInitializer_244_BrowserWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(BrowserWindow).TypeHandle);
	}

	private void StaticInitializer_245_CalculatorWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CalculatorWindow).TypeHandle);
	}

	private void StaticInitializer_246_CheckinCalendarWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CheckinCalendarWindow).TypeHandle);
	}

	private void StaticInitializer_247_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<CalendarRewardItem>).TypeHandle);
	}

	private void StaticInitializer_248_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<CalendarRewardItem>).TypeHandle);
	}

	private void StaticInitializer_249_CalendarRewardItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CalendarRewardItem).TypeHandle);
	}

	private void StaticInitializer_250_CloudCaptchaWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CloudCaptchaWindow).TypeHandle);
	}

	private void StaticInitializer_251_CloudCredentialWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CloudCredentialWindow).TypeHandle);
	}

	private void StaticInitializer_252_RadioButtons()
	{
		RuntimeHelpers.RunClassConstructor(typeof(RadioButtons).TypeHandle);
	}

	private void StaticInitializer_253_SelectorBar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SelectorBar).TypeHandle);
	}

	private void StaticInitializer_254_IList()
	{
		RuntimeHelpers.RunClassConstructor(typeof(IList<SelectorBarItem>).TypeHandle);
	}

	private void StaticInitializer_255_SelectorBarItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SelectorBarItem).TypeHandle);
	}

	private void StaticInitializer_256_ItemContainer()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ItemContainer).TypeHandle);
	}

	private void StaticInitializer_257_CloudSyncWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CloudSyncWindow).TypeHandle);
	}

	private void StaticInitializer_258_CommunityWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CommunityWindow).TypeHandle);
	}

	private void StaticInitializer_259_CutscenePlayerWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CutscenePlayerWindow).TypeHandle);
	}

	private void StaticInitializer_260_DropDownButton()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DropDownButton).TypeHandle);
	}

	private void StaticInitializer_261_CutsceneResourcesWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CutsceneResourcesWindow).TypeHandle);
	}

	private void StaticInitializer_262_CycleChallengeWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CycleChallengeWindow).TypeHandle);
	}

	private void StaticInitializer_263_DailyNoteWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DailyNoteWindow).TypeHandle);
	}

	private void StaticInitializer_264_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<MaterialGroup>).TypeHandle);
	}

	private void StaticInitializer_265_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<MaterialGroup>).TypeHandle);
	}

	private void StaticInitializer_266_MaterialGroup()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MaterialGroup).TypeHandle);
	}

	private void StaticInitializer_267_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<MaterialItem>).TypeHandle);
	}

	private void StaticInitializer_268_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<MaterialItem>).TypeHandle);
	}

	private void StaticInitializer_269_MaterialItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MaterialItem).TypeHandle);
	}

	private void StaticInitializer_270_List()
	{
		RuntimeHelpers.RunClassConstructor(typeof(List<ImageSource>).TypeHandle);
	}

	private void StaticInitializer_271_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<ActivityItem>).TypeHandle);
	}

	private void StaticInitializer_272_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<ActivityItem>).TypeHandle);
	}

	private void StaticInitializer_273_ActivityItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ActivityItem).TypeHandle);
	}

	private void StaticInitializer_274_DatabaseEditorWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DatabaseEditorWindow).TypeHandle);
	}

	private void StaticInitializer_275_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<SettingItem>).TypeHandle);
	}

	private void StaticInitializer_276_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<SettingItem>).TypeHandle);
	}

	private void StaticInitializer_277_SettingItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SettingItem).TypeHandle);
	}

	private void StaticInitializer_278_DataCenterWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DataCenterWindow).TypeHandle);
	}

	private void StaticInitializer_279_DeviceInfoWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DeviceInfoWindow).TypeHandle);
	}

	private void StaticInitializer_280_DiagnosticsWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DiagnosticsWindow).TypeHandle);
	}

	private void StaticInitializer_281_DiagnosticsViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DiagnosticsViewModel).TypeHandle);
	}

	private void StaticInitializer_282_DownloadWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(DownloadWindow).TypeHandle);
	}

	private void StaticInitializer_283_FeedbackWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(FeedbackWindow).TypeHandle);
	}

	private void StaticInitializer_284_GachaUidDisplayConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaUidDisplayConverter).TypeHandle);
	}

	private void StaticInitializer_285_CountToColorConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CountToColorConverter).TypeHandle);
	}

	private void StaticInitializer_286_TotalToPrimogemsConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(TotalToPrimogemsConverter).TypeHandle);
	}

	private void StaticInitializer_287_PityStatusToVisibilityConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PityStatusToVisibilityConverter).TypeHandle);
	}

	private void StaticInitializer_288_GachaTabForegroundConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaTabForegroundConverter).TypeHandle);
	}

	private void StaticInitializer_289_GachaChartBrushConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaChartBrushConverter).TypeHandle);
	}

	private void StaticInitializer_290_GachaPieGeometryConverter()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaPieGeometryConverter).TypeHandle);
	}

	private void StaticInitializer_291_GachaChartPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaChartPanel).TypeHandle);
	}

	private void StaticInitializer_293_GachaKpiPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaKpiPanel).TypeHandle);
	}

	private void StaticInitializer_294_GachaAnalysisWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaAnalysisWindow).TypeHandle);
	}

	private void StaticInitializer_295_GachaAnalysisViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GachaAnalysisViewModel).TypeHandle);
	}

	private void StaticInitializer_296_GameAnnouncementWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameAnnouncementWindow).TypeHandle);
	}

	private void StaticInitializer_297_GameUpdateWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GameUpdateWindow).TypeHandle);
	}

	private void StaticInitializer_298_GenshinDataWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GenshinDataWindow).TypeHandle);
	}

	private void StaticInitializer_299_GenshinViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(GenshinViewModel).TypeHandle);
	}

	private void StaticInitializer_300_HighCpuUsageWarningWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HighCpuUsageWarningWindow).TypeHandle);
	}

	private void StaticInitializer_301_HoyolabCheckinWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(HoyolabCheckinWindow).TypeHandle);
	}

	private void StaticInitializer_302_InventoryWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(InventoryWindow).TypeHandle);
	}

	private void StaticInitializer_303_LoginQrWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(LoginQrWindow).TypeHandle);
	}

	private void StaticInitializer_304_McpAuditWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(McpAuditWindow).TypeHandle);
	}

	private void StaticInitializer_305_McpAuditViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(McpAuditViewModel).TypeHandle);
	}

	private void StaticInitializer_306_McpWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(McpWindow).TypeHandle);
	}

	private void StaticInitializer_307_McpSettingsViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(McpSettingsViewModel).TypeHandle);
	}

	private void StaticInitializer_308_MiyousheQrWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheQrWindow).TypeHandle);
	}

	private void StaticInitializer_310_MiyousheAvatar()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheAvatar).TypeHandle);
	}

	private void StaticInitializer_311_MiyousheWrapPanel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheWrapPanel).TypeHandle);
	}

	private void StaticInitializer_312_MiyoushePostCounters()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyoushePostCounters).TypeHandle);
	}

	private void StaticInitializer_313_CommunityPost()
	{
		RuntimeHelpers.RunClassConstructor(typeof(CommunityPost).TypeHandle);
	}

	private void StaticInitializer_314_MiyousheIcon()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheIcon).TypeHandle);
	}

	private void StaticInitializer_315_MiyousheWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(MiyousheWindow).TypeHandle);
	}

	private void StaticInitializer_316_OfficialBackgroundWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OfficialBackgroundWindow).TypeHandle);
	}

	private void StaticInitializer_317_OfficialBackgroundViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OfficialBackgroundViewModel).TypeHandle);
	}

	private void StaticInitializer_318_OverseaOAuthWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(OverseaOAuthWindow).TypeHandle);
	}

	private void StaticInitializer_319_PlayerInfoWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PlayerInfoWindow).TypeHandle);
	}

	private void StaticInitializer_320_RoleData()
	{
		RuntimeHelpers.RunClassConstructor(typeof(RoleData).TypeHandle);
	}

	private void StaticInitializer_321_PluginInstallWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginInstallWindow).TypeHandle);
	}

	private void StaticInitializer_322_PluginMirrorDownloadWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PluginMirrorDownloadWindow).TypeHandle);
	}

	private void StaticInitializer_323_Task()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Task<bool>).TypeHandle);
	}

	private void StaticInitializer_324_Task()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Task).TypeHandle);
	}

	private void StaticInitializer_325_PresetManagerWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PresetManagerWindow).TypeHandle);
	}

	private void StaticInitializer_326_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<PresetWrapper>).TypeHandle);
	}

	private void StaticInitializer_327_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<PresetWrapper>).TypeHandle);
	}

	private void StaticInitializer_328_PresetWrapper()
	{
		RuntimeHelpers.RunClassConstructor(typeof(PresetWrapper).TypeHandle);
	}

	private void StaticInitializer_329_ScreenshotGalleryWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ScreenshotGalleryWindow).TypeHandle);
	}

	private void StaticInitializer_330_SecurityWebWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SecurityWebWindow).TypeHandle);
	}

	private void StaticInitializer_331_ServiceMonitorDetailWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceMonitorDetailWindow).TypeHandle);
	}

	private void StaticInitializer_332_ServiceMonitorDetailViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceMonitorDetailViewModel).TypeHandle);
	}

	private void StaticInitializer_333_ServiceOverviewWebWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceOverviewWebWindow).TypeHandle);
	}

	private void StaticInitializer_334_ServiceStatusWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceStatusWindow).TypeHandle);
	}

	private void StaticInitializer_335_ServiceStatusViewModel()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ServiceStatusViewModel).TypeHandle);
	}

	private void StaticInitializer_336_SponsorWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SponsorWindow).TypeHandle);
	}

	private void StaticInitializer_337_StarPromptWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(StarPromptWindow).TypeHandle);
	}

	private void StaticInitializer_338_UpdateNotificationWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(UpdateNotificationWindow).TypeHandle);
	}

	private void StaticInitializer_339_VideoResourcesWindow()
	{
		RuntimeHelpers.RunClassConstructor(typeof(VideoResourcesWindow).TypeHandle);
	}

	private void StaticInitializer_340_ObservableCollection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(ObservableCollection<VideoItem>).TypeHandle);
	}

	private void StaticInitializer_341_Collection()
	{
		RuntimeHelpers.RunClassConstructor(typeof(Collection<VideoItem>).TypeHandle);
	}

	private void StaticInitializer_342_VideoItem()
	{
		RuntimeHelpers.RunClassConstructor(typeof(VideoItem).TypeHandle);
	}

	private void MapAdd_0_XamlControlsResources(object instance, object key, object item)
	{
		((IDictionary<object, object>)instance).Add(key, item);
	}

	private void VectorAdd_88_IList(object instance, object item)
	{
		((ICollection<object>)instance).Add(item);
	}

	private void VectorAdd_198_IList(object instance, object item)
	{
		ICollection<TreeViewNode> obj = (ICollection<TreeViewNode>)instance;
		TreeViewNode item2 = (TreeViewNode)item;
		obj.Add(item2);
	}

	private void VectorAdd_230_ObservableCollection(object instance, object item)
	{
		ICollection<VirtualKeyOption> obj = (ICollection<VirtualKeyOption>)instance;
		VirtualKeyOption item2 = (VirtualKeyOption)item;
		obj.Add(item2);
	}

	private void VectorAdd_231_Collection(object instance, object item)
	{
		ICollection<VirtualKeyOption> obj = (ICollection<VirtualKeyOption>)instance;
		VirtualKeyOption item2 = (VirtualKeyOption)item;
		obj.Add(item2);
	}

	private void VectorAdd_247_ObservableCollection(object instance, object item)
	{
		ICollection<CalendarRewardItem> obj = (ICollection<CalendarRewardItem>)instance;
		CalendarRewardItem item2 = (CalendarRewardItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_248_Collection(object instance, object item)
	{
		ICollection<CalendarRewardItem> obj = (ICollection<CalendarRewardItem>)instance;
		CalendarRewardItem item2 = (CalendarRewardItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_254_IList(object instance, object item)
	{
		ICollection<SelectorBarItem> obj = (ICollection<SelectorBarItem>)instance;
		SelectorBarItem item2 = (SelectorBarItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_264_ObservableCollection(object instance, object item)
	{
		ICollection<MaterialGroup> obj = (ICollection<MaterialGroup>)instance;
		MaterialGroup item2 = (MaterialGroup)item;
		obj.Add(item2);
	}

	private void VectorAdd_265_Collection(object instance, object item)
	{
		ICollection<MaterialGroup> obj = (ICollection<MaterialGroup>)instance;
		MaterialGroup item2 = (MaterialGroup)item;
		obj.Add(item2);
	}

	private void VectorAdd_267_ObservableCollection(object instance, object item)
	{
		ICollection<MaterialItem> obj = (ICollection<MaterialItem>)instance;
		MaterialItem item2 = (MaterialItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_268_Collection(object instance, object item)
	{
		ICollection<MaterialItem> obj = (ICollection<MaterialItem>)instance;
		MaterialItem item2 = (MaterialItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_270_List(object instance, object item)
	{
		ICollection<ImageSource> obj = (ICollection<ImageSource>)instance;
		ImageSource item2 = (ImageSource)item;
		obj.Add(item2);
	}

	private void VectorAdd_271_ObservableCollection(object instance, object item)
	{
		ICollection<ActivityItem> obj = (ICollection<ActivityItem>)instance;
		ActivityItem item2 = (ActivityItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_272_Collection(object instance, object item)
	{
		ICollection<ActivityItem> obj = (ICollection<ActivityItem>)instance;
		ActivityItem item2 = (ActivityItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_275_ObservableCollection(object instance, object item)
	{
		ICollection<SettingItem> obj = (ICollection<SettingItem>)instance;
		SettingItem item2 = (SettingItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_276_Collection(object instance, object item)
	{
		ICollection<SettingItem> obj = (ICollection<SettingItem>)instance;
		SettingItem item2 = (SettingItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_326_ObservableCollection(object instance, object item)
	{
		ICollection<PresetWrapper> obj = (ICollection<PresetWrapper>)instance;
		PresetWrapper item2 = (PresetWrapper)item;
		obj.Add(item2);
	}

	private void VectorAdd_327_Collection(object instance, object item)
	{
		ICollection<PresetWrapper> obj = (ICollection<PresetWrapper>)instance;
		PresetWrapper item2 = (PresetWrapper)item;
		obj.Add(item2);
	}

	private void VectorAdd_340_ObservableCollection(object instance, object item)
	{
		ICollection<VideoItem> obj = (ICollection<VideoItem>)instance;
		VideoItem item2 = (VideoItem)item;
		obj.Add(item2);
	}

	private void VectorAdd_341_Collection(object instance, object item)
	{
		ICollection<VideoItem> obj = (ICollection<VideoItem>)instance;
		VideoItem item2 = (VideoItem)item;
		obj.Add(item2);
	}

	private IXamlType CreateXamlType(int typeIndex)
	{
		XamlSystemBaseType result = null;
		string fullName = _typeNameTable[typeIndex];
		Type type = _typeTable[typeIndex];
		switch (typeIndex)
		{
		case 0:
		{
			XamlUserType xamlUserType237 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.ResourceDictionary"));
			xamlUserType237.Activator = Activate_0_XamlControlsResources;
			xamlUserType237.StaticInitializer = StaticInitializer_0_XamlControlsResources;
			xamlUserType237.DictionaryAdd = MapAdd_0_XamlControlsResources;
			xamlUserType237.AddMemberName("UseCompactResources");
			result = xamlUserType237;
			break;
		}
		case 1:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 2:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 3:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 4:
		{
			XamlUserType xamlUserType274 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType274.StaticInitializer = StaticInitializer_4_TrimmedToolTip;
			xamlUserType274.AddMemberName("IsEnabled");
			xamlUserType274.SetIsLocalType();
			result = xamlUserType274;
			break;
		}
		case 5:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 6:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItemBase"))
			{
				Activator = Activate_6_NavigationViewItemHeader,
				StaticInitializer = StaticInitializer_6_NavigationViewItemHeader
			};
			break;
		case 7:
		{
			XamlUserType xamlUserType273 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType273.StaticInitializer = StaticInitializer_7_NavigationViewItemBase;
			xamlUserType273.AddMemberName("IsSelected");
			result = xamlUserType273;
			break;
		}
		case 8:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 9:
		{
			XamlUserType xamlUserType272 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType272.StaticInitializer = StaticInitializer_9_ImageFadeInHelper;
			xamlUserType272.AddMemberName("IsFadeInEnabled");
			xamlUserType272.AddMemberName("DurationMilliseconds");
			xamlUserType272.AddMemberName("EnableRetry");
			xamlUserType272.AddMemberName("MaxRetries");
			xamlUserType272.AddMemberName("RetryDelayMilliseconds");
			xamlUserType272.AddMemberName("FallbackSource");
			xamlUserType272.SetIsLocalType();
			result = xamlUserType272;
			break;
		}
		case 10:
		{
			XamlUserType xamlUserType271 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType271.Activator = Activate_10_DateTimeConverter;
			xamlUserType271.StaticInitializer = StaticInitializer_10_DateTimeConverter;
			xamlUserType271.SetIsLocalType();
			result = xamlUserType271;
			break;
		}
		case 11:
		{
			XamlUserType xamlUserType270 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType270.Activator = Activate_11_BoolNegationConverter;
			xamlUserType270.StaticInitializer = StaticInitializer_11_BoolNegationConverter;
			xamlUserType270.SetIsLocalType();
			result = xamlUserType270;
			break;
		}
		case 12:
		{
			XamlUserType xamlUserType269 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType269.Activator = Activate_12_BoolToVisibilityConverter;
			xamlUserType269.StaticInitializer = StaticInitializer_12_BoolToVisibilityConverter;
			xamlUserType269.SetIsLocalType();
			result = xamlUserType269;
			break;
		}
		case 13:
		{
			XamlUserType xamlUserType268 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType268.Activator = Activate_13_BoolToGlyphConverter;
			xamlUserType268.StaticInitializer = StaticInitializer_13_BoolToGlyphConverter;
			xamlUserType268.SetIsLocalType();
			result = xamlUserType268;
			break;
		}
		case 14:
		{
			XamlUserType xamlUserType267 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType267.Activator = Activate_14_NullToVisibilityConverter;
			xamlUserType267.StaticInitializer = StaticInitializer_14_NullToVisibilityConverter;
			xamlUserType267.SetIsLocalType();
			result = xamlUserType267;
			break;
		}
		case 15:
		{
			XamlUserType xamlUserType266 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType266.Activator = Activate_15_IntToVisibilityConverter;
			xamlUserType266.StaticInitializer = StaticInitializer_15_IntToVisibilityConverter;
			xamlUserType266.SetIsLocalType();
			result = xamlUserType266;
			break;
		}
		case 16:
		{
			XamlUserType xamlUserType265 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Markup.MarkupExtension"));
			xamlUserType265.Activator = Activate_16_Loc;
			xamlUserType265.StaticInitializer = StaticInitializer_16_Loc;
			xamlUserType265.AddMemberName("Key");
			xamlUserType265.SetIsMarkupExtension();
			xamlUserType265.SetIsLocalType();
			result = xamlUserType265;
			break;
		}
		case 17:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 18:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 19:
		{
			XamlUserType xamlUserType264 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType264.Activator = Activate_19_ColorPickerButton;
			xamlUserType264.StaticInitializer = StaticInitializer_19_ColorPickerButton;
			xamlUserType264.AddMemberName("Color");
			xamlUserType264.AddMemberName("Header");
			xamlUserType264.SetIsLocalType();
			result = xamlUserType264;
			break;
		}
		case 20:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 21:
		{
			XamlUserType xamlUserType263 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType263.StaticInitializer = StaticInitializer_21_Color;
			xamlUserType263.SetIsReturnTypeStub();
			result = xamlUserType263;
			break;
		}
		case 22:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_22_ValueType
			};
			break;
		case 23:
		{
			XamlUserType xamlUserType262 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Media.XamlCompositionBrushBase"));
			xamlUserType262.Activator = Activate_23_AcrylicBrush;
			xamlUserType262.StaticInitializer = StaticInitializer_23_AcrylicBrush;
			xamlUserType262.AddMemberName("TintColor");
			xamlUserType262.AddMemberName("TintOpacity");
			xamlUserType262.AddMemberName("AlwaysUseFallback");
			xamlUserType262.AddMemberName("TintLuminosityOpacity");
			xamlUserType262.AddMemberName("TintTransitionDuration");
			result = xamlUserType262;
			break;
		}
		case 24:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 25:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 26:
		{
			XamlUserType xamlUserType261 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType261.SetBoxedType(GetXamlTypeByName("Double"));
			xamlUserType261.BoxInstance = xamlUserType261.BoxType<double>;
			xamlUserType261.StaticInitializer = StaticInitializer_26_Nullable;
			xamlUserType261.SetIsReturnTypeStub();
			result = xamlUserType261;
			break;
		}
		case 27:
		{
			XamlUserType xamlUserType260 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType260.StaticInitializer = StaticInitializer_27_TimeSpan;
			xamlUserType260.SetIsReturnTypeStub();
			result = xamlUserType260;
			break;
		}
		case 28:
		{
			XamlUserType xamlUserType259 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType259.Activator = Activate_28_EnumToIntConverter;
			xamlUserType259.StaticInitializer = StaticInitializer_28_EnumToIntConverter;
			xamlUserType259.SetIsLocalType();
			result = xamlUserType259;
			break;
		}
		case 29:
		{
			XamlUserType xamlUserType258 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType258.Activator = Activate_29_InfoBar;
			xamlUserType258.StaticInitializer = StaticInitializer_29_InfoBar;
			xamlUserType258.SetContentPropertyName("Microsoft.UI.Xaml.Controls.InfoBar.Content");
			xamlUserType258.AddMemberName("Content");
			xamlUserType258.AddMemberName("IsOpen");
			xamlUserType258.AddMemberName("IsClosable");
			xamlUserType258.AddMemberName("Message");
			xamlUserType258.AddMemberName("Severity");
			xamlUserType258.AddMemberName("ActionButton");
			xamlUserType258.AddMemberName("CloseButtonCommand");
			xamlUserType258.AddMemberName("CloseButtonCommandParameter");
			xamlUserType258.AddMemberName("CloseButtonStyle");
			xamlUserType258.AddMemberName("ContentTemplate");
			xamlUserType258.AddMemberName("IconSource");
			xamlUserType258.AddMemberName("IsIconVisible");
			xamlUserType258.AddMemberName("TemplateSettings");
			xamlUserType258.AddMemberName("Title");
			result = xamlUserType258;
			break;
		}
		case 30:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 31:
		{
			XamlUserType xamlUserType257 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType257.StaticInitializer = StaticInitializer_31_InfoBarSeverity;
			xamlUserType257.AddEnumValue("Informational", InfoBarSeverity.Informational);
			xamlUserType257.AddEnumValue("Success", InfoBarSeverity.Success);
			xamlUserType257.AddEnumValue("Warning", InfoBarSeverity.Warning);
			xamlUserType257.AddEnumValue("Error", InfoBarSeverity.Error);
			result = xamlUserType257;
			break;
		}
		case 32:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"))
			{
				StaticInitializer = StaticInitializer_32_Enum
			};
			break;
		case 33:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 34:
		{
			XamlUserType xamlUserType256 = new XamlUserType(this, fullName, type, null);
			xamlUserType256.StaticInitializer = StaticInitializer_34_ICommand;
			xamlUserType256.SetIsReturnTypeStub();
			result = xamlUserType256;
			break;
		}
		case 35:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 36:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 37:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 38:
		{
			XamlUserType xamlUserType255 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType255.StaticInitializer = StaticInitializer_38_InfoBarTemplateSettings;
			xamlUserType255.SetIsReturnTypeStub();
			result = xamlUserType255;
			break;
		}
		case 39:
		{
			XamlUserType xamlUserType254 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType254.Activator = Activate_39_NumberBox;
			xamlUserType254.StaticInitializer = StaticInitializer_39_NumberBox;
			xamlUserType254.AddMemberName("Header");
			xamlUserType254.AddMemberName("Value");
			xamlUserType254.AddMemberName("Minimum");
			xamlUserType254.AddMemberName("Maximum");
			xamlUserType254.AddMemberName("SpinButtonPlacementMode");
			xamlUserType254.AddMemberName("AcceptsExpression");
			xamlUserType254.AddMemberName("Description");
			xamlUserType254.AddMemberName("HeaderTemplate");
			xamlUserType254.AddMemberName("IsWrapEnabled");
			xamlUserType254.AddMemberName("LargeChange");
			xamlUserType254.AddMemberName("NumberFormatter");
			xamlUserType254.AddMemberName("PlaceholderText");
			xamlUserType254.AddMemberName("PreventKeyboardDisplayOnProgrammaticFocus");
			xamlUserType254.AddMemberName("SelectionFlyout");
			xamlUserType254.AddMemberName("SelectionHighlightColor");
			xamlUserType254.AddMemberName("SmallChange");
			xamlUserType254.AddMemberName("Text");
			xamlUserType254.AddMemberName("TextReadingOrder");
			xamlUserType254.AddMemberName("ValidationMode");
			result = xamlUserType254;
			break;
		}
		case 40:
		{
			XamlUserType xamlUserType253 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType253.StaticInitializer = StaticInitializer_40_NumberBoxSpinButtonPlacementMode;
			xamlUserType253.AddEnumValue("Hidden", NumberBoxSpinButtonPlacementMode.Hidden);
			xamlUserType253.AddEnumValue("Compact", NumberBoxSpinButtonPlacementMode.Compact);
			xamlUserType253.AddEnumValue("Inline", NumberBoxSpinButtonPlacementMode.Inline);
			result = xamlUserType253;
			break;
		}
		case 41:
		{
			XamlUserType xamlUserType252 = new XamlUserType(this, fullName, type, null);
			xamlUserType252.StaticInitializer = StaticInitializer_41_INumberFormatter2;
			xamlUserType252.SetIsReturnTypeStub();
			result = xamlUserType252;
			break;
		}
		case 42:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 43:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 44:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 45:
		{
			XamlUserType xamlUserType251 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType251.StaticInitializer = StaticInitializer_45_NumberBoxValidationMode;
			xamlUserType251.AddEnumValue("InvalidInputOverwritten", NumberBoxValidationMode.InvalidInputOverwritten);
			xamlUserType251.AddEnumValue("Disabled", NumberBoxValidationMode.Disabled);
			result = xamlUserType251;
			break;
		}
		case 46:
		{
			XamlUserType xamlUserType250 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType250.Activator = Activate_46_Expander;
			xamlUserType250.StaticInitializer = StaticInitializer_46_Expander;
			xamlUserType250.AddMemberName("Header");
			xamlUserType250.AddMemberName("IsExpanded");
			xamlUserType250.AddMemberName("ExpandDirection");
			xamlUserType250.AddMemberName("HeaderTemplate");
			xamlUserType250.AddMemberName("HeaderTemplateSelector");
			xamlUserType250.AddMemberName("TemplateSettings");
			result = xamlUserType250;
			break;
		}
		case 47:
		{
			XamlUserType xamlUserType249 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType249.StaticInitializer = StaticInitializer_47_ExpandDirection;
			xamlUserType249.AddEnumValue("Down", ExpandDirection.Down);
			xamlUserType249.AddEnumValue("Up", ExpandDirection.Up);
			result = xamlUserType249;
			break;
		}
		case 48:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 49:
		{
			XamlUserType xamlUserType248 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType248.StaticInitializer = StaticInitializer_49_ExpanderTemplateSettings;
			xamlUserType248.SetIsReturnTypeStub();
			result = xamlUserType248;
			break;
		}
		case 50:
		{
			XamlUserType xamlUserType247 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType247.Activator = Activate_50_ImageSourcePanel;
			xamlUserType247.StaticInitializer = StaticInitializer_50_ImageSourcePanel;
			xamlUserType247.AddMemberName("ViewModel");
			xamlUserType247.SetIsLocalType();
			result = xamlUserType247;
			break;
		}
		case 51:
		{
			XamlUserType xamlUserType246 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType246.StaticInitializer = StaticInitializer_51_ImageSourceViewModel;
			xamlUserType246.SetIsReturnTypeStub();
			xamlUserType246.SetIsLocalType();
			result = xamlUserType246;
			break;
		}
		case 52:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_52_ObservableObject
			};
			break;
		case 53:
		{
			XamlUserType xamlUserType245 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType245.Activator = Activate_53_ServiceResponseTimeGraph;
			xamlUserType245.StaticInitializer = StaticInitializer_53_ServiceResponseTimeGraph;
			xamlUserType245.SetIsLocalType();
			result = xamlUserType245;
			break;
		}
		case 54:
		{
			XamlUserType xamlUserType244 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType244.Activator = Activate_54_ServiceUptimeGraph;
			xamlUserType244.StaticInitializer = StaticInitializer_54_ServiceUptimeGraph;
			xamlUserType244.SetIsLocalType();
			result = xamlUserType244;
			break;
		}
		case 55:
		{
			XamlUserType xamlUserType243 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType243.Activator = Activate_55_SpeedGraph;
			xamlUserType243.StaticInitializer = StaticInitializer_55_SpeedGraph;
			xamlUserType243.AddMemberName("BackgroundMode");
			xamlUserType243.AddMemberName("BackgroundShapeDistance");
			xamlUserType243.AddMemberName("SpeedLineVisibility");
			xamlUserType243.AddMemberName("SpeedTextVisibility");
			xamlUserType243.AddMemberName("SpeedText");
			xamlUserType243.AddMemberName("NoDataText");
			xamlUserType243.AddMemberName("AutoUpdateSpeedText");
			xamlUserType243.SetIsLocalType();
			result = xamlUserType243;
			break;
		}
		case 56:
		{
			XamlUserType xamlUserType242 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType242.StaticInitializer = StaticInitializer_56_SpeedGraphBackgroundMode;
			xamlUserType242.AddEnumValue("Dot", SpeedGraphBackgroundMode.Dot);
			xamlUserType242.AddEnumValue("Cross", SpeedGraphBackgroundMode.Cross);
			xamlUserType242.SetIsLocalType();
			result = xamlUserType242;
			break;
		}
		case 57:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 58:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 59:
		{
			XamlUserType xamlUserType241 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType241.Activator = Activate_59_CanvasControl;
			xamlUserType241.StaticInitializer = StaticInitializer_59_CanvasControl;
			xamlUserType241.AddMemberName("ClearColor");
			xamlUserType241.AddMemberName("CustomDevice");
			xamlUserType241.AddMemberName("Device");
			xamlUserType241.AddMemberName("Dpi");
			xamlUserType241.AddMemberName("DpiScale");
			xamlUserType241.AddMemberName("ForceSoftwareRenderer");
			xamlUserType241.AddMemberName("ReadyToDraw");
			xamlUserType241.AddMemberName("Size");
			xamlUserType241.AddMemberName("UseSharedDevice");
			result = xamlUserType241;
			break;
		}
		case 60:
		{
			XamlUserType xamlUserType240 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType240.StaticInitializer = StaticInitializer_60_CanvasDevice;
			xamlUserType240.SetIsReturnTypeStub();
			result = xamlUserType240;
			break;
		}
		case 61:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 62:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 63:
		{
			XamlUserType xamlUserType239 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType239.Activator = Activate_63_WindowEx;
			xamlUserType239.StaticInitializer = StaticInitializer_63_WindowEx;
			xamlUserType239.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType239.AddMemberName("WindowContent");
			xamlUserType239.AddMemberName("Title");
			xamlUserType239.AddMemberName("Width");
			xamlUserType239.AddMemberName("Height");
			xamlUserType239.AddMemberName("MinWidth");
			xamlUserType239.AddMemberName("MinHeight");
			xamlUserType239.AddMemberName("IsMaximizable");
			xamlUserType239.AddMemberName("IsMinimizable");
			xamlUserType239.AddMemberName("IsResizable");
			xamlUserType239.AddMemberName("AppWindow");
			xamlUserType239.AddMemberName("TaskBarIcon");
			xamlUserType239.AddMemberName("PersistenceId");
			xamlUserType239.AddMemberName("IsTitleBarVisible");
			xamlUserType239.AddMemberName("IsVisibleInTray");
			xamlUserType239.AddMemberName("WindowState");
			xamlUserType239.AddMemberName("IsShownInSwitchers");
			xamlUserType239.AddMemberName("IsAlwaysOnTop");
			xamlUserType239.AddMemberName("Presenter");
			xamlUserType239.AddMemberName("PresenterKind");
			xamlUserType239.AddMemberName("MaxWidth");
			xamlUserType239.AddMemberName("MaxHeight");
			xamlUserType239.AddMemberName("Backdrop");
			result = xamlUserType239;
			break;
		}
		case 64:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 65:
		{
			XamlUserType xamlUserType238 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType238.StaticInitializer = StaticInitializer_65_AppWindow;
			xamlUserType238.SetIsReturnTypeStub();
			result = xamlUserType238;
			break;
		}
		case 66:
		{
			XamlUserType xamlUserType236 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType236.StaticInitializer = StaticInitializer_66_Icon;
			xamlUserType236.CreateFromStringMethod = WinUIEx.Icon.FromFile;
			xamlUserType236.SetIsReturnTypeStub();
			result = xamlUserType236;
			break;
		}
		case 67:
		{
			XamlUserType xamlUserType235 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType235.StaticInitializer = StaticInitializer_67_WindowState;
			xamlUserType235.AddEnumValue("Normal", WindowState.Normal);
			xamlUserType235.AddEnumValue("Minimized", WindowState.Minimized);
			xamlUserType235.AddEnumValue("Maximized", WindowState.Maximized);
			result = xamlUserType235;
			break;
		}
		case 68:
		{
			XamlUserType xamlUserType234 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType234.StaticInitializer = StaticInitializer_68_AppWindowPresenter;
			xamlUserType234.SetIsReturnTypeStub();
			result = xamlUserType234;
			break;
		}
		case 69:
		{
			XamlUserType xamlUserType233 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType233.StaticInitializer = StaticInitializer_69_AppWindowPresenterKind;
			xamlUserType233.AddEnumValue("Default", AppWindowPresenterKind.Default);
			xamlUserType233.AddEnumValue("CompactOverlay", AppWindowPresenterKind.CompactOverlay);
			xamlUserType233.AddEnumValue("FullScreen", AppWindowPresenterKind.FullScreen);
			xamlUserType233.AddEnumValue("Overlapped", AppWindowPresenterKind.Overlapped);
			result = xamlUserType233;
			break;
		}
		case 70:
		{
			XamlUserType xamlUserType232 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType232.StaticInitializer = StaticInitializer_70_SystemBackdrop;
			xamlUserType232.SetIsReturnTypeStub();
			result = xamlUserType232;
			break;
		}
		case 71:
		{
			XamlUserType xamlUserType231 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.FrameworkElement"));
			xamlUserType231.Activator = Activate_71_TaskbarIcon;
			xamlUserType231.StaticInitializer = StaticInitializer_71_TaskbarIcon;
			xamlUserType231.AddMemberName("IconSource");
			xamlUserType231.AddMemberName("ToolTipText");
			xamlUserType231.AddMemberName("LeftClickCommand");
			xamlUserType231.AddMemberName("DoubleClickCommand");
			xamlUserType231.AddMemberName("RightClickCommand");
			xamlUserType231.AddMemberName("TrayIcon");
			xamlUserType231.AddMemberName("IsCreated");
			xamlUserType231.AddMemberName("IsDisposed");
			xamlUserType231.AddMemberName("SupportsCustomToolTips");
			xamlUserType231.AddMemberName("NoLeftClickDelay");
			xamlUserType231.AddMemberName("DoubleClickCommandParameter");
			xamlUserType231.AddMemberName("LeftClickCommandParameter");
			xamlUserType231.AddMemberName("RightClickCommandParameter");
			xamlUserType231.AddMemberName("MiddleClickCommand");
			xamlUserType231.AddMemberName("MiddleClickCommandParameter");
			xamlUserType231.AddMemberName("MenuActivation");
			xamlUserType231.AddMemberName("ContextMenuMode");
			xamlUserType231.AddMemberName("PopupActivation");
			xamlUserType231.AddMemberName("TrayPopup");
			xamlUserType231.AddMemberName("TrayPopupResolved");
			xamlUserType231.AddMemberName("PopupPlacement");
			xamlUserType231.AddMemberName("PopupOffset");
			xamlUserType231.AddMemberName("Id");
			xamlUserType231.AddMemberName("CustomName");
			xamlUserType231.AddMemberName("Icon");
			xamlUserType231.AddMemberName("TrayToolTip");
			xamlUserType231.AddMemberName("TrayToolTipResolved");
			xamlUserType231.AddMemberName("ParentTaskbarIcon");
			result = xamlUserType231;
			break;
		}
		case 72:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 73:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 74:
		{
			XamlUserType xamlUserType230 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType230.StaticInitializer = StaticInitializer_74_TrayIcon;
			xamlUserType230.SetIsReturnTypeStub();
			result = xamlUserType230;
			break;
		}
		case 75:
		{
			XamlUserType xamlUserType229 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType229.StaticInitializer = StaticInitializer_75_PopupActivationMode;
			xamlUserType229.AddEnumValue("LeftClick", PopupActivationMode.LeftClick);
			xamlUserType229.AddEnumValue("RightClick", PopupActivationMode.RightClick);
			xamlUserType229.AddEnumValue("DoubleClick", PopupActivationMode.DoubleClick);
			xamlUserType229.AddEnumValue("LeftOrRightClick", PopupActivationMode.LeftOrRightClick);
			xamlUserType229.AddEnumValue("LeftOrDoubleClick", PopupActivationMode.LeftOrDoubleClick);
			xamlUserType229.AddEnumValue("MiddleClick", PopupActivationMode.MiddleClick);
			xamlUserType229.AddEnumValue("All", PopupActivationMode.All);
			xamlUserType229.AddEnumValue("None", PopupActivationMode.None);
			result = xamlUserType229;
			break;
		}
		case 76:
		{
			XamlUserType xamlUserType228 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType228.StaticInitializer = StaticInitializer_76_ContextMenuMode;
			xamlUserType228.AddEnumValue("PopupMenu", ContextMenuMode.PopupMenu);
			xamlUserType228.AddEnumValue("SecondWindow", ContextMenuMode.SecondWindow);
			xamlUserType228.AddEnumValue("ActiveWindow", ContextMenuMode.ActiveWindow);
			result = xamlUserType228;
			break;
		}
		case 77:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 78:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 79:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 80:
		{
			XamlUserType xamlUserType227 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType227.StaticInitializer = StaticInitializer_80_Thickness;
			xamlUserType227.AddMemberName("Left");
			xamlUserType227.AddMemberName("Top");
			xamlUserType227.AddMemberName("Right");
			xamlUserType227.AddMemberName("Bottom");
			result = xamlUserType227;
			break;
		}
		case 81:
		{
			XamlUserType xamlUserType226 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType226.StaticInitializer = StaticInitializer_81_Guid;
			xamlUserType226.SetIsReturnTypeStub();
			result = xamlUserType226;
			break;
		}
		case 82:
		{
			XamlUserType xamlUserType225 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.MarshalByRefObject"));
			xamlUserType225.StaticInitializer = StaticInitializer_82_Icon;
			xamlUserType225.SetIsReturnTypeStub();
			result = xamlUserType225;
			break;
		}
		case 83:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_83_MarshalByRefObject
			};
			break;
		case 84:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 85:
		{
			XamlUserType xamlUserType224 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType224.Activator = Activate_85_NavigationView;
			xamlUserType224.StaticInitializer = StaticInitializer_85_NavigationView;
			xamlUserType224.AddMemberName("PaneDisplayMode");
			xamlUserType224.AddMemberName("IsPaneOpen");
			xamlUserType224.AddMemberName("IsBackButtonVisible");
			xamlUserType224.AddMemberName("IsSettingsVisible");
			xamlUserType224.AddMemberName("IsPaneToggleButtonVisible");
			xamlUserType224.AddMemberName("OpenPaneLength");
			xamlUserType224.AddMemberName("CompactPaneLength");
			xamlUserType224.AddMemberName("PaneHeader");
			xamlUserType224.AddMemberName("MenuItems");
			xamlUserType224.AddMemberName("PaneFooter");
			xamlUserType224.AddMemberName("FooterMenuItems");
			xamlUserType224.AddMemberName("AlwaysShowHeader");
			xamlUserType224.AddMemberName("AutoSuggestBox");
			xamlUserType224.AddMemberName("CompactModeThresholdWidth");
			xamlUserType224.AddMemberName("ContentOverlay");
			xamlUserType224.AddMemberName("DisplayMode");
			xamlUserType224.AddMemberName("ExpandedModeThresholdWidth");
			xamlUserType224.AddMemberName("FooterMenuItemsSource");
			xamlUserType224.AddMemberName("Header");
			xamlUserType224.AddMemberName("HeaderTemplate");
			xamlUserType224.AddMemberName("IsBackEnabled");
			xamlUserType224.AddMemberName("IsPaneVisible");
			xamlUserType224.AddMemberName("IsTitleBarAutoPaddingEnabled");
			xamlUserType224.AddMemberName("MenuItemContainerStyle");
			xamlUserType224.AddMemberName("MenuItemContainerStyleSelector");
			xamlUserType224.AddMemberName("MenuItemTemplate");
			xamlUserType224.AddMemberName("MenuItemTemplateSelector");
			xamlUserType224.AddMemberName("MenuItemsSource");
			xamlUserType224.AddMemberName("OverflowLabelMode");
			xamlUserType224.AddMemberName("PaneCustomContent");
			xamlUserType224.AddMemberName("PaneTitle");
			xamlUserType224.AddMemberName("PaneToggleButtonStyle");
			xamlUserType224.AddMemberName("SelectedItem");
			xamlUserType224.AddMemberName("SelectionFollowsFocus");
			xamlUserType224.AddMemberName("SettingsItem");
			xamlUserType224.AddMemberName("ShoulderNavigationEnabled");
			xamlUserType224.AddMemberName("TemplateSettings");
			result = xamlUserType224;
			break;
		}
		case 86:
		{
			XamlUserType xamlUserType223 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType223.StaticInitializer = StaticInitializer_86_NavigationViewPaneDisplayMode;
			xamlUserType223.AddEnumValue("Auto", NavigationViewPaneDisplayMode.Auto);
			xamlUserType223.AddEnumValue("Left", NavigationViewPaneDisplayMode.Left);
			xamlUserType223.AddEnumValue("Top", NavigationViewPaneDisplayMode.Top);
			xamlUserType223.AddEnumValue("LeftCompact", NavigationViewPaneDisplayMode.LeftCompact);
			xamlUserType223.AddEnumValue("LeftMinimal", NavigationViewPaneDisplayMode.LeftMinimal);
			result = xamlUserType223;
			break;
		}
		case 87:
		{
			XamlUserType xamlUserType222 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType222.StaticInitializer = StaticInitializer_87_NavigationViewBackButtonVisible;
			xamlUserType222.AddEnumValue("Collapsed", NavigationViewBackButtonVisible.Collapsed);
			xamlUserType222.AddEnumValue("Visible", NavigationViewBackButtonVisible.Visible);
			xamlUserType222.AddEnumValue("Auto", NavigationViewBackButtonVisible.Auto);
			result = xamlUserType222;
			break;
		}
		case 88:
		{
			XamlUserType xamlUserType221 = new XamlUserType(this, fullName, type, null);
			xamlUserType221.StaticInitializer = StaticInitializer_88_IList;
			xamlUserType221.CollectionAdd = VectorAdd_88_IList;
			xamlUserType221.SetIsReturnTypeStub();
			result = xamlUserType221;
			break;
		}
		case 89:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 90:
		{
			XamlUserType xamlUserType220 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType220.StaticInitializer = StaticInitializer_90_NavigationViewDisplayMode;
			xamlUserType220.AddEnumValue("Minimal", NavigationViewDisplayMode.Minimal);
			xamlUserType220.AddEnumValue("Compact", NavigationViewDisplayMode.Compact);
			xamlUserType220.AddEnumValue("Expanded", NavigationViewDisplayMode.Expanded);
			result = xamlUserType220;
			break;
		}
		case 91:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 92:
		{
			XamlUserType xamlUserType219 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType219.StaticInitializer = StaticInitializer_92_NavigationViewOverflowLabelMode;
			xamlUserType219.AddEnumValue("MoreLabel", NavigationViewOverflowLabelMode.MoreLabel);
			xamlUserType219.AddEnumValue("NoLabel", NavigationViewOverflowLabelMode.NoLabel);
			result = xamlUserType219;
			break;
		}
		case 93:
		{
			XamlUserType xamlUserType218 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType218.StaticInitializer = StaticInitializer_93_NavigationViewSelectionFollowsFocus;
			xamlUserType218.AddEnumValue("Disabled", NavigationViewSelectionFollowsFocus.Disabled);
			xamlUserType218.AddEnumValue("Enabled", NavigationViewSelectionFollowsFocus.Enabled);
			result = xamlUserType218;
			break;
		}
		case 94:
		{
			XamlUserType xamlUserType217 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType217.StaticInitializer = StaticInitializer_94_NavigationViewShoulderNavigationEnabled;
			xamlUserType217.AddEnumValue("WhenSelectionFollowsFocus", NavigationViewShoulderNavigationEnabled.WhenSelectionFollowsFocus);
			xamlUserType217.AddEnumValue("Always", NavigationViewShoulderNavigationEnabled.Always);
			xamlUserType217.AddEnumValue("Never", NavigationViewShoulderNavigationEnabled.Never);
			result = xamlUserType217;
			break;
		}
		case 95:
		{
			XamlUserType xamlUserType216 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType216.StaticInitializer = StaticInitializer_95_NavigationViewTemplateSettings;
			xamlUserType216.SetIsReturnTypeStub();
			result = xamlUserType216;
			break;
		}
		case 96:
		{
			XamlUserType xamlUserType215 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.ValueType"));
			xamlUserType215.StaticInitializer = StaticInitializer_96_CornerRadius;
			xamlUserType215.AddMemberName("TopLeft");
			xamlUserType215.AddMemberName("TopRight");
			xamlUserType215.AddMemberName("BottomRight");
			xamlUserType215.AddMemberName("BottomLeft");
			result = xamlUserType215;
			break;
		}
		case 97:
		{
			XamlUserType xamlUserType214 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItemBase"));
			xamlUserType214.Activator = Activate_97_NavigationViewItem;
			xamlUserType214.StaticInitializer = StaticInitializer_97_NavigationViewItem;
			xamlUserType214.AddMemberName("Icon");
			xamlUserType214.AddMemberName("CompactPaneLength");
			xamlUserType214.AddMemberName("HasUnrealizedChildren");
			xamlUserType214.AddMemberName("InfoBadge");
			xamlUserType214.AddMemberName("IsChildSelected");
			xamlUserType214.AddMemberName("IsExpanded");
			xamlUserType214.AddMemberName("MenuItems");
			xamlUserType214.AddMemberName("MenuItemsSource");
			xamlUserType214.AddMemberName("SelectsOnInvoked");
			result = xamlUserType214;
			break;
		}
		case 98:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 99:
		{
			XamlUserType xamlUserType213 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType213.StaticInitializer = StaticInitializer_99_InfoBadge;
			xamlUserType213.SetIsReturnTypeStub();
			result = xamlUserType213;
			break;
		}
		case 100:
		{
			XamlUserType xamlUserType212 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType212.Activator = Activate_100_PersonPicture;
			xamlUserType212.StaticInitializer = StaticInitializer_100_PersonPicture;
			xamlUserType212.AddMemberName("BadgeGlyph");
			xamlUserType212.AddMemberName("BadgeImageSource");
			xamlUserType212.AddMemberName("BadgeNumber");
			xamlUserType212.AddMemberName("BadgeText");
			xamlUserType212.AddMemberName("Contact");
			xamlUserType212.AddMemberName("DisplayName");
			xamlUserType212.AddMemberName("Initials");
			xamlUserType212.AddMemberName("IsGroup");
			xamlUserType212.AddMemberName("PreferSmallImage");
			xamlUserType212.AddMemberName("ProfilePicture");
			xamlUserType212.AddMemberName("TemplateSettings");
			result = xamlUserType212;
			break;
		}
		case 101:
		{
			XamlUserType xamlUserType211 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType211.StaticInitializer = StaticInitializer_101_Contact;
			xamlUserType211.SetIsReturnTypeStub();
			result = xamlUserType211;
			break;
		}
		case 102:
		{
			XamlUserType xamlUserType210 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType210.StaticInitializer = StaticInitializer_102_PersonPictureTemplateSettings;
			xamlUserType210.SetIsReturnTypeStub();
			result = xamlUserType210;
			break;
		}
		case 103:
		{
			XamlUserType xamlUserType209 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType209.Activator = Activate_103_MainWindow;
			xamlUserType209.StaticInitializer = StaticInitializer_103_MainWindow;
			xamlUserType209.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType209.AddMemberName("CurrentGlobalBackground");
			xamlUserType209.AddMemberName("IsAgreementShowing");
			xamlUserType209.AddMemberName("ShowWindowCommand");
			xamlUserType209.AddMemberName("ExitApplicationCommand");
			xamlUserType209.AddMemberName("ShowTrayMenuCommand");
			xamlUserType209.SetIsLocalType();
			result = xamlUserType209;
			break;
		}
		case 104:
		{
			XamlUserType xamlUserType208 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType208.StaticInitializer = StaticInitializer_104_BackgroundRenderResult;
			xamlUserType208.SetIsReturnTypeStub();
			xamlUserType208.SetIsLocalType();
			result = xamlUserType208;
			break;
		}
		case 105:
		{
			XamlUserType xamlUserType207 = new XamlUserType(this, fullName, type, null);
			xamlUserType207.StaticInitializer = StaticInitializer_105_IRelayCommand;
			xamlUserType207.SetIsReturnTypeStub();
			result = xamlUserType207;
			break;
		}
		case 106:
		{
			XamlUserType xamlUserType206 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentControl"));
			xamlUserType206.Activator = Activate_106_ItemRarityBackground;
			xamlUserType206.StaticInitializer = StaticInitializer_106_ItemRarityBackground;
			xamlUserType206.AddMemberName("Rarity");
			xamlUserType206.AddMemberName("BackgroundImageSource");
			xamlUserType206.AddMemberName("FallbackBrush");
			xamlUserType206.SetIsLocalType();
			result = xamlUserType206;
			break;
		}
		case 107:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 108:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 109:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 110:
		{
			XamlUserType xamlUserType205 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Media.SystemBackdrop"));
			xamlUserType205.Activator = Activate_110_InputActiveDesktopAcrylicBackdrop;
			xamlUserType205.StaticInitializer = StaticInitializer_110_InputActiveDesktopAcrylicBackdrop;
			xamlUserType205.SetIsLocalType();
			result = xamlUserType205;
			break;
		}
		case 111:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 112:
		{
			XamlUserType xamlUserType204 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Flyout"));
			xamlUserType204.StaticInitializer = StaticInitializer_112_TrayContextMenu;
			xamlUserType204.SetIsLocalType();
			result = xamlUserType204;
			break;
		}
		case 113:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 114:
		{
			XamlUserType xamlUserType203 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType203.Activator = Activate_114_CloudPasswordInput;
			xamlUserType203.StaticInitializer = StaticInitializer_114_CloudPasswordInput;
			xamlUserType203.AddMemberName("Label");
			xamlUserType203.AddMemberName("PlaceholderText");
			xamlUserType203.AddMemberName("Password");
			xamlUserType203.SetIsLocalType();
			result = xamlUserType203;
			break;
		}
		case 115:
		{
			XamlUserType xamlUserType202 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType202.Activator = Activate_115_RemoteImage;
			xamlUserType202.StaticInitializer = StaticInitializer_115_RemoteImage;
			xamlUserType202.AddMemberName("Source");
			xamlUserType202.SetIsLocalType();
			result = xamlUserType202;
			break;
		}
		case 116:
		{
			XamlUserType xamlUserType201 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType201.Activator = Activate_116_AvatarCard;
			xamlUserType201.StaticInitializer = StaticInitializer_116_AvatarCard;
			xamlUserType201.AddMemberName("AvatarId");
			xamlUserType201.AddMemberName("IconUrl");
			xamlUserType201.AddMemberName("Level");
			xamlUserType201.AddMemberName("Rarity");
			xamlUserType201.AddMemberName("CharacterName");
			xamlUserType201.AddMemberName("Caption");
			xamlUserType201.AddMemberName("CardWidth");
			xamlUserType201.SetIsLocalType();
			result = xamlUserType201;
			break;
		}
		case 117:
		{
			XamlUserType xamlUserType200 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.FrameworkElement"));
			xamlUserType200.Activator = Activate_117_ItemsRepeater;
			xamlUserType200.StaticInitializer = StaticInitializer_117_ItemsRepeater;
			xamlUserType200.SetContentPropertyName("Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemTemplate");
			xamlUserType200.AddMemberName("ItemTemplate");
			xamlUserType200.AddMemberName("ItemsSource");
			xamlUserType200.AddMemberName("Layout");
			xamlUserType200.AddMemberName("Background");
			xamlUserType200.AddMemberName("HorizontalCacheLength");
			xamlUserType200.AddMemberName("ItemTransitionProvider");
			xamlUserType200.AddMemberName("ItemsSourceView");
			xamlUserType200.AddMemberName("VerticalCacheLength");
			result = xamlUserType200;
			break;
		}
		case 118:
		{
			XamlUserType xamlUserType199 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType199.StaticInitializer = StaticInitializer_118_Layout;
			xamlUserType199.AddMemberName("IndexBasedLayoutOrientation");
			result = xamlUserType199;
			break;
		}
		case 119:
		{
			XamlUserType xamlUserType198 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType198.StaticInitializer = StaticInitializer_119_ItemCollectionTransitionProvider;
			xamlUserType198.SetIsReturnTypeStub();
			result = xamlUserType198;
			break;
		}
		case 120:
		{
			XamlUserType xamlUserType197 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType197.StaticInitializer = StaticInitializer_120_ItemsSourceView;
			xamlUserType197.SetIsReturnTypeStub();
			result = xamlUserType197;
			break;
		}
		case 121:
		{
			XamlUserType xamlUserType196 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.VirtualizingLayout"));
			xamlUserType196.Activator = Activate_121_StackLayout;
			xamlUserType196.StaticInitializer = StaticInitializer_121_StackLayout;
			xamlUserType196.AddMemberName("Spacing");
			xamlUserType196.AddMemberName("Orientation");
			result = xamlUserType196;
			break;
		}
		case 122:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Layout"))
			{
				Activator = Activate_122_VirtualizingLayout,
				StaticInitializer = StaticInitializer_122_VirtualizingLayout
			};
			break;
		case 123:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 124:
		{
			XamlUserType xamlUserType195 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType195.StaticInitializer = StaticInitializer_124_IndexBasedLayoutOrientation;
			xamlUserType195.AddEnumValue("None", IndexBasedLayoutOrientation.None);
			xamlUserType195.AddEnumValue("TopToBottom", IndexBasedLayoutOrientation.TopToBottom);
			xamlUserType195.AddEnumValue("LeftToRight", IndexBasedLayoutOrientation.LeftToRight);
			result = xamlUserType195;
			break;
		}
		case 125:
		{
			XamlUserType xamlUserType194 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.VirtualizingLayout"));
			xamlUserType194.Activator = Activate_125_UniformGridLayout;
			xamlUserType194.StaticInitializer = StaticInitializer_125_UniformGridLayout;
			xamlUserType194.AddMemberName("ItemsStretch");
			xamlUserType194.AddMemberName("MinColumnSpacing");
			xamlUserType194.AddMemberName("MinItemHeight");
			xamlUserType194.AddMemberName("MinItemWidth");
			xamlUserType194.AddMemberName("MinRowSpacing");
			xamlUserType194.AddMemberName("ItemsJustification");
			xamlUserType194.AddMemberName("MaximumRowsOrColumns");
			xamlUserType194.AddMemberName("Orientation");
			result = xamlUserType194;
			break;
		}
		case 126:
		{
			XamlUserType xamlUserType193 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType193.StaticInitializer = StaticInitializer_126_UniformGridLayoutItemsStretch;
			xamlUserType193.AddEnumValue("None", UniformGridLayoutItemsStretch.None);
			xamlUserType193.AddEnumValue("Fill", UniformGridLayoutItemsStretch.Fill);
			xamlUserType193.AddEnumValue("Uniform", UniformGridLayoutItemsStretch.Uniform);
			result = xamlUserType193;
			break;
		}
		case 127:
		{
			XamlUserType xamlUserType192 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType192.StaticInitializer = StaticInitializer_127_UniformGridLayoutItemsJustification;
			xamlUserType192.AddEnumValue("Start", UniformGridLayoutItemsJustification.Start);
			xamlUserType192.AddEnumValue("Center", UniformGridLayoutItemsJustification.Center);
			xamlUserType192.AddEnumValue("End", UniformGridLayoutItemsJustification.End);
			xamlUserType192.AddEnumValue("SpaceAround", UniformGridLayoutItemsJustification.SpaceAround);
			xamlUserType192.AddEnumValue("SpaceBetween", UniformGridLayoutItemsJustification.SpaceBetween);
			xamlUserType192.AddEnumValue("SpaceEvenly", UniformGridLayoutItemsJustification.SpaceEvenly);
			result = xamlUserType192;
			break;
		}
		case 128:
		{
			XamlUserType xamlUserType191 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType191.Activator = Activate_128_SpiralAbyssPanel;
			xamlUserType191.StaticInitializer = StaticInitializer_128_SpiralAbyssPanel;
			xamlUserType191.AddMemberName("Display");
			xamlUserType191.AddMemberName("KpiCards");
			xamlUserType191.AddMemberName("Floors");
			xamlUserType191.AddMemberName("RankSections");
			xamlUserType191.AddMemberName("ShowContent");
			xamlUserType191.AddMemberName("ShowEmpty");
			xamlUserType191.AddMemberName("ShowLocked");
			xamlUserType191.AddMemberName("ShowError");
			xamlUserType191.AddMemberName("ShowRanks");
			xamlUserType191.AddMemberName("ShowSkippedFloor");
			xamlUserType191.AddMemberName("SkippedFloorText");
			xamlUserType191.AddMemberName("EmptyText");
			xamlUserType191.AddMemberName("LockedText");
			xamlUserType191.AddMemberName("ErrorText");
			xamlUserType191.AddMemberName("Region");
			xamlUserType191.SetIsLocalType();
			result = xamlUserType191;
			break;
		}
		case 129:
		{
			XamlUserType xamlUserType190 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType190.StaticInitializer = StaticInitializer_129_SpiralAbyssDisplay;
			xamlUserType190.SetIsReturnTypeStub();
			xamlUserType190.SetIsLocalType();
			result = xamlUserType190;
			break;
		}
		case 130:
		{
			XamlUserType xamlUserType189 = new XamlUserType(this, fullName, type, null);
			xamlUserType189.StaticInitializer = StaticInitializer_130_IReadOnlyList;
			xamlUserType189.SetIsReturnTypeStub();
			result = xamlUserType189;
			break;
		}
		case 131:
		{
			XamlUserType xamlUserType188 = new XamlUserType(this, fullName, type, null);
			xamlUserType188.StaticInitializer = StaticInitializer_131_IReadOnlyList;
			xamlUserType188.SetIsReturnTypeStub();
			result = xamlUserType188;
			break;
		}
		case 132:
		{
			XamlUserType xamlUserType187 = new XamlUserType(this, fullName, type, null);
			xamlUserType187.StaticInitializer = StaticInitializer_132_IReadOnlyList;
			xamlUserType187.SetIsReturnTypeStub();
			result = xamlUserType187;
			break;
		}
		case 133:
		{
			XamlUserType xamlUserType186 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType186.Activator = Activate_133_StygianPanel;
			xamlUserType186.StaticInitializer = StaticInitializer_133_StygianPanel;
			xamlUserType186.AddMemberName("Display");
			xamlUserType186.AddMemberName("Region");
			xamlUserType186.AddMemberName("Mode");
			xamlUserType186.AddMemberName("IsSoloSelected");
			xamlUserType186.AddMemberName("IsCoopSelected");
			xamlUserType186.AddMemberName("ShowNoCoopHint");
			xamlUserType186.AddMemberName("ShowModeEmpty");
			xamlUserType186.SetIsLocalType();
			result = xamlUserType186;
			break;
		}
		case 134:
		{
			XamlUserType xamlUserType185 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType185.StaticInitializer = StaticInitializer_134_HardChallengeDisplay;
			xamlUserType185.SetIsReturnTypeStub();
			xamlUserType185.SetIsLocalType();
			result = xamlUserType185;
			break;
		}
		case 135:
		{
			XamlUserType xamlUserType184 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType184.StaticInitializer = StaticInitializer_135_StygianMode;
			xamlUserType184.SetIsReturnTypeStub();
			xamlUserType184.SetIsLocalType();
			result = xamlUserType184;
			break;
		}
		case 136:
		{
			XamlUserType xamlUserType183 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType183.Activator = Activate_136_TheaterPanel;
			xamlUserType183.StaticInitializer = StaticInitializer_136_TheaterPanel;
			xamlUserType183.AddMemberName("Display");
			xamlUserType183.AddMemberName("Region");
			xamlUserType183.SetIsLocalType();
			result = xamlUserType183;
			break;
		}
		case 137:
		{
			XamlUserType xamlUserType182 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType182.StaticInitializer = StaticInitializer_137_RoleCombatDisplay;
			xamlUserType182.SetIsReturnTypeStub();
			xamlUserType182.SetIsLocalType();
			result = xamlUserType182;
			break;
		}
		case 138:
		{
			XamlUserType xamlUserType181 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType181.Activator = Activate_138_GameAnnouncementBanner;
			xamlUserType181.StaticInitializer = StaticInitializer_138_GameAnnouncementBanner;
			xamlUserType181.AddMemberName("BannerUrl");
			xamlUserType181.SetIsLocalType();
			result = xamlUserType181;
			break;
		}
		case 139:
		{
			XamlUserType xamlUserType180 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType180.Activator = Activate_139_GameRoleSelector;
			xamlUserType180.StaticInitializer = StaticInitializer_139_GameRoleSelector;
			xamlUserType180.AddMemberName("Scope");
			xamlUserType180.SetIsLocalType();
			result = xamlUserType180;
			break;
		}
		case 140:
		{
			XamlUserType xamlUserType179 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType179.StaticInitializer = StaticInitializer_140_GameRoleScope;
			xamlUserType179.SetIsReturnTypeStub();
			xamlUserType179.SetIsLocalType();
			result = xamlUserType179;
			break;
		}
		case 141:
		{
			XamlUserType xamlUserType178 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType178.Activator = Activate_141_GenshinHDRSettingPanel;
			xamlUserType178.StaticInitializer = StaticInitializer_141_GenshinHDRSettingPanel;
			xamlUserType178.AddMemberName("HDRNotSupported");
			xamlUserType178.AddMemberName("HDRNotEnabled");
			xamlUserType178.AddMemberName("HDREnabled");
			xamlUserType178.AddMemberName("SystemHDRStatusText");
			xamlUserType178.AddMemberName("DisplayColorSpace");
			xamlUserType178.AddMemberName("DisplayMaxLuminance");
			xamlUserType178.AddMemberName("DisplayFullFrameLuminance");
			xamlUserType178.AddMemberName("DisplaySdrWhiteLevel");
			xamlUserType178.AddMemberName("DisplayInfomation");
			xamlUserType178.AddMemberName("MaxLuminance");
			xamlUserType178.AddMemberName("SceneLuminance");
			xamlUserType178.AddMemberName("UILuminance");
			xamlUserType178.AddMemberName("IsGenshinHDRForceEnabled");
			xamlUserType178.AddMemberName("ResetCommand");
			xamlUserType178.AddMemberName("AutoAdjustCommand");
			xamlUserType178.SetIsLocalType();
			result = xamlUserType178;
			break;
		}
		case 142:
		{
			XamlUserType xamlUserType177 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType177.Activator = Activate_142_WindowModeEnumToBooleanConverter;
			xamlUserType177.StaticInitializer = StaticInitializer_142_WindowModeEnumToBooleanConverter;
			xamlUserType177.SetIsLocalType();
			result = xamlUserType177;
			break;
		}
		case 143:
		{
			XamlUserType xamlUserType176 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType176.Activator = Activate_143_LaunchConfigurationPanel;
			xamlUserType176.StaticInitializer = StaticInitializer_143_LaunchConfigurationPanel;
			xamlUserType176.AddMemberName("ViewModel");
			xamlUserType176.SetIsLocalType();
			result = xamlUserType176;
			break;
		}
		case 144:
		{
			XamlUserType xamlUserType175 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType175.StaticInitializer = StaticInitializer_144_LaunchConfigurationViewModel;
			xamlUserType175.SetIsReturnTypeStub();
			xamlUserType175.SetIsLocalType();
			result = xamlUserType175;
			break;
		}
		case 145:
		{
			XamlUserType xamlUserType174 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType174.Activator = Activate_145_MiyousheImageConverter;
			xamlUserType174.StaticInitializer = StaticInitializer_145_MiyousheImageConverter;
			xamlUserType174.SetIsLocalType();
			result = xamlUserType174;
			break;
		}
		case 146:
		{
			XamlUserType xamlUserType173 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Primitives.RangeBase"));
			xamlUserType173.Activator = Activate_146_ProgressBar;
			xamlUserType173.StaticInitializer = StaticInitializer_146_ProgressBar;
			xamlUserType173.AddMemberName("IsIndeterminate");
			xamlUserType173.AddMemberName("ShowError");
			xamlUserType173.AddMemberName("ShowPaused");
			xamlUserType173.AddMemberName("TemplateSettings");
			result = xamlUserType173;
			break;
		}
		case 147:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 148:
		{
			XamlUserType xamlUserType172 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType172.StaticInitializer = StaticInitializer_148_ProgressBarTemplateSettings;
			xamlUserType172.SetIsReturnTypeStub();
			result = xamlUserType172;
			break;
		}
		case 149:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 150:
		{
			XamlUserType xamlUserType171 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType171.Activator = Activate_150_MiyousheShopView;
			xamlUserType171.StaticInitializer = StaticInitializer_150_MiyousheShopView;
			xamlUserType171.SetIsLocalType();
			result = xamlUserType171;
			break;
		}
		case 151:
		{
			XamlUserType xamlUserType170 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType170.Activator = Activate_151_QuickFpsConfigurationPanel;
			xamlUserType170.StaticInitializer = StaticInitializer_151_QuickFpsConfigurationPanel;
			xamlUserType170.AddMemberName("ViewModel");
			xamlUserType170.SetIsLocalType();
			result = xamlUserType170;
			break;
		}
		case 152:
		{
			XamlUserType xamlUserType169 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType169.StaticInitializer = StaticInitializer_152_QuickFpsConfigurationViewModel;
			xamlUserType169.SetIsReturnTypeStub();
			xamlUserType169.SetIsLocalType();
			result = xamlUserType169;
			break;
		}
		case 153:
		{
			XamlUserType xamlUserType168 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType168.Activator = Activate_153_ProgressRing;
			xamlUserType168.StaticInitializer = StaticInitializer_153_ProgressRing;
			xamlUserType168.AddMemberName("IsActive");
			xamlUserType168.AddMemberName("IsIndeterminate");
			xamlUserType168.AddMemberName("Maximum");
			xamlUserType168.AddMemberName("Minimum");
			xamlUserType168.AddMemberName("TemplateSettings");
			xamlUserType168.AddMemberName("Value");
			result = xamlUserType168;
			break;
		}
		case 154:
		{
			XamlUserType xamlUserType167 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType167.StaticInitializer = StaticInitializer_154_ProgressRingTemplateSettings;
			xamlUserType167.SetIsReturnTypeStub();
			result = xamlUserType167;
			break;
		}
		case 155:
		{
			XamlUserType xamlUserType166 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
			xamlUserType166.Activator = Activate_155_GachaDialog;
			xamlUserType166.StaticInitializer = StaticInitializer_155_GachaDialog;
			xamlUserType166.AddMemberName("ViewModel");
			xamlUserType166.SetIsLocalType();
			result = xamlUserType166;
			break;
		}
		case 156:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 157:
		{
			XamlUserType xamlUserType165 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableRecipient"));
			xamlUserType165.StaticInitializer = StaticInitializer_157_GachaViewModel;
			xamlUserType165.SetIsReturnTypeStub();
			xamlUserType165.SetIsLocalType();
			result = xamlUserType165;
			break;
		}
		case 158:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"))
			{
				StaticInitializer = StaticInitializer_158_ObservableRecipient
			};
			break;
		case 159:
		{
			XamlUserType xamlUserType164 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
			xamlUserType164.Activator = Activate_159_MobileCaptchaDialog;
			xamlUserType164.StaticInitializer = StaticInitializer_159_MobileCaptchaDialog;
			xamlUserType164.AddMemberName("Mobile");
			xamlUserType164.AddMemberName("Captcha");
			xamlUserType164.AddMemberName("ActionType");
			xamlUserType164.AddMemberName("Aigis");
			xamlUserType164.SetIsLocalType();
			result = xamlUserType164;
			break;
		}
		case 160:
		{
			XamlUserType xamlUserType163 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
			xamlUserType163.Activator = Activate_160_OverseaEmailVerificationDialog;
			xamlUserType163.StaticInitializer = StaticInitializer_160_OverseaEmailVerificationDialog;
			xamlUserType163.AddMemberName("Aigis");
			xamlUserType163.SetIsLocalType();
			result = xamlUserType163;
			break;
		}
		case 161:
		{
			XamlUserType xamlUserType162 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ContentDialog"));
			xamlUserType162.Activator = Activate_161_OverseaPasswordLoginDialog;
			xamlUserType162.StaticInitializer = StaticInitializer_161_OverseaPasswordLoginDialog;
			xamlUserType162.AddMemberName("Account");
			xamlUserType162.AddMemberName("Password");
			xamlUserType162.AddMemberName("Aigis");
			xamlUserType162.AddMemberName("Verify");
			xamlUserType162.SetIsLocalType();
			result = xamlUserType162;
			break;
		}
		case 162:
		{
			XamlUserType xamlUserType161 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType161.Activator = Activate_162_AboutPage;
			xamlUserType161.StaticInitializer = StaticInitializer_162_AboutPage;
			xamlUserType161.SetIsLocalType();
			result = xamlUserType161;
			break;
		}
		case 163:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 164:
		{
			XamlUserType xamlUserType160 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType160.Activator = Activate_164_NullToOpacityConverter;
			xamlUserType160.StaticInitializer = StaticInitializer_164_NullToOpacityConverter;
			xamlUserType160.SetIsLocalType();
			result = xamlUserType160;
			break;
		}
		case 165:
		{
			XamlUserType xamlUserType159 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType159.Activator = Activate_165_DictionarySafeConverter;
			xamlUserType159.StaticInitializer = StaticInitializer_165_DictionarySafeConverter;
			xamlUserType159.SetIsLocalType();
			result = xamlUserType159;
			break;
		}
		case 166:
		{
			XamlUserType xamlUserType158 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType158.Activator = Activate_166_EmptyCountToVisibilityConverter;
			xamlUserType158.StaticInitializer = StaticInitializer_166_EmptyCountToVisibilityConverter;
			xamlUserType158.SetIsLocalType();
			result = xamlUserType158;
			break;
		}
		case 167:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 168:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 169:
		{
			XamlUserType xamlUserType157 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType157.Activator = Activate_169_AccountPage;
			xamlUserType157.StaticInitializer = StaticInitializer_169_AccountPage;
			xamlUserType157.AddMemberName("ViewModel");
			xamlUserType157.AddMemberName("ControlPanelViewModel");
			xamlUserType157.SetIsLocalType();
			result = xamlUserType157;
			break;
		}
		case 170:
		{
			XamlUserType xamlUserType156 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableRecipient"));
			xamlUserType156.StaticInitializer = StaticInitializer_170_AccountViewModel;
			xamlUserType156.SetIsReturnTypeStub();
			xamlUserType156.SetIsLocalType();
			result = xamlUserType156;
			break;
		}
		case 171:
		{
			XamlUserType xamlUserType155 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType155.StaticInitializer = StaticInitializer_171_ControlPanelViewModel;
			xamlUserType155.SetIsReturnTypeStub();
			xamlUserType155.SetIsLocalType();
			result = xamlUserType155;
			break;
		}
		case 172:
		{
			XamlUserType xamlUserType154 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType154.Activator = Activate_172_AdvancedServerSwitchPage;
			xamlUserType154.StaticInitializer = StaticInitializer_172_AdvancedServerSwitchPage;
			xamlUserType154.SetIsLocalType();
			result = xamlUserType154;
			break;
		}
		case 173:
		{
			XamlUserType xamlUserType153 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType153.Activator = Activate_173_AgreementPage;
			xamlUserType153.StaticInitializer = StaticInitializer_173_AgreementPage;
			xamlUserType153.AddMemberName("ViewModel");
			xamlUserType153.SetIsLocalType();
			result = xamlUserType153;
			break;
		}
		case 174:
		{
			XamlUserType xamlUserType152 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType152.StaticInitializer = StaticInitializer_174_AgreementViewModel;
			xamlUserType152.SetIsReturnTypeStub();
			xamlUserType152.SetIsLocalType();
			result = xamlUserType152;
			break;
		}
		case 175:
		{
			XamlUserType xamlUserType151 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.FrameworkElement"));
			xamlUserType151.Activator = Activate_175_WebView2;
			xamlUserType151.StaticInitializer = StaticInitializer_175_WebView2;
			xamlUserType151.AddMemberName("CanGoBack");
			xamlUserType151.AddMemberName("CanGoForward");
			xamlUserType151.AddMemberName("CoreWebView2");
			xamlUserType151.AddMemberName("DefaultBackgroundColor");
			xamlUserType151.AddMemberName("Source");
			result = xamlUserType151;
			break;
		}
		case 176:
		{
			XamlUserType xamlUserType150 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType150.StaticInitializer = StaticInitializer_176_CoreWebView2;
			xamlUserType150.SetIsReturnTypeStub();
			result = xamlUserType150;
			break;
		}
		case 177:
		{
			XamlUserType xamlUserType149 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType149.StaticInitializer = StaticInitializer_177_Uri;
			xamlUserType149.SetIsReturnTypeStub();
			result = xamlUserType149;
			break;
		}
		case 178:
		{
			XamlUserType xamlUserType148 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType148.Activator = Activate_178_AnnouncementPage;
			xamlUserType148.StaticInitializer = StaticInitializer_178_AnnouncementPage;
			xamlUserType148.SetIsLocalType();
			result = xamlUserType148;
			break;
		}
		case 179:
		{
			XamlUserType xamlUserType147 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType147.Activator = Activate_179_ControlPanelPage;
			xamlUserType147.StaticInitializer = StaticInitializer_179_ControlPanelPage;
			xamlUserType147.AddMemberName("ViewModel");
			xamlUserType147.AddMemberName("MainViewModel");
			xamlUserType147.SetIsLocalType();
			result = xamlUserType147;
			break;
		}
		case 180:
		{
			XamlUserType xamlUserType146 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableRecipient"));
			xamlUserType146.StaticInitializer = StaticInitializer_180_MainViewModel;
			xamlUserType146.SetIsReturnTypeStub();
			xamlUserType146.SetIsLocalType();
			result = xamlUserType146;
			break;
		}
		case 181:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 182:
		{
			XamlUserType xamlUserType145 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType145.Activator = Activate_182_CycleChallengePage;
			xamlUserType145.StaticInitializer = StaticInitializer_182_CycleChallengePage;
			xamlUserType145.AddMemberName("ViewModel");
			xamlUserType145.SetIsLocalType();
			result = xamlUserType145;
			break;
		}
		case 183:
		{
			XamlUserType xamlUserType144 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType144.StaticInitializer = StaticInitializer_183_CycleChallengeViewModel;
			xamlUserType144.SetIsReturnTypeStub();
			xamlUserType144.SetIsLocalType();
			result = xamlUserType144;
			break;
		}
		case 184:
		{
			XamlUserType xamlUserType143 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType143.Activator = Activate_184_BooleanToVisibilityConverter;
			xamlUserType143.StaticInitializer = StaticInitializer_184_BooleanToVisibilityConverter;
			xamlUserType143.SetIsLocalType();
			result = xamlUserType143;
			break;
		}
		case 185:
		{
			XamlUserType xamlUserType142 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType142.Activator = Activate_185_DataCenterBrushConverter;
			xamlUserType142.StaticInitializer = StaticInitializer_185_DataCenterBrushConverter;
			xamlUserType142.SetIsLocalType();
			result = xamlUserType142;
			break;
		}
		case 186:
		{
			XamlUserType xamlUserType141 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType141.Activator = Activate_186_InverseBoolConverter;
			xamlUserType141.StaticInitializer = StaticInitializer_186_InverseBoolConverter;
			xamlUserType141.SetIsLocalType();
			result = xamlUserType141;
			break;
		}
		case 187:
		{
			XamlUserType xamlUserType140 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType140.Activator = Activate_187_DataPage;
			xamlUserType140.StaticInitializer = StaticInitializer_187_DataPage;
			xamlUserType140.AddMemberName("ViewModel");
			xamlUserType140.SetIsLocalType();
			result = xamlUserType140;
			break;
		}
		case 188:
		{
			XamlUserType xamlUserType139 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType139.StaticInitializer = StaticInitializer_188_DataViewModel;
			xamlUserType139.SetIsReturnTypeStub();
			xamlUserType139.SetIsLocalType();
			result = xamlUserType139;
			break;
		}
		case 189:
		{
			XamlUserType xamlUserType138 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType138.Activator = Activate_189_EasterEggPage;
			xamlUserType138.StaticInitializer = StaticInitializer_189_EasterEggPage;
			xamlUserType138.AddMemberName("AppTitleBarElement");
			xamlUserType138.SetIsLocalType();
			result = xamlUserType138;
			break;
		}
		case 190:
		{
			XamlUserType xamlUserType137 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType137.Activator = Activate_190_GameAnnouncementContentPage;
			xamlUserType137.StaticInitializer = StaticInitializer_190_GameAnnouncementContentPage;
			xamlUserType137.SetIsLocalType();
			result = xamlUserType137;
			break;
		}
		case 191:
		{
			XamlUserType xamlUserType136 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType136.Activator = Activate_191_GameAnnouncementListPage;
			xamlUserType136.StaticInitializer = StaticInitializer_191_GameAnnouncementListPage;
			xamlUserType136.AddMemberName("ViewModel");
			xamlUserType136.SetIsLocalType();
			result = xamlUserType136;
			break;
		}
		case 192:
		{
			XamlUserType xamlUserType135 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType135.StaticInitializer = StaticInitializer_192_GameAnnouncementViewModel;
			xamlUserType135.SetIsReturnTypeStub();
			xamlUserType135.SetIsLocalType();
			result = xamlUserType135;
			break;
		}
		case 193:
		{
			XamlUserType xamlUserType134 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType134.Activator = Activate_193_StringToInitialConverter;
			xamlUserType134.StaticInitializer = StaticInitializer_193_StringToInitialConverter;
			xamlUserType134.SetIsLocalType();
			result = xamlUserType134;
			break;
		}
		case 194:
		{
			XamlUserType xamlUserType133 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType133.Activator = Activate_194_GameSettingsPage;
			xamlUserType133.StaticInitializer = StaticInitializer_194_GameSettingsPage;
			xamlUserType133.SetIsLocalType();
			result = xamlUserType133;
			break;
		}
		case 195:
		{
			XamlUserType xamlUserType132 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType132.Activator = Activate_195_TreeView;
			xamlUserType132.StaticInitializer = StaticInitializer_195_TreeView;
			xamlUserType132.AddMemberName("SelectionMode");
			xamlUserType132.AddMemberName("CanReorderItems");
			xamlUserType132.AddMemberName("CanDragItems");
			xamlUserType132.AddMemberName("ItemTemplate");
			xamlUserType132.AddMemberName("ItemContainerStyle");
			xamlUserType132.AddMemberName("ItemContainerStyleSelector");
			xamlUserType132.AddMemberName("ItemContainerTransitions");
			xamlUserType132.AddMemberName("ItemTemplateSelector");
			xamlUserType132.AddMemberName("ItemsSource");
			xamlUserType132.AddMemberName("RootNodes");
			xamlUserType132.AddMemberName("SelectedItem");
			xamlUserType132.AddMemberName("SelectedItems");
			xamlUserType132.AddMemberName("SelectedNode");
			xamlUserType132.AddMemberName("SelectedNodes");
			result = xamlUserType132;
			break;
		}
		case 196:
		{
			XamlUserType xamlUserType131 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType131.StaticInitializer = StaticInitializer_196_TreeViewSelectionMode;
			xamlUserType131.AddEnumValue("None", TreeViewSelectionMode.None);
			xamlUserType131.AddEnumValue("Single", TreeViewSelectionMode.Single);
			xamlUserType131.AddEnumValue("Multiple", TreeViewSelectionMode.Multiple);
			result = xamlUserType131;
			break;
		}
		case 197:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 198:
		{
			XamlUserType xamlUserType130 = new XamlUserType(this, fullName, type, null);
			xamlUserType130.StaticInitializer = StaticInitializer_198_IList;
			xamlUserType130.CollectionAdd = VectorAdd_198_IList;
			xamlUserType130.SetIsReturnTypeStub();
			result = xamlUserType130;
			break;
		}
		case 199:
		{
			XamlUserType xamlUserType129 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.DependencyObject"));
			xamlUserType129.Activator = Activate_199_TreeViewNode;
			xamlUserType129.StaticInitializer = StaticInitializer_199_TreeViewNode;
			xamlUserType129.AddMemberName("Children");
			xamlUserType129.AddMemberName("Content");
			xamlUserType129.AddMemberName("Depth");
			xamlUserType129.AddMemberName("HasChildren");
			xamlUserType129.AddMemberName("HasUnrealizedChildren");
			xamlUserType129.AddMemberName("IsExpanded");
			xamlUserType129.AddMemberName("Parent");
			xamlUserType129.SetIsBindable();
			result = xamlUserType129;
			break;
		}
		case 200:
		{
			XamlUserType xamlUserType128 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType128.Activator = Activate_200_HelpPage;
			xamlUserType128.StaticInitializer = StaticInitializer_200_HelpPage;
			xamlUserType128.AddMemberName("ViewModel");
			xamlUserType128.SetIsLocalType();
			result = xamlUserType128;
			break;
		}
		case 201:
		{
			XamlUserType xamlUserType127 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType127.StaticInitializer = StaticInitializer_201_HelpViewModel;
			xamlUserType127.SetIsReturnTypeStub();
			xamlUserType127.SetIsLocalType();
			result = xamlUserType127;
			break;
		}
		case 202:
		{
			XamlUserType xamlUserType126 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType126.Activator = Activate_202_HiddenPage;
			xamlUserType126.StaticInitializer = StaticInitializer_202_HiddenPage;
			xamlUserType126.SetIsLocalType();
			result = xamlUserType126;
			break;
		}
		case 203:
		{
			XamlUserType xamlUserType125 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType125.Activator = Activate_203_StringToImageSourceConverter;
			xamlUserType125.StaticInitializer = StaticInitializer_203_StringToImageSourceConverter;
			xamlUserType125.SetIsLocalType();
			result = xamlUserType125;
			break;
		}
		case 204:
		{
			XamlUserType xamlUserType124 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType124.Activator = Activate_204_LanguageSelectionPage;
			xamlUserType124.StaticInitializer = StaticInitializer_204_LanguageSelectionPage;
			xamlUserType124.AddMemberName("ViewModel");
			xamlUserType124.SetIsLocalType();
			result = xamlUserType124;
			break;
		}
		case 205:
		{
			XamlUserType xamlUserType123 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType123.StaticInitializer = StaticInitializer_205_LanguageSelectionViewModel;
			xamlUserType123.SetIsReturnTypeStub();
			xamlUserType123.SetIsLocalType();
			result = xamlUserType123;
			break;
		}
		case 206:
		{
			XamlUserType xamlUserType122 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType122.Activator = Activate_206_MainPage;
			xamlUserType122.StaticInitializer = StaticInitializer_206_MainPage;
			xamlUserType122.AddMemberName("ViewModel");
			xamlUserType122.AddMemberName("OpenLinkCommand");
			xamlUserType122.SetIsLocalType();
			result = xamlUserType122;
			break;
		}
		case 207:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 208:
		{
			XamlUserType xamlUserType121 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType121.Activator = Activate_208_MapPage;
			xamlUserType121.StaticInitializer = StaticInitializer_208_MapPage;
			xamlUserType121.SetIsLocalType();
			result = xamlUserType121;
			break;
		}
		case 209:
		{
			XamlUserType xamlUserType120 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType120.Activator = Activate_209_OtherPage;
			xamlUserType120.StaticInitializer = StaticInitializer_209_OtherPage;
			xamlUserType120.AddMemberName("ViewModel");
			xamlUserType120.SetIsLocalType();
			result = xamlUserType120;
			break;
		}
		case 210:
		{
			XamlUserType xamlUserType119 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType119.StaticInitializer = StaticInitializer_210_OtherViewModel;
			xamlUserType119.SetIsReturnTypeStub();
			xamlUserType119.SetIsLocalType();
			result = xamlUserType119;
			break;
		}
		case 211:
		{
			XamlUserType xamlUserType118 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.DataTemplateSelector"));
			xamlUserType118.Activator = Activate_211_PluginConfigTemplateSelector;
			xamlUserType118.StaticInitializer = StaticInitializer_211_PluginConfigTemplateSelector;
			xamlUserType118.AddMemberName("BooleanTemplate");
			xamlUserType118.AddMemberName("NumberTemplate");
			xamlUserType118.AddMemberName("TextTemplate");
			xamlUserType118.AddMemberName("ChoiceTemplate");
			xamlUserType118.SetIsLocalType();
			result = xamlUserType118;
			break;
		}
		case 212:
		{
			XamlUserType xamlUserType117 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType117.Activator = Activate_212_PluginConfigPage;
			xamlUserType117.StaticInitializer = StaticInitializer_212_PluginConfigPage;
			xamlUserType117.SetIsLocalType();
			result = xamlUserType117;
			break;
		}
		case 213:
		{
			XamlUserType xamlUserType116 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType116.Activator = Activate_213_BoolInverter;
			xamlUserType116.StaticInitializer = StaticInitializer_213_BoolInverter;
			xamlUserType116.SetIsLocalType();
			result = xamlUserType116;
			break;
		}
		case 214:
		{
			XamlUserType xamlUserType115 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType115.Activator = Activate_214_PluginPage;
			xamlUserType115.StaticInitializer = StaticInitializer_214_PluginPage;
			xamlUserType115.AddMemberName("ViewModel");
			xamlUserType115.AddMemberName("MainViewModel");
			xamlUserType115.AddMemberName("ControlPanelViewModel");
			xamlUserType115.SetIsLocalType();
			result = xamlUserType115;
			break;
		}
		case 215:
		{
			XamlUserType xamlUserType114 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType114.StaticInitializer = StaticInitializer_215_PluginViewModel;
			xamlUserType114.SetIsReturnTypeStub();
			xamlUserType114.SetIsLocalType();
			result = xamlUserType114;
			break;
		}
		case 216:
		{
			XamlUserType xamlUserType113 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.DataTemplateSelector"));
			xamlUserType113.Activator = Activate_216_SettingTemplateSelector;
			xamlUserType113.StaticInitializer = StaticInitializer_216_SettingTemplateSelector;
			xamlUserType113.AddMemberName("BoolTemplate");
			xamlUserType113.AddMemberName("NumberTemplate");
			xamlUserType113.AddMemberName("StringTemplate");
			xamlUserType113.AddMemberName("KeyTemplate");
			xamlUserType113.SetIsLocalType();
			result = xamlUserType113;
			break;
		}
		case 217:
		{
			XamlUserType xamlUserType112 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType112.Activator = Activate_217_PluginSettingsPage;
			xamlUserType112.StaticInitializer = StaticInitializer_217_PluginSettingsPage;
			xamlUserType112.AddMemberName("ViewModel");
			xamlUserType112.AddMemberName("MainVM");
			xamlUserType112.AddMemberName("ControlPanelVM");
			xamlUserType112.SetIsLocalType();
			result = xamlUserType112;
			break;
		}
		case 218:
		{
			XamlUserType xamlUserType111 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType111.StaticInitializer = StaticInitializer_218_PluginSettingsViewModel;
			xamlUserType111.SetIsReturnTypeStub();
			xamlUserType111.SetIsLocalType();
			result = xamlUserType111;
			break;
		}
		case 219:
		{
			XamlUserType xamlUserType110 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType110.Activator = Activate_219_StringToImageSourceConverter;
			xamlUserType110.StaticInitializer = StaticInitializer_219_StringToImageSourceConverter;
			xamlUserType110.SetIsLocalType();
			result = xamlUserType110;
			break;
		}
		case 220:
		{
			XamlUserType xamlUserType109 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.MenuFlyoutItem"));
			xamlUserType109.Activator = Activate_220_RadioMenuFlyoutItem;
			xamlUserType109.StaticInitializer = StaticInitializer_220_RadioMenuFlyoutItem;
			xamlUserType109.AddMemberName("GroupName");
			xamlUserType109.AddMemberName("IsChecked");
			xamlUserType109.AddMemberName("AreCheckStatesEnabled");
			result = xamlUserType109;
			break;
		}
		case 221:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 222:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 223:
		{
			XamlUserType xamlUserType108 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType108.Activator = Activate_223_PluginStorePage;
			xamlUserType108.StaticInitializer = StaticInitializer_223_PluginStorePage;
			xamlUserType108.AddMemberName("ViewModel");
			xamlUserType108.AddMemberName("SkeletonItems");
			xamlUserType108.SetIsLocalType();
			result = xamlUserType108;
			break;
		}
		case 224:
		{
			XamlUserType xamlUserType107 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType107.StaticInitializer = StaticInitializer_224_PluginStoreViewModel;
			xamlUserType107.SetIsReturnTypeStub();
			xamlUserType107.SetIsLocalType();
			result = xamlUserType107;
			break;
		}
		case 225:
		{
			XamlUserType xamlUserType106 = new XamlUserType(this, fullName, type, null);
			xamlUserType106.StaticInitializer = StaticInitializer_225_IReadOnlyList;
			xamlUserType106.SetIsReturnTypeStub();
			result = xamlUserType106;
			break;
		}
		case 226:
		{
			XamlUserType xamlUserType105 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType105.Activator = Activate_226_EnumToBooleanConverter;
			xamlUserType105.StaticInitializer = StaticInitializer_226_EnumToBooleanConverter;
			xamlUserType105.SetIsLocalType();
			result = xamlUserType105;
			break;
		}
		case 227:
		{
			XamlUserType xamlUserType104 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType104.Activator = Activate_227_LanguageEnumToBooleanConverter;
			xamlUserType104.StaticInitializer = StaticInitializer_227_LanguageEnumToBooleanConverter;
			xamlUserType104.SetIsLocalType();
			result = xamlUserType104;
			break;
		}
		case 228:
		{
			XamlUserType xamlUserType103 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType103.Activator = Activate_228_StringFormatConverter;
			xamlUserType103.StaticInitializer = StaticInitializer_228_StringFormatConverter;
			xamlUserType103.SetIsLocalType();
			result = xamlUserType103;
			break;
		}
		case 229:
		{
			XamlUserType xamlUserType102 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType102.Activator = Activate_229_SettingsPage;
			xamlUserType102.StaticInitializer = StaticInitializer_229_SettingsPage;
			xamlUserType102.AddMemberName("QuickFpsKeyChoices");
			xamlUserType102.AddMemberName("ViewModel");
			xamlUserType102.SetIsLocalType();
			result = xamlUserType102;
			break;
		}
		case 230:
		{
			XamlUserType xamlUserType101 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.ViewModels.VirtualKeyOption>"));
			xamlUserType101.StaticInitializer = StaticInitializer_230_ObservableCollection;
			xamlUserType101.CollectionAdd = VectorAdd_230_ObservableCollection;
			xamlUserType101.SetIsReturnTypeStub();
			result = xamlUserType101;
			break;
		}
		case 231:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_231_Collection,
				StaticInitializer = StaticInitializer_231_Collection,
				CollectionAdd = VectorAdd_231_Collection
			};
			break;
		case 232:
		{
			XamlUserType xamlUserType100 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType100.Activator = Activate_232_VirtualKeyOption;
			xamlUserType100.StaticInitializer = StaticInitializer_232_VirtualKeyOption;
			xamlUserType100.AddMemberName("KeyCode");
			xamlUserType100.AddMemberName("KeyName");
			xamlUserType100.SetIsLocalType();
			result = xamlUserType100;
			break;
		}
		case 233:
		{
			XamlUserType xamlUserType99 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableRecipient"));
			xamlUserType99.StaticInitializer = StaticInitializer_233_SettingsViewModel;
			xamlUserType99.SetIsReturnTypeStub();
			xamlUserType99.SetIsLocalType();
			result = xamlUserType99;
			break;
		}
		case 234:
		{
			XamlUserType xamlUserType98 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Page"));
			xamlUserType98.Activator = Activate_234_VerifyGamePage;
			xamlUserType98.StaticInitializer = StaticInitializer_234_VerifyGamePage;
			xamlUserType98.SetIsLocalType();
			result = xamlUserType98;
			break;
		}
		case 235:
		{
			XamlUserType xamlUserType97 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType97.Activator = Activate_235_AchievementUpdaterWindow;
			xamlUserType97.StaticInitializer = StaticInitializer_235_AchievementUpdaterWindow;
			xamlUserType97.SetIsLocalType();
			result = xamlUserType97;
			break;
		}
		case 236:
		{
			XamlUserType xamlUserType96 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Media.SystemBackdrop"));
			xamlUserType96.Activator = Activate_236_MicaBackdrop;
			xamlUserType96.StaticInitializer = StaticInitializer_236_MicaBackdrop;
			xamlUserType96.AddMemberName("Kind");
			result = xamlUserType96;
			break;
		}
		case 237:
		{
			XamlUserType xamlUserType95 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Enum"));
			xamlUserType95.StaticInitializer = StaticInitializer_237_MicaKind;
			xamlUserType95.AddEnumValue("Base", MicaKind.Base);
			xamlUserType95.AddEnumValue("BaseAlt", MicaKind.BaseAlt);
			result = xamlUserType95;
			break;
		}
		case 238:
		{
			XamlUserType xamlUserType94 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType94.Activator = Activate_238_AchievementWindow;
			xamlUserType94.StaticInitializer = StaticInitializer_238_AchievementWindow;
			xamlUserType94.AddMemberName("ViewModel");
			xamlUserType94.AddMemberName("CurrentProfileName");
			xamlUserType94.SetIsLocalType();
			result = xamlUserType94;
			break;
		}
		case 239:
		{
			XamlUserType xamlUserType93 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType93.StaticInitializer = StaticInitializer_239_AchievementViewModel;
			xamlUserType93.SetIsReturnTypeStub();
			xamlUserType93.SetIsLocalType();
			result = xamlUserType93;
			break;
		}
		case 240:
		{
			XamlUserType xamlUserType92 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType92.Activator = Activate_240_AgreementWindow;
			xamlUserType92.StaticInitializer = StaticInitializer_240_AgreementWindow;
			xamlUserType92.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType92.SetIsLocalType();
			result = xamlUserType92;
			break;
		}
		case 241:
		{
			XamlUserType xamlUserType91 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType91.Activator = Activate_241_AnnouncementWindow;
			xamlUserType91.StaticInitializer = StaticInitializer_241_AnnouncementWindow;
			xamlUserType91.SetIsLocalType();
			result = xamlUserType91;
			break;
		}
		case 242:
		{
			XamlUserType xamlUserType90 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType90.Activator = Activate_242_BackgroundInitWindow;
			xamlUserType90.StaticInitializer = StaticInitializer_242_BackgroundInitWindow;
			xamlUserType90.SetIsLocalType();
			result = xamlUserType90;
			break;
		}
		case 243:
		{
			XamlUserType xamlUserType89 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType89.Activator = Activate_243_BBSWindow;
			xamlUserType89.StaticInitializer = StaticInitializer_243_BBSWindow;
			xamlUserType89.SetIsLocalType();
			result = xamlUserType89;
			break;
		}
		case 244:
		{
			XamlUserType xamlUserType88 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType88.Activator = Activate_244_BrowserWindow;
			xamlUserType88.StaticInitializer = StaticInitializer_244_BrowserWindow;
			xamlUserType88.SetIsLocalType();
			result = xamlUserType88;
			break;
		}
		case 245:
		{
			XamlUserType xamlUserType87 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType87.Activator = Activate_245_CalculatorWindow;
			xamlUserType87.StaticInitializer = StaticInitializer_245_CalculatorWindow;
			xamlUserType87.SetIsLocalType();
			result = xamlUserType87;
			break;
		}
		case 246:
		{
			XamlUserType xamlUserType86 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType86.StaticInitializer = StaticInitializer_246_CheckinCalendarWindow;
			xamlUserType86.AddMemberName("Rewards");
			xamlUserType86.AddMemberName("RoleSelection");
			xamlUserType86.SetIsLocalType();
			result = xamlUserType86;
			break;
		}
		case 247:
		{
			XamlUserType xamlUserType85 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<MihoyoBBS.CalendarRewardItem>"));
			xamlUserType85.StaticInitializer = StaticInitializer_247_ObservableCollection;
			xamlUserType85.CollectionAdd = VectorAdd_247_ObservableCollection;
			xamlUserType85.SetIsReturnTypeStub();
			result = xamlUserType85;
			break;
		}
		case 248:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_248_Collection,
				StaticInitializer = StaticInitializer_248_Collection,
				CollectionAdd = VectorAdd_248_Collection
			};
			break;
		case 249:
		{
			XamlUserType xamlUserType84 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType84.Activator = Activate_249_CalendarRewardItem;
			xamlUserType84.StaticInitializer = StaticInitializer_249_CalendarRewardItem;
			xamlUserType84.AddMemberName("Icon");
			xamlUserType84.AddMemberName("Name");
			xamlUserType84.AddMemberName("Count");
			xamlUserType84.AddMemberName("CountText");
			xamlUserType84.SetIsLocalType();
			result = xamlUserType84;
			break;
		}
		case 250:
		{
			XamlUserType xamlUserType83 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType83.StaticInitializer = StaticInitializer_250_CloudCaptchaWindow;
			xamlUserType83.SetIsLocalType();
			result = xamlUserType83;
			break;
		}
		case 251:
		{
			XamlUserType xamlUserType82 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType82.StaticInitializer = StaticInitializer_251_CloudCredentialWindow;
			xamlUserType82.SetIsLocalType();
			result = xamlUserType82;
			break;
		}
		case 252:
		{
			XamlUserType xamlUserType81 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType81.Activator = Activate_252_RadioButtons;
			xamlUserType81.StaticInitializer = StaticInitializer_252_RadioButtons;
			xamlUserType81.SetContentPropertyName("Microsoft.UI.Xaml.Controls.RadioButtons.Items");
			xamlUserType81.AddMemberName("Items");
			xamlUserType81.AddMemberName("MaxColumns");
			xamlUserType81.AddMemberName("Header");
			xamlUserType81.AddMemberName("HeaderTemplate");
			xamlUserType81.AddMemberName("ItemTemplate");
			xamlUserType81.AddMemberName("ItemsSource");
			xamlUserType81.AddMemberName("SelectedIndex");
			xamlUserType81.AddMemberName("SelectedItem");
			result = xamlUserType81;
			break;
		}
		case 253:
		{
			XamlUserType xamlUserType80 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType80.Activator = Activate_253_SelectorBar;
			xamlUserType80.StaticInitializer = StaticInitializer_253_SelectorBar;
			xamlUserType80.SetContentPropertyName("Microsoft.UI.Xaml.Controls.SelectorBar.Items");
			xamlUserType80.AddMemberName("Items");
			xamlUserType80.AddMemberName("SelectedItem");
			result = xamlUserType80;
			break;
		}
		case 254:
		{
			XamlUserType xamlUserType79 = new XamlUserType(this, fullName, type, null);
			xamlUserType79.StaticInitializer = StaticInitializer_254_IList;
			xamlUserType79.CollectionAdd = VectorAdd_254_IList;
			xamlUserType79.SetIsReturnTypeStub();
			result = xamlUserType79;
			break;
		}
		case 255:
		{
			XamlUserType xamlUserType78 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemContainer"));
			xamlUserType78.Activator = Activate_255_SelectorBarItem;
			xamlUserType78.StaticInitializer = StaticInitializer_255_SelectorBarItem;
			xamlUserType78.SetContentPropertyName("Microsoft.UI.Xaml.Controls.ItemContainer.Child");
			xamlUserType78.AddMemberName("Text");
			xamlUserType78.AddMemberName("Icon");
			result = xamlUserType78;
			break;
		}
		case 256:
		{
			XamlUserType xamlUserType77 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Control"));
			xamlUserType77.Activator = Activate_256_ItemContainer;
			xamlUserType77.StaticInitializer = StaticInitializer_256_ItemContainer;
			xamlUserType77.SetContentPropertyName("Microsoft.UI.Xaml.Controls.ItemContainer.Child");
			xamlUserType77.AddMemberName("Child");
			xamlUserType77.AddMemberName("IsSelected");
			result = xamlUserType77;
			break;
		}
		case 257:
		{
			XamlUserType xamlUserType76 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType76.Activator = Activate_257_CloudSyncWindow;
			xamlUserType76.StaticInitializer = StaticInitializer_257_CloudSyncWindow;
			xamlUserType76.SetIsLocalType();
			result = xamlUserType76;
			break;
		}
		case 258:
		{
			XamlUserType xamlUserType75 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType75.Activator = Activate_258_CommunityWindow;
			xamlUserType75.StaticInitializer = StaticInitializer_258_CommunityWindow;
			xamlUserType75.SetIsLocalType();
			result = xamlUserType75;
			break;
		}
		case 259:
		{
			XamlUserType xamlUserType74 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType74.StaticInitializer = StaticInitializer_259_CutscenePlayerWindow;
			xamlUserType74.SetIsLocalType();
			result = xamlUserType74;
			break;
		}
		case 260:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Button"))
			{
				Activator = Activate_260_DropDownButton,
				StaticInitializer = StaticInitializer_260_DropDownButton
			};
			break;
		case 261:
		{
			XamlUserType xamlUserType73 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType73.StaticInitializer = StaticInitializer_261_CutsceneResourcesWindow;
			xamlUserType73.SetIsLocalType();
			result = xamlUserType73;
			break;
		}
		case 262:
		{
			XamlUserType xamlUserType72 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType72.Activator = Activate_262_CycleChallengeWindow;
			xamlUserType72.StaticInitializer = StaticInitializer_262_CycleChallengeWindow;
			xamlUserType72.SetIsLocalType();
			result = xamlUserType72;
			break;
		}
		case 263:
		{
			XamlUserType xamlUserType71 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType71.Activator = Activate_263_DailyNoteWindow;
			xamlUserType71.StaticInitializer = StaticInitializer_263_DailyNoteWindow;
			xamlUserType71.AddMemberName("MaterialGroups");
			xamlUserType71.AddMemberName("Activities");
			xamlUserType71.AddMemberName("TodayDate");
			xamlUserType71.AddMemberName("StatusText");
			xamlUserType71.AddMemberName("BirthdayRoleName");
			xamlUserType71.AddMemberName("BirthdayRoleIcon");
			xamlUserType71.AddMemberName("BirthdayInfoVisibility");
			xamlUserType71.AddMemberName("IsLoadingMaterials");
			xamlUserType71.AddMemberName("IsLoadingActivities");
			xamlUserType71.SetIsLocalType();
			result = xamlUserType71;
			break;
		}
		case 264:
		{
			XamlUserType xamlUserType70 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.MaterialGroup>"));
			xamlUserType70.StaticInitializer = StaticInitializer_264_ObservableCollection;
			xamlUserType70.CollectionAdd = VectorAdd_264_ObservableCollection;
			xamlUserType70.SetIsReturnTypeStub();
			result = xamlUserType70;
			break;
		}
		case 265:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_265_Collection,
				StaticInitializer = StaticInitializer_265_Collection,
				CollectionAdd = VectorAdd_265_Collection
			};
			break;
		case 266:
		{
			XamlUserType xamlUserType69 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType69.Activator = Activate_266_MaterialGroup;
			xamlUserType69.StaticInitializer = StaticInitializer_266_MaterialGroup;
			xamlUserType69.AddMemberName("CategoryName");
			xamlUserType69.AddMemberName("Items");
			xamlUserType69.SetIsLocalType();
			result = xamlUserType69;
			break;
		}
		case 267:
		{
			XamlUserType xamlUserType68 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.MaterialItem>"));
			xamlUserType68.StaticInitializer = StaticInitializer_267_ObservableCollection;
			xamlUserType68.CollectionAdd = VectorAdd_267_ObservableCollection;
			xamlUserType68.SetIsReturnTypeStub();
			result = xamlUserType68;
			break;
		}
		case 268:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_268_Collection,
				StaticInitializer = StaticInitializer_268_Collection,
				CollectionAdd = VectorAdd_268_Collection
			};
			break;
		case 269:
		{
			XamlUserType xamlUserType67 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType67.Activator = Activate_269_MaterialItem;
			xamlUserType67.StaticInitializer = StaticInitializer_269_MaterialItem;
			xamlUserType67.AddMemberName("Name");
			xamlUserType67.AddMemberName("IconImage");
			xamlUserType67.AddMemberName("DomainName");
			xamlUserType67.AddMemberName("Materials");
			xamlUserType67.SetIsLocalType();
			result = xamlUserType67;
			break;
		}
		case 270:
		{
			XamlUserType xamlUserType66 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType66.StaticInitializer = StaticInitializer_270_List;
			xamlUserType66.CollectionAdd = VectorAdd_270_List;
			xamlUserType66.SetIsReturnTypeStub();
			result = xamlUserType66;
			break;
		}
		case 271:
		{
			XamlUserType xamlUserType65 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.ActivityItem>"));
			xamlUserType65.StaticInitializer = StaticInitializer_271_ObservableCollection;
			xamlUserType65.CollectionAdd = VectorAdd_271_ObservableCollection;
			xamlUserType65.SetIsReturnTypeStub();
			result = xamlUserType65;
			break;
		}
		case 272:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_272_Collection,
				StaticInitializer = StaticInitializer_272_Collection,
				CollectionAdd = VectorAdd_272_Collection
			};
			break;
		case 273:
		{
			XamlUserType xamlUserType64 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType64.Activator = Activate_273_ActivityItem;
			xamlUserType64.StaticInitializer = StaticInitializer_273_ActivityItem;
			xamlUserType64.AddMemberName("Title");
			xamlUserType64.AddMemberName("Subtitle");
			xamlUserType64.AddMemberName("Image");
			xamlUserType64.AddMemberName("Countdown");
			xamlUserType64.SetIsLocalType();
			result = xamlUserType64;
			break;
		}
		case 274:
		{
			XamlUserType xamlUserType63 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType63.Activator = Activate_274_DatabaseEditorWindow;
			xamlUserType63.StaticInitializer = StaticInitializer_274_DatabaseEditorWindow;
			xamlUserType63.AddMemberName("SettingsItems");
			xamlUserType63.SetIsLocalType();
			result = xamlUserType63;
			break;
		}
		case 275:
		{
			XamlUserType xamlUserType62 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.SettingItem>"));
			xamlUserType62.StaticInitializer = StaticInitializer_275_ObservableCollection;
			xamlUserType62.CollectionAdd = VectorAdd_275_ObservableCollection;
			xamlUserType62.SetIsReturnTypeStub();
			result = xamlUserType62;
			break;
		}
		case 276:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_276_Collection,
				StaticInitializer = StaticInitializer_276_Collection,
				CollectionAdd = VectorAdd_276_Collection
			};
			break;
		case 277:
		{
			XamlUserType xamlUserType61 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType61.Activator = Activate_277_SettingItem;
			xamlUserType61.StaticInitializer = StaticInitializer_277_SettingItem;
			xamlUserType61.AddMemberName("Key");
			xamlUserType61.AddMemberName("Value");
			xamlUserType61.SetIsLocalType();
			result = xamlUserType61;
			break;
		}
		case 278:
		{
			XamlUserType xamlUserType60 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType60.Activator = Activate_278_DataCenterWindow;
			xamlUserType60.StaticInitializer = StaticInitializer_278_DataCenterWindow;
			xamlUserType60.SetIsLocalType();
			result = xamlUserType60;
			break;
		}
		case 279:
		{
			XamlUserType xamlUserType59 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType59.Activator = Activate_279_DeviceInfoWindow;
			xamlUserType59.StaticInitializer = StaticInitializer_279_DeviceInfoWindow;
			xamlUserType59.SetIsLocalType();
			result = xamlUserType59;
			break;
		}
		case 280:
		{
			XamlUserType xamlUserType58 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType58.Activator = Activate_280_DiagnosticsWindow;
			xamlUserType58.StaticInitializer = StaticInitializer_280_DiagnosticsWindow;
			xamlUserType58.AddMemberName("ViewModel");
			xamlUserType58.SetIsLocalType();
			result = xamlUserType58;
			break;
		}
		case 281:
		{
			XamlUserType xamlUserType57 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType57.StaticInitializer = StaticInitializer_281_DiagnosticsViewModel;
			xamlUserType57.SetIsReturnTypeStub();
			xamlUserType57.SetIsLocalType();
			result = xamlUserType57;
			break;
		}
		case 282:
		{
			XamlUserType xamlUserType56 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType56.StaticInitializer = StaticInitializer_282_DownloadWindow;
			xamlUserType56.SetIsLocalType();
			result = xamlUserType56;
			break;
		}
		case 283:
		{
			XamlUserType xamlUserType55 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType55.Activator = Activate_283_FeedbackWindow;
			xamlUserType55.StaticInitializer = StaticInitializer_283_FeedbackWindow;
			xamlUserType55.SetIsLocalType();
			result = xamlUserType55;
			break;
		}
		case 284:
		{
			XamlUserType xamlUserType54 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType54.Activator = Activate_284_GachaUidDisplayConverter;
			xamlUserType54.StaticInitializer = StaticInitializer_284_GachaUidDisplayConverter;
			xamlUserType54.SetIsLocalType();
			result = xamlUserType54;
			break;
		}
		case 285:
		{
			XamlUserType xamlUserType53 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType53.Activator = Activate_285_CountToColorConverter;
			xamlUserType53.StaticInitializer = StaticInitializer_285_CountToColorConverter;
			xamlUserType53.SetIsLocalType();
			result = xamlUserType53;
			break;
		}
		case 286:
		{
			XamlUserType xamlUserType52 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType52.Activator = Activate_286_TotalToPrimogemsConverter;
			xamlUserType52.StaticInitializer = StaticInitializer_286_TotalToPrimogemsConverter;
			xamlUserType52.SetIsLocalType();
			result = xamlUserType52;
			break;
		}
		case 287:
		{
			XamlUserType xamlUserType51 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType51.Activator = Activate_287_PityStatusToVisibilityConverter;
			xamlUserType51.StaticInitializer = StaticInitializer_287_PityStatusToVisibilityConverter;
			xamlUserType51.SetIsLocalType();
			result = xamlUserType51;
			break;
		}
		case 288:
		{
			XamlUserType xamlUserType50 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType50.Activator = Activate_288_GachaTabForegroundConverter;
			xamlUserType50.StaticInitializer = StaticInitializer_288_GachaTabForegroundConverter;
			xamlUserType50.SetIsLocalType();
			result = xamlUserType50;
			break;
		}
		case 289:
		{
			XamlUserType xamlUserType49 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType49.Activator = Activate_289_GachaChartBrushConverter;
			xamlUserType49.StaticInitializer = StaticInitializer_289_GachaChartBrushConverter;
			xamlUserType49.SetIsLocalType();
			result = xamlUserType49;
			break;
		}
		case 290:
		{
			XamlUserType xamlUserType48 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType48.Activator = Activate_290_GachaPieGeometryConverter;
			xamlUserType48.StaticInitializer = StaticInitializer_290_GachaPieGeometryConverter;
			xamlUserType48.SetIsLocalType();
			result = xamlUserType48;
			break;
		}
		case 291:
		{
			XamlUserType xamlUserType47 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Panel"));
			xamlUserType47.Activator = Activate_291_GachaChartPanel;
			xamlUserType47.StaticInitializer = StaticInitializer_291_GachaChartPanel;
			xamlUserType47.AddMemberName("MinSlotWidth");
			xamlUserType47.AddMemberName("ChartHeight");
			xamlUserType47.SetIsLocalType();
			result = xamlUserType47;
			break;
		}
		case 292:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 293:
		{
			XamlUserType xamlUserType46 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Panel"));
			xamlUserType46.Activator = Activate_293_GachaKpiPanel;
			xamlUserType46.StaticInitializer = StaticInitializer_293_GachaKpiPanel;
			xamlUserType46.AddMemberName("Columns");
			xamlUserType46.AddMemberName("ColumnSpacing");
			xamlUserType46.AddMemberName("RowSpacing");
			xamlUserType46.SetIsLocalType();
			result = xamlUserType46;
			break;
		}
		case 294:
		{
			XamlUserType xamlUserType45 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType45.Activator = Activate_294_GachaAnalysisWindow;
			xamlUserType45.StaticInitializer = StaticInitializer_294_GachaAnalysisWindow;
			xamlUserType45.AddMemberName("ViewModel");
			xamlUserType45.SetIsLocalType();
			result = xamlUserType45;
			break;
		}
		case 295:
		{
			XamlUserType xamlUserType44 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType44.StaticInitializer = StaticInitializer_295_GachaAnalysisViewModel;
			xamlUserType44.SetIsReturnTypeStub();
			xamlUserType44.SetIsLocalType();
			result = xamlUserType44;
			break;
		}
		case 296:
		{
			XamlUserType xamlUserType43 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType43.Activator = Activate_296_GameAnnouncementWindow;
			xamlUserType43.StaticInitializer = StaticInitializer_296_GameAnnouncementWindow;
			xamlUserType43.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType43.SetIsLocalType();
			result = xamlUserType43;
			break;
		}
		case 297:
		{
			XamlUserType xamlUserType42 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType42.StaticInitializer = StaticInitializer_297_GameUpdateWindow;
			xamlUserType42.SetIsLocalType();
			result = xamlUserType42;
			break;
		}
		case 298:
		{
			XamlUserType xamlUserType41 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType41.Activator = Activate_298_GenshinDataWindow;
			xamlUserType41.StaticInitializer = StaticInitializer_298_GenshinDataWindow;
			xamlUserType41.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType41.AddMemberName("ViewModel");
			xamlUserType41.SetIsLocalType();
			result = xamlUserType41;
			break;
		}
		case 299:
		{
			XamlUserType xamlUserType40 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType40.StaticInitializer = StaticInitializer_299_GenshinViewModel;
			xamlUserType40.SetIsReturnTypeStub();
			xamlUserType40.SetIsLocalType();
			result = xamlUserType40;
			break;
		}
		case 300:
		{
			XamlUserType xamlUserType39 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType39.StaticInitializer = StaticInitializer_300_HighCpuUsageWarningWindow;
			xamlUserType39.SetIsLocalType();
			result = xamlUserType39;
			break;
		}
		case 301:
		{
			XamlUserType xamlUserType38 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType38.StaticInitializer = StaticInitializer_301_HoyolabCheckinWindow;
			xamlUserType38.SetIsLocalType();
			result = xamlUserType38;
			break;
		}
		case 302:
		{
			XamlUserType xamlUserType37 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType37.Activator = Activate_302_InventoryWindow;
			xamlUserType37.StaticInitializer = StaticInitializer_302_InventoryWindow;
			xamlUserType37.AddMemberName("RoleSelection");
			xamlUserType37.SetIsLocalType();
			result = xamlUserType37;
			break;
		}
		case 303:
		{
			XamlUserType xamlUserType36 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType36.Activator = Activate_303_LoginQrWindow;
			xamlUserType36.StaticInitializer = StaticInitializer_303_LoginQrWindow;
			xamlUserType36.AddMemberName("IsLoginSuccessful");
			xamlUserType36.SetIsLocalType();
			result = xamlUserType36;
			break;
		}
		case 304:
		{
			XamlUserType xamlUserType35 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType35.Activator = Activate_304_McpAuditWindow;
			xamlUserType35.StaticInitializer = StaticInitializer_304_McpAuditWindow;
			xamlUserType35.AddMemberName("ViewModel");
			xamlUserType35.SetIsLocalType();
			result = xamlUserType35;
			break;
		}
		case 305:
		{
			XamlUserType xamlUserType34 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType34.StaticInitializer = StaticInitializer_305_McpAuditViewModel;
			xamlUserType34.SetIsReturnTypeStub();
			xamlUserType34.SetIsLocalType();
			result = xamlUserType34;
			break;
		}
		case 306:
		{
			XamlUserType xamlUserType33 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType33.Activator = Activate_306_McpWindow;
			xamlUserType33.StaticInitializer = StaticInitializer_306_McpWindow;
			xamlUserType33.AddMemberName("ViewModel");
			xamlUserType33.SetIsLocalType();
			result = xamlUserType33;
			break;
		}
		case 307:
		{
			XamlUserType xamlUserType32 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType32.StaticInitializer = StaticInitializer_307_McpSettingsViewModel;
			xamlUserType32.SetIsReturnTypeStub();
			xamlUserType32.SetIsLocalType();
			result = xamlUserType32;
			break;
		}
		case 308:
		{
			XamlUserType xamlUserType31 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType31.Activator = Activate_308_MiyousheQrWindow;
			xamlUserType31.StaticInitializer = StaticInitializer_308_MiyousheQrWindow;
			xamlUserType31.SetIsLocalType();
			result = xamlUserType31;
			break;
		}
		case 309:
			result = new XamlSystemBaseType(fullName, type);
			break;
		case 310:
		{
			XamlUserType xamlUserType30 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Button"));
			xamlUserType30.Activator = Activate_310_MiyousheAvatar;
			xamlUserType30.StaticInitializer = StaticInitializer_310_MiyousheAvatar;
			xamlUserType30.AddMemberName("Avatar");
			xamlUserType30.AddMemberName("DisplayName");
			xamlUserType30.SetIsLocalType();
			result = xamlUserType30;
			break;
		}
		case 311:
		{
			XamlUserType xamlUserType29 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Panel"));
			xamlUserType29.Activator = Activate_311_MiyousheWrapPanel;
			xamlUserType29.StaticInitializer = StaticInitializer_311_MiyousheWrapPanel;
			xamlUserType29.SetIsLocalType();
			result = xamlUserType29;
			break;
		}
		case 312:
		{
			XamlUserType xamlUserType28 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType28.Activator = Activate_312_MiyoushePostCounters;
			xamlUserType28.StaticInitializer = StaticInitializer_312_MiyoushePostCounters;
			xamlUserType28.AddMemberName("Post");
			xamlUserType28.AddMemberName("IsInteractive");
			xamlUserType28.AddMemberName("IsInteractionEnabled");
			xamlUserType28.AddMemberName("Counters");
			xamlUserType28.SetIsLocalType();
			result = xamlUserType28;
			break;
		}
		case 313:
		{
			XamlUserType xamlUserType27 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType27.StaticInitializer = StaticInitializer_313_CommunityPost;
			xamlUserType27.SetIsReturnTypeStub();
			xamlUserType27.SetIsLocalType();
			result = xamlUserType27;
			break;
		}
		case 314:
		{
			XamlUserType xamlUserType26 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UserControl"));
			xamlUserType26.Activator = Activate_314_MiyousheIcon;
			xamlUserType26.StaticInitializer = StaticInitializer_314_MiyousheIcon;
			xamlUserType26.AddMemberName("Kind");
			xamlUserType26.SetIsLocalType();
			result = xamlUserType26;
			break;
		}
		case 315:
		{
			XamlUserType xamlUserType25 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType25.Activator = Activate_315_MiyousheWindow;
			xamlUserType25.StaticInitializer = StaticInitializer_315_MiyousheWindow;
			xamlUserType25.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType25.SetIsLocalType();
			result = xamlUserType25;
			break;
		}
		case 316:
		{
			XamlUserType xamlUserType24 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType24.Activator = Activate_316_OfficialBackgroundWindow;
			xamlUserType24.StaticInitializer = StaticInitializer_316_OfficialBackgroundWindow;
			xamlUserType24.AddMemberName("ViewModel");
			xamlUserType24.SetIsLocalType();
			result = xamlUserType24;
			break;
		}
		case 317:
		{
			XamlUserType xamlUserType23 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType23.StaticInitializer = StaticInitializer_317_OfficialBackgroundViewModel;
			xamlUserType23.SetIsReturnTypeStub();
			xamlUserType23.SetIsLocalType();
			result = xamlUserType23;
			break;
		}
		case 318:
		{
			XamlUserType xamlUserType22 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType22.StaticInitializer = StaticInitializer_318_OverseaOAuthWindow;
			xamlUserType22.SetIsLocalType();
			result = xamlUserType22;
			break;
		}
		case 319:
		{
			XamlUserType xamlUserType21 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType21.Activator = Activate_319_PlayerInfoWindow;
			xamlUserType21.StaticInitializer = StaticInitializer_319_PlayerInfoWindow;
			xamlUserType21.AddMemberName("CurrentRole");
			xamlUserType21.AddMemberName("CurrentRoleGradient");
			xamlUserType21.SetIsLocalType();
			result = xamlUserType21;
			break;
		}
		case 320:
		{
			XamlUserType xamlUserType20 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType20.StaticInitializer = StaticInitializer_320_RoleData;
			xamlUserType20.SetIsReturnTypeStub();
			xamlUserType20.SetIsLocalType();
			result = xamlUserType20;
			break;
		}
		case 321:
		{
			XamlUserType xamlUserType19 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType19.StaticInitializer = StaticInitializer_321_PluginInstallWindow;
			xamlUserType19.SetIsLocalType();
			result = xamlUserType19;
			break;
		}
		case 322:
		{
			XamlUserType xamlUserType18 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType18.StaticInitializer = StaticInitializer_322_PluginMirrorDownloadWindow;
			xamlUserType18.AddMemberName("CompletionTask");
			xamlUserType18.SetIsLocalType();
			result = xamlUserType18;
			break;
		}
		case 323:
		{
			XamlUserType xamlUserType17 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Threading.Tasks.Task"));
			xamlUserType17.StaticInitializer = StaticInitializer_323_Task;
			xamlUserType17.SetIsReturnTypeStub();
			result = xamlUserType17;
			break;
		}
		case 324:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				StaticInitializer = StaticInitializer_324_Task
			};
			break;
		case 325:
		{
			XamlUserType xamlUserType16 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType16.Activator = Activate_325_PresetManagerWindow;
			xamlUserType16.StaticInitializer = StaticInitializer_325_PresetManagerWindow;
			xamlUserType16.AddMemberName("AllPresets");
			xamlUserType16.SetIsLocalType();
			result = xamlUserType16;
			break;
		}
		case 326:
		{
			XamlUserType xamlUserType15 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.PresetWrapper>"));
			xamlUserType15.StaticInitializer = StaticInitializer_326_ObservableCollection;
			xamlUserType15.CollectionAdd = VectorAdd_326_ObservableCollection;
			xamlUserType15.SetIsReturnTypeStub();
			result = xamlUserType15;
			break;
		}
		case 327:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_327_Collection,
				StaticInitializer = StaticInitializer_327_Collection,
				CollectionAdd = VectorAdd_327_Collection
			};
			break;
		case 328:
		{
			XamlUserType xamlUserType14 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType14.Activator = Activate_328_PresetWrapper;
			xamlUserType14.StaticInitializer = StaticInitializer_328_PresetWrapper;
			xamlUserType14.AddMemberName("Id");
			xamlUserType14.AddMemberName("Name");
			xamlUserType14.AddMemberName("IsPinned");
			xamlUserType14.SetIsLocalType();
			result = xamlUserType14;
			break;
		}
		case 329:
		{
			XamlUserType xamlUserType13 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType13.StaticInitializer = StaticInitializer_329_ScreenshotGalleryWindow;
			xamlUserType13.SetIsLocalType();
			result = xamlUserType13;
			break;
		}
		case 330:
		{
			XamlUserType xamlUserType12 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType12.StaticInitializer = StaticInitializer_330_SecurityWebWindow;
			xamlUserType12.SetIsLocalType();
			result = xamlUserType12;
			break;
		}
		case 331:
		{
			XamlUserType xamlUserType11 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType11.StaticInitializer = StaticInitializer_331_ServiceMonitorDetailWindow;
			xamlUserType11.AddMemberName("ViewModel");
			xamlUserType11.SetIsLocalType();
			result = xamlUserType11;
			break;
		}
		case 332:
		{
			XamlUserType xamlUserType10 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType10.StaticInitializer = StaticInitializer_332_ServiceMonitorDetailViewModel;
			xamlUserType10.SetIsReturnTypeStub();
			xamlUserType10.SetIsLocalType();
			result = xamlUserType10;
			break;
		}
		case 333:
		{
			XamlUserType xamlUserType9 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType9.Activator = Activate_333_ServiceOverviewWebWindow;
			xamlUserType9.StaticInitializer = StaticInitializer_333_ServiceOverviewWebWindow;
			xamlUserType9.SetIsLocalType();
			result = xamlUserType9;
			break;
		}
		case 334:
		{
			XamlUserType xamlUserType8 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType8.Activator = Activate_334_ServiceStatusWindow;
			xamlUserType8.StaticInitializer = StaticInitializer_334_ServiceStatusWindow;
			xamlUserType8.AddMemberName("ViewModel");
			xamlUserType8.SetIsLocalType();
			result = xamlUserType8;
			break;
		}
		case 335:
		{
			XamlUserType xamlUserType7 = new XamlUserType(this, fullName, type, GetXamlTypeByName("CommunityToolkit.Mvvm.ComponentModel.ObservableObject"));
			xamlUserType7.StaticInitializer = StaticInitializer_335_ServiceStatusViewModel;
			xamlUserType7.SetIsReturnTypeStub();
			xamlUserType7.SetIsLocalType();
			result = xamlUserType7;
			break;
		}
		case 336:
		{
			XamlUserType xamlUserType6 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType6.Activator = Activate_336_SponsorWindow;
			xamlUserType6.StaticInitializer = StaticInitializer_336_SponsorWindow;
			xamlUserType6.SetIsLocalType();
			result = xamlUserType6;
			break;
		}
		case 337:
		{
			XamlUserType xamlUserType5 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType5.StaticInitializer = StaticInitializer_337_StarPromptWindow;
			xamlUserType5.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType5.SetIsLocalType();
			result = xamlUserType5;
			break;
		}
		case 338:
		{
			XamlUserType xamlUserType4 = new XamlUserType(this, fullName, type, GetXamlTypeByName("WinUIEx.WindowEx"));
			xamlUserType4.StaticInitializer = StaticInitializer_338_UpdateNotificationWindow;
			xamlUserType4.SetContentPropertyName("WinUIEx.WindowEx.WindowContent");
			xamlUserType4.SetIsLocalType();
			result = xamlUserType4;
			break;
		}
		case 339:
		{
			XamlUserType xamlUserType3 = new XamlUserType(this, fullName, type, GetXamlTypeByName("Microsoft.UI.Xaml.Window"));
			xamlUserType3.Activator = Activate_339_VideoResourcesWindow;
			xamlUserType3.StaticInitializer = StaticInitializer_339_VideoResourcesWindow;
			xamlUserType3.AddMemberName("CharacterVideos");
			xamlUserType3.AddMemberName("CutsceneVideos");
			xamlUserType3.AddMemberName("IsLoading");
			xamlUserType3.SetIsLocalType();
			result = xamlUserType3;
			break;
		}
		case 340:
		{
			XamlUserType xamlUserType2 = new XamlUserType(this, fullName, type, GetXamlTypeByName("System.Collections.ObjectModel.Collection`1<FufuLauncher.Views.VideoItem>"));
			xamlUserType2.StaticInitializer = StaticInitializer_340_ObservableCollection;
			xamlUserType2.CollectionAdd = VectorAdd_340_ObservableCollection;
			xamlUserType2.SetIsReturnTypeStub();
			result = xamlUserType2;
			break;
		}
		case 341:
			result = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"))
			{
				Activator = Activate_341_Collection,
				StaticInitializer = StaticInitializer_341_Collection,
				CollectionAdd = VectorAdd_341_Collection
			};
			break;
		case 342:
		{
			XamlUserType xamlUserType = new XamlUserType(this, fullName, type, GetXamlTypeByName("Object"));
			xamlUserType.Activator = Activate_342_VideoItem;
			xamlUserType.StaticInitializer = StaticInitializer_342_VideoItem;
			xamlUserType.AddMemberName("Title");
			xamlUserType.AddMemberName("Cover");
			xamlUserType.AddMemberName("PageUrl");
			xamlUserType.SetIsLocalType();
			result = xamlUserType;
			break;
		}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForName(string typeName)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(typeName);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private IXamlType CheckOtherMetadataProvidersForType(Type type)
	{
		IXamlType xamlType = null;
		IXamlType result = null;
		foreach (IXamlMetadataProvider otherProvider in OtherProviders)
		{
			xamlType = otherProvider.GetXamlType(type);
			if (xamlType != null)
			{
				if (xamlType.IsConstructible)
				{
					return xamlType;
				}
				result = xamlType;
			}
		}
		return result;
	}

	private object get_0_XamlControlsResources_UseCompactResources(object instance)
	{
		return ((XamlControlsResources)instance).UseCompactResources;
	}

	private void set_0_XamlControlsResources_UseCompactResources(object instance, object Value)
	{
		((XamlControlsResources)instance).UseCompactResources = (bool)Value;
	}

	private object get_1_TrimmedToolTip_IsEnabled(object instance)
	{
		return TrimmedToolTip.GetIsEnabled((DependencyObject)instance);
	}

	private void set_1_TrimmedToolTip_IsEnabled(object instance, object Value)
	{
		TrimmedToolTip.SetIsEnabled((DependencyObject)instance, (bool)Value);
	}

	private object get_2_NavigationViewItemBase_IsSelected(object instance)
	{
		return ((NavigationViewItemBase)instance).IsSelected;
	}

	private void set_2_NavigationViewItemBase_IsSelected(object instance, object Value)
	{
		((NavigationViewItemBase)instance).IsSelected = (bool)Value;
	}

	private object get_3_ImageFadeInHelper_IsFadeInEnabled(object instance)
	{
		return ImageFadeInHelper.GetIsFadeInEnabled((DependencyObject)instance);
	}

	private void set_3_ImageFadeInHelper_IsFadeInEnabled(object instance, object Value)
	{
		ImageFadeInHelper.SetIsFadeInEnabled((DependencyObject)instance, (bool)Value);
	}

	private object get_4_Loc_Key(object instance)
	{
		return ((Loc)instance).Key;
	}

	private void set_4_Loc_Key(object instance, object Value)
	{
		((Loc)instance).Key = (string)Value;
	}

	private object get_5_ColorPickerButton_Color(object instance)
	{
		return ((ColorPickerButton)instance).Color;
	}

	private void set_5_ColorPickerButton_Color(object instance, object Value)
	{
		((ColorPickerButton)instance).Color = (Windows.UI.Color)Value;
	}

	private object get_6_ColorPickerButton_Header(object instance)
	{
		return ((ColorPickerButton)instance).Header;
	}

	private void set_6_ColorPickerButton_Header(object instance, object Value)
	{
		((ColorPickerButton)instance).Header = (string)Value;
	}

	private object get_7_AcrylicBrush_TintColor(object instance)
	{
		return ((AcrylicBrush)instance).TintColor;
	}

	private void set_7_AcrylicBrush_TintColor(object instance, object Value)
	{
		((AcrylicBrush)instance).TintColor = (Windows.UI.Color)Value;
	}

	private object get_8_AcrylicBrush_TintOpacity(object instance)
	{
		return ((AcrylicBrush)instance).TintOpacity;
	}

	private void set_8_AcrylicBrush_TintOpacity(object instance, object Value)
	{
		((AcrylicBrush)instance).TintOpacity = (double)Value;
	}

	private object get_9_AcrylicBrush_AlwaysUseFallback(object instance)
	{
		return ((AcrylicBrush)instance).AlwaysUseFallback;
	}

	private void set_9_AcrylicBrush_AlwaysUseFallback(object instance, object Value)
	{
		((AcrylicBrush)instance).AlwaysUseFallback = (bool)Value;
	}

	private object get_10_AcrylicBrush_TintLuminosityOpacity(object instance)
	{
		return ((AcrylicBrush)instance).TintLuminosityOpacity;
	}

	private void set_10_AcrylicBrush_TintLuminosityOpacity(object instance, object Value)
	{
		((AcrylicBrush)instance).TintLuminosityOpacity = (double?)Value;
	}

	private object get_11_AcrylicBrush_TintTransitionDuration(object instance)
	{
		return ((AcrylicBrush)instance).TintTransitionDuration;
	}

	private void set_11_AcrylicBrush_TintTransitionDuration(object instance, object Value)
	{
		((AcrylicBrush)instance).TintTransitionDuration = (TimeSpan)Value;
	}

	private object get_12_InfoBar_Content(object instance)
	{
		return ((InfoBar)instance).Content;
	}

	private void set_12_InfoBar_Content(object instance, object Value)
	{
		((InfoBar)instance).Content = Value;
	}

	private object get_13_InfoBar_IsOpen(object instance)
	{
		return ((InfoBar)instance).IsOpen;
	}

	private void set_13_InfoBar_IsOpen(object instance, object Value)
	{
		((InfoBar)instance).IsOpen = (bool)Value;
	}

	private object get_14_InfoBar_IsClosable(object instance)
	{
		return ((InfoBar)instance).IsClosable;
	}

	private void set_14_InfoBar_IsClosable(object instance, object Value)
	{
		((InfoBar)instance).IsClosable = (bool)Value;
	}

	private object get_15_InfoBar_Message(object instance)
	{
		return ((InfoBar)instance).Message;
	}

	private void set_15_InfoBar_Message(object instance, object Value)
	{
		((InfoBar)instance).Message = (string)Value;
	}

	private object get_16_InfoBar_Severity(object instance)
	{
		return ((InfoBar)instance).Severity;
	}

	private void set_16_InfoBar_Severity(object instance, object Value)
	{
		((InfoBar)instance).Severity = (InfoBarSeverity)Value;
	}

	private object get_17_InfoBar_ActionButton(object instance)
	{
		return ((InfoBar)instance).ActionButton;
	}

	private void set_17_InfoBar_ActionButton(object instance, object Value)
	{
		((InfoBar)instance).ActionButton = (ButtonBase)Value;
	}

	private object get_18_InfoBar_CloseButtonCommand(object instance)
	{
		return ((InfoBar)instance).CloseButtonCommand;
	}

	private void set_18_InfoBar_CloseButtonCommand(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonCommand = (ICommand)Value;
	}

	private object get_19_InfoBar_CloseButtonCommandParameter(object instance)
	{
		return ((InfoBar)instance).CloseButtonCommandParameter;
	}

	private void set_19_InfoBar_CloseButtonCommandParameter(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonCommandParameter = Value;
	}

	private object get_20_InfoBar_CloseButtonStyle(object instance)
	{
		return ((InfoBar)instance).CloseButtonStyle;
	}

	private void set_20_InfoBar_CloseButtonStyle(object instance, object Value)
	{
		((InfoBar)instance).CloseButtonStyle = (Style)Value;
	}

	private object get_21_InfoBar_ContentTemplate(object instance)
	{
		return ((InfoBar)instance).ContentTemplate;
	}

	private void set_21_InfoBar_ContentTemplate(object instance, object Value)
	{
		((InfoBar)instance).ContentTemplate = (DataTemplate)Value;
	}

	private object get_22_InfoBar_IconSource(object instance)
	{
		return ((InfoBar)instance).IconSource;
	}

	private void set_22_InfoBar_IconSource(object instance, object Value)
	{
		((InfoBar)instance).IconSource = (IconSource)Value;
	}

	private object get_23_InfoBar_IsIconVisible(object instance)
	{
		return ((InfoBar)instance).IsIconVisible;
	}

	private void set_23_InfoBar_IsIconVisible(object instance, object Value)
	{
		((InfoBar)instance).IsIconVisible = (bool)Value;
	}

	private object get_24_InfoBar_TemplateSettings(object instance)
	{
		return ((InfoBar)instance).TemplateSettings;
	}

	private object get_25_InfoBar_Title(object instance)
	{
		return ((InfoBar)instance).Title;
	}

	private void set_25_InfoBar_Title(object instance, object Value)
	{
		((InfoBar)instance).Title = (string)Value;
	}

	private object get_26_NumberBox_Header(object instance)
	{
		return ((NumberBox)instance).Header;
	}

	private void set_26_NumberBox_Header(object instance, object Value)
	{
		((NumberBox)instance).Header = Value;
	}

	private object get_27_NumberBox_Value(object instance)
	{
		return ((NumberBox)instance).Value;
	}

	private void set_27_NumberBox_Value(object instance, object Value)
	{
		((NumberBox)instance).Value = (double)Value;
	}

	private object get_28_NumberBox_Minimum(object instance)
	{
		return ((NumberBox)instance).Minimum;
	}

	private void set_28_NumberBox_Minimum(object instance, object Value)
	{
		((NumberBox)instance).Minimum = (double)Value;
	}

	private object get_29_NumberBox_Maximum(object instance)
	{
		return ((NumberBox)instance).Maximum;
	}

	private void set_29_NumberBox_Maximum(object instance, object Value)
	{
		((NumberBox)instance).Maximum = (double)Value;
	}

	private object get_30_NumberBox_SpinButtonPlacementMode(object instance)
	{
		return ((NumberBox)instance).SpinButtonPlacementMode;
	}

	private void set_30_NumberBox_SpinButtonPlacementMode(object instance, object Value)
	{
		((NumberBox)instance).SpinButtonPlacementMode = (NumberBoxSpinButtonPlacementMode)Value;
	}

	private object get_31_NumberBox_AcceptsExpression(object instance)
	{
		return ((NumberBox)instance).AcceptsExpression;
	}

	private void set_31_NumberBox_AcceptsExpression(object instance, object Value)
	{
		((NumberBox)instance).AcceptsExpression = (bool)Value;
	}

	private object get_32_NumberBox_Description(object instance)
	{
		return ((NumberBox)instance).Description;
	}

	private void set_32_NumberBox_Description(object instance, object Value)
	{
		((NumberBox)instance).Description = Value;
	}

	private object get_33_NumberBox_HeaderTemplate(object instance)
	{
		return ((NumberBox)instance).HeaderTemplate;
	}

	private void set_33_NumberBox_HeaderTemplate(object instance, object Value)
	{
		((NumberBox)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_34_NumberBox_IsWrapEnabled(object instance)
	{
		return ((NumberBox)instance).IsWrapEnabled;
	}

	private void set_34_NumberBox_IsWrapEnabled(object instance, object Value)
	{
		((NumberBox)instance).IsWrapEnabled = (bool)Value;
	}

	private object get_35_NumberBox_LargeChange(object instance)
	{
		return ((NumberBox)instance).LargeChange;
	}

	private void set_35_NumberBox_LargeChange(object instance, object Value)
	{
		((NumberBox)instance).LargeChange = (double)Value;
	}

	private object get_36_NumberBox_NumberFormatter(object instance)
	{
		return ((NumberBox)instance).NumberFormatter;
	}

	private void set_36_NumberBox_NumberFormatter(object instance, object Value)
	{
		((NumberBox)instance).NumberFormatter = (INumberFormatter2)Value;
	}

	private object get_37_NumberBox_PlaceholderText(object instance)
	{
		return ((NumberBox)instance).PlaceholderText;
	}

	private void set_37_NumberBox_PlaceholderText(object instance, object Value)
	{
		((NumberBox)instance).PlaceholderText = (string)Value;
	}

	private object get_38_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus(object instance)
	{
		return ((NumberBox)instance).PreventKeyboardDisplayOnProgrammaticFocus;
	}

	private void set_38_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus(object instance, object Value)
	{
		((NumberBox)instance).PreventKeyboardDisplayOnProgrammaticFocus = (bool)Value;
	}

	private object get_39_NumberBox_SelectionFlyout(object instance)
	{
		return ((NumberBox)instance).SelectionFlyout;
	}

	private void set_39_NumberBox_SelectionFlyout(object instance, object Value)
	{
		((NumberBox)instance).SelectionFlyout = (FlyoutBase)Value;
	}

	private object get_40_NumberBox_SelectionHighlightColor(object instance)
	{
		return ((NumberBox)instance).SelectionHighlightColor;
	}

	private void set_40_NumberBox_SelectionHighlightColor(object instance, object Value)
	{
		((NumberBox)instance).SelectionHighlightColor = (SolidColorBrush)Value;
	}

	private object get_41_NumberBox_SmallChange(object instance)
	{
		return ((NumberBox)instance).SmallChange;
	}

	private void set_41_NumberBox_SmallChange(object instance, object Value)
	{
		((NumberBox)instance).SmallChange = (double)Value;
	}

	private object get_42_NumberBox_Text(object instance)
	{
		return ((NumberBox)instance).Text;
	}

	private void set_42_NumberBox_Text(object instance, object Value)
	{
		((NumberBox)instance).Text = (string)Value;
	}

	private object get_43_NumberBox_TextReadingOrder(object instance)
	{
		return ((NumberBox)instance).TextReadingOrder;
	}

	private void set_43_NumberBox_TextReadingOrder(object instance, object Value)
	{
		((NumberBox)instance).TextReadingOrder = (TextReadingOrder)Value;
	}

	private object get_44_NumberBox_ValidationMode(object instance)
	{
		return ((NumberBox)instance).ValidationMode;
	}

	private void set_44_NumberBox_ValidationMode(object instance, object Value)
	{
		((NumberBox)instance).ValidationMode = (NumberBoxValidationMode)Value;
	}

	private object get_45_Expander_Header(object instance)
	{
		return ((Expander)instance).Header;
	}

	private void set_45_Expander_Header(object instance, object Value)
	{
		((Expander)instance).Header = Value;
	}

	private object get_46_Expander_IsExpanded(object instance)
	{
		return ((Expander)instance).IsExpanded;
	}

	private void set_46_Expander_IsExpanded(object instance, object Value)
	{
		((Expander)instance).IsExpanded = (bool)Value;
	}

	private object get_47_Expander_ExpandDirection(object instance)
	{
		return ((Expander)instance).ExpandDirection;
	}

	private void set_47_Expander_ExpandDirection(object instance, object Value)
	{
		((Expander)instance).ExpandDirection = (ExpandDirection)Value;
	}

	private object get_48_Expander_HeaderTemplate(object instance)
	{
		return ((Expander)instance).HeaderTemplate;
	}

	private void set_48_Expander_HeaderTemplate(object instance, object Value)
	{
		((Expander)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_49_Expander_HeaderTemplateSelector(object instance)
	{
		return ((Expander)instance).HeaderTemplateSelector;
	}

	private void set_49_Expander_HeaderTemplateSelector(object instance, object Value)
	{
		((Expander)instance).HeaderTemplateSelector = (DataTemplateSelector)Value;
	}

	private object get_50_Expander_TemplateSettings(object instance)
	{
		return ((Expander)instance).TemplateSettings;
	}

	private object get_51_ImageSourcePanel_ViewModel(object instance)
	{
		return ((ImageSourcePanel)instance).ViewModel;
	}

	private object get_52_SpeedGraph_BackgroundMode(object instance)
	{
		return ((SpeedGraph)instance).BackgroundMode;
	}

	private void set_52_SpeedGraph_BackgroundMode(object instance, object Value)
	{
		((SpeedGraph)instance).BackgroundMode = (SpeedGraphBackgroundMode)Value;
	}

	private object get_53_SpeedGraph_BackgroundShapeDistance(object instance)
	{
		return ((SpeedGraph)instance).BackgroundShapeDistance;
	}

	private void set_53_SpeedGraph_BackgroundShapeDistance(object instance, object Value)
	{
		((SpeedGraph)instance).BackgroundShapeDistance = (int)Value;
	}

	private object get_54_SpeedGraph_SpeedLineVisibility(object instance)
	{
		return ((SpeedGraph)instance).SpeedLineVisibility;
	}

	private void set_54_SpeedGraph_SpeedLineVisibility(object instance, object Value)
	{
		((SpeedGraph)instance).SpeedLineVisibility = (Visibility)Value;
	}

	private object get_55_SpeedGraph_SpeedTextVisibility(object instance)
	{
		return ((SpeedGraph)instance).SpeedTextVisibility;
	}

	private void set_55_SpeedGraph_SpeedTextVisibility(object instance, object Value)
	{
		((SpeedGraph)instance).SpeedTextVisibility = (Visibility)Value;
	}

	private object get_56_SpeedGraph_SpeedText(object instance)
	{
		return ((SpeedGraph)instance).SpeedText;
	}

	private void set_56_SpeedGraph_SpeedText(object instance, object Value)
	{
		((SpeedGraph)instance).SpeedText = (string)Value;
	}

	private object get_57_SpeedGraph_NoDataText(object instance)
	{
		return ((SpeedGraph)instance).NoDataText;
	}

	private void set_57_SpeedGraph_NoDataText(object instance, object Value)
	{
		((SpeedGraph)instance).NoDataText = (string)Value;
	}

	private object get_58_SpeedGraph_AutoUpdateSpeedText(object instance)
	{
		return ((SpeedGraph)instance).AutoUpdateSpeedText;
	}

	private void set_58_SpeedGraph_AutoUpdateSpeedText(object instance, object Value)
	{
		((SpeedGraph)instance).AutoUpdateSpeedText = (bool)Value;
	}

	private object get_59_CanvasControl_ClearColor(object instance)
	{
		return ((CanvasControl)instance).ClearColor;
	}

	private void set_59_CanvasControl_ClearColor(object instance, object Value)
	{
		((CanvasControl)instance).ClearColor = (Windows.UI.Color)Value;
	}

	private object get_60_CanvasControl_CustomDevice(object instance)
	{
		return ((CanvasControl)instance).CustomDevice;
	}

	private void set_60_CanvasControl_CustomDevice(object instance, object Value)
	{
		((CanvasControl)instance).CustomDevice = (CanvasDevice)Value;
	}

	private object get_61_CanvasControl_Device(object instance)
	{
		return ((CanvasControl)instance).Device;
	}

	private object get_62_CanvasControl_Dpi(object instance)
	{
		return ((CanvasControl)instance).Dpi;
	}

	private object get_63_CanvasControl_DpiScale(object instance)
	{
		return ((CanvasControl)instance).DpiScale;
	}

	private void set_63_CanvasControl_DpiScale(object instance, object Value)
	{
		((CanvasControl)instance).DpiScale = (float)Value;
	}

	private object get_64_CanvasControl_ForceSoftwareRenderer(object instance)
	{
		return ((CanvasControl)instance).ForceSoftwareRenderer;
	}

	private void set_64_CanvasControl_ForceSoftwareRenderer(object instance, object Value)
	{
		((CanvasControl)instance).ForceSoftwareRenderer = (bool)Value;
	}

	private object get_65_CanvasControl_ReadyToDraw(object instance)
	{
		return ((CanvasControl)instance).ReadyToDraw;
	}

	private object get_66_CanvasControl_Size(object instance)
	{
		return ((CanvasControl)instance).Size;
	}

	private object get_67_CanvasControl_UseSharedDevice(object instance)
	{
		return ((CanvasControl)instance).UseSharedDevice;
	}

	private void set_67_CanvasControl_UseSharedDevice(object instance, object Value)
	{
		((CanvasControl)instance).UseSharedDevice = (bool)Value;
	}

	private object get_68_WindowEx_WindowContent(object instance)
	{
		return ((WindowEx)instance).WindowContent;
	}

	private void set_68_WindowEx_WindowContent(object instance, object Value)
	{
		((WindowEx)instance).WindowContent = Value;
	}

	private object get_69_WindowEx_Title(object instance)
	{
		return ((WindowEx)instance).Title;
	}

	private void set_69_WindowEx_Title(object instance, object Value)
	{
		((WindowEx)instance).Title = (string)Value;
	}

	private object get_70_WindowEx_Width(object instance)
	{
		return ((WindowEx)instance).Width;
	}

	private void set_70_WindowEx_Width(object instance, object Value)
	{
		((WindowEx)instance).Width = (double)Value;
	}

	private object get_71_WindowEx_Height(object instance)
	{
		return ((WindowEx)instance).Height;
	}

	private void set_71_WindowEx_Height(object instance, object Value)
	{
		((WindowEx)instance).Height = (double)Value;
	}

	private object get_72_WindowEx_MinWidth(object instance)
	{
		return ((WindowEx)instance).MinWidth;
	}

	private void set_72_WindowEx_MinWidth(object instance, object Value)
	{
		((WindowEx)instance).MinWidth = (double)Value;
	}

	private object get_73_WindowEx_MinHeight(object instance)
	{
		return ((WindowEx)instance).MinHeight;
	}

	private void set_73_WindowEx_MinHeight(object instance, object Value)
	{
		((WindowEx)instance).MinHeight = (double)Value;
	}

	private object get_74_WindowEx_IsMaximizable(object instance)
	{
		return ((WindowEx)instance).IsMaximizable;
	}

	private void set_74_WindowEx_IsMaximizable(object instance, object Value)
	{
		((WindowEx)instance).IsMaximizable = (bool)Value;
	}

	private object get_75_WindowEx_IsMinimizable(object instance)
	{
		return ((WindowEx)instance).IsMinimizable;
	}

	private void set_75_WindowEx_IsMinimizable(object instance, object Value)
	{
		((WindowEx)instance).IsMinimizable = (bool)Value;
	}

	private object get_76_WindowEx_IsResizable(object instance)
	{
		return ((WindowEx)instance).IsResizable;
	}

	private void set_76_WindowEx_IsResizable(object instance, object Value)
	{
		((WindowEx)instance).IsResizable = (bool)Value;
	}

	private object get_77_WindowEx_AppWindow(object instance)
	{
		return ((WindowEx)instance).AppWindow;
	}

	private object get_78_WindowEx_TaskBarIcon(object instance)
	{
		return ((WindowEx)instance).TaskBarIcon;
	}

	private void set_78_WindowEx_TaskBarIcon(object instance, object Value)
	{
		((WindowEx)instance).TaskBarIcon = (WinUIEx.Icon)Value;
	}

	private object get_79_WindowEx_PersistenceId(object instance)
	{
		return ((WindowEx)instance).PersistenceId;
	}

	private void set_79_WindowEx_PersistenceId(object instance, object Value)
	{
		((WindowEx)instance).PersistenceId = (string)Value;
	}

	private object get_80_WindowEx_IsTitleBarVisible(object instance)
	{
		return ((WindowEx)instance).IsTitleBarVisible;
	}

	private void set_80_WindowEx_IsTitleBarVisible(object instance, object Value)
	{
		((WindowEx)instance).IsTitleBarVisible = (bool)Value;
	}

	private object get_81_WindowEx_IsVisibleInTray(object instance)
	{
		return ((WindowEx)instance).IsVisibleInTray;
	}

	private void set_81_WindowEx_IsVisibleInTray(object instance, object Value)
	{
		((WindowEx)instance).IsVisibleInTray = (bool)Value;
	}

	private object get_82_WindowEx_WindowState(object instance)
	{
		return ((WindowEx)instance).WindowState;
	}

	private void set_82_WindowEx_WindowState(object instance, object Value)
	{
		((WindowEx)instance).WindowState = (WindowState)Value;
	}

	private object get_83_WindowEx_IsShownInSwitchers(object instance)
	{
		return ((WindowEx)instance).IsShownInSwitchers;
	}

	private void set_83_WindowEx_IsShownInSwitchers(object instance, object Value)
	{
		((WindowEx)instance).IsShownInSwitchers = (bool)Value;
	}

	private object get_84_WindowEx_IsAlwaysOnTop(object instance)
	{
		return ((WindowEx)instance).IsAlwaysOnTop;
	}

	private void set_84_WindowEx_IsAlwaysOnTop(object instance, object Value)
	{
		((WindowEx)instance).IsAlwaysOnTop = (bool)Value;
	}

	private object get_85_WindowEx_Presenter(object instance)
	{
		return ((WindowEx)instance).Presenter;
	}

	private object get_86_WindowEx_PresenterKind(object instance)
	{
		return ((WindowEx)instance).PresenterKind;
	}

	private void set_86_WindowEx_PresenterKind(object instance, object Value)
	{
		((WindowEx)instance).PresenterKind = (AppWindowPresenterKind)Value;
	}

	private object get_87_WindowEx_MaxWidth(object instance)
	{
		return ((WindowEx)instance).MaxWidth;
	}

	private void set_87_WindowEx_MaxWidth(object instance, object Value)
	{
		((WindowEx)instance).MaxWidth = (double)Value;
	}

	private object get_88_WindowEx_MaxHeight(object instance)
	{
		return ((WindowEx)instance).MaxHeight;
	}

	private void set_88_WindowEx_MaxHeight(object instance, object Value)
	{
		((WindowEx)instance).MaxHeight = (double)Value;
	}

	private object get_89_WindowEx_Backdrop(object instance)
	{
		return ((WindowEx)instance).Backdrop;
	}

	private void set_89_WindowEx_Backdrop(object instance, object Value)
	{
		((WindowEx)instance).Backdrop = (WinUIEx.SystemBackdrop)Value;
	}

	private object get_90_TaskbarIcon_IconSource(object instance)
	{
		return ((TaskbarIcon)instance).IconSource;
	}

	private void set_90_TaskbarIcon_IconSource(object instance, object Value)
	{
		((TaskbarIcon)instance).IconSource = (ImageSource)Value;
	}

	private object get_91_TaskbarIcon_ToolTipText(object instance)
	{
		return ((TaskbarIcon)instance).ToolTipText;
	}

	private void set_91_TaskbarIcon_ToolTipText(object instance, object Value)
	{
		((TaskbarIcon)instance).ToolTipText = (string)Value;
	}

	private object get_92_TaskbarIcon_LeftClickCommand(object instance)
	{
		return ((TaskbarIcon)instance).LeftClickCommand;
	}

	private void set_92_TaskbarIcon_LeftClickCommand(object instance, object Value)
	{
		((TaskbarIcon)instance).LeftClickCommand = (ICommand)Value;
	}

	private object get_93_TaskbarIcon_DoubleClickCommand(object instance)
	{
		return ((TaskbarIcon)instance).DoubleClickCommand;
	}

	private void set_93_TaskbarIcon_DoubleClickCommand(object instance, object Value)
	{
		((TaskbarIcon)instance).DoubleClickCommand = (ICommand)Value;
	}

	private object get_94_TaskbarIcon_RightClickCommand(object instance)
	{
		return ((TaskbarIcon)instance).RightClickCommand;
	}

	private void set_94_TaskbarIcon_RightClickCommand(object instance, object Value)
	{
		((TaskbarIcon)instance).RightClickCommand = (ICommand)Value;
	}

	private object get_95_TaskbarIcon_TrayIcon(object instance)
	{
		return ((TaskbarIcon)instance).TrayIcon;
	}

	private object get_96_TaskbarIcon_IsCreated(object instance)
	{
		return ((TaskbarIcon)instance).IsCreated;
	}

	private object get_97_TaskbarIcon_IsDisposed(object instance)
	{
		return ((TaskbarIcon)instance).IsDisposed;
	}

	private object get_98_TaskbarIcon_SupportsCustomToolTips(object instance)
	{
		return ((TaskbarIcon)instance).SupportsCustomToolTips;
	}

	private object get_99_TaskbarIcon_NoLeftClickDelay(object instance)
	{
		return ((TaskbarIcon)instance).NoLeftClickDelay;
	}

	private void set_99_TaskbarIcon_NoLeftClickDelay(object instance, object Value)
	{
		((TaskbarIcon)instance).NoLeftClickDelay = (bool)Value;
	}

	private object get_100_TaskbarIcon_DoubleClickCommandParameter(object instance)
	{
		return ((TaskbarIcon)instance).DoubleClickCommandParameter;
	}

	private void set_100_TaskbarIcon_DoubleClickCommandParameter(object instance, object Value)
	{
		((TaskbarIcon)instance).DoubleClickCommandParameter = Value;
	}

	private object get_101_TaskbarIcon_LeftClickCommandParameter(object instance)
	{
		return ((TaskbarIcon)instance).LeftClickCommandParameter;
	}

	private void set_101_TaskbarIcon_LeftClickCommandParameter(object instance, object Value)
	{
		((TaskbarIcon)instance).LeftClickCommandParameter = Value;
	}

	private object get_102_TaskbarIcon_RightClickCommandParameter(object instance)
	{
		return ((TaskbarIcon)instance).RightClickCommandParameter;
	}

	private void set_102_TaskbarIcon_RightClickCommandParameter(object instance, object Value)
	{
		((TaskbarIcon)instance).RightClickCommandParameter = Value;
	}

	private object get_103_TaskbarIcon_MiddleClickCommand(object instance)
	{
		return ((TaskbarIcon)instance).MiddleClickCommand;
	}

	private void set_103_TaskbarIcon_MiddleClickCommand(object instance, object Value)
	{
		((TaskbarIcon)instance).MiddleClickCommand = (ICommand)Value;
	}

	private object get_104_TaskbarIcon_MiddleClickCommandParameter(object instance)
	{
		return ((TaskbarIcon)instance).MiddleClickCommandParameter;
	}

	private void set_104_TaskbarIcon_MiddleClickCommandParameter(object instance, object Value)
	{
		((TaskbarIcon)instance).MiddleClickCommandParameter = Value;
	}

	private object get_105_TaskbarIcon_MenuActivation(object instance)
	{
		return ((TaskbarIcon)instance).MenuActivation;
	}

	private void set_105_TaskbarIcon_MenuActivation(object instance, object Value)
	{
		((TaskbarIcon)instance).MenuActivation = (PopupActivationMode)Value;
	}

	private object get_106_TaskbarIcon_ContextMenuMode(object instance)
	{
		return ((TaskbarIcon)instance).ContextMenuMode;
	}

	private void set_106_TaskbarIcon_ContextMenuMode(object instance, object Value)
	{
		((TaskbarIcon)instance).ContextMenuMode = (ContextMenuMode)Value;
	}

	private object get_107_TaskbarIcon_PopupActivation(object instance)
	{
		return ((TaskbarIcon)instance).PopupActivation;
	}

	private void set_107_TaskbarIcon_PopupActivation(object instance, object Value)
	{
		((TaskbarIcon)instance).PopupActivation = (PopupActivationMode)Value;
	}

	private object get_108_TaskbarIcon_TrayPopup(object instance)
	{
		return ((TaskbarIcon)instance).TrayPopup;
	}

	private void set_108_TaskbarIcon_TrayPopup(object instance, object Value)
	{
		((TaskbarIcon)instance).TrayPopup = (UIElement)Value;
	}

	private object get_109_TaskbarIcon_TrayPopupResolved(object instance)
	{
		return ((TaskbarIcon)instance).TrayPopupResolved;
	}

	private object get_110_TaskbarIcon_PopupPlacement(object instance)
	{
		return ((TaskbarIcon)instance).PopupPlacement;
	}

	private void set_110_TaskbarIcon_PopupPlacement(object instance, object Value)
	{
		((TaskbarIcon)instance).PopupPlacement = (PlacementMode)Value;
	}

	private object get_111_TaskbarIcon_PopupOffset(object instance)
	{
		return ((TaskbarIcon)instance).PopupOffset;
	}

	private void set_111_TaskbarIcon_PopupOffset(object instance, object Value)
	{
		((TaskbarIcon)instance).PopupOffset = (Thickness)Value;
	}

	private object get_112_TaskbarIcon_Id(object instance)
	{
		return ((TaskbarIcon)instance).Id;
	}

	private void set_112_TaskbarIcon_Id(object instance, object Value)
	{
		((TaskbarIcon)instance).Id = (Guid)Value;
	}

	private object get_113_TaskbarIcon_CustomName(object instance)
	{
		return ((TaskbarIcon)instance).CustomName;
	}

	private void set_113_TaskbarIcon_CustomName(object instance, object Value)
	{
		((TaskbarIcon)instance).CustomName = (string)Value;
	}

	private object get_114_TaskbarIcon_Icon(object instance)
	{
		return ((TaskbarIcon)instance).Icon;
	}

	private void set_114_TaskbarIcon_Icon(object instance, object Value)
	{
		((TaskbarIcon)instance).Icon = (System.Drawing.Icon)Value;
	}

	private object get_115_TaskbarIcon_TrayToolTip(object instance)
	{
		return ((TaskbarIcon)instance).TrayToolTip;
	}

	private void set_115_TaskbarIcon_TrayToolTip(object instance, object Value)
	{
		((TaskbarIcon)instance).TrayToolTip = (UIElement)Value;
	}

	private object get_116_TaskbarIcon_TrayToolTipResolved(object instance)
	{
		return ((TaskbarIcon)instance).TrayToolTipResolved;
	}

	private object get_117_TaskbarIcon_ParentTaskbarIcon(object instance)
	{
		return TaskbarIcon.GetParentTaskbarIcon((DependencyObject)instance);
	}

	private void set_117_TaskbarIcon_ParentTaskbarIcon(object instance, object Value)
	{
		TaskbarIcon.SetParentTaskbarIcon((DependencyObject)instance, (TaskbarIcon)Value);
	}

	private object get_118_NavigationView_PaneDisplayMode(object instance)
	{
		return ((NavigationView)instance).PaneDisplayMode;
	}

	private void set_118_NavigationView_PaneDisplayMode(object instance, object Value)
	{
		((NavigationView)instance).PaneDisplayMode = (NavigationViewPaneDisplayMode)Value;
	}

	private object get_119_NavigationView_IsPaneOpen(object instance)
	{
		return ((NavigationView)instance).IsPaneOpen;
	}

	private void set_119_NavigationView_IsPaneOpen(object instance, object Value)
	{
		((NavigationView)instance).IsPaneOpen = (bool)Value;
	}

	private object get_120_NavigationView_IsBackButtonVisible(object instance)
	{
		return ((NavigationView)instance).IsBackButtonVisible;
	}

	private void set_120_NavigationView_IsBackButtonVisible(object instance, object Value)
	{
		((NavigationView)instance).IsBackButtonVisible = (NavigationViewBackButtonVisible)Value;
	}

	private object get_121_NavigationView_IsSettingsVisible(object instance)
	{
		return ((NavigationView)instance).IsSettingsVisible;
	}

	private void set_121_NavigationView_IsSettingsVisible(object instance, object Value)
	{
		((NavigationView)instance).IsSettingsVisible = (bool)Value;
	}

	private object get_122_NavigationView_IsPaneToggleButtonVisible(object instance)
	{
		return ((NavigationView)instance).IsPaneToggleButtonVisible;
	}

	private void set_122_NavigationView_IsPaneToggleButtonVisible(object instance, object Value)
	{
		((NavigationView)instance).IsPaneToggleButtonVisible = (bool)Value;
	}

	private object get_123_NavigationView_OpenPaneLength(object instance)
	{
		return ((NavigationView)instance).OpenPaneLength;
	}

	private void set_123_NavigationView_OpenPaneLength(object instance, object Value)
	{
		((NavigationView)instance).OpenPaneLength = (double)Value;
	}

	private object get_124_NavigationView_CompactPaneLength(object instance)
	{
		return ((NavigationView)instance).CompactPaneLength;
	}

	private void set_124_NavigationView_CompactPaneLength(object instance, object Value)
	{
		((NavigationView)instance).CompactPaneLength = (double)Value;
	}

	private object get_125_NavigationView_PaneHeader(object instance)
	{
		return ((NavigationView)instance).PaneHeader;
	}

	private void set_125_NavigationView_PaneHeader(object instance, object Value)
	{
		((NavigationView)instance).PaneHeader = (UIElement)Value;
	}

	private object get_126_NavigationView_MenuItems(object instance)
	{
		return ((NavigationView)instance).MenuItems;
	}

	private object get_127_NavigationView_PaneFooter(object instance)
	{
		return ((NavigationView)instance).PaneFooter;
	}

	private void set_127_NavigationView_PaneFooter(object instance, object Value)
	{
		((NavigationView)instance).PaneFooter = (UIElement)Value;
	}

	private object get_128_NavigationView_FooterMenuItems(object instance)
	{
		return ((NavigationView)instance).FooterMenuItems;
	}

	private object get_129_NavigationView_AlwaysShowHeader(object instance)
	{
		return ((NavigationView)instance).AlwaysShowHeader;
	}

	private void set_129_NavigationView_AlwaysShowHeader(object instance, object Value)
	{
		((NavigationView)instance).AlwaysShowHeader = (bool)Value;
	}

	private object get_130_NavigationView_AutoSuggestBox(object instance)
	{
		return ((NavigationView)instance).AutoSuggestBox;
	}

	private void set_130_NavigationView_AutoSuggestBox(object instance, object Value)
	{
		((NavigationView)instance).AutoSuggestBox = (AutoSuggestBox)Value;
	}

	private object get_131_NavigationView_CompactModeThresholdWidth(object instance)
	{
		return ((NavigationView)instance).CompactModeThresholdWidth;
	}

	private void set_131_NavigationView_CompactModeThresholdWidth(object instance, object Value)
	{
		((NavigationView)instance).CompactModeThresholdWidth = (double)Value;
	}

	private object get_132_NavigationView_ContentOverlay(object instance)
	{
		return ((NavigationView)instance).ContentOverlay;
	}

	private void set_132_NavigationView_ContentOverlay(object instance, object Value)
	{
		((NavigationView)instance).ContentOverlay = (UIElement)Value;
	}

	private object get_133_NavigationView_DisplayMode(object instance)
	{
		return ((NavigationView)instance).DisplayMode;
	}

	private object get_134_NavigationView_ExpandedModeThresholdWidth(object instance)
	{
		return ((NavigationView)instance).ExpandedModeThresholdWidth;
	}

	private void set_134_NavigationView_ExpandedModeThresholdWidth(object instance, object Value)
	{
		((NavigationView)instance).ExpandedModeThresholdWidth = (double)Value;
	}

	private object get_135_NavigationView_FooterMenuItemsSource(object instance)
	{
		return ((NavigationView)instance).FooterMenuItemsSource;
	}

	private void set_135_NavigationView_FooterMenuItemsSource(object instance, object Value)
	{
		((NavigationView)instance).FooterMenuItemsSource = Value;
	}

	private object get_136_NavigationView_Header(object instance)
	{
		return ((NavigationView)instance).Header;
	}

	private void set_136_NavigationView_Header(object instance, object Value)
	{
		((NavigationView)instance).Header = Value;
	}

	private object get_137_NavigationView_HeaderTemplate(object instance)
	{
		return ((NavigationView)instance).HeaderTemplate;
	}

	private void set_137_NavigationView_HeaderTemplate(object instance, object Value)
	{
		((NavigationView)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_138_NavigationView_IsBackEnabled(object instance)
	{
		return ((NavigationView)instance).IsBackEnabled;
	}

	private void set_138_NavigationView_IsBackEnabled(object instance, object Value)
	{
		((NavigationView)instance).IsBackEnabled = (bool)Value;
	}

	private object get_139_NavigationView_IsPaneVisible(object instance)
	{
		return ((NavigationView)instance).IsPaneVisible;
	}

	private void set_139_NavigationView_IsPaneVisible(object instance, object Value)
	{
		((NavigationView)instance).IsPaneVisible = (bool)Value;
	}

	private object get_140_NavigationView_IsTitleBarAutoPaddingEnabled(object instance)
	{
		return ((NavigationView)instance).IsTitleBarAutoPaddingEnabled;
	}

	private void set_140_NavigationView_IsTitleBarAutoPaddingEnabled(object instance, object Value)
	{
		((NavigationView)instance).IsTitleBarAutoPaddingEnabled = (bool)Value;
	}

	private object get_141_NavigationView_MenuItemContainerStyle(object instance)
	{
		return ((NavigationView)instance).MenuItemContainerStyle;
	}

	private void set_141_NavigationView_MenuItemContainerStyle(object instance, object Value)
	{
		((NavigationView)instance).MenuItemContainerStyle = (Style)Value;
	}

	private object get_142_NavigationView_MenuItemContainerStyleSelector(object instance)
	{
		return ((NavigationView)instance).MenuItemContainerStyleSelector;
	}

	private void set_142_NavigationView_MenuItemContainerStyleSelector(object instance, object Value)
	{
		((NavigationView)instance).MenuItemContainerStyleSelector = (StyleSelector)Value;
	}

	private object get_143_NavigationView_MenuItemTemplate(object instance)
	{
		return ((NavigationView)instance).MenuItemTemplate;
	}

	private void set_143_NavigationView_MenuItemTemplate(object instance, object Value)
	{
		((NavigationView)instance).MenuItemTemplate = (DataTemplate)Value;
	}

	private object get_144_NavigationView_MenuItemTemplateSelector(object instance)
	{
		return ((NavigationView)instance).MenuItemTemplateSelector;
	}

	private void set_144_NavigationView_MenuItemTemplateSelector(object instance, object Value)
	{
		((NavigationView)instance).MenuItemTemplateSelector = (DataTemplateSelector)Value;
	}

	private object get_145_NavigationView_MenuItemsSource(object instance)
	{
		return ((NavigationView)instance).MenuItemsSource;
	}

	private void set_145_NavigationView_MenuItemsSource(object instance, object Value)
	{
		((NavigationView)instance).MenuItemsSource = Value;
	}

	private object get_146_NavigationView_OverflowLabelMode(object instance)
	{
		return ((NavigationView)instance).OverflowLabelMode;
	}

	private void set_146_NavigationView_OverflowLabelMode(object instance, object Value)
	{
		((NavigationView)instance).OverflowLabelMode = (NavigationViewOverflowLabelMode)Value;
	}

	private object get_147_NavigationView_PaneCustomContent(object instance)
	{
		return ((NavigationView)instance).PaneCustomContent;
	}

	private void set_147_NavigationView_PaneCustomContent(object instance, object Value)
	{
		((NavigationView)instance).PaneCustomContent = (UIElement)Value;
	}

	private object get_148_NavigationView_PaneTitle(object instance)
	{
		return ((NavigationView)instance).PaneTitle;
	}

	private void set_148_NavigationView_PaneTitle(object instance, object Value)
	{
		((NavigationView)instance).PaneTitle = (string)Value;
	}

	private object get_149_NavigationView_PaneToggleButtonStyle(object instance)
	{
		return ((NavigationView)instance).PaneToggleButtonStyle;
	}

	private void set_149_NavigationView_PaneToggleButtonStyle(object instance, object Value)
	{
		((NavigationView)instance).PaneToggleButtonStyle = (Style)Value;
	}

	private object get_150_NavigationView_SelectedItem(object instance)
	{
		return ((NavigationView)instance).SelectedItem;
	}

	private void set_150_NavigationView_SelectedItem(object instance, object Value)
	{
		((NavigationView)instance).SelectedItem = Value;
	}

	private object get_151_NavigationView_SelectionFollowsFocus(object instance)
	{
		return ((NavigationView)instance).SelectionFollowsFocus;
	}

	private void set_151_NavigationView_SelectionFollowsFocus(object instance, object Value)
	{
		((NavigationView)instance).SelectionFollowsFocus = (NavigationViewSelectionFollowsFocus)Value;
	}

	private object get_152_NavigationView_SettingsItem(object instance)
	{
		return ((NavigationView)instance).SettingsItem;
	}

	private object get_153_NavigationView_ShoulderNavigationEnabled(object instance)
	{
		return ((NavigationView)instance).ShoulderNavigationEnabled;
	}

	private void set_153_NavigationView_ShoulderNavigationEnabled(object instance, object Value)
	{
		((NavigationView)instance).ShoulderNavigationEnabled = (NavigationViewShoulderNavigationEnabled)Value;
	}

	private object get_154_NavigationView_TemplateSettings(object instance)
	{
		return ((NavigationView)instance).TemplateSettings;
	}

	private object get_155_ImageFadeInHelper_DurationMilliseconds(object instance)
	{
		return ImageFadeInHelper.GetDurationMilliseconds((DependencyObject)instance);
	}

	private void set_155_ImageFadeInHelper_DurationMilliseconds(object instance, object Value)
	{
		ImageFadeInHelper.SetDurationMilliseconds((DependencyObject)instance, (int)Value);
	}

	private object get_156_ImageFadeInHelper_EnableRetry(object instance)
	{
		return ImageFadeInHelper.GetEnableRetry((DependencyObject)instance);
	}

	private void set_156_ImageFadeInHelper_EnableRetry(object instance, object Value)
	{
		ImageFadeInHelper.SetEnableRetry((DependencyObject)instance, (bool)Value);
	}

	private object get_157_ImageFadeInHelper_MaxRetries(object instance)
	{
		return ImageFadeInHelper.GetMaxRetries((DependencyObject)instance);
	}

	private void set_157_ImageFadeInHelper_MaxRetries(object instance, object Value)
	{
		ImageFadeInHelper.SetMaxRetries((DependencyObject)instance, (int)Value);
	}

	private object get_158_ImageFadeInHelper_RetryDelayMilliseconds(object instance)
	{
		return ImageFadeInHelper.GetRetryDelayMilliseconds((DependencyObject)instance);
	}

	private void set_158_ImageFadeInHelper_RetryDelayMilliseconds(object instance, object Value)
	{
		ImageFadeInHelper.SetRetryDelayMilliseconds((DependencyObject)instance, (int)Value);
	}

	private object get_159_ImageFadeInHelper_FallbackSource(object instance)
	{
		return ImageFadeInHelper.GetFallbackSource((DependencyObject)instance);
	}

	private void set_159_ImageFadeInHelper_FallbackSource(object instance, object Value)
	{
		ImageFadeInHelper.SetFallbackSource((DependencyObject)instance, (ImageSource)Value);
	}

	private object get_160_CornerRadius_TopLeft(object instance)
	{
		return ((CornerRadius)instance).TopLeft;
	}

	private void set_160_CornerRadius_TopLeft(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.TopLeft = (double)Value;
	}

	private object get_161_CornerRadius_TopRight(object instance)
	{
		return ((CornerRadius)instance).TopRight;
	}

	private void set_161_CornerRadius_TopRight(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.TopRight = (double)Value;
	}

	private object get_162_CornerRadius_BottomRight(object instance)
	{
		return ((CornerRadius)instance).BottomRight;
	}

	private void set_162_CornerRadius_BottomRight(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.BottomRight = (double)Value;
	}

	private object get_163_CornerRadius_BottomLeft(object instance)
	{
		return ((CornerRadius)instance).BottomLeft;
	}

	private void set_163_CornerRadius_BottomLeft(object instance, object Value)
	{
		CornerRadius cornerRadius = (CornerRadius)instance;
		cornerRadius.BottomLeft = (double)Value;
	}

	private object get_164_Thickness_Left(object instance)
	{
		return ((Thickness)instance).Left;
	}

	private void set_164_Thickness_Left(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Left = (double)Value;
	}

	private object get_165_Thickness_Top(object instance)
	{
		return ((Thickness)instance).Top;
	}

	private void set_165_Thickness_Top(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Top = (double)Value;
	}

	private object get_166_Thickness_Right(object instance)
	{
		return ((Thickness)instance).Right;
	}

	private void set_166_Thickness_Right(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Right = (double)Value;
	}

	private object get_167_Thickness_Bottom(object instance)
	{
		return ((Thickness)instance).Bottom;
	}

	private void set_167_Thickness_Bottom(object instance, object Value)
	{
		Thickness thickness = (Thickness)instance;
		thickness.Bottom = (double)Value;
	}

	private object get_168_NavigationViewItem_Icon(object instance)
	{
		return ((NavigationViewItem)instance).Icon;
	}

	private void set_168_NavigationViewItem_Icon(object instance, object Value)
	{
		((NavigationViewItem)instance).Icon = (IconElement)Value;
	}

	private object get_169_NavigationViewItem_CompactPaneLength(object instance)
	{
		return ((NavigationViewItem)instance).CompactPaneLength;
	}

	private object get_170_NavigationViewItem_HasUnrealizedChildren(object instance)
	{
		return ((NavigationViewItem)instance).HasUnrealizedChildren;
	}

	private void set_170_NavigationViewItem_HasUnrealizedChildren(object instance, object Value)
	{
		((NavigationViewItem)instance).HasUnrealizedChildren = (bool)Value;
	}

	private object get_171_NavigationViewItem_InfoBadge(object instance)
	{
		return ((NavigationViewItem)instance).InfoBadge;
	}

	private void set_171_NavigationViewItem_InfoBadge(object instance, object Value)
	{
		((NavigationViewItem)instance).InfoBadge = (InfoBadge)Value;
	}

	private object get_172_NavigationViewItem_IsChildSelected(object instance)
	{
		return ((NavigationViewItem)instance).IsChildSelected;
	}

	private void set_172_NavigationViewItem_IsChildSelected(object instance, object Value)
	{
		((NavigationViewItem)instance).IsChildSelected = (bool)Value;
	}

	private object get_173_NavigationViewItem_IsExpanded(object instance)
	{
		return ((NavigationViewItem)instance).IsExpanded;
	}

	private void set_173_NavigationViewItem_IsExpanded(object instance, object Value)
	{
		((NavigationViewItem)instance).IsExpanded = (bool)Value;
	}

	private object get_174_NavigationViewItem_MenuItems(object instance)
	{
		return ((NavigationViewItem)instance).MenuItems;
	}

	private object get_175_NavigationViewItem_MenuItemsSource(object instance)
	{
		return ((NavigationViewItem)instance).MenuItemsSource;
	}

	private void set_175_NavigationViewItem_MenuItemsSource(object instance, object Value)
	{
		((NavigationViewItem)instance).MenuItemsSource = Value;
	}

	private object get_176_NavigationViewItem_SelectsOnInvoked(object instance)
	{
		return ((NavigationViewItem)instance).SelectsOnInvoked;
	}

	private void set_176_NavigationViewItem_SelectsOnInvoked(object instance, object Value)
	{
		((NavigationViewItem)instance).SelectsOnInvoked = (bool)Value;
	}

	private object get_177_PersonPicture_BadgeGlyph(object instance)
	{
		return ((PersonPicture)instance).BadgeGlyph;
	}

	private void set_177_PersonPicture_BadgeGlyph(object instance, object Value)
	{
		((PersonPicture)instance).BadgeGlyph = (string)Value;
	}

	private object get_178_PersonPicture_BadgeImageSource(object instance)
	{
		return ((PersonPicture)instance).BadgeImageSource;
	}

	private void set_178_PersonPicture_BadgeImageSource(object instance, object Value)
	{
		((PersonPicture)instance).BadgeImageSource = (ImageSource)Value;
	}

	private object get_179_PersonPicture_BadgeNumber(object instance)
	{
		return ((PersonPicture)instance).BadgeNumber;
	}

	private void set_179_PersonPicture_BadgeNumber(object instance, object Value)
	{
		((PersonPicture)instance).BadgeNumber = (int)Value;
	}

	private object get_180_PersonPicture_BadgeText(object instance)
	{
		return ((PersonPicture)instance).BadgeText;
	}

	private void set_180_PersonPicture_BadgeText(object instance, object Value)
	{
		((PersonPicture)instance).BadgeText = (string)Value;
	}

	private object get_181_PersonPicture_Contact(object instance)
	{
		return ((PersonPicture)instance).Contact;
	}

	private void set_181_PersonPicture_Contact(object instance, object Value)
	{
		((PersonPicture)instance).Contact = (Contact)Value;
	}

	private object get_182_PersonPicture_DisplayName(object instance)
	{
		return ((PersonPicture)instance).DisplayName;
	}

	private void set_182_PersonPicture_DisplayName(object instance, object Value)
	{
		((PersonPicture)instance).DisplayName = (string)Value;
	}

	private object get_183_PersonPicture_Initials(object instance)
	{
		return ((PersonPicture)instance).Initials;
	}

	private void set_183_PersonPicture_Initials(object instance, object Value)
	{
		((PersonPicture)instance).Initials = (string)Value;
	}

	private object get_184_PersonPicture_IsGroup(object instance)
	{
		return ((PersonPicture)instance).IsGroup;
	}

	private void set_184_PersonPicture_IsGroup(object instance, object Value)
	{
		((PersonPicture)instance).IsGroup = (bool)Value;
	}

	private object get_185_PersonPicture_PreferSmallImage(object instance)
	{
		return ((PersonPicture)instance).PreferSmallImage;
	}

	private void set_185_PersonPicture_PreferSmallImage(object instance, object Value)
	{
		((PersonPicture)instance).PreferSmallImage = (bool)Value;
	}

	private object get_186_PersonPicture_ProfilePicture(object instance)
	{
		return ((PersonPicture)instance).ProfilePicture;
	}

	private void set_186_PersonPicture_ProfilePicture(object instance, object Value)
	{
		((PersonPicture)instance).ProfilePicture = (ImageSource)Value;
	}

	private object get_187_PersonPicture_TemplateSettings(object instance)
	{
		return ((PersonPicture)instance).TemplateSettings;
	}

	private object get_188_MainWindow_CurrentGlobalBackground(object instance)
	{
		return ((MainWindow)instance).CurrentGlobalBackground;
	}

	private object get_189_MainWindow_IsAgreementShowing(object instance)
	{
		return ((MainWindow)instance).IsAgreementShowing;
	}

	private object get_190_MainWindow_ShowWindowCommand(object instance)
	{
		return ((MainWindow)instance).ShowWindowCommand;
	}

	private object get_191_MainWindow_ExitApplicationCommand(object instance)
	{
		return ((MainWindow)instance).ExitApplicationCommand;
	}

	private object get_192_MainWindow_ShowTrayMenuCommand(object instance)
	{
		return ((MainWindow)instance).ShowTrayMenuCommand;
	}

	private object get_193_ItemRarityBackground_Rarity(object instance)
	{
		return ((ItemRarityBackground)instance).Rarity;
	}

	private void set_193_ItemRarityBackground_Rarity(object instance, object Value)
	{
		((ItemRarityBackground)instance).Rarity = (int)Value;
	}

	private object get_194_ItemRarityBackground_BackgroundImageSource(object instance)
	{
		return ((ItemRarityBackground)instance).BackgroundImageSource;
	}

	private object get_195_ItemRarityBackground_FallbackBrush(object instance)
	{
		return ((ItemRarityBackground)instance).FallbackBrush;
	}

	private object get_196_CloudPasswordInput_Label(object instance)
	{
		return ((CloudPasswordInput)instance).Label;
	}

	private void set_196_CloudPasswordInput_Label(object instance, object Value)
	{
		((CloudPasswordInput)instance).Label = (string)Value;
	}

	private object get_197_CloudPasswordInput_PlaceholderText(object instance)
	{
		return ((CloudPasswordInput)instance).PlaceholderText;
	}

	private void set_197_CloudPasswordInput_PlaceholderText(object instance, object Value)
	{
		((CloudPasswordInput)instance).PlaceholderText = (string)Value;
	}

	private object get_198_CloudPasswordInput_Password(object instance)
	{
		return ((CloudPasswordInput)instance).Password;
	}

	private void set_198_CloudPasswordInput_Password(object instance, object Value)
	{
		((CloudPasswordInput)instance).Password = (string)Value;
	}

	private object get_199_RemoteImage_Source(object instance)
	{
		return ((RemoteImage)instance).Source;
	}

	private void set_199_RemoteImage_Source(object instance, object Value)
	{
		((RemoteImage)instance).Source = (string)Value;
	}

	private object get_200_AvatarCard_AvatarId(object instance)
	{
		return ((AvatarCard)instance).AvatarId;
	}

	private void set_200_AvatarCard_AvatarId(object instance, object Value)
	{
		((AvatarCard)instance).AvatarId = (int)Value;
	}

	private object get_201_AvatarCard_IconUrl(object instance)
	{
		return ((AvatarCard)instance).IconUrl;
	}

	private void set_201_AvatarCard_IconUrl(object instance, object Value)
	{
		((AvatarCard)instance).IconUrl = (string)Value;
	}

	private object get_202_AvatarCard_Level(object instance)
	{
		return ((AvatarCard)instance).Level;
	}

	private void set_202_AvatarCard_Level(object instance, object Value)
	{
		((AvatarCard)instance).Level = (int)Value;
	}

	private object get_203_AvatarCard_Rarity(object instance)
	{
		return ((AvatarCard)instance).Rarity;
	}

	private void set_203_AvatarCard_Rarity(object instance, object Value)
	{
		((AvatarCard)instance).Rarity = (int)Value;
	}

	private object get_204_AvatarCard_CharacterName(object instance)
	{
		return ((AvatarCard)instance).CharacterName;
	}

	private void set_204_AvatarCard_CharacterName(object instance, object Value)
	{
		((AvatarCard)instance).CharacterName = (string)Value;
	}

	private object get_205_AvatarCard_Caption(object instance)
	{
		return ((AvatarCard)instance).Caption;
	}

	private void set_205_AvatarCard_Caption(object instance, object Value)
	{
		((AvatarCard)instance).Caption = (string)Value;
	}

	private object get_206_AvatarCard_CardWidth(object instance)
	{
		return ((AvatarCard)instance).CardWidth;
	}

	private void set_206_AvatarCard_CardWidth(object instance, object Value)
	{
		((AvatarCard)instance).CardWidth = (double)Value;
	}

	private object get_207_ItemsRepeater_ItemTemplate(object instance)
	{
		return ((ItemsRepeater)instance).ItemTemplate;
	}

	private void set_207_ItemsRepeater_ItemTemplate(object instance, object Value)
	{
		((ItemsRepeater)instance).ItemTemplate = Value;
	}

	private object get_208_ItemsRepeater_ItemsSource(object instance)
	{
		return ((ItemsRepeater)instance).ItemsSource;
	}

	private void set_208_ItemsRepeater_ItemsSource(object instance, object Value)
	{
		((ItemsRepeater)instance).ItemsSource = Value;
	}

	private object get_209_ItemsRepeater_Layout(object instance)
	{
		return ((ItemsRepeater)instance).Layout;
	}

	private void set_209_ItemsRepeater_Layout(object instance, object Value)
	{
		((ItemsRepeater)instance).Layout = (Layout)Value;
	}

	private object get_210_ItemsRepeater_Background(object instance)
	{
		return ((ItemsRepeater)instance).Background;
	}

	private void set_210_ItemsRepeater_Background(object instance, object Value)
	{
		((ItemsRepeater)instance).Background = (Microsoft.UI.Xaml.Media.Brush)Value;
	}

	private object get_211_ItemsRepeater_HorizontalCacheLength(object instance)
	{
		return ((ItemsRepeater)instance).HorizontalCacheLength;
	}

	private void set_211_ItemsRepeater_HorizontalCacheLength(object instance, object Value)
	{
		((ItemsRepeater)instance).HorizontalCacheLength = (double)Value;
	}

	private object get_212_ItemsRepeater_ItemTransitionProvider(object instance)
	{
		return ((ItemsRepeater)instance).ItemTransitionProvider;
	}

	private void set_212_ItemsRepeater_ItemTransitionProvider(object instance, object Value)
	{
		((ItemsRepeater)instance).ItemTransitionProvider = (ItemCollectionTransitionProvider)Value;
	}

	private object get_213_ItemsRepeater_ItemsSourceView(object instance)
	{
		return ((ItemsRepeater)instance).ItemsSourceView;
	}

	private object get_214_ItemsRepeater_VerticalCacheLength(object instance)
	{
		return ((ItemsRepeater)instance).VerticalCacheLength;
	}

	private void set_214_ItemsRepeater_VerticalCacheLength(object instance, object Value)
	{
		((ItemsRepeater)instance).VerticalCacheLength = (double)Value;
	}

	private object get_215_StackLayout_Spacing(object instance)
	{
		return ((StackLayout)instance).Spacing;
	}

	private void set_215_StackLayout_Spacing(object instance, object Value)
	{
		((StackLayout)instance).Spacing = (double)Value;
	}

	private object get_216_StackLayout_Orientation(object instance)
	{
		return ((StackLayout)instance).Orientation;
	}

	private void set_216_StackLayout_Orientation(object instance, object Value)
	{
		((StackLayout)instance).Orientation = (Orientation)Value;
	}

	private object get_217_Layout_IndexBasedLayoutOrientation(object instance)
	{
		return ((Layout)instance).IndexBasedLayoutOrientation;
	}

	private object get_218_UniformGridLayout_ItemsStretch(object instance)
	{
		return ((UniformGridLayout)instance).ItemsStretch;
	}

	private void set_218_UniformGridLayout_ItemsStretch(object instance, object Value)
	{
		((UniformGridLayout)instance).ItemsStretch = (UniformGridLayoutItemsStretch)Value;
	}

	private object get_219_UniformGridLayout_MinColumnSpacing(object instance)
	{
		return ((UniformGridLayout)instance).MinColumnSpacing;
	}

	private void set_219_UniformGridLayout_MinColumnSpacing(object instance, object Value)
	{
		((UniformGridLayout)instance).MinColumnSpacing = (double)Value;
	}

	private object get_220_UniformGridLayout_MinItemHeight(object instance)
	{
		return ((UniformGridLayout)instance).MinItemHeight;
	}

	private void set_220_UniformGridLayout_MinItemHeight(object instance, object Value)
	{
		((UniformGridLayout)instance).MinItemHeight = (double)Value;
	}

	private object get_221_UniformGridLayout_MinItemWidth(object instance)
	{
		return ((UniformGridLayout)instance).MinItemWidth;
	}

	private void set_221_UniformGridLayout_MinItemWidth(object instance, object Value)
	{
		((UniformGridLayout)instance).MinItemWidth = (double)Value;
	}

	private object get_222_UniformGridLayout_MinRowSpacing(object instance)
	{
		return ((UniformGridLayout)instance).MinRowSpacing;
	}

	private void set_222_UniformGridLayout_MinRowSpacing(object instance, object Value)
	{
		((UniformGridLayout)instance).MinRowSpacing = (double)Value;
	}

	private object get_223_UniformGridLayout_ItemsJustification(object instance)
	{
		return ((UniformGridLayout)instance).ItemsJustification;
	}

	private void set_223_UniformGridLayout_ItemsJustification(object instance, object Value)
	{
		((UniformGridLayout)instance).ItemsJustification = (UniformGridLayoutItemsJustification)Value;
	}

	private object get_224_UniformGridLayout_MaximumRowsOrColumns(object instance)
	{
		return ((UniformGridLayout)instance).MaximumRowsOrColumns;
	}

	private void set_224_UniformGridLayout_MaximumRowsOrColumns(object instance, object Value)
	{
		((UniformGridLayout)instance).MaximumRowsOrColumns = (int)Value;
	}

	private object get_225_UniformGridLayout_Orientation(object instance)
	{
		return ((UniformGridLayout)instance).Orientation;
	}

	private void set_225_UniformGridLayout_Orientation(object instance, object Value)
	{
		((UniformGridLayout)instance).Orientation = (Orientation)Value;
	}

	private object get_226_SpiralAbyssPanel_Display(object instance)
	{
		return ((SpiralAbyssPanel)instance).Display;
	}

	private object get_227_SpiralAbyssPanel_KpiCards(object instance)
	{
		return ((SpiralAbyssPanel)instance).KpiCards;
	}

	private object get_228_SpiralAbyssPanel_Floors(object instance)
	{
		return ((SpiralAbyssPanel)instance).Floors;
	}

	private object get_229_SpiralAbyssPanel_RankSections(object instance)
	{
		return ((SpiralAbyssPanel)instance).RankSections;
	}

	private object get_230_SpiralAbyssPanel_ShowContent(object instance)
	{
		return ((SpiralAbyssPanel)instance).ShowContent;
	}

	private object get_231_SpiralAbyssPanel_ShowEmpty(object instance)
	{
		return ((SpiralAbyssPanel)instance).ShowEmpty;
	}

	private object get_232_SpiralAbyssPanel_ShowLocked(object instance)
	{
		return ((SpiralAbyssPanel)instance).ShowLocked;
	}

	private object get_233_SpiralAbyssPanel_ShowError(object instance)
	{
		return ((SpiralAbyssPanel)instance).ShowError;
	}

	private object get_234_SpiralAbyssPanel_ShowRanks(object instance)
	{
		return ((SpiralAbyssPanel)instance).ShowRanks;
	}

	private object get_235_SpiralAbyssPanel_ShowSkippedFloor(object instance)
	{
		return ((SpiralAbyssPanel)instance).ShowSkippedFloor;
	}

	private object get_236_SpiralAbyssPanel_SkippedFloorText(object instance)
	{
		return ((SpiralAbyssPanel)instance).SkippedFloorText;
	}

	private object get_237_SpiralAbyssPanel_EmptyText(object instance)
	{
		return ((SpiralAbyssPanel)instance).EmptyText;
	}

	private object get_238_SpiralAbyssPanel_LockedText(object instance)
	{
		return ((SpiralAbyssPanel)instance).LockedText;
	}

	private object get_239_SpiralAbyssPanel_ErrorText(object instance)
	{
		return ((SpiralAbyssPanel)instance).ErrorText;
	}

	private object get_240_SpiralAbyssPanel_Region(object instance)
	{
		return ((SpiralAbyssPanel)instance).Region;
	}

	private void set_240_SpiralAbyssPanel_Region(object instance, object Value)
	{
		((SpiralAbyssPanel)instance).Region = (string)Value;
	}

	private object get_241_StygianPanel_Display(object instance)
	{
		return ((StygianPanel)instance).Display;
	}

	private object get_242_StygianPanel_Region(object instance)
	{
		return ((StygianPanel)instance).Region;
	}

	private void set_242_StygianPanel_Region(object instance, object Value)
	{
		((StygianPanel)instance).Region = (string)Value;
	}

	private object get_243_StygianPanel_Mode(object instance)
	{
		return ((StygianPanel)instance).Mode;
	}

	private object get_244_StygianPanel_IsSoloSelected(object instance)
	{
		return ((StygianPanel)instance).IsSoloSelected;
	}

	private object get_245_StygianPanel_IsCoopSelected(object instance)
	{
		return ((StygianPanel)instance).IsCoopSelected;
	}

	private object get_246_StygianPanel_ShowNoCoopHint(object instance)
	{
		return ((StygianPanel)instance).ShowNoCoopHint;
	}

	private object get_247_StygianPanel_ShowModeEmpty(object instance)
	{
		return ((StygianPanel)instance).ShowModeEmpty;
	}

	private object get_248_TheaterPanel_Display(object instance)
	{
		return ((TheaterPanel)instance).Display;
	}

	private object get_249_TheaterPanel_Region(object instance)
	{
		return ((TheaterPanel)instance).Region;
	}

	private void set_249_TheaterPanel_Region(object instance, object Value)
	{
		((TheaterPanel)instance).Region = (string)Value;
	}

	private object get_250_GameAnnouncementBanner_BannerUrl(object instance)
	{
		return ((GameAnnouncementBanner)instance).BannerUrl;
	}

	private void set_250_GameAnnouncementBanner_BannerUrl(object instance, object Value)
	{
		((GameAnnouncementBanner)instance).BannerUrl = (string)Value;
	}

	private object get_251_GameRoleSelector_Scope(object instance)
	{
		return ((GameRoleSelector)instance).Scope;
	}

	private void set_251_GameRoleSelector_Scope(object instance, object Value)
	{
		((GameRoleSelector)instance).Scope = (GameRoleScope)Value;
	}

	private object get_252_GenshinHDRSettingPanel_HDRNotSupported(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).HDRNotSupported;
	}

	private void set_252_GenshinHDRSettingPanel_HDRNotSupported(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).HDRNotSupported = (bool)Value;
	}

	private object get_253_GenshinHDRSettingPanel_HDRNotEnabled(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).HDRNotEnabled;
	}

	private void set_253_GenshinHDRSettingPanel_HDRNotEnabled(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).HDRNotEnabled = (bool)Value;
	}

	private object get_254_GenshinHDRSettingPanel_HDREnabled(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).HDREnabled;
	}

	private void set_254_GenshinHDRSettingPanel_HDREnabled(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).HDREnabled = (bool)Value;
	}

	private object get_255_GenshinHDRSettingPanel_SystemHDRStatusText(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).SystemHDRStatusText;
	}

	private void set_255_GenshinHDRSettingPanel_SystemHDRStatusText(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).SystemHDRStatusText = (string)Value;
	}

	private object get_256_GenshinHDRSettingPanel_DisplayColorSpace(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).DisplayColorSpace;
	}

	private void set_256_GenshinHDRSettingPanel_DisplayColorSpace(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).DisplayColorSpace = (string)Value;
	}

	private object get_257_GenshinHDRSettingPanel_DisplayMaxLuminance(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).DisplayMaxLuminance;
	}

	private void set_257_GenshinHDRSettingPanel_DisplayMaxLuminance(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).DisplayMaxLuminance = (string)Value;
	}

	private object get_258_GenshinHDRSettingPanel_DisplayFullFrameLuminance(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).DisplayFullFrameLuminance;
	}

	private void set_258_GenshinHDRSettingPanel_DisplayFullFrameLuminance(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).DisplayFullFrameLuminance = (string)Value;
	}

	private object get_259_GenshinHDRSettingPanel_DisplaySdrWhiteLevel(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).DisplaySdrWhiteLevel;
	}

	private void set_259_GenshinHDRSettingPanel_DisplaySdrWhiteLevel(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).DisplaySdrWhiteLevel = (string)Value;
	}

	private object get_260_GenshinHDRSettingPanel_DisplayInfomation(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).DisplayInfomation;
	}

	private void set_260_GenshinHDRSettingPanel_DisplayInfomation(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).DisplayInfomation = (string)Value;
	}

	private object get_261_GenshinHDRSettingPanel_MaxLuminance(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).MaxLuminance;
	}

	private void set_261_GenshinHDRSettingPanel_MaxLuminance(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).MaxLuminance = (int)Value;
	}

	private object get_262_GenshinHDRSettingPanel_SceneLuminance(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).SceneLuminance;
	}

	private void set_262_GenshinHDRSettingPanel_SceneLuminance(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).SceneLuminance = (int)Value;
	}

	private object get_263_GenshinHDRSettingPanel_UILuminance(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).UILuminance;
	}

	private void set_263_GenshinHDRSettingPanel_UILuminance(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).UILuminance = (int)Value;
	}

	private object get_264_GenshinHDRSettingPanel_IsGenshinHDRForceEnabled(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).IsGenshinHDRForceEnabled;
	}

	private void set_264_GenshinHDRSettingPanel_IsGenshinHDRForceEnabled(object instance, object Value)
	{
		((GenshinHDRSettingPanel)instance).IsGenshinHDRForceEnabled = (bool)Value;
	}

	private object get_265_GenshinHDRSettingPanel_ResetCommand(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).ResetCommand;
	}

	private object get_266_GenshinHDRSettingPanel_AutoAdjustCommand(object instance)
	{
		return ((GenshinHDRSettingPanel)instance).AutoAdjustCommand;
	}

	private object get_267_LaunchConfigurationPanel_ViewModel(object instance)
	{
		return ((LaunchConfigurationPanel)instance).ViewModel;
	}

	private object get_268_ProgressBar_IsIndeterminate(object instance)
	{
		return ((ProgressBar)instance).IsIndeterminate;
	}

	private void set_268_ProgressBar_IsIndeterminate(object instance, object Value)
	{
		((ProgressBar)instance).IsIndeterminate = (bool)Value;
	}

	private object get_269_ProgressBar_ShowError(object instance)
	{
		return ((ProgressBar)instance).ShowError;
	}

	private void set_269_ProgressBar_ShowError(object instance, object Value)
	{
		((ProgressBar)instance).ShowError = (bool)Value;
	}

	private object get_270_ProgressBar_ShowPaused(object instance)
	{
		return ((ProgressBar)instance).ShowPaused;
	}

	private void set_270_ProgressBar_ShowPaused(object instance, object Value)
	{
		((ProgressBar)instance).ShowPaused = (bool)Value;
	}

	private object get_271_ProgressBar_TemplateSettings(object instance)
	{
		return ((ProgressBar)instance).TemplateSettings;
	}

	private object get_272_QuickFpsConfigurationPanel_ViewModel(object instance)
	{
		return ((QuickFpsConfigurationPanel)instance).ViewModel;
	}

	private object get_273_ProgressRing_IsActive(object instance)
	{
		return ((ProgressRing)instance).IsActive;
	}

	private void set_273_ProgressRing_IsActive(object instance, object Value)
	{
		((ProgressRing)instance).IsActive = (bool)Value;
	}

	private object get_274_ProgressRing_IsIndeterminate(object instance)
	{
		return ((ProgressRing)instance).IsIndeterminate;
	}

	private void set_274_ProgressRing_IsIndeterminate(object instance, object Value)
	{
		((ProgressRing)instance).IsIndeterminate = (bool)Value;
	}

	private object get_275_ProgressRing_Maximum(object instance)
	{
		return ((ProgressRing)instance).Maximum;
	}

	private void set_275_ProgressRing_Maximum(object instance, object Value)
	{
		((ProgressRing)instance).Maximum = (double)Value;
	}

	private object get_276_ProgressRing_Minimum(object instance)
	{
		return ((ProgressRing)instance).Minimum;
	}

	private void set_276_ProgressRing_Minimum(object instance, object Value)
	{
		((ProgressRing)instance).Minimum = (double)Value;
	}

	private object get_277_ProgressRing_TemplateSettings(object instance)
	{
		return ((ProgressRing)instance).TemplateSettings;
	}

	private object get_278_ProgressRing_Value(object instance)
	{
		return ((ProgressRing)instance).Value;
	}

	private void set_278_ProgressRing_Value(object instance, object Value)
	{
		((ProgressRing)instance).Value = (double)Value;
	}

	private object get_279_GachaDialog_ViewModel(object instance)
	{
		return ((GachaDialog)instance).ViewModel;
	}

	private object get_280_MobileCaptchaDialog_Mobile(object instance)
	{
		return ((MobileCaptchaDialog)instance).Mobile;
	}

	private object get_281_MobileCaptchaDialog_Captcha(object instance)
	{
		return ((MobileCaptchaDialog)instance).Captcha;
	}

	private object get_282_MobileCaptchaDialog_ActionType(object instance)
	{
		return ((MobileCaptchaDialog)instance).ActionType;
	}

	private object get_283_MobileCaptchaDialog_Aigis(object instance)
	{
		return ((MobileCaptchaDialog)instance).Aigis;
	}

	private void set_283_MobileCaptchaDialog_Aigis(object instance, object Value)
	{
		((MobileCaptchaDialog)instance).Aigis = (string)Value;
	}

	private object get_284_OverseaEmailVerificationDialog_Aigis(object instance)
	{
		return ((OverseaEmailVerificationDialog)instance).Aigis;
	}

	private void set_284_OverseaEmailVerificationDialog_Aigis(object instance, object Value)
	{
		((OverseaEmailVerificationDialog)instance).Aigis = (string)Value;
	}

	private object get_285_OverseaPasswordLoginDialog_Account(object instance)
	{
		return ((OverseaPasswordLoginDialog)instance).Account;
	}

	private object get_286_OverseaPasswordLoginDialog_Password(object instance)
	{
		return ((OverseaPasswordLoginDialog)instance).Password;
	}

	private object get_287_OverseaPasswordLoginDialog_Aigis(object instance)
	{
		return ((OverseaPasswordLoginDialog)instance).Aigis;
	}

	private void set_287_OverseaPasswordLoginDialog_Aigis(object instance, object Value)
	{
		((OverseaPasswordLoginDialog)instance).Aigis = (string)Value;
	}

	private object get_288_OverseaPasswordLoginDialog_Verify(object instance)
	{
		return ((OverseaPasswordLoginDialog)instance).Verify;
	}

	private void set_288_OverseaPasswordLoginDialog_Verify(object instance, object Value)
	{
		((OverseaPasswordLoginDialog)instance).Verify = (string)Value;
	}

	private object get_289_AccountPage_ViewModel(object instance)
	{
		return ((AccountPage)instance).ViewModel;
	}

	private object get_290_AccountPage_ControlPanelViewModel(object instance)
	{
		return ((AccountPage)instance).ControlPanelViewModel;
	}

	private object get_291_AgreementPage_ViewModel(object instance)
	{
		return ((AgreementPage)instance).ViewModel;
	}

	private object get_292_WebView2_CanGoBack(object instance)
	{
		return ((WebView2)instance).CanGoBack;
	}

	private void set_292_WebView2_CanGoBack(object instance, object Value)
	{
		((WebView2)instance).CanGoBack = (bool)Value;
	}

	private object get_293_WebView2_CanGoForward(object instance)
	{
		return ((WebView2)instance).CanGoForward;
	}

	private void set_293_WebView2_CanGoForward(object instance, object Value)
	{
		((WebView2)instance).CanGoForward = (bool)Value;
	}

	private object get_294_WebView2_CoreWebView2(object instance)
	{
		return ((WebView2)instance).CoreWebView2;
	}

	private object get_295_WebView2_DefaultBackgroundColor(object instance)
	{
		return ((WebView2)instance).DefaultBackgroundColor;
	}

	private void set_295_WebView2_DefaultBackgroundColor(object instance, object Value)
	{
		((WebView2)instance).DefaultBackgroundColor = (Windows.UI.Color)Value;
	}

	private object get_296_WebView2_Source(object instance)
	{
		return ((WebView2)instance).Source;
	}

	private void set_296_WebView2_Source(object instance, object Value)
	{
		((WebView2)instance).Source = (Uri)Value;
	}

	private object get_297_ControlPanelPage_ViewModel(object instance)
	{
		return ((ControlPanelPage)instance).ViewModel;
	}

	private object get_298_ControlPanelPage_MainViewModel(object instance)
	{
		return ((ControlPanelPage)instance).MainViewModel;
	}

	private object get_299_CycleChallengePage_ViewModel(object instance)
	{
		return ((CycleChallengePage)instance).ViewModel;
	}

	private object get_300_DataPage_ViewModel(object instance)
	{
		return ((DataPage)instance).ViewModel;
	}

	private object get_301_EasterEggPage_AppTitleBarElement(object instance)
	{
		return ((EasterEggPage)instance).AppTitleBarElement;
	}

	private object get_302_GameAnnouncementListPage_ViewModel(object instance)
	{
		return ((GameAnnouncementListPage)instance).ViewModel;
	}

	private object get_303_TreeView_SelectionMode(object instance)
	{
		return ((TreeView)instance).SelectionMode;
	}

	private void set_303_TreeView_SelectionMode(object instance, object Value)
	{
		((TreeView)instance).SelectionMode = (TreeViewSelectionMode)Value;
	}

	private object get_304_TreeView_CanReorderItems(object instance)
	{
		return ((TreeView)instance).CanReorderItems;
	}

	private void set_304_TreeView_CanReorderItems(object instance, object Value)
	{
		((TreeView)instance).CanReorderItems = (bool)Value;
	}

	private object get_305_TreeView_CanDragItems(object instance)
	{
		return ((TreeView)instance).CanDragItems;
	}

	private void set_305_TreeView_CanDragItems(object instance, object Value)
	{
		((TreeView)instance).CanDragItems = (bool)Value;
	}

	private object get_306_TreeView_ItemTemplate(object instance)
	{
		return ((TreeView)instance).ItemTemplate;
	}

	private void set_306_TreeView_ItemTemplate(object instance, object Value)
	{
		((TreeView)instance).ItemTemplate = (DataTemplate)Value;
	}

	private object get_307_TreeView_ItemContainerStyle(object instance)
	{
		return ((TreeView)instance).ItemContainerStyle;
	}

	private void set_307_TreeView_ItemContainerStyle(object instance, object Value)
	{
		((TreeView)instance).ItemContainerStyle = (Style)Value;
	}

	private object get_308_TreeView_ItemContainerStyleSelector(object instance)
	{
		return ((TreeView)instance).ItemContainerStyleSelector;
	}

	private void set_308_TreeView_ItemContainerStyleSelector(object instance, object Value)
	{
		((TreeView)instance).ItemContainerStyleSelector = (StyleSelector)Value;
	}

	private object get_309_TreeView_ItemContainerTransitions(object instance)
	{
		return ((TreeView)instance).ItemContainerTransitions;
	}

	private void set_309_TreeView_ItemContainerTransitions(object instance, object Value)
	{
		((TreeView)instance).ItemContainerTransitions = (TransitionCollection)Value;
	}

	private object get_310_TreeView_ItemTemplateSelector(object instance)
	{
		return ((TreeView)instance).ItemTemplateSelector;
	}

	private void set_310_TreeView_ItemTemplateSelector(object instance, object Value)
	{
		((TreeView)instance).ItemTemplateSelector = (DataTemplateSelector)Value;
	}

	private object get_311_TreeView_ItemsSource(object instance)
	{
		return ((TreeView)instance).ItemsSource;
	}

	private void set_311_TreeView_ItemsSource(object instance, object Value)
	{
		((TreeView)instance).ItemsSource = Value;
	}

	private object get_312_TreeView_RootNodes(object instance)
	{
		return ((TreeView)instance).RootNodes;
	}

	private object get_313_TreeViewNode_Children(object instance)
	{
		return ((TreeViewNode)instance).Children;
	}

	private object get_314_TreeViewNode_Content(object instance)
	{
		return ((TreeViewNode)instance).Content;
	}

	private void set_314_TreeViewNode_Content(object instance, object Value)
	{
		((TreeViewNode)instance).Content = Value;
	}

	private object get_315_TreeViewNode_Depth(object instance)
	{
		return ((TreeViewNode)instance).Depth;
	}

	private object get_316_TreeViewNode_HasChildren(object instance)
	{
		return ((TreeViewNode)instance).HasChildren;
	}

	private object get_317_TreeViewNode_HasUnrealizedChildren(object instance)
	{
		return ((TreeViewNode)instance).HasUnrealizedChildren;
	}

	private void set_317_TreeViewNode_HasUnrealizedChildren(object instance, object Value)
	{
		((TreeViewNode)instance).HasUnrealizedChildren = (bool)Value;
	}

	private object get_318_TreeViewNode_IsExpanded(object instance)
	{
		return ((TreeViewNode)instance).IsExpanded;
	}

	private void set_318_TreeViewNode_IsExpanded(object instance, object Value)
	{
		((TreeViewNode)instance).IsExpanded = (bool)Value;
	}

	private object get_319_TreeViewNode_Parent(object instance)
	{
		return ((TreeViewNode)instance).Parent;
	}

	private object get_320_TreeView_SelectedItem(object instance)
	{
		return ((TreeView)instance).SelectedItem;
	}

	private void set_320_TreeView_SelectedItem(object instance, object Value)
	{
		((TreeView)instance).SelectedItem = Value;
	}

	private object get_321_TreeView_SelectedItems(object instance)
	{
		return ((TreeView)instance).SelectedItems;
	}

	private object get_322_TreeView_SelectedNode(object instance)
	{
		return ((TreeView)instance).SelectedNode;
	}

	private void set_322_TreeView_SelectedNode(object instance, object Value)
	{
		((TreeView)instance).SelectedNode = (TreeViewNode)Value;
	}

	private object get_323_TreeView_SelectedNodes(object instance)
	{
		return ((TreeView)instance).SelectedNodes;
	}

	private object get_324_HelpPage_ViewModel(object instance)
	{
		return ((HelpPage)instance).ViewModel;
	}

	private object get_325_LanguageSelectionPage_ViewModel(object instance)
	{
		return ((LanguageSelectionPage)instance).ViewModel;
	}

	private object get_326_MainPage_ViewModel(object instance)
	{
		return ((MainPage)instance).ViewModel;
	}

	private object get_327_MainPage_OpenLinkCommand(object instance)
	{
		return ((MainPage)instance).OpenLinkCommand;
	}

	private object get_328_OtherPage_ViewModel(object instance)
	{
		return ((OtherPage)instance).ViewModel;
	}

	private object get_329_PluginConfigTemplateSelector_BooleanTemplate(object instance)
	{
		return ((PluginConfigTemplateSelector)instance).BooleanTemplate;
	}

	private void set_329_PluginConfigTemplateSelector_BooleanTemplate(object instance, object Value)
	{
		((PluginConfigTemplateSelector)instance).BooleanTemplate = (DataTemplate)Value;
	}

	private object get_330_PluginConfigTemplateSelector_NumberTemplate(object instance)
	{
		return ((PluginConfigTemplateSelector)instance).NumberTemplate;
	}

	private void set_330_PluginConfigTemplateSelector_NumberTemplate(object instance, object Value)
	{
		((PluginConfigTemplateSelector)instance).NumberTemplate = (DataTemplate)Value;
	}

	private object get_331_PluginConfigTemplateSelector_TextTemplate(object instance)
	{
		return ((PluginConfigTemplateSelector)instance).TextTemplate;
	}

	private void set_331_PluginConfigTemplateSelector_TextTemplate(object instance, object Value)
	{
		((PluginConfigTemplateSelector)instance).TextTemplate = (DataTemplate)Value;
	}

	private object get_332_PluginConfigTemplateSelector_ChoiceTemplate(object instance)
	{
		return ((PluginConfigTemplateSelector)instance).ChoiceTemplate;
	}

	private void set_332_PluginConfigTemplateSelector_ChoiceTemplate(object instance, object Value)
	{
		((PluginConfigTemplateSelector)instance).ChoiceTemplate = (DataTemplate)Value;
	}

	private object get_333_PluginPage_ViewModel(object instance)
	{
		return ((PluginPage)instance).ViewModel;
	}

	private object get_334_PluginPage_MainViewModel(object instance)
	{
		return ((PluginPage)instance).MainViewModel;
	}

	private object get_335_PluginPage_ControlPanelViewModel(object instance)
	{
		return ((PluginPage)instance).ControlPanelViewModel;
	}

	private object get_336_SettingTemplateSelector_BoolTemplate(object instance)
	{
		return ((SettingTemplateSelector)instance).BoolTemplate;
	}

	private void set_336_SettingTemplateSelector_BoolTemplate(object instance, object Value)
	{
		((SettingTemplateSelector)instance).BoolTemplate = (DataTemplate)Value;
	}

	private object get_337_SettingTemplateSelector_NumberTemplate(object instance)
	{
		return ((SettingTemplateSelector)instance).NumberTemplate;
	}

	private void set_337_SettingTemplateSelector_NumberTemplate(object instance, object Value)
	{
		((SettingTemplateSelector)instance).NumberTemplate = (DataTemplate)Value;
	}

	private object get_338_SettingTemplateSelector_StringTemplate(object instance)
	{
		return ((SettingTemplateSelector)instance).StringTemplate;
	}

	private void set_338_SettingTemplateSelector_StringTemplate(object instance, object Value)
	{
		((SettingTemplateSelector)instance).StringTemplate = (DataTemplate)Value;
	}

	private object get_339_SettingTemplateSelector_KeyTemplate(object instance)
	{
		return ((SettingTemplateSelector)instance).KeyTemplate;
	}

	private void set_339_SettingTemplateSelector_KeyTemplate(object instance, object Value)
	{
		((SettingTemplateSelector)instance).KeyTemplate = (DataTemplate)Value;
	}

	private object get_340_PluginSettingsPage_ViewModel(object instance)
	{
		return ((PluginSettingsPage)instance).ViewModel;
	}

	private object get_341_PluginSettingsPage_MainVM(object instance)
	{
		return ((PluginSettingsPage)instance).MainVM;
	}

	private object get_342_PluginSettingsPage_ControlPanelVM(object instance)
	{
		return ((PluginSettingsPage)instance).ControlPanelVM;
	}

	private object get_343_RadioMenuFlyoutItem_GroupName(object instance)
	{
		return ((RadioMenuFlyoutItem)instance).GroupName;
	}

	private void set_343_RadioMenuFlyoutItem_GroupName(object instance, object Value)
	{
		((RadioMenuFlyoutItem)instance).GroupName = (string)Value;
	}

	private object get_344_RadioMenuFlyoutItem_IsChecked(object instance)
	{
		return ((RadioMenuFlyoutItem)instance).IsChecked;
	}

	private void set_344_RadioMenuFlyoutItem_IsChecked(object instance, object Value)
	{
		((RadioMenuFlyoutItem)instance).IsChecked = (bool)Value;
	}

	private object get_345_RadioMenuFlyoutItem_AreCheckStatesEnabled(object instance)
	{
		return RadioMenuFlyoutItem.GetAreCheckStatesEnabled((MenuFlyoutSubItem)instance);
	}

	private void set_345_RadioMenuFlyoutItem_AreCheckStatesEnabled(object instance, object Value)
	{
		RadioMenuFlyoutItem.SetAreCheckStatesEnabled((MenuFlyoutSubItem)instance, (bool)Value);
	}

	private object get_346_PluginStorePage_ViewModel(object instance)
	{
		return ((PluginStorePage)instance).ViewModel;
	}

	private object get_347_PluginStorePage_SkeletonItems(object instance)
	{
		return ((PluginStorePage)instance).SkeletonItems;
	}

	private object get_348_SettingsPage_QuickFpsKeyChoices(object instance)
	{
		return ((SettingsPage)instance).QuickFpsKeyChoices;
	}

	private object get_349_VirtualKeyOption_KeyCode(object instance)
	{
		return ((VirtualKeyOption)instance).KeyCode;
	}

	private void set_349_VirtualKeyOption_KeyCode(object instance, object Value)
	{
		((VirtualKeyOption)instance).KeyCode = (int)Value;
	}

	private object get_350_VirtualKeyOption_KeyName(object instance)
	{
		return ((VirtualKeyOption)instance).KeyName;
	}

	private void set_350_VirtualKeyOption_KeyName(object instance, object Value)
	{
		((VirtualKeyOption)instance).KeyName = (string)Value;
	}

	private object get_351_SettingsPage_ViewModel(object instance)
	{
		return ((SettingsPage)instance).ViewModel;
	}

	private object get_352_MicaBackdrop_Kind(object instance)
	{
		return ((MicaBackdrop)instance).Kind;
	}

	private void set_352_MicaBackdrop_Kind(object instance, object Value)
	{
		((MicaBackdrop)instance).Kind = (MicaKind)Value;
	}

	private object get_353_AchievementWindow_ViewModel(object instance)
	{
		return ((AchievementWindow)instance).ViewModel;
	}

	private object get_354_AchievementWindow_CurrentProfileName(object instance)
	{
		return ((AchievementWindow)instance).CurrentProfileName;
	}

	private void set_354_AchievementWindow_CurrentProfileName(object instance, object Value)
	{
		((AchievementWindow)instance).CurrentProfileName = (string)Value;
	}

	private object get_355_CheckinCalendarWindow_Rewards(object instance)
	{
		return ((CheckinCalendarWindow)instance).Rewards;
	}

	private object get_356_CalendarRewardItem_Icon(object instance)
	{
		return ((CalendarRewardItem)instance).Icon;
	}

	private void set_356_CalendarRewardItem_Icon(object instance, object Value)
	{
		((CalendarRewardItem)instance).Icon = (string)Value;
	}

	private object get_357_CalendarRewardItem_Name(object instance)
	{
		return ((CalendarRewardItem)instance).Name;
	}

	private void set_357_CalendarRewardItem_Name(object instance, object Value)
	{
		((CalendarRewardItem)instance).Name = (string)Value;
	}

	private object get_358_CalendarRewardItem_Count(object instance)
	{
		return ((CalendarRewardItem)instance).Count;
	}

	private void set_358_CalendarRewardItem_Count(object instance, object Value)
	{
		((CalendarRewardItem)instance).Count = (int)Value;
	}

	private object get_359_CalendarRewardItem_CountText(object instance)
	{
		return ((CalendarRewardItem)instance).CountText;
	}

	private object get_360_CheckinCalendarWindow_RoleSelection(object instance)
	{
		return ((CheckinCalendarWindow)instance).RoleSelection;
	}

	private object get_361_RadioButtons_Items(object instance)
	{
		return ((RadioButtons)instance).Items;
	}

	private object get_362_RadioButtons_MaxColumns(object instance)
	{
		return ((RadioButtons)instance).MaxColumns;
	}

	private void set_362_RadioButtons_MaxColumns(object instance, object Value)
	{
		((RadioButtons)instance).MaxColumns = (int)Value;
	}

	private object get_363_RadioButtons_Header(object instance)
	{
		return ((RadioButtons)instance).Header;
	}

	private void set_363_RadioButtons_Header(object instance, object Value)
	{
		((RadioButtons)instance).Header = Value;
	}

	private object get_364_RadioButtons_HeaderTemplate(object instance)
	{
		return ((RadioButtons)instance).HeaderTemplate;
	}

	private void set_364_RadioButtons_HeaderTemplate(object instance, object Value)
	{
		((RadioButtons)instance).HeaderTemplate = (DataTemplate)Value;
	}

	private object get_365_RadioButtons_ItemTemplate(object instance)
	{
		return ((RadioButtons)instance).ItemTemplate;
	}

	private void set_365_RadioButtons_ItemTemplate(object instance, object Value)
	{
		((RadioButtons)instance).ItemTemplate = Value;
	}

	private object get_366_RadioButtons_ItemsSource(object instance)
	{
		return ((RadioButtons)instance).ItemsSource;
	}

	private void set_366_RadioButtons_ItemsSource(object instance, object Value)
	{
		((RadioButtons)instance).ItemsSource = Value;
	}

	private object get_367_RadioButtons_SelectedIndex(object instance)
	{
		return ((RadioButtons)instance).SelectedIndex;
	}

	private void set_367_RadioButtons_SelectedIndex(object instance, object Value)
	{
		((RadioButtons)instance).SelectedIndex = (int)Value;
	}

	private object get_368_RadioButtons_SelectedItem(object instance)
	{
		return ((RadioButtons)instance).SelectedItem;
	}

	private void set_368_RadioButtons_SelectedItem(object instance, object Value)
	{
		((RadioButtons)instance).SelectedItem = Value;
	}

	private object get_369_SelectorBar_Items(object instance)
	{
		return ((SelectorBar)instance).Items;
	}

	private object get_370_ItemContainer_Child(object instance)
	{
		return ((ItemContainer)instance).Child;
	}

	private void set_370_ItemContainer_Child(object instance, object Value)
	{
		((ItemContainer)instance).Child = (UIElement)Value;
	}

	private object get_371_SelectorBarItem_Text(object instance)
	{
		return ((SelectorBarItem)instance).Text;
	}

	private void set_371_SelectorBarItem_Text(object instance, object Value)
	{
		((SelectorBarItem)instance).Text = (string)Value;
	}

	private object get_372_ItemContainer_IsSelected(object instance)
	{
		return ((ItemContainer)instance).IsSelected;
	}

	private void set_372_ItemContainer_IsSelected(object instance, object Value)
	{
		((ItemContainer)instance).IsSelected = (bool)Value;
	}

	private object get_373_SelectorBarItem_Icon(object instance)
	{
		return ((SelectorBarItem)instance).Icon;
	}

	private void set_373_SelectorBarItem_Icon(object instance, object Value)
	{
		((SelectorBarItem)instance).Icon = (IconElement)Value;
	}

	private object get_374_SelectorBar_SelectedItem(object instance)
	{
		return ((SelectorBar)instance).SelectedItem;
	}

	private void set_374_SelectorBar_SelectedItem(object instance, object Value)
	{
		((SelectorBar)instance).SelectedItem = (SelectorBarItem)Value;
	}

	private object get_375_DailyNoteWindow_MaterialGroups(object instance)
	{
		return ((DailyNoteWindow)instance).MaterialGroups;
	}

	private object get_376_MaterialGroup_CategoryName(object instance)
	{
		return ((MaterialGroup)instance).CategoryName;
	}

	private void set_376_MaterialGroup_CategoryName(object instance, object Value)
	{
		((MaterialGroup)instance).CategoryName = (string)Value;
	}

	private object get_377_MaterialGroup_Items(object instance)
	{
		return ((MaterialGroup)instance).Items;
	}

	private void set_377_MaterialGroup_Items(object instance, object Value)
	{
		((MaterialGroup)instance).Items = (ObservableCollection<MaterialItem>)Value;
	}

	private object get_378_MaterialItem_Name(object instance)
	{
		return ((MaterialItem)instance).Name;
	}

	private void set_378_MaterialItem_Name(object instance, object Value)
	{
		((MaterialItem)instance).Name = (string)Value;
	}

	private object get_379_MaterialItem_IconImage(object instance)
	{
		return ((MaterialItem)instance).IconImage;
	}

	private void set_379_MaterialItem_IconImage(object instance, object Value)
	{
		((MaterialItem)instance).IconImage = (ImageSource)Value;
	}

	private object get_380_MaterialItem_DomainName(object instance)
	{
		return ((MaterialItem)instance).DomainName;
	}

	private void set_380_MaterialItem_DomainName(object instance, object Value)
	{
		((MaterialItem)instance).DomainName = (string)Value;
	}

	private object get_381_MaterialItem_Materials(object instance)
	{
		return ((MaterialItem)instance).Materials;
	}

	private void set_381_MaterialItem_Materials(object instance, object Value)
	{
		((MaterialItem)instance).Materials = (List<ImageSource>)Value;
	}

	private object get_382_DailyNoteWindow_Activities(object instance)
	{
		return ((DailyNoteWindow)instance).Activities;
	}

	private object get_383_ActivityItem_Title(object instance)
	{
		return ((ActivityItem)instance).Title;
	}

	private void set_383_ActivityItem_Title(object instance, object Value)
	{
		((ActivityItem)instance).Title = (string)Value;
	}

	private object get_384_ActivityItem_Subtitle(object instance)
	{
		return ((ActivityItem)instance).Subtitle;
	}

	private void set_384_ActivityItem_Subtitle(object instance, object Value)
	{
		((ActivityItem)instance).Subtitle = (string)Value;
	}

	private object get_385_ActivityItem_Image(object instance)
	{
		return ((ActivityItem)instance).Image;
	}

	private void set_385_ActivityItem_Image(object instance, object Value)
	{
		((ActivityItem)instance).Image = (ImageSource)Value;
	}

	private object get_386_ActivityItem_Countdown(object instance)
	{
		return ((ActivityItem)instance).Countdown;
	}

	private void set_386_ActivityItem_Countdown(object instance, object Value)
	{
		((ActivityItem)instance).Countdown = (string)Value;
	}

	private object get_387_DailyNoteWindow_TodayDate(object instance)
	{
		return ((DailyNoteWindow)instance).TodayDate;
	}

	private void set_387_DailyNoteWindow_TodayDate(object instance, object Value)
	{
		((DailyNoteWindow)instance).TodayDate = (string)Value;
	}

	private object get_388_DailyNoteWindow_StatusText(object instance)
	{
		return ((DailyNoteWindow)instance).StatusText;
	}

	private void set_388_DailyNoteWindow_StatusText(object instance, object Value)
	{
		((DailyNoteWindow)instance).StatusText = (string)Value;
	}

	private object get_389_DailyNoteWindow_BirthdayRoleName(object instance)
	{
		return ((DailyNoteWindow)instance).BirthdayRoleName;
	}

	private void set_389_DailyNoteWindow_BirthdayRoleName(object instance, object Value)
	{
		((DailyNoteWindow)instance).BirthdayRoleName = (string)Value;
	}

	private object get_390_DailyNoteWindow_BirthdayRoleIcon(object instance)
	{
		return ((DailyNoteWindow)instance).BirthdayRoleIcon;
	}

	private void set_390_DailyNoteWindow_BirthdayRoleIcon(object instance, object Value)
	{
		((DailyNoteWindow)instance).BirthdayRoleIcon = (ImageSource)Value;
	}

	private object get_391_DailyNoteWindow_BirthdayInfoVisibility(object instance)
	{
		return ((DailyNoteWindow)instance).BirthdayInfoVisibility;
	}

	private void set_391_DailyNoteWindow_BirthdayInfoVisibility(object instance, object Value)
	{
		((DailyNoteWindow)instance).BirthdayInfoVisibility = (Visibility)Value;
	}

	private object get_392_DailyNoteWindow_IsLoadingMaterials(object instance)
	{
		return ((DailyNoteWindow)instance).IsLoadingMaterials;
	}

	private void set_392_DailyNoteWindow_IsLoadingMaterials(object instance, object Value)
	{
		((DailyNoteWindow)instance).IsLoadingMaterials = (bool)Value;
	}

	private object get_393_DailyNoteWindow_IsLoadingActivities(object instance)
	{
		return ((DailyNoteWindow)instance).IsLoadingActivities;
	}

	private void set_393_DailyNoteWindow_IsLoadingActivities(object instance, object Value)
	{
		((DailyNoteWindow)instance).IsLoadingActivities = (bool)Value;
	}

	private object get_394_DatabaseEditorWindow_SettingsItems(object instance)
	{
		return ((DatabaseEditorWindow)instance).SettingsItems;
	}

	private object get_395_SettingItem_Key(object instance)
	{
		return ((SettingItem)instance).Key;
	}

	private void set_395_SettingItem_Key(object instance, object Value)
	{
		((SettingItem)instance).Key = (string)Value;
	}

	private object get_396_SettingItem_Value(object instance)
	{
		return ((SettingItem)instance).Value;
	}

	private void set_396_SettingItem_Value(object instance, object Value)
	{
		((SettingItem)instance).Value = (string)Value;
	}

	private object get_397_DiagnosticsWindow_ViewModel(object instance)
	{
		return ((DiagnosticsWindow)instance).ViewModel;
	}

	private object get_398_GachaChartPanel_MinSlotWidth(object instance)
	{
		return ((GachaChartPanel)instance).MinSlotWidth;
	}

	private void set_398_GachaChartPanel_MinSlotWidth(object instance, object Value)
	{
		((GachaChartPanel)instance).MinSlotWidth = (double)Value;
	}

	private object get_399_GachaChartPanel_ChartHeight(object instance)
	{
		return ((GachaChartPanel)instance).ChartHeight;
	}

	private void set_399_GachaChartPanel_ChartHeight(object instance, object Value)
	{
		((GachaChartPanel)instance).ChartHeight = (double)Value;
	}

	private object get_400_GachaKpiPanel_Columns(object instance)
	{
		return ((GachaKpiPanel)instance).Columns;
	}

	private void set_400_GachaKpiPanel_Columns(object instance, object Value)
	{
		((GachaKpiPanel)instance).Columns = (int)Value;
	}

	private object get_401_GachaKpiPanel_ColumnSpacing(object instance)
	{
		return ((GachaKpiPanel)instance).ColumnSpacing;
	}

	private void set_401_GachaKpiPanel_ColumnSpacing(object instance, object Value)
	{
		((GachaKpiPanel)instance).ColumnSpacing = (double)Value;
	}

	private object get_402_GachaKpiPanel_RowSpacing(object instance)
	{
		return ((GachaKpiPanel)instance).RowSpacing;
	}

	private void set_402_GachaKpiPanel_RowSpacing(object instance, object Value)
	{
		((GachaKpiPanel)instance).RowSpacing = (double)Value;
	}

	private object get_403_GachaAnalysisWindow_ViewModel(object instance)
	{
		return ((GachaAnalysisWindow)instance).ViewModel;
	}

	private object get_404_GenshinDataWindow_ViewModel(object instance)
	{
		return ((GenshinDataWindow)instance).ViewModel;
	}

	private object get_405_InventoryWindow_RoleSelection(object instance)
	{
		return ((InventoryWindow)instance).RoleSelection;
	}

	private object get_406_LoginQrWindow_IsLoginSuccessful(object instance)
	{
		return ((LoginQrWindow)instance).IsLoginSuccessful;
	}

	private object get_407_McpAuditWindow_ViewModel(object instance)
	{
		return ((McpAuditWindow)instance).ViewModel;
	}

	private object get_408_McpWindow_ViewModel(object instance)
	{
		return ((McpWindow)instance).ViewModel;
	}

	private object get_409_MiyousheAvatar_Avatar(object instance)
	{
		return ((MiyousheAvatar)instance).Avatar;
	}

	private void set_409_MiyousheAvatar_Avatar(object instance, object Value)
	{
		((MiyousheAvatar)instance).Avatar = (string)Value;
	}

	private object get_410_MiyousheAvatar_DisplayName(object instance)
	{
		return ((MiyousheAvatar)instance).DisplayName;
	}

	private void set_410_MiyousheAvatar_DisplayName(object instance, object Value)
	{
		((MiyousheAvatar)instance).DisplayName = (string)Value;
	}

	private object get_411_MiyoushePostCounters_Post(object instance)
	{
		return ((MiyoushePostCounters)instance).Post;
	}

	private void set_411_MiyoushePostCounters_Post(object instance, object Value)
	{
		((MiyoushePostCounters)instance).Post = (CommunityPost)Value;
	}

	private object get_412_MiyoushePostCounters_IsInteractive(object instance)
	{
		return ((MiyoushePostCounters)instance).IsInteractive;
	}

	private void set_412_MiyoushePostCounters_IsInteractive(object instance, object Value)
	{
		((MiyoushePostCounters)instance).IsInteractive = (bool)Value;
	}

	private object get_413_MiyoushePostCounters_IsInteractionEnabled(object instance)
	{
		return ((MiyoushePostCounters)instance).IsInteractionEnabled;
	}

	private void set_413_MiyoushePostCounters_IsInteractionEnabled(object instance, object Value)
	{
		((MiyoushePostCounters)instance).IsInteractionEnabled = (bool)Value;
	}

	private object get_414_MiyoushePostCounters_Counters(object instance)
	{
		return ((MiyoushePostCounters)instance).Counters;
	}

	private void set_414_MiyoushePostCounters_Counters(object instance, object Value)
	{
		((MiyoushePostCounters)instance).Counters = (string)Value;
	}

	private object get_415_MiyousheIcon_Kind(object instance)
	{
		return ((MiyousheIcon)instance).Kind;
	}

	private void set_415_MiyousheIcon_Kind(object instance, object Value)
	{
		((MiyousheIcon)instance).Kind = (string)Value;
	}

	private object get_416_OfficialBackgroundWindow_ViewModel(object instance)
	{
		return ((OfficialBackgroundWindow)instance).ViewModel;
	}

	private object get_417_PlayerInfoWindow_CurrentRole(object instance)
	{
		return ((PlayerInfoWindow)instance).CurrentRole;
	}

	private void set_417_PlayerInfoWindow_CurrentRole(object instance, object Value)
	{
		((PlayerInfoWindow)instance).CurrentRole = (RoleData)Value;
	}

	private object get_418_PlayerInfoWindow_CurrentRoleGradient(object instance)
	{
		return ((PlayerInfoWindow)instance).CurrentRoleGradient;
	}

	private void set_418_PlayerInfoWindow_CurrentRoleGradient(object instance, object Value)
	{
		((PlayerInfoWindow)instance).CurrentRoleGradient = (Microsoft.UI.Xaml.Media.Brush)Value;
	}

	private object get_419_PluginMirrorDownloadWindow_CompletionTask(object instance)
	{
		return ((PluginMirrorDownloadWindow)instance).CompletionTask;
	}

	private object get_420_PresetManagerWindow_AllPresets(object instance)
	{
		return ((PresetManagerWindow)instance).AllPresets;
	}

	private object get_421_PresetWrapper_Id(object instance)
	{
		return ((PresetWrapper)instance).Id;
	}

	private void set_421_PresetWrapper_Id(object instance, object Value)
	{
		((PresetWrapper)instance).Id = (string)Value;
	}

	private object get_422_PresetWrapper_Name(object instance)
	{
		return ((PresetWrapper)instance).Name;
	}

	private void set_422_PresetWrapper_Name(object instance, object Value)
	{
		((PresetWrapper)instance).Name = (string)Value;
	}

	private object get_423_PresetWrapper_IsPinned(object instance)
	{
		return ((PresetWrapper)instance).IsPinned;
	}

	private void set_423_PresetWrapper_IsPinned(object instance, object Value)
	{
		((PresetWrapper)instance).IsPinned = (bool)Value;
	}

	private object get_424_ServiceMonitorDetailWindow_ViewModel(object instance)
	{
		return ((ServiceMonitorDetailWindow)instance).ViewModel;
	}

	private object get_425_ServiceStatusWindow_ViewModel(object instance)
	{
		return ((ServiceStatusWindow)instance).ViewModel;
	}

	private object get_426_VideoResourcesWindow_CharacterVideos(object instance)
	{
		return ((VideoResourcesWindow)instance).CharacterVideos;
	}

	private object get_427_VideoItem_Title(object instance)
	{
		return ((VideoItem)instance).Title;
	}

	private void set_427_VideoItem_Title(object instance, object Value)
	{
		((VideoItem)instance).Title = (string)Value;
	}

	private object get_428_VideoItem_Cover(object instance)
	{
		return ((VideoItem)instance).Cover;
	}

	private void set_428_VideoItem_Cover(object instance, object Value)
	{
		((VideoItem)instance).Cover = (string)Value;
	}

	private object get_429_VideoItem_PageUrl(object instance)
	{
		return ((VideoItem)instance).PageUrl;
	}

	private void set_429_VideoItem_PageUrl(object instance, object Value)
	{
		((VideoItem)instance).PageUrl = (string)Value;
	}

	private object get_430_VideoResourcesWindow_CutsceneVideos(object instance)
	{
		return ((VideoResourcesWindow)instance).CutsceneVideos;
	}

	private object get_431_VideoResourcesWindow_IsLoading(object instance)
	{
		return ((VideoResourcesWindow)instance).IsLoading;
	}

	private void set_431_VideoResourcesWindow_IsLoading(object instance, object Value)
	{
		((VideoResourcesWindow)instance).IsLoading = (bool)Value;
	}

	private IXamlMember CreateXamlMember(string longMemberName)
	{
		XamlMember xamlMember = null;
		switch (longMemberName)
		{
		case "Microsoft.UI.Xaml.Controls.XamlControlsResources.UseCompactResources":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.XamlControlsResources");
			xamlMember = new XamlMember(this, "UseCompactResources", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_0_XamlControlsResources_UseCompactResources;
			xamlMember.Setter = set_0_XamlControlsResources_UseCompactResources;
			break;
		case "FufuLauncher.Helpers.TrimmedToolTip.IsEnabled":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.TrimmedToolTip");
			xamlMember = new XamlMember(this, "IsEnabled", "Boolean");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_1_TrimmedToolTip_IsEnabled;
			xamlMember.Setter = set_1_TrimmedToolTip_IsEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItemBase.IsSelected":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItemBase");
			xamlMember = new XamlMember(this, "IsSelected", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_2_NavigationViewItemBase_IsSelected;
			xamlMember.Setter = set_2_NavigationViewItemBase_IsSelected;
			break;
		case "FufuLauncher.Helpers.ImageFadeInHelper.IsFadeInEnabled":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.ImageFadeInHelper");
			xamlMember = new XamlMember(this, "IsFadeInEnabled", "Boolean");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_3_ImageFadeInHelper_IsFadeInEnabled;
			xamlMember.Setter = set_3_ImageFadeInHelper_IsFadeInEnabled;
			break;
		case "FufuLauncher.Helpers.Loc.Key":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.Loc");
			xamlMember = new XamlMember(this, "Key", "String");
			xamlMember.Getter = get_4_Loc_Key;
			xamlMember.Setter = set_4_Loc_Key;
			break;
		case "FufuLauncher.Controls.ColorPickerButton.Color":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.ColorPickerButton");
			xamlMember = new XamlMember(this, "Color", "Windows.UI.Color");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_5_ColorPickerButton_Color;
			xamlMember.Setter = set_5_ColorPickerButton_Color;
			break;
		case "FufuLauncher.Controls.ColorPickerButton.Header":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.ColorPickerButton");
			xamlMember = new XamlMember(this, "Header", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_6_ColorPickerButton_Header;
			xamlMember.Setter = set_6_ColorPickerButton_Header;
			break;
		case "Microsoft.UI.Xaml.Media.AcrylicBrush.TintColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Media.AcrylicBrush");
			xamlMember = new XamlMember(this, "TintColor", "Windows.UI.Color");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_7_AcrylicBrush_TintColor;
			xamlMember.Setter = set_7_AcrylicBrush_TintColor;
			break;
		case "Microsoft.UI.Xaml.Media.AcrylicBrush.TintOpacity":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Media.AcrylicBrush");
			xamlMember = new XamlMember(this, "TintOpacity", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_8_AcrylicBrush_TintOpacity;
			xamlMember.Setter = set_8_AcrylicBrush_TintOpacity;
			break;
		case "Microsoft.UI.Xaml.Media.AcrylicBrush.AlwaysUseFallback":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Media.AcrylicBrush");
			xamlMember = new XamlMember(this, "AlwaysUseFallback", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_9_AcrylicBrush_AlwaysUseFallback;
			xamlMember.Setter = set_9_AcrylicBrush_AlwaysUseFallback;
			break;
		case "Microsoft.UI.Xaml.Media.AcrylicBrush.TintLuminosityOpacity":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Media.AcrylicBrush");
			xamlMember = new XamlMember(this, "TintLuminosityOpacity", "System.Nullable`1<Double>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_10_AcrylicBrush_TintLuminosityOpacity;
			xamlMember.Setter = set_10_AcrylicBrush_TintLuminosityOpacity;
			break;
		case "Microsoft.UI.Xaml.Media.AcrylicBrush.TintTransitionDuration":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Media.AcrylicBrush");
			xamlMember = new XamlMember(this, "TintTransitionDuration", "TimeSpan");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_11_AcrylicBrush_TintTransitionDuration;
			xamlMember.Setter = set_11_AcrylicBrush_TintTransitionDuration;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_12_InfoBar_Content;
			xamlMember.Setter = set_12_InfoBar_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsOpen":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsOpen", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_13_InfoBar_IsOpen;
			xamlMember.Setter = set_13_InfoBar_IsOpen;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsClosable":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsClosable", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_14_InfoBar_IsClosable;
			xamlMember.Setter = set_14_InfoBar_IsClosable;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Message":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Message", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_15_InfoBar_Message;
			xamlMember.Setter = set_15_InfoBar_Message;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Severity":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Severity", "Microsoft.UI.Xaml.Controls.InfoBarSeverity");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_16_InfoBar_Severity;
			xamlMember.Setter = set_16_InfoBar_Severity;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.ActionButton":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "ActionButton", "Microsoft.UI.Xaml.Controls.Primitives.ButtonBase");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_17_InfoBar_ActionButton;
			xamlMember.Setter = set_17_InfoBar_ActionButton;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonCommand":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_18_InfoBar_CloseButtonCommand;
			xamlMember.Setter = set_18_InfoBar_CloseButtonCommand;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_19_InfoBar_CloseButtonCommandParameter;
			xamlMember.Setter = set_19_InfoBar_CloseButtonCommandParameter;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.CloseButtonStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "CloseButtonStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_20_InfoBar_CloseButtonStyle;
			xamlMember.Setter = set_20_InfoBar_CloseButtonStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.ContentTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "ContentTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_21_InfoBar_ContentTemplate;
			xamlMember.Setter = set_21_InfoBar_ContentTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IconSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IconSource", "Microsoft.UI.Xaml.Controls.IconSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_22_InfoBar_IconSource;
			xamlMember.Setter = set_22_InfoBar_IconSource;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.IsIconVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "IsIconVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_23_InfoBar_IsIconVisible;
			xamlMember.Setter = set_23_InfoBar_IsIconVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.InfoBarTemplateSettings");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_24_InfoBar_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.InfoBar.Title":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.InfoBar");
			xamlMember = new XamlMember(this, "Title", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_25_InfoBar_Title;
			xamlMember.Setter = set_25_InfoBar_Title;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_26_NumberBox_Header;
			xamlMember.Setter = set_26_NumberBox_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Value":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Value", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_27_NumberBox_Value;
			xamlMember.Setter = set_27_NumberBox_Value;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Minimum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Minimum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_28_NumberBox_Minimum;
			xamlMember.Setter = set_28_NumberBox_Minimum;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Maximum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Maximum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_29_NumberBox_Maximum;
			xamlMember.Setter = set_29_NumberBox_Maximum;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SpinButtonPlacementMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SpinButtonPlacementMode", "Microsoft.UI.Xaml.Controls.NumberBoxSpinButtonPlacementMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_30_NumberBox_SpinButtonPlacementMode;
			xamlMember.Setter = set_30_NumberBox_SpinButtonPlacementMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.AcceptsExpression":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "AcceptsExpression", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_31_NumberBox_AcceptsExpression;
			xamlMember.Setter = set_31_NumberBox_AcceptsExpression;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Description":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Description", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_32_NumberBox_Description;
			xamlMember.Setter = set_32_NumberBox_Description;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_33_NumberBox_HeaderTemplate;
			xamlMember.Setter = set_33_NumberBox_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.IsWrapEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "IsWrapEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_34_NumberBox_IsWrapEnabled;
			xamlMember.Setter = set_34_NumberBox_IsWrapEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.LargeChange":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "LargeChange", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_35_NumberBox_LargeChange;
			xamlMember.Setter = set_35_NumberBox_LargeChange;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.NumberFormatter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "NumberFormatter", "Windows.Globalization.NumberFormatting.INumberFormatter2");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_36_NumberBox_NumberFormatter;
			xamlMember.Setter = set_36_NumberBox_NumberFormatter;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.PlaceholderText":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "PlaceholderText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_37_NumberBox_PlaceholderText;
			xamlMember.Setter = set_37_NumberBox_PlaceholderText;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.PreventKeyboardDisplayOnProgrammaticFocus":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "PreventKeyboardDisplayOnProgrammaticFocus", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_38_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus;
			xamlMember.Setter = set_38_NumberBox_PreventKeyboardDisplayOnProgrammaticFocus;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SelectionFlyout":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SelectionFlyout", "Microsoft.UI.Xaml.Controls.Primitives.FlyoutBase");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_39_NumberBox_SelectionFlyout;
			xamlMember.Setter = set_39_NumberBox_SelectionFlyout;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SelectionHighlightColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SelectionHighlightColor", "Microsoft.UI.Xaml.Media.SolidColorBrush");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_40_NumberBox_SelectionHighlightColor;
			xamlMember.Setter = set_40_NumberBox_SelectionHighlightColor;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.SmallChange":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "SmallChange", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_41_NumberBox_SmallChange;
			xamlMember.Setter = set_41_NumberBox_SmallChange;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.Text":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "Text", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_42_NumberBox_Text;
			xamlMember.Setter = set_42_NumberBox_Text;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.TextReadingOrder":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "TextReadingOrder", "Microsoft.UI.Xaml.TextReadingOrder");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_43_NumberBox_TextReadingOrder;
			xamlMember.Setter = set_43_NumberBox_TextReadingOrder;
			break;
		case "Microsoft.UI.Xaml.Controls.NumberBox.ValidationMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NumberBox");
			xamlMember = new XamlMember(this, "ValidationMode", "Microsoft.UI.Xaml.Controls.NumberBoxValidationMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_44_NumberBox_ValidationMode;
			xamlMember.Setter = set_44_NumberBox_ValidationMode;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_45_Expander_Header;
			xamlMember.Setter = set_45_Expander_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_46_Expander_IsExpanded;
			xamlMember.Setter = set_46_Expander_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.ExpandDirection":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "ExpandDirection", "Microsoft.UI.Xaml.Controls.ExpandDirection");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_47_Expander_ExpandDirection;
			xamlMember.Setter = set_47_Expander_ExpandDirection;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_48_Expander_HeaderTemplate;
			xamlMember.Setter = set_48_Expander_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.HeaderTemplateSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "HeaderTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_49_Expander_HeaderTemplateSelector;
			xamlMember.Setter = set_49_Expander_HeaderTemplateSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.Expander.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Expander");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ExpanderTemplateSettings");
			xamlMember.Getter = get_50_Expander_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Controls.ImageSourcePanel.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.ImageSourcePanel");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.ImageSourceViewModel");
			xamlMember.Getter = get_51_ImageSourcePanel_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Controls.SpeedGraph.BackgroundMode":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "BackgroundMode", "FufuLauncher.Controls.SpeedGraphBackgroundMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_52_SpeedGraph_BackgroundMode;
			xamlMember.Setter = set_52_SpeedGraph_BackgroundMode;
			break;
		case "FufuLauncher.Controls.SpeedGraph.BackgroundShapeDistance":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "BackgroundShapeDistance", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_53_SpeedGraph_BackgroundShapeDistance;
			xamlMember.Setter = set_53_SpeedGraph_BackgroundShapeDistance;
			break;
		case "FufuLauncher.Controls.SpeedGraph.SpeedLineVisibility":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "SpeedLineVisibility", "Microsoft.UI.Xaml.Visibility");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_54_SpeedGraph_SpeedLineVisibility;
			xamlMember.Setter = set_54_SpeedGraph_SpeedLineVisibility;
			break;
		case "FufuLauncher.Controls.SpeedGraph.SpeedTextVisibility":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "SpeedTextVisibility", "Microsoft.UI.Xaml.Visibility");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_55_SpeedGraph_SpeedTextVisibility;
			xamlMember.Setter = set_55_SpeedGraph_SpeedTextVisibility;
			break;
		case "FufuLauncher.Controls.SpeedGraph.SpeedText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "SpeedText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_56_SpeedGraph_SpeedText;
			xamlMember.Setter = set_56_SpeedGraph_SpeedText;
			break;
		case "FufuLauncher.Controls.SpeedGraph.NoDataText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "NoDataText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_57_SpeedGraph_NoDataText;
			xamlMember.Setter = set_57_SpeedGraph_NoDataText;
			break;
		case "FufuLauncher.Controls.SpeedGraph.AutoUpdateSpeedText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.SpeedGraph");
			xamlMember = new XamlMember(this, "AutoUpdateSpeedText", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_58_SpeedGraph_AutoUpdateSpeedText;
			xamlMember.Setter = set_58_SpeedGraph_AutoUpdateSpeedText;
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.ClearColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "ClearColor", "Windows.UI.Color");
			xamlMember.Getter = get_59_CanvasControl_ClearColor;
			xamlMember.Setter = set_59_CanvasControl_ClearColor;
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.CustomDevice":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "CustomDevice", "Microsoft.Graphics.Canvas.CanvasDevice");
			xamlMember.Getter = get_60_CanvasControl_CustomDevice;
			xamlMember.Setter = set_60_CanvasControl_CustomDevice;
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.Device":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "Device", "Microsoft.Graphics.Canvas.CanvasDevice");
			xamlMember.Getter = get_61_CanvasControl_Device;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.Dpi":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "Dpi", "Single");
			xamlMember.Getter = get_62_CanvasControl_Dpi;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.DpiScale":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "DpiScale", "Single");
			xamlMember.Getter = get_63_CanvasControl_DpiScale;
			xamlMember.Setter = set_63_CanvasControl_DpiScale;
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.ForceSoftwareRenderer":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "ForceSoftwareRenderer", "Boolean");
			xamlMember.Getter = get_64_CanvasControl_ForceSoftwareRenderer;
			xamlMember.Setter = set_64_CanvasControl_ForceSoftwareRenderer;
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.ReadyToDraw":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "ReadyToDraw", "Boolean");
			xamlMember.Getter = get_65_CanvasControl_ReadyToDraw;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.Size":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "Size", "Windows.Foundation.Size");
			xamlMember.Getter = get_66_CanvasControl_Size;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl.UseSharedDevice":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.Graphics.Canvas.UI.Xaml.CanvasControl");
			xamlMember = new XamlMember(this, "UseSharedDevice", "Boolean");
			xamlMember.Getter = get_67_CanvasControl_UseSharedDevice;
			xamlMember.Setter = set_67_CanvasControl_UseSharedDevice;
			break;
		case "WinUIEx.WindowEx.WindowContent":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "WindowContent", "Object");
			xamlMember.Getter = get_68_WindowEx_WindowContent;
			xamlMember.Setter = set_68_WindowEx_WindowContent;
			break;
		case "WinUIEx.WindowEx.Title":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "Title", "String");
			xamlMember.Getter = get_69_WindowEx_Title;
			xamlMember.Setter = set_69_WindowEx_Title;
			break;
		case "WinUIEx.WindowEx.Width":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "Width", "Double");
			xamlMember.Getter = get_70_WindowEx_Width;
			xamlMember.Setter = set_70_WindowEx_Width;
			break;
		case "WinUIEx.WindowEx.Height":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "Height", "Double");
			xamlMember.Getter = get_71_WindowEx_Height;
			xamlMember.Setter = set_71_WindowEx_Height;
			break;
		case "WinUIEx.WindowEx.MinWidth":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "MinWidth", "Double");
			xamlMember.Getter = get_72_WindowEx_MinWidth;
			xamlMember.Setter = set_72_WindowEx_MinWidth;
			break;
		case "WinUIEx.WindowEx.MinHeight":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "MinHeight", "Double");
			xamlMember.Getter = get_73_WindowEx_MinHeight;
			xamlMember.Setter = set_73_WindowEx_MinHeight;
			break;
		case "WinUIEx.WindowEx.IsMaximizable":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsMaximizable", "Boolean");
			xamlMember.Getter = get_74_WindowEx_IsMaximizable;
			xamlMember.Setter = set_74_WindowEx_IsMaximizable;
			break;
		case "WinUIEx.WindowEx.IsMinimizable":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsMinimizable", "Boolean");
			xamlMember.Getter = get_75_WindowEx_IsMinimizable;
			xamlMember.Setter = set_75_WindowEx_IsMinimizable;
			break;
		case "WinUIEx.WindowEx.IsResizable":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsResizable", "Boolean");
			xamlMember.Getter = get_76_WindowEx_IsResizable;
			xamlMember.Setter = set_76_WindowEx_IsResizable;
			break;
		case "WinUIEx.WindowEx.AppWindow":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "AppWindow", "Microsoft.UI.Windowing.AppWindow");
			xamlMember.Getter = get_77_WindowEx_AppWindow;
			xamlMember.SetIsReadOnly();
			break;
		case "WinUIEx.WindowEx.TaskBarIcon":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "TaskBarIcon", "WinUIEx.Icon");
			xamlMember.Getter = get_78_WindowEx_TaskBarIcon;
			xamlMember.Setter = set_78_WindowEx_TaskBarIcon;
			break;
		case "WinUIEx.WindowEx.PersistenceId":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "PersistenceId", "String");
			xamlMember.Getter = get_79_WindowEx_PersistenceId;
			xamlMember.Setter = set_79_WindowEx_PersistenceId;
			break;
		case "WinUIEx.WindowEx.IsTitleBarVisible":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsTitleBarVisible", "Boolean");
			xamlMember.Getter = get_80_WindowEx_IsTitleBarVisible;
			xamlMember.Setter = set_80_WindowEx_IsTitleBarVisible;
			break;
		case "WinUIEx.WindowEx.IsVisibleInTray":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsVisibleInTray", "Boolean");
			xamlMember.Getter = get_81_WindowEx_IsVisibleInTray;
			xamlMember.Setter = set_81_WindowEx_IsVisibleInTray;
			break;
		case "WinUIEx.WindowEx.WindowState":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "WindowState", "WinUIEx.WindowState");
			xamlMember.Getter = get_82_WindowEx_WindowState;
			xamlMember.Setter = set_82_WindowEx_WindowState;
			break;
		case "WinUIEx.WindowEx.IsShownInSwitchers":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsShownInSwitchers", "Boolean");
			xamlMember.Getter = get_83_WindowEx_IsShownInSwitchers;
			xamlMember.Setter = set_83_WindowEx_IsShownInSwitchers;
			break;
		case "WinUIEx.WindowEx.IsAlwaysOnTop":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "IsAlwaysOnTop", "Boolean");
			xamlMember.Getter = get_84_WindowEx_IsAlwaysOnTop;
			xamlMember.Setter = set_84_WindowEx_IsAlwaysOnTop;
			break;
		case "WinUIEx.WindowEx.Presenter":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "Presenter", "Microsoft.UI.Windowing.AppWindowPresenter");
			xamlMember.Getter = get_85_WindowEx_Presenter;
			xamlMember.SetIsReadOnly();
			break;
		case "WinUIEx.WindowEx.PresenterKind":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "PresenterKind", "Microsoft.UI.Windowing.AppWindowPresenterKind");
			xamlMember.Getter = get_86_WindowEx_PresenterKind;
			xamlMember.Setter = set_86_WindowEx_PresenterKind;
			break;
		case "WinUIEx.WindowEx.MaxWidth":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "MaxWidth", "Double");
			xamlMember.Getter = get_87_WindowEx_MaxWidth;
			xamlMember.Setter = set_87_WindowEx_MaxWidth;
			break;
		case "WinUIEx.WindowEx.MaxHeight":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "MaxHeight", "Double");
			xamlMember.Getter = get_88_WindowEx_MaxHeight;
			xamlMember.Setter = set_88_WindowEx_MaxHeight;
			break;
		case "WinUIEx.WindowEx.Backdrop":
			_ = (XamlUserType)GetXamlTypeByName("WinUIEx.WindowEx");
			xamlMember = new XamlMember(this, "Backdrop", "WinUIEx.SystemBackdrop");
			xamlMember.Getter = get_89_WindowEx_Backdrop;
			xamlMember.Setter = set_89_WindowEx_Backdrop;
			break;
		case "H.NotifyIcon.TaskbarIcon.IconSource":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "IconSource", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_90_TaskbarIcon_IconSource;
			xamlMember.Setter = set_90_TaskbarIcon_IconSource;
			break;
		case "H.NotifyIcon.TaskbarIcon.ToolTipText":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "ToolTipText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_91_TaskbarIcon_ToolTipText;
			xamlMember.Setter = set_91_TaskbarIcon_ToolTipText;
			break;
		case "H.NotifyIcon.TaskbarIcon.LeftClickCommand":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "LeftClickCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_92_TaskbarIcon_LeftClickCommand;
			xamlMember.Setter = set_92_TaskbarIcon_LeftClickCommand;
			break;
		case "H.NotifyIcon.TaskbarIcon.DoubleClickCommand":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "DoubleClickCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_93_TaskbarIcon_DoubleClickCommand;
			xamlMember.Setter = set_93_TaskbarIcon_DoubleClickCommand;
			break;
		case "H.NotifyIcon.TaskbarIcon.RightClickCommand":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "RightClickCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_94_TaskbarIcon_RightClickCommand;
			xamlMember.Setter = set_94_TaskbarIcon_RightClickCommand;
			break;
		case "H.NotifyIcon.TaskbarIcon.TrayIcon":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "TrayIcon", "H.NotifyIcon.Core.TrayIcon");
			xamlMember.Getter = get_95_TaskbarIcon_TrayIcon;
			xamlMember.SetIsReadOnly();
			break;
		case "H.NotifyIcon.TaskbarIcon.IsCreated":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "IsCreated", "Boolean");
			xamlMember.Getter = get_96_TaskbarIcon_IsCreated;
			xamlMember.SetIsReadOnly();
			break;
		case "H.NotifyIcon.TaskbarIcon.IsDisposed":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "IsDisposed", "Boolean");
			xamlMember.Getter = get_97_TaskbarIcon_IsDisposed;
			xamlMember.SetIsReadOnly();
			break;
		case "H.NotifyIcon.TaskbarIcon.SupportsCustomToolTips":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "SupportsCustomToolTips", "Boolean");
			xamlMember.Getter = get_98_TaskbarIcon_SupportsCustomToolTips;
			xamlMember.SetIsReadOnly();
			break;
		case "H.NotifyIcon.TaskbarIcon.NoLeftClickDelay":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "NoLeftClickDelay", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_99_TaskbarIcon_NoLeftClickDelay;
			xamlMember.Setter = set_99_TaskbarIcon_NoLeftClickDelay;
			break;
		case "H.NotifyIcon.TaskbarIcon.DoubleClickCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "DoubleClickCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_100_TaskbarIcon_DoubleClickCommandParameter;
			xamlMember.Setter = set_100_TaskbarIcon_DoubleClickCommandParameter;
			break;
		case "H.NotifyIcon.TaskbarIcon.LeftClickCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "LeftClickCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_101_TaskbarIcon_LeftClickCommandParameter;
			xamlMember.Setter = set_101_TaskbarIcon_LeftClickCommandParameter;
			break;
		case "H.NotifyIcon.TaskbarIcon.RightClickCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "RightClickCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_102_TaskbarIcon_RightClickCommandParameter;
			xamlMember.Setter = set_102_TaskbarIcon_RightClickCommandParameter;
			break;
		case "H.NotifyIcon.TaskbarIcon.MiddleClickCommand":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "MiddleClickCommand", "System.Windows.Input.ICommand");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_103_TaskbarIcon_MiddleClickCommand;
			xamlMember.Setter = set_103_TaskbarIcon_MiddleClickCommand;
			break;
		case "H.NotifyIcon.TaskbarIcon.MiddleClickCommandParameter":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "MiddleClickCommandParameter", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_104_TaskbarIcon_MiddleClickCommandParameter;
			xamlMember.Setter = set_104_TaskbarIcon_MiddleClickCommandParameter;
			break;
		case "H.NotifyIcon.TaskbarIcon.MenuActivation":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "MenuActivation", "H.NotifyIcon.Core.PopupActivationMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_105_TaskbarIcon_MenuActivation;
			xamlMember.Setter = set_105_TaskbarIcon_MenuActivation;
			break;
		case "H.NotifyIcon.TaskbarIcon.ContextMenuMode":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "ContextMenuMode", "H.NotifyIcon.ContextMenuMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_106_TaskbarIcon_ContextMenuMode;
			xamlMember.Setter = set_106_TaskbarIcon_ContextMenuMode;
			break;
		case "H.NotifyIcon.TaskbarIcon.PopupActivation":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "PopupActivation", "H.NotifyIcon.Core.PopupActivationMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_107_TaskbarIcon_PopupActivation;
			xamlMember.Setter = set_107_TaskbarIcon_PopupActivation;
			break;
		case "H.NotifyIcon.TaskbarIcon.TrayPopup":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "TrayPopup", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_108_TaskbarIcon_TrayPopup;
			xamlMember.Setter = set_108_TaskbarIcon_TrayPopup;
			break;
		case "H.NotifyIcon.TaskbarIcon.TrayPopupResolved":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "TrayPopupResolved", "Microsoft.UI.Xaml.Controls.Primitives.Popup");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_109_TaskbarIcon_TrayPopupResolved;
			xamlMember.SetIsReadOnly();
			break;
		case "H.NotifyIcon.TaskbarIcon.PopupPlacement":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "PopupPlacement", "Microsoft.UI.Xaml.Controls.Primitives.PlacementMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_110_TaskbarIcon_PopupPlacement;
			xamlMember.Setter = set_110_TaskbarIcon_PopupPlacement;
			break;
		case "H.NotifyIcon.TaskbarIcon.PopupOffset":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "PopupOffset", "Microsoft.UI.Xaml.Thickness");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_111_TaskbarIcon_PopupOffset;
			xamlMember.Setter = set_111_TaskbarIcon_PopupOffset;
			break;
		case "H.NotifyIcon.TaskbarIcon.Id":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "Id", "Guid");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_112_TaskbarIcon_Id;
			xamlMember.Setter = set_112_TaskbarIcon_Id;
			break;
		case "H.NotifyIcon.TaskbarIcon.CustomName":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "CustomName", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_113_TaskbarIcon_CustomName;
			xamlMember.Setter = set_113_TaskbarIcon_CustomName;
			break;
		case "H.NotifyIcon.TaskbarIcon.Icon":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "Icon", "System.Drawing.Icon");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_114_TaskbarIcon_Icon;
			xamlMember.Setter = set_114_TaskbarIcon_Icon;
			break;
		case "H.NotifyIcon.TaskbarIcon.TrayToolTip":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "TrayToolTip", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_115_TaskbarIcon_TrayToolTip;
			xamlMember.Setter = set_115_TaskbarIcon_TrayToolTip;
			break;
		case "H.NotifyIcon.TaskbarIcon.TrayToolTipResolved":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "TrayToolTipResolved", "Microsoft.UI.Xaml.Controls.ToolTip");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_116_TaskbarIcon_TrayToolTipResolved;
			xamlMember.SetIsReadOnly();
			break;
		case "H.NotifyIcon.TaskbarIcon.ParentTaskbarIcon":
			_ = (XamlUserType)GetXamlTypeByName("H.NotifyIcon.TaskbarIcon");
			xamlMember = new XamlMember(this, "ParentTaskbarIcon", "H.NotifyIcon.TaskbarIcon");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsDependencyProperty();
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_117_TaskbarIcon_ParentTaskbarIcon;
			xamlMember.Setter = set_117_TaskbarIcon_ParentTaskbarIcon;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneDisplayMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneDisplayMode", "Microsoft.UI.Xaml.Controls.NavigationViewPaneDisplayMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_118_NavigationView_PaneDisplayMode;
			xamlMember.Setter = set_118_NavigationView_PaneDisplayMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsPaneOpen":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsPaneOpen", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_119_NavigationView_IsPaneOpen;
			xamlMember.Setter = set_119_NavigationView_IsPaneOpen;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsBackButtonVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsBackButtonVisible", "Microsoft.UI.Xaml.Controls.NavigationViewBackButtonVisible");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_120_NavigationView_IsBackButtonVisible;
			xamlMember.Setter = set_120_NavigationView_IsBackButtonVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsSettingsVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsSettingsVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_121_NavigationView_IsSettingsVisible;
			xamlMember.Setter = set_121_NavigationView_IsSettingsVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsPaneToggleButtonVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsPaneToggleButtonVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_122_NavigationView_IsPaneToggleButtonVisible;
			xamlMember.Setter = set_122_NavigationView_IsPaneToggleButtonVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.OpenPaneLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "OpenPaneLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_123_NavigationView_OpenPaneLength;
			xamlMember.Setter = set_123_NavigationView_OpenPaneLength;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.CompactPaneLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "CompactPaneLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_124_NavigationView_CompactPaneLength;
			xamlMember.Setter = set_124_NavigationView_CompactPaneLength;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneHeader":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneHeader", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_125_NavigationView_PaneHeader;
			xamlMember.Setter = set_125_NavigationView_PaneHeader;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_126_NavigationView_MenuItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneFooter":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneFooter", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_127_NavigationView_PaneFooter;
			xamlMember.Setter = set_127_NavigationView_PaneFooter;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.FooterMenuItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "FooterMenuItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_128_NavigationView_FooterMenuItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.AlwaysShowHeader":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "AlwaysShowHeader", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_129_NavigationView_AlwaysShowHeader;
			xamlMember.Setter = set_129_NavigationView_AlwaysShowHeader;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.AutoSuggestBox":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "AutoSuggestBox", "Microsoft.UI.Xaml.Controls.AutoSuggestBox");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_130_NavigationView_AutoSuggestBox;
			xamlMember.Setter = set_130_NavigationView_AutoSuggestBox;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.CompactModeThresholdWidth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "CompactModeThresholdWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_131_NavigationView_CompactModeThresholdWidth;
			xamlMember.Setter = set_131_NavigationView_CompactModeThresholdWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.ContentOverlay":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "ContentOverlay", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_132_NavigationView_ContentOverlay;
			xamlMember.Setter = set_132_NavigationView_ContentOverlay;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.DisplayMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "DisplayMode", "Microsoft.UI.Xaml.Controls.NavigationViewDisplayMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_133_NavigationView_DisplayMode;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.ExpandedModeThresholdWidth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "ExpandedModeThresholdWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_134_NavigationView_ExpandedModeThresholdWidth;
			xamlMember.Setter = set_134_NavigationView_ExpandedModeThresholdWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.FooterMenuItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "FooterMenuItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_135_NavigationView_FooterMenuItemsSource;
			xamlMember.Setter = set_135_NavigationView_FooterMenuItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_136_NavigationView_Header;
			xamlMember.Setter = set_136_NavigationView_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_137_NavigationView_HeaderTemplate;
			xamlMember.Setter = set_137_NavigationView_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsBackEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsBackEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_138_NavigationView_IsBackEnabled;
			xamlMember.Setter = set_138_NavigationView_IsBackEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsPaneVisible":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsPaneVisible", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_139_NavigationView_IsPaneVisible;
			xamlMember.Setter = set_139_NavigationView_IsPaneVisible;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.IsTitleBarAutoPaddingEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "IsTitleBarAutoPaddingEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_140_NavigationView_IsTitleBarAutoPaddingEnabled;
			xamlMember.Setter = set_140_NavigationView_IsTitleBarAutoPaddingEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemContainerStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemContainerStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_141_NavigationView_MenuItemContainerStyle;
			xamlMember.Setter = set_141_NavigationView_MenuItemContainerStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemContainerStyleSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemContainerStyleSelector", "Microsoft.UI.Xaml.Controls.StyleSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_142_NavigationView_MenuItemContainerStyleSelector;
			xamlMember.Setter = set_142_NavigationView_MenuItemContainerStyleSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_143_NavigationView_MenuItemTemplate;
			xamlMember.Setter = set_143_NavigationView_MenuItemTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemTemplateSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_144_NavigationView_MenuItemTemplateSelector;
			xamlMember.Setter = set_144_NavigationView_MenuItemTemplateSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.MenuItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "MenuItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_145_NavigationView_MenuItemsSource;
			xamlMember.Setter = set_145_NavigationView_MenuItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.OverflowLabelMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "OverflowLabelMode", "Microsoft.UI.Xaml.Controls.NavigationViewOverflowLabelMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_146_NavigationView_OverflowLabelMode;
			xamlMember.Setter = set_146_NavigationView_OverflowLabelMode;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneCustomContent":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneCustomContent", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_147_NavigationView_PaneCustomContent;
			xamlMember.Setter = set_147_NavigationView_PaneCustomContent;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneTitle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneTitle", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_148_NavigationView_PaneTitle;
			xamlMember.Setter = set_148_NavigationView_PaneTitle;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.PaneToggleButtonStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "PaneToggleButtonStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_149_NavigationView_PaneToggleButtonStyle;
			xamlMember.Setter = set_149_NavigationView_PaneToggleButtonStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.SelectedItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "SelectedItem", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_150_NavigationView_SelectedItem;
			xamlMember.Setter = set_150_NavigationView_SelectedItem;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.SelectionFollowsFocus":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "SelectionFollowsFocus", "Microsoft.UI.Xaml.Controls.NavigationViewSelectionFollowsFocus");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_151_NavigationView_SelectionFollowsFocus;
			xamlMember.Setter = set_151_NavigationView_SelectionFollowsFocus;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.SettingsItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "SettingsItem", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_152_NavigationView_SettingsItem;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.ShoulderNavigationEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "ShoulderNavigationEnabled", "Microsoft.UI.Xaml.Controls.NavigationViewShoulderNavigationEnabled");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_153_NavigationView_ShoulderNavigationEnabled;
			xamlMember.Setter = set_153_NavigationView_ShoulderNavigationEnabled;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationView.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationView");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.NavigationViewTemplateSettings");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_154_NavigationView_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Helpers.ImageFadeInHelper.DurationMilliseconds":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.ImageFadeInHelper");
			xamlMember = new XamlMember(this, "DurationMilliseconds", "Int32");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_155_ImageFadeInHelper_DurationMilliseconds;
			xamlMember.Setter = set_155_ImageFadeInHelper_DurationMilliseconds;
			break;
		case "FufuLauncher.Helpers.ImageFadeInHelper.EnableRetry":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.ImageFadeInHelper");
			xamlMember = new XamlMember(this, "EnableRetry", "Boolean");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_156_ImageFadeInHelper_EnableRetry;
			xamlMember.Setter = set_156_ImageFadeInHelper_EnableRetry;
			break;
		case "FufuLauncher.Helpers.ImageFadeInHelper.MaxRetries":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.ImageFadeInHelper");
			xamlMember = new XamlMember(this, "MaxRetries", "Int32");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_157_ImageFadeInHelper_MaxRetries;
			xamlMember.Setter = set_157_ImageFadeInHelper_MaxRetries;
			break;
		case "FufuLauncher.Helpers.ImageFadeInHelper.RetryDelayMilliseconds":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.ImageFadeInHelper");
			xamlMember = new XamlMember(this, "RetryDelayMilliseconds", "Int32");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_158_ImageFadeInHelper_RetryDelayMilliseconds;
			xamlMember.Setter = set_158_ImageFadeInHelper_RetryDelayMilliseconds;
			break;
		case "FufuLauncher.Helpers.ImageFadeInHelper.FallbackSource":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Helpers.ImageFadeInHelper");
			xamlMember = new XamlMember(this, "FallbackSource", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.DependencyObject");
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_159_ImageFadeInHelper_FallbackSource;
			xamlMember.Setter = set_159_ImageFadeInHelper_FallbackSource;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.TopLeft":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "TopLeft", "Double");
			xamlMember.Getter = get_160_CornerRadius_TopLeft;
			xamlMember.Setter = set_160_CornerRadius_TopLeft;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.TopRight":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "TopRight", "Double");
			xamlMember.Getter = get_161_CornerRadius_TopRight;
			xamlMember.Setter = set_161_CornerRadius_TopRight;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.BottomRight":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "BottomRight", "Double");
			xamlMember.Getter = get_162_CornerRadius_BottomRight;
			xamlMember.Setter = set_162_CornerRadius_BottomRight;
			break;
		case "Microsoft.UI.Xaml.CornerRadius.BottomLeft":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.CornerRadius");
			xamlMember = new XamlMember(this, "BottomLeft", "Double");
			xamlMember.Getter = get_163_CornerRadius_BottomLeft;
			xamlMember.Setter = set_163_CornerRadius_BottomLeft;
			break;
		case "Microsoft.UI.Xaml.Thickness.Left":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Left", "Double");
			xamlMember.Getter = get_164_Thickness_Left;
			xamlMember.Setter = set_164_Thickness_Left;
			break;
		case "Microsoft.UI.Xaml.Thickness.Top":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Top", "Double");
			xamlMember.Getter = get_165_Thickness_Top;
			xamlMember.Setter = set_165_Thickness_Top;
			break;
		case "Microsoft.UI.Xaml.Thickness.Right":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Right", "Double");
			xamlMember.Getter = get_166_Thickness_Right;
			xamlMember.Setter = set_166_Thickness_Right;
			break;
		case "Microsoft.UI.Xaml.Thickness.Bottom":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Thickness");
			xamlMember = new XamlMember(this, "Bottom", "Double");
			xamlMember.Getter = get_167_Thickness_Bottom;
			xamlMember.Setter = set_167_Thickness_Bottom;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.Icon":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "Icon", "Microsoft.UI.Xaml.Controls.IconElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_168_NavigationViewItem_Icon;
			xamlMember.Setter = set_168_NavigationViewItem_Icon;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.CompactPaneLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "CompactPaneLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_169_NavigationViewItem_CompactPaneLength;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.HasUnrealizedChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_170_NavigationViewItem_HasUnrealizedChildren;
			xamlMember.Setter = set_170_NavigationViewItem_HasUnrealizedChildren;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.InfoBadge":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "InfoBadge", "Microsoft.UI.Xaml.Controls.InfoBadge");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_171_NavigationViewItem_InfoBadge;
			xamlMember.Setter = set_171_NavigationViewItem_InfoBadge;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.IsChildSelected":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "IsChildSelected", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_172_NavigationViewItem_IsChildSelected;
			xamlMember.Setter = set_172_NavigationViewItem_IsChildSelected;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_173_NavigationViewItem_IsExpanded;
			xamlMember.Setter = set_173_NavigationViewItem_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.MenuItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "MenuItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_174_NavigationViewItem_MenuItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.MenuItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "MenuItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_175_NavigationViewItem_MenuItemsSource;
			xamlMember.Setter = set_175_NavigationViewItem_MenuItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.NavigationViewItem.SelectsOnInvoked":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.NavigationViewItem");
			xamlMember = new XamlMember(this, "SelectsOnInvoked", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_176_NavigationViewItem_SelectsOnInvoked;
			xamlMember.Setter = set_176_NavigationViewItem_SelectsOnInvoked;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeGlyph":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeGlyph", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_177_PersonPicture_BadgeGlyph;
			xamlMember.Setter = set_177_PersonPicture_BadgeGlyph;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeImageSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeImageSource", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_178_PersonPicture_BadgeImageSource;
			xamlMember.Setter = set_178_PersonPicture_BadgeImageSource;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeNumber":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeNumber", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_179_PersonPicture_BadgeNumber;
			xamlMember.Setter = set_179_PersonPicture_BadgeNumber;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.BadgeText":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "BadgeText", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_180_PersonPicture_BadgeText;
			xamlMember.Setter = set_180_PersonPicture_BadgeText;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.Contact":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "Contact", "Windows.ApplicationModel.Contacts.Contact");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_181_PersonPicture_Contact;
			xamlMember.Setter = set_181_PersonPicture_Contact;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.DisplayName":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "DisplayName", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_182_PersonPicture_DisplayName;
			xamlMember.Setter = set_182_PersonPicture_DisplayName;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.Initials":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "Initials", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_183_PersonPicture_Initials;
			xamlMember.Setter = set_183_PersonPicture_Initials;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.IsGroup":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "IsGroup", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_184_PersonPicture_IsGroup;
			xamlMember.Setter = set_184_PersonPicture_IsGroup;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.PreferSmallImage":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "PreferSmallImage", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_185_PersonPicture_PreferSmallImage;
			xamlMember.Setter = set_185_PersonPicture_PreferSmallImage;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.ProfilePicture":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "ProfilePicture", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_186_PersonPicture_ProfilePicture;
			xamlMember.Setter = set_186_PersonPicture_ProfilePicture;
			break;
		case "Microsoft.UI.Xaml.Controls.PersonPicture.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.PersonPicture");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.PersonPictureTemplateSettings");
			xamlMember.Getter = get_187_PersonPicture_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.MainWindow.CurrentGlobalBackground":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.MainWindow");
			xamlMember = new XamlMember(this, "CurrentGlobalBackground", "FufuLauncher.Services.Background.BackgroundRenderResult");
			xamlMember.Getter = get_188_MainWindow_CurrentGlobalBackground;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.MainWindow.IsAgreementShowing":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.MainWindow");
			xamlMember = new XamlMember(this, "IsAgreementShowing", "Boolean");
			xamlMember.Getter = get_189_MainWindow_IsAgreementShowing;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.MainWindow.ShowWindowCommand":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.MainWindow");
			xamlMember = new XamlMember(this, "ShowWindowCommand", "CommunityToolkit.Mvvm.Input.IRelayCommand");
			xamlMember.Getter = get_190_MainWindow_ShowWindowCommand;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.MainWindow.ExitApplicationCommand":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.MainWindow");
			xamlMember = new XamlMember(this, "ExitApplicationCommand", "CommunityToolkit.Mvvm.Input.IRelayCommand");
			xamlMember.Getter = get_191_MainWindow_ExitApplicationCommand;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.MainWindow.ShowTrayMenuCommand":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.MainWindow");
			xamlMember = new XamlMember(this, "ShowTrayMenuCommand", "CommunityToolkit.Mvvm.Input.IRelayCommand");
			xamlMember.Getter = get_192_MainWindow_ShowTrayMenuCommand;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Controls.ItemRarityBackground.Rarity":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.ItemRarityBackground");
			xamlMember = new XamlMember(this, "Rarity", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_193_ItemRarityBackground_Rarity;
			xamlMember.Setter = set_193_ItemRarityBackground_Rarity;
			break;
		case "FufuLauncher.Controls.ItemRarityBackground.BackgroundImageSource":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.ItemRarityBackground");
			xamlMember = new XamlMember(this, "BackgroundImageSource", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_194_ItemRarityBackground_BackgroundImageSource;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Controls.ItemRarityBackground.FallbackBrush":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Controls.ItemRarityBackground");
			xamlMember = new XamlMember(this, "FallbackBrush", "Microsoft.UI.Xaml.Media.Brush");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_195_ItemRarityBackground_FallbackBrush;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.CloudPasswordInput.Label":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.CloudPasswordInput");
			xamlMember = new XamlMember(this, "Label", "String");
			xamlMember.Getter = get_196_CloudPasswordInput_Label;
			xamlMember.Setter = set_196_CloudPasswordInput_Label;
			break;
		case "FufuLauncher.Views.CloudPasswordInput.PlaceholderText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.CloudPasswordInput");
			xamlMember = new XamlMember(this, "PlaceholderText", "String");
			xamlMember.Getter = get_197_CloudPasswordInput_PlaceholderText;
			xamlMember.Setter = set_197_CloudPasswordInput_PlaceholderText;
			break;
		case "FufuLauncher.Views.CloudPasswordInput.Password":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.CloudPasswordInput");
			xamlMember = new XamlMember(this, "Password", "String");
			xamlMember.Getter = get_198_CloudPasswordInput_Password;
			xamlMember.Setter = set_198_CloudPasswordInput_Password;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.RemoteImage.Source":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.RemoteImage");
			xamlMember = new XamlMember(this, "Source", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_199_RemoteImage_Source;
			xamlMember.Setter = set_199_RemoteImage_Source;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.AvatarId":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "AvatarId", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_200_AvatarCard_AvatarId;
			xamlMember.Setter = set_200_AvatarCard_AvatarId;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.IconUrl":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "IconUrl", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_201_AvatarCard_IconUrl;
			xamlMember.Setter = set_201_AvatarCard_IconUrl;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.Level":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "Level", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_202_AvatarCard_Level;
			xamlMember.Setter = set_202_AvatarCard_Level;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.Rarity":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "Rarity", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_203_AvatarCard_Rarity;
			xamlMember.Setter = set_203_AvatarCard_Rarity;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.CharacterName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "CharacterName", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_204_AvatarCard_CharacterName;
			xamlMember.Setter = set_204_AvatarCard_CharacterName;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.Caption":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "Caption", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_205_AvatarCard_Caption;
			xamlMember.Setter = set_205_AvatarCard_Caption;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.AvatarCard.CardWidth":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.AvatarCard");
			xamlMember = new XamlMember(this, "CardWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_206_AvatarCard_CardWidth;
			xamlMember.Setter = set_206_AvatarCard_CardWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemTemplate", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_207_ItemsRepeater_ItemTemplate;
			xamlMember.Setter = set_207_ItemsRepeater_ItemTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_208_ItemsRepeater_ItemsSource;
			xamlMember.Setter = set_208_ItemsRepeater_ItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.Layout":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "Layout", "Microsoft.UI.Xaml.Controls.Layout");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_209_ItemsRepeater_Layout;
			xamlMember.Setter = set_209_ItemsRepeater_Layout;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.Background":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "Background", "Microsoft.UI.Xaml.Media.Brush");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_210_ItemsRepeater_Background;
			xamlMember.Setter = set_210_ItemsRepeater_Background;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.HorizontalCacheLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "HorizontalCacheLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_211_ItemsRepeater_HorizontalCacheLength;
			xamlMember.Setter = set_211_ItemsRepeater_HorizontalCacheLength;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemTransitionProvider":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemTransitionProvider", "Microsoft.UI.Xaml.Controls.ItemCollectionTransitionProvider");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_212_ItemsRepeater_ItemTransitionProvider;
			xamlMember.Setter = set_212_ItemsRepeater_ItemTransitionProvider;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.ItemsSourceView":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "ItemsSourceView", "Microsoft.UI.Xaml.Controls.ItemsSourceView");
			xamlMember.Getter = get_213_ItemsRepeater_ItemsSourceView;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ItemsRepeater.VerticalCacheLength":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemsRepeater");
			xamlMember = new XamlMember(this, "VerticalCacheLength", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_214_ItemsRepeater_VerticalCacheLength;
			xamlMember.Setter = set_214_ItemsRepeater_VerticalCacheLength;
			break;
		case "Microsoft.UI.Xaml.Controls.StackLayout.Spacing":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.StackLayout");
			xamlMember = new XamlMember(this, "Spacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_215_StackLayout_Spacing;
			xamlMember.Setter = set_215_StackLayout_Spacing;
			break;
		case "Microsoft.UI.Xaml.Controls.StackLayout.Orientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.StackLayout");
			xamlMember = new XamlMember(this, "Orientation", "Microsoft.UI.Xaml.Controls.Orientation");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_216_StackLayout_Orientation;
			xamlMember.Setter = set_216_StackLayout_Orientation;
			break;
		case "Microsoft.UI.Xaml.Controls.Layout.IndexBasedLayoutOrientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.Layout");
			xamlMember = new XamlMember(this, "IndexBasedLayoutOrientation", "Microsoft.UI.Xaml.Controls.IndexBasedLayoutOrientation");
			xamlMember.Getter = get_217_Layout_IndexBasedLayoutOrientation;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.ItemsStretch":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "ItemsStretch", "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsStretch");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_218_UniformGridLayout_ItemsStretch;
			xamlMember.Setter = set_218_UniformGridLayout_ItemsStretch;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinColumnSpacing":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinColumnSpacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_219_UniformGridLayout_MinColumnSpacing;
			xamlMember.Setter = set_219_UniformGridLayout_MinColumnSpacing;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinItemHeight":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinItemHeight", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_220_UniformGridLayout_MinItemHeight;
			xamlMember.Setter = set_220_UniformGridLayout_MinItemHeight;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinItemWidth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinItemWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_221_UniformGridLayout_MinItemWidth;
			xamlMember.Setter = set_221_UniformGridLayout_MinItemWidth;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MinRowSpacing":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MinRowSpacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_222_UniformGridLayout_MinRowSpacing;
			xamlMember.Setter = set_222_UniformGridLayout_MinRowSpacing;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.ItemsJustification":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "ItemsJustification", "Microsoft.UI.Xaml.Controls.UniformGridLayoutItemsJustification");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_223_UniformGridLayout_ItemsJustification;
			xamlMember.Setter = set_223_UniformGridLayout_ItemsJustification;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.MaximumRowsOrColumns":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "MaximumRowsOrColumns", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_224_UniformGridLayout_MaximumRowsOrColumns;
			xamlMember.Setter = set_224_UniformGridLayout_MaximumRowsOrColumns;
			break;
		case "Microsoft.UI.Xaml.Controls.UniformGridLayout.Orientation":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.UniformGridLayout");
			xamlMember = new XamlMember(this, "Orientation", "Microsoft.UI.Xaml.Controls.Orientation");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_225_UniformGridLayout_Orientation;
			xamlMember.Setter = set_225_UniformGridLayout_Orientation;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.Display":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "Display", "FufuLauncher.Models.CycleChallenge.SpiralAbyssDisplay");
			xamlMember.Getter = get_226_SpiralAbyssPanel_Display;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.KpiCards":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "KpiCards", "System.Collections.Generic.IReadOnlyList`1<FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssKpiCard>");
			xamlMember.Getter = get_227_SpiralAbyssPanel_KpiCards;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.Floors":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "Floors", "System.Collections.Generic.IReadOnlyList`1<FufuLauncher.Models.CycleChallenge.SpiralAbyssFloor>");
			xamlMember.Getter = get_228_SpiralAbyssPanel_Floors;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.RankSections":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "RankSections", "System.Collections.Generic.IReadOnlyList`1<FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssRankSectionView>");
			xamlMember.Getter = get_229_SpiralAbyssPanel_RankSections;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ShowContent":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ShowContent", "Boolean");
			xamlMember.Getter = get_230_SpiralAbyssPanel_ShowContent;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ShowEmpty":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ShowEmpty", "Boolean");
			xamlMember.Getter = get_231_SpiralAbyssPanel_ShowEmpty;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ShowLocked":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ShowLocked", "Boolean");
			xamlMember.Getter = get_232_SpiralAbyssPanel_ShowLocked;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ShowError":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ShowError", "Boolean");
			xamlMember.Getter = get_233_SpiralAbyssPanel_ShowError;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ShowRanks":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ShowRanks", "Boolean");
			xamlMember.Getter = get_234_SpiralAbyssPanel_ShowRanks;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ShowSkippedFloor":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ShowSkippedFloor", "Boolean");
			xamlMember.Getter = get_235_SpiralAbyssPanel_ShowSkippedFloor;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.SkippedFloorText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "SkippedFloorText", "String");
			xamlMember.Getter = get_236_SpiralAbyssPanel_SkippedFloorText;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.EmptyText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "EmptyText", "String");
			xamlMember.Getter = get_237_SpiralAbyssPanel_EmptyText;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.LockedText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "LockedText", "String");
			xamlMember.Getter = get_238_SpiralAbyssPanel_LockedText;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.ErrorText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "ErrorText", "String");
			xamlMember.Getter = get_239_SpiralAbyssPanel_ErrorText;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel.Region":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.SpiralAbyssPanel");
			xamlMember = new XamlMember(this, "Region", "String");
			xamlMember.Getter = get_240_SpiralAbyssPanel_Region;
			xamlMember.Setter = set_240_SpiralAbyssPanel_Region;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.Display":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "Display", "FufuLauncher.Models.CycleChallenge.HardChallengeDisplay");
			xamlMember.Getter = get_241_StygianPanel_Display;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.Region":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "Region", "String");
			xamlMember.Getter = get_242_StygianPanel_Region;
			xamlMember.Setter = set_242_StygianPanel_Region;
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.Mode":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "Mode", "FufuLauncher.Models.CycleChallenge.StygianMode");
			xamlMember.Getter = get_243_StygianPanel_Mode;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.IsSoloSelected":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "IsSoloSelected", "Boolean");
			xamlMember.Getter = get_244_StygianPanel_IsSoloSelected;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.IsCoopSelected":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "IsCoopSelected", "Boolean");
			xamlMember.Getter = get_245_StygianPanel_IsCoopSelected;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.ShowNoCoopHint":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "ShowNoCoopHint", "Boolean");
			xamlMember.Getter = get_246_StygianPanel_ShowNoCoopHint;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.StygianPanel.ShowModeEmpty":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.StygianPanel");
			xamlMember = new XamlMember(this, "ShowModeEmpty", "Boolean");
			xamlMember.Getter = get_247_StygianPanel_ShowModeEmpty;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.TheaterPanel.Display":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.TheaterPanel");
			xamlMember = new XamlMember(this, "Display", "FufuLauncher.Models.CycleChallenge.RoleCombatDisplay");
			xamlMember.Getter = get_248_TheaterPanel_Display;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.CycleChallenge.TheaterPanel.Region":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.CycleChallenge.TheaterPanel");
			xamlMember = new XamlMember(this, "Region", "String");
			xamlMember.Getter = get_249_TheaterPanel_Region;
			xamlMember.Setter = set_249_TheaterPanel_Region;
			break;
		case "FufuLauncher.Views.GameAnnouncementBanner.BannerUrl":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GameAnnouncementBanner");
			xamlMember = new XamlMember(this, "BannerUrl", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_250_GameAnnouncementBanner_BannerUrl;
			xamlMember.Setter = set_250_GameAnnouncementBanner_BannerUrl;
			break;
		case "FufuLauncher.Views.GameRoleSelector.Scope":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GameRoleSelector");
			xamlMember = new XamlMember(this, "Scope", "FufuLauncher.Services.GameRoleScope");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_251_GameRoleSelector_Scope;
			xamlMember.Setter = set_251_GameRoleSelector_Scope;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.HDRNotSupported":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "HDRNotSupported", "Boolean");
			xamlMember.Getter = get_252_GenshinHDRSettingPanel_HDRNotSupported;
			xamlMember.Setter = set_252_GenshinHDRSettingPanel_HDRNotSupported;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.HDRNotEnabled":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "HDRNotEnabled", "Boolean");
			xamlMember.Getter = get_253_GenshinHDRSettingPanel_HDRNotEnabled;
			xamlMember.Setter = set_253_GenshinHDRSettingPanel_HDRNotEnabled;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.HDREnabled":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "HDREnabled", "Boolean");
			xamlMember.Getter = get_254_GenshinHDRSettingPanel_HDREnabled;
			xamlMember.Setter = set_254_GenshinHDRSettingPanel_HDREnabled;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.SystemHDRStatusText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "SystemHDRStatusText", "String");
			xamlMember.Getter = get_255_GenshinHDRSettingPanel_SystemHDRStatusText;
			xamlMember.Setter = set_255_GenshinHDRSettingPanel_SystemHDRStatusText;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.DisplayColorSpace":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "DisplayColorSpace", "String");
			xamlMember.Getter = get_256_GenshinHDRSettingPanel_DisplayColorSpace;
			xamlMember.Setter = set_256_GenshinHDRSettingPanel_DisplayColorSpace;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.DisplayMaxLuminance":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "DisplayMaxLuminance", "String");
			xamlMember.Getter = get_257_GenshinHDRSettingPanel_DisplayMaxLuminance;
			xamlMember.Setter = set_257_GenshinHDRSettingPanel_DisplayMaxLuminance;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.DisplayFullFrameLuminance":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "DisplayFullFrameLuminance", "String");
			xamlMember.Getter = get_258_GenshinHDRSettingPanel_DisplayFullFrameLuminance;
			xamlMember.Setter = set_258_GenshinHDRSettingPanel_DisplayFullFrameLuminance;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.DisplaySdrWhiteLevel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "DisplaySdrWhiteLevel", "String");
			xamlMember.Getter = get_259_GenshinHDRSettingPanel_DisplaySdrWhiteLevel;
			xamlMember.Setter = set_259_GenshinHDRSettingPanel_DisplaySdrWhiteLevel;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.DisplayInfomation":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "DisplayInfomation", "String");
			xamlMember.Getter = get_260_GenshinHDRSettingPanel_DisplayInfomation;
			xamlMember.Setter = set_260_GenshinHDRSettingPanel_DisplayInfomation;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.MaxLuminance":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "MaxLuminance", "Int32");
			xamlMember.Getter = get_261_GenshinHDRSettingPanel_MaxLuminance;
			xamlMember.Setter = set_261_GenshinHDRSettingPanel_MaxLuminance;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.SceneLuminance":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "SceneLuminance", "Int32");
			xamlMember.Getter = get_262_GenshinHDRSettingPanel_SceneLuminance;
			xamlMember.Setter = set_262_GenshinHDRSettingPanel_SceneLuminance;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.UILuminance":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "UILuminance", "Int32");
			xamlMember.Getter = get_263_GenshinHDRSettingPanel_UILuminance;
			xamlMember.Setter = set_263_GenshinHDRSettingPanel_UILuminance;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.IsGenshinHDRForceEnabled":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "IsGenshinHDRForceEnabled", "Boolean");
			xamlMember.Getter = get_264_GenshinHDRSettingPanel_IsGenshinHDRForceEnabled;
			xamlMember.Setter = set_264_GenshinHDRSettingPanel_IsGenshinHDRForceEnabled;
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.ResetCommand":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "ResetCommand", "CommunityToolkit.Mvvm.Input.IRelayCommand");
			xamlMember.Getter = get_265_GenshinHDRSettingPanel_ResetCommand;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.GenshinHDRSettingPanel.AutoAdjustCommand":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinHDRSettingPanel");
			xamlMember = new XamlMember(this, "AutoAdjustCommand", "CommunityToolkit.Mvvm.Input.IRelayCommand");
			xamlMember.Getter = get_266_GenshinHDRSettingPanel_AutoAdjustCommand;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.LaunchConfigurationPanel.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.LaunchConfigurationPanel");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.LaunchConfigurationViewModel");
			xamlMember.Getter = get_267_LaunchConfigurationPanel_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.IsIndeterminate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_268_ProgressBar_IsIndeterminate;
			xamlMember.Setter = set_268_ProgressBar_IsIndeterminate;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowError":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "ShowError", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_269_ProgressBar_ShowError;
			xamlMember.Setter = set_269_ProgressBar_ShowError;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.ShowPaused":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "ShowPaused", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_270_ProgressBar_ShowPaused;
			xamlMember.Setter = set_270_ProgressBar_ShowPaused;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressBar.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressBar");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressBarTemplateSettings");
			xamlMember.Getter = get_271_ProgressBar_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.Controls.QuickFpsConfigurationPanel.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.Controls.QuickFpsConfigurationPanel");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.QuickFpsConfigurationViewModel");
			xamlMember.Getter = get_272_QuickFpsConfigurationPanel_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.IsActive":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "IsActive", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_273_ProgressRing_IsActive;
			xamlMember.Setter = set_273_ProgressRing_IsActive;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.IsIndeterminate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "IsIndeterminate", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_274_ProgressRing_IsIndeterminate;
			xamlMember.Setter = set_274_ProgressRing_IsIndeterminate;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Maximum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Maximum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_275_ProgressRing_Maximum;
			xamlMember.Setter = set_275_ProgressRing_Maximum;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Minimum":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Minimum", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_276_ProgressRing_Minimum;
			xamlMember.Setter = set_276_ProgressRing_Minimum;
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.TemplateSettings":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "TemplateSettings", "Microsoft.UI.Xaml.Controls.ProgressRingTemplateSettings");
			xamlMember.Getter = get_277_ProgressRing_TemplateSettings;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ProgressRing.Value":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ProgressRing");
			xamlMember = new XamlMember(this, "Value", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_278_ProgressRing_Value;
			xamlMember.Setter = set_278_ProgressRing_Value;
			break;
		case "FufuLauncher.Views.GachaDialog.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaDialog");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.GachaViewModel");
			xamlMember.Getter = get_279_GachaDialog_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MobileCaptchaDialog.Mobile":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MobileCaptchaDialog");
			xamlMember = new XamlMember(this, "Mobile", "String");
			xamlMember.Getter = get_280_MobileCaptchaDialog_Mobile;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MobileCaptchaDialog.Captcha":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MobileCaptchaDialog");
			xamlMember = new XamlMember(this, "Captcha", "String");
			xamlMember.Getter = get_281_MobileCaptchaDialog_Captcha;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MobileCaptchaDialog.ActionType":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MobileCaptchaDialog");
			xamlMember = new XamlMember(this, "ActionType", "String");
			xamlMember.Getter = get_282_MobileCaptchaDialog_ActionType;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MobileCaptchaDialog.Aigis":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MobileCaptchaDialog");
			xamlMember = new XamlMember(this, "Aigis", "String");
			xamlMember.Getter = get_283_MobileCaptchaDialog_Aigis;
			xamlMember.Setter = set_283_MobileCaptchaDialog_Aigis;
			break;
		case "FufuLauncher.Views.OverseaEmailVerificationDialog.Aigis":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OverseaEmailVerificationDialog");
			xamlMember = new XamlMember(this, "Aigis", "String");
			xamlMember.Getter = get_284_OverseaEmailVerificationDialog_Aigis;
			xamlMember.Setter = set_284_OverseaEmailVerificationDialog_Aigis;
			break;
		case "FufuLauncher.Views.OverseaPasswordLoginDialog.Account":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OverseaPasswordLoginDialog");
			xamlMember = new XamlMember(this, "Account", "String");
			xamlMember.Getter = get_285_OverseaPasswordLoginDialog_Account;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.OverseaPasswordLoginDialog.Password":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OverseaPasswordLoginDialog");
			xamlMember = new XamlMember(this, "Password", "String");
			xamlMember.Getter = get_286_OverseaPasswordLoginDialog_Password;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.OverseaPasswordLoginDialog.Aigis":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OverseaPasswordLoginDialog");
			xamlMember = new XamlMember(this, "Aigis", "String");
			xamlMember.Getter = get_287_OverseaPasswordLoginDialog_Aigis;
			xamlMember.Setter = set_287_OverseaPasswordLoginDialog_Aigis;
			break;
		case "FufuLauncher.Views.OverseaPasswordLoginDialog.Verify":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OverseaPasswordLoginDialog");
			xamlMember = new XamlMember(this, "Verify", "String");
			xamlMember.Getter = get_288_OverseaPasswordLoginDialog_Verify;
			xamlMember.Setter = set_288_OverseaPasswordLoginDialog_Verify;
			break;
		case "FufuLauncher.Views.AccountPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.AccountPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.AccountViewModel");
			xamlMember.Getter = get_289_AccountPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.AccountPage.ControlPanelViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.AccountPage");
			xamlMember = new XamlMember(this, "ControlPanelViewModel", "FufuLauncher.ViewModels.ControlPanelViewModel");
			xamlMember.Getter = get_290_AccountPage_ControlPanelViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.AgreementPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.AgreementPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.AgreementViewModel");
			xamlMember.Getter = get_291_AgreementPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.WebView2.CanGoBack":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.WebView2");
			xamlMember = new XamlMember(this, "CanGoBack", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_292_WebView2_CanGoBack;
			xamlMember.Setter = set_292_WebView2_CanGoBack;
			break;
		case "Microsoft.UI.Xaml.Controls.WebView2.CanGoForward":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.WebView2");
			xamlMember = new XamlMember(this, "CanGoForward", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_293_WebView2_CanGoForward;
			xamlMember.Setter = set_293_WebView2_CanGoForward;
			break;
		case "Microsoft.UI.Xaml.Controls.WebView2.CoreWebView2":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.WebView2");
			xamlMember = new XamlMember(this, "CoreWebView2", "Microsoft.Web.WebView2.Core.CoreWebView2");
			xamlMember.Getter = get_294_WebView2_CoreWebView2;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.WebView2.DefaultBackgroundColor":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.WebView2");
			xamlMember = new XamlMember(this, "DefaultBackgroundColor", "Windows.UI.Color");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_295_WebView2_DefaultBackgroundColor;
			xamlMember.Setter = set_295_WebView2_DefaultBackgroundColor;
			break;
		case "Microsoft.UI.Xaml.Controls.WebView2.Source":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.WebView2");
			xamlMember = new XamlMember(this, "Source", "System.Uri");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_296_WebView2_Source;
			xamlMember.Setter = set_296_WebView2_Source;
			break;
		case "FufuLauncher.Views.ControlPanelPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ControlPanelPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.ControlPanelViewModel");
			xamlMember.Getter = get_297_ControlPanelPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.ControlPanelPage.MainViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ControlPanelPage");
			xamlMember = new XamlMember(this, "MainViewModel", "FufuLauncher.ViewModels.MainViewModel");
			xamlMember.Getter = get_298_ControlPanelPage_MainViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.CycleChallengePage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.CycleChallengePage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.CycleChallengeViewModel");
			xamlMember.Getter = get_299_CycleChallengePage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.DataPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DataPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.DataViewModel");
			xamlMember.Getter = get_300_DataPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.EasterEggPage.AppTitleBarElement":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.EasterEggPage");
			xamlMember = new XamlMember(this, "AppTitleBarElement", "Microsoft.UI.Xaml.UIElement");
			xamlMember.Getter = get_301_EasterEggPage_AppTitleBarElement;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.GameAnnouncementListPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GameAnnouncementListPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.GameAnnouncementViewModel");
			xamlMember.Getter = get_302_GameAnnouncementListPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.SelectionMode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "SelectionMode", "Microsoft.UI.Xaml.Controls.TreeViewSelectionMode");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_303_TreeView_SelectionMode;
			xamlMember.Setter = set_303_TreeView_SelectionMode;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.CanReorderItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "CanReorderItems", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_304_TreeView_CanReorderItems;
			xamlMember.Setter = set_304_TreeView_CanReorderItems;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.CanDragItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "CanDragItems", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_305_TreeView_CanDragItems;
			xamlMember.Setter = set_305_TreeView_CanDragItems;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.ItemTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "ItemTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_306_TreeView_ItemTemplate;
			xamlMember.Setter = set_306_TreeView_ItemTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.ItemContainerStyle":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "ItemContainerStyle", "Microsoft.UI.Xaml.Style");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_307_TreeView_ItemContainerStyle;
			xamlMember.Setter = set_307_TreeView_ItemContainerStyle;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.ItemContainerStyleSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "ItemContainerStyleSelector", "Microsoft.UI.Xaml.Controls.StyleSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_308_TreeView_ItemContainerStyleSelector;
			xamlMember.Setter = set_308_TreeView_ItemContainerStyleSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.ItemContainerTransitions":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "ItemContainerTransitions", "Microsoft.UI.Xaml.Media.Animation.TransitionCollection");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_309_TreeView_ItemContainerTransitions;
			xamlMember.Setter = set_309_TreeView_ItemContainerTransitions;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.ItemTemplateSelector":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "ItemTemplateSelector", "Microsoft.UI.Xaml.Controls.DataTemplateSelector");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_310_TreeView_ItemTemplateSelector;
			xamlMember.Setter = set_310_TreeView_ItemTemplateSelector;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.ItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "ItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_311_TreeView_ItemsSource;
			xamlMember.Setter = set_311_TreeView_ItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.RootNodes":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "RootNodes", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
			xamlMember.Getter = get_312_TreeView_RootNodes;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Children":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Children", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
			xamlMember.Getter = get_313_TreeViewNode_Children;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Content":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Content", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_314_TreeViewNode_Content;
			xamlMember.Setter = set_314_TreeViewNode_Content;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Depth":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Depth", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_315_TreeViewNode_Depth;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasChildren", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_316_TreeViewNode_HasChildren;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.HasUnrealizedChildren":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "HasUnrealizedChildren", "Boolean");
			xamlMember.Getter = get_317_TreeViewNode_HasUnrealizedChildren;
			xamlMember.Setter = set_317_TreeViewNode_HasUnrealizedChildren;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.IsExpanded":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "IsExpanded", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_318_TreeViewNode_IsExpanded;
			xamlMember.Setter = set_318_TreeViewNode_IsExpanded;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeViewNode.Parent":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember = new XamlMember(this, "Parent", "Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember.Getter = get_319_TreeViewNode_Parent;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.SelectedItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "SelectedItem", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_320_TreeView_SelectedItem;
			xamlMember.Setter = set_320_TreeView_SelectedItem;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.SelectedItems":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "SelectedItems", "System.Collections.Generic.IList`1<Object>");
			xamlMember.Getter = get_321_TreeView_SelectedItems;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.SelectedNode":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "SelectedNode", "Microsoft.UI.Xaml.Controls.TreeViewNode");
			xamlMember.Getter = get_322_TreeView_SelectedNode;
			xamlMember.Setter = set_322_TreeView_SelectedNode;
			break;
		case "Microsoft.UI.Xaml.Controls.TreeView.SelectedNodes":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.TreeView");
			xamlMember = new XamlMember(this, "SelectedNodes", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.TreeViewNode>");
			xamlMember.Getter = get_323_TreeView_SelectedNodes;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.HelpPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.HelpPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.HelpViewModel");
			xamlMember.Getter = get_324_HelpPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.LanguageSelectionPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.LanguageSelectionPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.LanguageSelectionViewModel");
			xamlMember.Getter = get_325_LanguageSelectionPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MainPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MainPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.MainViewModel");
			xamlMember.Getter = get_326_MainPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MainPage.OpenLinkCommand":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MainPage");
			xamlMember = new XamlMember(this, "OpenLinkCommand", "Microsoft.UI.Xaml.Input.XamlUICommand");
			xamlMember.Getter = get_327_MainPage_OpenLinkCommand;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.OtherPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OtherPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.OtherViewModel");
			xamlMember.Getter = get_328_OtherPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Selectors.PluginConfigTemplateSelector.BooleanTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.PluginConfigTemplateSelector");
			xamlMember = new XamlMember(this, "BooleanTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_329_PluginConfigTemplateSelector_BooleanTemplate;
			xamlMember.Setter = set_329_PluginConfigTemplateSelector_BooleanTemplate;
			break;
		case "FufuLauncher.Selectors.PluginConfigTemplateSelector.NumberTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.PluginConfigTemplateSelector");
			xamlMember = new XamlMember(this, "NumberTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_330_PluginConfigTemplateSelector_NumberTemplate;
			xamlMember.Setter = set_330_PluginConfigTemplateSelector_NumberTemplate;
			break;
		case "FufuLauncher.Selectors.PluginConfigTemplateSelector.TextTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.PluginConfigTemplateSelector");
			xamlMember = new XamlMember(this, "TextTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_331_PluginConfigTemplateSelector_TextTemplate;
			xamlMember.Setter = set_331_PluginConfigTemplateSelector_TextTemplate;
			break;
		case "FufuLauncher.Selectors.PluginConfigTemplateSelector.ChoiceTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.PluginConfigTemplateSelector");
			xamlMember = new XamlMember(this, "ChoiceTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_332_PluginConfigTemplateSelector_ChoiceTemplate;
			xamlMember.Setter = set_332_PluginConfigTemplateSelector_ChoiceTemplate;
			break;
		case "FufuLauncher.Views.PluginPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.PluginViewModel");
			xamlMember.Getter = get_333_PluginPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PluginPage.MainViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginPage");
			xamlMember = new XamlMember(this, "MainViewModel", "FufuLauncher.ViewModels.MainViewModel");
			xamlMember.Getter = get_334_PluginPage_MainViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PluginPage.ControlPanelViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginPage");
			xamlMember = new XamlMember(this, "ControlPanelViewModel", "FufuLauncher.ViewModels.ControlPanelViewModel");
			xamlMember.Getter = get_335_PluginPage_ControlPanelViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Selectors.SettingTemplateSelector.BoolTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.SettingTemplateSelector");
			xamlMember = new XamlMember(this, "BoolTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_336_SettingTemplateSelector_BoolTemplate;
			xamlMember.Setter = set_336_SettingTemplateSelector_BoolTemplate;
			break;
		case "FufuLauncher.Selectors.SettingTemplateSelector.NumberTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.SettingTemplateSelector");
			xamlMember = new XamlMember(this, "NumberTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_337_SettingTemplateSelector_NumberTemplate;
			xamlMember.Setter = set_337_SettingTemplateSelector_NumberTemplate;
			break;
		case "FufuLauncher.Selectors.SettingTemplateSelector.StringTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.SettingTemplateSelector");
			xamlMember = new XamlMember(this, "StringTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_338_SettingTemplateSelector_StringTemplate;
			xamlMember.Setter = set_338_SettingTemplateSelector_StringTemplate;
			break;
		case "FufuLauncher.Selectors.SettingTemplateSelector.KeyTemplate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Selectors.SettingTemplateSelector");
			xamlMember = new XamlMember(this, "KeyTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.Getter = get_339_SettingTemplateSelector_KeyTemplate;
			xamlMember.Setter = set_339_SettingTemplateSelector_KeyTemplate;
			break;
		case "FufuLauncher.Views.PluginSettingsPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginSettingsPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.PluginSettingsViewModel");
			xamlMember.Getter = get_340_PluginSettingsPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PluginSettingsPage.MainVM":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginSettingsPage");
			xamlMember = new XamlMember(this, "MainVM", "FufuLauncher.ViewModels.MainViewModel");
			xamlMember.Getter = get_341_PluginSettingsPage_MainVM;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PluginSettingsPage.ControlPanelVM":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginSettingsPage");
			xamlMember = new XamlMember(this, "ControlPanelVM", "FufuLauncher.ViewModels.ControlPanelViewModel");
			xamlMember.Getter = get_342_PluginSettingsPage_ControlPanelVM;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem.GroupName":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem");
			xamlMember = new XamlMember(this, "GroupName", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_343_RadioMenuFlyoutItem_GroupName;
			xamlMember.Setter = set_343_RadioMenuFlyoutItem_GroupName;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem.IsChecked":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem");
			xamlMember = new XamlMember(this, "IsChecked", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_344_RadioMenuFlyoutItem_IsChecked;
			xamlMember.Setter = set_344_RadioMenuFlyoutItem_IsChecked;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem.AreCheckStatesEnabled":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioMenuFlyoutItem");
			xamlMember = new XamlMember(this, "AreCheckStatesEnabled", "Boolean");
			xamlMember.SetTargetTypeName("Microsoft.UI.Xaml.Controls.MenuFlyoutSubItem");
			xamlMember.SetIsDependencyProperty();
			xamlMember.SetIsAttachable();
			xamlMember.Getter = get_345_RadioMenuFlyoutItem_AreCheckStatesEnabled;
			xamlMember.Setter = set_345_RadioMenuFlyoutItem_AreCheckStatesEnabled;
			break;
		case "FufuLauncher.Views.PluginStorePage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginStorePage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.PluginStoreViewModel");
			xamlMember.Getter = get_346_PluginStorePage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PluginStorePage.SkeletonItems":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginStorePage");
			xamlMember = new XamlMember(this, "SkeletonItems", "System.Collections.Generic.IReadOnlyList`1<Int32>");
			xamlMember.Getter = get_347_PluginStorePage_SkeletonItems;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.SettingsPage.QuickFpsKeyChoices":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.SettingsPage");
			xamlMember = new XamlMember(this, "QuickFpsKeyChoices", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.ViewModels.VirtualKeyOption>");
			xamlMember.Getter = get_348_SettingsPage_QuickFpsKeyChoices;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.ViewModels.VirtualKeyOption.KeyCode":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.ViewModels.VirtualKeyOption");
			xamlMember = new XamlMember(this, "KeyCode", "Int32");
			xamlMember.Getter = get_349_VirtualKeyOption_KeyCode;
			xamlMember.Setter = set_349_VirtualKeyOption_KeyCode;
			break;
		case "FufuLauncher.ViewModels.VirtualKeyOption.KeyName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.ViewModels.VirtualKeyOption");
			xamlMember = new XamlMember(this, "KeyName", "String");
			xamlMember.Getter = get_350_VirtualKeyOption_KeyName;
			xamlMember.Setter = set_350_VirtualKeyOption_KeyName;
			break;
		case "FufuLauncher.Views.SettingsPage.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.SettingsPage");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.SettingsViewModel");
			xamlMember.Getter = get_351_SettingsPage_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Media.MicaBackdrop.Kind":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Media.MicaBackdrop");
			xamlMember = new XamlMember(this, "Kind", "Microsoft.UI.Composition.SystemBackdrops.MicaKind");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_352_MicaBackdrop_Kind;
			xamlMember.Setter = set_352_MicaBackdrop_Kind;
			break;
		case "FufuLauncher.Views.AchievementWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.AchievementWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.Models.AchievementViewModel");
			xamlMember.Getter = get_353_AchievementWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.AchievementWindow.CurrentProfileName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.AchievementWindow");
			xamlMember = new XamlMember(this, "CurrentProfileName", "String");
			xamlMember.Getter = get_354_AchievementWindow_CurrentProfileName;
			xamlMember.Setter = set_354_AchievementWindow_CurrentProfileName;
			break;
		case "FufuLauncher.Views.CheckinCalendarWindow.Rewards":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.CheckinCalendarWindow");
			xamlMember = new XamlMember(this, "Rewards", "System.Collections.ObjectModel.ObservableCollection`1<MihoyoBBS.CalendarRewardItem>");
			xamlMember.Getter = get_355_CheckinCalendarWindow_Rewards;
			xamlMember.SetIsReadOnly();
			break;
		case "MihoyoBBS.CalendarRewardItem.Icon":
			_ = (XamlUserType)GetXamlTypeByName("MihoyoBBS.CalendarRewardItem");
			xamlMember = new XamlMember(this, "Icon", "String");
			xamlMember.Getter = get_356_CalendarRewardItem_Icon;
			xamlMember.Setter = set_356_CalendarRewardItem_Icon;
			break;
		case "MihoyoBBS.CalendarRewardItem.Name":
			_ = (XamlUserType)GetXamlTypeByName("MihoyoBBS.CalendarRewardItem");
			xamlMember = new XamlMember(this, "Name", "String");
			xamlMember.Getter = get_357_CalendarRewardItem_Name;
			xamlMember.Setter = set_357_CalendarRewardItem_Name;
			break;
		case "MihoyoBBS.CalendarRewardItem.Count":
			_ = (XamlUserType)GetXamlTypeByName("MihoyoBBS.CalendarRewardItem");
			xamlMember = new XamlMember(this, "Count", "Int32");
			xamlMember.Getter = get_358_CalendarRewardItem_Count;
			xamlMember.Setter = set_358_CalendarRewardItem_Count;
			break;
		case "MihoyoBBS.CalendarRewardItem.CountText":
			_ = (XamlUserType)GetXamlTypeByName("MihoyoBBS.CalendarRewardItem");
			xamlMember = new XamlMember(this, "CountText", "String");
			xamlMember.Getter = get_359_CalendarRewardItem_CountText;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.CheckinCalendarWindow.RoleSelection":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.CheckinCalendarWindow");
			xamlMember = new XamlMember(this, "RoleSelection", "FufuLauncher.Services.GameRoleScope");
			xamlMember.Getter = get_360_CheckinCalendarWindow_RoleSelection;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.Items":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "Items", "System.Collections.Generic.IList`1<Object>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_361_RadioButtons_Items;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.MaxColumns":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "MaxColumns", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_362_RadioButtons_MaxColumns;
			xamlMember.Setter = set_362_RadioButtons_MaxColumns;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.Header":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "Header", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_363_RadioButtons_Header;
			xamlMember.Setter = set_363_RadioButtons_Header;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.HeaderTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "HeaderTemplate", "Microsoft.UI.Xaml.DataTemplate");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_364_RadioButtons_HeaderTemplate;
			xamlMember.Setter = set_364_RadioButtons_HeaderTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.ItemTemplate":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "ItemTemplate", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_365_RadioButtons_ItemTemplate;
			xamlMember.Setter = set_365_RadioButtons_ItemTemplate;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.ItemsSource":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "ItemsSource", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_366_RadioButtons_ItemsSource;
			xamlMember.Setter = set_366_RadioButtons_ItemsSource;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.SelectedIndex":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "SelectedIndex", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_367_RadioButtons_SelectedIndex;
			xamlMember.Setter = set_367_RadioButtons_SelectedIndex;
			break;
		case "Microsoft.UI.Xaml.Controls.RadioButtons.SelectedItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.RadioButtons");
			xamlMember = new XamlMember(this, "SelectedItem", "Object");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_368_RadioButtons_SelectedItem;
			xamlMember.Setter = set_368_RadioButtons_SelectedItem;
			break;
		case "Microsoft.UI.Xaml.Controls.SelectorBar.Items":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.SelectorBar");
			xamlMember = new XamlMember(this, "Items", "System.Collections.Generic.IList`1<Microsoft.UI.Xaml.Controls.SelectorBarItem>");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_369_SelectorBar_Items;
			xamlMember.SetIsReadOnly();
			break;
		case "Microsoft.UI.Xaml.Controls.ItemContainer.Child":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemContainer");
			xamlMember = new XamlMember(this, "Child", "Microsoft.UI.Xaml.UIElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_370_ItemContainer_Child;
			xamlMember.Setter = set_370_ItemContainer_Child;
			break;
		case "Microsoft.UI.Xaml.Controls.SelectorBarItem.Text":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.SelectorBarItem");
			xamlMember = new XamlMember(this, "Text", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_371_SelectorBarItem_Text;
			xamlMember.Setter = set_371_SelectorBarItem_Text;
			break;
		case "Microsoft.UI.Xaml.Controls.ItemContainer.IsSelected":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.ItemContainer");
			xamlMember = new XamlMember(this, "IsSelected", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_372_ItemContainer_IsSelected;
			xamlMember.Setter = set_372_ItemContainer_IsSelected;
			break;
		case "Microsoft.UI.Xaml.Controls.SelectorBarItem.Icon":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.SelectorBarItem");
			xamlMember = new XamlMember(this, "Icon", "Microsoft.UI.Xaml.Controls.IconElement");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_373_SelectorBarItem_Icon;
			xamlMember.Setter = set_373_SelectorBarItem_Icon;
			break;
		case "Microsoft.UI.Xaml.Controls.SelectorBar.SelectedItem":
			_ = (XamlUserType)GetXamlTypeByName("Microsoft.UI.Xaml.Controls.SelectorBar");
			xamlMember = new XamlMember(this, "SelectedItem", "Microsoft.UI.Xaml.Controls.SelectorBarItem");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_374_SelectorBar_SelectedItem;
			xamlMember.Setter = set_374_SelectorBar_SelectedItem;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.MaterialGroups":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "MaterialGroups", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.MaterialGroup>");
			xamlMember.Getter = get_375_DailyNoteWindow_MaterialGroups;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MaterialGroup.CategoryName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MaterialGroup");
			xamlMember = new XamlMember(this, "CategoryName", "String");
			xamlMember.Getter = get_376_MaterialGroup_CategoryName;
			xamlMember.Setter = set_376_MaterialGroup_CategoryName;
			break;
		case "FufuLauncher.Views.MaterialGroup.Items":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MaterialGroup");
			xamlMember = new XamlMember(this, "Items", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.MaterialItem>");
			xamlMember.Getter = get_377_MaterialGroup_Items;
			xamlMember.Setter = set_377_MaterialGroup_Items;
			break;
		case "FufuLauncher.Views.MaterialItem.Name":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MaterialItem");
			xamlMember = new XamlMember(this, "Name", "String");
			xamlMember.Getter = get_378_MaterialItem_Name;
			xamlMember.Setter = set_378_MaterialItem_Name;
			break;
		case "FufuLauncher.Views.MaterialItem.IconImage":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MaterialItem");
			xamlMember = new XamlMember(this, "IconImage", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.Getter = get_379_MaterialItem_IconImage;
			xamlMember.Setter = set_379_MaterialItem_IconImage;
			break;
		case "FufuLauncher.Views.MaterialItem.DomainName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MaterialItem");
			xamlMember = new XamlMember(this, "DomainName", "String");
			xamlMember.Getter = get_380_MaterialItem_DomainName;
			xamlMember.Setter = set_380_MaterialItem_DomainName;
			break;
		case "FufuLauncher.Views.MaterialItem.Materials":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MaterialItem");
			xamlMember = new XamlMember(this, "Materials", "System.Collections.Generic.List`1<Microsoft.UI.Xaml.Media.ImageSource>");
			xamlMember.Getter = get_381_MaterialItem_Materials;
			xamlMember.Setter = set_381_MaterialItem_Materials;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.Activities":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "Activities", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.ActivityItem>");
			xamlMember.Getter = get_382_DailyNoteWindow_Activities;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.ActivityItem.Title":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ActivityItem");
			xamlMember = new XamlMember(this, "Title", "String");
			xamlMember.Getter = get_383_ActivityItem_Title;
			xamlMember.Setter = set_383_ActivityItem_Title;
			break;
		case "FufuLauncher.Views.ActivityItem.Subtitle":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ActivityItem");
			xamlMember = new XamlMember(this, "Subtitle", "String");
			xamlMember.Getter = get_384_ActivityItem_Subtitle;
			xamlMember.Setter = set_384_ActivityItem_Subtitle;
			break;
		case "FufuLauncher.Views.ActivityItem.Image":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ActivityItem");
			xamlMember = new XamlMember(this, "Image", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.Getter = get_385_ActivityItem_Image;
			xamlMember.Setter = set_385_ActivityItem_Image;
			break;
		case "FufuLauncher.Views.ActivityItem.Countdown":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ActivityItem");
			xamlMember = new XamlMember(this, "Countdown", "String");
			xamlMember.Getter = get_386_ActivityItem_Countdown;
			xamlMember.Setter = set_386_ActivityItem_Countdown;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.TodayDate":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "TodayDate", "String");
			xamlMember.Getter = get_387_DailyNoteWindow_TodayDate;
			xamlMember.Setter = set_387_DailyNoteWindow_TodayDate;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.StatusText":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "StatusText", "String");
			xamlMember.Getter = get_388_DailyNoteWindow_StatusText;
			xamlMember.Setter = set_388_DailyNoteWindow_StatusText;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.BirthdayRoleName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "BirthdayRoleName", "String");
			xamlMember.Getter = get_389_DailyNoteWindow_BirthdayRoleName;
			xamlMember.Setter = set_389_DailyNoteWindow_BirthdayRoleName;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.BirthdayRoleIcon":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "BirthdayRoleIcon", "Microsoft.UI.Xaml.Media.ImageSource");
			xamlMember.Getter = get_390_DailyNoteWindow_BirthdayRoleIcon;
			xamlMember.Setter = set_390_DailyNoteWindow_BirthdayRoleIcon;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.BirthdayInfoVisibility":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "BirthdayInfoVisibility", "Microsoft.UI.Xaml.Visibility");
			xamlMember.Getter = get_391_DailyNoteWindow_BirthdayInfoVisibility;
			xamlMember.Setter = set_391_DailyNoteWindow_BirthdayInfoVisibility;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.IsLoadingMaterials":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "IsLoadingMaterials", "Boolean");
			xamlMember.Getter = get_392_DailyNoteWindow_IsLoadingMaterials;
			xamlMember.Setter = set_392_DailyNoteWindow_IsLoadingMaterials;
			break;
		case "FufuLauncher.Views.DailyNoteWindow.IsLoadingActivities":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DailyNoteWindow");
			xamlMember = new XamlMember(this, "IsLoadingActivities", "Boolean");
			xamlMember.Getter = get_393_DailyNoteWindow_IsLoadingActivities;
			xamlMember.Setter = set_393_DailyNoteWindow_IsLoadingActivities;
			break;
		case "FufuLauncher.Views.DatabaseEditorWindow.SettingsItems":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DatabaseEditorWindow");
			xamlMember = new XamlMember(this, "SettingsItems", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.SettingItem>");
			xamlMember.Getter = get_394_DatabaseEditorWindow_SettingsItems;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.SettingItem.Key":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.SettingItem");
			xamlMember = new XamlMember(this, "Key", "String");
			xamlMember.Getter = get_395_SettingItem_Key;
			xamlMember.Setter = set_395_SettingItem_Key;
			break;
		case "FufuLauncher.Views.SettingItem.Value":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.SettingItem");
			xamlMember = new XamlMember(this, "Value", "String");
			xamlMember.Getter = get_396_SettingItem_Value;
			xamlMember.Setter = set_396_SettingItem_Value;
			break;
		case "FufuLauncher.Views.DiagnosticsWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.DiagnosticsWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.DiagnosticsViewModel");
			xamlMember.Getter = get_397_DiagnosticsWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.GachaChartPanel.MinSlotWidth":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaChartPanel");
			xamlMember = new XamlMember(this, "MinSlotWidth", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_398_GachaChartPanel_MinSlotWidth;
			xamlMember.Setter = set_398_GachaChartPanel_MinSlotWidth;
			break;
		case "FufuLauncher.Views.GachaChartPanel.ChartHeight":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaChartPanel");
			xamlMember = new XamlMember(this, "ChartHeight", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_399_GachaChartPanel_ChartHeight;
			xamlMember.Setter = set_399_GachaChartPanel_ChartHeight;
			break;
		case "FufuLauncher.Views.GachaKpiPanel.Columns":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaKpiPanel");
			xamlMember = new XamlMember(this, "Columns", "Int32");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_400_GachaKpiPanel_Columns;
			xamlMember.Setter = set_400_GachaKpiPanel_Columns;
			break;
		case "FufuLauncher.Views.GachaKpiPanel.ColumnSpacing":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaKpiPanel");
			xamlMember = new XamlMember(this, "ColumnSpacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_401_GachaKpiPanel_ColumnSpacing;
			xamlMember.Setter = set_401_GachaKpiPanel_ColumnSpacing;
			break;
		case "FufuLauncher.Views.GachaKpiPanel.RowSpacing":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaKpiPanel");
			xamlMember = new XamlMember(this, "RowSpacing", "Double");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_402_GachaKpiPanel_RowSpacing;
			xamlMember.Setter = set_402_GachaKpiPanel_RowSpacing;
			break;
		case "FufuLauncher.Views.GachaAnalysisWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GachaAnalysisWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.GachaAnalysisViewModel");
			xamlMember.Getter = get_403_GachaAnalysisWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.GenshinDataWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.GenshinDataWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.GenshinViewModel");
			xamlMember.Getter = get_404_GenshinDataWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.InventoryWindow.RoleSelection":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.InventoryWindow");
			xamlMember = new XamlMember(this, "RoleSelection", "FufuLauncher.Services.GameRoleScope");
			xamlMember.Getter = get_405_InventoryWindow_RoleSelection;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.LoginQrWindow.IsLoginSuccessful":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.LoginQrWindow");
			xamlMember = new XamlMember(this, "IsLoginSuccessful", "Boolean");
			xamlMember.Getter = get_406_LoginQrWindow_IsLoginSuccessful;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.McpAuditWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.McpAuditWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.McpAuditViewModel");
			xamlMember.Getter = get_407_McpAuditWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.McpWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.McpWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.McpSettingsViewModel");
			xamlMember.Getter = get_408_McpWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.MiyousheAvatar.Avatar":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyousheAvatar");
			xamlMember = new XamlMember(this, "Avatar", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_409_MiyousheAvatar_Avatar;
			xamlMember.Setter = set_409_MiyousheAvatar_Avatar;
			break;
		case "FufuLauncher.Views.MiyousheAvatar.DisplayName":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyousheAvatar");
			xamlMember = new XamlMember(this, "DisplayName", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_410_MiyousheAvatar_DisplayName;
			xamlMember.Setter = set_410_MiyousheAvatar_DisplayName;
			break;
		case "FufuLauncher.Views.MiyoushePostCounters.Post":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyoushePostCounters");
			xamlMember = new XamlMember(this, "Post", "FufuLauncher.Models.Miyoushe.CommunityPost");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_411_MiyoushePostCounters_Post;
			xamlMember.Setter = set_411_MiyoushePostCounters_Post;
			break;
		case "FufuLauncher.Views.MiyoushePostCounters.IsInteractive":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyoushePostCounters");
			xamlMember = new XamlMember(this, "IsInteractive", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_412_MiyoushePostCounters_IsInteractive;
			xamlMember.Setter = set_412_MiyoushePostCounters_IsInteractive;
			break;
		case "FufuLauncher.Views.MiyoushePostCounters.IsInteractionEnabled":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyoushePostCounters");
			xamlMember = new XamlMember(this, "IsInteractionEnabled", "Boolean");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_413_MiyoushePostCounters_IsInteractionEnabled;
			xamlMember.Setter = set_413_MiyoushePostCounters_IsInteractionEnabled;
			break;
		case "FufuLauncher.Views.MiyoushePostCounters.Counters":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyoushePostCounters");
			xamlMember = new XamlMember(this, "Counters", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_414_MiyoushePostCounters_Counters;
			xamlMember.Setter = set_414_MiyoushePostCounters_Counters;
			break;
		case "FufuLauncher.Views.MiyousheIcon.Kind":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.MiyousheIcon");
			xamlMember = new XamlMember(this, "Kind", "String");
			xamlMember.SetIsDependencyProperty();
			xamlMember.Getter = get_415_MiyousheIcon_Kind;
			xamlMember.Setter = set_415_MiyousheIcon_Kind;
			break;
		case "FufuLauncher.Views.OfficialBackgroundWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.OfficialBackgroundWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.OfficialBackgroundViewModel");
			xamlMember.Getter = get_416_OfficialBackgroundWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PlayerInfoWindow.CurrentRole":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PlayerInfoWindow");
			xamlMember = new XamlMember(this, "CurrentRole", "FufuLauncher.Models.RoleData");
			xamlMember.Getter = get_417_PlayerInfoWindow_CurrentRole;
			xamlMember.Setter = set_417_PlayerInfoWindow_CurrentRole;
			break;
		case "FufuLauncher.Views.PlayerInfoWindow.CurrentRoleGradient":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PlayerInfoWindow");
			xamlMember = new XamlMember(this, "CurrentRoleGradient", "Microsoft.UI.Xaml.Media.Brush");
			xamlMember.Getter = get_418_PlayerInfoWindow_CurrentRoleGradient;
			xamlMember.Setter = set_418_PlayerInfoWindow_CurrentRoleGradient;
			break;
		case "FufuLauncher.Views.PluginMirrorDownloadWindow.CompletionTask":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PluginMirrorDownloadWindow");
			xamlMember = new XamlMember(this, "CompletionTask", "System.Threading.Tasks.Task`1<Boolean>");
			xamlMember.Getter = get_419_PluginMirrorDownloadWindow_CompletionTask;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PresetManagerWindow.AllPresets":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PresetManagerWindow");
			xamlMember = new XamlMember(this, "AllPresets", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.PresetWrapper>");
			xamlMember.Getter = get_420_PresetManagerWindow_AllPresets;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.PresetWrapper.Id":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PresetWrapper");
			xamlMember = new XamlMember(this, "Id", "String");
			xamlMember.Getter = get_421_PresetWrapper_Id;
			xamlMember.Setter = set_421_PresetWrapper_Id;
			break;
		case "FufuLauncher.Views.PresetWrapper.Name":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PresetWrapper");
			xamlMember = new XamlMember(this, "Name", "String");
			xamlMember.Getter = get_422_PresetWrapper_Name;
			xamlMember.Setter = set_422_PresetWrapper_Name;
			break;
		case "FufuLauncher.Views.PresetWrapper.IsPinned":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.PresetWrapper");
			xamlMember = new XamlMember(this, "IsPinned", "Boolean");
			xamlMember.Getter = get_423_PresetWrapper_IsPinned;
			xamlMember.Setter = set_423_PresetWrapper_IsPinned;
			break;
		case "FufuLauncher.Views.ServiceMonitorDetailWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ServiceMonitorDetailWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.ServiceMonitorDetailViewModel");
			xamlMember.Getter = get_424_ServiceMonitorDetailWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.ServiceStatusWindow.ViewModel":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.ServiceStatusWindow");
			xamlMember = new XamlMember(this, "ViewModel", "FufuLauncher.ViewModels.ServiceStatusViewModel");
			xamlMember.Getter = get_425_ServiceStatusWindow_ViewModel;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.VideoResourcesWindow.CharacterVideos":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.VideoResourcesWindow");
			xamlMember = new XamlMember(this, "CharacterVideos", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.VideoItem>");
			xamlMember.Getter = get_426_VideoResourcesWindow_CharacterVideos;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.VideoItem.Title":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.VideoItem");
			xamlMember = new XamlMember(this, "Title", "String");
			xamlMember.Getter = get_427_VideoItem_Title;
			xamlMember.Setter = set_427_VideoItem_Title;
			break;
		case "FufuLauncher.Views.VideoItem.Cover":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.VideoItem");
			xamlMember = new XamlMember(this, "Cover", "String");
			xamlMember.Getter = get_428_VideoItem_Cover;
			xamlMember.Setter = set_428_VideoItem_Cover;
			break;
		case "FufuLauncher.Views.VideoItem.PageUrl":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.VideoItem");
			xamlMember = new XamlMember(this, "PageUrl", "String");
			xamlMember.Getter = get_429_VideoItem_PageUrl;
			xamlMember.Setter = set_429_VideoItem_PageUrl;
			break;
		case "FufuLauncher.Views.VideoResourcesWindow.CutsceneVideos":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.VideoResourcesWindow");
			xamlMember = new XamlMember(this, "CutsceneVideos", "System.Collections.ObjectModel.ObservableCollection`1<FufuLauncher.Views.VideoItem>");
			xamlMember.Getter = get_430_VideoResourcesWindow_CutsceneVideos;
			xamlMember.SetIsReadOnly();
			break;
		case "FufuLauncher.Views.VideoResourcesWindow.IsLoading":
			_ = (XamlUserType)GetXamlTypeByName("FufuLauncher.Views.VideoResourcesWindow");
			xamlMember = new XamlMember(this, "IsLoading", "Boolean");
			xamlMember.Getter = get_431_VideoResourcesWindow_IsLoading;
			xamlMember.Setter = set_431_VideoResourcesWindow_IsLoading;
			break;
		}
		return xamlMember;
	}
}
