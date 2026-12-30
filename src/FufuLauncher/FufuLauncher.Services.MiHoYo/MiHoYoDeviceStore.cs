using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.Helpers;
using FufuLauncher.Models.MiHoYo.Identity;

namespace FufuLauncher.Services.MiHoYo;

public sealed class MiHoYoDeviceStore
{
	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private MiHoYoDeviceIdentity? _cached;

	private static int _writeSequence;

	public async Task<MiHoYoDeviceIdentity?> LoadAsync(CancellationToken token = default(CancellationToken))
	{
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await ReadCoreAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task SaveAsync(MiHoYoDeviceIdentity identity, CancellationToken token = default(CancellationToken))
	{
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			await WriteCoreAsync(identity, token).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<MiHoYoDeviceIdentity> GetOrCreateAsync(string? initialDeviceId = null, CancellationToken token = default(CancellationToken))
	{
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			MiHoYoDeviceIdentity miHoYoDeviceIdentity = await ReadCoreAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)miHoYoDeviceIdentity != null && miHoYoDeviceIdentity.IsUsable)
			{
				return miHoYoDeviceIdentity;
			}
			MiHoYoDeviceIdentity created = MiHoYoDeviceIdentity.CreateNew(initialDeviceId);
			await WriteCoreAsync(created, token).ConfigureAwait(continueOnCapturedContext: false);
			return created;
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<MiHoYoDeviceIdentity?> WithFingerprintAsync(string expectedDeviceId, string deviceFp, CancellationToken token = default(CancellationToken))
	{
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			MiHoYoDeviceIdentity miHoYoDeviceIdentity = await ReadCoreAsync(token).ConfigureAwait(continueOnCapturedContext: false);
			if ((object)miHoYoDeviceIdentity == null || !miHoYoDeviceIdentity.IsUsable || !string.Equals(miHoYoDeviceIdentity.DeviceId, expectedDeviceId, StringComparison.Ordinal))
			{
				return null;
			}
			MiHoYoDeviceIdentity updated = miHoYoDeviceIdentity with
			{
				DeviceFp = deviceFp,
				FingerprintUpdatedAt = DateTimeOffset.UtcNow
			};
			await WriteCoreAsync(updated, token).ConfigureAwait(continueOnCapturedContext: false);
			return updated;
		}
		finally
		{
			_gate.Release();
		}
	}

	public async Task<MiHoYoDeviceIdentity> ResetAsync(string? initialDeviceId = null, CancellationToken token = default(CancellationToken))
	{
		await _gate.WaitAsync(token).ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			MiHoYoDeviceIdentity created = MiHoYoDeviceIdentity.CreateNew(initialDeviceId);
			await WriteCoreAsync(created, token).ConfigureAwait(continueOnCapturedContext: false);
			return created;
		}
		finally
		{
			_gate.Release();
		}
	}

	private async Task<MiHoYoDeviceIdentity?> ReadCoreAsync(CancellationToken token)
	{
		if ((object)_cached != null)
		{
			return _cached;
		}
		string miHoYoDeviceFile = AppPaths.MiHoYoDeviceFile;
		if (!File.Exists(miHoYoDeviceFile))
		{
			return null;
		}
		try
		{
			MiHoYoDeviceIdentity miHoYoDeviceIdentity = JsonSerializer.Deserialize<MiHoYoDeviceIdentity>(await File.ReadAllTextAsync(miHoYoDeviceFile, token).ConfigureAwait(continueOnCapturedContext: false), JsonOptions);
			if ((object)miHoYoDeviceIdentity == null)
			{
				return null;
			}
			_cached = miHoYoDeviceIdentity;
			return miHoYoDeviceIdentity;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private async Task WriteCoreAsync(MiHoYoDeviceIdentity identity, CancellationToken token)
	{
		string path = AppPaths.MiHoYoDeviceFile;
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		string temporary = $"{path}.{Environment.ProcessId}.{Interlocked.Increment(ref _writeSequence)}.tmp";
		try
		{
			await File.WriteAllTextAsync(temporary, JsonSerializer.Serialize(identity, JsonOptions), token).ConfigureAwait(continueOnCapturedContext: false);
			File.Move(temporary, path, overwrite: true);
		}
		catch
		{
			TryDelete(temporary);
			throw;
		}
		_cached = identity;
	}

	private static void TryDelete(string path)
	{
		try
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
		}
	}
}
