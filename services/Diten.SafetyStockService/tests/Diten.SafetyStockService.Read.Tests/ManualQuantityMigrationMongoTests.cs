using Diten.SafetyStockService.Application;
using Diten.SafetyStockService.Application.Features.ManualQuantities;
using Diten.SafetyStockService.Application.Features.ManualQuantities.Commands;
using Diten.SafetyStockService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;
using static Diten.SafetyStockService.Read.Tests.K1Series;

namespace Diten.SafetyStockService.Read.Tests;

/// <summary>
/// MOD-0191 DL-2 — the one-time K1 migration (§23.3) on a real replica set: AC-S16, AC-S17 (a)–(e), AC-S22 (migration),
/// AC-S38 (a). The migration marker is service-wide, so every test owns a FIXED-name database and drops it first. r1 data
/// is seeded through the production r1 write path (which needs a Completed marker), then the marker is removed: that is
/// the database an r2 service meets on its first start.
/// </summary>
public sealed class ManualQuantityMigrationMongoTests
{
    private static readonly DateOnly From = new(2026, 10, 5);
    private static readonly DateOnly Until = new(2026, 10, 11);
    private static readonly DateOnly InRange = new(2026, 10, 8);
    private static ManualClock SeedClock() => new(new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero));
    private static readonly DateTimeOffset MigrationStart = new(2026, 10, 1, 10, 0, 0, TimeSpan.Zero);
    private const string Held = "safety-stock.migration-k1-series-held";
    private const string Migrated = "safety-stock.manual-quantity-activated-by-migration";

    [PolicyMutationMongoFact]
    public async Task AC_S16_FourSeedClasses_ReadTheSameOrBetterAfterTheMigration()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s16");
        var clock = SeedClock();
        // (i) r1: 200 before → 200 after, same values.
        var plain = await StartAsync(context, clock);
        var plainRecord = await plain.ApprovedAsync(From, Until, 7m);
        // (ii) r1: 503 before only because the policy has a newer revision (r1 :228-229) → 200 after, own revision.
        var advanced = new List<(K1Series Series, ManualQuantityReceipt Record, Guid OwnRevision)>();
        foreach (var steps in new[]
                 {
                     new[] { PolicyOperation.Revise },
                     new[] { PolicyOperation.Revise, PolicyOperation.Submit },
                     new[] { PolicyOperation.Revise, PolicyOperation.Submit, PolicyOperation.Approve },
                     new[] { PolicyOperation.Revise, PolicyOperation.Submit, PolicyOperation.Reject }
                 })
        {
            var series = await StartAsync(context, clock);
            var record = await series.ApprovedAsync(From, Until, 8m);
            foreach (var step in steps) await series.PolicyAsync(step, 7);
            Assert.NotEqual(record.PolicyRevisionId, series.Policy.RevisionId);
            advanced.Add((series, record, record.PolicyRevisionId));
        }
        // (iii) r1: 503 before because of the trail → 503 inside the hold range after.
        var broken = await StartAsync(context, clock);
        var brokenRecord = await broken.ApprovedAsync(From, Until, 9m);
        await TamperApprovalAsync(broken, brokenRecord);
        // (iv) r1: 404 before → 404 after.
        var empty = await StartAsync(context, clock);

        var status = await MigrateAsync(context, clock);

        Assert.Equal(MigrationK1Health.CompletedWithHeldSeries, status.Health);
        Assert.Equal((5L, 1, 1), (status.ConvertedCount, status.HeldSeriesCount, status.HeldRecordCount));
        var read = await plain.ReadAsync(InRange);
        Assert.Equal(ManualQuantityStatus.Found, read.Status);
        Assert.Equal((7m, "EA", From, Until, plainRecord.PolicyRevisionId, 4L),
            (read.Value!.Quantity, read.Value.BaseUomId, read.Value.EffectiveFrom, read.Value.EffectiveUntil,
                read.Value.PolicyRevisionId, read.Value.Version));
        await AssertMigratedAsync(plain, plainRecord);
        foreach (var (series, record, ownRevision) in advanced)
        {
            var after = await series.ReadAsync(InRange);
            Assert.Equal(ManualQuantityStatus.Found, after.Status);
            Assert.Equal((8m, "EA", From, Until, ownRevision),
                (after.Value!.Quantity, after.Value.BaseUomId, after.Value.EffectiveFrom, after.Value.EffectiveUntil,
                    after.Value.PolicyRevisionId));
            await AssertMigratedAsync(series, record);
        }
        Assert.Equal(ManualQuantityStatus.Unavailable, (await broken.ReadAsync(InRange)).Status);
        Assert.Equal(ManualQuantityStates.Approved, (await broken.DocumentAsync(brokenRecord.Id)).State);
        Assert.Equal(ManualQuantityStatus.NotFound, (await empty.ReadAsync(InRange)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S17a_SecondStart_LeavesARecordApprovedAfterTheMigrationApproved_AndChangesNothing()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s17a");
        var clock = SeedClock();
        var series = await StartAsync(context, clock);
        await series.ApprovedAsync(From, Until);
        Assert.Equal(MigrationK1Health.Completed, (await MigrateAsync(context, clock)).Health);

        clock.Now = MigrationStart.AddHours(2);
        var later = await series.ApprovedAsync(new DateOnly(2026, 10, 19), new DateOnly(2026, 10, 25));
        var marker = (await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstAsync()).ToBsonDocument();
        var rows = await context.Audit.CountDocumentsAsync(FilterDefinition<PolicyAuditDocument>.Empty);
        var holds = await context.MigrationHolds.CountDocumentsAsync(FilterDefinition<ManualQuantityMigrationHoldDocument>.Empty);

        clock.Now = MigrationStart.AddHours(3);
        await MigrateAsync(context, clock);

        var document = await series.DocumentAsync(later.Id);
        Assert.Equal((ManualQuantityStates.Approved, 3L, (string?)null), (document.State, document.Version, document.ActivationSource));
        Assert.Equal(rows, await context.Audit.CountDocumentsAsync(FilterDefinition<PolicyAuditDocument>.Empty));
        Assert.Equal(holds, await context.MigrationHolds.CountDocumentsAsync(FilterDefinition<ManualQuantityMigrationHoldDocument>.Empty));
        Assert.Equal(marker, (await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstAsync()).ToBsonDocument());
        Assert.Equal(ManualQuantityStatus.NotFound, (await series.ReadAsync(new DateOnly(2026, 10, 20))).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S17b_UntilTheMarkerIsCompleted_ReadsAndWritesAnswerUnavailable()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s17b");
        var clock = SeedClock();
        var series = await StartAsync(context, clock);
        var record = await series.ApprovedAsync(From, Until);
        await context.Migrations.DeleteOneAsync(d => d.Id == MigrationK1.DocumentId);

        foreach (var state in new string?[] { null, MigrationK1.Running })
        {
            if (state is not null)
                await context.Migrations.InsertOneAsync(new SafetyStockMigrationDocument
                    { Id = MigrationK1.DocumentId, State = state, StartedAtUtc = MigrationStart.UtcDateTime });
            Assert.Equal(ManualQuantityStatus.Unavailable, (await series.ReadAsync(InRange)).Status);
            Assert.Equal(ManualQuantityStatus.Unavailable, (await series.ActivateAsync(record)).Status);
            Assert.Equal(ManualQuantityStatus.Unavailable, (await series.CreateAsync(From, Until)).Status);
            Assert.Equal(MigrationK1Health.NotCompleted, (await series.Store.ReadMigrationStatusAsync(default)).Health);
        }

        Assert.Equal(MigrationK1Health.Completed, (await MigrateAsync(context, clock)).Health);
        Assert.Equal(ManualQuantityStatus.Found, (await series.ReadAsync(InRange)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S17c_ABrokenSeriesIsHeld_TheMigrationCompletes_AndReadsAroundTheHoldStayNormal()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s17c");
        var clock = SeedClock();
        var heldSeries = await StartAsync(context, clock);
        var good = await heldSeries.ApprovedAsync(From, Until, 5m);
        var bad = await heldSeries.ApprovedAsync(new DateOnly(2026, 10, 19), new DateOnly(2026, 10, 25), 6m);
        await TamperApprovalAsync(heldSeries, bad);
        var other = await StartAsync(context, clock);
        await other.ApprovedAsync(new DateOnly(2026, 10, 19), new DateOnly(2026, 10, 25), 4m);
        var waiting = await StartAsync(context, clock);

        var status = await MigrateAsync(context, clock);

        Assert.Equal((MigrationK1Health.CompletedWithHeldSeries, 1, 2), (status.Health, status.HeldSeriesCount, status.HeldRecordCount));
        var marker = await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstAsync();
        Assert.Equal((MigrationK1.Completed, 1, 2), (marker.State, marker.HeldSeriesCount, marker.HeldRecordCount));
        var hold = await context.MigrationHolds.Find(h => h.TenantId == heldSeries.Tenant.ToString("D")).SingleAsync();
        Assert.Equal((heldSeries.Company.ToString("D"), heldSeries.Sku.ToString("D"), heldSeries.Warehouse.ToString("D"),
                "trail-integrity", (DateTime?)null),
            (hold.LegalEntityId, hold.SkuId, hold.WarehouseId, hold.ReasonCode, hold.ClearedAtUtc));
        Assert.Equal(new[] { good.Id.ToString("D"), bad.Id.ToString("D") }.Order(), hold.Records.Select(r => r.QuantityId).Order());
        var rawHold = await context.MigrationHolds.Database.GetCollection<BsonDocument>("manual_quantity_migration_holds")
            .Find(new BsonDocument("_id", hold.Id)).FirstAsync();
        // Counts and identifiers only: no quantity value in the hold document.
        Assert.DoesNotContain(rawHold.Names, name => name.Contains("Quantity", StringComparison.Ordinal) && name != "Records");
        Assert.All(rawHold["Records"].AsBsonArray, range => Assert.Equal(
            new[] { "EffectiveFromUtc", "EffectiveUntilUtc", "QuantityId" }, range.AsBsonDocument.Names.Order()));
        var row = await context.Audit.Find(a => a.Operation == Held && a.RevisionId == hold.Id).SingleAsync();
        Assert.Equal((heldSeries.Tenant.ToString("D"), heldSeries.Company.ToString("D"), MigrationK1.SystemActor,
                heldSeries.Sku.ToString("D"), "trail-integrity", (decimal?)null),
            (row.TenantId, row.LegalEntityId, row.ActorId, row.SkuId, row.ReasonCode, row.Quantity));
        Assert.Equal(hold.Records.Select(r => r.QuantityId).Order(), row.SubjectIds!.Order());
        Assert.Equal((ManualQuantityStates.Approved, ManualQuantityStates.Approved),
            ((await heldSeries.DocumentAsync(good.Id)).State, (await heldSeries.DocumentAsync(bad.Id)).State));

        Assert.Equal(ManualQuantityStatus.Unavailable, (await heldSeries.ReadAsync(new DateOnly(2026, 10, 20))).Status);
        Assert.Equal(ManualQuantityStatus.Unavailable, (await heldSeries.ReadAsync(InRange)).Status);
        Assert.Equal(ManualQuantityStatus.NotFound, (await heldSeries.ReadAsync(new DateOnly(2026, 10, 15))).Status);
        Assert.Equal(ManualQuantityStatus.NotFound, (await heldSeries.ReadAsync(new DateOnly(2026, 10, 28))).Status);
        Assert.Equal(ManualQuantityStatus.Found, (await other.ReadAsync(new DateOnly(2026, 10, 20))).Status);
        clock.Now = MigrationStart.AddHours(1);
        await waiting.ApprovedAsync(new DateOnly(2026, 10, 19), new DateOnly(2026, 10, 25));
        Assert.Equal(ManualQuantityStatus.NotFound, (await waiting.ReadAsync(new DateOnly(2026, 10, 20))).Status);

        // Repair is operations' work (§20 item 15); the next start retries only the held ids and closes the hold.
        await heldSeries.Context.Audit.UpdateOneAsync(a => a.RevisionId == bad.Id.ToString("D") &&
                a.Operation == "safety-stock.manual-quantity-approved",
            Builders<PolicyAuditDocument>.Update.Set(a => a.ActorId, heldSeries.Reviewer.ToString("D")));
        var retried = await MigrateAsync(context, clock);
        Assert.Equal((MigrationK1Health.Completed, 0, 0, 3L),
            (retried.Health, retried.HeldSeriesCount, retried.HeldRecordCount, retried.ConvertedCount));
        Assert.NotNull((await context.MigrationHolds.Find(h => h.Id == hold.Id).SingleAsync()).ClearedAtUtc);
        Assert.Equal(6m, (await heldSeries.ReadAsync(new DateOnly(2026, 10, 20))).Value?.Quantity);
        Assert.Equal(ManualQuantityStates.Approved, (await waiting.Context.ManualQuantities
            .Find(q => q.TenantId == waiting.Tenant.ToString("D")).SingleAsync()).State);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S17d_ARunningMarkerResumes_AndKeepsItsStartedAt()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s17d");
        var clock = SeedClock();
        var before = await StartAsync(context, clock);
        var early = await before.ApprovedAsync(From, Until);
        var startedAt = MigrationStart.UtcDateTime.AddHours(-1);
        clock.Now = MigrationStart.AddMinutes(-30); // approved after the interrupted run started
        var after = await StartAsync(context, clock);
        var late = await after.ApprovedAsync(From, Until);
        await context.Migrations.DeleteOneAsync(d => d.Id == MigrationK1.DocumentId);
        await context.Migrations.InsertOneAsync(new SafetyStockMigrationDocument
            { Id = MigrationK1.DocumentId, State = MigrationK1.Running, StartedAtUtc = startedAt });

        clock.Now = MigrationStart;
        Assert.Equal(MigrationK1Health.Completed, (await MigrateAsync(context, clock)).Health);

        var marker = await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstAsync();
        Assert.Equal((MigrationK1.Completed, startedAt), (marker.State, marker.StartedAtUtc));
        Assert.Equal(ManualQuantityStates.Active, (await before.DocumentAsync(early.Id)).State);
        Assert.Equal(ManualQuantityStates.Approved, (await after.DocumentAsync(late.Id)).State);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S17e_WhenTheHoldCannotBeWritten_TheMarkerStaysRunning_AndReadsStayUnavailable()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s17e");
        var clock = SeedClock();
        var broken = await StartAsync(context, clock);
        await TamperApprovalAsync(broken, await broken.ApprovedAsync(From, Until));
        var healthy = await StartAsync(context, clock);
        await healthy.ApprovedAsync(From, Until);
        await context.Migrations.DeleteOneAsync(d => d.Id == MigrationK1.DocumentId);
        clock.Now = MigrationStart;
        var failingHold = new ManualQuantityMongoStore(context,
            new ThrowingAuditAppender(context, row => row.Operation == Held), clock);

        Assert.Equal(MigrationK1Health.NotCompleted,
            (await failingHold.ExecuteAsync(new MigrateApprovedQuantitiesCommand(), default)).Health);

        Assert.Equal(MigrationK1.Running, (await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstAsync()).State);
        Assert.Equal(0, await context.MigrationHolds.CountDocumentsAsync(FilterDefinition<ManualQuantityMigrationHoldDocument>.Empty));
        Assert.Equal(ManualQuantityStatus.Unavailable, (await healthy.ReadAsync(InRange)).Status);
        Assert.Equal(ManualQuantityStatus.Unavailable, (await broken.ReadAsync(InRange)).Status);

        Assert.Equal(MigrationK1Health.CompletedWithHeldSeries, (await MigrateAsync(context, clock, prepared: true)).Health);
        Assert.Equal(ManualQuantityStatus.Found, (await healthy.ReadAsync(InRange)).Status);
        Assert.Equal(ManualQuantityStatus.Unavailable, (await broken.ReadAsync(InRange)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S22_MigrationTrailRowFailure_RollsTheSeriesBack()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s22");
        var clock = SeedClock();
        var series = await StartAsync(context, clock);
        var first = await series.ApprovedAsync(From, Until);
        var second = await series.ApprovedAsync(new DateOnly(2026, 10, 12), new DateOnly(2026, 10, 18));
        await context.Migrations.DeleteOneAsync(d => d.Id == MigrationK1.DocumentId);
        clock.Now = MigrationStart;
        var failingRow = new ManualQuantityMongoStore(context,
            new ThrowingAuditAppender(context, row => row.Operation == Migrated), clock);

        await failingRow.ExecuteAsync(new MigrateApprovedQuantitiesCommand(), default);

        foreach (var record in new[] { first, second })
        {
            var document = await series.DocumentAsync(record.Id);
            Assert.Equal((ManualQuantityStates.Approved, 3L, (string?)null), (document.State, document.Version, document.ActivatedBy));
            Assert.Equal(3, await series.TrailCountAsync(record.Id));
        }
        Assert.Equal(0, await context.Audit.CountDocumentsAsync(a => a.Operation == Migrated));
        Assert.Equal("unexpected-error", (await context.MigrationHolds.Find(h => h.TenantId == series.Tenant.ToString("D"))
            .SingleAsync()).ReasonCode);
        Assert.Equal(ManualQuantityStatus.Unavailable, (await series.ReadAsync(InRange)).Status);
    }

    [PolicyMutationMongoFact]
    public async Task AC_S38a_EachTenantMigratesInItsOwnScope_AHoldInOneTenantDoesNotTouchTheOther()
    {
        var context = await R1DatabaseAsync("DitenERPTests_mod0191_k1_s38");
        var clock = SeedClock();
        // Same company, SKU and warehouse identifiers in two tenants: only the tenant separates the series.
        var (company, sku, warehouse) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var first = await StartAsync(context, clock, company: company, sku: sku, warehouse: warehouse);
        var second = await StartAsync(context, clock, company: company, sku: sku, warehouse: warehouse);
        await TamperApprovalAsync(first, await first.ApprovedAsync(From, Until, 3m));
        var kept = await second.ApprovedAsync(From, Until, 4m);

        await MigrateAsync(context, clock);

        Assert.Equal(ManualQuantityStatus.Unavailable, (await first.ReadAsync(InRange)).Status);
        var read = await second.ReadAsync(InRange);
        Assert.Equal((ManualQuantityStatus.Found, 4m), (read.Status, read.Value?.Quantity));
        var hold = await context.MigrationHolds.Find(FilterDefinition<ManualQuantityMigrationHoldDocument>.Empty).SingleAsync();
        Assert.Equal((first.Tenant.ToString("D"), company.ToString("D")), (hold.TenantId, hold.LegalEntityId));
        Assert.Equal(first.Tenant.ToString("D"), (await context.Audit.Find(a => a.Operation == Held).SingleAsync()).TenantId);
        var migrated = await context.Audit.Find(a => a.Operation == Migrated).SingleAsync();
        Assert.Equal((second.Tenant.ToString("D"), company.ToString("D"), kept.Id.ToString("D")),
            (migrated.TenantId, migrated.LegalEntityId, migrated.RevisionId));
    }

    private static async Task<SafetyStockMongoContext> R1DatabaseAsync(string database)
    {
        var context = PolicyMutationMongoTests.Context(database);
        await context.Client.DropDatabaseAsync(database);
        // The r1 write path refuses writes until the marker is Completed; seed r1 data under a Completed marker that the
        // migration step removes again (MigrateAsync), so the migration meets an r1 database without a marker.
        await context.Migrations.InsertOneAsync(new SafetyStockMigrationDocument
            { Id = MigrationK1.DocumentId, State = MigrationK1.Completed });
        return context;
    }

    private static async Task<MigrationK1Result> MigrateAsync(SafetyStockMongoContext context, ManualClock clock,
        bool prepared = false)
    {
        var marker = await context.Migrations.Find(d => d.Id == MigrationK1.DocumentId).FirstOrDefaultAsync();
        if (!prepared && marker is { State: MigrationK1.Completed, CompletedAtUtc: null })
        {
            await context.Migrations.DeleteOneAsync(d => d.Id == MigrationK1.DocumentId);
            if (clock.Now < MigrationStart) clock.Now = MigrationStart;
        }
        return await new ManualQuantityMongoStore(context, new PolicyAuditAppender(context), clock)
            .ExecuteAsync(new MigrateApprovedQuantitiesCommand(), default);
    }

    private static Task TamperApprovalAsync(K1Series series, ManualQuantityReceipt record) =>
        series.Context.Audit.UpdateOneAsync(a => a.RevisionId == record.Id.ToString("D") &&
                a.Operation == "safety-stock.manual-quantity-approved",
            Builders<PolicyAuditDocument>.Update.Set(a => a.ActorId, Guid.NewGuid().ToString("D")));

    private static async Task AssertMigratedAsync(K1Series series, ManualQuantityReceipt record)
    {
        var document = await series.DocumentAsync(record.Id);
        Assert.Equal((ManualQuantityStates.Active, 4L, MigrationK1.SystemActor, ManualQuantityActivationSources.MigrationK1),
            (document.State, document.Version, document.ActivatedBy, document.ActivationSource));
        var row = await series.Context.Audit.Find(a => a.RevisionId == record.Id.ToString("D") && a.Operation == Migrated)
            .SingleAsync();
        Assert.Equal((series.Tenant.ToString("D"), series.Company.ToString("D"), MigrationK1.SystemActor,
                ManualQuantityActivationSources.MigrationK1, 3L, 4L),
            (row.TenantId, row.LegalEntityId, row.ActorId, row.ActivationSource, row.PreviousVersion, row.NextVersion));
        Assert.Equal(4, await series.TrailCountAsync(record.Id));
    }
}
