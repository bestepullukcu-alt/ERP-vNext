using Diten.MdmService.Application.Features.LegalEntity;
using Diten.MdmService.Application.Features.LegalEntity.Commands;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using Xunit;
using Kit = Diten.MdmService.Application.Tests.LegalEntityApprovalBackfillTestKit;

namespace Diten.MdmService.Application.Tests;

/// <summary>
/// MOD-0220 §22.4 AC-T6 (MDM-0220-DL1) — the transfer rule (scope decision-02, "Mevcut tüm şirketler") on a real mongod
/// (<see cref="MdmTestMongo"/>), through the real runner, command, MediatR pipeline, handler and store. Every case seeds
/// the AC-T6 table afresh in its own database.
/// </summary>
public sealed class LegalEntityApprovalBackfillTransferTests
{
    private const string Db = "diten_mdm_dl1_ac_t6";

    [Theory]
    [InlineData("R01")]
    [InlineData("R02")]
    [InlineData("R03")]
    [InlineData("R04")]
    [InlineData("R05")]
    [InlineData("R06")]
    [InlineData("R07")]
    [InlineData("R08")]
    [InlineData("R09")]
    [InlineData("R10")]
    public async Task Transfer_rule_holds_for_each_seed_row(string seedRow)
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);
        var mine = seed.Where(x => x.Row == seedRow).ToList();
        Assert.NotEmpty(mine);
        var before = await Kit.SnapshotAsync(database, mine);

        await Kit.RunAsync(provider);

        foreach (var row in mine)
        {
            var after = await Kit.RawRowAsync(database, row.Id);
            if (!row.Transferred)
            {
                Assert.Equal(before[row.Id], after);
                Assert.Empty(await Kit.ReceiptsOfAsync(database, row.Id));
                continue;
            }

            Kit.AssertTransferredOnly(before[row.Id], after);
            // The changed row still reads through the production repository and the unchanged strict type.
            var entity = await Kit.RepositoryOf(database, row.TenantId).GetByIdAsync(row.Id);
            Assert.NotNull(entity);
            Assert.Equal("APPROVED", LegalEntityMappings.ToLookupDto(entity!).ApprovalStatus);
            // R10 changes through tenant B's own run: its receipt is B's.
            var receipt = Assert.Single(await Kit.ReceiptsOfAsync(database, row.Id));
            Assert.Equal(Kit.Uuid(row.TenantId), receipt["TenantId"]);
        }
    }

    [Fact]
    public async Task Cross_tenant_command_before_the_run_is_not_applicable_and_changes_nothing()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);
        var row10 = Assert.Single(seed, x => x.Row == "R10");
        var before = await Kit.RawRowAsync(database, row10.Id);

        // No runner has run: row 10 is eligible, so only the tenant condition of the write keeps it unchanged.
        await using var scope = provider.CreateAsyncScope();
        var response = await scope.ServiceProvider.GetRequiredService<IMediator>()
            .Send(new BackfillLegacyLegalEntityApprovalStatusCommand(row10.Id, tenantA));

        Assert.False(response.IsSuccessful);
        Assert.Equal(409, response.StatusCode);
        Assert.Equal(Kit.NotApplicable, Assert.Single(response.Errors));
        var after = await Kit.RawRowAsync(database, row10.Id);
        Assert.Equal(before, after);
        Assert.True(Kit.StillEligible(after));
        Assert.False(after.Contains("ApprovalStatus"));
        Assert.Empty(await Kit.ReceiptsAsync(database));
    }

    [Fact]
    public async Task Second_run_changes_nothing_and_each_tenant_has_one_marker()
    {
        var forwarder = new BackfillRecordingForwarder();
        await using var provider = Kit.Provider(MdmTestMongo.ConnectionString, Db, forwarder);
        await Kit.ResetAsync(provider, Db);
        var database = Kit.Database(provider, Db);
        var tenantA = Guid.NewGuid();
        var tenantB = Guid.NewGuid();
        var seed = await Kit.SeedAc6Async(database, tenantA, tenantB);

        await Kit.RunAsync(provider);

        foreach (var (tenant, transferred) in new[] { (tenantA, 8), (tenantB, 1) })
        {
            var marker = Assert.Single(await Kit.MarkersOfAsync(database, tenant));
            Assert.Equal(BsonType.String, marker["_id"].BsonType);
            Assert.Equal($"{Kit.MarkerKey}:{tenant:D}", marker["_id"].AsString);
            Assert.Equal(BsonType.String, marker["Key"].BsonType);
            Assert.Equal(Kit.MarkerKey, marker["Key"].AsString);
            Assert.Equal(BsonType.Binary, marker["TenantId"].BsonType);
            Assert.Equal(BsonBinarySubType.UuidStandard, marker["TenantId"].AsBsonBinaryData.SubType);
            Assert.Equal(Kit.Uuid(tenant), marker["TenantId"]);
            Assert.Equal(BsonType.DateTime, marker["CompletedAtUtc"].BsonType);
            Assert.Equal(BsonType.Int32, marker["TransferredCount"].BsonType);
            Assert.Equal(transferred, marker["TransferredCount"].AsInt32);
        }

        var afterFirst = await Kit.SnapshotAsync(database, seed);
        var receiptsAfterFirst = (await Kit.ReceiptsAsync(database)).Count;
        Assert.Equal(9, receiptsAfterFirst);

        await Kit.RunAsync(provider);

        Assert.Equal(afterFirst, await Kit.SnapshotAsync(database, seed));
        Assert.Equal(receiptsAfterFirst, (await Kit.ReceiptsAsync(database)).Count);
        Assert.Single(await Kit.MarkersOfAsync(database, tenantA));
        Assert.Single(await Kit.MarkersOfAsync(database, tenantB));
    }
}
