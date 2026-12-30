using System;
using System.Collections.Generic;
using System.Linq;
using FufuLauncher.Helpers;

namespace FufuLauncher.Models.GameServer;

public sealed class GameServerScheme : IEquatable<GameServerScheme>
{
	private static readonly GameServerScheme ServerChineseChannel00SubChannel00Compat = Chinese(ChannelType.Default, SubChannelType.Default, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel00SubChannel01Compat = Chinese(ChannelType.Default, SubChannelType.Official, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel01SubChannel00 = Chinese(ChannelType.Official, SubChannelType.Default);

	private static readonly GameServerScheme ServerChineseChannel01SubChannel01 = Chinese(ChannelType.Official, SubChannelType.Official);

	private static readonly GameServerScheme ServerChineseChannel01SubChannel02 = Chinese(ChannelType.Official, SubChannelType.NoTapTap);

	private static readonly GameServerScheme ServerChineseChannel01SubChannel03Compat = Chinese(ChannelType.Official, SubChannelType.Epic, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel01SubChannel06Compat = Chinese(ChannelType.Official, SubChannelType.Google, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel01SubChannel14Compat = Chinese(ChannelType.Official, (SubChannelType)14, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel02SubChannel01Compat = Chinese(ChannelType.MiHoYoSONY, SubChannelType.Official, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel14SubChannel00 = Bilibili(SubChannelType.Default);

	private static readonly GameServerScheme ServerChineseChannel14SubChannel01Compat = Bilibili(SubChannelType.Official, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel14SubChannel02Compat = Bilibili(SubChannelType.NoTapTap, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel14SubChannel06Compat = Bilibili(SubChannelType.Google, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel14SubChannel14Compat = Bilibili((SubChannelType)14, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerChineseChannel14SubChannel16Compat = Bilibili((SubChannelType)16, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerOverseaChannel00SubChannel00Compat = Oversea(ChannelType.Default, SubChannelType.Default, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerOverseaChannel01SubChannel00 = Oversea(ChannelType.Official, SubChannelType.Default);

	private static readonly GameServerScheme ServerOverseaChannel01SubChannel01 = Oversea(ChannelType.Official, SubChannelType.Official);

	private static readonly GameServerScheme ServerOverseaChannel01SubChannel02Compat = Oversea(ChannelType.Official, SubChannelType.NoTapTap, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerOverseaChannel01SubChannel03 = Oversea(ChannelType.Official, SubChannelType.Epic);

	private static readonly GameServerScheme ServerOverseaChannel01SubChannel06 = Oversea(ChannelType.Official, SubChannelType.Google);

	private static readonly GameServerScheme ServerOverseaChannel02SubChannel01Compat = Oversea(ChannelType.MiHoYoSONY, SubChannelType.Official, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerOverseaChannel14SubChannel00Compat = Oversea(ChannelType.Bili, SubChannelType.Default, isNotCompatOnly: false);

	private static readonly GameServerScheme ServerOverseaChannel14SubChannel14Compat = Oversea(ChannelType.Bili, (SubChannelType)14, isNotCompatOnly: false);

	public ChannelType Channel { get; }

	public SubChannelType SubChannel { get; }

	public bool IsOversea { get; }

	public string LauncherId { get; }

	public string GameId { get; }

	public string HypApi { get; }

	public string SophonApi { get; }

	public bool IsNotCompatOnly { get; }

	public string Cps
	{
		get
		{
			if (Channel != ChannelType.Bili)
			{
				return "mihoyo";
			}
			return "bilibili";
		}
	}

	public GameServerKind Kind
	{
		get
		{
			ChannelType channel = Channel;
			bool isOversea = IsOversea;
			if (channel == ChannelType.Bili)
			{
				if (!isOversea)
				{
					return GameServerKind.ChineseBilibili;
				}
			}
			else if (!isOversea)
			{
				return GameServerKind.ChineseOfficial;
			}
			return GameServerKind.Oversea;
		}
	}

	public string DisplayName
	{
		get
		{
			string value = Kind switch
			{
				GameServerKind.ChineseBilibili => "GameServer_SchemePrefixBilibili".GetLocalized(), 
				GameServerKind.ChineseOfficial => "GameServer_SchemePrefixOfficial".GetLocalized(), 
				_ => "GameServer_SchemePrefixOversea".GetLocalized(), 
			};
			return $"{value} | {Channel} | {SubChannel}";
		}
	}

	public static IReadOnlyList<GameServerScheme> Known { get; } = new global::_003C_003Ez__ReadOnlyArray<GameServerScheme>(new GameServerScheme[24]
	{
		ServerChineseChannel00SubChannel00Compat, ServerChineseChannel00SubChannel01Compat, ServerChineseChannel01SubChannel00, ServerChineseChannel01SubChannel01, ServerChineseChannel01SubChannel02, ServerChineseChannel01SubChannel03Compat, ServerChineseChannel01SubChannel06Compat, ServerChineseChannel01SubChannel14Compat, ServerChineseChannel02SubChannel01Compat, ServerChineseChannel14SubChannel00,
		ServerChineseChannel14SubChannel01Compat, ServerChineseChannel14SubChannel02Compat, ServerChineseChannel14SubChannel06Compat, ServerChineseChannel14SubChannel14Compat, ServerChineseChannel14SubChannel16Compat, ServerOverseaChannel00SubChannel00Compat, ServerOverseaChannel01SubChannel00, ServerOverseaChannel01SubChannel01, ServerOverseaChannel01SubChannel02Compat, ServerOverseaChannel01SubChannel03,
		ServerOverseaChannel01SubChannel06, ServerOverseaChannel02SubChannel01Compat, ServerOverseaChannel14SubChannel00Compat, ServerOverseaChannel14SubChannel14Compat
	});

	public static IReadOnlyList<GameServerScheme> Selectable { get; } = Known.Where((GameServerScheme scheme) => scheme.IsNotCompatOnly).ToList();

	public static IReadOnlyList<GameServerScheme> BetaValues { get; } = new global::_003C_003Ez__ReadOnlyArray<GameServerScheme>(new GameServerScheme[2] { ServerChineseChannel01SubChannel01, ServerOverseaChannel01SubChannel00 });

	public static GameServerScheme ChineseOfficialDefault => ServerChineseChannel01SubChannel00;

	public static GameServerScheme ChineseOfficialOfficial => ServerChineseChannel01SubChannel01;

	public static GameServerScheme ChineseOfficialNoTapTap => ServerChineseChannel01SubChannel02;

	public static GameServerScheme BilibiliDefault => ServerChineseChannel14SubChannel00;

	public static GameServerScheme OverseaOfficialDefault => ServerOverseaChannel01SubChannel00;

	public static GameServerScheme OverseaOfficialOfficial => ServerOverseaChannel01SubChannel01;

	public static GameServerScheme OverseaOfficialEpic => ServerOverseaChannel01SubChannel03;

	public static GameServerScheme OverseaOfficialGoogle => ServerOverseaChannel01SubChannel06;

	private GameServerScheme(ChannelType channel, SubChannelType subChannel, bool isOversea, string launcherId, string gameId, string hypApi, string sophonApi, bool isNotCompatOnly)
	{
		Channel = channel;
		SubChannel = subChannel;
		IsOversea = isOversea;
		LauncherId = launcherId;
		GameId = gameId;
		HypApi = hypApi;
		SophonApi = sophonApi;
		IsNotCompatOnly = isNotCompatOnly;
	}

	public bool Equals(GameServerScheme? other)
	{
		if (other != null && Channel == other.Channel && SubChannel == other.SubChannel)
		{
			return IsOversea == other.IsOversea;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is GameServerScheme other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Channel, SubChannel, IsOversea);
	}

	public override string ToString()
	{
		return DisplayName;
	}

	private static GameServerScheme Chinese(ChannelType channel, SubChannelType subChannel, bool isNotCompatOnly = true)
	{
		return new GameServerScheme(channel, subChannel, isOversea: false, "jGHBHlcOq1", "1Z8W5NHUQb", "https://hyp-api.mihoyo.com/hyp/hyp-connect/api", "https://downloader-api.mihoyo.com/downloader/sophon_chunk/api", isNotCompatOnly);
	}

	private static GameServerScheme Oversea(ChannelType channel, SubChannelType subChannel, bool isNotCompatOnly = true)
	{
		return new GameServerScheme(channel, subChannel, isOversea: true, "VYTpXlbWo8", "gopR6Cufr3", "https://sg-hyp-api.hoyoverse.com/hyp/hyp-connect/api", "https://sg-downloader-api.hoyoverse.com/downloader/sophon_chunk/api", isNotCompatOnly);
	}

	private static GameServerScheme Bilibili(SubChannelType subChannel, bool isNotCompatOnly = true)
	{
		return new GameServerScheme(ChannelType.Bili, subChannel, isOversea: false, "umfgRO5gh5", "T2S0Gz4Dr2", "https://hyp-api.mihoyo.com/hyp/hyp-connect/api", "https://downloader-api.mihoyo.com/downloader/sophon_chunk/api", isNotCompatOnly);
	}

	public static GameServerScheme FromPreset(string preset)
	{
		if (!(preset == "Bili"))
		{
			if (preset == "OS")
			{
				return OverseaOfficialDefault;
			}
			return ChineseOfficialOfficial;
		}
		return BilibiliDefault;
	}
}
