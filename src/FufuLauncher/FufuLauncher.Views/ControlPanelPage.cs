using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class ControlPanelPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IControlPanelPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IControlPanelPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_Image_Source(Image obj, ImageSource value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (ImageSource)XamlBindingHelper.ConvertValue(typeof(ImageSource), targetNullValue);
			}
			obj.Source = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class ControlPanelPage_obj1_Bindings : IComponentConnector, IControlPanelPage_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class ControlPanelPage_obj1_BindingsTracking
		{
			private WeakReference<ControlPanelPage_obj1_Bindings> weakRefToBindingObj;

			public ControlPanelPage_obj1_BindingsTracking(ControlPanelPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<ControlPanelPage_obj1_Bindings>(obj);
			}

			public ControlPanelPage_obj1_Bindings TryGetBindingObject()
			{
				ControlPanelPage_obj1_Bindings target = null;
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
			}
		}

		private ControlPanelPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private Image obj19;

		private Image obj24;

		private Image obj25;

		private Image obj26;

		private Image obj27;

		private Image obj33;

		private Image obj34;

		private ControlPanelPage_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public ControlPanelPage_obj1_Bindings()
		{
			bindingsTracking = new ControlPanelPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 19:
				obj19 = target.As<Image>();
				break;
			case 24:
				obj24 = target.As<Image>();
				break;
			case 25:
				obj25 = target.As<Image>();
				break;
			case 26:
				obj26 = target.As<Image>();
				break;
			case 27:
				obj27 = target.As<Image>();
				break;
			case 33:
				obj33 = target.As<Image>();
				break;
			case 34:
				obj34 = target.As<Image>();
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
				dataRoot = newDataRoot.As<ControlPanelPage>();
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

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/6ba109a0c67067ce3f16c18147c91f03_2613518829063232490.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/aae53df95bd8d8f437729545e3a287ab_8614980669390833989.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/35990ccaac57819dbaf39a47db133a59_6427418972247587857.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/816696c690ea7d95d8c13e67f794c807_6317738625095616930.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/746e735b9968d0a7496393809653bf9b_3827123919585554136.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/b097c597c8e957e5c29ebba956be7b77_3600296528699504897.png";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl(out string val)
		{
			val = "https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/4e65638b8b81ca7556f0fd42612d0be2_6482084243159257686.png";
			return true;
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj19, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj24, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj25, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj26, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj27, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj33, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl(out var val))
			{
				ImageSource value = EndpointImage.Create(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_Image_Source(obj34, value, null);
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

		private void Update_(ControlPanelPage obj, int phase)
		{
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/6ba109a0c67067ce3f16c18147c91f03_2613518829063232490.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/aae53df95bd8d8f437729545e3a287ab_8614980669390833989.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/35990ccaac57819dbaf39a47db133a59_6427418972247587857.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/816696c690ea7d95d8c13e67f794c807_6317738625095616930.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/746e735b9968d0a7496393809653bf9b_3827123919585554136.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/b097c597c8e957e5c29ebba956be7b77_3600296528699504897.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl("https://act-upload.mihoyo.com/ys-obc/2025/01/21/73740358/4e65638b8b81ca7556f0fd42612d0be2_6482084243159257686.png", phase);
			Update_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(phase);
			CompleteUpdate(phase);
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconVideoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_1211058969"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_1211058969;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconBbsUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4127217215"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4127217215;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconDailyNoteUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_2804313513"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2804313513;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconPlayerRoleUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_748325243(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_748325243"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_748325243;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconInventoryUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4248223876"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4248223876;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconAchievementUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_4032928255"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_4032928255;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_WidgetIconGachaUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(phase);
			}
		}

		private void Update_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Helpers_EndpointImage_M_Create_2557529146"] = Invoke_FufuLauncher_Helpers_EndpointImage_M_Create_2557529146;
			}
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard EntranceStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Storyboard ExitStoryboard;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootLayoutGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScaleTransform RootLayoutScale;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IControlPanelPage_Bindings Bindings;

	public ControlPanelViewModel ViewModel { get; }

	public MainViewModel MainViewModel { get; }

	public ControlPanelPage()
	{
		ViewModel = App.GetService<ControlPanelViewModel>();
		MainViewModel = App.GetService<MainViewModel>();
		base.DataContext = ViewModel;
		base.Loaded += ControlPanelPage_Loaded;
		InitializeComponent();
	}

	private void OnOpenGachaAnalysisClick(object sender, RoutedEventArgs e)
	{
		new GachaAnalysisWindow().Activate();
	}

	private void OnOpenDataCenterClick(object sender, RoutedEventArgs e)
	{
		new DataCenterWindow().Activate();
	}

	private void OnOpenCalculatorClick(object sender, RoutedEventArgs e)
	{
		new CalculatorWindow().Activate();
	}

	private void OnOpenCycleChallengeClick(object sender, RoutedEventArgs e)
	{
		new CycleChallengeWindow().Activate();
	}

	private void OnOpenAchievementsClick(object sender, RoutedEventArgs e)
	{
		new AchievementWindow().Activate();
	}

	private void OnOpenInventoryClick(object sender, RoutedEventArgs e)
	{
		new InventoryWindow().Activate();
	}

	private void OnOpenPlayerRolesClick(object sender, RoutedEventArgs e)
	{
		new PlayerInfoWindow().Activate();
	}

	private void OnOpenDailyNoteClick(object sender, RoutedEventArgs e)
	{
		new DailyNoteWindow().Activate();
	}

	private async void BBSButton_Click(object sender, RoutedEventArgs e)
	{
		if (await new ContentDialog
		{
			Title = "ControlPanel_SecurityTipTitle".GetLocalized(),
			Content = "Home_BBSSecurityMessage".GetLocalized(),
			PrimaryButtonText = "Home_BBSConfirm".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Close,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			new BBSWindow().Activate();
		}
	}

	private void OnOpenVideoResourcesClick(object sender, RoutedEventArgs e)
	{
		new VideoResourcesWindow().Activate();
	}

	private void OnOpenCutsceneResourcesClick(object sender, RoutedEventArgs e)
	{
		CutsceneResourcesWindow.Show();
	}

	private void OnOpenCommunityClick(object sender, RoutedEventArgs e)
	{
		new CommunityWindow().Activate();
	}

	private void OnOpenMiyousheClick(object sender, RoutedEventArgs e)
	{
		MiyousheWindow.Show();
	}

	private async void ControlPanelPage_Loaded(object sender, RoutedEventArgs e)
	{
		EntranceStoryboard.Begin();
		await Task.Delay(600);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/ControlPanelPage.xaml");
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
			ExitStoryboard = target.As<Storyboard>();
			break;
		case 13:
			RootLayoutGrid = target.As<Grid>();
			break;
		case 14:
			RootLayoutScale = target.As<ScaleTransform>();
			break;
		case 15:
			target.As<Button>().Click += OnOpenCommunityClick;
			break;
		case 16:
			target.As<Button>().Click += OnOpenMiyousheClick;
			break;
		case 17:
			target.As<Button>().Click += OnOpenVideoResourcesClick;
			break;
		case 18:
			target.As<Button>().Click += OnOpenCutsceneResourcesClick;
			break;
		case 20:
			target.As<Button>().Click += OnOpenInventoryClick;
			break;
		case 21:
			target.As<Button>().Click += OnOpenPlayerRolesClick;
			break;
		case 22:
			target.As<Button>().Click += OnOpenDailyNoteClick;
			break;
		case 23:
			target.As<Button>().Click += BBSButton_Click;
			break;
		case 28:
			target.As<Button>().Click += OnOpenGachaAnalysisClick;
			break;
		case 29:
			target.As<Button>().Click += OnOpenAchievementsClick;
			break;
		case 30:
			target.As<Button>().Click += OnOpenCycleChallengeClick;
			break;
		case 31:
			target.As<Button>().Click += OnOpenDataCenterClick;
			break;
		case 32:
			target.As<Button>().Click += OnOpenCalculatorClick;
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
			ControlPanelPage_obj1_Bindings controlPanelPage_obj1_Bindings = new ControlPanelPage_obj1_Bindings();
			result = controlPanelPage_obj1_Bindings;
			controlPanelPage_obj1_Bindings.SetDataRoot(this);
			Bindings = controlPanelPage_obj1_Bindings;
			obj.Loading += controlPanelPage_obj1_Bindings.Loading;
		}
		return result;
	}
}
