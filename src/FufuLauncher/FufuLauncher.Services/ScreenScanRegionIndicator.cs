using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FufuLauncher.Services;

internal sealed class ScreenScanRegionIndicator : IAsyncDisposable
{
	private sealed class IndicatorForm : Form
	{
		protected override bool ShowWithoutActivation => true;

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 134217888;
				return createParams;
			}
		}

		internal IndicatorForm(Rectangle captureBounds, Color accentColor)
		{
			base.AutoScaleMode = AutoScaleMode.None;
			base.FormBorderStyle = FormBorderStyle.None;
			base.StartPosition = FormStartPosition.Manual;
			base.Bounds = OutlineBounds(captureBounds);
			base.ShowInTaskbar = false;
			base.TopMost = true;
			BackColor = accentColor;
			base.Opacity = 0.95;
			base.Region = OutlineRegion(base.Bounds.Size);
		}
	}

	internal const int BorderWidth = 3;

	private readonly TaskCompletionSource _closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

	private volatile IndicatorForm? _form;

	[DllImport("user32.dll")]
	private static extern nint SetThreadDpiAwarenessContext(nint context);

	internal static async Task<ScreenScanRegionIndicator> ShowAsync(Rectangle captureBounds, CancellationToken token, Color? accentColor = null)
	{
		ScreenScanRegionIndicator indicator = new ScreenScanRegionIndicator();
		TaskCompletionSource<ScreenScanRegionIndicator> ready = new TaskCompletionSource<ScreenScanRegionIndicator>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread((ThreadStart)delegate
		{
			nint num = SetThreadDpiAwarenessContext(new IntPtr(-4));
			try
			{
				token.ThrowIfCancellationRequested();
				IndicatorForm form = new IndicatorForm(captureBounds, accentColor ?? Color.DeepSkyBlue);
				try
				{
					indicator._form = form;
					using (token.Register(indicator.Close))
					{
						form.Shown += delegate
						{
							if (token.IsCancellationRequested)
							{
								ready.TrySetCanceled(token);
								form.Close();
							}
							else
							{
								ready.TrySetResult(indicator);
							}
						};
						Application.Run(form);
						ready.TrySetCanceled(token);
					}
				}
				finally
				{
					if (form != null)
					{
						((IDisposable)form).Dispose();
					}
				}
			}
			catch (OperationCanceledException)
			{
				ready.TrySetCanceled(token);
			}
			catch (Exception exception)
			{
				ready.TrySetException(exception);
			}
			finally
			{
				indicator._form = null;
				if (num != 0)
				{
					SetThreadDpiAwarenessContext(num);
				}
				indicator._closed.TrySetResult();
			}
		});
		thread.IsBackground = true;
		thread.Name = "MiyousheQrScanRegionIndicator";
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		try
		{
			return await ready.Task;
		}
		catch
		{
			await indicator._closed.Task;
			throw;
		}
	}

	private void Close()
	{
		IndicatorForm form = _form;
		try
		{
			if (form != null && form.IsHandleCreated && !form.IsDisposed)
			{
				form.BeginInvoke(form.Close);
			}
		}
		catch (InvalidOperationException)
		{
		}
	}

	internal void SetAccentColor(Color color)
	{
		IndicatorForm form = _form;
		try
		{
			IndicatorForm indicatorForm = form;
			if (indicatorForm == null || !indicatorForm.IsHandleCreated || form.IsDisposed)
			{
				return;
			}
			form.BeginInvoke(delegate
			{
				if (!form.IsDisposed)
				{
					form.BackColor = color;
				}
			});
		}
		catch (InvalidOperationException)
		{
		}
	}

	public async ValueTask DisposeAsync()
	{
		Close();
		await _closed.Task;
	}

	internal static Rectangle OutlineBounds(Rectangle captureBounds)
	{
		captureBounds.Inflate(3, 3);
		return captureBounds;
	}

	internal static Region OutlineRegion(Size size)
	{
		Region region = new Region(new Rectangle(Point.Empty, size));
		region.Exclude(new Rectangle(3, 3, size.Width - 6, size.Height - 6));
		return region;
	}
}
