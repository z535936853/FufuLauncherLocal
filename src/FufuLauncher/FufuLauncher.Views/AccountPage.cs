using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;
using FufuLauncher.Models;
using FufuLauncher.Services;
using FufuLauncher.ViewModels;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.UI;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class AccountPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IAccountPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IAccountPage_BindingsScopeConnector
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

		public static void Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(ItemsControl obj, object value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = XamlBindingHelper.ConvertValue(typeof(object), targetNullValue);
			}
			obj.ItemsSource = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(TextBlock obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(ProgressRing obj, bool value)
		{
			obj.IsActive = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(ButtonBase obj, ICommand value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ICommand)XamlBindingHelper.ConvertValue(typeof(ICommand), targetNullValue);
			}
			obj.Command = value;
		}

		public static void Set_Microsoft_UI_Xaml_Documents_Run_Text(Run obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Text = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(ToggleButton obj, bool? value, string targetNullValue)
		{
			if (!value.HasValue && targetNullValue != null)
			{
				value = (bool)XamlBindingHelper.ConvertValue(typeof(bool), targetNullValue);
			}
			obj.IsChecked = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(FontIcon obj, string value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = targetNullValue;
			}
			obj.Glyph = value ?? string.Empty;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}

		public static void Set_Microsoft_UI_Xaml_Controls_PersonPicture_ProfilePicture(PersonPicture obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.ProfilePicture = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AccountPage_obj26_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAccountPage_Bindings
	{
		private GamePlayTimeRecord dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj26;

		private TextBlock obj27;

		private TextBlock obj28;

		private TextBlock obj29;

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 26:
				obj26 = new WeakReference(target.As<Grid>());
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
					Grid grid = obj26.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<GamePlayTimeRecord>(), 1 << phase);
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
				dataRoot = newDataRoot.As<GamePlayTimeRecord>();
				return true;
			}
			return false;
		}

		private void Update_(GamePlayTimeRecord obj, int phase)
		{
			if (obj != null && (phase & -2147483647) != 0)
			{
				Update_DisplayTime(obj.DisplayTime, phase);
				Update_DayOfWeek(obj.DayOfWeek, phase);
				Update_DisplayDate(obj.DisplayDate, phase);
			}
		}

		private void Update_DisplayTime(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj27, obj, null);
			}
		}

		private void Update_DayOfWeek(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj28, obj, null);
			}
		}

		private void Update_DisplayDate(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj29, obj, null);
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.IDataTemplateExtension")]
	[WinRTExposedType(typeof(FufuLauncher_Views_GachaAnalysisWindow_GachaAnalysisWindow_obj30_BindingsWinRTTypeDetails))]
	private class AccountPage_obj86_Bindings : IDataTemplateExtension, IDataTemplateComponent, IComponentConnector, IAccountPage_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AccountPage_obj86_BindingsTracking
		{
			private WeakReference<AccountPage_obj86_Bindings> weakRefToBindingObj;

			public AccountPage_obj86_BindingsTracking(AccountPage_obj86_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AccountPage_obj86_Bindings>(obj);
			}

			public AccountPage_obj86_Bindings TryGetBindingObject()
			{
				AccountPage_obj86_Bindings target = null;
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
				AccountPage_obj86_Bindings accountPage_obj86_Bindings = TryGetBindingObject();
				if (accountPage_obj86_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AccountInfo accountInfo = sender as AccountInfo;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (accountInfo != null)
					{
						accountPage_obj86_Bindings.Update_AvatarPendantUrl(accountInfo.AvatarPendantUrl, 1073741824);
					}
				}
				else if (propertyName == "AvatarPendantUrl" && accountInfo != null)
				{
					accountPage_obj86_Bindings.Update_AvatarPendantUrl(accountInfo.AvatarPendantUrl, 1073741824);
				}
				accountPage_obj86_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_(AccountInfo obj)
			{
				AccountPage_obj86_Bindings accountPage_obj86_Bindings = TryGetBindingObject();
				if (accountPage_obj86_Bindings != null)
				{
					if (accountPage_obj86_Bindings.dataRoot != null)
					{
						((INotifyPropertyChanged)accountPage_obj86_Bindings.dataRoot).PropertyChanged -= PropertyChanged_;
					}
					if (obj != null)
					{
						accountPage_obj86_Bindings.dataRoot = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_;
					}
				}
			}
		}

		private AccountInfo dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private bool removedDataContextHandler;

		private WeakReference obj86;

		private TextBlock obj89;

		private TextBlock obj90;

		private PersonPicture obj91;

		private Image obj92;

		private AccountPage_obj86_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public AccountPage_obj86_Bindings()
		{
			bindingsTracking = new AccountPage_obj86_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 86:
				obj86 = new WeakReference(target.As<Grid>());
				break;
			case 89:
				obj89 = target.As<TextBlock>();
				break;
			case 90:
				obj90 = target.As<TextBlock>();
				break;
			case 91:
				obj91 = target.As<PersonPicture>();
				break;
			case 92:
				obj92 = target.As<Image>();
				break;
			case 87:
			case 88:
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
					Grid grid = obj86.Target as Grid;
					if (grid != null)
					{
						grid.DataContextChanged -= DataContextChangedHandler;
					}
				}
				initialized = true;
			}
			Update_(item.As<AccountInfo>(), 1 << phase);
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
				dataRoot = newDataRoot.As<AccountInfo>();
				return true;
			}
			return false;
		}

		private bool TryGet_AvatarPendantUrl(out string val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.AvatarPendantUrl;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_(out AccountInfo val)
		{
			val = dataRoot;
			return true;
		}

		private void Invoke_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_1750753164(int phase)
		{
			if (TryGet_AvatarPendantUrl(out var val))
			{
				BitmapImage value = AccountAvatarPendant.CreateImage(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj92, value, null);
				}
			}
		}

		private void CompleteUpdate(int phase)
		{
			Dictionary<string, InvokeFunctionDelegate> pendingFunctionBindings = PendingFunctionBindings;
			PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();
			foreach (InvokeFunctionDelegate value in pendingFunctionBindings.Values)
			{
				value(phase);
			}
		}

		private void Update_(AccountInfo obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_(obj);
			if (obj != null)
			{
				if ((phase & -2147483647) != 0)
				{
					Update_Nickname(obj.Nickname, phase);
					Update_GameUid(obj.GameUid, phase);
					Update_AvatarUrl(obj.AvatarUrl, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_AvatarPendantUrl(obj.AvatarPendantUrl, phase);
				}
			}
			Update_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_1750753164(phase);
			CompleteUpdate(phase);
		}

		private void Update_Nickname(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj89, obj, null);
			}
		}

		private void Update_GameUid(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj90, obj, null);
			}
		}

		private void Update_AvatarUrl(string obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_PersonPicture_ProfilePicture(obj91, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_AvatarPendantUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_1750753164(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_1750753164(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_1750753164"] = Invoke_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_1750753164;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class AccountPage_obj1_Bindings : IComponentConnector, IAccountPage_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AccountPage_obj1_BindingsTracking
		{
			private WeakReference<AccountPage_obj1_Bindings> weakRefToBindingObj;

			private AccountViewModel cache_ViewModel;

			private ControlPanelViewModel cache_ControlPanelViewModel;

			private WeeklyPlayTimeStats cache_ControlPanelViewModel_WeeklyStats;

			private ObservableCollection<GamePlayTimeRecord> cache_ControlPanelViewModel_WeeklyStats_DailyRecords;

			private AccountInfo cache_ViewModel_CurrentAccount;

			private ObservableCollection<AccountInfo> cache_ViewModel_SavedAccounts;

			public AccountPage_obj1_BindingsTracking(AccountPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AccountPage_obj1_Bindings>(obj);
			}

			public AccountPage_obj1_Bindings TryGetBindingObject()
			{
				AccountPage_obj1_Bindings target = null;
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
				UpdateChildListeners_ControlPanelViewModel(null);
				UpdateChildListeners_ControlPanelViewModel_WeeklyStats(null);
				UpdateChildListeners_ControlPanelViewModel_WeeklyStats_DailyRecords(null);
				UpdateChildListeners_ViewModel_CurrentAccount(null);
				UpdateChildListeners_ViewModel_SavedAccounts(null);
			}

			public void PropertyChanged_ViewModel(object sender, PropertyChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AccountViewModel accountViewModel = sender as AccountViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (accountViewModel != null)
					{
						accountPage_obj1_Bindings.Update_ViewModel_IsNotLoggedIn(accountViewModel.IsNotLoggedIn, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_IsLoggedIn(accountViewModel.IsLoggedIn, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_HasBoundRoles(accountViewModel.HasBoundRoles, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_ShowBoundRoleLoadingHint(accountViewModel.ShowBoundRoleLoadingHint, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_ShowBoundRoleEmptyState(accountViewModel.ShowBoundRoleEmptyState, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_BoundRoles(accountViewModel.BoundRoles, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_IsBoundRoleLoading(accountViewModel.IsBoundRoleLoading, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CommunityReplyCount(accountViewModel.CommunityReplyCount, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CommunityPostCount(accountViewModel.CommunityPostCount, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CommunityLikeCount(accountViewModel.CommunityLikeCount, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount(accountViewModel.CurrentAccount, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_IsLoadingUserInfo(accountViewModel.IsLoadingUserInfo, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_IsAvatarPendantEnabled(accountViewModel.IsAvatarPendantEnabled, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_HasSavedAccounts(accountViewModel.HasSavedAccounts, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_SavedAccounts(accountViewModel.SavedAccounts, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_LoginButtonText(accountViewModel.LoginButtonText, 1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "IsNotLoggedIn":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_IsNotLoggedIn(accountViewModel.IsNotLoggedIn, 1073741824);
						}
						break;
					case "IsLoggedIn":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_IsLoggedIn(accountViewModel.IsLoggedIn, 1073741824);
						}
						break;
					case "HasBoundRoles":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_HasBoundRoles(accountViewModel.HasBoundRoles, 1073741824);
						}
						break;
					case "ShowBoundRoleLoadingHint":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_ShowBoundRoleLoadingHint(accountViewModel.ShowBoundRoleLoadingHint, 1073741824);
						}
						break;
					case "ShowBoundRoleEmptyState":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_ShowBoundRoleEmptyState(accountViewModel.ShowBoundRoleEmptyState, 1073741824);
						}
						break;
					case "BoundRoles":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_BoundRoles(accountViewModel.BoundRoles, 1073741824);
						}
						break;
					case "IsBoundRoleLoading":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_IsBoundRoleLoading(accountViewModel.IsBoundRoleLoading, 1073741824);
						}
						break;
					case "CommunityReplyCount":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CommunityReplyCount(accountViewModel.CommunityReplyCount, 1073741824);
						}
						break;
					case "CommunityPostCount":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CommunityPostCount(accountViewModel.CommunityPostCount, 1073741824);
						}
						break;
					case "CommunityLikeCount":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CommunityLikeCount(accountViewModel.CommunityLikeCount, 1073741824);
						}
						break;
					case "CurrentAccount":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount(accountViewModel.CurrentAccount, 1073741824);
						}
						break;
					case "IsLoadingUserInfo":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_IsLoadingUserInfo(accountViewModel.IsLoadingUserInfo, 1073741824);
						}
						break;
					case "IsAvatarPendantEnabled":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_IsAvatarPendantEnabled(accountViewModel.IsAvatarPendantEnabled, 1073741824);
						}
						break;
					case "HasSavedAccounts":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_HasSavedAccounts(accountViewModel.HasSavedAccounts, 1073741824);
						}
						break;
					case "SavedAccounts":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_SavedAccounts(accountViewModel.SavedAccounts, 1073741824);
						}
						break;
					case "LoginButtonText":
						if (accountViewModel != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_LoginButtonText(accountViewModel.LoginButtonText, 1073741824);
						}
						break;
					}
				}
				accountPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel(AccountViewModel obj)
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

			public void PropertyChanged_ControlPanelViewModel(object sender, PropertyChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ControlPanelViewModel controlPanelViewModel = sender as ControlPanelViewModel;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (controlPanelViewModel != null)
					{
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats(controlPanelViewModel.WeeklyStats, 1073741824);
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_IsGameRunning(controlPanelViewModel.IsGameRunning, 1073741824);
					}
				}
				else if (!(propertyName == "WeeklyStats"))
				{
					if (propertyName == "IsGameRunning" && controlPanelViewModel != null)
					{
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_IsGameRunning(controlPanelViewModel.IsGameRunning, 1073741824);
					}
				}
				else if (controlPanelViewModel != null)
				{
					accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats(controlPanelViewModel.WeeklyStats, 1073741824);
				}
				accountPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ControlPanelViewModel(ControlPanelViewModel obj)
			{
				if (obj != cache_ControlPanelViewModel)
				{
					if (cache_ControlPanelViewModel != null)
					{
						((INotifyPropertyChanged)cache_ControlPanelViewModel).PropertyChanged -= PropertyChanged_ControlPanelViewModel;
						cache_ControlPanelViewModel = null;
					}
					if (obj != null)
					{
						cache_ControlPanelViewModel = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ControlPanelViewModel;
					}
				}
			}

			public void PropertyChanged_ControlPanelViewModel_WeeklyStats(object sender, PropertyChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				WeeklyPlayTimeStats weeklyPlayTimeStats = sender as WeeklyPlayTimeStats;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (weeklyPlayTimeStats != null)
					{
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_DailyRecords(weeklyPlayTimeStats.DailyRecords, 1073741824);
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_AverageHoursFormatted(weeklyPlayTimeStats.AverageHoursFormatted, 1073741824);
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_TotalHoursFormatted(weeklyPlayTimeStats.TotalHoursFormatted, 1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "DailyRecords":
						if (weeklyPlayTimeStats != null)
						{
							accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_DailyRecords(weeklyPlayTimeStats.DailyRecords, 1073741824);
						}
						break;
					case "AverageHoursFormatted":
						if (weeklyPlayTimeStats != null)
						{
							accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_AverageHoursFormatted(weeklyPlayTimeStats.AverageHoursFormatted, 1073741824);
						}
						break;
					case "TotalHoursFormatted":
						if (weeklyPlayTimeStats != null)
						{
							accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_TotalHoursFormatted(weeklyPlayTimeStats.TotalHoursFormatted, 1073741824);
						}
						break;
					}
				}
				accountPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ControlPanelViewModel_WeeklyStats(WeeklyPlayTimeStats obj)
			{
				if (obj != cache_ControlPanelViewModel_WeeklyStats)
				{
					if (cache_ControlPanelViewModel_WeeklyStats != null)
					{
						((INotifyPropertyChanged)cache_ControlPanelViewModel_WeeklyStats).PropertyChanged -= PropertyChanged_ControlPanelViewModel_WeeklyStats;
						cache_ControlPanelViewModel_WeeklyStats = null;
					}
					if (obj != null)
					{
						cache_ControlPanelViewModel_WeeklyStats = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ControlPanelViewModel_WeeklyStats;
					}
				}
			}

			public void PropertyChanged_ControlPanelViewModel_WeeklyStats_DailyRecords(object sender, PropertyChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				ObservableCollection<GamePlayTimeRecord> observableCollection = sender as ObservableCollection<GamePlayTimeRecord>;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (observableCollection != null)
					{
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_DailyRecords_Count(observableCollection.Count, 1073741824);
					}
				}
				else if (propertyName == "Count" && observableCollection != null)
				{
					accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_DailyRecords_Count(observableCollection.Count, 1073741824);
				}
				accountPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void CollectionChanged_ControlPanelViewModel_WeeklyStats_DailyRecords(object sender, NotifyCollectionChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings != null)
				{
					if (sender is ObservableCollection<GamePlayTimeRecord> observableCollection)
					{
						accountPage_obj1_Bindings.Update_ControlPanelViewModel_WeeklyStats_DailyRecords_Count(observableCollection.Count, 1073741824);
					}
					accountPage_obj1_Bindings.CompleteUpdate(1073741824);
				}
			}

			public void UpdateChildListeners_ControlPanelViewModel_WeeklyStats_DailyRecords(ObservableCollection<GamePlayTimeRecord> obj)
			{
				if (obj != cache_ControlPanelViewModel_WeeklyStats_DailyRecords)
				{
					if (cache_ControlPanelViewModel_WeeklyStats_DailyRecords != null)
					{
						((INotifyPropertyChanged)cache_ControlPanelViewModel_WeeklyStats_DailyRecords).PropertyChanged -= PropertyChanged_ControlPanelViewModel_WeeklyStats_DailyRecords;
						((INotifyCollectionChanged)cache_ControlPanelViewModel_WeeklyStats_DailyRecords).CollectionChanged -= CollectionChanged_ControlPanelViewModel_WeeklyStats_DailyRecords;
						cache_ControlPanelViewModel_WeeklyStats_DailyRecords = null;
					}
					if (obj != null)
					{
						cache_ControlPanelViewModel_WeeklyStats_DailyRecords = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ControlPanelViewModel_WeeklyStats_DailyRecords;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ControlPanelViewModel_WeeklyStats_DailyRecords;
					}
				}
			}

			public void PropertyChanged_ViewModel_CurrentAccount(object sender, PropertyChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings == null)
				{
					return;
				}
				string propertyName = e.PropertyName;
				AccountInfo accountInfo = sender as AccountInfo;
				if (string.IsNullOrEmpty(propertyName))
				{
					if (accountInfo != null)
					{
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_Sign(accountInfo.Sign, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_Server(accountInfo.Server, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_IpRegion(accountInfo.IpRegion, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_GameUidDisplay(accountInfo.GameUidDisplay, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_Nickname(accountInfo.Nickname, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_LevelDisplay(accountInfo.LevelDisplay, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_GenderIcon(accountInfo.GenderIcon, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_GenderText(accountInfo.GenderText, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_AvatarPendantUrl(accountInfo.AvatarPendantUrl, 1073741824);
						accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_AvatarUrl(accountInfo.AvatarUrl, 1073741824);
					}
				}
				else
				{
					switch (propertyName)
					{
					case "Sign":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_Sign(accountInfo.Sign, 1073741824);
						}
						break;
					case "Server":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_Server(accountInfo.Server, 1073741824);
						}
						break;
					case "IpRegion":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_IpRegion(accountInfo.IpRegion, 1073741824);
						}
						break;
					case "GameUidDisplay":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_GameUidDisplay(accountInfo.GameUidDisplay, 1073741824);
						}
						break;
					case "Nickname":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_Nickname(accountInfo.Nickname, 1073741824);
						}
						break;
					case "LevelDisplay":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_LevelDisplay(accountInfo.LevelDisplay, 1073741824);
						}
						break;
					case "GenderIcon":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_GenderIcon(accountInfo.GenderIcon, 1073741824);
						}
						break;
					case "GenderText":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_GenderText(accountInfo.GenderText, 1073741824);
						}
						break;
					case "AvatarPendantUrl":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_AvatarPendantUrl(accountInfo.AvatarPendantUrl, 1073741824);
						}
						break;
					case "AvatarUrl":
						if (accountInfo != null)
						{
							accountPage_obj1_Bindings.Update_ViewModel_CurrentAccount_AvatarUrl(accountInfo.AvatarUrl, 1073741824);
						}
						break;
					}
				}
				accountPage_obj1_Bindings.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_CurrentAccount(AccountInfo obj)
			{
				if (obj != cache_ViewModel_CurrentAccount)
				{
					if (cache_ViewModel_CurrentAccount != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_CurrentAccount).PropertyChanged -= PropertyChanged_ViewModel_CurrentAccount;
						cache_ViewModel_CurrentAccount = null;
					}
					if (obj != null)
					{
						cache_ViewModel_CurrentAccount = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_CurrentAccount;
					}
				}
			}

			public void PropertyChanged_ViewModel_SavedAccounts(object sender, PropertyChangedEventArgs e)
			{
				AccountPage_obj1_Bindings accountPage_obj1_Bindings = TryGetBindingObject();
				if (accountPage_obj1_Bindings != null)
				{
					string.IsNullOrEmpty(e.PropertyName);
					accountPage_obj1_Bindings.CompleteUpdate(1073741824);
				}
			}

			public void CollectionChanged_ViewModel_SavedAccounts(object sender, NotifyCollectionChangedEventArgs e)
			{
				TryGetBindingObject()?.CompleteUpdate(1073741824);
			}

			public void UpdateChildListeners_ViewModel_SavedAccounts(ObservableCollection<AccountInfo> obj)
			{
				if (obj != cache_ViewModel_SavedAccounts)
				{
					if (cache_ViewModel_SavedAccounts != null)
					{
						((INotifyPropertyChanged)cache_ViewModel_SavedAccounts).PropertyChanged -= PropertyChanged_ViewModel_SavedAccounts;
						((INotifyCollectionChanged)cache_ViewModel_SavedAccounts).CollectionChanged -= CollectionChanged_ViewModel_SavedAccounts;
						cache_ViewModel_SavedAccounts = null;
					}
					if (obj != null)
					{
						cache_ViewModel_SavedAccounts = obj;
						((INotifyPropertyChanged)obj).PropertyChanged += PropertyChanged_ViewModel_SavedAccounts;
						((INotifyCollectionChanged)obj).CollectionChanged += CollectionChanged_ViewModel_SavedAccounts;
					}
				}
			}

			public void RegisterTwoWayListener_63(ToggleButton sourceObject)
			{
				sourceObject.RegisterPropertyChangedCallback(ToggleButton.IsCheckedProperty, delegate
				{
					TryGetBindingObject()?.UpdateTwoWay_63_IsChecked();
				});
			}
		}

		private AccountPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private ResourceDictionary localResources;

		private WeakReference<FrameworkElement> converterLookupRoot;

		private StackPanel obj16;

		private StackPanel obj17;

		private TextBlock obj23;

		private ItemsControl obj24;

		private TextBlock obj30;

		private TextBlock obj31;

		private Border obj32;

		private ScrollViewer obj33;

		private StackPanel obj34;

		private StackPanel obj35;

		private ProgressRing obj36;

		private ItemsControl obj37;

		private ProgressRing obj40;

		private TextBlock obj41;

		private TextBlock obj42;

		private TextBlock obj43;

		private Button obj47;

		private Button obj48;

		private Button obj50;

		private Button obj51;

		private Button obj52;

		private Button obj53;

		private Button obj55;

		private Button obj57;

		private TextBlock obj58;

		private TextBlock obj59;

		private TextBlock obj60;

		private Run obj61;

		private ProgressRing obj62;

		private ToggleButton obj63;

		private TextBlock obj76;

		private TextBlock obj77;

		private FontIcon obj78;

		private TextBlock obj79;

		private Image obj80;

		private Image obj81;

		private Button obj82;

		private StackPanel obj83;

		private ListView obj84;

		private TextBlock obj93;

		private AccountPage_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public AccountPage_obj1_Bindings()
		{
			bindingsTracking = new AccountPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 16:
				obj16 = target.As<StackPanel>();
				break;
			case 17:
				obj17 = target.As<StackPanel>();
				break;
			case 23:
				obj23 = target.As<TextBlock>();
				break;
			case 24:
				obj24 = target.As<ItemsControl>();
				break;
			case 30:
				obj30 = target.As<TextBlock>();
				break;
			case 31:
				obj31 = target.As<TextBlock>();
				break;
			case 32:
				obj32 = target.As<Border>();
				break;
			case 33:
				obj33 = target.As<ScrollViewer>();
				break;
			case 34:
				obj34 = target.As<StackPanel>();
				break;
			case 35:
				obj35 = target.As<StackPanel>();
				break;
			case 36:
				obj36 = target.As<ProgressRing>();
				break;
			case 37:
				obj37 = target.As<ItemsControl>();
				break;
			case 40:
				obj40 = target.As<ProgressRing>();
				break;
			case 41:
				obj41 = target.As<TextBlock>();
				break;
			case 42:
				obj42 = target.As<TextBlock>();
				break;
			case 43:
				obj43 = target.As<TextBlock>();
				break;
			case 47:
				obj47 = target.As<Button>();
				break;
			case 48:
				obj48 = target.As<Button>();
				break;
			case 50:
				obj50 = target.As<Button>();
				break;
			case 51:
				obj51 = target.As<Button>();
				break;
			case 52:
				obj52 = target.As<Button>();
				break;
			case 53:
				obj53 = target.As<Button>();
				break;
			case 55:
				obj55 = target.As<Button>();
				break;
			case 57:
				obj57 = target.As<Button>();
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
				obj61 = target.As<Run>();
				break;
			case 62:
				obj62 = target.As<ProgressRing>();
				break;
			case 63:
				obj63 = target.As<ToggleButton>();
				bindingsTracking.RegisterTwoWayListener_63(obj63);
				break;
			case 76:
				obj76 = target.As<TextBlock>();
				break;
			case 77:
				obj77 = target.As<TextBlock>();
				break;
			case 78:
				obj78 = target.As<FontIcon>();
				break;
			case 79:
				obj79 = target.As<TextBlock>();
				break;
			case 80:
				obj80 = target.As<Image>();
				break;
			case 81:
				obj81 = target.As<Image>();
				break;
			case 82:
				obj82 = target.As<Button>();
				break;
			case 83:
				obj83 = target.As<StackPanel>();
				break;
			case 84:
				obj84 = target.As<ListView>();
				break;
			case 93:
				obj93 = target.As<TextBlock>();
				break;
			case 18:
			case 19:
			case 20:
			case 21:
			case 22:
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 38:
			case 39:
			case 44:
			case 45:
			case 46:
			case 49:
			case 54:
			case 56:
			case 64:
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
			case 71:
			case 72:
			case 73:
			case 74:
			case 75:
			case 85:
			case 86:
			case 87:
			case 88:
			case 89:
			case 90:
			case 91:
			case 92:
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
				dataRoot = newDataRoot.As<AccountPage>();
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

		private bool TryGet_ViewModel_CurrentAccount_AvatarPendantUrl(out string val)
		{
			if (TryGet_ViewModel_CurrentAccount(out var val2) && val2 != null)
			{
				val = val2.AvatarPendantUrl;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_ViewModel_CurrentAccount(out AccountInfo val)
		{
			if (TryGet_ViewModel(out var val2) && val2 != null)
			{
				val = val2.CurrentAccount;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_ViewModel(out AccountViewModel val)
		{
			if (TryGet_(out var val2) && val2 != null)
			{
				val = val2.ViewModel;
				return true;
			}
			val = null;
			return false;
		}

		private bool TryGet_(out AccountPage val)
		{
			val = dataRoot;
			return true;
		}

		private void Invoke_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_2378621876(int phase)
		{
			if (TryGet_ViewModel_CurrentAccount_AvatarPendantUrl(out var val))
			{
				BitmapImage value = AccountAvatarPendant.CreateImage(val);
				if ((phase & -1073741823) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj80, value, null);
				}
			}
		}

		private void CompleteUpdate(int phase)
		{
			Dictionary<string, InvokeFunctionDelegate> pendingFunctionBindings = PendingFunctionBindings;
			PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();
			foreach (InvokeFunctionDelegate value in pendingFunctionBindings.Values)
			{
				value(phase);
			}
		}

		private void Update_(AccountPage obj, int phase)
		{
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel(obj.ViewModel, phase);
				Update_ControlPanelViewModel(obj.ControlPanelViewModel, phase);
			}
			Update_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_2378621876(phase);
			CompleteUpdate(phase);
		}

		private void Update_ViewModel(AccountViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel(obj);
			if (obj != null)
			{
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_IsNotLoggedIn(obj.IsNotLoggedIn, phase);
					Update_ViewModel_IsLoggedIn(obj.IsLoggedIn, phase);
					Update_ViewModel_HasBoundRoles(obj.HasBoundRoles, phase);
					Update_ViewModel_ShowBoundRoleLoadingHint(obj.ShowBoundRoleLoadingHint, phase);
					Update_ViewModel_ShowBoundRoleEmptyState(obj.ShowBoundRoleEmptyState, phase);
					Update_ViewModel_BoundRoles(obj.BoundRoles, phase);
					Update_ViewModel_IsBoundRoleLoading(obj.IsBoundRoleLoading, phase);
					Update_ViewModel_CommunityReplyCount(obj.CommunityReplyCount, phase);
					Update_ViewModel_CommunityPostCount(obj.CommunityPostCount, phase);
					Update_ViewModel_CommunityLikeCount(obj.CommunityLikeCount, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LoadUserInfoCommand(obj.LoadUserInfoCommand, phase);
					Update_ViewModel_OpenGenshinDataCommand(obj.OpenGenshinDataCommand, phase);
					Update_ViewModel_OpenSecurityCenterCommand(obj.OpenSecurityCenterCommand, phase);
					Update_ViewModel_LockAccountCommand(obj.LockAccountCommand, phase);
					Update_ViewModel_CopyCookieCommand(obj.CopyCookieCommand, phase);
					Update_ViewModel_RefreshCookieCommand(obj.RefreshCookieCommand, phase);
					Update_ViewModel_LogoutCommand(obj.LogoutCommand, phase);
					Update_ViewModel_OpenMiyousheQrCommand(obj.OpenMiyousheQrCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_CurrentAccount(obj.CurrentAccount, phase);
					Update_ViewModel_IsLoadingUserInfo(obj.IsLoadingUserInfo, phase);
					Update_ViewModel_IsAvatarPendantEnabled(obj.IsAvatarPendantEnabled, phase);
				}
				if ((phase & -2147483647) != 0)
				{
					Update_ViewModel_LoginCommand(obj.LoginCommand, phase);
				}
				if ((phase & -1073741823) != 0)
				{
					Update_ViewModel_HasSavedAccounts(obj.HasSavedAccounts, phase);
					Update_ViewModel_SavedAccounts(obj.SavedAccounts, phase);
					Update_ViewModel_LoginButtonText(obj.LoginButtonText, phase);
				}
			}
		}

		private void Update_ViewModel_IsNotLoggedIn(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj16, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsLoggedIn(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj17, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ControlPanelViewModel(ControlPanelViewModel obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ControlPanelViewModel(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ControlPanelViewModel_WeeklyStats(obj.WeeklyStats, phase);
				Update_ControlPanelViewModel_IsGameRunning(obj.IsGameRunning, phase);
			}
		}

		private void Update_ControlPanelViewModel_WeeklyStats(WeeklyPlayTimeStats obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ControlPanelViewModel_WeeklyStats(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ControlPanelViewModel_WeeklyStats_DailyRecords(obj.DailyRecords, phase);
				Update_ControlPanelViewModel_WeeklyStats_AverageHoursFormatted(obj.AverageHoursFormatted, phase);
				Update_ControlPanelViewModel_WeeklyStats_TotalHoursFormatted(obj.TotalHoursFormatted, phase);
			}
		}

		private void Update_ControlPanelViewModel_WeeklyStats_DailyRecords(ObservableCollection<GamePlayTimeRecord> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ControlPanelViewModel_WeeklyStats_DailyRecords(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ControlPanelViewModel_WeeklyStats_DailyRecords_Count(obj.Count, phase);
			}
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj24, obj, null);
			}
		}

		private void Update_ControlPanelViewModel_WeeklyStats_DailyRecords_Count(int obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj23, (Visibility)LookupConverter("EmptyCountToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ControlPanelViewModel_WeeklyStats_AverageHoursFormatted(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj30, obj, null);
			}
		}

		private void Update_ControlPanelViewModel_WeeklyStats_TotalHoursFormatted(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj31, obj, null);
			}
		}

		private void Update_ControlPanelViewModel_IsGameRunning(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj32, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_HasBoundRoles(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj33, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_ShowBoundRoleLoadingHint(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj34, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj36, obj);
			}
		}

		private void Update_ViewModel_ShowBoundRoleEmptyState(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj35, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_BoundRoles(List<GameRoleInfo> obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj37, obj, null);
			}
		}

		private void Update_ViewModel_IsBoundRoleLoading(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj40, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj40, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_CommunityReplyCount(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj41, obj, null);
			}
		}

		private void Update_ViewModel_CommunityPostCount(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj42, obj, null);
			}
		}

		private void Update_ViewModel_CommunityLikeCount(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj43, obj, null);
			}
		}

		private void Update_ViewModel_LoadUserInfoCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj47, obj, null);
			}
		}

		private void Update_ViewModel_OpenGenshinDataCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj48, obj, null);
			}
		}

		private void Update_ViewModel_OpenSecurityCenterCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj50, obj, null);
			}
		}

		private void Update_ViewModel_LockAccountCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj51, obj, null);
			}
		}

		private void Update_ViewModel_CopyCookieCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj52, obj, null);
			}
		}

		private void Update_ViewModel_RefreshCookieCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj53, obj, null);
			}
		}

		private void Update_ViewModel_LogoutCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj55, obj, null);
			}
		}

		private void Update_ViewModel_OpenMiyousheQrCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj57, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount(AccountInfo obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_CurrentAccount(obj);
			if (obj != null && (phase & -1073741823) != 0)
			{
				Update_ViewModel_CurrentAccount_Sign(obj.Sign, phase);
				Update_ViewModel_CurrentAccount_Server(obj.Server, phase);
				Update_ViewModel_CurrentAccount_IpRegion(obj.IpRegion, phase);
				Update_ViewModel_CurrentAccount_GameUidDisplay(obj.GameUidDisplay, phase);
				Update_ViewModel_CurrentAccount_Nickname(obj.Nickname, phase);
				Update_ViewModel_CurrentAccount_LevelDisplay(obj.LevelDisplay, phase);
				Update_ViewModel_CurrentAccount_GenderIcon(obj.GenderIcon, phase);
				Update_ViewModel_CurrentAccount_GenderText(obj.GenderText, phase);
				Update_ViewModel_CurrentAccount_AvatarPendantUrl(obj.AvatarPendantUrl, phase);
				Update_ViewModel_CurrentAccount_AvatarUrl(obj.AvatarUrl, phase);
			}
		}

		private void Update_ViewModel_CurrentAccount_Sign(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj58, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_Server(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj59, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_IpRegion(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj60, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_GameUidDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Documents_Run_Text(obj61, obj, null);
			}
		}

		private void Update_ViewModel_IsLoadingUserInfo(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ProgressRing_IsActive(obj62, obj);
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj62, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_IsAvatarPendantEnabled(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ToggleButton_IsChecked(obj63, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_Nickname(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj76, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_LevelDisplay(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj77, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_GenderIcon(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_FontIcon_Glyph(obj78, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_GenderText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj79, obj, null);
			}
		}

		private void Update_ViewModel_CurrentAccount_AvatarPendantUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_2378621876(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_2378621876(int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_2378621876"] = Invoke_FufuLauncher_Helpers_AccountAvatarPendant_M_CreateImage_2378621876;
			}
		}

		private void Update_ViewModel_CurrentAccount_AvatarUrl(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj81, (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), obj), null);
			}
		}

		private void Update_ViewModel_LoginCommand(IRelayCommand obj, int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Primitives_ButtonBase_Command(obj82, obj, null);
			}
		}

		private void Update_ViewModel_HasSavedAccounts(bool obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_UIElement_Visibility(obj83, (Visibility)LookupConverter("BoolToVisibilityConverter").Convert(obj, typeof(Visibility), null, null));
			}
		}

		private void Update_ViewModel_SavedAccounts(ObservableCollection<AccountInfo> obj, int phase)
		{
			bindingsTracking.UpdateChildListeners_ViewModel_SavedAccounts(obj);
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_ItemsControl_ItemsSource(obj84, obj, null);
			}
		}

		private void Update_ViewModel_LoginButtonText(string obj, int phase)
		{
			if ((phase & -1073741823) != 0)
			{
				XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_TextBlock_Text(obj93, obj, null);
			}
		}

		private void UpdateTwoWay_63_IsChecked()
		{
			if (initialized && dataRoot != null && dataRoot.ViewModel != null)
			{
				dataRoot.ViewModel.IsAvatarPendantEnabled = obj63.IsChecked.Value;
			}
		}
	}

	private readonly IUnifiedCheckinService _unifiedCheckinService;

	private readonly INotificationService _notificationService;

	private bool _isDeleting;

	private bool _wasLoggedInOnLoad;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Page RootPage;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TranslateTransform RootLayoutTranslate;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid LeftColumnGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RightGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border CommunityFeedCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border BoundRolesCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border GameTimeCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border ProfileCard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid BtnGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnSwitchAccount;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnRefreshInfo;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnGenshinData;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnGachaAnalysis;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnSecurityCenter;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnLockAccount;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnCopyCookie;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnRefreshCookie;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnDeleteAccount;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button BtnLogout;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock BtnCheckinText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Image AvatarPicture;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IAccountPage_Bindings Bindings;

	public AccountViewModel ViewModel { get; }

	public ControlPanelViewModel ControlPanelViewModel { get; }

	private async Task ShowCloudPlayTimeManagerDialogAsync(ICloudSyncService cloudSync)
	{
		GamePlayTimeStore playTimeStore = App.GetService<GamePlayTimeStore>();
		await playTimeStore.EnsureInitializedAsync();
		double num = base.XamlRoot?.Size.Width ?? 0.0;
		double num2 = base.XamlRoot?.Size.Height ?? 0.0;
		double dialogWidth = ((num > 0.0) ? Math.Max(480.0, Math.Min(760.0, num - 64.0)) : 700.0);
		double dialogMinWidth = Math.Min(640.0, dialogWidth);
		double innerMaxWidth = Math.Max(420.0, dialogWidth - 48.0);
		double listMaxHeight = ((num2 > 0.0) ? Math.Max(180.0, Math.Min(320.0, num2 - 420.0)) : 280.0);
		InfoBar feedbackBar = new InfoBar
		{
			IsOpen = false,
			IsClosable = true,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		TextBlock localSummaryText = new TextBlock
		{
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			TextWrapping = TextWrapping.Wrap
		};
		await UpdateLocalSummaryTextAsync();
		TextBlock item = new TextBlock
		{
			Text = "CloudSync_PlayTimeMergeTip".GetLocalized(),
			FontSize = 12.0,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			TextWrapping = TextWrapping.Wrap
		};
		TextBox slotBox = new TextBox
		{
			Header = "CloudSync_ArchiveNameHeader".GetLocalized(),
			Text = "playtime",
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
			Content = "CloudSync_PlayTimeUploadBtn".GetLocalized(),
			Style = (Style)Application.Current.Resources["AccentButtonStyle"],
			HorizontalAlignment = HorizontalAlignment.Left
		};
		TextBlock quotaSummaryText = new TextBlock
		{
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
			Text = "CloudSync_LoadingArchivesText".GetLocalized(),
			VerticalAlignment = VerticalAlignment.Center
		};
		StackPanel listPanel = new StackPanel
		{
			Spacing = 8.0,
			HorizontalAlignment = HorizontalAlignment.Stretch
		};
		ScrollViewer item2 = new ScrollViewer
		{
			Content = listPanel,
			MaxHeight = listMaxHeight,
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
		grid.Children.Add(quotaSummaryText);
		grid.Children.Add(refreshBtn);
		grid.Children.Add(button);
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			MaxWidth = innerMaxWidth
		};
		stackPanel.Children.Add(feedbackBar);
		stackPanel.Children.Add(localSummaryText);
		stackPanel.Children.Add(item);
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
		stackPanel.Children.Add(item2);
		ContentDialog obj = new ContentDialog
		{
			Title = "CloudSync_PlayTimeTitle".GetLocalized(),
			Content = stackPanel,
			CloseButtonText = "CloudSync_CloseBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			MaxWidth = dialogWidth,
			XamlRoot = base.XamlRoot,
			Resources = 
			{
				[(object)"ContentDialogMinWidth"] = dialogMinWidth,
				[(object)"ContentDialogMaxWidth"] = dialogWidth
			}
		};
		bool isWorking = false;
		uploadBtn.Click += async delegate
		{
			if (!isWorking)
			{
				string slot = slotBox.Text.Trim();
				if (cloudSync.IsValidSlotName(slot))
				{
					isWorking = true;
					uploadBtn.IsEnabled = false;
					try
					{
						string jsonContent = await playTimeStore.BuildCloudPlayTimeJsonAsync(GetAppVersionString());
						CloudApiResult<CloudUploadResultData> cloudApiResult = await cloudSync.UploadArchiveAsync("playtime", slot, jsonContent, overwriteCheck.IsChecked == true);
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
				ShowFeedback(InfoBarSeverity.Warning, "CloudSync_HintTitle".GetLocalized(), cloudSync.FormatFriendlyError("INVALID_DATA_SLOT", null, 400));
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
			string text = ((!string.IsNullOrWhiteSpace(AppVersionHelper.NumericVersion)) ? AppVersionHelper.NumericVersion : "1.7.3.0");
			if (text.Length <= 64)
			{
				return text;
			}
			return text.Substring(0, 64);
		}
		async Task LoadCloudListAsync()
		{
			uploadBtn.IsEnabled = false;
			refreshBtn.IsEnabled = false;
			listPanel.Children.Clear();
			CloudApiResult<CloudArchiveListData> cloudApiResult = await cloudSync.ListArchivesAsync("playtime");
			uploadBtn.IsEnabled = true;
			refreshBtn.IsEnabled = true;
			if (!cloudApiResult.Ok || cloudApiResult.Data == null)
			{
				quotaSummaryText.Text = "CloudSync_ArchivesLoadFailedTitle".GetLocalized();
				ShowFeedback(cloudApiResult.IsAccountLocked ? InfoBarSeverity.Warning : InfoBarSeverity.Error, "CloudSync_ArchivesLoadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult.Code, cloudApiResult.Message, cloudApiResult.HttpStatusCode));
			}
			else
			{
				quotaSummaryText.Text = string.Format("CloudSync_PlayTimeListSummary".GetLocalized(), cloudApiResult.Data.Archives.Count, cloudApiResult.Data.FileCount, cloudApiResult.Data.FileCountLimit, CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesUsed), CloudArchiveItem.FormatBytes(cloudApiResult.Data.R2BytesLimit));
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
						StackPanel stackPanel2 = new StackPanel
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
						StackPanel stackPanel3 = new StackPanel
						{
							Orientation = Orientation.Horizontal,
							Spacing = 6.0,
							HorizontalAlignment = HorizontalAlignment.Right
						};
						Button mergeImportBtn = new Button
						{
							Content = "CloudSync_PlayTimeMergeImportBtn".GetLocalized(),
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
								CloudPullResult cloudPullResult = await cloudSync.PullArchiveAsync("playtime", archive.Slot);
								if (!cloudPullResult.Ok)
								{
									ShowFeedback(InfoBarSeverity.Error, "CloudSync_DownloadFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudPullResult.Code, cloudPullResult.Message, cloudPullResult.HttpStatusCode));
								}
								else
								{
									PlayTimeMergeResult merge = await playTimeStore.MergeCloudPlayTimeJsonAsync(cloudPullResult.JsonContent);
									if (!merge.Ok)
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_PlayTimeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
									}
									else
									{
										await UpdateLocalSummaryTextAsync();
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_PlayTimeMergeSuccessTitle".GetLocalized(), GamePlayTimeStore.FormatMergeSummary(archive.Slot, merge));
									}
								}
							}
							catch (Exception)
							{
								ShowFeedback(InfoBarSeverity.Error, "CloudSync_PlayTimeMergeFailedTitle".GetLocalized(), "CloudSync_ErrInvalidFormat".GetLocalized());
							}
							finally
							{
								mergeImportBtn.IsEnabled = true;
								isWorking = false;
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
								Text = string.Format("CloudSync_PlayTimeConfirmOverwriteMsg".GetLocalized(), archive.Slot),
								TextWrapping = TextWrapping.Wrap,
								FontSize = 12.0
							});
							Button button2 = new Button
							{
								Content = "CloudSync_ConfirmOverwriteBtn".GetLocalized(),
								Style = (Style)Application.Current.Resources["AccentButtonStyle"],
								HorizontalAlignment = HorizontalAlignment.Stretch
							};
							stackPanel4.Children.Add(button2);
							Flyout flyout = new Flyout
							{
								Content = stackPanel4
							};
							button2.Click += async delegate
							{
								flyout.Hide();
								if (isWorking)
								{
									return;
								}
								isWorking = true;
								try
								{
									string jsonContent = await playTimeStore.BuildCloudPlayTimeJsonAsync(GetAppVersionString());
									CloudApiResult<CloudUploadResultData> cloudApiResult2 = await cloudSync.UploadArchiveAsync("playtime", archive.Slot, jsonContent);
									if (cloudApiResult2.Ok)
									{
										ShowFeedback(InfoBarSeverity.Success, "CloudSync_OverwriteSuccessTitle".GetLocalized(), string.Format("CloudSync_MsgOverwritten".GetLocalized(), archive.Slot));
										await LoadCloudListAsync();
									}
									else
									{
										ShowFeedback(InfoBarSeverity.Error, "CloudSync_OverwriteFailedTitle".GetLocalized(), cloudSync.FormatFriendlyError(cloudApiResult2.Code, cloudApiResult2.Message, cloudApiResult2.HttpStatusCode));
									}
								}
								finally
								{
									isWorking = false;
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
							StackPanel content = new StackPanel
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
								Content = content
							};
							button2.Click += async delegate
							{
								string nextName = newBox.Text.Trim();
								flyout.Hide();
								if (!string.IsNullOrWhiteSpace(nextName) && !(nextName == archive.Slot))
								{
									CloudApiResult<CloudRenameResultData> cloudApiResult2 = await cloudSync.RenameArchiveAsync("playtime", archive.Slot, nextName);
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
								MaxWidth = 240.0
							};
							stackPanel4.Children.Add(new TextBlock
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
							stackPanel4.Children.Add(button2);
							Flyout flyout = new Flyout
							{
								Content = stackPanel4
							};
							button2.Click += async delegate
							{
								flyout.Hide();
								CloudApiResult<CloudDeleteResultData> cloudApiResult2 = await cloudSync.DeleteArchiveAsync("playtime", archive.Slot);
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
						stackPanel3.Children.Add(mergeImportBtn);
						stackPanel3.Children.Add(overwriteBtn);
						stackPanel3.Children.Add(renameBtn);
						stackPanel3.Children.Add(deleteBtn);
						stackPanel2.Children.Add(grid2);
						stackPanel2.Children.Add(stackPanel3);
						border.Child = stackPanel2;
						listPanel.Children.Add(border);
					}
					return;
				}
				listPanel.Children.Add(new TextBlock
				{
					Text = "CloudSync_PlayTimeEmptyCloud".GetLocalized(),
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
		async Task UpdateLocalSummaryTextAsync()
		{
			PlayTimeLocalSummary playTimeLocalSummary = await playTimeStore.GetSummaryAsync();
			localSummaryText.Text = string.Format("CloudSync_PlayTimeLocalSummaryFormat".GetLocalized(), playTimeLocalSummary.TotalDays, GamePlayTimeStore.FormatSecondsReadable(playTimeLocalSummary.TotalSeconds), playTimeLocalSummary.SegmentCount);
		}
	}

	public AccountPage()
	{
		ViewModel = App.GetService<AccountViewModel>();
		ControlPanelViewModel = App.GetService<ControlPanelViewModel>();
		_unifiedCheckinService = App.GetService<IUnifiedCheckinService>();
		_notificationService = App.GetService<INotificationService>();
		base.DataContext = ViewModel;
		InitializeComponent();
		RegisterRippleHandlers();
	}

	private void Page_Unloaded(object sender, RoutedEventArgs e)
	{
		ViewModel.Cleanup();
		base.SizeChanged -= OnPageSizeChanged;
		ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
	}

	private async void Page_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		ViewModel.PropertyChanged += OnViewModelPropertyChanged;
		_wasLoggedInOnLoad = ViewModel.IsLoggedIn;
		base.SizeChanged += OnPageSizeChanged;
		await Task.Delay(250);
		if (ViewModel.IsLoggedIn)
		{
			AdjustButtonSpacing();
		}
		await ViewModel.LoadUserInfoAsync();
	}

	private void OnPageSizeChanged(object sender, SizeChangedEventArgs e)
	{
		AdjustButtonSpacing();
	}

	protected override async void OnNavigatedTo(NavigationEventArgs e)
	{
		base.OnNavigatedTo(e);
		if (base.DataContext is AccountViewModel accountViewModel)
		{
			await accountViewModel.RefreshDataAsync();
		}
	}

	internal async Task RefreshForSidebarSwitchAsync(bool accountChanged)
	{
		if (accountChanged)
		{
			await ViewModel.RefreshDataAsync();
		}
		await ViewModel.LoadUserInfoAsync();
	}

	private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "IsLoggedIn"))
		{
			return;
		}
		if (ViewModel.IsLoggedIn && !_wasLoggedInOnLoad)
		{
			_wasLoggedInOnLoad = true;
			base.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, async delegate
			{
				string text = ViewModel.CurrentAccount?.AvatarUrl;
				if (!string.IsNullOrEmpty(text))
				{
					AvatarPicture.Source = new BitmapImage(new Uri(text));
				}
				await Task.Delay(150);
				AdjustButtonSpacing();
			});
		}
		else if (!ViewModel.IsLoggedIn)
		{
			_wasLoggedInOnLoad = false;
		}
	}

	private void RegisterRippleHandlers()
	{
		Button[] array = new Button[10] { BtnSwitchAccount, BtnRefreshInfo, BtnGenshinData, BtnGachaAnalysis, BtnSecurityCenter, BtnLockAccount, BtnCopyCookie, BtnRefreshCookie, BtnDeleteAccount, BtnLogout };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler(Btn_RipplePressed), handledEventsToo: true);
		}
	}

	private void Btn_RipplePressed(object sender, PointerRoutedEventArgs e)
	{
		if (!(sender is Button button))
		{
			return;
		}
		Canvas host = (button.Content as Grid)?.Children[0] as Canvas;
		if (host == null || host.ActualWidth <= 0.0)
		{
			return;
		}
		Point position = e.GetCurrentPoint(host).Position;
		double actualWidth = host.ActualWidth;
		double actualHeight = host.ActualHeight;
		double x = position.X;
		double y = position.Y;
		double num = new double[4]
		{
			Math.Sqrt(x * x + y * y),
			Math.Sqrt((actualWidth - x) * (actualWidth - x) + y * y),
			Math.Sqrt(x * x + (actualHeight - y) * (actualHeight - y)),
			Math.Sqrt((actualWidth - x) * (actualWidth - x) + (actualHeight - y) * (actualHeight - y))
		}.Max();
		Ellipse ellipse = new Ellipse
		{
			Width = num * 2.0,
			Height = num * 2.0,
			Fill = new SolidColorBrush(Color.FromArgb(26, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			IsHitTestVisible = false,
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new ScaleTransform
			{
				ScaleX = 0.0,
				ScaleY = 0.0
			}
		};
		Canvas.SetLeft(ellipse, x - num);
		Canvas.SetTop(ellipse, y - num);
		host.Children.Add(ellipse);
		Storyboard storyboard = new Storyboard();
		CubicEase easingFunction = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = TimeSpan.FromMilliseconds(400.0),
			EasingFunction = easingFunction
		};
		DoubleAnimation doubleAnimation2 = new DoubleAnimation
		{
			From = 0.0,
			To = 1.0,
			Duration = TimeSpan.FromMilliseconds(400.0),
			EasingFunction = easingFunction
		};
		DoubleAnimation doubleAnimation3 = new DoubleAnimation
		{
			From = 1.0,
			To = 0.0,
			Duration = TimeSpan.FromMilliseconds(500.0)
		};
		Storyboard.SetTarget(doubleAnimation, ellipse);
		Storyboard.SetTargetProperty(doubleAnimation, "(UIElement.RenderTransform).(ScaleTransform.ScaleX)");
		Storyboard.SetTarget(doubleAnimation2, ellipse);
		Storyboard.SetTargetProperty(doubleAnimation2, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
		Storyboard.SetTarget(doubleAnimation3, ellipse);
		Storyboard.SetTargetProperty(doubleAnimation3, "Opacity");
		Ellipse task = ellipse;
		storyboard.Completed += delegate
		{
			try
			{
				host.Children.Remove(task);
			}
			catch
			{
			}
		};
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Children.Add(doubleAnimation3);
		storyboard.Begin();
	}

	private async void OnSwitchAccountClicked(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { DataContext: AccountInfo dataContext }))
		{
			return;
		}
		try
		{
			if (ViewModel.SwitchAccountCommand is IAsyncRelayCommand<AccountInfo> asyncRelayCommand)
			{
				await asyncRelayCommand.ExecuteAsync(dataContext);
			}
		}
		catch (Exception ex)
		{
			_notificationService.Show("Account_LoginFailed".GetLocalized(), ex.Message, NotificationType.Error, 3000);
		}
	}

	private async void OnDeleteSavedAccountClicked(object sender, RoutedEventArgs e)
	{
		if (!_isDeleting && sender is Button { DataContext: AccountInfo dataContext })
		{
			await DeleteAccountWithConfirmationAsync(dataContext, isCurrentAccount: false);
		}
	}

	private async void OnDeleteCurrentAccountClicked(object sender, RoutedEventArgs e)
	{
		if (!_isDeleting)
		{
			AccountInfo currentAccount = ViewModel.CurrentAccount;
			if (currentAccount != null)
			{
				await DeleteAccountWithConfirmationAsync(currentAccount, isCurrentAccount: true);
			}
		}
	}

	private async Task DeleteAccountWithConfirmationAsync(AccountInfo account, bool isCurrentAccount)
	{
		_isDeleting = true;
		try
		{
			string title = (isCurrentAccount ? "Account_DeleteCurrent".GetLocalized() : "Account_DeleteAccount".GetLocalized());
			string content = (isCurrentAccount ? string.Format("Account_DeleteCurrentConfirm_Format".GetLocalized(), account.Nickname, account.GameUid) : string.Format("Account_DeleteAccountConfirm_Format".GetLocalized(), account.Nickname, account.GameUid));
			if (await ShowDeleteConfirmationDialogAsync(title, content) == ContentDialogResult.Primary)
			{
				await ViewModel.DeleteAccountAsync(account);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_isDeleting = false;
		}
	}

	private async Task<ContentDialogResult> ShowDeleteConfirmationDialogAsync(string title, string content)
	{
		return await new ContentDialog
		{
			Title = title,
			Content = content,
			PrimaryButtonText = "DeleteLabel".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		}.ShowAsync();
	}

	private async void OnCheckinClicked(object sender, RoutedEventArgs e)
	{
		if (sender is Button button)
		{
			button.IsEnabled = false;
		}
		BtnCheckinText.Text = "Account_CheckingIn".GetLocalized();
		try
		{
			Progress<string> progress = new Progress<string>(delegate(string msg)
			{
				base.DispatcherQueue.TryEnqueue(delegate
				{
					BtnCheckinText.Text = msg;
				});
			});
			UnifiedCheckinResult unifiedCheckinResult = await _unifiedCheckinService.ExecuteAllCheckinsAsync(progress);
			BtnCheckinText.Text = (unifiedCheckinResult.OverallSuccess ? "Account_CheckinComplete".GetLocalized() : "Account_CheckinFailed".GetLocalized());
			_notificationService.Show(unifiedCheckinResult.OverallSuccess ? "Account_CheckinComplete".GetLocalized() : "Account_CheckinFailed".GetLocalized(), unifiedCheckinResult.OverallSuccess ? unifiedCheckinResult.SummaryMessage : unifiedCheckinResult.GetDetailedSummary(), unifiedCheckinResult.OverallSuccess ? NotificationType.Success : NotificationType.Warning);
		}
		catch (Exception ex)
		{
			BtnCheckinText.Text = "Account_CheckinException".GetLocalized();
			_notificationService.Show("Account_CheckinException".GetLocalized(), ex.Message, NotificationType.Error, 3000);
		}
		finally
		{
			if (sender is Button button2)
			{
				button2.IsEnabled = true;
			}
		}
	}

	private void LeftColumnGrid_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.NewSize.Height > 100.0)
		{
			RightGrid.Height = e.NewSize.Height;
		}
	}

	private void AdjustButtonSpacing()
	{
		if (!(BtnGrid == null) && !(ProfileCard == null))
		{
			int count = BtnGrid.RowDefinitions.Count;
			double num = base.ActualHeight - 40.0 - 36.0 - 16.0;
			if (!(num <= 0.0))
			{
				double actualHeight = ProfileCard.ActualHeight;
				double num2 = num - actualHeight - 24.0;
				double num3 = 0.0;
				num3 += BtnSwitchAccount?.ActualHeight ?? 44.0;
				num3 += BtnRefreshInfo?.ActualHeight ?? 44.0;
				num3 += BtnGenshinData?.ActualHeight ?? 44.0;
				num3 += BtnGachaAnalysis?.ActualHeight ?? 44.0;
				num3 += BtnSecurityCenter?.ActualHeight ?? 44.0;
				num3 += BtnLockAccount?.ActualHeight ?? 44.0;
				num3 += BtnCopyCookie?.ActualHeight ?? 44.0;
				num3 += BtnRefreshCookie?.ActualHeight ?? 44.0;
				num3 += BtnDeleteAccount?.ActualHeight ?? 44.0;
				num3 += BtnLogout?.ActualHeight ?? 44.0;
				double rowSpacing = ((!(num2 > num3 + (double)(count - 1) * 2.0)) ? 2.0 : Math.Min((num2 - num3) / (double)(count - 1), 28.0));
				BtnGrid.RowSpacing = rowSpacing;
			}
		}
	}

	private void OnGachaAnalysisClicked(object sender, RoutedEventArgs e)
	{
		new GachaAnalysisWindow().Activate();
	}

	private async void OnCopyGameUidClicked(object sender, RoutedEventArgs e)
	{
		if (sender is Button { Tag: string tag } button && !string.IsNullOrEmpty(tag))
		{
			DataPackage dataPackage = new DataPackage();
			dataPackage.SetText(tag);
			Clipboard.SetContent(dataPackage);
			FontIcon icon = button.Content as FontIcon;
			if (icon != null)
			{
				string originalGlyph = icon.Glyph;
				icon.Glyph = "\ue73e";
				await Task.Delay(800);
				icon.Glyph = originalGlyph;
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
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/AccountPage.xaml");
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
			RootPage = target.As<Page>();
			RootPage.Loaded += Page_Loaded;
			RootPage.Unloaded += Page_Unloaded;
			break;
		case 2:
			EntranceStoryboard = target.As<Storyboard>();
			break;
		case 3:
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 13:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 14:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 15:
			RootLayoutTranslate = target.As<TranslateTransform>();
			break;
		case 18:
			LeftColumnGrid = target.As<Grid>();
			LeftColumnGrid.SizeChanged += LeftColumnGrid_SizeChanged;
			break;
		case 19:
			RightGrid = target.As<Grid>();
			break;
		case 20:
			CommunityFeedCard = target.As<Border>();
			break;
		case 21:
			BoundRolesCard = target.As<Border>();
			break;
		case 22:
			GameTimeCard = target.As<Border>();
			break;
		case 39:
			target.As<Button>().Click += OnCopyGameUidClicked;
			break;
		case 44:
			ProfileCard = target.As<Border>();
			break;
		case 45:
			BtnGrid = target.As<Grid>();
			break;
		case 46:
			BtnSwitchAccount = target.As<Button>();
			BtnSwitchAccount.Click += OnCheckinClicked;
			break;
		case 47:
			BtnRefreshInfo = target.As<Button>();
			break;
		case 48:
			BtnGenshinData = target.As<Button>();
			break;
		case 49:
			BtnGachaAnalysis = target.As<Button>();
			BtnGachaAnalysis.Click += OnGachaAnalysisClicked;
			break;
		case 50:
			BtnSecurityCenter = target.As<Button>();
			break;
		case 51:
			BtnLockAccount = target.As<Button>();
			break;
		case 52:
			BtnCopyCookie = target.As<Button>();
			break;
		case 53:
			BtnRefreshCookie = target.As<Button>();
			break;
		case 54:
			BtnDeleteAccount = target.As<Button>();
			BtnDeleteAccount.Click += OnDeleteCurrentAccountClicked;
			break;
		case 55:
			BtnLogout = target.As<Button>();
			break;
		case 56:
			BtnCheckinText = target.As<TextBlock>();
			break;
		case 81:
			AvatarPicture = target.As<Image>();
			break;
		case 87:
			target.As<Button>().Click += OnSwitchAccountClicked;
			break;
		case 88:
			target.As<Button>().Click += OnDeleteSavedAccountClicked;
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
			AccountPage_obj1_Bindings accountPage_obj1_Bindings = new AccountPage_obj1_Bindings();
			result = accountPage_obj1_Bindings;
			accountPage_obj1_Bindings.SetDataRoot(this);
			accountPage_obj1_Bindings.SetConverterLookupRoot(this);
			Bindings = accountPage_obj1_Bindings;
			obj.Loading += accountPage_obj1_Bindings.Loading;
			break;
		}
		case 26:
		{
			Grid grid2 = (Grid)target;
			AccountPage_obj26_Bindings accountPage_obj26_Bindings = new AccountPage_obj26_Bindings();
			result = accountPage_obj26_Bindings;
			accountPage_obj26_Bindings.SetDataRoot(grid2.DataContext);
			grid2.DataContextChanged += accountPage_obj26_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid2, accountPage_obj26_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid2, accountPage_obj26_Bindings);
			break;
		}
		case 86:
		{
			Grid grid = (Grid)target;
			AccountPage_obj86_Bindings accountPage_obj86_Bindings = new AccountPage_obj86_Bindings();
			result = accountPage_obj86_Bindings;
			accountPage_obj86_Bindings.SetDataRoot(grid.DataContext);
			grid.DataContextChanged += accountPage_obj86_Bindings.DataContextChangedHandler;
			DataTemplate.SetExtensionInstance(grid, accountPage_obj86_Bindings);
			XamlBindingHelper.SetDataTemplateComponent(grid, accountPage_obj86_Bindings);
			break;
		}
		}
		return result;
	}
}
