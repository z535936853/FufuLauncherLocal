using System.Threading.Tasks;

namespace FufuLauncher.Services;

public interface IFilePickerService
{
	Task<string> PickImageOrVideoAsync();

	Task<string> PickAudioFileAsync();

	Task<string> PickFolderAsync();
}
