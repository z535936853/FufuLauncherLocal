using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FufuLauncher.Services;

internal static class ScreenQrChoiceService
{
	private sealed class ChoiceOverlay : Form
	{
		private readonly Bitmap _frame;

		private readonly IReadOnlyList<ScreenQrDetection> _codes;

		private ScreenQrDetection? _hovered;

		internal ScreenQrDetection? Selected { get; private set; }

		internal ChoiceOverlay(Bitmap frame, Rectangle bounds, IReadOnlyList<ScreenQrDetection> codes, CancellationToken token)
		{
			ChoiceOverlay choiceOverlay = this;
			_frame = frame;
			_codes = codes;
			base.AutoScaleMode = AutoScaleMode.None;
			base.FormBorderStyle = FormBorderStyle.None;
			base.StartPosition = FormStartPosition.Manual;
			base.Bounds = bounds;
			base.TopMost = true;
			base.ShowInTaskbar = false;
			base.KeyPreview = true;
			DoubleBuffered = true;
			base.Shown += delegate
			{
				if (token.IsCancellationRequested)
				{
					choiceOverlay.Close();
				}
				else
				{
					choiceOverlay.Activate();
				}
			};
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
			DrawChoices(e.Graphics, _frame, _codes, _hovered);
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			_hovered = HitTest(_codes, e.Location);
			Cursor = ((_hovered == null) ? Cursors.Default : Cursors.Hand);
			Invalidate();
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right)
			{
				Close();
			}
			else if (e.Button == MouseButtons.Left)
			{
				Selected = HitTest(_codes, e.Location);
				if (Selected != null)
				{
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
	}

	[DllImport("user32.dll")]
	private static extern nint SetThreadDpiAwarenessContext(nint context);

	internal static Task<ScreenQrDetection?> ChooseAsync(Bitmap frame, Rectangle screenBounds, IReadOnlyList<ScreenQrDetection> codes, CancellationToken token)
	{
		TaskCompletionSource<ScreenQrDetection?> completion = new TaskCompletionSource<ScreenQrDetection>(TaskCreationOptions.RunContinuationsAsynchronously);
		Thread thread = new Thread((ThreadStart)delegate
		{
			nint num = SetThreadDpiAwarenessContext(new IntPtr(-4));
			try
			{
				token.ThrowIfCancellationRequested();
				ScreenQrDetection selected;
				using (ChoiceOverlay choiceOverlay = new ChoiceOverlay(frame, screenBounds, codes, token))
				{
					using (token.Register(choiceOverlay.Cancel))
					{
						choiceOverlay.ShowDialog();
						token.ThrowIfCancellationRequested();
						selected = choiceOverlay.Selected;
					}
				}
				completion.TrySetResult(selected);
			}
			catch (OperationCanceledException)
			{
				completion.TrySetCanceled(token);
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
		thread.Name = "MiyousheQrChoice";
		thread.SetApartmentState(ApartmentState.STA);
		thread.Start();
		return completion.Task;
	}

	internal static ScreenQrDetection? HitTest(IReadOnlyList<ScreenQrDetection> codes, PointF point)
	{
		return codes.FirstOrDefault((ScreenQrDetection code) => code.Contains(point));
	}

	internal static void DrawChoices(Graphics graphics, Bitmap frame, IReadOnlyList<ScreenQrDetection> codes, ScreenQrDetection? hovered = null)
	{
		graphics.DrawImageUnscaled(frame, 0, 0);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		foreach (ScreenQrDetection code in codes)
		{
			if (code.Corners.Length < 3)
			{
				continue;
			}
			bool flag = (object)code == hovered;
			using SolidBrush brush = new SolidBrush(Color.FromArgb(flag ? 110 : 65, 144, 238, 144));
			using Pen pen = new Pen(Color.FromArgb(0, 180, 80), flag ? 3 : 2);
			graphics.FillPolygon(brush, code.Corners);
			graphics.DrawPolygon(pen, code.Corners);
		}
	}
}
