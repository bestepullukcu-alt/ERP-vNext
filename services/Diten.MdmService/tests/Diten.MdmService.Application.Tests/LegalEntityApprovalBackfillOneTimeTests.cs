using Diten.MdmService.Application.Features.LegalEntity.Handlers.QueryHandlers;
using Diten.MdmService.Application.Features.LegalEntity.Queries;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using Kit = Diten.MdmService.Application.Tests.LegalEntityApprovalBackfillTestKit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T11 (MDM-0220-DL1) — the transfer is one-time per tenant (review F-2, §22.3.1 B.4, B.6): real mongod,
/// real runner, the recording audit forwarder as the only replacement.
/// </summary>
public sealed class LegalEntityApprovalBackfillOneTimeTests
{
    private const string Db = "diten_mdm_dl1_ac_t11";

    [Fact]
    public async Task Late_rows_in_a_marked_tenant_keep_their_value_and_read_draft()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        await Kit.SeedAc6Async(database, tenantA, Guid.NewGuid());
        await Kit.RunAsync(provider);
        var marker = Assert.Single(await Kit.MarkersOfAsync(database, tenantA));
        var late = await InsertLateRowsAsync(database, tenantA);
        var receipts = (await Kit.ReceiptsAsync(database)).Count;
        var forwards = forwarder.Backfills().Count;

        await Kit.RunAsync(provider); // a restart

        foreach (var row in late)
        {
            var raw = await Kit.RawRowAsync(database, row.Id);
            if (row.Approval is { } value) Assert.Equal(value, raw["ApprovalStatus"].AsInt32);
            else Assert.False(raw.Contains("ApprovalStatus"));
            var answer = await new ValidateLegalEntityReferenceHandler(Kit.RepositoryOf(database, tenantA))
                .Handle(new ValidateLegalEntityReferenceQuery(row.Id), CancellationToken.None);
            Assert.True(answer.IsSuccessful);
            Assert.Equal("DRAFT", answer.Data!.ApprovalStatus);
            Assert.Empty(await Kit.ReceiptsOfAsync(database, row.Id));
        }

        Assert.Equal(receipts, (await Kit.ReceiptsAsync(database)).Count);
        Assert.Equal(forwards, forwarder.Backfills().Count);
        Assert.Equal(marker, Assert.Single(await Kit.MarkersOfAsync(database, tenantA)));
    }

    [Fact]
    public async Task Interrupted_run_writes_no_marker_and_the_next_run_finishes()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, Guid.NewGuid());
        // The runner takes a tenant's eligible rows in _id order: the failure is injected on the SECOND, so the first is
        // transferred before the start fails.
        var eligibleA = await Kit.Raw(database)
            .Find(Builders<BsonDocument>.Filter.In("_id", seed.Where(x => x.TenantId == tenantA && x.Transferred)
                .Select(x => (BsonValue)Kit.Uuid(x.Id))))
            .Sort(Builders<BsonDocument>.Sort.Ascending("_id"))
            .ToListAsync();
        Assert.Equal(8, eligibleA.Count);
        var first = eligibleA[0]["_id"];
        var second = eligibleA[1]["_id"];
        await Kit.RejectReceiptsAsync(database, Builders<BsonDocument>.Filter.Ne("LegalEntityId", second));

        var failure = await Assert.ThrowsAnyAsync<Exception>(() => Kit.RunAsync(provider));

        Assert.Contains(Kit.Failed, failure.ToString());
        Assert.Empty(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Equal(3, (await Kit.Raw(database).Find(Kit.ById(first.AsGuid)).SingleAsync())["ApprovalStatus"].AsInt32);
        Assert.Single(await Kit.ReceiptsOfAsync(database, first.AsGuid));
        Assert.True(Kit.StillEligible(await Kit.Raw(database).Find(Kit.ById(second.AsGuid)).SingleAsync()));
        Assert.Empty(await Kit.ReceiptsOfAsync(database, second.AsGuid));

        await Kit.LiftReceiptValidatorAsync(database);
        await Kit.RunAsync(provider);

        foreach (var row in eligibleA)
        {
            var raw = await Kit.Raw(database).Find(Kit.ById(row["_id"].AsGuid)).SingleAsync();
            Assert.Equal(3, raw["ApprovalStatus"].AsInt32);
            Assert.Single(await Kit.ReceiptsOfAsync(database, row["_id"].AsGuid));
        }

        var marker = Assert.Single(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Equal(7, marker["TransferredCount"].AsInt32);
    }

    [Fact]
    public async Task Deleted_marker_transfers_the_late_rows_with_two_receipts()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        await Kit.SeedAc6Async(database, tenantA, Guid.NewGuid());
        await Kit.RunAsync(provider);
        var late = await InsertLateRowsAsync(database, tenantA);
        var receipts = (await Kit.ReceiptsAsync(database)).Count;

        // The remedy of §22.5 step 8 (owner decision backfill-remedy-01): the marker is deleted by hand.
        await Kit.DeleteMarkerAsync(database, tenantA);
        await Kit.RunAsync(provider);

        foreach (var row in late)
        {
            Assert.Equal(3, (await Kit.RawRowAsync(database, row.Id))["ApprovalStatus"].AsInt32);
            Assert.Single(await Kit.ReceiptsOfAsync(database, row.Id));
        }

        Assert.Equal(receipts + 2, (await Kit.ReceiptsAsync(database)).Count);
        var marker = Assert.Single(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Equal(2, marker["TransferredCount"].AsInt32);
    }

    [Fact]
    public async Task Re_transfer_writes_a_second_receipt_and_the_start_goes_on()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, Guid.NewGuid());
        var row1 = Assert.Single(seed, x => x.Row == "R01");
        await Kit.RunAsync(provider);
        var firstReceipt = Assert.Single(await Kit.ReceiptsOfAsync(database, row1.Id));

        // An old copy's whole replace put 1 back over 3; the remedy deletes the marker.
        await Kit.Raw(database).UpdateOneAsync(Kit.ById(row1.Id),
            Builders<BsonDocument>.Update.Set("ApprovalStatus", new BsonInt32(1)));
        await Kit.DeleteMarkerAsync(database, tenantA);

        var restart = await Record.ExceptionAsync(() => Kit.RunAsync(provider));

        Assert.Null(restart);
        Assert.Equal(3, (await Kit.RawRowAsync(database, row1.Id))["ApprovalStatus"].AsInt32);
        var receipts = await Kit.ReceiptsOfAsync(database, row1.Id);
        Assert.Equal(2, receipts.Count);
        Assert.Contains(receipts, x => x["_id"] == firstReceipt["_id"]);
        Assert.NotEqual(receipts[0]["_id"], receipts[1]["_id"]);
        Assert.Single(await Kit.MarkersOfAsync(database, tenantA));
    }

    // The two shapes a post-marker eligible row can take (pack §22.3.1 B.6): an old copy's create (element 1) and a
    // restored row (element absent). Both Active, tenant A, inserted raw after the runner ran.
    private static async Task<IReadOnlyList<Kit.SeedDocument>> InsertLateRowsAsync(IMongoDatabase database, Guid tenantA)
    {
        var rows = new List<Kit.SeedDocument>
        {
            new("LATE-1", Guid.NewGuid(), tenantA, 1, 4, false, false),
            new("LATE-ABSENT", Guid.NewGuid(), tenantA, null, 4, false, false)
        };
        foreach (var row in rows)
            await Kit.InsertAsync(database, row, row.Row);
        return rows;
    }
}
