namespace FufuLauncher.Models.MiHoYo.Passport;

public interface IPassportPasswordProvider : IAigisProvider, IVerifyProvider
{
	string? Account { get; }

	string? Password { get; }
}
