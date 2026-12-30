using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FufuLauncher.Models.CycleChallenge.Dto;

public sealed class SpiralAbyssBattleDto
{
	[JsonPropertyName("index")]
	public int Index { get; set; }

	[JsonPropertyName("timestamp")]
	[JsonConverter(typeof(FlexibleStringConverter))]
	public string? Timestamp { get; set; }

	[JsonPropertyName("settle_date_time")]
	public JsonElement? SettleDateTime { get; set; }

	[JsonPropertyName("avatars")]
	public List<SpiralAbyssAvatarDto>? Avatars { get; set; }
}
