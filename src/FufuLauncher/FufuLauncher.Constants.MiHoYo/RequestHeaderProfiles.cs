namespace FufuLauncher.Constants.MiHoYo;

public static class RequestHeaderProfiles
{
	public static readonly HeaderProfile PassportAppQr = new HeaderProfile(HeaderProfileKind.PassportAppQr, "2.112.0", "okhttp/4.9.3", "4", "bbs_cn", "bll8iq97cem8", "miyousheluodi", null, "MiyakoApp");

	public static readonly HeaderProfile WebPassport = new HeaderProfile(HeaderProfileKind.WebPassport, "2.90.1", "Mozilla/5.0 miHoYoBBS/2.90.1 Capture/2.2.0", "2", "bbs_cn", "bll8iq97cem8", "miyousheluodi", null, "MiyakoApp");

	public static readonly HeaderProfile GameQr = new HeaderProfile(HeaderProfileKind.GameQr, "2.71.1", "okhttp/4.9.3", "3", "bbs_cn", "ddxf5dufpuyo", "miyousheluodi", null, "MobileMihoyo");

	public static readonly HeaderProfile MiyousheBbs = new HeaderProfile(HeaderProfileKind.MiyousheBbs, "2.99.1", "okhttp/4.9.3", "2", "bbs_cn", null, "miyousheluodi", null, "MobileMihoyo");

	public static readonly HeaderProfile MihoyoCnWeb = new HeaderProfile(HeaderProfileKind.MihoyoCnWeb, "2.90.1", "Mozilla/5.0 miHoYoBBS/2.90.1 Capture/2.2.0", "5", "hk4e_cn", null, null, "https://webstatic.mihoyo.com", "CnX4");

	public static readonly HeaderProfile TakumiRecordCn = new HeaderProfile(HeaderProfileKind.TakumiRecordCn, "2.109.0", "okhttp/4.9.3", "5", "hk4e_cn", null, null, "https://webstatic.mihoyo.com", "CnX6");

	public static readonly HeaderProfile TakumiAccountCn = new HeaderProfile(HeaderProfileKind.TakumiAccountCn, "2.93.1", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1", "5", "hk4e_cn", null, null, null, "CnX4");

	public static readonly HeaderProfile TakumiEventCn = new HeaderProfile(HeaderProfileKind.TakumiEventCn, "2.109.0", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1", "5", "hk4e_cn", null, null, null, "WebMihoyo");

	public static readonly HeaderProfile Hoyolab = new HeaderProfile(HeaderProfileKind.Hoyolab, "3.13.0", "Mozilla/5.0 (Linux; Android 13; Pixel 5) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/118.0.0.0 Mobile Safari/537.36 miHoYoBBSOversea/3.13.0", "5", "hk4e_global", null, null, null, "OsOs0");

	public static readonly HeaderProfile CloudGame = new HeaderProfile(HeaderProfileKind.CloudGame, "2.90.1", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1", "5", "hk4e_cn", null, null, "https://app.mihoyo.com", "CnX6");

	public static readonly HeaderProfile Geetest = new HeaderProfile(HeaderProfileKind.Geetest, "2.109.0", "okhttp/4.9.3", "5", "bbs_cn", null, null, "https://webstatic.mihoyo.com", "CnX6");

	public static readonly HeaderProfile DeviceFingerprint = new HeaderProfile(HeaderProfileKind.DeviceFingerprint, "2.93.1", "okhttp/4.9.3", "2", "bbs_cn", null, null, null, "MobileMihoyo");

	public static readonly HeaderProfile BbsDebugBridge = new HeaderProfile(HeaderProfileKind.BbsDebugBridge, "2.109.0", "Mozilla/5.0 (Linux; Android 12; Unspecified Device) AppleWebKit/537.36 (KHTML, like Gecko) Version/4.0 Chrome/103.0.5060.129 Mobile Safari/537.36 miHoYoBBS/2.93.1", "5", "hk4e_cn", "bll8iq97cem8", null, null, "WebMihoyo");

	public static HeaderProfile? Get(HeaderProfileKind kind)
	{
		return kind switch
		{
			HeaderProfileKind.PassportAppQr => PassportAppQr, 
			HeaderProfileKind.WebPassport => WebPassport, 
			HeaderProfileKind.GameQr => GameQr, 
			HeaderProfileKind.MiyousheBbs => MiyousheBbs, 
			HeaderProfileKind.MihoyoCnWeb => MihoyoCnWeb, 
			HeaderProfileKind.TakumiRecordCn => TakumiRecordCn, 
			HeaderProfileKind.TakumiAccountCn => TakumiAccountCn, 
			HeaderProfileKind.TakumiEventCn => TakumiEventCn, 
			HeaderProfileKind.Hoyolab => Hoyolab, 
			HeaderProfileKind.CloudGame => CloudGame, 
			HeaderProfileKind.Geetest => Geetest, 
			HeaderProfileKind.DeviceFingerprint => DeviceFingerprint, 
			HeaderProfileKind.BbsDebugBridge => BbsDebugBridge, 
			_ => null, 
		};
	}
}
