using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using FufuLauncher.Helpers;
using Microsoft.UI.Xaml;
using WinRT.Interop;
using WinUIEx;
using Windows.Storage.Pickers;

namespace FufuLauncher.Services;

public class FilePickerService : IFilePickerService
{
	private static string COMFailureMessage => "FilePicker_COMFailure".GetLocalized();

	private static IReadOnlyList<(string Label, string[] Extensions)> AudioFilters => new(string, string[])[1] { ("FilePicker_Filter_Audio".GetLocalized(), new string[6] { "*.mp3", "*.wav", "*.wma", "*.m4a", "*.flac", "*.aac" }) };

	private static IReadOnlyList<(string Label, string[] Extensions)> ImageOrVideoFilters => new(string, string[])[1] { ("FilePicker_Filter_ImageOrVideo".GetLocalized(), new string[9] { "*.jpg", "*.jpeg", "*.png", "*.bmp", "*.mp4", "*.webm", "*.mkv", "*.avi", "*.mov" }) };

	public static bool InitializeWithValidWindow(object target, out string? errorMessage, Window? window = null)
	{
		if (window != null)
		{
			nint windowHandle = WindowNative.GetWindowHandle(window);
			if (windowHandle != IntPtr.Zero)
			{
				InitializeWithWindow.Initialize(target, windowHandle);
				errorMessage = null;
				return true;
			}
		}
		WindowEx mainWindow = App.MainWindow;
		if (mainWindow == null)
		{
			errorMessage = "FilePicker_MainWindowNull".GetLocalized();
			return false;
		}
		nint windowHandle2 = WindowNative.GetWindowHandle(mainWindow);
		if (windowHandle2 == IntPtr.Zero)
		{
			errorMessage = "FilePicker_InvalidWindowHandle".GetLocalized();
			return false;
		}
		InitializeWithWindow.Initialize(target, windowHandle2);
		errorMessage = null;
		return true;
	}

	public static async Task<string?> PickOpenFileAsync(Window? owner, IReadOnlyList<(string Label, string[] Extensions)> filters, PickerLocationId? startLocation = null, Action<string>? onError = null)
	{
		if (SystemEnvironmentHelper.IsRunningAsAdministrator())
		{
			return await RunOnStaThread(delegate
			{
				using OpenFileDialog openFileDialog = new OpenFileDialog();
				ApplyOpenDialogSettings(openFileDialog, filters, startLocation);
				return (openFileDialog.ShowDialog() == DialogResult.OK) ? openFileDialog.FileName : null;
			}, onError);
		}
		try
		{
			FileOpenPicker fileOpenPicker = new FileOpenPicker();
			if (!InitializeWithValidWindow(fileOpenPicker, out string errorMessage, owner))
			{
				onError?.Invoke(errorMessage ?? "FilePicker_CannotOpen".GetLocalized());
				return null;
			}
			fileOpenPicker.ViewMode = PickerViewMode.List;
			if (startLocation.HasValue)
			{
				fileOpenPicker.SuggestedStartLocation = startLocation.Value;
			}
			foreach (var filter in filters)
			{
				string[] item = filter.Extensions;
				foreach (string ext in item)
				{
					fileOpenPicker.FileTypeFilter.Add(NormalizeWinRtExtension(ext));
				}
			}
			return (await fileOpenPicker.PickSingleFileAsync())?.Path;
		}
		catch (COMException)
		{
			onError?.Invoke(COMFailureMessage);
			return null;
		}
		catch (Exception ex2)
		{
			onError?.Invoke(ex2.Message);
			return null;
		}
	}

	public static async Task<string?> PickSaveFileAsync(Window? owner, IReadOnlyList<(string Label, string[] Extensions)> filters, string defaultFileName, PickerLocationId? startLocation = null, Action<string>? onError = null)
	{
		if (SystemEnvironmentHelper.IsRunningAsAdministrator())
		{
			return await RunOnStaThread(delegate
			{
				using SaveFileDialog saveFileDialog = new SaveFileDialog();
				ApplySaveDialogSettings(saveFileDialog, filters, defaultFileName, startLocation);
				return (saveFileDialog.ShowDialog() == DialogResult.OK) ? saveFileDialog.FileName : null;
			}, onError);
		}
		try
		{
			FileSavePicker fileSavePicker = new FileSavePicker();
			if (!InitializeWithValidWindow(fileSavePicker, out string errorMessage, owner))
			{
				onError?.Invoke(errorMessage ?? "FilePicker_CannotOpen".GetLocalized());
				return null;
			}
			if (startLocation.HasValue)
			{
				fileSavePicker.SuggestedStartLocation = startLocation.Value;
			}
			foreach (var filter in filters)
			{
				string item = filter.Label;
				List<string> value = filter.Extensions.Select(NormalizeWinRtExtension).ToList();
				fileSavePicker.FileTypeChoices.Add(item, value);
			}
			if (!string.IsNullOrEmpty(defaultFileName))
			{
				fileSavePicker.SuggestedFileName = defaultFileName;
			}
			return (await fileSavePicker.PickSaveFileAsync())?.Path;
		}
		catch (COMException)
		{
			onError?.Invoke(COMFailureMessage);
			return null;
		}
		catch (Exception ex2)
		{
			onError?.Invoke(ex2.Message);
			return null;
		}
	}

