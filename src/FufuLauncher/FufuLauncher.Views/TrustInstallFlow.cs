using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Services.CodeSigning;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace FufuLauncher.Views;

internal static class TrustInstallFlow
{
	internal static async Task<TrustOperationResult?> InstallAsync(CodeSigningTrustService service, XamlRoot xamlRoot, TrustStoreScope scope)
	{
		VerifiedTrustPackage verifiedTrustPackage = await Task.Run(() => service.GetPackage(forceReload: true));
		if (verifiedTrustPackage == null)
		{
			await ShowAsync(xamlRoot, "ModTrust_InstallFailedTitle".GetLocalized(), "ModTrust_CertUnavailable".GetLocalized());
			return null;
		}
		string scopeText = ((scope == TrustStoreScope.CurrentUser) ? "ModTrust_ScopeUser".GetLocalized() : "ModTrust_ScopeMachine".GetLocalized());
		if (await ShowAsync(xamlRoot, "ModTrust_ReviewTitle".GetLocalized(), BuildReviewContent(verifiedTrustPackage, scopeText), "ModTrust_ConfirmAndInstall".GetLocalized(), "CancelBtn".GetLocalized()) != ContentDialogResult.Primary)
		{
			return null;
		}
		TrustOperationResult trustOperationResult = await Task.Run(() => service.InstallRoot(scope));
		if (!trustOperationResult.Ok && trustOperationResult.NeedsElevation)
		{
			trustOperationResult = await RunElevatedAsync(xamlRoot, "install", (scope == TrustStoreScope.CurrentUser) ? "user" : "machine");
		}
		return trustOperationResult;
	}

	internal static async Task<TrustOperationResult?> UninstallAsync(CodeSigningTrustService service, XamlRoot xamlRoot, TrustStoreScope scope)
	{
		string arg = ((scope == TrustStoreScope.CurrentUser) ? "ModTrust_ScopeUser".GetLocalized() : "ModTrust_ScopeMachine".GetLocalized());
		if (await ShowAsync(xamlRoot, "ModTrust_UninstallCertTitle".GetLocalized(), string.Format("ModTrust_UninstallConfirm".GetLocalized(), arg), "ModTrust_UninstallAction".GetLocalized(), "CancelBtn".GetLocalized()) != ContentDialogResult.Primary)
		{
			return null;
		}
		TrustOperationResult trustOperationResult = await Task.Run(() => service.UninstallRoot(scope));
		if (!trustOperationResult.Ok && trustOperationResult.NeedsElevation)
		{
			trustOperationResult = await RunElevatedAsync(xamlRoot, "uninstall", (scope == TrustStoreScope.CurrentUser) ? "user" : "machine");
		}
		return trustOperationResult;
	}

