using Diten.ProcurementService.Application.Features.Grn.PoLink;
using Diten.ProcurementService.Domain.Entities;
using MongoDB.Driver;

namespace Diten.ProcurementService.Persistence.Grn;

public enum GrnRelinkMode
{
    /// <summary>Counts and lists the unlinked lines of live <c>Posted</c> receipts (chunk by chunk); writes nothing.</summary>
    DryRun,

    /// <summary>Links every single-candidate line and rewrites the order's status — one short transaction per order; a second run changes nothing.</summary>
    Apply,

    /// <summary>Counts again; passes only when no linkable line and no conflict is left.</summary>
    Verify
}

/// <summary>What became of one unlinked line.</summary>
public enum GrnRelinkOutcome
{
    /// <summary>Exactly one order line with the same item and unit (and SKU, when the order line has one).</summary>
    Linkable,

    /// <summary>No order line matches.</summary>
    NoCandidate,

    /// <summary>Two or more order lines match — not guessed.</summary>
    SeveralCandidates,

    /// <summary>The order is not found in the receipt's tenant + company (deleted or never there).</summary>
    OrderNotFound
}

/// <summary>
/// One unlinked line: its receipt, position, order, current <c>poLineId</c>, item / SKU / unit / quantity — no personal data.
/// <see cref="Overrun"/>: the link makes the line's total exceed the ordered quantity (history; linked anyway — X-1 stops new receipts only).
/// </summary>
public sealed record GrnRelinkRow(
    Guid TenantId, Guid LegalEntityId, string GrnId, int LineIndex, string PoId, string? CurrentPoLineId,
    string ItemId, string SkuId, string UomId, string Quantity, GrnRelinkOutcome Outcome, string? TargetPoLineId, bool Overrun);

/// <summary>An order whose status the run wrote (apply) or would write (dry-run / verify).</summary>
public sealed record GrnRelinkStatusChange(Guid TenantId, Guid LegalEntityId, string PoId, PoStatus From, PoStatus To);

/// <summary>An order that still conflicted after the retries — "çakışma — yeniden koşulacak".</summary>
public sealed record GrnRelinkConflict(Guid TenantId, Guid LegalEntityId, string PoId);

/// <summary>Progress after each chunk: the last order code handled in that tenant + company.</summary>
public sealed record GrnRelinkProgress(Guid TenantId, Guid LegalEntityId, string LastPoId);

/// <summary>Information only (CT önerisi): unlinked lines of in-flight Drafts (posting state not NotStarted / Compensated).</summary>
public sealed record GrnRelinkInFlightDraftCount(Guid TenantId, Guid LegalEntityId, long Lines, long Receipts);

/// <summary>One write attempt for one order (the test seam sees it inside the transaction, before the writes).</summary>
public sealed record GrnRelinkAttempt(Guid TenantId, Guid LegalEntityId, string PoId, int Attempt);

/// <summary>The job's report — the trail of the job (sahip kararı J-3): codes, quantities and states only.</summary>
public sealed class GrnRelinkReport
{
    public GrnRelinkMode Mode { get; init; }

    /// <summary>Live <c>Posted</c> receipts with a <c>poId</c> that were scanned.</summary>
    public int ReceiptsScanned { get; init; }

    /// <summary>Every unlinked line found (dry-run / verify), or the ones the run looked at (apply).</summary>
    public IReadOnlyList<GrnRelinkRow> Rows { get; init; } = [];

    public int UnlinkedLines => Rows.Count;

    public int UnlinkedReceipts => Rows.Select(r => (r.TenantId, r.LegalEntityId, r.GrnId)).Distinct().Count();

    public int Linkable => Rows.Count(r => r.Outcome == GrnRelinkOutcome.Linkable);

    public int Linked { get; init; }

    public IReadOnlyList<GrnRelinkStatusChange> StatusChanges { get; init; } = [];

    public IReadOnlyList<GrnRelinkConflict> Conflicts { get; init; } = [];

    public IReadOnlyList<GrnRelinkProgress> Progress { get; init; } = [];

    public IReadOnlyList<GrnRelinkInFlightDraftCount> InFlightDrafts { get; init; } = [];

