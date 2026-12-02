using Diten.MdmService.Api.Services.LegalEntities;
using Diten.MdmService.Application.Features.LegalEntity.Commands;
using Diten.MdmService.Application.Tests.Audit;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Kit = Diten.MdmService.Application.Tests.LegalEntityApprovalBackfillTestKit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T13 (MDM-0220-DL1) — the durable receipt is written in the same Mongo transaction as the row
/// (approval-path decision Karar 3 "Kalıcı makbuz"), on a mongod that runs transactions (<see cref="MdmTestMongo"/>);
/// without transactions (the fixture's own standalone mongod) nothing is written and the start stops.
/// </summary>
public sealed class LegalEntityApprovalBackfillReceiptTests(AuditIntentTemporalMongoFixture mongo)
    : IClassFixture<AuditIntentTemporalMongoFixture>
{
    private const string Db = "diten_mdm_dl1_ac_t13";

    [Fact]
    public async Task Each_transfer_has_exactly_one_receipt_with_every_field()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);
        var before = await Kit.SnapshotAsync(database, seed);
        var startedAt = DateTime.UtcNow.AddSeconds(-5);

        await Kit.RunAsync(provider);

        Assert.Equal(9, (await Kit.ReceiptsAsync(database)).Count);
        foreach (var row in seed)
        {
            var receipts = await Kit.ReceiptsOfAsync(database, row.Id);
            if (!row.Transferred)
            {
                Assert.Empty(receipts);
                continue;
            }

            var receipt = Assert.Single(receipts);
            var prefix = $"{row.TenantId:D}:{row.Id:D}:";
            Assert.Equal(BsonType.String, receipt["_id"].BsonType);
            Assert.StartsWith(prefix, receipt["_id"].AsString, StringComparison.Ordinal);
            Assert.True(Guid.TryParseExact(receipt["_id"].AsString[prefix.Length..], "D", out _));
            Assert.Equal(BsonBinarySubType.UuidStandard, receipt["TenantId"].AsBsonBinaryData.SubType);
            Assert.Equal(Kit.Uuid(row.TenantId), receipt["TenantId"]);
            Assert.Equal(BsonBinarySubType.UuidStandard, receipt["LegalEntityId"].AsBsonBinaryData.SubType);
            Assert.Equal(Kit.Uuid(row.Id), receipt["LegalEntityId"]);
            Assert.Equal(BsonType.Int32, receipt["BeforeVersion"].BsonType);
            Assert.Equal(before[row.Id]["Version"].AsInt32, receipt["BeforeVersion"].AsInt32);
            if (row.Approval is null)
            {
                Assert.Equal(BsonType.Null, receipt["BeforeApprovalStatus"].BsonType);
                Assert.Equal("ABSENT", receipt["BeforeApprovalStatusName"].AsString);
            }
            else
            {
                Assert.Equal(BsonType.Int32, receipt["BeforeApprovalStatus"].BsonType);
                Assert.Equal(1, receipt["BeforeApprovalStatus"].AsInt32);
                Assert.Equal("DRAFT", receipt["BeforeApprovalStatusName"].AsString);
            }

            Assert.Equal(BsonType.String, receipt["BeforeApprovalStatusName"].BsonType);
            Assert.Equal(BsonType.Int32, receipt["AfterApprovalStatus"].BsonType);
            Assert.Equal(3, receipt["AfterApprovalStatus"].AsInt32);
            Assert.Equal(BsonType.String, receipt["AfterApprovalStatusName"].BsonType);
            Assert.Equal("APPROVED", receipt["AfterApprovalStatusName"].AsString);
            Assert.Equal(BsonType.Int32, receipt["OperationalStatus"].BsonType);
            Assert.Equal(row.Operational, receipt["OperationalStatus"].AsInt32);
            Assert.Equal(BsonType.DateTime, receipt["OccurredAtUtc"].BsonType);
            Assert.True(receipt["OccurredAtUtc"].ToUniversalTime() >= startedAt);
            Assert.Equal("system", receipt["ActorType"].AsString);
            Assert.Equal("LEGACY_RECORD_BACKFILL", receipt["Reason"].AsString);
            Assert.Equal("MDM-0220-DL1", receipt["Source"].AsString);
        }

        // A not-applicable call writes no receipt; a second run adds none.
        var row1 = Assert.Single(seed, x => x.Row == "R01");
        await using (var scope = provider.CreateAsyncScope())
        {
            var answer = await scope.ServiceProvider.GetRequiredService<IMediator>()
                .Send(new BackfillLegacyLegalEntityApprovalStatusCommand(row1.Id, tenantA));
            Assert.Equal(409, answer.StatusCode);
        }

        await Kit.RunAsync(provider);
        Assert.Equal(9, (await Kit.ReceiptsAsync(database)).Count);
        Assert.Single(await Kit.ReceiptsOfAsync(database, row1.Id));
    }

    [Fact]
    public async Task Two_runners_together_write_one_receipt_per_transfer()
    {
        // Two replicas: two compositions (two Mongo clients, two runners) on the same database, started together.
        var forwarder = new BackfillRecordingForwarder();
        await using var first = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await using var second = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(first, Db);
        var database = Kit.Database(first, Db);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);

        await Task.WhenAll(
            Task.Run(() => first.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>().RunAsync(CancellationToken.None)),
            Task.Run(() => second.GetRequiredService<LegalEntityApprovalStatusBackfillRunner>().RunAsync(CancellationToken.None)));

        foreach (var row in seed)
        {
            var receipts = await Kit.ReceiptsOfAsync(database, row.Id);
            Assert.Equal(row.Transferred ? 1 : 0, receipts.Count);
            if (row.Transferred) Assert.Equal(3, (await Kit.RawRowAsync(database, row.Id))["ApprovalStatus"].AsInt32);
        }

        Assert.Equal(9, (await Kit.ReceiptsAsync(database)).Count);
        Assert.Single(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Single(await Kit.MarkersOfAsync(database, tenantB));
    }

    [Fact]
    public async Task Receipt_insert_failure_leaves_the_row_eligible_and_no_marker()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);
        var before = await Kit.SnapshotAsync(database, seed);
        await Kit.RejectReceiptsAsync(database, Kit.NoReceiptAccepted);

        var failure = await Assert.ThrowsAnyAsync<Exception>(() => Kit.RunAsync(provider));

        Assert.Contains(Kit.Failed, failure.ToString());
        // "makbuz yazılamazsa satır da yazılmaz": every row as it was, still eligible where it was.
        foreach (var row in seed)
        {
            var after = await Kit.RawRowAsync(database, row.Id);
            Assert.Equal(before[row.Id], after);
            if (row.Transferred) Assert.True(Kit.StillEligible(after));
        }

        Assert.Empty(await Kit.ReceiptsAsync(database));
        Assert.Empty(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Empty(await Kit.MarkersOfAsync(database, tenantB));
    }

    [Fact]
    public async Task Without_transactions_nothing_is_written_and_the_start_stops()
    {
        // The fixture's own standalone mongod (no replica set): a transaction cannot start. Outside Development the store
        // refuses (AllowNonTransactionalWrites = false) → Unavailable → 503 → the runner stops the start.
        const string standaloneDb = "diten_mdm_dl1_ac_t13_standalone";
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(mongo.StandaloneConnectionString, standaloneDb, forwarder,
            allowNonTransactionalWrites: false);
        await Kit.ResetAsync(provider, standaloneDb);
        var database = Kit.Database(provider, standaloneDb);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);
        var before = await Kit.SnapshotAsync(database, seed);

        var failure = await Assert.ThrowsAnyAsync<Exception>(() => Kit.RunAsync(provider));

        Assert.Contains(Kit.Failed, failure.ToString());
        Assert.Equal(before, await Kit.SnapshotAsync(database, seed));
        Assert.Empty(await Kit.ReceiptsAsync(database));
        Assert.Empty(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Empty(await Kit.MarkersOfAsync(database, tenantB));
        Assert.All(forwarder.Backfills(), x => Assert.Equal(2, x.Outcome));
    }
}
