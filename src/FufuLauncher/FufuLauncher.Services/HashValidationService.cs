using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using FufuLauncher.Helpers;
using FufuLauncher.Messages;

namespace FufuLauncher.Services;

public class HashValidationService
{
	public static string CapturePath => Path.Combine(AppContext.BaseDirectory, "CaptureApp.exe");

	public static async Task<bool> ValidateFilesAsync()
	{
		_ = 1;
		try
		{
			string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Launcher", "hash.txt");
			if (!File.Exists(path))
			{
				SendNotification("HashCheck_Failed".GetLocalized(), "HashCheck_FileNotFound".GetLocalized(), NotificationType.Error);
				return false;
			}
			string[] array = await File.ReadAllLinesAsync(path);
			if (array.Length < 2 || array[1].Trim().Length != 128 || !array[1].Trim().All(Uri.IsHexDigit))
			{
				SendNotification("HashCheck_Failed".GetLocalized(), "HashCheck_FormatError".GetLocalized(), NotificationType.Error);
				return false;
			}
			string expectedHash = array[1].Trim();
			bool num = await VerifyFileHashAsync(CapturePath, expectedHash);
			if (!num)
			{
				SendNotification(message: "HashCheck_ComponentModified".GetLocalized().TrimEnd(), title: "HashCheck_NotPassed".GetLocalized(), type: NotificationType.Warning);
			}
			return num;
		}
		catch (Exception ex)
		{
			SendNotification("HashCheck_Exception".GetLocalized(), string.Format("HashCheck_ExceptionMsg".GetLocalized(), ex.Message), NotificationType.Error);
			return false;
		}
	}

	private static async Task<bool> VerifyFileHashAsync(string filePath, string expectedHash)
	{
		if (!File.Exists(filePath))
		{
			return false;
		}
		using SHA512 sha512 = SHA512.Create();
		using FileStream stream = File.OpenRead(filePath);
		return BitConverter.ToString(await sha512.ComputeHashAsync(stream)).Replace("-", "").ToLowerInvariant()
			.Equals(expectedHash, StringComparison.OrdinalIgnoreCase);
	}

	private static void SendNotification(string title, string message, NotificationType type)
	{
		WeakReferenceMessenger.Default.Send(new NotificationMessage(title, message, type, 8000));
	}
}
