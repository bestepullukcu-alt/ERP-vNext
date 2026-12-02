using System.Globalization;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Grn;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0142 DL-5: §16 AC-C3, AC-C5, AC-C7 on the real host + real Mongo; GRN header rows only
/// in the file (no lines, lots or stock); <c>receivedAt</c> orders by the instant.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class GrnServerListHostTests(ProcurementMongoReplicaSet mongo) : ServerListHostTestsBase(mongo)
{
    private static readonly DateTimeOffset Day = new(2026, 11, 1, 8, 0, 0, TimeSpan.Zero);

    protected override string ListPath => "/api/grn";
    protected override string ExportPath => "/api/grn/export";
    protected override string ReadPermission => "procurement.grn.read";
    protected override string CodeKey => "grnId";
    protected override string CodeOf(int index) => $"GRN-{index:D4}";
    protected override string StatusesParam => "statuses";
    protected override string? SingleStatusPair => "status=Draft";
    protected override string[] Statuses => ["Draft", "Posted", "Reversed"];
    protected override string[] ExportKeys => ["grnId", "poId", "receivedAt", "status"];
    protected override (string Resx, string Key) CodeHeader => ("Views/Procurement/Grn/GrnIndex", "GrnId");

    protected override Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds) =>
        database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName).InsertManyAsync(seeds.Select(s => new GoodsReceipt
        {
            GrnId = s.Code,
            PoId = s.Index % 2 == 0 ? "PO-EVEN" : "PO-ODD",
            Status = Enum.Parse<GrnStatus>(s.Status),
            // later index = EARLIER receipt: the date order is the reverse of the code order
            ReceivedAt = Day.AddHours(-s.Index),
            TenantId = s.Tenant,
            LegalEntityId = s.Company,
            IsDeleted = s.Deleted,
            DeletedAt = s.Deleted ? DateTimeOffset.UtcNow : null
        }));

    [Fact]
    public async Task Received_at_orders_by_the_instant_and_the_po_filter_keeps_its_name()
    {
        await SeedAsync(53);
        var newest = await DataAsync(await Reader().GetAsync($"{ListPath}?start=0&length=2&orderBy=receivedAt&orderDir=desc"));
        Assert.Equal(["GRN-0001", "GRN-0002"], Codes(newest, CodeKey));
        var oldest = await DataAsync(await Reader().GetAsync($"{ListPath}?start=0&length=1&orderBy=receivedAt&orderDir=asc"));
        Assert.Equal(["GRN-0053"], Codes(oldest, CodeKey));

        var byPo = await DataAsync(await Reader().GetAsync($"{ListPath}?start=0&length=500&poId=PO-EVEN"));
        Assert.Equal(26, byPo.GetProperty("filteredTotal").GetInt64());
        var rows = await CsvAsync(await Reader().GetAsync($"{ExportPath}?format=csv&poId=PO-EVEN&orderBy=receivedAt&orderDir=asc"));
        Assert.Equal(27, rows.Count);
        Assert.Equal(4, rows[0].Length);
        Assert.Equal("GRN-0052", rows[1][0]);
        Assert.Equal(Day.AddHours(-52).UtcDateTime.ToString("g", CultureInfo.GetCultureInfo("en")), rows[1][2]);
    }
}