	public static async Task<string?> PickFolderAsync(Window? owner, PickerLocationId? startLocation = null, Action<string>? onError = null)
	{
		if (SystemEnvironmentHelper.IsRunningAsAdministrator())
		{
			return await RunOnStaThread(delegate
			{
				using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
				{
					ShowNewFolderButton = true
				};
				string text = MapStartLocationPath(startLocation);
				if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
				{
					folderBrowserDialog.InitialDirectory = text;
				}
				return (folderBrowserDialog.ShowDialog() == DialogResult.OK) ? folderBrowserDialog.SelectedPath : null;
			}, onError);
		}
		try
		{
			FolderPicker folderPicker = new FolderPicker();
			if (!InitializeWithValidWindow(folderPicker, out string errorMessage, owner))
			{
				onError?.Invoke(errorMessage ?? "FilePicker_CannotOpen".GetLocalized());
				return null;
			}
			if (startLocation.HasValue)
			{
				folderPicker.SuggestedStartLocation = startLocation.Value;
			}
			folderPicker.FileTypeFilter.Add("*");
			return (await folderPicker.PickSingleFolderAsync())?.Path;
		}
		catch (COMException)
		{
			onError?.Invoke(COMFailureMessage);
			return null;
		}
		catch (Exception ex2)
		{
			onError?.Invoke(ex2.Message);
			return null;
		}
	}

	private static async Task<T?> RunOnStaThread<T>(Func<T?> func, Action<string>? onError)
	{
		TaskCompletionSource<T?> tcs = new TaskCompletionSource<T>();
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				tcs.SetResult(func());
			}
			catch (Exception exception)
			{
				tcs.SetException(exception);
			}
		});
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		try
		{
			return await tcs.Task;
		}
		catch (Exception ex)
		{
			onError?.Invoke(string.Format("Common_OperationFailed_Format".GetLocalized(), ex.Message));
			return default(T);
		}
	}

	private static void ApplyOpenDialogSettings(OpenFileDialog dlg, IReadOnlyList<(string Label, string[] Extensions)> filters, PickerLocationId? startLocation)
	{
		dlg.Filter = BuildWinFormsFilter(filters);
		if (string.IsNullOrEmpty(dlg.Filter))
		{
			dlg.Filter = "FilePicker_AllFilesFilter".GetLocalized();
		}
		dlg.Multiselect = false;
		string text = MapStartLocationPath(startLocation);
		if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
		{
			dlg.InitialDirectory = text;
		}
	}

	private static void ApplySaveDialogSettings(SaveFileDialog dlg, IReadOnlyList<(string Label, string[] Extensions)> filters, string defaultFileName, PickerLocationId? startLocation)
	{
		dlg.Filter = BuildWinFormsFilter(filters);
		if (string.IsNullOrEmpty(dlg.Filter))
		{
			dlg.Filter = "FilePicker_AllFilesFilter".GetLocalized();
		}
		if (!string.IsNullOrEmpty(defaultFileName))
		{
			dlg.FileName = defaultFileName;
		}
		string text = MapStartLocationPath(startLocation);
		if (!string.IsNullOrEmpty(text) && Directory.Exists(text))
		{
			dlg.InitialDirectory = text;
		}
	}

	private static string NormalizeWinRtExtension(string ext)
	{
		if (string.IsNullOrEmpty(ext))
		{
			return "*";
		}
		if (ext == "*")
		{
			return "*";
		}
		return ext.TrimStart('*');
	}

	private static string BuildWinFormsFilter(IReadOnlyList<(string Label, string[] Extensions)> filters)
	{
		if (filters == null || filters.Count == 0)
		{
			return "";
		}
		List<string> list = new List<string>();
		foreach (var filter in filters)
		{
			string item = filter.Label;
			string[] item2 = filter.Extensions;
			string text = string.Join(";", item2.Select((string e) => (!e.StartsWith("*")) ? ("*" + e) : e));
			list.Add(item + "|" + text);
		}
		list.Add("FilePicker_AllFilesFilter".GetLocalized());
		return string.Join("|", list);
	}

	private static string? MapStartLocationPath(PickerLocationId? startLocation)
	{
		if (!startLocation.HasValue)
		{
			return null;
		}
		return startLocation.Value switch
		{
			PickerLocationId.DocumentsLibrary => Environment.GetFolderPath(Environment.SpecialFolder.Personal), 
			PickerLocationId.PicturesLibrary => Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), 
			PickerLocationId.MusicLibrary => Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), 
			PickerLocationId.VideosLibrary => Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), 
			PickerLocationId.Desktop => Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
			_ => null, 
		};
	}

	public async Task<string> PickAudioFileAsync()
	{
		return (await PickOpenFileAsync(null, AudioFilters, PickerLocationId.MusicLibrary)) ?? string.Empty;
	}

	public async Task<string> PickImageOrVideoAsync()
	{
		return (await PickOpenFileAsync(null, ImageOrVideoFilters, PickerLocationId.PicturesLibrary)) ?? string.Empty;
	}

	public async Task<string> PickFolderAsync()
	{
		return (await PickFolderAsync(null, PickerLocationId.PicturesLibrary)) ?? string.Empty;
	}
}
