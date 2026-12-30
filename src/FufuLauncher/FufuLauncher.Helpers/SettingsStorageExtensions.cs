using System;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.Storage.Streams;

namespace FufuLauncher.Helpers;

public static class SettingsStorageExtensions
{
	private const string FileExtension = ".json";

	public static bool IsRoamingStorageAvailable(this ApplicationData appData)
	{
		return appData.RoamingStorageQuota == 0;
	}

	public static async Task SaveAsync<T>(this StorageFolder folder, string name, T content)
	{
		await FileIO.WriteTextAsync(await folder.CreateFileAsync(GetFileName(name), CreationCollisionOption.ReplaceExisting), await Json.StringifyAsync(content));
	}

	public static async Task<T?> ReadAsync<T>(this StorageFolder folder, string name)
	{
		if (!File.Exists(Path.Combine(folder.Path, GetFileName(name))))
		{
			return default(T);
		}
		return await Json.ToObjectAsync<T>(await FileIO.ReadTextAsync(await folder.GetFileAsync(name + ".json")));
	}

	public static async Task SaveAsync<T>(this ApplicationDataContainer settings, string key, T value)
	{
		settings.SaveString(key, await Json.StringifyAsync(value));
	}

	public static void SaveString(this ApplicationDataContainer settings, string key, string value)
	{
		settings.Values[key] = value;
	}

	public static async Task<T?> ReadAsync<T>(this ApplicationDataContainer settings, string key)
	{
		if (settings.Values.TryGetValue(key, out var value))
		{
			return await Json.ToObjectAsync<T>((string)value);
		}
		return default(T);
	}

	public static async Task<StorageFile> SaveFileAsync(this StorageFolder folder, byte[] content, string fileName, CreationCollisionOption options = CreationCollisionOption.ReplaceExisting)
	{
		if (content == null)
		{
			throw new ArgumentNullException("content");
		}
		if (string.IsNullOrEmpty(fileName))
		{
			throw new ArgumentException("File name is null or empty. Specify a valid file name", "fileName");
		}
		StorageFile storageFile = await folder.CreateFileAsync(fileName, options);
		await FileIO.WriteBytesAsync(storageFile, content);
		return storageFile;
	}

	public static async Task<byte[]?> ReadFileAsync(this StorageFolder folder, string fileName)
	{
		IStorageItem storageItem = await folder.TryGetItemAsync(fileName).AsTask().ConfigureAwait(continueOnCapturedContext: false);
		if (storageItem != null && storageItem.IsOfType(StorageItemTypes.File))
		{
			return await (await folder.GetFileAsync(fileName)).ReadBytesAsync();
		}
		return null;
	}

	public static async Task<byte[]?> ReadBytesAsync(this StorageFile file)
	{
		if (file != null)
		{
			using (IRandomAccessStream stream = await file.OpenReadAsync())
			{
				using DataReader reader = new DataReader(stream.GetInputStreamAt(0uL));
				await reader.LoadAsync((uint)stream.Size);
				byte[] array = new byte[stream.Size];
				reader.ReadBytes(array);
				return array;
			}
		}
		return null;
	}

	private static string GetFileName(string name)
	{
		return name + ".json";
	}
}
