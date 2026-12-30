using System.Collections.Generic;

namespace FufuLauncher.Models;

public class AccountCheckinDetail
{
	public string Nickname { get; set; } = "";

	public List<(string TypeName, bool? Success, string Message)> Items { get; set; } = new List<(string, bool?, string)>();
}