    public bool Passed => Mode != GrnRelinkMode.Verify || (Linkable == 0 && Conflicts.Count == 0);
}

/// <summary>
/// MOD-0142 DL-6 (sahip kararı G-1; §8 (g); inceleme F-2, F-3) — the one-off maintenance job for receipt lines written before
/// DL-6: a live <c>Posted</c> GRN with a <c>poId</c> whose line has no <c>poLineId</c>, or one that is not a line of the order.
/// Such a line is linked when EXACTLY ONE order line has the same item and unit (and SKU when the order line has one);
/// otherwise it is reported and stays outside the order's count. After linking, the status of every order with live
/// <c>Posted</c> receipts is recomputed with the §8 (c) rule (Approved / PartiallyReceived / Received orders only; Draft,
/// Closed, Cancelled untouched) and written when it differs.
/// <para>It writes ONLY the line's <c>PoLineId</c> (with the receipt's <c>Version</c> / <c>UpdatedAt</c> as the optimistic lock) and the
/// order's <c>Status</c> / <c>Version</c> / <c>UpdatedAt</c>: quantities, <c>InventoryTransactionId</c>, <c>LotId</c>, GRN status and
/// posting state, the receipt guard and the stock are not touched (no shadow stock, no INVENTORY call).</para>
/// <para>Not a command and not an HTTP endpoint: no permission, no central-audit row (sahip kararı J-3 — the trail is this
/// report and the slice acceptance record). Pattern: MOD-0140 DL-2 <c>SupplierTenantMigration</c> / MOD-0143 DL-6
/// <c>StaleMatchExceptionCloser</c> — a class run by its caller.</para>
/// <para><b>Chunks and transactions</b> (F-3): per tenant + company, the orders in <c>poId</c> order, <see cref="ChunkSize"/> at a
/// time; each order's links and status in its OWN short transaction, version-conditional — all or none. On a conflict the
/// order and its receipts are read again and retried up to <see cref="MaxRetries"/> times; still failing, the order goes to
/// <see cref="GrnRelinkReport.Conflicts"/> and the job carries on. Every read and write is scoped to tenant + company + live.</para>
/// </summary>
public sealed class GrnLegacyPoLineRelink
{
    public const int DefaultChunkSize = 100;
    public const int MaxRetries = 3;

    private readonly IMongoClient _client;
    private readonly IMongoDatabase _database;
    private readonly Func<GrnRelinkAttempt, CancellationToken, Task>? _beforeWrite;

    public GrnLegacyPoLineRelink(IMongoClient client, IMongoDatabase database, int chunkSize = DefaultChunkSize,
        Func<GrnRelinkAttempt, CancellationToken, Task>? beforeWrite = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(chunkSize, 1);
        _client = client;
        _database = database;
        ChunkSize = chunkSize;
        _beforeWrite = beforeWrite;
    }

    public int ChunkSize { get; }

    private IMongoCollection<GoodsReceipt> Receipts => _database.GetCollection<GoodsReceipt>(GrnIndexConfiguration.GrnCollectionName);

    private IMongoCollection<PurchaseOrder> Orders => _database.GetCollection<PurchaseOrder>(RequisitionPoIndexConfiguration.PurchaseOrderCollectionName);

