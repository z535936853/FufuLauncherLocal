namespace FufuLauncher.Services.MiHoYo.DailyNote;

public class DailyNoteCardData
{
	public int CurrentResin { get; set; }

	public int MaxResin { get; set; }

	public int FinishedTaskNum { get; set; }

	public int TotalTaskNum { get; set; }

	public int CurrentHomeCoin { get; set; }

	public int MaxHomeCoin { get; set; }

	public int CurrentExpeditionNum { get; set; }

	public int MaxExpeditionNum { get; set; }

	public bool IsTransformerObtained { get; set; }

	public string TransformerRecoveryTime { get; set; } = "";
}
