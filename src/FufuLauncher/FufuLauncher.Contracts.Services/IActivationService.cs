using System.Threading.Tasks;

namespace FufuLauncher.Contracts.Services;

public interface IActivationService
{
	Task ActivateAsync(object activationArgs);
}
