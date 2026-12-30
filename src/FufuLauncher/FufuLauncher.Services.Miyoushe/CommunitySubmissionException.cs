using System;
using FufuLauncher.Helpers;

namespace FufuLauncher.Services.Miyoushe;

public sealed class CommunitySubmissionException : Exception
{
	public CommunitySubmissionException(Exception inner)
		: base("Miyoushe_SubmissionUncertainIO".GetLocalized(), inner)
	{
	}
}
