using System.Net;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0141 DL-5 (requisitions): §16 AC-C3, AC-C5, AC-C7 on the real host + real Mongo
/// (the shared rules in <see cref="ServerListHostTestsBase"/>), plus the two computed export columns (§8 Revizyon 6).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class RequisitionServerListHostTests(ProcurementMongoReplicaSet mongo) : ServerListHostTestsBase(mongo)
{
    protected override string ListPath => "/api/requisitions";
    protected override string ExportPath => "/api/requisitions/export";
    protected override string ReadPermission => "procurement.requisitions.read";
    protected override string CodeKey => "requisitionId";
    protected override string CodeOf(int index) => $"REQ-{index:D4}";
    protected override string StatusesParam => "statuses";
    protected override string? SingleStatusPair => "status=Draft";
    protected override string[] Statuses => ["Draft", "Submitted", "Approved"];
    protected override string[] ExportKeys => ["requisitionId", "status", "lineCount", "needBy"];
    protected override (string Resx, string Key) CodeHeader => ("Views/Procurement/Requisitions/RequisitionsIndex", "RequisitionId");
    protected override string[] NonOrderKeys => ["lineCount", "needBy", "tenantId"];

    private readonly List<List<RequisitionLine>> _lines = [];

    protected override Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds) =>
        database.GetCollection<Requisition>(RequisitionPoIndexConfiguration.RequisitionCollectionName).InsertManyAsync(seeds.Select(s => new Requisition
        {
            RequisitionId = s.Code,
            Status = Enum.Parse<RequisitionStatus>(s.Status),
            Lines = _lines.Count > 0 ? _lines[(s.Index - 1) % _lines.Count] : [new RequisitionLine { ItemId = "item-1", Quantity = "1", UomId = "EA" }],
            TenantId = s.Tenant,
            LegalEntityId = s.Company,
            IsDeleted = s.Deleted,
            DeletedAt = s.Deleted ? DateTimeOffset.UtcNow : null
        }));

    // MOD-0141 AC-C5 (Revizyon 6): lineCount = number of lines; needBy = the EARLIEST filled line date, empty when none.
    [Fact]
    public async Task Export_line_count_is_the_line_count_and_need_by_the_earliest_filled_date()
    {
        _lines.Add([
            new RequisitionLine { ItemId = "a", Quantity = "1", UomId = "EA", NeedBy = "2026-12-10" },
            new RequisitionLine { ItemId = "b", Quantity = "1", UomId = "EA", NeedBy = null },
            new RequisitionLine { ItemId = "c", Quantity = "1", UomId = "EA", NeedBy = "2026-12-05" }
        ]);
        _lines.Add([new RequisitionLine { ItemId = "d", Quantity = "1", UomId = "EA" }]);
        await SeedAsync(2);

        var rows = await CsvAsync(await Reader().GetAsync($"{ExportPath}?format=csv&columns=requisitionId,lineCount,needBy"));
        Assert.Equal(["REQ-0001", "3", "2026-12-05"], rows[1]);
        Assert.Equal(["REQ-0002", "1", ""], rows[2]);
    }

    [Fact]
    public async Task The_single_status_filter_still_works_in_server_mode()
    {
        await SeedAsync(6, i => Statuses[i % 2]);
        var page = await DataAsync(await Reader().GetAsync($"{ListPath}?start=0&length=10&status={Statuses[1]}"));
        Assert.Equal(3, page.GetProperty("filteredTotal").GetInt64());
        Assert.Equal(HttpStatusCode.OK, (await Reader().GetAsync($"{ListPath}?status={Statuses[1]}")).StatusCode);
    }
}
