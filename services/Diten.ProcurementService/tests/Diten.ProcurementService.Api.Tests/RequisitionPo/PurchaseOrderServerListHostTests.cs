using System.Globalization;
using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// WP-PROC-COMMON-01 DL-4 = MOD-0141 DL-5 (purchase orders): §16 AC-C3, AC-C5, AC-C7 on the real host + real Mongo.
/// <c>totalAmount</c> is decimal text and not a sort key (CT önerisi — a text order would misplace 100 and 9).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class PurchaseOrderServerListHostTests(ProcurementMongoReplicaSet mongo) : ServerListHostTestsBase(mongo)
{
    protected override string ListPath => "/api/purchase-orders";
    protected override string ExportPath => "/api/purchase-orders/export";
    protected override string ReadPermission => "procurement.purchase-orders.read";
    protected override string CodeKey => "poId";
    protected override string CodeOf(int index) => $"PO-{index:D4}";
    protected override string StatusesParam => "statuses";
    protected override string? SingleStatusPair => "status=Draft";
    protected override string[] Statuses => ["Draft", "Approved", "Received"];
    protected override string[] ExportKeys => ["poId", "supplierId", "status", "totalAmount", "currency"];
    protected override (string Resx, string Key) CodeHeader => ("Views/Procurement/PurchaseOrders/PurchaseOrdersIndex", "PoId");
    protected override string[] NonOrderKeys => ["totalAmount", "tenantId"];

    protected override Task InsertAsync(IMongoDatabase database, IReadOnlyList<ServerListSeed> seeds) =>
        database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName).InsertManyAsync(seeds.Select(s => new PurchaseOrder
        {
            PoId = s.Code,
            SupplierId = s.Index % 2 == 0 ? "SUP-EVEN" : "SUP-ODD",
            Status = Enum.Parse<PoStatus>(s.Status),
            Currency = "TRY",
            TotalAmount = (s.Index * 10).ToString(CultureInfo.InvariantCulture),
            TenantId = s.Tenant,
            LegalEntityId = s.Company,
            IsDeleted = s.Deleted,
            DeletedAt = s.Deleted ? DateTimeOffset.UtcNow : null
        }));

    [Fact]
    public async Task The_supplier_filter_keeps_its_name_in_server_mode_and_in_the_export()
    {
        await SeedAsync(55);
        var page = await DataAsync(await Reader().GetAsync($"{ListPath}?start=0&length=10&supplierId=SUP-EVEN"));
        Assert.Equal(27, page.GetProperty("filteredTotal").GetInt64());
        var rows = await CsvAsync(await Reader().GetAsync($"{ExportPath}?format=csv&columns=poId,supplierId,totalAmount&supplierId=SUP-EVEN"));
        Assert.Equal(28, rows.Count);
        Assert.All(rows.Skip(1), r => Assert.Equal("SUP-EVEN", r[1]));
        Assert.Equal(["PO-0054", "SUP-EVEN", "540"], rows[^1]);
    }
}
