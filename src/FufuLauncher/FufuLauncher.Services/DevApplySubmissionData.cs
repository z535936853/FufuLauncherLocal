using System.Text.Json.Serialization;

namespace FufuLauncher.Services;

public sealed class DevApplySubmissionData
{
	[JsonPropertyName("status")]
	public string Status { get; set; } = string.Empty;
}
