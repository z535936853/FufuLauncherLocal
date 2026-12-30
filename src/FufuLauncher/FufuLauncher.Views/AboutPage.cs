using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Constants;
using FufuLauncher.Helpers;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Shapes;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.ApplicationModel.DataTransfer;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.IUIElementOverrides")]
[WinRTExposedType(typeof(FufuLauncher_Views_PluginPageWinRTTypeDetails))]
public sealed class AboutPage : Page, IComponentConnector
{
	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private interface IAboutPage_Bindings
	{
		void Initialize();

		void Update();

		void StopTracking();

		void DisconnectUnloadedObject(int connectionId);
	}

	private interface IAboutPage_BindingsScopeConnector
	{
		WeakReference Parent { get; set; }

		bool ContainsElement(int connectionId);

		void RegisterForElementConnection(int connectionId, IComponentConnector connector);
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	private static class XamlBindingSetters
	{
		public static void Set_Microsoft_UI_Xaml_Controls_HyperlinkButton_NavigateUri(HyperlinkButton obj, Uri value, string targetNullValue)
		{
			if (value == null && targetNullValue != null)
			{
				value = (Uri)XamlBindingHelper.ConvertValue(typeof(Uri), targetNullValue);
			}
			obj.NavigateUri = value;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
	[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
	private class AboutPage_obj1_Bindings : IComponentConnector, IAboutPage_Bindings
	{
		private delegate void InvokeFunctionDelegate(int phase);

		[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
		[DebuggerNonUserCode]
		private class AboutPage_obj1_BindingsTracking
		{
			private WeakReference<AboutPage_obj1_Bindings> weakRefToBindingObj;

			public AboutPage_obj1_BindingsTracking(AboutPage_obj1_Bindings obj)
			{
				weakRefToBindingObj = new WeakReference<AboutPage_obj1_Bindings>(obj);
			}

			public AboutPage_obj1_Bindings TryGetBindingObject()
			{
				AboutPage_obj1_Bindings target = null;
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

		private AboutPage dataRoot;

		private bool initialized;

		private const int NOT_PHASED = int.MinValue;

		private const int DATA_CHANGED = 1073741824;

		private HyperlinkButton obj3;

		private HyperlinkButton obj4;

		private HyperlinkButton obj5;

		private AboutPage_obj1_BindingsTracking bindingsTracking;

		private Dictionary<string, InvokeFunctionDelegate> PendingFunctionBindings = new Dictionary<string, InvokeFunctionDelegate>();

		public AboutPage_obj1_Bindings()
		{
			bindingsTracking = new AboutPage_obj1_BindingsTracking(this);
		}

		public void Connect(int connectionId, object target)
		{
			switch (connectionId)
			{
			case 3:
				obj3 = target.As<HyperlinkButton>();
				break;
			case 4:
				obj4 = target.As<HyperlinkButton>();
				break;
			case 5:
				obj5 = target.As<HyperlinkButton>();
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
				dataRoot = newDataRoot.As<AboutPage>();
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

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl(out string val)
		{
			val = "https://github.com/FufuLauncher/FufuLauncher";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_GithubIssuesUrl(out string val)
		{
			val = "https://github.com/FufuLauncher/FufuLauncher/issues";
			return true;
		}

		private bool TryGet_FufuLauncher_Constants_ApiEndpoints_OfficialWebsiteUrl(out string val)
		{
			val = "offline://desktop/";
			return true;
		}

		private void Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl(out var val))
			{
				Uri value = ApiEndpoints.ToUri(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_HyperlinkButton_NavigateUri(obj3, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2798482468(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_GithubIssuesUrl(out var val))
			{
				Uri value = ApiEndpoints.ToUri(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_HyperlinkButton_NavigateUri(obj4, value, null);
				}
			}
		}

		private void Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2152326341(int phase)
		{
			if (TryGet_FufuLauncher_Constants_ApiEndpoints_OfficialWebsiteUrl(out var val))
			{
				Uri value = ApiEndpoints.ToUri(val);
				if ((phase & -2147483647) != 0)
				{
					XamlBindingSetters.Set_Microsoft_UI_Xaml_Controls_HyperlinkButton_NavigateUri(obj5, value, null);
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

		private void Update_(AboutPage obj, int phase)
		{
			Update_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl("https://github.com/FufuLauncher/FufuLauncher", phase);
			Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_GithubIssuesUrl("https://github.com/FufuLauncher/FufuLauncher/issues", phase);
			Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2798482468(phase);
			Update_FufuLauncher_Constants_ApiEndpoints_OfficialWebsiteUrl("offline://desktop/", phase);
			Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2152326341(phase);
			CompleteUpdate(phase);
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_GithubRepoUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(phase);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548"] = Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_4050798548;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_GithubIssuesUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2798482468(phase);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2798482468(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Constants_ApiEndpoints_M_ToUri_2798482468"] = Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2798482468;
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_OfficialWebsiteUrl(string obj, int phase)
		{
			if (obj != null)
			{
				Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2152326341(phase);
			}
		}

		private void Update_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2152326341(int phase)
		{
			if ((phase & -2147483647) != 0)
			{
				PendingFunctionBindings["FufuLauncher_Constants_ApiEndpoints_M_ToUri_2152326341"] = Invoke_FufuLauncher_Constants_ApiEndpoints_M_ToUri_2152326341;
			}
		}
	}

	private static readonly HttpClient httpClient = new HttpClient();

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	public Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing ContributorsLoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ContributorsErrorPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel ContributorsContentPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid ContributorsContainer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock ContributorsErrorText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock VersionText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private IAboutPage_Bindings Bindings;

	public AboutPage()
	{
		InitializeComponent();
		Version version = Assembly.GetEntryAssembly()?.GetName().Version;
		VersionText.Text = $"Version {version?.Major}.{version?.Minor}.{version?.Build}.{version?.Revision}";
		if (!httpClient.DefaultRequestHeaders.UserAgent.Any())
		{
			httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0");
		}
		LoadContributorsAsync();
	}

	private async Task LoadContributorsAsync()
	{
		try
		{
			string[] array = new string[2] { "https://api.github.com/repos/FufuLauncher/FufuLauncher/contributors", "https://api.github.com/repos/FufuLauncher/FufuLauncher.UnlockerIsland/contributors" };
			Dictionary<string, ContributorItem> allContributors = new Dictionary<string, ContributorItem>(StringComparer.OrdinalIgnoreCase);
			bool anySuccess = false;
			string[] array2 = array;
			foreach (string url in array2)
			{
				try
				{
					JsonDocument jsonDocument = await GetJsonFromUrl(url);
					if (jsonDocument.RootElement.ValueKind != JsonValueKind.Array)
					{
						"About_ApiRateLimitOrInvalid".GetLocalized();
						if (jsonDocument.RootElement.ValueKind == JsonValueKind.Object && jsonDocument.RootElement.TryGetProperty("message", out var value))
						{
							value.GetString();
						}
						continue;
					}
					anySuccess = true;
					foreach (JsonElement item3 in jsonDocument.RootElement.EnumerateArray())
					{
						string text = item3.GetProperty("login").GetString();
						string url2 = item3.GetProperty("html_url").GetString();
						string avatarUrl = item3.GetProperty("avatar_url").GetString();
						int num = 0;
						if (item3.TryGetProperty("contributions", out var value2))
						{
							num = value2.GetInt32();
						}
						if (allContributors.TryGetValue(text, out ContributorItem value3))
						{
							value3.Contributions += num;
							continue;
						}
						allContributors[text] = new ContributorItem
						{
							Name = text,
							Url = url2,
							AvatarUrl = avatarUrl,
							Contributions = num
						};
					}
				}
				catch (Exception)
				{
				}
			}
			if (!anySuccess)
			{
				ContributorsLoadingRing.IsActive = false;
				ContributorsErrorPanel.Visibility = Visibility.Visible;
				ContributorsErrorText.Text = "AboutPage_FetchFailed".GetLocalized();
				return;
			}
			ContributorItem contributorItem = allContributors.Values.FirstOrDefault((ContributorItem c) => c.Name.Equals("CodeCubist", StringComparison.OrdinalIgnoreCase));
			if (contributorItem == null)
			{
				contributorItem = new ContributorItem
				{
					Name = "CodeCubist",
					Url = "https://github.com/CodeCubist",
					AvatarUrl = "https://avatars.githubusercontent.com/u/249788103?v=4",
					Contributions = 999
				};
			}
			List<ContributorItem> collection = (from c in allContributors.Values
				where !c.Name.Equals("CodeCubist", StringComparison.OrdinalIgnoreCase)
				orderby c.Contributions descending
				select c).ToList();
			List<ContributorItem> list = new List<ContributorItem> { contributorItem };
			list.AddRange(collection);
			ContributorsContentPanel.Children.Clear();
			StackPanel stackPanel = new StackPanel
			{
				Spacing = 12.0
			};
			for (int num2 = 0; num2 < list.Count; num2 += 5)
			{
				StackPanel stackPanel2 = new StackPanel
				{
					Orientation = Orientation.Horizontal,
					Spacing = 12.0
				};
				for (int num3 = num2; num3 < Math.Min(num2 + 5, list.Count); num3++)
				{
					ContributorItem contributor = list[num3];
					Flyout flyout = new Flyout();
					StackPanel stackPanel3 = new StackPanel
					{
						Spacing = 12.0,
						Width = 260.0,
						Padding = new Thickness(8.0)
					};
					StackPanel stackPanel4 = new StackPanel
					{
						Orientation = Orientation.Horizontal,
						Spacing = 12.0
					};
					Ellipse ellipse = new Ellipse
					{
						Width = 48.0,
						Height = 48.0
					};
					ellipse.Fill = new ImageBrush
					{
						ImageSource = new BitmapImage(new Uri(contributor.AvatarUrl)),
						Stretch = Stretch.UniformToFill
					};
					TextBlock item = new TextBlock
					{
						Text = contributor.Name,
						FontSize = 16.0,
						FontWeight = FontWeights.Bold,
						VerticalAlignment = VerticalAlignment.Center
					};
					stackPanel4.Children.Add(ellipse);
					stackPanel4.Children.Add(item);
					TextBlock flyoutBio = new TextBlock
					{
						Text = "AboutPage_LoadingBio".GetLocalized(),
						TextWrapping = TextWrapping.Wrap,
						Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
					};
					Button button = new Button
					{
						Content = "AboutPage_OpenInBrowser".GetLocalized(),
						HorizontalAlignment = HorizontalAlignment.Stretch
					};
					button.Click += delegate
					{
						Process.Start(new ProcessStartInfo
						{
							FileName = contributor.Url,
							UseShellExecute = true
						});
					};
					stackPanel3.Children.Add(stackPanel4);
					stackPanel3.Children.Add(flyoutBio);
					stackPanel3.Children.Add(button);
					flyout.Content = stackPanel3;
					bool isBioLoaded = false;
					flyout.Opened += async delegate
					{
						if (isBioLoaded)
						{
							return;
						}
						try
						{
							JsonDocument obj = await GetJsonFromUrl("https://api.github.com/users/" + contributor.Name);
							string arg = "AboutPage_NoBio".GetLocalized();
							if (obj.RootElement.TryGetProperty("bio", out var value4) && value4.ValueKind != JsonValueKind.Null)
							{
								string text2 = value4.GetString();
								if (!string.IsNullOrWhiteSpace(text2))
								{
									arg = text2;
								}
							}
							flyoutBio.Text = string.Format("About_ContributorBio_Format".GetLocalized(), contributor.Contributions, arg);
							isBioLoaded = true;
						}
						catch
						{
							flyoutBio.Text = string.Format("About_ContributorBioFailed_Format".GetLocalized(), contributor.Contributions);
						}
					};
					Button button2 = new Button
					{
						Width = 100.0,
						Padding = new Thickness(4.0),
						Background = new SolidColorBrush(Colors.Transparent),
						BorderBrush = new SolidColorBrush(Colors.Transparent),
						Flyout = flyout
					};
					StackPanel stackPanel5 = new StackPanel
					{
						Orientation = Orientation.Vertical,
						Spacing = 6.0,
						HorizontalAlignment = HorizontalAlignment.Center
					};
					Ellipse ellipse2 = new Ellipse
					{
						Width = 48.0,
						Height = 48.0,
						HorizontalAlignment = HorizontalAlignment.Center,
						Opacity = 0.0
					};
					ImageBrush fill = new ImageBrush
					{
						ImageSource = new BitmapImage(new Uri(contributor.AvatarUrl)),
						Stretch = Stretch.UniformToFill
					};
					ellipse2.Fill = fill;
					ellipse2.Loaded += delegate
					{
						DoubleAnimation doubleAnimation = new DoubleAnimation
						{
							From = 0.0,
							To = 1.0,
							Duration = new Duration(TimeSpan.FromMilliseconds(500.0))
						};
						Storyboard obj = new Storyboard
						{
							Children = { (Timeline)doubleAnimation }
						};
						Storyboard.SetTarget(doubleAnimation, ellipse2);
						Storyboard.SetTargetProperty(doubleAnimation, "Opacity");
						obj.Begin();
					};
					TextBlock item2 = new TextBlock
					{
						Text = contributor.Name,
						FontSize = 12.0,
						FontWeight = FontWeights.Normal,
						HorizontalAlignment = HorizontalAlignment.Center,
						TextAlignment = TextAlignment.Center,
						TextTrimming = TextTrimming.CharacterEllipsis,
						MaxWidth = 90.0,
						Foreground = (Brush)Application.Current.Resources["TextFillColorPrimaryBrush"]
					};
					stackPanel5.Children.Add(ellipse2);
					stackPanel5.Children.Add(item2);
					button2.Content = stackPanel5;
					stackPanel2.Children.Add(button2);
				}
				stackPanel.Children.Add(stackPanel2);
			}
			ContributorsContentPanel.Children.Add(stackPanel);
			ContributorsLoadingRing.IsActive = false;
			ContributorsContentPanel.Visibility = Visibility.Visible;
		}
		catch (Exception)
		{
			ContributorsLoadingRing.IsActive = false;
			ContributorsErrorPanel.Visibility = Visibility.Visible;
			ContributorsErrorText.Text = "About_ContributorsFetchFailed".GetLocalized();
		}
	}

	private async void ContactAuthor_Click(object sender, RoutedEventArgs e)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		TextBlock item = new TextBlock
		{
			Text = "About_ContactNoticeText".GetLocalized(),
			TextWrapping = TextWrapping.Wrap,
			Foreground = (Brush)Application.Current.Resources["SystemControlErrorTextForegroundBrush"]
		};
		ComboBox platformCombo = new ComboBox
		{
			Header = "AboutPage_SelectContact".GetLocalized(),
			HorizontalAlignment = HorizontalAlignment.Stretch,
			SelectedIndex = 0
		};
		platformCombo.Items.Add(new ComboBoxItem
		{
			Content = "Telegram",
			Tag = "Telegram"
		});
		platformCombo.Items.Add(new ComboBoxItem
		{
			Content = "Discord",
			Tag = "Discord"
		});
		platformCombo.Items.Add(new ComboBoxItem
		{
			Content = string.Format("AboutPage_ContactEmailOption".GetLocalized(), "dev@fufu.skin"),
			Tag = "Email"
		});
		stackPanel.Children.Add(item);
		stackPanel.Children.Add(platformCombo);
		if (await new ContentDialog
		{
			Title = "AboutPage_ContactAuthor".GetLocalized(),
			Content = stackPanel,
			PrimaryButtonText = "AboutPage_ConfirmNav".GetLocalized(),
			CloseButtonText = "CancelBtn".GetLocalized(),
			DefaultButton = ContentDialogButton.Primary,
			XamlRoot = base.XamlRoot
		}.ShowAsync() == ContentDialogResult.Primary)
		{
			switch ((platformCombo.SelectedItem as ComboBoxItem)?.Tag as string)
			{
			case "Telegram":
				Process.Start(new ProcessStartInfo
				{
					FileName = "https://t.me/codecubist",
					UseShellExecute = true
				});
				break;
			case "Discord":
				await CopyContactAndNotifyAsync(sender as HyperlinkButton, "codecubist", "AboutPage_DiscordCopied");
				break;
			case "Email":
				await CopyContactAndNotifyAsync(sender as HyperlinkButton, "dev@fufu.skin", "AboutPage_EmailCopied");
				break;
			}
		}
	}

	private static async Task CopyContactAndNotifyAsync(HyperlinkButton? contactButton, string textToCopy, string copiedResourceKey)
	{
		DataPackage dataPackage = new DataPackage();
		dataPackage.SetText(textToCopy);
		Clipboard.SetContent(dataPackage);
		try
		{
			Clipboard.Flush();
		}
		catch
		{
		}
		if (contactButton == null)
		{
			return;
		}
		object originalContent = contactButton.Content;
		contactButton.Content = copiedResourceKey.GetLocalized();
		contactButton.IsEnabled = false;
		try
		{
			await Task.Delay(2000);
		}
		finally
		{
			contactButton.Content = originalContent;
			contactButton.IsEnabled = true;
		}
	}

	private async Task<JsonDocument> GetJsonFromUrl(string url)
	{
		return JsonDocument.Parse(await (await httpClient.GetAsync(url)).Content.ReadAsStringAsync());
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Pages/AboutPage.xaml");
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
			AppTitleBar = target.As<Grid>();
			break;
		case 6:
			target.As<HyperlinkButton>().Click += ContactAuthor_Click;
			break;
		case 7:
			ContributorsLoadingRing = target.As<ProgressRing>();
			break;
		case 8:
			ContributorsErrorPanel = target.As<StackPanel>();
			break;
		case 9:
			ContributorsContentPanel = target.As<StackPanel>();
			break;
		case 10:
			ContributorsContainer = target.As<Grid>();
			break;
		case 11:
			ContributorsErrorText = target.As<TextBlock>();
			break;
		case 12:
			VersionText = target.As<TextBlock>();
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
			AboutPage_obj1_Bindings aboutPage_obj1_Bindings = new AboutPage_obj1_Bindings();
			result = aboutPage_obj1_Bindings;
			aboutPage_obj1_Bindings.SetDataRoot(this);
			Bindings = aboutPage_obj1_Bindings;
			obj.Loading += aboutPage_obj1_Bindings.Loading;
		}
		return result;
	}
}
