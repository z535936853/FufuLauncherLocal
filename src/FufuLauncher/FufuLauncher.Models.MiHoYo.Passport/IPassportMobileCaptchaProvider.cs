namespace FufuLauncher.Models.MiHoYo.Passport;

public interface IPassportMobileCaptchaProvider : IAigisProvider
{
	string? ActionType { get; }

	string? Mobile { get; }

	string? Captcha { get; }
}
