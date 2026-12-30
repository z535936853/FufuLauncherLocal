using System;
using System.Collections.Generic;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.CycleChallenge;

public sealed record HardChallengeDisplay
{
	public StygianDisplayState State { get; init; } = StygianDisplayState.NotParticipated;

	public string ErrorMessage { get; init; } = string.Empty;

	public string ScheduleName { get; init; } = string.Empty;

	public string PeriodText { get; init; } = string.Empty;

	public StygianMode Solo { get; init; } = StygianMode.CreateEmpty();

	public StygianMode Coop { get; init; } = StygianMode.CreateEmpty();

	public IReadOnlyList<StygianBling> Blings { get; init; } = Array.Empty<StygianBling>();

	public bool ShowContent => State == StygianDisplayState.Content;

	public bool HasState => State != StygianDisplayState.Content;

	public string StateTitle => State switch
	{
		StygianDisplayState.NotUnlocked => "CycleChallenge_NotUnlocked".GetLocalized(), 
		StygianDisplayState.NotParticipated => "CycleChallenge_NotParticipated".GetLocalized(), 
		StygianDisplayState.Error => "CycleChallenge_LoadFailed".GetLocalized(), 
		_ => string.Empty, 
	};

	public string StateDetail
	{
		get
		{
			if (State != StygianDisplayState.Error)
			{
				return string.Empty;
			}
			return ErrorMessage;
		}
	}

	public bool HasStateDetail => StateDetail.Length > 0;

	public bool HasPeriod => PeriodText.Length > 0;

	public bool HasScheduleName => ScheduleName.Length > 0;

	public bool HasCoopData => Coop.HasData;

	public bool HasBlings => Blings.Count > 0;

	public static HardChallengeDisplay CreateState(StygianDisplayState state, string? detail = null)
	{
		return new HardChallengeDisplay
		{
			State = state,
			ErrorMessage = (detail ?? string.Empty)
		};
	}

	public static HardChallengeDisplay CreateError(string message)
	{
		return CreateState(StygianDisplayState.Error, message);
	}
}
