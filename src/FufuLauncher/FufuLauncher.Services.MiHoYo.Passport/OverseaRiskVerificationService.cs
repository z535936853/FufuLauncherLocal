using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Models.MiHoYo.Passport;
using FufuLauncher.Views;
using Microsoft.UI.Xaml;

namespace FufuLauncher.Services.MiHoYo.Passport;

public sealed class OverseaRiskVerificationService
{
	public async Task<bool> TryVerifyAsync(IVerifyProvider provider, string? rawRisk, XamlRoot? xamlRoot, CancellationToken token = default(CancellationToken))
	{
		if (string.IsNullOrEmpty(rawRisk) || (object)xamlRoot == null)
		{
			return false;
		}
		Risk risk = Deserialize<Risk>(rawRisk);
		if (risk == null || string.IsNullOrEmpty(risk.VerifyString))
		{
			return false;
		}
		RiskVerify riskVerify = Deserialize<RiskVerify>(risk.VerifyString);
		if (riskVerify == null)
		{
			return false;
		}
		if (await new OverseaEmailVerificationDialog
		{
			XamlRoot = xamlRoot
		}.TryValidateAsync(riskVerify.Ticket, token).ConfigureAwait(continueOnCapturedContext: false))
		{
			risk.VerifyString = null;
			provider.Verify = JsonSerializer.Serialize(risk);
			return true;
		}
		return false;
	}

	private static T? Deserialize<T>(string json)
	{
		try
		{
			return JsonSerializer.Deserialize<T>(json);
		}
		catch (JsonException)
		{
			return default(T);
		}
	}
}
