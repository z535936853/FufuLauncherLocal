using System;
using System.Threading.Tasks;
using FufuLauncher.Models;

namespace FufuLauncher.Contracts.Services;

public interface IUnifiedCheckinService
{
	Task<UnifiedCheckinResult> ExecuteAllCheckinsAsync(IProgress<string>? progress = null);
}
