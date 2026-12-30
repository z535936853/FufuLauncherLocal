using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Helpers;
using FufuLauncher.Models;
using FufuLauncher.Services;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class HelpViewModel : ObservableObject
{
	private static readonly string ContentBaseUrl = new Uri(LocalFiles.Resolve("Help") + Path.DirectorySeparatorChar).AbsoluteUri.TrimEnd('/');

	public readonly Dictionary<DocItem, string> PreloadedContents = new Dictionary<DocItem, string>();

	private static readonly Regex s_whitespaceCollapse = new Regex("\\s+", RegexOptions.Compiled);

	private string _originalContent = string.Empty;

	private string _translatedContent = string.Empty;

	private CancellationTokenSource? _translationCts;

	[ObservableProperty]
	private bool _isTranslating;

	[ObservableProperty]
	private bool _isTranslated;

	[ObservableProperty]
	private string _translationProgress = string.Empty;

	[ObservableProperty]
	private bool _showTranslateButton;

	[ObservableProperty]
	private string _translateButtonText = string.Empty;

	[ObservableProperty]
	private string _markdownContent = "Help_SelectTopicHint".GetLocalized();

	[ObservableProperty]
	private string _currentTitle = "Help_NoDocumentSelected".GetLocalized();

	[ObservableProperty]
	private string _currentCategory = string.Empty;

	[ObservableProperty]
	private string _currentAuthor = string.Empty;

	[ObservableProperty]
	private string _currentDate = string.Empty;

	[ObservableProperty]
	private bool _isLoading;

	[ObservableProperty]
	private string _markdownUriPrefix = ContentBaseUrl + "/";

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? toggleTranslationCommand;

	public ObservableCollection<DocCategory> AllCategories { get; } = new ObservableCollection<DocCategory>();

	public ObservableCollection<DocSearchHit> SearchHits { get; } = new ObservableCollection<DocSearchHit>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsTranslating
	{
		get
		{
			return _isTranslating;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isTranslating, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsTranslating);
				_isTranslating = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsTranslating);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsTranslated
	{
		get
		{
			return _isTranslated;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isTranslated, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsTranslated);
				_isTranslated = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsTranslated);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TranslationProgress
	{
		get
		{
			return _translationProgress;
		}
		[MemberNotNull("_translationProgress")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_translationProgress, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TranslationProgress);
				_translationProgress = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TranslationProgress);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ShowTranslateButton
	{
		get
		{
			return _showTranslateButton;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_showTranslateButton, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ShowTranslateButton);
				_showTranslateButton = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ShowTranslateButton);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string TranslateButtonText
	{
		get
		{
			return _translateButtonText;
		}
		[MemberNotNull("_translateButtonText")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_translateButtonText, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TranslateButtonText);
				_translateButtonText = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TranslateButtonText);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MarkdownContent
	{
		get
		{
			return _markdownContent;
		}
		[MemberNotNull("_markdownContent")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_markdownContent, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkdownContent);
				_markdownContent = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkdownContent);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentTitle
	{
		get
		{
			return _currentTitle;
		}
		[MemberNotNull("_currentTitle")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentTitle, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentTitle);
				_currentTitle = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentTitle);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentCategory
	{
		get
		{
			return _currentCategory;
		}
		[MemberNotNull("_currentCategory")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentCategory, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentCategory);
				_currentCategory = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentCategory);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentAuthor
	{
		get
		{
			return _currentAuthor;
		}
		[MemberNotNull("_currentAuthor")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentAuthor, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentAuthor);
				_currentAuthor = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentAuthor);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string CurrentDate
	{
		get
		{
			return _currentDate;
		}
		[MemberNotNull("_currentDate")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_currentDate, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CurrentDate);
				_currentDate = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CurrentDate);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isLoading, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLoading);
				_isLoading = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLoading);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string MarkdownUriPrefix
	{
		get
		{
			return _markdownUriPrefix;
		}
		[MemberNotNull("_markdownUriPrefix")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_markdownUriPrefix, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MarkdownUriPrefix);
				_markdownUriPrefix = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MarkdownUriPrefix);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand ToggleTranslationCommand => toggleTranslationCommand ?? (toggleTranslationCommand = new AsyncRelayCommand(ToggleTranslationAsync));

	private static string NormalizeMarkdownForWinUi(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		if (text.Length > 0 && text[0] == '\ufeff')
		{
			text = text.Substring(1);
		}
		return text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
	}

	private static string DocFile(string name)
	{
		if (name != Path.GetFileName(name) || !Regex.IsMatch(name, "^[a-z0-9-]+[.]md$"))
		{
			throw new InvalidDataException("无效的本地帮助文件名。");
		}
		return LocalFiles.Resolve(Path.Combine("Help", name));
	}

	private static string CollapseForPreview(string text, int maxLen)
	{
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		string text2 = s_whitespaceCollapse.Replace(text.Trim(), " ");
		if (text2.Length <= maxLen)
		{
			return text2;
		}
		return text2.Substring(0, maxLen).TrimEnd() + "…";
	}

	private static string SnippetAroundMatch(string content, string lowerFilter)
	{
		int num = content.ToLowerInvariant().IndexOf(lowerFilter, StringComparison.Ordinal);
		if (num < 0)
		{
			return CollapseForPreview(content, 200);
		}
		int num2 = Math.Max(0, num - 96);
		int num3 = Math.Min(content.Length, num + lowerFilter.Length + 96);
		int num4 = num2;
		string text = content.Substring(num4, num3 - num4);
		string text2 = s_whitespaceCollapse.Replace(text.Replace("\r", "").Replace("\n", " "), " ").Trim();
		if (num2 > 0)
		{
			text2 = "…" + text2;
		}
		if (num3 < content.Length)
		{
			text2 += "…";
		}
		return text2;
	}

	public void UpdateSearchHits(string? filter)
	{
		SearchHits.Clear();
		string text = filter?.Trim() ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = text.ToLowerInvariant();
		foreach (DocCategory allCategory in AllCategories)
		{
			foreach (DocItem item in allCategory.Items)
			{
				bool num = item.Title.ToLowerInvariant().Contains(text2);
				bool flag = item.File.ToLowerInvariant().Contains(text2);
				PreloadedContents.TryGetValue(item, out string value);
				bool flag2 = !string.IsNullOrEmpty(value) && value.ToLowerInvariant().Contains(text2);
				if (num || flag || flag2)
				{
					string preview = ((flag2 && value != null) ? SnippetAroundMatch(value, text2) : (string.IsNullOrEmpty(value) ? "Help_DocPreloadingSnippet".GetLocalized() : CollapseForPreview(value, 220)));
					SearchHits.Add(new DocSearchHit
					{
						Item = item,
						CategoryName = allCategory.CategoryName,
						Preview = preview
					});
				}
			}
		}
	}

	private static string GetMarkdownDirectoryPrefix(string relativeFilePath)
	{
		string text = relativeFilePath.Replace('\\', '/').Trim('/');
		if (string.IsNullOrEmpty(text))
		{
			return ContentBaseUrl + "/";
		}
		int num = text.LastIndexOf('/');
		string text2 = ((num >= 0) ? text.Substring(0, num) : "");
		if (string.IsNullOrEmpty(text2))
		{
			return ContentBaseUrl + "/";
		}
		string text3 = string.Join("/", text2.Split('/').Select(Uri.EscapeDataString));
		return ContentBaseUrl + "/" + text3 + "/";
	}

	private static bool NeedsTranslation()
	{
		string currentCulture = ResourceExtensions.CurrentCulture;
		if (string.IsNullOrEmpty(currentCulture))
		{
			return false;
		}
		if (currentCulture != "zh-CN")
		{
			return currentCulture != "zh-TW";
		}
		return false;
	}

	private void UpdateTranslateButtonState()
	{
		ShowTranslateButton = NeedsTranslation();
		TranslateButtonText = (IsTranslated ? "HelpPage_ShowOriginalBtn".GetLocalized() : "HelpPage_TranslateBtn".GetLocalized());
	}

	public async Task InitializeAsync()
	{
		IsLoading = true;
		UpdateTranslateButtonState();
		try
		{
			List<DocCategory> list = JsonSerializer.Deserialize<List<DocCategory>>(await LocalFiles.ReadAsync("Help/docs.json"));
			AllCategories.Clear();
			if (list != null)
			{
				foreach (DocCategory item in list)
				{
					foreach (DocItem item2 in item.Items)
					{
						item2.Category = item.CategoryName;
					}
					AllCategories.Add(item);
				}
			}
			await PreloadAllDocumentsAsync();
		}
		catch (Exception ex)
		{
			CurrentTitle = "Help_InitFailed".GetLocalized();
			MarkdownContent = string.Format("Help_LoadTreeFailed_Format".GetLocalized(), ex.Message);
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task PreloadAllDocumentsAsync()
	{
		foreach (DocCategory allCategory in AllCategories)
		{
			foreach (DocItem item in allCategory.Items)
			{
				try
				{
					string text = await File.ReadAllTextAsync(DocFile(item.File));
					PreloadedContents[item] = NormalizeMarkdownForWinUi(text);
				}
				catch
				{
				}
			}
		}
	}

	public async Task LoadDocumentAsync(DocItem item)
	{
		CancelTranslation();
		IsTranslated = false;
		_translatedContent = string.Empty;
		TranslationProgress = string.Empty;
		IsLoading = true;
		MarkdownUriPrefix = GetMarkdownDirectoryPrefix(item.File);
		CurrentTitle = item.Title;
		CurrentCategory = item.Category;
		CurrentAuthor = item.Author;
		CurrentDate = string.Empty;
		MarkdownContent = "Help_LoadingDoc".GetLocalized();
		try
		{
			string path = DocFile(item.File);
			string text = NormalizeMarkdownForWinUi(await File.ReadAllTextAsync(path));
			HelpViewModel helpViewModel = this;
			HelpViewModel helpViewModel2 = this;
			string originalContent = (PreloadedContents[item] = text);
			helpViewModel.MarkdownContent = (helpViewModel2._originalContent = originalContent);
			CurrentDate = File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm");
			UpdateTranslateButtonState();
		}
		catch (Exception ex)
		{
			MarkdownContent = string.Format("Help_DocDownloadException_Format".GetLocalized(), ex.Message);
			CurrentDate = string.Empty;
			_originalContent = string.Empty;
		}
		finally
		{
			IsLoading = false;
		}
	}

	private async Task TranslateDocumentAsync()
	{
		if (string.IsNullOrEmpty(_originalContent))
		{
			return;
		}
		string currentCulture = ResourceExtensions.CurrentCulture;
		if (string.IsNullOrEmpty(currentCulture))
		{
			return;
		}
		CancelTranslation();
		_translationCts = new CancellationTokenSource();
		CancellationToken ct = _translationCts.Token;
		IsTranslating = true;
		TranslationProgress = string.Format("HelpPage_Translating".GetLocalized(), 0, "...");
		try
		{
			string text = await TranslationService.Instance.TranslateMarkdownAsync(_originalContent, currentCulture, delegate(int completed, int total, string currentText)
			{
				App.MainWindow?.DispatcherQueue?.TryEnqueue(delegate
				{
					TranslationProgress = string.Format("HelpPage_Translating".GetLocalized(), completed, total);
					MarkdownContent = currentText;
				});
			}, ct);
			if (!ct.IsCancellationRequested)
			{
				_translatedContent = text;
				MarkdownContent = text;
				IsTranslated = true;
				TranslationProgress = "HelpPage_TranslateComplete".GetLocalized();
				UpdateTranslateButtonState();
			}
		}
		catch (OperationCanceledException)
		{
			TranslationProgress = string.Empty;
		}
		catch (Exception)
		{
			TranslationProgress = "HelpPage_TranslateFailed".GetLocalized();
		}
		finally
		{
			IsTranslating = false;
		}
	}

	[RelayCommand]
	private async Task ToggleTranslationAsync()
	{
		if (IsTranslating)
		{
			CancelTranslation();
			MarkdownContent = _originalContent;
			IsTranslated = false;
			IsTranslating = false;
			TranslationProgress = string.Empty;
			UpdateTranslateButtonState();
		}
		else if (IsTranslated)
		{
			MarkdownContent = _originalContent;
			IsTranslated = false;
			UpdateTranslateButtonState();
		}
		else if (!string.IsNullOrEmpty(_translatedContent))
		{
			MarkdownContent = _translatedContent;
			IsTranslated = true;
			UpdateTranslateButtonState();
		}
		else
		{
			await TranslateDocumentAsync();
		}
	}

	private void CancelTranslation()
	{
		if (_translationCts != null)
		{
			_translationCts.Cancel();
			_translationCts.Dispose();
			_translationCts = null;
		}
	}
}
