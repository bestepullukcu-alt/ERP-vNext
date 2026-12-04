using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.InvoiceMatch;

public enum StaleCloseMode
{
    /// <summary>Counts and lists the stale <c>Open</c> exceptions (chunk by chunk); writes nothing.</summary>
    DryRun,

    /// <summary>Closes the stale ones — one short Mongo transaction per invoice, version-conditional; a second run changes nothing.</summary>
    Apply,

    /// <summary>Counts again; passes only when no stale <c>Open</c> exception is left.</summary>
    Verify
}

/// <summary>One <c>Open</c> exception the job looked at: whose it is, its invoice and that invoice's state (null = no invoice found).</summary>
public sealed record StaleExceptionRow(Guid TenantId, Guid LegalEntityId, string ExceptionId, string InvoiceId, MatchExceptionReason ReasonCode,
    InvoiceStatus? InvoiceStatus);

/// <summary>An invoice whose stale exceptions could not be closed after the retries — "çakışma — yeniden koşulacak".</summary>
public sealed record StaleCloseConflict(Guid TenantId, Guid LegalEntityId, string InvoiceId);

/// <summary>Progress after each chunk: the last invoice code handled in that tenant + company.</summary>
public sealed record StaleCloseProgress(Guid TenantId, Guid LegalEntityId, string LastInvoiceId);

/// <summary>D-04 information (not touched by the job): invoices still <c>Matched</c> / <c>MatchedWithinTolerance</c> from before DL-6.</summary>
public sealed record MatchedNotClearedCount(Guid TenantId, Guid LegalEntityId, long Count);

/// <summary>One write attempt for one invoice (the test seam sees it inside the transaction, before the writes).</summary>
public sealed record StaleCloseAttempt(Guid TenantId, Guid LegalEntityId, string InvoiceId, int Attempt);

/// <summary>The job's report: codes and states only — no amounts, notes or personal data.</summary>
public sealed class StaleCloseReport
{
    public StaleCloseMode Mode { get; init; }
    public int OpenScanned { get; init; }

    /// <summary>The stale <c>Open</c> exceptions found (dry-run / verify), or the ones the run tried to close (apply).</summary>
    public IReadOnlyList<StaleExceptionRow> Stale { get; init; } = [];

    /// <summary>The invoice's current exception (<c>Exception</c> invoice pointing at it): not stale, not touched.</summary>
    public int Current { get; init; }

    /// <summary>Open exceptions whose invoice is not found in their tenant + company (deleted or never there): not closed, listed apart.</summary>
    public IReadOnlyList<StaleExceptionRow> WithoutInvoice { get; init; } = [];

    public int Closed { get; init; }
    public IReadOnlyList<StaleCloseConflict> Conflicts { get; init; } = [];
    public IReadOnlyList<StaleCloseProgress> Progress { get; init; } = [];
    public IReadOnlyList<MatchedNotClearedCount> MatchedNotCleared { get; init; } = [];

    public bool Passed => Mode != StaleCloseMode.Verify || (Stale.Count == 0 && Conflicts.Count == 0);
}

