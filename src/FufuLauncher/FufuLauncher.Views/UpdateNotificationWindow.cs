using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using HtmlAgilityPack;
using Microsoft.UI;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using WinUIEx;

namespace FufuLauncher.Views;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Markup.IComponentConnector")]
[WinRTExposedType(typeof(FufuLauncher_Views_AboutPage_AboutPage_obj1_BindingsWinRTTypeDetails))]
public sealed class UpdateNotificationWindow : WindowEx, IComponentConnector
{
	private sealed record AnnouncementSection(string Text, string Tag, double FontSize, TextAlignment Alignment);

	private static readonly HttpClient AnnouncementClient = new HttpClient(new HttpClientHandler
	{
		AllowAutoRedirect = true
	})
	{
		Timeout = TimeSpan.FromSeconds(30.0)
	};

	private static readonly Regex UrlRegex = new Regex("https?://[A-Za-z0-9\\-._~:/?#\\[\\]@!$&()*+,;=%]+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private readonly bool _isPreview;

	private readonly string _updateInfoUrl;

	private readonly CancellationTokenSource _loadCancellation = new CancellationTokenSource();

	private bool _initialHeightAdjustmentPending;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid RootGrid;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid AppTitleBar;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Grid UpdateFooter;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Border PreviewBanner;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ScrollViewer AnnouncementScrollViewer;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel StatusPanel;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private ProgressRing LoadingRing;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock StatusText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private Button RetryButton;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private StackPanel AnnouncementContent;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private TextBlock TitleBarText;

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	private bool _contentLoaded;

	public UpdateNotificationWindow(string updateInfoUrl, bool isPreview = false, bool showUpdateButton = true)
	{
		InitializeComponent();
		_isPreview = isPreview;
		_updateInfoUrl = updateInfoUrl;
		if (!showUpdateButton)
		{
			UpdateFooter.Visibility = Visibility.Collapsed;
		}
		RootGrid.RequestedTheme = App.GetService<IThemeSelectorService>().Theme;
		base.ExtendsContentIntoTitleBar = true;
		SetTitleBar(AppTitleBar);
		TitleBarText.Text = (_isPreview ? "UpdateNotification_PreviewTitle".GetLocalized() : "UpdateNotification_Title".GetLocalized());
		base.Title = TitleBarText.Text;
		if (_isPreview)
		{
			PreviewBanner.Visibility = Visibility.Visible;
			AppTitleBar.Background = new SolidColorBrush(ColorHelper.FromArgb(64, byte.MaxValue, 215, 0));
			AppTitleBar.BorderBrush = new SolidColorBrush(ColorHelper.FromArgb(byte.MaxValue, byte.MaxValue, 215, 0));
		}
		this.CenterOnScreen();
		base.SystemBackdrop = new DesktopAcrylicBackdrop();
		base.IsShownInSwitchers = true;
		base.Closed += delegate
		{
			_loadCancellation.Cancel();
		};
		LoadAnnouncementAsync();
	}

	private async Task LoadAnnouncementAsync()
	{
		StatusPanel.Visibility = Visibility.Visible;
		AnnouncementScrollViewer.Visibility = Visibility.Collapsed;
		LoadingRing.IsActive = true;
		LoadingRing.Visibility = Visibility.Visible;
		RetryButton.Visibility = Visibility.Collapsed;
		StatusText.Text = "GameAnnouncement_Loading".GetLocalized();
		try
		{
			using HttpResponseMessage response = await AnnouncementClient.GetAsync(_updateInfoUrl, _loadCancellation.Token);
			response.EnsureSuccessStatusCode();
			List<AnnouncementSection> list = ExtractAnnouncementSections(await response.Content.ReadAsStringAsync(_loadCancellation.Token));
			if (list.Count == 0)
			{
				LoadingRing.IsActive = false;
				LoadingRing.Visibility = Visibility.Collapsed;
				StatusText.Text = "GameAnnouncement_NoContent".GetLocalized();
				RetryButton.Visibility = Visibility.Visible;
				return;
			}
			AnnouncementContent.Children.Clear();
			foreach (AnnouncementSection item in list)
			{
				if (item.Tag == "body")
				{
					string[] array = item.Text.Split('\n');
					for (int i = 0; i < array.Length; i++)
					{
						if (!string.IsNullOrWhiteSpace(array[i]))
						{
							bool flag = i + 1 < array.Length && string.IsNullOrWhiteSpace(array[i + 1]);
							AnnouncementContent.Children.Add(CreateAnnouncementTextBlock(array[i], item, new Thickness(0.0, 0.0, 0.0, flag ? 14 : 6)));
						}
					}
				}
				else
				{
					AnnouncementContent.Children.Add(CreateAnnouncementTextBlock(item.Text, item, new Thickness(0.0, (!(item.Tag == "h1")) ? 24 : 0, 0.0, 0.0)));
					if (item.Tag == "h1")
					{
						AnnouncementContent.Children.Add(new Border
						{
							Height = 1.0,
							Background = (Brush)Application.Current.Resources["CardStrokeColorDefaultBrush"],
							Margin = new Thickness(0.0, 16.0, 0.0, 20.0)
						});
					}
				}
			}
			_initialHeightAdjustmentPending = true;
			StatusPanel.Visibility = Visibility.Collapsed;
			AnnouncementScrollViewer.Visibility = Visibility.Visible;
			base.DispatcherQueue.TryEnqueue(delegate
			{
				TryAdjustInitialHeight(AnnouncementContent.ActualHeight);
			});
		}
		catch (OperationCanceledException) when (_loadCancellation.IsCancellationRequested)
		{
		}
		catch (Exception)
		{
			LoadingRing.IsActive = false;
			LoadingRing.Visibility = Visibility.Collapsed;
			StatusText.Text = "GameAnnouncement_LoadFailed".GetLocalized();
			RetryButton.Visibility = Visibility.Visible;
		}
	}

	private TextBlock CreateAnnouncementTextBlock(string text, AnnouncementSection section, Thickness margin)
	{
		bool flag;
		switch (section.Tag)
		{
		case "h1":
		case "h2":
		case "h3":
		case "h4":
		case "h5":
		case "h6":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool flag2 = flag;
		TextBlock textBlock = new TextBlock
		{
			Style = (Style)RootGrid.Resources["AnnouncementTextBlockStyle"],
			FontFamily = (FontFamily)Application.Current.Resources["AppGlobalFont"],
			FontSize = section.FontSize,
			FontWeight = (flag2 ? FontWeights.Bold : FontWeights.Normal),
			TextAlignment = section.Alignment,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true,
			LineHeight = section.FontSize * 1.6,
			Margin = margin
		};
		int num = 0;
		foreach (Match item in UrlRegex.Matches(text))
		{
			if (item.Index > num)
			{
				InlineCollection inlines = textBlock.Inlines;
				Run run = new Run();
				int num2 = num;
				run.Text = text.Substring(num2, item.Index - num2);
				inlines.Add(run);
			}
			string text2 = item.Value.TrimEnd('.', ',', ';', ':', ')', ']', '。', '，', '；', '：', '）', '】');
			flag = Uri.TryCreate(text2, UriKind.Absolute, out Uri result);
			if (flag)
			{
				string scheme = result.Scheme;
				bool flag3 = ((scheme == "http" || scheme == "https") ? true : false);
				flag = flag3;
			}
			if (flag)
			{
				Hyperlink hyperlink = new Hyperlink
				{
					NavigateUri = result
				};
				hyperlink.Inlines.Add(new Run
				{
					Text = text2
				});
				textBlock.Inlines.Add(hyperlink);
			}
			else
			{
				textBlock.Inlines.Add(new Run
				{
					Text = text2
				});
			}
			if (text2.Length < item.Length)
			{
				textBlock.Inlines.Add(new Run
				{
					Text = item.Value.Substring(text2.Length)
				});
			}
			num = item.Index + item.Length;
		}
		if (num < text.Length)
		{
			textBlock.Inlines.Add(new Run
			{
				Text = text.Substring(num)
			});
		}
		return textBlock;
	}

	private void OnAnnouncementContentSizeChanged(object sender, SizeChangedEventArgs e)
	{
		TryAdjustInitialHeight(e.NewSize.Height);
	}

	private void TryAdjustInitialHeight(double contentHeight)
	{
		if (_initialHeightAdjustmentPending && AnnouncementScrollViewer.Visibility == Visibility.Visible && !(contentHeight <= 0.0))
		{
			_initialHeightAdjustmentPending = false;
			double num = ((PreviewBanner.Visibility == Visibility.Visible) ? (PreviewBanner.ActualHeight + PreviewBanner.Margin.Top + PreviewBanner.Margin.Bottom) : 0.0);
			double num2 = Math.Clamp(Math.Ceiling(AppTitleBar.ActualHeight + num + UpdateFooter.ActualHeight + contentHeight + AnnouncementContent.Margin.Top + AnnouncementContent.Margin.Bottom + 8.0), 360.0, 730.0);
			if (Math.Abs(base.Height - num2) > 1.0)
			{
				base.Height = num2;
				this.CenterOnScreen();
			}
		}
	}

	private static List<AnnouncementSection> ExtractAnnouncementSections(string html)
	{
		HtmlDocument htmlDocument = new HtmlDocument();
		htmlDocument.LoadHtml(html);
		HtmlNode htmlNode = htmlDocument.DocumentNode.SelectSingleNode("//body") ?? htmlDocument.DocumentNode;
		HtmlNode node = htmlNode.SelectSingleNode(".//article") ?? htmlNode.SelectSingleNode(".//main") ?? htmlNode;
		List<AnnouncementSection> list = new List<AnnouncementSection>();
		StringBuilder stringBuilder = new StringBuilder();
		double num = ResolveFontSize(htmlDocument, htmlNode, 16.0, 16.0);
		AppendSections(node, htmlDocument, num, stringBuilder, list);
		FlushBodyText(stringBuilder, num, list);
		return list;
	}

	private static void AppendSections(HtmlNode node, HtmlDocument document, double bodyFontSize, StringBuilder bodyText, List<AnnouncementSection> sections)
	{
		if (node.NodeType == HtmlNodeType.Text)
		{
			AppendTextNode(node, bodyText);
			return;
		}
		string text = node.Name.ToLowerInvariant();
		bool flag;
		switch (text)
		{
		case "aside":
		case "style":
		case "noscript":
		case "template":
		case "nav":
		case "svg":
		case "script":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return;
		}
		switch (text)
		{
		case "h1":
		case "h2":
		case "h3":
		case "h4":
		case "h5":
		case "h6":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			FlushBodyText(bodyText, bodyFontSize, sections);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (HtmlNode childNode in node.ChildNodes)
			{
				AppendVisibleText(childNode, stringBuilder);
			}
			string text2 = stringBuilder.ToString().Trim();
			if (text2.Length > 0)
			{
				sections.Add(new AnnouncementSection(text2, text, ResolveFontSize(document, node, text switch
				{
					"h1" => bodyFontSize * 2.0, 
					"h2" => bodyFontSize * 1.5, 
					"h3" => bodyFontSize * 1.17, 
					"h4" => bodyFontSize, 
					"h5" => bodyFontSize * 0.83, 
					_ => bodyFontSize * 0.67, 
				}, bodyFontSize), ResolveTextAlignment(document, node)));
			}
			return;
		}
		if (text == "br")
		{
			AppendLineBreak(bodyText, 1);
			return;
		}
		if (text == "a")
		{
			int length = bodyText.Length;
			foreach (HtmlNode childNode2 in node.ChildNodes)
			{
				AppendSections(childNode2, document, bodyFontSize, bodyText, sections);
			}
			AppendLinkTarget(node, bodyText, length);
			return;
		}
		foreach (HtmlNode childNode3 in node.ChildNodes)
		{
			AppendSections(childNode3, document, bodyFontSize, bodyText, sections);
		}
		switch (text)
		{
		case "p":
			AppendLineBreak(bodyText, 2);
			return;
		case "div":
		case "section":
		case "article":
		case "li":
		case "blockquote":
		case "tr":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			AppendLineBreak(bodyText, 1);
		}
	}

	private static void FlushBodyText(StringBuilder text, double fontSize, List<AnnouncementSection> sections)
	{
		string text2 = text.ToString().Trim();
		if (text2.Length > 0)
		{
			sections.Add(new AnnouncementSection(text2, "body", fontSize, TextAlignment.Left));
		}
		text.Clear();
	}

	private static void AppendVisibleText(HtmlNode node, StringBuilder text)
	{
		if (node.NodeType == HtmlNodeType.Text)
		{
			AppendTextNode(node, text);
			return;
		}
		string text2 = node.Name.ToLowerInvariant();
		bool flag;
		switch (text2)
		{
		case "aside":
		case "style":
		case "noscript":
		case "template":
		case "nav":
		case "svg":
		case "script":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			return;
		}
		if (text2 == "br")
		{
			AppendLineBreak(text, 1);
			return;
		}
		if (text2 == "a")
		{
			int length = text.Length;
			foreach (HtmlNode childNode in node.ChildNodes)
			{
				AppendVisibleText(childNode, text);
			}
			AppendLinkTarget(node, text, length);
			return;
		}
		foreach (HtmlNode childNode2 in node.ChildNodes)
		{
			AppendVisibleText(childNode2, text);
		}
		if (text2 != null)
		{
			int length2 = text2.Length;
			if (length2 != 1)
			{
				if (length2 == 2)
				{
					switch (text2[1])
					{
					case '1':
						break;
					case '2':
						goto IL_01f2;
					case '3':
						goto IL_0201;
					case '4':
						goto IL_0210;
					case '5':
						goto IL_021f;
					case '6':
						goto IL_022e;
					default:
						goto IL_024e;
					}
					if (text2 == "h1")
					{
						goto IL_024a;
					}
				}
			}
			else if (text2 == "p")
			{
				goto IL_024a;
			}
		}
		goto IL_024e;
		IL_0250:
		if (flag)
		{
			AppendLineBreak(text, 2);
			return;
		}
		switch (text2)
		{
		case "div":
		case "section":
		case "article":
		case "li":
		case "blockquote":
		case "tr":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			AppendLineBreak(text, 1);
		}
		return;
		IL_0201:
		if (text2 == "h3")
		{
			goto IL_024a;
		}
		goto IL_024e;
		IL_021f:
		if (text2 == "h5")
		{
			goto IL_024a;
		}
		goto IL_024e;
		IL_024e:
		flag = false;
		goto IL_0250;
		IL_024a:
		flag = true;
		goto IL_0250;
		IL_01f2:
		if (text2 == "h2")
		{
			goto IL_024a;
		}
		goto IL_024e;
		IL_0210:
		if (text2 == "h4")
		{
			goto IL_024a;
		}
		goto IL_024e;
		IL_022e:
		if (text2 == "h6")
		{
			goto IL_024a;
		}
		goto IL_024e;
	}

	private static void AppendLinkTarget(HtmlNode node, StringBuilder text, int start)
	{
		string text2 = WebUtility.HtmlDecode(node.GetAttributeValue("href", string.Empty)).Trim();
		Uri result;
		bool flag = !Uri.TryCreate(text2, UriKind.Absolute, out result);
		if (!flag)
		{
			string scheme = result.Scheme;
			bool flag2 = ((scheme == "http" || scheme == "https") ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			string absoluteUri = new UriBuilder(result)
			{
				Host = result.IdnHost
			}.Uri.AbsoluteUri;
			start = Math.Min(start, text.Length);
			string text3 = text.ToString(start, text.Length - start);
			if (!text3.Contains(absoluteUri, StringComparison.OrdinalIgnoreCase) && (!text2.All((char character) => character < '\u0080') || !text3.Contains(text2, StringComparison.OrdinalIgnoreCase)))
			{
				text.Append(' ').Append(absoluteUri).Append(' ');
			}
		}
	}

	private static void AppendTextNode(HtmlNode node, StringBuilder text)
	{
		string text2 = Regex.Replace(WebUtility.HtmlDecode(node.InnerText), "\\s+", " ");
		if (text2 == " ")
		{
			bool flag = text.Length > 0;
			if (flag)
			{
				char c = text[text.Length - 1];
				bool flag2 = ((c == '\n' || c == ' ') ? true : false);
				flag = !flag2;
			}
			if (flag)
			{
				text.Append(' ');
			}
		}
		else if (text2.Length > 0)
		{
			text.Append(text2);
		}
	}

	private static double ResolveFontSize(HtmlDocument document, HtmlNode node, double fallback, double bodyFontSize)
	{
		MatchCollection matchCollection = Regex.Matches(GetStyleDeclarations(document, node), "font-size\\s*:\\s*(?<number>\\d+(?:\\.\\d+)?)\\s*(?<unit>px|em|rem|%)", RegexOptions.IgnoreCase);
		if (matchCollection.Count == 0)
		{
			return fallback;
		}
		Match match = matchCollection[matchCollection.Count - 1];
		if (!double.TryParse(match.Groups["number"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return fallback;
		}
		return match.Groups["unit"].Value.ToLowerInvariant() switch
		{
			"em" => result * bodyFontSize, 
			"rem" => result * 16.0, 
			"%" => result * bodyFontSize / 100.0, 
			_ => result, 
		};
	}

	private static TextAlignment ResolveTextAlignment(HtmlDocument document, HtmlNode node)
	{
		MatchCollection matchCollection = Regex.Matches(GetStyleDeclarations(document, node), "text-align\\s*:\\s*(center|left|right|justify)\\b", RegexOptions.IgnoreCase);
		if (matchCollection.Count <= 0 || !matchCollection[matchCollection.Count - 1].Groups[1].Value.Equals("center", StringComparison.OrdinalIgnoreCase))
		{
			return TextAlignment.Left;
		}
		return TextAlignment.Center;
	}

	private static string GetStyleDeclarations(HtmlDocument document, HtmlNode node)
	{
		StringBuilder stringBuilder = new StringBuilder();
		IEnumerable<HtmlNode> enumerable = document.DocumentNode.SelectNodes("//style");
		foreach (HtmlNode item in enumerable ?? Enumerable.Empty<HtmlNode>())
		{
			foreach (Match item2 in Regex.Matches(item.InnerText, "(?<selectors>[^{}]+)\\{(?<rules>[^{}]*)\\}"))
			{
				if (item2.Groups["selectors"].Value.Split(',').Any((string selector) => string.Equals(selector.Trim(), node.Name, StringComparison.OrdinalIgnoreCase)))
				{
					stringBuilder.Append(item2.Groups["rules"].Value).Append(';');
				}
			}
		}
		stringBuilder.Append(node.GetAttributeValue("style", string.Empty));
		return stringBuilder.ToString();
	}

	private static void AppendLineBreak(StringBuilder text, int count)
	{
		while (text.Length > 0)
		{
			if (text[text.Length - 1] != ' ')
			{
				break;
			}
			text.Length--;
		}
		if (text.Length != 0)
		{
			int num = 0;
			int num2 = text.Length - 1;
			while (num2 >= 0 && text[num2] == '\n')
			{
				num++;
				num2--;
			}
			for (int i = num; i < count; i++)
			{
				text.Append('\n');
			}
		}
	}

	private void OnRetryBtnClicked(object sender, RoutedEventArgs e)
	{
		LoadAnnouncementAsync();
	}

	private async void OnUpdateBtnClicked(object sender, RoutedEventArgs e)
	{
		if (sender is Button button)
		{
			button.IsEnabled = false;
		}
		if (await LaunchUpdaterAsync(_isPreview))
		{
			Close();
		}
		else if (sender is Button button2)
		{
			button2.IsEnabled = true;
		}
	}

	private async Task<bool> LaunchUpdaterAsync(bool isPreview)
	{
		try
		{
			string updaterPath = Path.Combine(AppContext.BaseDirectory, "UpdateFufuLauncher.exe");
			if (!File.Exists(updaterPath))
			{
				return false;
			}
			bool useThirdPartyCdn = true;
			try
			{
				object obj = await App.GetService<ILocalSettingsService>().ReadSettingAsync("IsUseThirdPartyCDNEnabled");
				if (obj != null)
				{
					useThirdPartyCdn = Convert.ToBoolean(obj);
				}
			}
			catch (Exception)
			{
			}
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.FileName = updaterPath;
			processStartInfo.UseShellExecute = true;
			processStartInfo.Verb = "runas";
			processStartInfo.Arguments = "--use-third-party-cdn=" + useThirdPartyCdn.ToString().ToLower() + " --installed-version=" + AppVersionHelper.FullVersion + (isPreview ? " --preview" : string.Empty);
			return Process.Start(processStartInfo) != null;
		}
		catch (Exception)
		{
			return false;
		}
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("ms-appx:///Views/Windows/UpdateNotificationWindow.xaml");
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
			RootGrid = target.As<Grid>();
			break;
		case 3:
			AppTitleBar = target.As<Grid>();
			break;
		case 4:
			UpdateFooter = target.As<Grid>();
			break;
		case 5:
			target.As<Button>().Click += OnUpdateBtnClicked;
			break;
		case 6:
			PreviewBanner = target.As<Border>();
			break;
		case 7:
			AnnouncementScrollViewer = target.As<ScrollViewer>();
			break;
		case 8:
			StatusPanel = target.As<StackPanel>();
			break;
		case 9:
			LoadingRing = target.As<ProgressRing>();
			break;
		case 10:
			StatusText = target.As<TextBlock>();
			break;
		case 11:
			RetryButton = target.As<Button>();
			RetryButton.Click += OnRetryBtnClicked;
			break;
		case 12:
			AnnouncementContent = target.As<StackPanel>();
			AnnouncementContent.SizeChanged += OnAnnouncementContentSizeChanged;
			break;
		case 13:
			TitleBarText = target.As<TextBlock>();
			break;
		}
		_contentLoaded = true;
	}

	[GeneratedCode("Microsoft.UI.Xaml.Markup.Compiler", " 3.0.0.2606")]
	[DebuggerNonUserCode]
	public IComponentConnector GetBindingConnector(int connectionId, object target)
	{
		return null;
	}
}
