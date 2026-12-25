using Diten.ProcurementService.Api.Tests.TestInfrastructure;
using Diten.ProcurementService.Application.Common;
using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using Diten.ProcurementService.Persistence;
using Diten.ProcurementService.Persistence.InvoiceMatch;
using Diten.ProcurementService.Persistence.Repositories;
using MongoDB.Bson;
using MongoDB.Driver;
using Xunit;

namespace Diten.ProcurementService.Api.Tests.InvoiceMatch;

/// <summary>
/// MOD-0143 DL-6 (sahip kararı Q-2; §8; inceleme F-2) — AC-X6 (a)…(m): the one-off job that closes the stale <c>Open</c>
/// exceptions left by the pre-DL-6 match, on a real replica set with data seeded straight into the stores. Each test starts
/// from an empty database.
/// </summary>
[Collection(ProcurementMongoCollection.Name)]
public sealed class StaleMatchExceptionCloserTests(ProcurementMongoReplicaSet mongo)
{
    private static readonly Guid TenantA = Guid.Parse("0a000000-0000-0000-0000-0000000000a1");
    private static readonly Guid TenantB = Guid.Parse("0b000000-0000-0000-0000-0000000000b1");
    private static readonly Guid Le1 = Guid.Parse("00000000-0000-0000-0001-000000000011");
    private static readonly Guid Le2 = Guid.Parse("00000000-0000-0000-0002-000000000022");
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 9, 0, 0, TimeSpan.Zero);

    private IMongoDatabase _db = null!;

    private IMongoCollection<Invoice> Invoices => _db.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName);

    private IMongoCollection<MatchException> Exceptions => _db.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);

    private StaleMatchExceptionCloser Job(int chunkSize = StaleMatchExceptionCloser.DefaultChunkSize, Func<StaleCloseAttempt, CancellationToken, Task>? beforeWrite = null) =>
        new(mongo.Client, _db, new FixedClock(Now), chunkSize, beforeWrite);

    private async Task InvoiceAsync(Guid tenant, Guid company, string invoiceId, InvoiceStatus status, string? exceptionId = null) =>
        await Invoices.InsertOneAsync(new Invoice
        {
            InvoiceId = invoiceId,
            SupplierId = "SUP-1",
            PoId = "PO-1",
            InvoiceNumber = "N-" + invoiceId,
            Currency = "TRY",
            Status = status,
            ExceptionId = exceptionId,
            IdempotencyKey = $"cap-{tenant:N}-{company:N}-{invoiceId}",
            TenantId = tenant,
            LegalEntityId = company
        });

    private async Task OpenAsync(Guid tenant, Guid company, string exceptionId, string invoiceId) =>
        await Exceptions.InsertOneAsync(new MatchException
        {
            ExceptionId = exceptionId,
            InvoiceId = invoiceId,
            PoId = "PO-1",
            ReasonCode = MatchExceptionReason.QtyMismatch,
            Status = MatchExceptionStatus.Open,
            TenantId = tenant,
            LegalEntityId = company
        });

    private async Task<MatchException> ExceptionAsync(Guid tenant, Guid company, string exceptionId) =>
        await Exceptions.Find(x => x.TenantId == tenant && x.LegalEntityId == company && x.ExceptionId == exceptionId).SingleAsync();

    private async Task<List<string>> SnapshotAsync() =>
        (await _db.GetCollection<BsonDocument>(InvoiceMatchIndexConfiguration.InvoiceCollectionName).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
        .Concat(await _db.GetCollection<BsonDocument>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
        .Select(d => d.ToJson()).OrderBy(x => x, StringComparer.Ordinal).ToList();

    private async Task<List<string>> InvoiceSnapshotAsync() =>
        (await _db.GetCollection<BsonDocument>(InvoiceMatchIndexConfiguration.InvoiceCollectionName).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
        .Select(d => d.ToJson()).OrderBy(x => x, StringComparer.Ordinal).ToList();

    /// <summary>
    /// The AC-X6 set in tenant A / company 1, plus the same invoice code in company 2 and in tenant B (each holding only its
    /// current exception): (a) Matched + Open → stale; (b) Exception pointing at EXC-C + orphan EXC-B → B stale; (c) EXC-C
    /// current; (d) ClearedForPayment + Open and Rejected + Open → stale; (e) EXC-F without invoice; (f) EXC-G, EXC-H current
    /// elsewhere. Stale: A, B, D, E (four).
    /// </summary>
    private async Task SeedAcX6Async()
    {
        _db = await mongo.FreshDatabaseAsync();
        await InvoiceAsync(TenantA, Le1, "INV-A", InvoiceStatus.Matched);
        await OpenAsync(TenantA, Le1, "EXC-A", "INV-A");
        await InvoiceAsync(TenantA, Le1, "INV-B", InvoiceStatus.Exception, "EXC-C");
        await OpenAsync(TenantA, Le1, "EXC-B", "INV-B");
        await OpenAsync(TenantA, Le1, "EXC-C", "INV-B");
        await InvoiceAsync(TenantA, Le1, "INV-D", InvoiceStatus.ClearedForPayment);
        await OpenAsync(TenantA, Le1, "EXC-D", "INV-D");
        await InvoiceAsync(TenantA, Le1, "INV-E", InvoiceStatus.Rejected);
        await OpenAsync(TenantA, Le1, "EXC-E", "INV-E");
        await OpenAsync(TenantA, Le1, "EXC-F", "INV-NONE");
        // (f) the same invoice code INV-A in another company and another tenant: there it is in Exception and EXC-G / EXC-H is current
        await InvoiceAsync(TenantA, Le2, "INV-A", InvoiceStatus.Exception, "EXC-G");
        await OpenAsync(TenantA, Le2, "EXC-G", "INV-A");
        await InvoiceAsync(TenantB, Le1, "INV-A", InvoiceStatus.Exception, "EXC-H");
        await OpenAsync(TenantB, Le1, "EXC-H", "INV-A");
        // D-04 information: one invoice still Matched (INV-A above) and one MatchedWithinTolerance
        await InvoiceAsync(TenantA, Le1, "INV-W", InvoiceStatus.MatchedWithinTolerance);
    }

    [Fact]
    public async Task ACX6_g_dry_run_counts_and_lists_and_writes_nothing()
    {
        await SeedAcX6Async();
        var before = await SnapshotAsync();

        var report = await Job().RunAsync(StaleCloseMode.DryRun);

        Assert.Equal(["EXC-A", "EXC-B", "EXC-D", "EXC-E"], report.Stale.Select(x => x.ExceptionId).Order(StringComparer.Ordinal).ToArray());
        Assert.Equal(InvoiceStatus.Matched, report.Stale.Single(x => x.ExceptionId == "EXC-A").InvoiceStatus);
        Assert.Equal("INV-B", report.Stale.Single(x => x.ExceptionId == "EXC-B").InvoiceId);
        Assert.Equal(3, report.Current);                                              // EXC-C, EXC-G, EXC-H
        Assert.Equal("EXC-F", Assert.Single(report.WithoutInvoice).ExceptionId);
        Assert.Null(report.WithoutInvoice[0].InvoiceStatus);
        Assert.Equal(0, report.Closed);
        Assert.Equal(8, report.OpenScanned);
        Assert.Equal(2, Assert.Single(report.MatchedNotCleared).Count);               // INV-A (Matched) + INV-W, tenant A company 1
        Assert.Equal(before, await SnapshotAsync());                                   // not one document changed (versions included)
    }

    [Fact]
    public async Task ACX6_a_to_f_h_i_j_apply_closes_only_the_stale_ones_then_verify_passes_and_a_second_apply_changes_nothing()
    {
        await SeedAcX6Async();
        var invoicesBefore = await InvoiceSnapshotAsync();

        var applied = await Job().RunAsync(StaleCloseMode.Apply);

        Assert.Equal(4, applied.Closed);
        Assert.Empty(applied.Conflicts);
        foreach (var code in new[] { "EXC-A", "EXC-B", "EXC-D", "EXC-E" })            // (a) (b) (d)
        {
            var closed = await ExceptionAsync(TenantA, Le1, code);
            Assert.Equal(MatchExceptionStatus.Resolved, closed.Status);
            Assert.Equal(MatchExceptionResolution.Superseded, closed.ResolutionDecision);
            Assert.Equal(StaleMatchExceptionCloser.MaintenanceMarker, closed.ResolvedBy);
            Assert.Equal(Now, closed.ResolvedAt);
            Assert.Null(closed.ResolutionNote);
            Assert.Null(closed.ResolveIdempotencyKey);
            Assert.Equal(1, closed.Version);
        }

        Assert.Equal(MatchExceptionStatus.Open, (await ExceptionAsync(TenantA, Le1, "EXC-C")).Status);   // (c) current
        Assert.Equal(MatchExceptionStatus.Open, (await ExceptionAsync(TenantA, Le1, "EXC-F")).Status);   // (e) no invoice
        Assert.Equal("EXC-F", Assert.Single(applied.WithoutInvoice).ExceptionId);
        Assert.Equal(MatchExceptionStatus.Open, (await ExceptionAsync(TenantA, Le2, "EXC-G")).Status);   // (f) another company
        Assert.Equal(MatchExceptionStatus.Open, (await ExceptionAsync(TenantB, Le1, "EXC-H")).Status);   // (f) another tenant
        Assert.Equal(invoicesBefore, await InvoiceSnapshotAsync());                                       // (i) invoices unchanged

        var verify = await Job().RunAsync(StaleCloseMode.Verify);                                         // (h)
        Assert.True(verify.Passed);
        Assert.Empty(verify.Stale);
        var second = await Job().RunAsync(StaleCloseMode.Apply);
        Assert.Equal(0, second.Closed);
        Assert.Empty(second.Stale);

        // (j) the default queue (status = Open) of company 1 shows only the current exception and the one without an invoice
        var queue = await new InvoiceMatchRepository(_db, new FixedTenant(TenantA, Le1)).ListPageAsync(
            new MatchExceptionListCriteria([], [MatchExceptionStatus.Open], null), new ServerListOrder(MatchExceptionListKeys.Default, false), new ServerListWindow(0, 50));
        Assert.Equal(["EXC-C", "EXC-F"], queue.Items.Select(x => x.ExceptionId).ToArray());
    }

    [Fact]
    public async Task ACX6_h_verify_fails_while_stale_exceptions_are_left()
    {
        await SeedAcX6Async();
        var verify = await Job().RunAsync(StaleCloseMode.Verify);
        Assert.False(verify.Passed);
        Assert.Equal(4, verify.Stale.Count);
    }

    [Fact]
    public async Task ACX6_k_one_invoice_whose_close_keeps_failing_stays_open_alone_and_a_second_apply_closes_it()
    {
        await SeedAcX6Async();
        // every attempt for INV-B: someone else writes its orphan exception first — a real version conflict
        var attempts = 0;
        var job = Job(beforeWrite: async (attempt, ct) =>
        {
            if (attempt.InvoiceId == "INV-B" && attempt.TenantId == TenantA)
            {
                attempts++;
                await Exceptions.UpdateOneAsync(x => x.ExceptionId == "EXC-B" && x.TenantId == TenantA, Builders<MatchException>.Update.Inc(x => x.Version, 1), cancellationToken: ct);
            }
        });

        var report = await job.RunAsync(StaleCloseMode.Apply);

        Assert.Equal(1 + StaleMatchExceptionCloser.MaxRetries, attempts);              // (l) four consecutive conflicts
        Assert.Equal(new StaleCloseConflict(TenantA, Le1, "INV-B"), Assert.Single(report.Conflicts));
        Assert.Equal(3, report.Closed);                                                // the others closed
        Assert.Equal(MatchExceptionStatus.Open, (await ExceptionAsync(TenantA, Le1, "EXC-B")).Status);
        Assert.Equal(MatchExceptionStatus.Resolved, (await ExceptionAsync(TenantA, Le1, "EXC-A")).Status);
        Assert.Equal(MatchExceptionStatus.Resolved, (await ExceptionAsync(TenantA, Le1, "EXC-E")).Status);
        Assert.False((await Job().RunAsync(StaleCloseMode.Verify)).Passed);

        var second = await Job().RunAsync(StaleCloseMode.Apply);                       // only what is left
        Assert.Equal(1, second.Closed);
        Assert.Equal("EXC-B", Assert.Single(second.Stale).ExceptionId);
        Assert.Equal(MatchExceptionStatus.Resolved, (await ExceptionAsync(TenantA, Le1, "EXC-B")).Status);
        Assert.True((await Job().RunAsync(StaleCloseMode.Verify)).Passed);
    }

    [Fact]
    public async Task ACX6_k_an_invoices_stale_exceptions_close_together_or_not_at_all()
    {
        _db = await mongo.FreshDatabaseAsync();
        await InvoiceAsync(TenantA, Le1, "INV-2", InvoiceStatus.Matched);
        await OpenAsync(TenantA, Le1, "EXC-21", "INV-2");
        await OpenAsync(TenantA, Le1, "EXC-22", "INV-2");
        // the SECOND exception's write conflicts on every attempt: the first one's close must roll back with it
        var job = Job(beforeWrite: async (attempt, ct) =>
            await Exceptions.UpdateOneAsync(x => x.ExceptionId == "EXC-22", Builders<MatchException>.Update.Inc(x => x.Version, 1), cancellationToken: ct));

        var report = await job.RunAsync(StaleCloseMode.Apply);

        Assert.Single(report.Conflicts);
        Assert.Equal(0, report.Closed);
        Assert.Equal(MatchExceptionStatus.Open, (await ExceptionAsync(TenantA, Le1, "EXC-21")).Status);
        Assert.Equal(0, (await ExceptionAsync(TenantA, Le1, "EXC-21")).Version);
    }

    [Fact]
    public async Task ACX6_l_a_single_conflict_is_retried_and_the_exception_closes()
    {
        await SeedAcX6Async();
        var bumped = false;
        var job = Job(beforeWrite: async (attempt, ct) =>
        {
            if (!bumped && attempt.InvoiceId == "INV-A" && attempt.TenantId == TenantA && attempt.LegalEntityId == Le1)
            {
                bumped = true;
                await Exceptions.UpdateOneAsync(x => x.ExceptionId == "EXC-A" && x.LegalEntityId == Le1, Builders<MatchException>.Update.Inc(x => x.Version, 1), cancellationToken: ct);
            }
        });

        var report = await job.RunAsync(StaleCloseMode.Apply);

        Assert.True(bumped);
        Assert.Empty(report.Conflicts);
        Assert.Equal(4, report.Closed);
        var closed = await ExceptionAsync(TenantA, Le1, "EXC-A");
        Assert.Equal(MatchExceptionStatus.Resolved, closed.Status);
        Assert.Equal(2, closed.Version);                                               // the outside write + the close
    }

    [Fact]
    public async Task ACX6_m_chunked_dry_run_counts_the_same_as_one_chunk_and_reports_progress()
    {
        await SeedAcX6Async();

        var whole = await Job().RunAsync(StaleCloseMode.DryRun);
        var chunked = await Job(chunkSize: 2).RunAsync(StaleCloseMode.DryRun);

        Assert.Equal(whole.Stale.Select(x => x.ExceptionId).Order(StringComparer.Ordinal), chunked.Stale.Select(x => x.ExceptionId).Order(StringComparer.Ordinal));
        Assert.Equal(whole.Current, chunked.Current);
        Assert.Equal(whole.WithoutInvoice.Count, chunked.WithoutInvoice.Count);
        // tenant A company 1 has five invoice codes with Open exceptions (A, B, D, E, NONE) → three chunks of two
        Assert.Equal(["INV-B", "INV-E", "INV-NONE"], chunked.Progress.Where(p => p.TenantId == TenantA && p.LegalEntityId == Le1).Select(p => p.LastInvoiceId).ToArray());
        Assert.Single(whole.Progress, p => p.TenantId == TenantA && p.LegalEntityId == Le1);

        var applied = await Job(chunkSize: 2).RunAsync(StaleCloseMode.Apply);
        Assert.Equal(4, applied.Closed);
        Assert.True((await Job().RunAsync(StaleCloseMode.Verify)).Passed);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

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
}
