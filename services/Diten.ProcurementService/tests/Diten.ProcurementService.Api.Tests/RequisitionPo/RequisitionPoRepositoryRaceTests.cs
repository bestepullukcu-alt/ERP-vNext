using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Repositories;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.RequisitionPo;

/// <summary>
/// MOD-0141 DL-6 / DL-7 — the version-conditioned write of the REAL <see cref="RequisitionRepository"/> and
/// <see cref="PurchaseOrderRepository"/> over real Mongo: a writer that read version N loses to one that already moved the
/// record to N+1 — <c>UpdateAsync</c> answers false and the stored document is untouched (the handler then answers 409).
/// Another tenant / company cannot write the record even with the right version.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class RequisitionPoRepositoryRaceTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
{
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _company = Guid.NewGuid();
    private IMongoDatabase _database = null!;

    public async Task InitializeAsync() => _database = await mongo.FreshDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    private sealed class FixedTenant(Guid tenant, Guid company) : ITenantContext
    {
        public Guid TenantId => tenant;
        public Guid LegalEntityId => company;
        public bool IsResolved => true;
        public bool IsPlatformContext => false;
        public Guid? TargetTenantId => null;
        public void SetTenant(Guid tenantId, Guid legalEntityId) => throw new NotSupportedException();
        public void SetPlatformContext(Guid targetTenantId, Guid legalEntityId) => throw new NotSupportedException();
    }

    [Fact]
    public async Task A_requisition_writer_holding_a_stale_version_loses_and_changes_nothing()
    {
        var repository = new RequisitionRepository(_database, new FixedTenant(_tenant, _company));
        var collection = _database.GetCollection<Requisition>(RequisitionPoIndexConfiguration.RequisitionCollectionName);
        var seeded = new Requisition { RequisitionId = "REQ-RACE", Status = RequisitionStatus.Draft, Justification = "seeded", TenantId = _tenant, LegalEntityId = _company, Lines = [] };
        await collection.InsertOneAsync(seeded);

        var first = (await repository.GetByRequisitionIdAsync("REQ-RACE"))!;
        var second = (await repository.GetByRequisitionIdAsync("REQ-RACE"))!;
        first.Justification = "first";
        Assert.True(await repository.UpdateAsync(first, 0));
        second.Justification = "second";
        Assert.False(await repository.UpdateAsync(second, 0));

        var stored = await collection.Find(x => x.Id == seeded.Id).SingleAsync();
        Assert.Equal((1, "first"), (stored.Version, stored.Justification));

        var stranger = new RequisitionRepository(_database, new FixedTenant(_tenant, Guid.NewGuid()));
        stored.Justification = "stranger";
        Assert.False(await stranger.UpdateAsync(stored, 1));
        Assert.Equal("first", (await collection.Find(x => x.Id == seeded.Id).SingleAsync()).Justification);
    }

    [Fact]
    public async Task A_purchase_order_writer_holding_a_stale_version_loses_and_changes_nothing()
    {
        var repository = new PurchaseOrderRepository(_database, new FixedTenant(_tenant, _company));
        var collection = _database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);
        var seeded = new PurchaseOrder { PoId = "PO-RACE", SupplierId = "SUP-1", Currency = "TRY", Status = PoStatus.Draft, TenantId = _tenant, LegalEntityId = _company, Lines = [], TotalAmount = "0" };
        await collection.InsertOneAsync(seeded);

        var first = (await repository.GetByPoIdAsync("PO-RACE"))!;
        var second = (await repository.GetByPoIdAsync("PO-RACE"))!;
        first.Currency = "EUR";
        Assert.True(await repository.UpdateAsync(first, 0));
        second.Currency = "USD";
        Assert.False(await repository.UpdateAsync(second, 0));

        var stored = await collection.Find(x => x.Id == seeded.Id).SingleAsync();
        Assert.Equal((1, "EUR"), (stored.Version, stored.Currency));

        var stranger = new PurchaseOrderRepository(_database, new FixedTenant(Guid.NewGuid(), _company));
        stored.Currency = "GBP";
        Assert.False(await stranger.UpdateAsync(stored, 1));
        Assert.Equal("EUR", (await collection.Find(x => x.Id == seeded.Id).SingleAsync()).Currency);
    }
}