	private static FrameworkElement BuildReviewContent(VerifiedTrustPackage package, string scopeText)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 10.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = string.Format("ModTrust_InstallReviewLead_Format".GetLocalized(), scopeText),
			TextWrapping = TextWrapping.Wrap
		});
		stackPanel.Children.Add(BuildCertificateBlock("ModTrust_RootCertLabel".GetLocalized(), package.Root));
		stackPanel.Children.Add(BuildCertificateBlock("ModTrust_IssuerCertLabel".GetLocalized(), package.Issuer));
		stackPanel.Children.Add(new TextBlock
		{
			Text = "ModTrust_CertPurposeNote".GetLocalized(),
			FontSize = 12.0,
			Opacity = 0.75,
			TextWrapping = TextWrapping.Wrap
		});
		return new ScrollViewer
		{
			Content = stackPanel,
			MaxHeight = 440.0,
			MinWidth = 460.0,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
			VerticalScrollBarVisibility = ScrollBarVisibility.Auto
		};
	}

	private static FrameworkElement BuildCertificateBlock(string title, X509Certificate2 certificate)
	{
		StackPanel stackPanel = new StackPanel
		{
			Spacing = 4.0
		};
		stackPanel.Children.Add(new TextBlock
		{
			Text = title,
			FontWeight = FontWeights.SemiBold
		});
		stackPanel.Children.Add(BuildCertificateField("ModTrust_SubjectLabel".GetLocalized(), certificate.Subject));
		stackPanel.Children.Add(BuildCertificateField("ModTrust_IssuerLabel".GetLocalized(), certificate.Issuer));
		stackPanel.Children.Add(BuildCertificateField("ModTrust_ThumbprintSha256".GetLocalized(), ManifestSignatureVerifier.Sha256Thumbprint(certificate)));
		stackPanel.Children.Add(BuildCertificateField("ModTrust_ValidUntil".GetLocalized(), certificate.NotAfter.ToString("yyyy-MM-dd")));
		return new Border
		{
			Padding = new Thickness(12.0),
			CornerRadius = new CornerRadius(6.0),
			Background = TryGetCardBrush(),
			Child = stackPanel
		};
	}

	private static FrameworkElement BuildCertificateField(string label, string value)
	{
		Grid obj = new Grid
		{
			ColumnSpacing = 8.0,
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(88.0)
				},
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				}
			}
		};
		TextBlock item = new TextBlock
		{
			Text = label,
			FontSize = 12.0,
			Opacity = 0.65,
			VerticalAlignment = VerticalAlignment.Top
		};
		TextBlock textBlock = new TextBlock
		{
			Text = value,
			FontSize = 12.0,
			TextWrapping = TextWrapping.Wrap,
			IsTextSelectionEnabled = true
		};
		Grid.SetColumn(textBlock, 1);
		obj.Children.Add(item);
		obj.Children.Add(textBlock);
		return obj;
	}

	private static Brush? TryGetCardBrush()
	{
		try
		{
			object value;
			return Application.Current.Resources.TryGetValue("CardBackgroundFillColorDefaultBrush", out value) ? (value as Brush) : null;
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static async Task<ContentDialogResult> ShowAsync(XamlRoot xamlRoot, string title, object content, string? primaryText = null, string? closeText = null)
	{
		string primaryButtonText = primaryText ?? "Common_Confirm".GetLocalized();
		ContentDialog dialog = new ContentDialog
		{
			Title = title,
			Content = content,
			PrimaryButtonText = primaryButtonText,
			CloseButtonText = (closeText ?? "CloseBtn".GetLocalized()),
			DefaultButton = ((primaryText != null) ? ContentDialogButton.Primary : ContentDialogButton.Close),
			XamlRoot = xamlRoot,
			Resources = { [(object)"ContentDialogMaxWidth"] = 640.0 }
		};
		try
		{
			return await dialog.ShowAsync();
		}
		catch (COMException)
		{
			await Task.Delay(300);
			try
			{
				return await dialog.ShowAsync();
			}
			catch (Exception)
			{
				return ContentDialogResult.None;
			}
		}
	}

	private static async Task<TrustOperationResult> RunElevatedAsync(XamlRoot xamlRoot, string action, string scope)
	{
		string resultFile = Path.Combine(Path.GetTempPath(), $"fufu-trust-{Guid.NewGuid():N}.json");
		try
		{
			string processPath = Environment.ProcessPath;
			if (string.IsNullOrEmpty(processPath))
			{
				return new TrustOperationResult
				{
					Ok = false,
					Message = "ModTrust_ExePathUnavailable".GetLocalized()
				};
			}
			Process process = Process.Start(new ProcessStartInfo(processPath)
			{
				Arguments = $"--trust-cert {action} {scope} --result-file \"{resultFile}\" --lang \"{ResourceExtensions.CurrentCulture}\"",
				Verb = "runas",
				UseShellExecute = true
			});
			if (process == null)
			{
				return new TrustOperationResult
				{
					Ok = false,
					Message = "ModTrust_ElevatedStartFailed".GetLocalized()
				};
			}
			await process.WaitForExitAsync();
			if (File.Exists(resultFile))
			{
				using (JsonDocument jsonDocument = JsonDocument.Parse(await File.ReadAllTextAsync(resultFile)))
				{
					JsonElement rootElement = jsonDocument.RootElement;
					JsonElement value;
					JsonElement value2;
					return new TrustOperationResult
					{
						Ok = (rootElement.TryGetProperty("ok", out value) && value.GetBoolean()),
						Message = (rootElement.TryGetProperty("message", out value2) ? (value2.GetString() ?? string.Empty) : string.Empty)
					};
				}
			}
			return new TrustOperationResult
			{
				Ok = (process.ExitCode == 0),
				Message = ((process.ExitCode == 0) ? "ModTrust_OpCompleted".GetLocalized() : string.Format("ModTrust_ElevatedExitCode_Format".GetLocalized(), process.ExitCode))
			};
		}
		catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = "ModTrust_ElevationCancelled".GetLocalized()
			};
		}
		catch (Exception ex2)
		{
			return new TrustOperationResult
			{
				Ok = false,
				Message = string.Format("Common_OperationFailed_Format".GetLocalized(), ex2.Message)
			};
		}
		finally
		{
			try
			{
				if (File.Exists(resultFile))
				{
					File.Delete(resultFile);
				}
			}
			catch (Exception)
			{
			}
		}
	}
}