/// <summary>
/// MOD-0143 DL-6 (sahip kararı Q-2; §8 "bayat Open istisnalar"; inceleme F-2) — the one-off maintenance job that closes the
/// <c>Open</c> exceptions left stale by the pre-DL-6 match (which never closed the earlier exception). Not a command and not
/// an HTTP endpoint: no permission, no central-audit row (sahip kararı J-3 — the trail is this report, the slice acceptance
/// record and <see cref="MaintenanceMarker"/> in <c>ResolvedBy</c>). Pattern: MOD-0140 DL-2 <c>SupplierTenantMigration</c>
/// (same modes, same way of running — a class run by its caller; no runner exists in the service for either).
/// <para><b>Stale</b> (Y-2's "earlier Open exception"): an <c>Open</c> exception whose invoice (same tenant + company, live,
/// <c>InvoiceId</c> equal) is (i) not in <c>Exception</c> any more, or (ii) in <c>Exception</c> but its <c>ExceptionId</c> points
/// at another exception (a newer one, or an orphan of a failed invoice write). The exception the invoice points at is current
/// and untouched; an exception without an invoice is listed, not closed.</para>
/// <para><b>Close</b>: <c>Status = Resolved</c>, <c>ResolutionDecision = superseded</c>, <c>ResolvedAt</c> = the job's clock (UTC),
/// <c>ResolvedBy</c> = <see cref="MaintenanceMarker"/>, note and resolve key empty; the invoice is not changed.</para>
/// <para><b>Chunks and transactions</b> (F-2): per tenant + company, the invoices in <c>InvoiceId</c> order, <see cref="ChunkSize"/>
/// at a time; each invoice's stale exceptions close in their OWN short transaction, version-conditional — all or none. On a
/// version conflict the invoice is read again and retried up to <see cref="MaxRetries"/> times; still failing, it goes to
/// <see cref="StaleCloseReport.Conflicts"/> and the job carries on — a second <c>apply</c> handles only what is left.
/// Every read and write is scoped to the tenant + company + live records.</para>
/// </summary>
public sealed class StaleMatchExceptionCloser
{
    public const string MaintenanceMarker = "system:MOD-0143-DL6-stale-close";
    public const int DefaultChunkSize = 100;
    public const int MaxRetries = 3;

    private readonly IMongoClient _client;
    private readonly IMongoDatabase _database;
    private readonly TimeProvider _clock;
    private readonly Func<StaleCloseAttempt, CancellationToken, Task>? _beforeWrite;

    public StaleMatchExceptionCloser(IMongoClient client, IMongoDatabase database, TimeProvider? clock = null, int chunkSize = DefaultChunkSize,
        Func<StaleCloseAttempt, CancellationToken, Task>? beforeWrite = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(chunkSize, 1);
        _client = client;
        _database = database;
        _clock = clock ?? TimeProvider.System;
        ChunkSize = chunkSize;
        _beforeWrite = beforeWrite;
    }

    public int ChunkSize { get; }

    private IMongoCollection<Invoice> Invoices => _database.GetCollection<Invoice>(InvoiceMatchIndexConfiguration.InvoiceCollectionName);

    private IMongoCollection<MatchException> Exceptions =>
        _database.GetCollection<MatchException>(InvoiceMatchIndexConfiguration.MatchExceptionCollectionName);

