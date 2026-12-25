using System.Net;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0145 DL-5: §16 AC-C3, AC-C5, AC-C7 on the real host + real Mongo (the RFx list,
/// <c>GET /api/sourcing/events</c>; the bid list is not touched). The screen's RFx-type filter travels as the repeated
/// <c>types</c> parameter (additive; CT önerisi — the pack names only the status filter).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class RfxEventServerListHostTests(ProcurementMongoReplicaSet mongo) : ServerListHostTestsBase(mongo)
{
    private static readonly DateTimeOffset Day = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    protected override string ListPath => "/api/sourcing/events";
    protected override string ExportPath => "/api/sourcing/events/export";
    protected override string ReadPermission => "procurement.sourcing.read";
    protected override string CodeKey => "rfxId";
    protected override string CodeOf(int index) => $"RFX-{index:D4}";
    protected override string StatusesParam => "statuses";
    protected override string? SingleStatusPair => "status=Draft";
    protected override string[] Statuses => ["Draft", "Published", "Awarded"];
    protected override string[] ExportKeys => ["rfxId", "type", "title", "status", "closesAt"];
    protected override (string Resx, string Key) CodeHeader => ("Views/Procurement/Sourcing/SourcingIndex", "RfxId");

    protected override Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds) =>
        database.GetCollection<RfxEvent>(SourcingIndexConfiguration.RfxCollectionName).InsertManyAsync(seeds.Select(s => new RfxEvent
        {
            RfxId = s.Code,
            Type = s.Index % 2 == 0 ? RfxType.RFP : RfxType.RFQ,
            Title = $"Tender {s.Index:D4}",
            Status = Enum.Parse<RfxStatus>(s.Status),
            ClosesAt = Day.AddDays(-s.Index),
            TenantId = s.Tenant,
            LegalEntityId = s.Company,
            IsDeleted = s.Deleted,
            DeletedAt = s.Deleted ? DateTimeOffset.UtcNow : null
        }));

    [Fact]
    public async Task Types_filter_and_closes_at_order_hold_beyond_the_first_50()
    {
        await SeedAsync(55);
        var reader = Reader();
        var rfp = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=500&types=RFP"));
        Assert.Equal(27, rfp.GetProperty("filteredTotal").GetInt64());
        Assert.Contains("RFX-0054", Codes(rfp, CodeKey));
        var both = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=1&types=RFP&types=RFQ"));
        Assert.Equal(55, both.GetProperty("filteredTotal").GetInt64());
        await AssertRefusedAsync(await reader.GetAsync($"{ListPath}?start=0&length=1&types=RFZ"), HttpStatusCode.BadRequest, "VALIDATION_FAILED");

        var latest = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=1&orderBy=closesAt&orderDir=desc"));
        Assert.Equal(["RFX-0001"], Codes(latest, CodeKey));
        var rows = await CsvAsync(await reader.GetAsync($"{ExportPath}?format=csv&columns=rfxId,type&types=RFP&orderBy=closesAt&orderDir=asc"));
        Assert.Equal(28, rows.Count);
        Assert.Equal("RFX-0054", rows[1][0]);
    }
}
