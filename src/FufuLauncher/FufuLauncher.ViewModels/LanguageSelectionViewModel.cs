using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using FufuLauncher.Contracts.Services;
using FufuLauncher.Helpers;
using WinRT;
using WinRT.FufuLauncherVtableClasses;
using Windows.System.UserProfile;

namespace FufuLauncher.ViewModels;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class LanguageSelectionViewModel : ObservableObject
{
	private readonly ILocalSettingsService _localSettingsService;

	[ObservableProperty]
	[NotifyPropertyChangedFor("IsLanguageSelected")]
	private LanguageOption? _selectedLanguage;

	public ObservableCollection<LanguageOption> Languages { get; } = new ObservableCollection<LanguageOption>();

	public bool IsLanguageSelected => SelectedLanguage != null;

	public IAsyncRelayCommand ConfirmLanguageCommand { get; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public LanguageOption? SelectedLanguage
	{
		get
		{
			return _selectedLanguage;
		}
		set
		{
			if (!EqualityComparer<LanguageOption>.Default.Equals(_selectedLanguage, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SelectedLanguage);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsLanguageSelected);
				_selectedLanguage = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SelectedLanguage);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsLanguageSelected);
			}
		}
	}

	public LanguageSelectionViewModel(ILocalSettingsService localSettingsService)
	{
		_localSettingsService = localSettingsService;
		ConfirmLanguageCommand = new AsyncRelayCommand(ConfirmLanguageAsync, () => IsLanguageSelected);
		InitializeLanguages();
	}

	private static string FlagPath(string name)
	{
		return "ms-appx:///Assets/Flags/" + name + ".png";
	}

	private void InitializeLanguages()
	{
		foreach (LanguageOption item in new List<LanguageOption>
		{
			new LanguageOption
			{
				IsFontIcon = true,
				Glyph = "\ue12b",
				NativeName = "System Default",
				CountryName = "System Default",
				LanguageCode = "auto",
				LanguageEnum = AppLanguage.Default,
				CultureCode = ""
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("china"),
				NativeName = "中国",
				CountryName = "China",
				LanguageCode = "zh-CN",
				LanguageEnum = AppLanguage.zhCN,
				CultureCode = "zh-CN"
			},
			new LanguageOption
			{
				IsFontIcon = true,
				Glyph = "\uf2b7",
				NativeName = "繁體中文",
				CountryName = "Traditional Chinese",
				LanguageCode = "zh-TW",
				LanguageEnum = AppLanguage.zhTW,
				CultureCode = "zh-TW"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("usa"),
				NativeName = "English",
				CountryName = "United States",
				LanguageCode = "en-US",
				LanguageEnum = AppLanguage.enUS,
				CultureCode = "en-US"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("france"),
				NativeName = "Français",
				CountryName = "France",
				LanguageCode = "fr-FR",
				LanguageEnum = AppLanguage.fr,
				CultureCode = "fr-FR"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("germany"),
				NativeName = "Deutsch",
				CountryName = "Germany",
				LanguageCode = "de-DE",
				LanguageEnum = AppLanguage.de,
				CultureCode = "de-DE"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("russia"),
				NativeName = "Русский",
				CountryName = "Russia",
				LanguageCode = "ru-RU",
				LanguageEnum = AppLanguage.ru,
				CultureCode = "ru-RU"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("japan"),
				NativeName = "日本語",
				CountryName = "Japan",
				LanguageCode = "ja-JP",
				LanguageEnum = AppLanguage.ja,
				CultureCode = "ja-JP"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("spain"),
				NativeName = "Español",
				CountryName = "Spain",
				LanguageCode = "es-ES",
				LanguageEnum = AppLanguage.es,
				CultureCode = "es-ES"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("south_korea"),
				NativeName = "한국어",
				CountryName = "South Korea",
				LanguageCode = "ko-KR",
				LanguageEnum = AppLanguage.ko,
				CultureCode = "ko-KR"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("italy"),
				NativeName = "Italiano",
				CountryName = "Italy",
				LanguageCode = "it-IT",
				LanguageEnum = AppLanguage.it,
				CultureCode = "it-IT"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("indonesia"),
				NativeName = "Bahasa Indonesia",
				CountryName = "Indonesia",
				LanguageCode = "id-ID",
				LanguageEnum = AppLanguage.id,
				CultureCode = "id-ID"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("brazil"),
				NativeName = "Português (Brasil)",
				CountryName = "Brazil",
				LanguageCode = "pt-BR",
				LanguageEnum = AppLanguage.pt,
				CultureCode = "pt-BR"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("mexico"),
				NativeName = "Español (México)",
				CountryName = "Mexico",
				LanguageCode = "es-MX",
				LanguageEnum = AppLanguage.esMX,
				CultureCode = "es-MX"
			},
			new LanguageOption
			{
				FlagImagePath = FlagPath("india"),
				NativeName = "ह\u093fन\u094dद\u0940",
				CountryName = "India",
				LanguageCode = "hi-IN",
				LanguageEnum = AppLanguage.hi,
				CultureCode = "hi-IN"
			}
		})
		{
			Languages.Add(item);
		}
	}

	public void SelectLanguage(LanguageOption language)
	{
		foreach (LanguageOption language2 in Languages)
		{
			language2.IsSelected = false;
		}
		language.IsSelected = true;
		SelectedLanguage = language;
		(ConfirmLanguageCommand as AsyncRelayCommand)?.NotifyCanExecuteChanged();
	}

	private async Task ConfirmLanguageAsync()
	{
		if (SelectedLanguage == null)
		{
			return;
		}
		try
		{
			AppLanguage language = SelectedLanguage.LanguageEnum;
			await _localSettingsService.SaveSettingAsync("AppLanguage", (int)language);
			ResourceExtensions.SetLanguage(LanguagePreferenceResolver.Resolve(language, GlobalizationPreferences.Languages));
			App.FirstRunSelectedLanguage = language;
		}
		catch (Exception)
		{
		}
	}
}
