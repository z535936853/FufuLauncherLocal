using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FufuLauncher.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FufuLauncher.Services;

public sealed class DataCenterPdfReportService : IDataCenterPdfReportService
{
	private const string Navy = "172033";

	private const string Ink = "1D2638";

	private const string Accent = "4F8CFF";

	private const string Pale = "F2F6FC";

	private const string Muted = "64748B";

	private const string Positive = "168A52";

	private const string Negative = "C53E4D";

	private static readonly HttpClient ImageClient = new HttpClient
	{
		Timeout = TimeSpan.FromSeconds(8.0)
	};

	public async Task GenerateAsync(DataCenterReportSnapshot snapshot, string path, CancellationToken cancellationToken = default(CancellationToken))
	{
		ConcurrentDictionary<string, byte[]> images = await DownloadImagesAsync(snapshot, cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		await Task.Run(delegate
		{
			Document.Create(delegate(IDocumentContainer document)
			{
				document.Page(delegate(PageDescriptor page)
				{
					ComposeCover(page, snapshot, images);
				});
				document.Page(delegate(PageDescriptor page)
				{
					ComposeOverview(page, snapshot, images);
				});
				document.Page(delegate(PageDescriptor page)
				{
					ComposeCharacters(page, snapshot, images);
				});
				document.Page(delegate(PageDescriptor page)
				{
					ComposeAbyss(page, snapshot.Spiral, "Spiral Abyss", images);
				});
				document.Page(delegate(PageDescriptor page)
				{
					ComposeAbyss(page, snapshot.Stygian, "Stygian Onslaught", images);
				});
				document.Page(delegate(PageDescriptor page)
				{
					ComposeWishes(page, snapshot, images);
				});
				document.Page(delegate(PageDescriptor page)
				{
					ComposeMethodology(page, snapshot);
				});
			}).GeneratePdf(path);
		}, cancellationToken);
	}

	private static async Task<ConcurrentDictionary<string, byte[]>> DownloadImagesAsync(DataCenterReportSnapshot snapshot, CancellationToken cancellationToken)
	{
		Uri result2;
		string[] source = (from url in (from x in snapshot.Characters.OrderByDescending((DcCharacterCard x) => x.MetaScore).Take(8)
				select x.Avatar).Concat<string>(from x in snapshot.ActiveBanners.Take(4)
				select x.Avatar).Concat<string>(from x in snapshot.CharacterBanners.Take(6)
				select x.Avatar)
			where Uri.TryCreate(url, UriKind.Absolute, out result2)
			select url).Distinct<string>(StringComparer.OrdinalIgnoreCase).ToArray();
		ConcurrentDictionary<string, byte[]> result = new ConcurrentDictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
		await Parallel.ForEachAsync(source, new ParallelOptions
		{
			MaxDegreeOfParallelism = 4,
			CancellationToken = cancellationToken
		}, async delegate(string url, CancellationToken token)
		{
			try
			{
				byte[] array = await ImageClient.GetByteArrayAsync(url, token);
				if (array.Length != 0)
				{
					result[url] = array;
				}
			}
			catch (Exception)
			{
			}
		});
		return result;
	}

	private static void ComposeCover(PageDescriptor page, DataCenterReportSnapshot report, IReadOnlyDictionary<string, byte[]> images)
	{
		page.Size(PageSizes.A4);
		page.Margin(32f);
		page.DefaultTextStyle((TextStyle x) => x.FontSize(9f).FontColor("1D2638").FontFamily("Segoe UI"));
		page.Header().ShowOnce().Height(156f)
			.Background("172033")
			.Padding(28f)
			.Column(delegate(ColumnDescriptor column)
			{
				column.Spacing(6f);
				column.Item().Text("FufuLauncher").FontColor(Colors.White)
					.FontSize(14f)
					.SemiBold()
					.LetterSpacing(1.5f);
				column.Item().Text("DATA CENTER").FontColor(Colors.White)
					.FontSize(31f)
					.Bold();
				column.Item().Text("COMPREHENSIVE ANALYSIS REPORT").FontColor("B8D4FF")
					.FontSize(10f)
					.SemiBold()
					.LetterSpacing(1.2f);
			});
		page.Content().PaddingTop(30f).Column(delegate(ColumnDescriptor column)
		{
			column.Spacing(18f);
			column.Item().Text("Server-wide statistics, translated into practical decisions.").FontColor("1D2638")
				.FontSize(21f)
				.SemiBold();
			column.Item().Text("This report brings together character training, endgame performance, banner history and rerun timing into one professional, printable snapshot.").FontColor("64748B")
				.FontSize(11f)
				.LineHeight(1.45f);
			column.Item().Element(delegate(IContainer c)
			{
				ComposeKpis(c, report.OverviewKpis);
			}, "c => ComposeKpis(c, report.OverviewKpis)", "ComposeCover", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 143);
			column.Item().PaddingTop(8f).Border(1f)
				.BorderColor("D7E1F0")
				.Background("F2F6FC")
				.Padding(16f)
				.Column(delegate(ColumnDescriptor meta)
				{
					meta.Spacing(5f);
					meta.Item().Text("REPORT METADATA").FontSize(9f)
						.FontColor("4F8CFF")
						.SemiBold()
						.LetterSpacing(1f);
					meta.Item().Text($"Exported: {report.ExportedAt.LocalDateTime:yyyy-MM-dd HH:mm}  ·  FufuLauncher {report.AppVersion}").FontSize(10f)
						.FontColor("1D2638");
					meta.Item().Text("Data snapshot: " + EmptyAsDash(report.Status)).FontSize(10f)
						.FontColor("1D2638");
					meta.Item().Text("Attribution: " + EmptyAsDash(report.DataSource)).FontSize(9f)
						.FontColor("64748B");
				});
			column.Item().PaddingTop(6f).Text("Contents")
				.FontSize(16f)
				.Bold()
				.FontColor("1D2638");
			column.Item().Text("01  Executive overview    02  Character intelligence    03  Spiral Abyss    04  Stygian Onslaught    05  Banners & reruns    06  Methodology").FontSize(10f)
				.FontColor("64748B")
				.LineHeight(1.45f);
		});
		page.Footer().ShowOnce().AlignCenter()
			.Text("FufuLauncher · Data Center Analysis")
			.FontSize(9f)
			.FontColor("8EA4C5");
	}

	private static void ComposeOverview(PageDescriptor page, DataCenterReportSnapshot report, IReadOnlyDictionary<string, byte[]> images)
	{
		ConfigurePage(page, report);
		page.Content().Column(delegate(ColumnDescriptor column)
		{
			SectionTitle(column, "Executive overview", "A concise view of the current environment and highest-impact decisions.");
			column.Item().Element(delegate(IContainer c)
			{
				ComposeKpis(c, report.OverviewKpis);
			}, "c => ComposeKpis(c, report.OverviewKpis)", "ComposeOverview", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 172);
			if (report.Insights.Count > 0)
			{
				column.Item().PaddingTop(14f).Text("Analyst takeaways")
					.FontSize(15f)
					.Bold()
					.FontColor("1D2638");
				column.Item().PaddingTop(6f).Column(delegate(ColumnDescriptor insights)
				{
					insights.Spacing(7f);
					foreach (DcInsight insight in report.Insights.Take(7))
					{
						insights.Item().BorderLeft(3f).BorderColor(TagColor(insight.ColorTag))
							.PaddingLeft(10f)
							.Column(delegate(ColumnDescriptor item)
							{
								item.Item().Text(insight.Title).SemiBold()
									.FontSize(10f)
									.FontColor("1D2638");
								item.Item().Text(insight.Body).FontSize(9f)
									.FontColor("64748B")
									.LineHeight(1.25f);
							});
					}
				});
			}
			column.Item().PaddingTop(14f).Row(delegate(RowDescriptor row)
			{
				row.RelativeItem().Element(delegate(IContainer c)
				{
					ComposeRankTable(c, "Top tier this period", report.TopTier.Take(12).ToList(), showTime: false);
				}, "c =>\n                    ComposeRankTable(c, \"Top tier this period\", report.TopTier.Take(12).ToList(), false)", "ComposeOverview", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 191);
				row.ConstantItem(14f);
				row.RelativeItem().Element(delegate(IContainer c)
				{
					ComposeCountBars(c, "Worth pulling for", report.ValuePicks.Take(8).ToList());
				}, "c =>\n                    ComposeCountBars(c, \"Worth pulling for\", report.ValuePicks.Take(8).ToList())", "ComposeOverview", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 194);
			});
			if (report.Risers.Count > 0 || report.Fallers.Count > 0)
			{
				column.Item().PaddingTop(14f).Row(delegate(RowDescriptor row)
				{
					row.RelativeItem().Element(delegate(IContainer c)
					{
						ComposeMovers(c, "Rising usage", report.Risers);
					}, "c => ComposeMovers(c, \"Rising usage\", report.Risers)", "ComposeOverview", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 201);
					row.ConstantItem(14f);
					row.RelativeItem().Element(delegate(IContainer c)
					{
						ComposeMovers(c, "Falling usage", report.Fallers);
					}, "c => ComposeMovers(c, \"Falling usage\", report.Fallers)", "ComposeOverview", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 203);
				});
			}
		});
	}

	private static void ComposeCharacters(PageDescriptor page, DataCenterReportSnapshot report, IReadOnlyDictionary<string, byte[]> images)
	{
		ConfigurePage(page, report);
		page.Content().Column(delegate(ColumnDescriptor column)
		{
			SectionTitle(column, "Character intelligence", $"{report.Characters.Count} tracked characters · latest-period meta score combines Abyss, Stygian, ownership and field share.");
			List<DcCharacterCard> highlights = report.Characters.OrderByDescending((DcCharacterCard c) => c.MetaScore).Take(6).ToList();
			if (highlights.Count > 0)
			{
				column.Item().Text("High-impact profiles").FontSize(15f)
					.Bold()
					.FontColor("1D2638");
				column.Item().PaddingTop(6f).Grid(delegate(GridDescriptor grid)
				{
					grid.Columns(2);
					foreach (DcCharacterCard character in highlights)
					{
						grid.Item().Padding(3f).Border(1f)
							.BorderColor("DCE5F2")
							.Padding(9f)
							.Row(delegate(RowDescriptor row)
							{
								row.ConstantItem(42f).Element(delegate(IContainer c)
								{
									Avatar(c, character.Avatar, character.Name, images);
								}, "c => Avatar(c, character.Avatar, character.Name, images)", "ComposeCharacters", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 228);
								row.ConstantItem(8f);
								row.RelativeItem().Column(delegate(ColumnDescriptor body)
								{
									body.Item().Text(character.Name + "  ·  " + character.TierText).SemiBold()
										.FontSize(10f)
										.FontColor("1D2638");
									body.Item().Text($"Meta {character.MetaScoreText}  |  Abyss {character.AbyssRateText}  |  Stygian {character.StygianRateText}").FontSize(8f)
										.FontColor("64748B");
									body.Item().Text("Build: " + JoinRates(character.TopWeapons)).FontSize(8f)
										.FontColor("64748B");
									if (character.HasHeadline)
									{
										body.Item().Text(character.HeadlineText).FontSize(8f)
											.FontColor(TagColor(character.HeadlineTag));
									}
								});
							});
					}
				});
			}
			column.Item().PaddingTop(14f).Element(delegate(IContainer c)
			{
				ComposeCharacterTable(c, report.Characters.OrderByDescending((DcCharacterCard x) => x.MetaScore).ToList());
			}, "c =>\n                ComposeCharacterTable(c, report.Characters.OrderByDescending(x => x.MetaScore).ToList())", "ComposeCharacters", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 248);
		});
	}

	private static void ComposeAbyss(PageDescriptor page, DataCenterAbyssSnapshot board, string fallbackTitle, IReadOnlyDictionary<string, byte[]> images)
	{
		ConfigurePage(page, null);
		page.Content().Column(delegate(ColumnDescriptor column)
		{
			string title = (string.IsNullOrWhiteSpace(board.Title) ? fallbackTitle : board.Title);
			SectionTitle(column, title, "Selected period: " + EmptyAsDash(board.Version) + " · " + EmptyAsDash(board.Tips));
			column.Item().Element(delegate(IContainer c)
			{
				ComposeKpis(c, board.Kpis);
			}, "c => ComposeKpis(c, board.Kpis)", "ComposeAbyss", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 261);
			if (board.RestartDistribution.Count > 0)
			{
				column.Item().PaddingTop(12f).Element(delegate(IContainer c)
				{
					ComposeBars(c, "Retry count distribution", board.RestartDistribution.Take(8).ToList());
				}, "c =>\n                    ComposeBars(c, \"Retry count distribution\", board.RestartDistribution.Take(8).ToList())", "ComposeAbyss", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 264);
			}
			column.Item().PaddingTop(12f).Row(delegate(RowDescriptor row)
			{
				row.RelativeItem().Element(delegate(IContainer c)
				{
					ComposeTierGroups(c, "Tier landscape", board.Tiers);
				}, "c => ComposeTierGroups(c, \"Tier landscape\", board.Tiers)", "ComposeAbyss", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 270);
				row.ConstantItem(14f);
				row.RelativeItem().Element(delegate(IContainer c)
				{
					ComposeMovers(c, "Usage movement", board.Risers.Concat(board.Fallers).Take(8).ToList());
				}, "c =>\n                    ComposeMovers(c, \"Usage movement\", board.Risers.Concat(board.Fallers).Take(8).ToList())", "ComposeAbyss", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 272);
			});
			column.Item().PaddingTop(12f).Element(delegate(IContainer c)
			{
				ComposeRankTable(c, "Character rankings", board.Ranks, board.ShowClearTime);
			}, "c =>\n                ComposeRankTable(c, \"Character rankings\", board.Ranks, board.ShowClearTime)", "ComposeAbyss", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 275);
			if (board.Teams.Count > 0)
			{
				column.Item().PaddingTop(12f).Element(delegate(IContainer c)
				{
					ComposeTeamTable(c, "Popular team compositions", board.Teams, board.ShowClearTime);
				}, "c =>\n                    ComposeTeamTable(c, \"Popular team compositions\", board.Teams, board.ShowClearTime)", "ComposeAbyss", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 279);
			}
		});
	}

	private static void ComposeWishes(PageDescriptor page, DataCenterReportSnapshot report, IReadOnlyDictionary<string, byte[]> images)
	{
		ConfigurePage(page, report);
		page.Content().Column(delegate(ColumnDescriptor column)
		{
			SectionTitle(column, "Banner & rerun intelligence", "Live availability, historical banner appearances and interval-based rerun forecasts.");
			if (report.ActiveBanners.Count > 0)
			{
				column.Item().Text("Available now / upcoming").FontSize(15f)
					.Bold()
					.FontColor("1D2638");
				column.Item().PaddingTop(6f).Row(delegate(RowDescriptor row)
				{
					foreach (DcWishBanner banner in report.ActiveBanners.Take(4))
					{
						row.RelativeItem().Padding(3f).Border(1f)
							.BorderColor("DCE5F2")
							.Padding(7f)
							.Column(delegate(ColumnDescriptor card)
							{
								card.Item().Height(48f).Element(delegate(IContainer c)
								{
									BannerImage(c, banner.Avatar, images);
								}, "c => BannerImage(c, banner.Avatar, images)", "ComposeWishes", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 302);
								card.Item().PaddingTop(5f).Text(banner.Version)
									.SemiBold()
									.FontSize(9f)
									.FontColor("1D2638");
								card.Item().Text(banner.StatusText + " · " + banner.RelativeText).FontSize(8f)
									.FontColor(TagColor(banner.StatusTag));
								card.Item().Text(string.Join(" · ", banner.Star5.Select((DcNamedIcon x) => x.Name))).FontSize(8f)
									.FontColor("64748B");
							});
					}
				});
			}
			column.Item().PaddingTop(12f).Row(delegate(RowDescriptor row)
			{
				row.RelativeItem().Element(delegate(IContainer c)
				{
					ComposeCountBars(c, "Most reruns", report.TopReruns);
				}, "c => ComposeCountBars(c, \"Most reruns\", report.TopReruns)", "ComposeWishes", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 315);
				row.ConstantItem(14f);
				row.RelativeItem().Element(delegate(IContainer c)
				{
					ComposeCountBars(c, "Frequent 4-star features", report.TopCompanions);
				}, "c => ComposeCountBars(c, \"Frequent 4-star features\", report.TopCompanions)", "ComposeWishes", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 317);
			});
			column.Item().PaddingTop(12f).Element(delegate(IContainer c)
			{
				ComposeRerunTable(c, "Rerun watch", (from x in report.RerunGroups.SelectMany((IReadOnlyList<DcRerunCard> x) => x)
					orderby x.SortUrgency descending
					select x).ToList());
			}, "c => ComposeRerunTable(c, \"Rerun watch\",\n                report.RerunGroups.SelectMany(x => x).OrderByDescending(x => x.SortUrgency).ToList())", "ComposeWishes", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 319);
			column.Item().PaddingTop(12f).Element(delegate(IContainer c)
			{
				ComposeBannerTable(c, "Character banner history", report.CharacterBanners);
			}, "c =>\n                ComposeBannerTable(c, \"Character banner history\", report.CharacterBanners)", "ComposeWishes", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 321);
			if (report.WeaponBanners.Count > 0)
			{
				column.Item().PaddingTop(12f).Element(delegate(IContainer c)
				{
					ComposeBannerTable(c, "Weapon banner history", report.WeaponBanners);
				}, "c => ComposeBannerTable(c, \"Weapon banner history\", report.WeaponBanners)", "ComposeWishes", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 325);
			}
		});
	}

	private static void ComposeMethodology(PageDescriptor page, DataCenterReportSnapshot report)
	{
		ConfigurePage(page, report);
		page.Content().Column(delegate(ColumnDescriptor column)
		{
			SectionTitle(column, "Methodology & source notes", "How to read this report responsibly.");
			(string, string)[] array = new(string, string)[7]
			{
				("Data source", EmptyAsDash(report.DataSource)),
				("Snapshot time", report.ExportedAt.LocalDateTime.ToString("yyyy-MM-dd HH:mm")),
				("Coverage", "Character training averages, Spiral Abyss and Stygian performance, wish history and rerun intervals were combined where available."),
				("Meta score", "The character meta score weighs Abyss pick rate (40%), Stygian pick rate (25%), ownership-adjusted field share (20%), and ownership (15%). It is a descriptive popularity/performance signal, not a guarantee of individual account results."),
				("Period handling", "Character scores use the latest available endgame data. Abyss and Stygian chapters use the periods selected in the Data Center at export time."),
				("Images", "Avatar and banner artwork are included when the public source was reachable during report creation. An unavailable image does not change the numerical analysis."),
				("Disclaimer", "These are community-provided aggregate statistics. Game balance, banners and datasets can change without notice; treat advice as analytical context rather than official information.")
			};
			for (int i = 0; i < array.Length; i++)
			{
				var (label, body) = array[i];
				column.Item().PaddingBottom(10f).BorderLeft(3f)
					.BorderColor("4F8CFF")
					.PaddingLeft(12f)
					.Column(delegate(ColumnDescriptor item)
					{
						item.Item().Text(label).SemiBold()
							.FontSize(11f)
							.FontColor("1D2638");
						item.Item().Text(body).FontSize(9f)
							.FontColor("64748B")
							.LineHeight(1.35f);
					});
			}
			column.Item().PaddingTop(20f).AlignCenter()
				.Text("Prepared by FufuLauncher · Data Center")
				.FontSize(11f)
				.SemiBold()
				.FontColor("172033");
		});
	}

	private static void ConfigurePage(PageDescriptor page, DataCenterReportSnapshot? report)
	{
		page.Size(PageSizes.A4);
		page.Margin(32f);
		page.DefaultTextStyle((TextStyle x) => x.FontSize(9f).FontColor("1D2638").FontFamily("Segoe UI"));
		page.Header().Element(delegate(IContainer c)
		{
			Header(c);
		}, "c => Header(c)", "ConfigurePage", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 369);
		page.Footer().Element(delegate(IContainer c)
		{
			Footer(c, report);
		}, "c => Footer(c, report)", "ConfigurePage", "/_/src/FufuLauncher/Services/App/DataCenterPdfReportService.cs", 370);
	}

	private static void Header(IContainer container)
	{
		container.PaddingBottom(10f).BorderBottom(1f).BorderColor("DCE5F2")
			.Row(delegate(RowDescriptor row)
			{
				row.RelativeItem().Text("FufuLauncher · DATA CENTER").FontSize(9f)
					.SemiBold()
					.FontColor("172033")
					.LetterSpacing(0.8f);
				row.RelativeItem().AlignRight().Text("COMPREHENSIVE ANALYSIS REPORT")
					.FontSize(8f)
					.FontColor("64748B")
					.LetterSpacing(0.7f);
			});
	}

	private static void Footer(IContainer container, DataCenterReportSnapshot? report)
	{
		container.PaddingTop(8f).BorderTop(1f).BorderColor("DCE5F2")
			.AlignCenter()
			.Text(delegate(TextDescriptor text)
			{
				text.Span((report == null) ? "FufuLauncher" : $"FufuLauncher · {report.ExportedAt:yyyy-MM-dd} · ").FontSize(8f).FontColor("64748B");
				text.Span("Page ").FontSize(8f).FontColor("64748B");
				text.CurrentPageNumber().FontSize(8f).FontColor("64748B");
				text.Span(" / ").FontSize(8f).FontColor("64748B");
				text.TotalPages().FontSize(8f).FontColor("64748B");
			});
	}

	private static void SectionTitle(ColumnDescriptor column, string title, string subtitle)
	{
		column.Item().Text(title).FontSize(22f)
			.Bold()
			.FontColor("172033");
		column.Item().PaddingTop(3f).Text(subtitle)
			.FontSize(9f)
			.FontColor("64748B")
			.LineHeight(1.3f);
		column.Item().PaddingTop(12f).Height(3f)
			.Background("4F8CFF");
		column.Item().PaddingBottom(10f);
	}

	private static void ComposeKpis(IContainer container, IReadOnlyList<DcKpiTile> kpis)
	{
		container.Grid(delegate(GridDescriptor grid)
		{
			grid.Columns(Math.Min(Math.Max(kpis.Count, 1), 3));
			foreach (DcKpiTile kpi in kpis)
			{
				grid.Item().Padding(3f).Border(1f)
					.BorderColor("DCE5F2")
					.Background("F2F6FC")
					.Padding(10f)
					.Column(delegate(ColumnDescriptor card)
					{
						card.Item().Text(kpi.Title).FontSize(8f)
							.FontColor("64748B");
						card.Item().Text(kpi.Value).FontSize(17f)
							.Bold()
							.FontColor(TagColor(kpi.ColorTag));
						if (kpi.HasCaption)
						{
							card.Item().Text(kpi.Caption).FontSize(7f)
								.FontColor("64748B");
						}
					});
			}
		});
	}

	private static void ComposeRankTable(IContainer container, string title, IReadOnlyList<DcRankRow> ranks, bool showTime)
	{
		container.Column(delegate(ColumnDescriptor column)
		{
			TableTitle(column.Item(), title, ranks.Count);
			column.Item().Table(delegate(TableDescriptor table)
			{
				table.ColumnsDefinition(delegate(TableColumnsDefinitionDescriptor columns)
				{
					columns.ConstantColumn(22f);
					columns.RelativeColumn(2.6f);
					columns.RelativeColumn();
					columns.RelativeColumn();
					columns.RelativeColumn();
					if (showTime)
					{
						columns.RelativeColumn();
					}
					columns.RelativeColumn();
				});
				HeaderCell(table, "#");
				HeaderCell(table, "Character");
				HeaderCell(table, "Use");
				HeaderCell(table, "Own");
				HeaderCell(table, "Tier");
				if (showTime)
				{
					HeaderCell(table, "Time");
				}
				HeaderCell(table, "Δ");
				foreach (DcRankRow rank in ranks)
				{
					Cell(table, rank.PositionText);
					Cell(table, rank.Name);
					Cell(table, rank.UseRateText);
					Cell(table, rank.OwnRateText);
					Cell(table, rank.TierText);
					if (showTime)
					{
						Cell(table, rank.ClearTimeText);
					}
					Cell(table, rank.ChangeText, TagColor(rank.ChangeTag));
				}
			});
		});
	}

	private static void ComposeCharacterTable(IContainer container, IReadOnlyList<DcCharacterCard> characters)
	{
		container.Column(delegate(ColumnDescriptor column)
		{
			TableTitle(column.Item(), "Complete character roster", characters.Count);
			column.Item().Table(delegate(TableDescriptor table)
			{
				table.ColumnsDefinition(delegate(TableColumnsDefinitionDescriptor columns)
				{
					columns.ConstantColumn(22f);
					columns.RelativeColumn(2.2f);
					columns.RelativeColumn();
					columns.RelativeColumn();
					columns.RelativeColumn();
					columns.RelativeColumn(1.4f);
					columns.RelativeColumn(2.1f);
				});
				HeaderCell(table, "#");
				HeaderCell(table, "Character");
				HeaderCell(table, "Meta");
				HeaderCell(table, "Abyss");
				HeaderCell(table, "Own");
				HeaderCell(table, "Tier");
				HeaderCell(table, "Recommended weapon");
				int num = 0;
				foreach (DcCharacterCard character in characters)
				{
					num++;
					Cell(table, num.ToString());
					Cell(table, character.Name);
					Cell(table, character.MetaScoreText, TagColor(character.TierTag));
					Cell(table, character.AbyssRateText);
					Cell(table, character.OwnRateText);
					Cell(table, character.TierText);
					Cell(table, JoinRates(character.TopWeapons));
				}
			});
		});
	}

	private static void ComposeTeamTable(IContainer container, string title, IReadOnlyList<DcTeamCard> teams, bool showTime)
	{
		container.Column(delegate(ColumnDescriptor column)
		{
			TableTitle(column.Item(), title, teams.Count);
			column.Item().Table(delegate(TableDescriptor table)
			{
				table.ColumnsDefinition(delegate(TableColumnsDefinitionDescriptor columns)
				{
					columns.ConstantColumn(24f);
					columns.RelativeColumn(3f);
					columns.RelativeColumn();
					columns.RelativeColumn();
					columns.RelativeColumn();
					if (showTime)
					{
						columns.RelativeColumn();
					}
				});
				HeaderCell(table, "#");
				HeaderCell(table, "Team");
				HeaderCell(table, "Use");
				HeaderCell(table, "Buildable");
				HeaderCell(table, "Attendance");
				if (showTime)
				{
					HeaderCell(table, "Time");
				}
				foreach (DcTeamCard team in teams)
				{
					Cell(table, team.PositionText);
					Cell(table, team.TeamNames);
					Cell(table, team.UseRateText);
					Cell(table, team.HasRateText);
					Cell(table, team.AttendRateText);
					if (showTime)
					{
						Cell(table, team.ClearTimeText);
					}
				}
			});
		});
	}

	private static void ComposeRerunTable(IContainer container, string title, IReadOnlyList<DcRerunCard> cards)
	{
		container.Column(delegate(ColumnDescriptor column)
		{
			TableTitle(column.Item(), title, cards.Count);
			column.Item().Table(delegate(TableDescriptor table)
			{
				table.ColumnsDefinition(delegate(TableColumnsDefinitionDescriptor columns)
				{
					columns.RelativeColumn(2.3f);
					columns.RelativeColumn();
					columns.RelativeColumn();
					columns.RelativeColumn(1.2f);
					columns.RelativeColumn(2.2f);
				});
				HeaderCell(table, "Item");
				HeaderCell(table, "Days waiting");
				HeaderCell(table, "Average");
				HeaderCell(table, "Status");
				HeaderCell(table, "Forecast");
				foreach (DcRerunCard card in cards)
				{
					Cell(table, card.Name);
					Cell(table, card.DaysText);
					Cell(table, card.AvgDaysText);
					Cell(table, card.UrgencyText, TagColor(card.UrgencyTag));
					Cell(table, card.ForecastText);
				}
			});
		});
	}

	private static void ComposeBannerTable(IContainer container, string title, IReadOnlyList<DcWishBanner> banners)
	{
		container.Column(delegate(ColumnDescriptor column)
		{
			TableTitle(column.Item(), title, banners.Count);
			column.Item().Table(delegate(TableDescriptor table)
			{
				table.ColumnsDefinition(delegate(TableColumnsDefinitionDescriptor columns)
				{
					columns.RelativeColumn();
					columns.RelativeColumn(2f);
					columns.RelativeColumn(2.6f);
					columns.RelativeColumn(2.6f);
				});
				HeaderCell(table, "Version");
				HeaderCell(table, "Schedule");
				HeaderCell(table, "5-star features");
				HeaderCell(table, "4-star features");
				foreach (DcWishBanner banner in banners)
				{
					Cell(table, banner.Version);
					Cell(table, banner.TimeText);
					Cell(table, string.Join(" · ", banner.Star5.Select((DcNamedIcon x) => x.Name)));
					Cell(table, string.Join(" · ", banner.Star4.Select((DcNamedIcon x) => x.Name)));
				}
			});
		});
	}

	private static void ComposeMovers(IContainer container, string title, IReadOnlyList<DcMoverRow> movers)
	{
		container.Border(1f).BorderColor("DCE5F2").Padding(9f)
			.Column(delegate(ColumnDescriptor column)
			{
				column.Item().Text(title).FontSize(11f)
					.SemiBold()
					.FontColor("1D2638");
				if (movers.Count == 0)
				{
					column.Item().PaddingTop(5f).Text("No comparable movement data available.")
						.FontSize(8f)
						.FontColor("64748B");
				}
				foreach (DcMoverRow item in movers.Take(8))
				{
					column.Item().PaddingTop(5f).Row(delegate(RowDescriptor row)
					{
						row.RelativeItem().Text(item.Name).FontSize(8f)
							.FontColor("1D2638");
						row.RelativeItem().AlignRight().Text($"{item.PreviousText} → {item.CurrentText}  {item.ChangeText}")
							.FontSize(8f)
							.FontColor(TagColor(item.ChangeTag));
					});
				}
			});
	}

	private static void ComposeCountBars(IContainer container, string title, IReadOnlyList<DcCountRow> rows)
	{
		container.Border(1f).BorderColor("DCE5F2").Padding(9f)
			.Column(delegate(ColumnDescriptor column)
			{
				column.Item().Text(title).FontSize(11f)
					.SemiBold()
					.FontColor("1D2638");
				foreach (DcCountRow row in rows.Take(10))
				{
					column.Item().PaddingTop(6f).Text($"{row.PositionText}. {row.Name}  ·  {row.CountText}")
						.FontSize(8f)
						.FontColor("1D2638");
					column.Item().Height(4f).Background("DFE8F5")
						.Row(delegate(RowDescriptor bar)
						{
							double num = Math.Clamp(row.Ratio, 0.0, 100.0);
							if (num > 0.0)
							{
								bar.RelativeItem((float)num).Background("4F8CFF");
							}
							if (num < 100.0)
							{
								bar.RelativeItem((float)(100.0 - num));
							}
						});
					if (!string.IsNullOrEmpty(row.DetailText))
					{
						column.Item().Text(row.DetailText).FontSize(7f)
							.FontColor("64748B");
					}
				}
			});
	}

	private static void ComposeBars(IContainer container, string title, IReadOnlyList<DcBar> bars)
	{
		container.Border(1f).BorderColor("DCE5F2").Padding(9f)
			.Column(delegate(ColumnDescriptor column)
			{
				column.Item().Text(title).FontSize(11f)
					.SemiBold()
					.FontColor("1D2638");
				foreach (DcBar bar in bars)
				{
					column.Item().PaddingTop(5f).Row(delegate(RowDescriptor row)
					{
						row.ConstantItem(90f).Text(bar.Label).FontSize(8f)
							.FontColor("64748B");
						row.RelativeItem().Height(9f).Background("DFE8F5")
							.Row(delegate(RowDescriptor fill)
							{
								double num = Math.Clamp(bar.Value, 0.0, 100.0);
								if (num > 0.0)
								{
									fill.RelativeItem((float)num).Background(TagColor(bar.ColorTag));
								}
								if (num < 100.0)
								{
									fill.RelativeItem((float)(100.0 - num));
								}
							});
						row.ConstantItem(36f).AlignRight().Text(bar.ValueText)
							.FontSize(8f)
							.FontColor("1D2638");
					});
				}
			});
	}

	private static void ComposeTierGroups(IContainer container, string title, IReadOnlyList<DcTierGroup> groups)
	{
		container.Border(1f).BorderColor("DCE5F2").Padding(9f)
			.Column(delegate(ColumnDescriptor column)
			{
				column.Item().Text(title).FontSize(11f)
					.SemiBold()
					.FontColor("1D2638");
				foreach (DcTierGroup group in groups)
				{
					column.Item().PaddingTop(6f).Column(delegate(ColumnDescriptor item)
					{
						item.Item().Text(group.RankName + " · " + group.CountText).FontSize(9f)
							.SemiBold()
							.FontColor(TagColor(group.TierTag));
						item.Item().Text(string.Join(" · ", from m in @group.Members.Take(12)
							select m.Name + " (" + m.UseRateText + ")")).FontSize(7f)
							.FontColor("64748B")
							.LineHeight(1.2f);
					});
				}
			});
	}

	private static void Avatar(IContainer container, string? url, string fallback, IReadOnlyDictionary<string, byte[]> images)
	{
		if (!string.IsNullOrEmpty(url) && images.TryGetValue(url, out byte[] value))
		{
			container.Border(1f).BorderColor("DCE5F2").Image(value)
				.FitArea();
		}
		else
		{
			container.Border(1f).BorderColor("DCE5F2").Background("F2F6FC")
				.AlignCenter()
				.AlignMiddle()
				.Text(fallback.Substring(0, Math.Min(1, fallback.Length)))
				.FontSize(14f)
				.SemiBold()
				.FontColor("4F8CFF");
		}
	}

	private static void BannerImage(IContainer container, string? url, IReadOnlyDictionary<string, byte[]> images)
	{
		if (!string.IsNullOrEmpty(url) && images.TryGetValue(url, out byte[] value))
		{
			container.Image(value).FitArea();
		}
		else
		{
			container.Background("F2F6FC").AlignCenter().AlignMiddle()
				.Text("FufuLauncher")
				.FontSize(7f)
				.FontColor("64748B");
		}
	}

	private static void TableTitle(IContainer container, string title, int count)
	{
		container.PaddingBottom(5f).Row(delegate(RowDescriptor row)
		{
			row.RelativeItem().Text(title).FontSize(15f)
				.Bold()
				.FontColor("1D2638");
			row.AutoItem().AlignRight().Text($"{count} entries")
				.FontSize(8f)
				.FontColor("64748B");
		});
	}

	private static void HeaderCell(TableDescriptor table, string text)
	{
		table.Cell().Background("172033").PaddingVertical(5f)
			.PaddingHorizontal(4f)
			.Text(text)
			.FontSize(7f)
			.SemiBold()
			.FontColor(Colors.White);
	}

	private static void Cell(TableDescriptor table, string text, string? color = null)
	{
		table.Cell().BorderBottom(1f).BorderColor("E4EBF4")
			.PaddingVertical(3f)
			.PaddingHorizontal(4f)
			.Text(EmptyAsDash(text))
			.FontSize(7f)
			.FontColor(color ?? "1D2638");
	}

	private static string JoinRates(IEnumerable<DcRateRow> rows)
	{
		return string.Join(" · ", from x in rows.Take(2)
			select x.Name + " " + x.RateText);
	}

	private static string EmptyAsDash(string? value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		return "—";
	}

	private static string TagColor(string? tag)
	{
		switch (tag?.ToLowerInvariant())
		{
		case "s1":
		case "up":
		case "overdue":
			return "168A52";
		case "down":
			return "C53E4D";
		case "s":
		case "due":
			return "C87915";
		case "soon":
		case "a":
			return "4F8CFF";
		case "b":
			return "397BC7";
		default:
			return "4F8CFF";
		}
	}
}
