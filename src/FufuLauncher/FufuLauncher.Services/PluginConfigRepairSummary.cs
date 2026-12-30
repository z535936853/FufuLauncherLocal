namespace FufuLauncher.Services;

internal sealed class PluginConfigRepairSummary
{
	public int AddedSections { get; set; }

	public int RemovedSections { get; set; }

	public int AddedKeys { get; set; }

	public int RemovedKeys { get; set; }

	public bool HasChanges => AddedSections + RemovedSections + AddedKeys + RemovedKeys > 0;

	public int AddedTotal => AddedSections + AddedKeys;

	public int RemovedTotal => RemovedSections + RemovedKeys;
}
