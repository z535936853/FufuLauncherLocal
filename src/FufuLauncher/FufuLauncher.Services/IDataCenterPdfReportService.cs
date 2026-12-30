using System.Threading;
using System.Threading.Tasks;

namespace FufuLauncher.Services;

public interface IDataCenterPdfReportService
{
	Task GenerateAsync(DataCenterReportSnapshot snapshot, string path, CancellationToken cancellationToken = default(CancellationToken));
}