    public async Task<StaleCloseReport> RunAsync(StaleCloseMode mode, CancellationToken ct = default)
    {
        var e = Builders<MatchException>.Filter;
        var openKeys = await Exceptions
            .Find(e.And(e.Eq(x => x.Status, MatchExceptionStatus.Open), e.Eq(x => x.IsDeleted, false), e.Ne(x => x.TenantId, null), e.Ne(x => x.LegalEntityId, null)))
            .Project(x => new { x.TenantId, x.LegalEntityId, x.InvoiceId })
            .ToListAsync(ct);

        var stale = new List<StaleExceptionRow>();
        var withoutInvoice = new List<StaleExceptionRow>();
        var conflicts = new List<StaleCloseConflict>();
        var progress = new List<StaleCloseProgress>();
        int current = 0, closed = 0;

        foreach (var scope in openKeys.GroupBy(k => (Tenant: k.TenantId!.Value, Company: k.LegalEntityId!.Value)).OrderBy(g => g.Key.Tenant).ThenBy(g => g.Key.Company))
        {
            var invoiceIds = scope.Select(k => k.InvoiceId).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToList();
            foreach (var chunk in invoiceIds.Chunk(ChunkSize))
            {
                var invoices = await ReadInvoicesAsync(scope.Key.Tenant, scope.Key.Company, chunk, ct);
                var open = await ReadOpenAsync(scope.Key.Tenant, scope.Key.Company, chunk, ct);

                foreach (var byInvoice in open.GroupBy(x => x.InvoiceId, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
                {
                    invoices.TryGetValue(byInvoice.Key, out var invoice);
                    var found = Classify(invoice, byInvoice.ToList(), out var staleOfInvoice);
                    current += found.Current;
                    withoutInvoice.AddRange(found.WithoutInvoice);
                    if (staleOfInvoice.Count == 0)
                    {
                        continue;
                    }

                    stale.AddRange(staleOfInvoice.Select(x => Row(x, invoice)));
                    if (mode != StaleCloseMode.Apply)
                    {
                        continue;
                    }

                    var done = await CloseInvoiceAsync(scope.Key.Tenant, scope.Key.Company, byInvoice.Key, staleOfInvoice, ct);
                    if (done is null)
                    {
                        conflicts.Add(new StaleCloseConflict(scope.Key.Tenant, scope.Key.Company, byInvoice.Key));
                    }
                    else
                    {
                        closed += done.Value;
                    }
                }

                progress.Add(new StaleCloseProgress(scope.Key.Tenant, scope.Key.Company, chunk[^1]));
            }
        }

        return new StaleCloseReport
        {
            Mode = mode,
            OpenScanned = openKeys.Count,
            Stale = stale,
            Current = current,
            WithoutInvoice = withoutInvoice,
            Closed = closed,
            Conflicts = conflicts,
            Progress = progress,
            MatchedNotCleared = await CountMatchedNotClearedAsync(ct)
        };
    }

    /// <summary>Splits one invoice's Open exceptions: stale (returned), current (counted) and — no invoice — listed apart.</summary>
    private static (int Current, List<StaleExceptionRow> WithoutInvoice) Classify(Invoice? invoice, List<MatchException> open, out List<MatchException> staleOfInvoice)
    {
        staleOfInvoice = [];
        if (invoice is null)
        {
            return (0, open.Select(x => Row(x, null)).ToList());
        }

        var current = 0;
        foreach (var exception in open)
        {
            var isCurrent = invoice.Status == InvoiceStatus.Exception
                && string.Equals(invoice.ExceptionId, exception.ExceptionId, StringComparison.Ordinal);
            if (isCurrent)
            {
                current++;
            }
            else
            {
                staleOfInvoice.Add(exception);
            }
        }

        return (current, []);
    }

    /// <summary>
    /// One invoice: its stale exceptions closed in one short transaction (all or none), retried up to <see cref="MaxRetries"/>
    /// times after a version conflict with the invoice and its exceptions read again. Null = still conflicting.
    /// </summary>
    private async Task<int?> CloseInvoiceAsync(Guid tenant, Guid company, string invoiceId, List<MatchException> staleOfInvoice, CancellationToken ct)
    {
        for (var attempt = 0; ; attempt++)
        {
            if (attempt > 0)
            {
                (await ReadInvoicesAsync(tenant, company, [invoiceId], ct)).TryGetValue(invoiceId, out var invoice);
                Classify(invoice, await ReadOpenAsync(tenant, company, [invoiceId], ct), out staleOfInvoice);
                if (invoice is null || staleOfInvoice.Count == 0)
                {
                    return 0;
                }
            }

            try
            {
                var targets = staleOfInvoice;
                using var session = await _client.StartSessionAsync(cancellationToken: ct);
                return await session.WithTransactionAsync(async (s, token) =>
                {
                    if (_beforeWrite is not null)
                    {
                        await _beforeWrite(new StaleCloseAttempt(tenant, company, invoiceId, attempt), token);
                    }

                    var at = _clock.GetUtcNow();
                    foreach (var exception in targets)
                    {
                        var result = await Exceptions.UpdateOneAsync(s, Closable(tenant, company, exception), Close(at), cancellationToken: token);
                        if (result.ModifiedCount == 0)
                        {
                            throw new StaleCloseConflictException();
                        }
                    }

                    return targets.Count;
                }, cancellationToken: ct);
            }
            catch (Exception e) when (attempt < MaxRetries && IsConflict(e))
            {
                // read again and retry
            }
            catch (Exception e) when (IsConflict(e))
            {
                return null;
            }
        }
    }

    private static bool IsConflict(Exception e) =>
        e is StaleCloseConflictException || (e is MongoException m && m.HasErrorLabel("TransientTransactionError"));

    private async Task<Dictionary<string, Invoice>> ReadInvoicesAsync(Guid tenant, Guid company, IReadOnlyCollection<string> invoiceIds, CancellationToken ct)
    {
        var f = Builders<Invoice>.Filter;
        var invoices = await Invoices.Find(f.And(
                f.Eq(x => x.TenantId, (Guid?)tenant),
                f.Eq(x => x.LegalEntityId, (Guid?)company),
                f.Eq(x => x.IsDeleted, false),
                f.In(x => x.InvoiceId, invoiceIds)))
            .ToListAsync(ct);
        return invoices.ToDictionary(x => x.InvoiceId, StringComparer.Ordinal);
    }

    private async Task<List<MatchException>> ReadOpenAsync(Guid tenant, Guid company, IReadOnlyCollection<string> invoiceIds, CancellationToken ct)
    {
        var f = Builders<MatchException>.Filter;
        return await Exceptions.Find(f.And(
                f.Eq(x => x.TenantId, (Guid?)tenant),
                f.Eq(x => x.LegalEntityId, (Guid?)company),
                f.Eq(x => x.IsDeleted, false),
                f.Eq(x => x.Status, MatchExceptionStatus.Open),
                f.In(x => x.InvoiceId, invoiceIds)))
            .SortBy(x => x.ExceptionId)
            .ToListAsync(ct);
    }

    /// <summary>The exception as it was read: same tenant + company, live, still Open, same version.</summary>
    private static FilterDefinition<MatchException> Closable(Guid tenant, Guid company, MatchException exception)
    {
        var f = Builders<MatchException>.Filter;
        return f.And(
            f.Eq(x => x.TenantId, (Guid?)tenant),
            f.Eq(x => x.LegalEntityId, (Guid?)company),
            f.Eq(x => x.IsDeleted, false),
            f.Eq(x => x.Id, exception.Id),
            f.Eq(x => x.Status, MatchExceptionStatus.Open),
            f.Eq(x => x.Version, exception.Version));
    }

    private static UpdateDefinition<MatchException> Close(DateTimeOffset at) =>
        Builders<MatchException>.Update
            .Set(x => x.Status, MatchExceptionStatus.Resolved)
            .Set(x => x.ResolutionDecision, MatchExceptionResolution.Superseded)
            .Set(x => x.ResolvedBy, MaintenanceMarker)
            .Set(x => x.ResolvedAt, (DateTimeOffset?)at)
            .Set(x => x.ResolutionNote, (string?)null)
            .Set(x => x.ResolveIdempotencyKey, (string?)null)
            .Set(x => x.UpdatedAt, (DateTimeOffset?)at)
            .Inc(x => x.Version, 1);

    private async Task<List<MatchedNotClearedCount>> CountMatchedNotClearedAsync(CancellationToken ct)
    {
        var f = Builders<Invoice>.Filter;
        var rows = await Invoices
            .Find(f.And(f.Eq(x => x.IsDeleted, false), f.In(x => x.Status, [InvoiceStatus.Matched, InvoiceStatus.MatchedWithinTolerance]),
                f.Ne(x => x.TenantId, null), f.Ne(x => x.LegalEntityId, null)))
            .Project(x => new { x.TenantId, x.LegalEntityId })
            .ToListAsync(ct);
        return rows.GroupBy(x => (x.TenantId!.Value, x.LegalEntityId!.Value))
            .Select(g => new MatchedNotClearedCount(g.Key.Item1, g.Key.Item2, g.LongCount()))
            .OrderBy(x => x.TenantId).ThenBy(x => x.LegalEntityId)
            .ToList();
    }

    private static StaleExceptionRow Row(MatchException exception, Invoice? invoice) =>
        new(exception.TenantId!.Value, exception.LegalEntityId!.Value, exception.ExceptionId, exception.InvoiceId, exception.ReasonCode, invoice?.Status);

    /// <summary>A version-conditional close did not take — aborts that invoice's transaction.</summary>
    private sealed class StaleCloseConflictException : Exception;
}
