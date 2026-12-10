using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Repositories;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Contracting;

/// <summary>
/// MOD-0144 DL-6 (CT Y-1) — the version-conditioned write of the REAL <see cref="ContractingRepository"/> over real Mongo, with
/// the overlap forced: two writers read the same InReview contract at version 0; the first (withdraw → Draft) writes, the
/// second (activate → Active) holds a stale version — <c>UpdateAsync</c> answers false and the stored document is untouched
/// (the handler then answers 409). Another company cannot write the record even with the right version. Pattern:
/// RequisitionPoRepositoryRaceTests (MOD-0141).
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class ContractingRepositoryRaceTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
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
    public async Task A_contract_writer_holding_a_stale_version_loses_and_changes_nothing()
    {
        var repository = new ContractingRepository(_database, new FixedTenant(_tenant, _company));
        var collection = _database.GetCollection<Contract>(ContractingIndexConfiguration.ContractCollectionName);
        var seeded = new Contract
        {
            ContractId = "CTR-RACE", SupplierId = "SUP-1", Title = "Seeded", Status = ContractStatus.InReview,
            EffectiveFrom = "2020-01-01", Currency = "TRY", TenantId = _tenant, LegalEntityId = _company
        };
        await collection.InsertOneAsync(seeded);

        var withdraw = (await repository.GetByContractIdAsync("CTR-RACE"))!;
        var activate = (await repository.GetByContractIdAsync("CTR-RACE"))!;
        withdraw.Status = ContractStatus.Draft;
        withdraw.WithdrawIdempotencyKey = "w-1";
        Assert.True(await repository.UpdateAsync(withdraw, 0));
        activate.Status = ContractStatus.Active;
        activate.ActivateIdempotencyKey = "a-1";
        Assert.False(await repository.UpdateAsync(activate, 0));

        var stored = await collection.Find(x => x.Id == seeded.Id).SingleAsync();
        Assert.Equal((ContractStatus.Draft, 1, "w-1", (string?)null), (stored.Status, stored.Version, stored.WithdrawIdempotencyKey, stored.ActivateIdempotencyKey));

        var stranger = new ContractingRepository(_database, new FixedTenant(_tenant, Guid.NewGuid()));
        stored.Status = ContractStatus.Terminated;
        Assert.False(await stranger.UpdateAsync(stored, 1));
        Assert.Equal(ContractStatus.Draft, (await collection.Find(x => x.Id == seeded.Id).SingleAsync()).Status);
    }
}
