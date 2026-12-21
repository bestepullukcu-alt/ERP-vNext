using System.Globalization;
using System.Text;
using System.Text.Json;
using Diten.MdmService.Application.Features.CompetitorProducts;
using Xunit;

namespace Diten.MdmService.Application.Tests.CompetitorProducts;

/// <summary>
/// WP-MDM-COMP-UI E2-2 — the list endpoint learns the server-mode contract (start / length / search / orderBy / orderDir) but a
/// LEGACY call (no parameter, or page / pageSize) answers byte for byte what it answered before the change: same fields, same
/// order, the same <c>total</c> (the FILTERED count), no new field. The bytes were RECORDED on the unchanged code (base
/// e6399d765, 2026-12-15) into <c>Fixtures/competitor-legacy-list.golden.json</c> from the fixed seed
/// (<see cref="CompetitorListSeed"/>); the calls go through the real MediatR handler, as the controller sends them.
/// Re-record only on purpose: <c>DITEN_RECORD_GOLDEN=competitor-legacy-list</c>.
/// </summary>
public sealed class CompetitorLegacyListGoldenTests
{
    private const string GoldenName = "competitor-legacy-list";

    public static readonly ListCompetitorProductsQuery[] LegacyCalls =
    [
        new(),                                                   // parameterless (the default page of 20)
        new(Page: 1, PageSize: 25),                              // what the page sent before (page=1&pageSize=25)
        new(Page: 2, PageSize: 25),
        new(Market: "TR", Q: "a", Page: 1, PageSize: 25),        // filtered: total = the FILTERED count
        new(Status: "merged,rejected", Page: 1, PageSize: 10),
        new(IncludeProposed: "mine", Company: "firma", Page: 1, PageSize: 100),
        new(ProductId: CompetitorListSeed.Other, Reimbursement: "reimbursed", Market: "tr", PageSize: 500)
    ];

    [Fact]
    public async Task The_legacy_list_calls_answer_byte_for_byte_what_they_answered_before_the_contract()
    {
        var actual = await RecordAsync();
        var path = GoldenPath();

        if (Environment.GetEnvironmentVariable("DITEN_RECORD_GOLDEN") == GoldenName)
        {
            await File.WriteAllTextAsync(path, actual, new UTF8Encoding(false));
        }

        Assert.True(File.Exists(path), "The legacy record is missing: " + path);
        var expected = (await File.ReadAllTextAsync(path)).Replace("\r\n", "\n");
        Assert.Equal(expected, actual);
    }

    /// <summary>Each legacy call's whole answer (envelope + data) as the Web JSON defaults write it, one per line.</summary>
    internal static async Task<string> RecordAsync()
    {
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR"); // the legacy name order is culture-aware
        try
        {
            var h = new CompetitorHarness();
            await CompetitorListSeed.SeedAsync(h.Products, CompetitorHarness.Tenant, CompetitorHarness.OtherTenant);
            var handlers = new CompetitorProductHandlers(h.Service);
            var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = false };
            var lines = new List<string>();
            foreach (var call in LegacyCalls)
            {
                lines.Add(JsonSerializer.Serialize(await handlers.Handle(call, default), options));
            }

            return string.Join("\n", lines) + "\n";
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    private static string GoldenPath()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "services", "Diten.MdmService", "tests", "Diten.MdmService.Application.Tests");
            if (Directory.Exists(candidate))
            {
                return Path.Combine(candidate, "CompetitorProducts", "Fixtures", GoldenName + ".golden.json");
            }
        }

        throw new InvalidOperationException("The MDM Application tests folder was not found above the test output.");
    }
}
