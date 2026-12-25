using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0144 DL-5: §16 AC-C3, AC-C5, AC-C7 on the real host + real Mongo. The clause library
/// list (<c>GET /api/contracts/clauses</c>) is not part of this slice and is not touched. Since MOD-0144 DL-6 the
/// status filter and the file use the derived status (<c>Expired</c>); its measurement (both list modes, the export,
/// <c>Active</c> vs <c>Expired</c> on the UTC day) is <c>ContractingDl6HostTests</c>.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class ContractServerListHostTests(ProcurementMongoReplicaSet mongo) : ServerListHostTestsBase(mongo)
{
    protected override string ListPath => "/api/contracts";
    protected override string ExportPath => "/api/contracts/export";
    protected override string ReadPermission => "procurement.contracts.read";
    protected override string CodeKey => "contractId";
    protected override string CodeOf(int index) => $"CTR-{index:D4}";
    protected override string StatusesParam => "statuses";
    protected override string? SingleStatusPair => "status=Draft";
    protected override string[] Statuses => ["Draft", "Active", "Terminated"];
    protected override string[] ExportKeys => ["contractId", "supplierId", "title", "status", "effectiveFrom"];
    protected override (string Resx, string Key) CodeHeader => ("Views/Procurement/Contracts/ContractsIndex", "ContractId");

    protected override Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds) =>
        database.GetCollection<Contract>(ContractingIndexConfiguration.ContractCollectionName).InsertManyAsync(seeds.Select(s => new Contract
        {
            ContractId = s.Code,
            SupplierId = s.Index % 2 == 0 ? "SUP-EVEN" : "SUP-ODD",
            Title = $"Frame agreement {s.Index:D4}",
            Status = Enum.Parse<ContractStatus>(s.Status),
            EffectiveFrom = new DateOnly(2026, 1, 1).AddDays(s.Index).ToString("yyyy-MM-dd"),
            TenantId = s.Tenant,
            LegalEntityId = s.Company,
            IsDeleted = s.Deleted,
            DeletedAt = s.Deleted ? DateTimeOffset.UtcNow : null
        }));

    [Fact]
    public async Task Supplier_filter_title_search_and_effective_from_order()
    {
        await SeedAsync(55);
        var reader = Reader();
        var even = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&supplierId=SUP-EVEN&orderBy=effectiveFrom&orderDir=desc"));
        Assert.Equal(27, even.GetProperty("filteredTotal").GetInt64());
        Assert.Equal("CTR-0054", Codes(even, CodeKey)[0]);
        var byTitle = await DataAsync(await reader.GetAsync($"{ListPath}?start=0&length=10&search=agreement%200052"));
        Assert.Equal(["CTR-0052"], Codes(byTitle, CodeKey));
        var rows = await CsvAsync(await reader.GetAsync($"{ExportPath}?format=csv&columns=contractId,title&search=agreement%200052"));
        Assert.Equal(["CTR-0052", "Frame agreement 0052"], rows[1]);
    }
}
