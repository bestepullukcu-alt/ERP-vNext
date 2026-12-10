using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.Repositories;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.Sourcing;

/// <summary>
/// MOD-0145 DL-6 (pack §8 Revizyon 8 F-2, AC-H7 (v), "tek işlem") — the conditional score write of the REAL
/// <see cref="RfxRepository"/> over real Mongo with the overlap FORCED (no timing): both writers read the same bid and RFx
/// versions before either writes. Same bid, both first scores → the loser loses on the BID (written first) →
/// <see cref="BidEvaluationWrite.BidConflict"/> (S38: with the RFx written first it would lose on the RFx). Different bids →
/// the loser loses on the RFx → <see cref="BidEvaluationWrite.RfxConflict"/> and its own bid write is rolled back (S21: one
/// transaction). Another company cannot write even with the right versions. Pattern: ContractingRepositoryRaceTests.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class SourcingRepositoryRaceTests(ProcurementMongoReplicaSet mongo) : IAsyncLifetime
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

    private IMongoCollection<RfxEvent> Rfx => _database.GetCollection<RfxEvent>(SourcingIndexConfiguration.RfxCollectionName);
    private IMongoCollection<Bid> Bids => _database.GetCollection<Bid>(SourcingIndexConfiguration.BidCollectionName);

    private async Task<(RfxEvent Rfx, Bid First, Bid Second)> SeedAsync()
    {
        var rfx = new RfxEvent { RfxId = "RFX-RACE", Title = "Race", Status = RfxStatus.Published, TenantId = _tenant, LegalEntityId = _company };
        await Rfx.InsertOneAsync(rfx);
        var first = new Bid { BidId = "BID-1", RfxId = rfx.RfxId, SupplierId = "SUP-1", TenantId = _tenant, LegalEntityId = _company };
        var second = new Bid { BidId = "BID-2", RfxId = rfx.RfxId, SupplierId = "SUP-2", TenantId = _tenant, LegalEntityId = _company };
        await Bids.InsertManyAsync([first, second]);
        return (rfx, first, second);
    }

    /// <summary>What one writer read and wants to write: its own copies of the bid and the RFx (first score → Evaluating).</summary>
    private static async Task<(Bid Bid, RfxEvent Rfx)> ReadAsync(RfxRepository repository, string bidId, string score, string key)
    {
        var rfx = (await repository.GetByRfxIdAsync("RFX-RACE"))!;
        var bid = (await repository.GetBidByBidIdAsync(bidId))!;
        bid.EvaluationScore = score;
        bid.EvaluationIdempotencyKey = key;
        rfx.Status = RfxStatus.Evaluating;
        return (bid, rfx);
    }

    [Fact]
    public async Task Two_first_scores_of_the_same_bid_the_loser_loses_on_the_bid_and_writes_nothing()
    {
        var (seeded, first, _) = await SeedAsync();
        var repository = new RfxRepository(_database, new FixedTenant(_tenant, _company));
        var a = await ReadAsync(repository, first.BidId, "5", "k-a");
        var b = await ReadAsync(repository, first.BidId, "7", "k-b");

        Assert.Equal(BidEvaluationWrite.Written, await repository.RecordBidEvaluationAsync(a.Bid, 0, a.Rfx, 0));
        Assert.Equal(BidEvaluationWrite.BidConflict, await repository.RecordBidEvaluationAsync(b.Bid, 0, b.Rfx, 0));

        var bid = await Bids.Find(x => x.Id == first.Id).SingleAsync();
        Assert.Equal(("5", "k-a", 1), (bid.EvaluationScore, bid.EvaluationIdempotencyKey, bid.Version));
        var rfx = await Rfx.Find(x => x.Id == seeded.Id).SingleAsync();
        Assert.Equal((RfxStatus.Evaluating, 1), (rfx.Status, rfx.Version));
    }

    [Fact]
    public async Task Two_first_scores_of_different_bids_the_loser_loses_on_the_rfx_and_its_bid_write_is_rolled_back()
    {
        var (seeded, first, second) = await SeedAsync();
        var repository = new RfxRepository(_database, new FixedTenant(_tenant, _company));
        var a = await ReadAsync(repository, first.BidId, "5", "k-a");
        var b = await ReadAsync(repository, second.BidId, "7", "k-b");

        Assert.Equal(BidEvaluationWrite.Written, await repository.RecordBidEvaluationAsync(a.Bid, 0, a.Rfx, 0));
        Assert.Equal(BidEvaluationWrite.RfxConflict, await repository.RecordBidEvaluationAsync(b.Bid, 0, b.Rfx, 0));

        // S21: the bid of the lost transaction is NOT written (its write preceded the failed RFx write)
        var lost = await Bids.Find(x => x.Id == second.Id).SingleAsync();
        Assert.Equal(((string?)null, (string?)null, 0), (lost.EvaluationScore, lost.EvaluationIdempotencyKey, lost.Version));
        var rfx = await Rfx.Find(x => x.Id == seeded.Id).SingleAsync();
        Assert.Equal((RfxStatus.Evaluating, 1), (rfx.Status, rfx.Version));

        // the retry (the RFx is Evaluating now: no RFx write) succeeds
        var retry = (await repository.GetBidByBidIdAsync(second.BidId))!;
        retry.EvaluationScore = "7";
        Assert.Equal(BidEvaluationWrite.Written, await repository.RecordBidEvaluationAsync(retry, 0, null, 0));
    }

    [Fact]
    public async Task Another_company_cannot_write_a_score_or_an_award_even_with_the_right_versions()
    {
        var (seeded, first, _) = await SeedAsync();
        var stranger = new RfxRepository(_database, new FixedTenant(_tenant, Guid.NewGuid()));
        var bid = await Bids.Find(x => x.Id == first.Id).SingleAsync();
        bid.EvaluationScore = "1";
        Assert.Equal(BidEvaluationWrite.BidConflict, await stranger.RecordBidEvaluationAsync(bid, 0, null, 0));

        var rfx = await Rfx.Find(x => x.Id == seeded.Id).SingleAsync();
        rfx.Status = RfxStatus.Awarded;
        Assert.False(await stranger.AwardAsync(rfx, 0));

        Assert.Null((await Bids.Find(x => x.Id == first.Id).SingleAsync()).EvaluationScore);
        Assert.Equal((RfxStatus.Published, 0), ((await Rfx.Find(x => x.Id == seeded.Id).SingleAsync()).Status, (await Rfx.Find(x => x.Id == seeded.Id).SingleAsync()).Version));
    }

    [Fact]
    public async Task An_award_holding_a_stale_version_loses_and_changes_nothing()
    {
        var (seeded, _, _) = await SeedAsync();
        var repository = new RfxRepository(_database, new FixedTenant(_tenant, _company));
        var a = (await repository.GetByRfxIdAsync("RFX-RACE"))!;
        var b = (await repository.GetByRfxIdAsync("RFX-RACE"))!;
        a.Status = RfxStatus.Evaluating;
        Assert.True(await repository.UpdateRfxAsync(a, 0));
        b.Status = RfxStatus.Awarded;
        b.EmittedEvents.Add(new RfxAwardedEventRecord { RfxId = "RFX-RACE", AwardedBidId = "BID-1" });
        Assert.False(await repository.AwardAsync(b, 0));

        var stored = await Rfx.Find(x => x.Id == seeded.Id).SingleAsync();
        Assert.Equal((RfxStatus.Evaluating, 1, 0), (stored.Status, stored.Version, stored.EmittedEvents.Count));
    }
}
