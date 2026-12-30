using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using FufuLauncher.Helpers;
using WinRT;
using WinRT.FufuLauncherVtableClasses;

namespace FufuLauncher.Models;

[WinRTRuntimeClassName("Microsoft.UI.Xaml.Data.INotifyPropertyChanged")]
[WinRTExposedType(typeof(FufuLauncher_Models_FufuCloudUigfUidItemWinRTTypeDetails))]
public class AccountInfo : ObservableObject
{
	[ObservableProperty]
	private string _accountId = "";

	[ObservableProperty]
	private string _nickname = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("GameUidDisplay")]
	private string _stuid = "";

	[ObservableProperty]
	private string _gameUid = "";

	[ObservableProperty]
	private string _server = "";

	[ObservableProperty]
	private string _avatarUrl = "ms-appx:///Assets/DefaultAvatar.png";

	[ObservableProperty]
	private string _avatarPendantUrl = "";

	[ObservableProperty]
	[NotifyPropertyChangedFor("LevelDisplay")]
	private string _level = "";

	[ObservableProperty]
	private string _sign = "User_DefaultSignature".GetLocalized();

	[ObservableProperty]
	private string _ipRegion = "Status_Unknown".GetLocalized();

	[ObservableProperty]
	[NotifyPropertyChangedFor("LevelDisplay")]
	[NotifyPropertyChangedFor("GameUidDisplay")]
	private bool _hasBoundRole = true;

	[ObservableProperty]
	[NotifyPropertyChangedFor("GenderIcon")]
	[NotifyPropertyChangedFor("GenderText")]
	[NotifyPropertyChangedFor("GameUidDisplay")]
	private int _gender;

	public string GenderIcon => Gender switch
	{
		1 => "\ue13d", 
		2 => "\ue13c", 
		_ => "\ue77b", 
	};

	public string GenderText => Gender switch
	{
		1 => "User_GenderMale".GetLocalized(), 
		2 => "User_GenderFemale".GetLocalized(), 
		_ => "User_GenderPrivate".GetLocalized(), 
	};

	public string LevelDisplay
	{
		get
		{
			if (!HasBoundRole || string.IsNullOrEmpty(Level))
			{
				return "Status_None".GetLocalized();
			}
			return Level;
		}
	}

	public string GameUidDisplay
	{
		get
		{
			if (!string.IsNullOrEmpty(Stuid))
			{
				return Stuid;
			}
			return "Status_None".GetLocalized();
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AccountId
	{
		get
		{
			return _accountId;
		}
		[MemberNotNull("_accountId")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_accountId, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AccountId);
				_accountId = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AccountId);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Nickname
	{
		get
		{
			return _nickname;
		}
		[MemberNotNull("_nickname")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_nickname, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Nickname);
				_nickname = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Nickname);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Stuid
	{
		get
		{
			return _stuid;
		}
		[MemberNotNull("_stuid")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_stuid, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Stuid);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameUidDisplay);
				_stuid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Stuid);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameUidDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string GameUid
	{
		get
		{
			return _gameUid;
		}
		[MemberNotNull("_gameUid")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_gameUid, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameUid);
				_gameUid = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameUid);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Server
	{
		get
		{
			return _server;
		}
		[MemberNotNull("_server")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_server, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Server);
				_server = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Server);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AvatarUrl
	{
		get
		{
			return _avatarUrl;
		}
		[MemberNotNull("_avatarUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_avatarUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvatarUrl);
				_avatarUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvatarUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string AvatarPendantUrl
	{
		get
		{
			return _avatarPendantUrl;
		}
		[MemberNotNull("_avatarPendantUrl")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_avatarPendantUrl, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AvatarPendantUrl);
				_avatarPendantUrl = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AvatarPendantUrl);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Level
	{
		get
		{
			return _level;
		}
		[MemberNotNull("_level")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_level, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Level);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LevelDisplay);
				_level = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Level);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LevelDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Sign
	{
		get
		{
			return _sign;
		}
		[MemberNotNull("_sign")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_sign, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Sign);
				_sign = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Sign);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string IpRegion
	{
		get
		{
			return _ipRegion;
		}
		[MemberNotNull("_ipRegion")]
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_ipRegion, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IpRegion);
				_ipRegion = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IpRegion);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool HasBoundRole
	{
		get
		{
			return _hasBoundRole;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_hasBoundRole, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.HasBoundRole);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.LevelDisplay);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameUidDisplay);
				_hasBoundRole = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.HasBoundRole);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.LevelDisplay);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameUidDisplay);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public int Gender
	{
		get
		{
			return _gender;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_gender, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Gender);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GenderIcon);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GenderText);
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GameUidDisplay);
				_gender = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Gender);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GenderIcon);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GenderText);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GameUidDisplay);
			}
		}
	}
}