    public async Task<GrnRelinkReport> RunAsync(GrnRelinkMode mode, CancellationToken ct = default)
    {
        var g = Builders<GoodsReceipt>.Filter;
        var keys = await Receipts
            .Find(g.And(g.Eq(x => x.Status, GrnStatus.Posted), g.Eq(x => x.IsDeleted, false), g.Ne(x => x.PoId, null), g.Ne(x => x.PoId, string.Empty),
                g.Ne(x => x.TenantId, null), g.Ne(x => x.LegalEntityId, null)))
            .Project(x => new { x.TenantId, x.LegalEntityId, x.PoId })
            .ToListAsync(ct);

        var rows = new List<GrnRelinkRow>();
        var changes = new List<GrnRelinkStatusChange>();
        var conflicts = new List<GrnRelinkConflict>();
        var progress = new List<GrnRelinkProgress>();
        var linked = 0;

        foreach (var scope in keys.GroupBy(k => (Tenant: k.TenantId!.Value, Company: k.LegalEntityId!.Value)).OrderBy(x => x.Key.Tenant).ThenBy(x => x.Key.Company))
        {
            var poIds = scope.Select(k => k.PoId!).Distinct(StringComparer.Ordinal).OrderBy(x => x, StringComparer.Ordinal).ToList();
            foreach (var chunk in poIds.Chunk(ChunkSize))
            {
                var orders = await ReadOrdersAsync(scope.Key.Tenant, scope.Key.Company, chunk, ct);
                var receipts = await ReadPostedAsync(scope.Key.Tenant, scope.Key.Company, chunk, ct);

                foreach (var poId in chunk)
                {
                    orders.TryGetValue(poId, out var order);
                    var ofOrder = receipts.Where(r => string.Equals(r.PoId, poId, StringComparison.Ordinal)).ToList();
                    var plan = Plan(scope.Key.Tenant, scope.Key.Company, poId, order, ofOrder);
                    rows.AddRange(plan.Rows);
                    if (plan.Change is not null)
                    {
                        changes.Add(plan.Change);
                    }

                    if (mode != GrnRelinkMode.Apply || order is null || (plan.Links == 0 && plan.Change is null))
                    {
                        continue;
                    }

                    var done = await ApplyOrderAsync(scope.Key.Tenant, scope.Key.Company, poId, plan, ct);
                    if (done is null)
                    {
                        conflicts.Add(new GrnRelinkConflict(scope.Key.Tenant, scope.Key.Company, poId));
                    }
                    else
                    {
                        linked += done.Value;
                    }
                }

                progress.Add(new GrnRelinkProgress(scope.Key.Tenant, scope.Key.Company, chunk[^1]));
            }
        }

        return new GrnRelinkReport
        {
            Mode = mode,
            ReceiptsScanned = keys.Count,
            Rows = rows,
            Linked = linked,
            StatusChanges = changes,
            Conflicts = conflicts,
            Progress = progress,
            InFlightDrafts = await CountInFlightDraftsAsync(ct)
        };
    }

    private sealed record OrderPlan(List<GrnRelinkRow> Rows, int Links, GrnRelinkStatusChange? Change, PurchaseOrder? Order, List<GoodsReceipt> Receipts);

    /// <summary>The lines to link (single candidate) and the status the order gets with them — computed in memory, no write.</summary>
    private static OrderPlan Plan(Guid tenant, Guid company, string poId, PurchaseOrder? order, List<GoodsReceipt> receipts)
    {
        var rows = new List<GrnRelinkRow>();
        var links = 0;
        foreach (var receipt in receipts.OrderBy(r => r.GrnId, StringComparer.Ordinal))
        {
            for (var i = 0; i < receipt.Lines.Count; i++)
            {
                var line = receipt.Lines[i];
                var current = string.IsNullOrWhiteSpace(line.PoLineId) ? null : line.PoLineId;
                if (order is not null && current is not null && order.Lines.Any(l => string.Equals(l.PoLineId, current, StringComparison.Ordinal)))
                {
                    continue;
                }

                GrnRelinkOutcome outcome;
                string? target = null;
                if (order is null)
                {
                    outcome = GrnRelinkOutcome.OrderNotFound;
                }
                else
                {
                    var candidates = order.Lines.Where(l =>
                        string.Equals(l.ItemId, line.ItemId, StringComparison.Ordinal)
                        && string.Equals(l.UomId, line.UomId, StringComparison.Ordinal)
                        && (string.IsNullOrWhiteSpace(l.SkuId) || string.Equals(l.SkuId, line.SkuId, StringComparison.Ordinal))).ToList();
                    outcome = candidates.Count switch
                    {
                        0 => GrnRelinkOutcome.NoCandidate,
                        1 => GrnRelinkOutcome.Linkable,
                        _ => GrnRelinkOutcome.SeveralCandidates
                    };
                    target = outcome == GrnRelinkOutcome.Linkable ? candidates[0].PoLineId : null;
                }

                rows.Add(new GrnRelinkRow(tenant, company, receipt.GrnId, i, poId, current, line.ItemId, line.SkuId, line.UomId, line.Quantity,
                    outcome, target, false));
            }
        }

        if (order is null)
        {
            return new OrderPlan(rows, 0, null, null, receipts);
        }

        // The receipts as they will be after the links (copies of the line ids only; nothing else differs).
        var linkedView = receipts.Select(r => new GoodsReceipt
        {
            Id = r.Id, Status = r.Status, IsDeleted = r.IsDeleted,
            Lines = r.Lines.Select((l, i) => new GrnLine
            {
                PoLineId = rows.FirstOrDefault(x => x.GrnId == r.GrnId && x.LineIndex == i && x.Outcome == GrnRelinkOutcome.Linkable)?.TargetPoLineId ?? l.PoLineId,
                Quantity = l.Quantity
            }).ToList()
        }).ToList();

        var delivered = GrnPoLinkRules.QuantityByLine(linkedView);
        for (var k = 0; k < rows.Count; k++)
        {
            if (rows[k].Outcome != GrnRelinkOutcome.Linkable)
            {
                continue;
            }

            links++;
            var ordered = GrnPoLinkRules.Parse(order.Lines.First(l => l.PoLineId == rows[k].TargetPoLineId).Quantity);
            if (delivered.GetValueOrDefault(rows[k].TargetPoLineId!) > ordered)
            {
                rows[k] = rows[k] with { Overrun = true };
            }
        }

        GrnRelinkStatusChange? change = null;
        if (GrnPoLinkRules.IsStatusTracked(order.Status))
        {
            var status = GrnPoLinkRules.ComputeStatus(order, linkedView);
            if (status != order.Status)
            {
                change = new GrnRelinkStatusChange(tenant, company, poId, order.Status, status);
            }
        }

        return new OrderPlan(rows, links, change, order, receipts);
    }

