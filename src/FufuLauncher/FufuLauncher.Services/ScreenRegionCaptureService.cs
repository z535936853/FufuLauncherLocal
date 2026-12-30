using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FufuLauncher.Services;

internal static class ScreenRegionCaptureService
{
	private sealed class SelectionOverlay : Form
	{
		private readonly Bitmap _desktop;

		private readonly string _instruction;

		private readonly CancellationToken _cancellationToken;

		private Point? _start;

		private Rectangle _selection;

		private ScreenRegionSelection? _crop;

		private readonly Rectangle _desktopBounds;

		private readonly Color _accentColor;

		internal SelectionOverlay(Bitmap desktop, Rectangle bounds, string instruction, CancellationToken cancellationToken, Color accentColor)
		{
			_desktop = desktop;
			_desktopBounds = bounds;
			_instruction = instruction;
			_cancellationToken = cancellationToken;
			_accentColor = accentColor;
			base.AutoScaleMode = AutoScaleMode.None;
			base.FormBorderStyle = FormBorderStyle.None;
			base.StartPosition = FormStartPosition.Manual;
			base.Bounds = bounds;
			base.TopMost = true;
			base.ShowInTaskbar = false;
			Cursor = Cursors.Cross;
			base.KeyPreview = true;
			DoubleBuffered = true;
			base.Shown += delegate
			{
				if (_cancellationToken.IsCancellationRequested)
				{
					Close();
				}
				else
				{
					Activate();
				}
			};
		}

		internal ScreenRegionSelection? TakeSelection()
		{
			ScreenRegionSelection? crop = _crop;
			_crop = null;
			return crop;
		}

		internal void Cancel()
		{
			try
			{
				if (base.IsHandleCreated && !base.IsDisposed)
				{
					BeginInvoke(base.Close);
				}
			}
			catch (InvalidOperationException)
			{
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.DrawImageUnscaled(_desktop, 0, 0);
			using SolidBrush brush = new SolidBrush(Color.FromArgb(140, 0, 0, 0));
			using Region region = new Region(base.ClientRectangle);
			if (!_selection.IsEmpty)
			{
				region.Exclude(_selection);
			}
			e.Graphics.FillRegion(brush, region);
			if (!_selection.IsEmpty)
			{
				using Pen pen = new Pen(_accentColor, 2f);
				e.Graphics.DrawRectangle(pen, _selection);
			}
			Point point = PointToClient(Screen.FromPoint(System.Windows.Forms.Cursor.Position).Bounds.Location);
			using Font font = new Font("Microsoft YaHei UI", 12f);
			e.Graphics.DrawString(_instruction, font, Brushes.White, point.X + 24, point.Y + 24);
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				Close();
			}
			else if (e.Button == MouseButtons.Left)
			{
				_start = e.Location;
				base.Capture = true;
			}
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (_start.HasValue)
			{
				_selection = SelectionRectangle(_start.Value, e.Location, base.ClientRectangle);
			}
			Invalidate();
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left && _start.HasValue)
			{
				_selection = SelectionRectangle(_start.Value, e.Location, base.ClientRectangle);
				_start = null;
				base.Capture = false;
				if (_selection.Width < 16 || _selection.Height < 16)
				{
					_selection = Rectangle.Empty;
					Invalidate();
				}
				else
				{
					_crop = new ScreenRegionSelection(_desktop.Clone(_selection, PixelFormat.Format32bppArgb), new Rectangle(_desktopBounds.X + _selection.X, _desktopBounds.Y + _selection.Y, _selection.Width, _selection.Height));
					Close();
				}
			}
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				e.Handled = true;
				Close();
			}
			else
			{
				base.OnKeyDown(e);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_crop?.Dispose();
			}
			base.Dispose(disposing);
		}
	}

	[DllImport("user32.dll")]
	private static extern nint SetThreadDpiAwarenessContext(nint context);

	internal static Task<ScreenRegionSelection?> CaptureAsync(string instruction, CancellationToken cancellationToken, Color? accentColor = null)
	{
		TaskCompletionSource<ScreenRegionSelection?> completion = new TaskCompletionSource<ScreenRegionSelection>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread((ThreadStart)delegate
		{
			nint num = SetThreadDpiAwarenessContext(new IntPtr(-4));
			try
			{
				cancellationToken.ThrowIfCancellationRequested();
				Rectangle virtualScreen = SystemInformation.VirtualScreen;
				using Bitmap bitmap = new Bitmap(virtualScreen.Width, virtualScreen.Height, PixelFormat.Format32bppArgb);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.CopyFromScreen(virtualScreen.Location, Point.Empty, virtualScreen.Size, CopyPixelOperation.SourceCopy);
				}
				using SelectionOverlay selectionOverlay = new SelectionOverlay(bitmap, virtualScreen, instruction, cancellationToken, accentColor ?? Color.DeepSkyBlue);
				using (cancellationToken.Register(selectionOverlay.Cancel))
				{
					selectionOverlay.ShowDialog();
					ScreenRegionSelection screenRegionSelection = selectionOverlay.TakeSelection();
					if (cancellationToken.IsCancellationRequested)
					{
						screenRegionSelection?.Dispose();
						completion.TrySetCanceled(cancellationToken);
					}
					else if (!completion.TrySetResult(screenRegionSelection))
					{
						screenRegionSelection?.Dispose();
					}
				}
			}
			catch (OperationCanceledException)
			{
				completion.TrySetCanceled(cancellationToken);
			}
			catch (Exception exception)
			{
				completion.TrySetException(exception);
			}
			finally
			{
				if (num != 0)
				{
					SetThreadDpiAwarenessContext(num);
				}
			}
		});
		thread.IsBackground = true;
		thread.Name = "MiyousheQrScreenSelection";
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		return completion.Task;
	}

	internal static Rectangle SelectionRectangle(Point start, Point end, Rectangle bounds)
	{
		return Rectangle.Intersect(Rectangle.FromLTRB(Math.Min(start.X, end.X), Math.Min(start.Y, end.Y), Math.Max(start.X, end.X), Math.Max(start.Y, end.Y)), bounds);
	}

	internal static Bitmap CaptureRegion(Rectangle bounds)
	{
		nint num = SetThreadDpiAwarenessContext(new IntPtr(-4));
		Bitmap bitmap = null;
		try
		{
			if (bounds.Width < 16 || bounds.Height < 16 || !SystemInformation.VirtualScreen.Contains(bounds))
			{
				throw new MiyousheQrException("MiyousheQr_RegionUnavailable");
			}
			bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format32bppArgb);
			using Graphics graphics = Graphics.FromImage(bitmap);
			graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size, CopyPixelOperation.SourceCopy);
			return bitmap;
		}
		catch
		{
			bitmap?.Dispose();
			throw;
		}
		finally
		{
			if (num != 0)
			{
				SetThreadDpiAwarenessContext(num);
			}
		}
	}
}
