using System.IO;
using System.Text;
using FufuLauncher.Contracts.Services;
using Newtonsoft.Json;

namespace FufuLauncher.Services;

public class FileService : IFileService
{
	public T Read<T>(string folderPath, string fileName)
	{
		string path = Path.Combine(folderPath, fileName);
		if (File.Exists(path))
		{
			return JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
		}
		return default(T);
	}

	public void Save<T>(string folderPath, string fileName, T content)
	{
		if (!Directory.Exists(folderPath))
		{
			Directory.CreateDirectory(folderPath);
		}
		string contents = JsonConvert.SerializeObject(content);
		File.WriteAllText(Path.Combine(folderPath, fileName), contents, Encoding.UTF8);
	}

	public void Delete(string folderPath, string fileName)
	{
		if (fileName != null && File.Exists(Path.Combine(folderPath, fileName)))
		{
			File.Delete(Path.Combine(folderPath, fileName));
		}
	}
}