    /// <summary>One order: its links and its status in one short transaction; read again and retried after a conflict. Null = still conflicting.</summary>
    private async Task<int?> ApplyOrderAsync(Guid tenant, Guid company, string poId, OrderPlan plan, CancellationToken ct)
    {
        for (var attempt = 0; ; attempt++)
        {
            if (attempt > 0)
            {
                (await ReadOrdersAsync(tenant, company, [poId], ct)).TryGetValue(poId, out var order);
                plan = Plan(tenant, company, poId, order, await ReadPostedAsync(tenant, company, [poId], ct));
                if (plan.Order is null || (plan.Links == 0 && plan.Change is null))
                {
                    return 0;
                }
            }

            try
            {
                var target = plan;
                using var session = await _client.StartSessionAsync(cancellationToken: ct);
                return await session.WithTransactionAsync(async (s, token) =>
                {
                    if (_beforeWrite is not null)
                    {
                        await _beforeWrite(new GrnRelinkAttempt(tenant, company, poId, attempt), token);
                    }

                    var now = DateTimeOffset.UtcNow;
                    var links = 0;
                    foreach (var byReceipt in target.Rows.Where(r => r.Outcome == GrnRelinkOutcome.Linkable).GroupBy(r => r.GrnId, StringComparer.Ordinal))
                    {
                        var receipt = target.Receipts.Single(r => r.GrnId == byReceipt.Key);
                        var update = Builders<GoodsReceipt>.Update.Inc(x => x.Version, 1).Set(x => x.UpdatedAt, (DateTimeOffset?)now);
                        foreach (var row in byReceipt)
                        {
                            update = update.Set($"Lines.{row.LineIndex}.PoLineId", row.TargetPoLineId);
                        }

                        var written = await Receipts.UpdateOneAsync(s, ReceiptAsRead(tenant, company, receipt), update, cancellationToken: token);
                        if (written.ModifiedCount == 0)
                        {
                            throw new RelinkConflictException();
                        }

                        links += byReceipt.Count();
                    }

                    if (target.Change is not null)
                    {
                        var o = Builders<PurchaseOrder>.Filter;
                        var written = await Orders.UpdateOneAsync(s,
                            o.And(o.Eq(x => x.TenantId, (Guid?)tenant), o.Eq(x => x.LegalEntityId, (Guid?)company), o.Eq(x => x.IsDeleted, false),
                                o.Eq(x => x.Id, target.Order!.Id), o.Eq(x => x.Version, target.Order.Version), o.Eq(x => x.Status, target.Change.From)),
                            Builders<PurchaseOrder>.Update.Set(x => x.Status, target.Change.To).Inc(x => x.Version, 1).Set(x => x.UpdatedAt, (DateTimeOffset?)now),
                            cancellationToken: token);
                        if (written.ModifiedCount == 0)
                        {
                            throw new RelinkConflictException();
                        }
                    }

                    return links;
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
        e is RelinkConflictException || (e is MongoException m && m.HasErrorLabel("TransientTransactionError"));

    /// <summary>The receipt as it was read: same tenant + company, live, still Posted, same version.</summary>
    private static FilterDefinition<GoodsReceipt> ReceiptAsRead(Guid tenant, Guid company, GoodsReceipt receipt)
    {
        var f = Builders<GoodsReceipt>.Filter;
        return f.And(
            f.Eq(x => x.TenantId, (Guid?)tenant),
            f.Eq(x => x.LegalEntityId, (Guid?)company),
            f.Eq(x => x.IsDeleted, false),
            f.Eq(x => x.Id, receipt.Id),
            f.Eq(x => x.Status, GrnStatus.Posted),
            f.Eq(x => x.Version, receipt.Version));
    }

    private async Task<Dictionary<string, PurchaseOrder>> ReadOrdersAsync(Guid tenant, Guid company, IReadOnlyCollection<string> poIds, CancellationToken ct)
    {
        var f = Builders<PurchaseOrder>.Filter;
        var orders = await Orders.Find(f.And(
                f.Eq(x => x.TenantId, (Guid?)tenant),
                f.Eq(x => x.LegalEntityId, (Guid?)company),
                f.Eq(x => x.IsDeleted, false),
                f.In(x => x.PoId, poIds)))
            .ToListAsync(ct);
        return orders.GroupBy(x => x.PoId, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.First(), StringComparer.Ordinal);
    }

    private async Task<List<GoodsReceipt>> ReadPostedAsync(Guid tenant, Guid company, IReadOnlyCollection<string> poIds, CancellationToken ct)
    {
        var f = Builders<GoodsReceipt>.Filter;
        return await Receipts.Find(f.And(
                f.Eq(x => x.TenantId, (Guid?)tenant),
                f.Eq(x => x.LegalEntityId, (Guid?)company),
                f.Eq(x => x.IsDeleted, false),
                f.Eq(x => x.Status, GrnStatus.Posted),
                f.In(x => x.PoId, poIds)))
            .SortBy(x => x.GrnId)
            .ToListAsync(ct);
    }

    /// <summary>CT önerisi (information): unlinked lines of live Drafts that moved stock or may have (§8 (e) count rule).</summary>
    private async Task<List<GrnRelinkInFlightDraftCount>> CountInFlightDraftsAsync(CancellationToken ct)
    {
        var f = Builders<GoodsReceipt>.Filter;
        var drafts = await Receipts.Find(f.And(f.Eq(x => x.Status, GrnStatus.Draft), f.Eq(x => x.IsDeleted, false), f.Ne(x => x.PoId, null),
                f.Ne(x => x.PoId, string.Empty), f.Ne(x => x.TenantId, null), f.Ne(x => x.LegalEntityId, null)))
            .ToListAsync(ct);
        return drafts.Where(GrnPoLinkRules.CountsForQuantity)
            .Select(d => (d.TenantId!.Value, d.LegalEntityId!.Value, Lines: d.Lines.Count(l => string.IsNullOrWhiteSpace(l.PoLineId))))
            .Where(x => x.Lines > 0)
            .GroupBy(x => (x.Item1, x.Item2))
            .Select(gr => new GrnRelinkInFlightDraftCount(gr.Key.Item1, gr.Key.Item2, gr.Sum(x => (long)x.Lines), gr.LongCount()))
            .OrderBy(x => x.TenantId).ThenBy(x => x.LegalEntityId)
            .ToList();
    }

    /// <summary>A version-conditional write did not take — aborts that order's transaction.</summary>
    private sealed class RelinkConflictException : Exception;
}
