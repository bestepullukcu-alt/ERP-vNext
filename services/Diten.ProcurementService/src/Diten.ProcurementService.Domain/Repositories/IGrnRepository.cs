using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Domain.Repositories;

/// <summary>
/// Goods Receipt (GRN) repository sözleşmesi (MOD-0142). Her metot Tenant + LegalEntity + IsDeleted=false ile
/// filtrelenir (implementasyon zorunluluğu — multi-tenancy.md). Cross-tenant/LE → boş sonuç → handler 404 (sızıntı
/// yok). Soft-delete zorunlu; hard delete YOK. Idempotency-Key ile create replay tespiti (mükerrer INVENTORY
/// hareketi önlenir). GRN hiçbir stok balance tutmaz — yalnız mal kabul dokümanı + INVENTORY transaction referansı.
/// </summary>
public interface IGrnRepository
{
    /// <summary>Tenant+LE filtreli liste; opsiyonel poId + status filtresi.</summary>
    Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(string? poId = null, GrnStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode page and the export read: counts and
    /// rows from the tenant + company + live-record scope, then <paramref name="criteria"/>, ordered by a key of
    /// <see cref="GrnListKeys.OrderBy"/> (then <c>_id</c>). A default body keeps the hand-written test doubles compiling;
    /// the Mongo repository is the only implementation.
    /// </summary>
    Task<ServerListPage<GoodsReceipt>> ListPageAsync(GrnListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default) => throw new NotSupportedException("Server-mode list: Mongo repository only.");

    /// <summary>İç Mongo Id ile getirir (tenant+LE filtreli).</summary>
    Task<GoodsReceipt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Public GrnId kodu ile getirir (contract path {grnId}; tenant+LE filtreli).</summary>
    Task<GoodsReceipt?> GetByGrnIdAsync(string grnId, CancellationToken cancellationToken = default);

    /// <summary>Idempotency-Key ile create replay tespiti (tenant+LE filtreli) — mükerrer INVENTORY post önlenir.</summary>
    Task<GoodsReceipt?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task<GoodsReceipt> CreateAsync(GoodsReceipt entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Optimistic concurrency update (state geçişi: reverse): yalnız Version == <paramref name="expectedVersion"/>
    /// iken uygular ve Version'ı bir artırır. Version uyuşmazsa hiçbir şey yazılmaz → false → handler 409.
    /// </summary>
    Task<bool> UpdateAsync(GoodsReceipt entity, int expectedVersion, CancellationToken cancellationToken = default);

    // ── MOD-0142-FU01 (DL-1) ────────────────────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// §8.2 step 2 (r4, F-2@bdea9ecf): the create key lookup that ALSO sees soft-deleted records (tenant + LE + key; no
    /// <c>IsDeleted</c> filter). Every other read keeps the tenant filter.
    /// </summary>
    Task<GoodsReceipt?> GetByIdempotencyKeyIncludingDeletedAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>The one re-read after a conditional write did not apply (tenant + LE + id; sees soft-deleted records).</summary>
    Task<GoodsReceipt?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the Draft of a new GRN. The unique key index refusing it (a concurrent request with the same key, or the key
    /// of a soft-deleted record) is <see cref="GrnIdempotencyKeyConflictException"/>.
    /// </summary>
    Task<GoodsReceipt> CreateDraftAsync(GoodsReceipt entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// §8.2 step 2b — takes the lease: one atomic conditional update (tenant filter + id + <c>Version = expectedVersion</c> +
    /// lease empty or expired at <paramref name="now"/>). Returns the record as written (new token, new expiry,
    /// <c>Version + 1</c>), or null when the condition did not hold (nothing written).
    /// </summary>
    Task<GoodsReceipt?> TryAcquireClaimAsync(Guid id, int expectedVersion, DateTimeOffset now, DateTimeOffset claimExpiresAt, CancellationToken cancellationToken = default);

    /// <summary>
    /// A write of the lease holder: applies only while <c>Version = expectedVersion</c> and <c>ClaimToken = claimToken</c>
    /// (the entity carries the renewed expiry, or no lease when the flow ends). <paramref name="enlistCentralAudit"/>: the
    /// final state write — one Mongo transaction that also files the running command's central-audit row. False → nothing
    /// written, the entity's version is unchanged.
    /// </summary>
    Task<bool> SaveClaimedAsync(GoodsReceipt entity, int expectedVersion, string claimToken, bool enlistCentralAudit, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP F-1 — the delete is ONE conditional write: tenant filter + id + <c>Version = expectedVersion</c> + deletable state
    /// (<c>PostingState ∈ {NotStarted, Compensated}</c>, or no <c>PostingState</c> and <c>Status = Draft</c>) + lease empty or
    /// expired. In a transaction with the central-audit row. False → nothing written.
    /// </summary>
    Task<bool> DeleteConditionalAsync(Guid id, int expectedVersion, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP F-5 — all or nothing: every target gets the F-1 conditional write inside ONE transaction; fewer writes than targets
    /// → the transaction is rolled back and false is returned. One central-audit row for the command.
    /// </summary>
    Task<bool> BulkDeleteConditionalAsync(IReadOnlyList<(Guid Id, int ExpectedVersion)> targets, DateTimeOffset now, CancellationToken cancellationToken = default);

    /// <summary>
    /// §8.2 step 2b (r4, F-4@bdea9ecf) — the manual resolution is one conditional write: <c>Version</c> +
    /// <c>PostingState = CompensationBlocked</c> + lease empty or expired → <c>ManuallyResolved</c>. Transaction + central-audit row.
    /// </summary>
    Task<bool> ResolveCompensationAsync(Guid id, int expectedVersion, DateTimeOffset now, string resolvedBy, string note, CancellationToken cancellationToken = default);

    // ── MOD-0142 DL-6 (sipariş bağı; §8 (c), (e)) ───────────────────────────────────────────────────────────────────
    // Default bodies keep the hand-written test doubles compiling; the Mongo repository is the only implementation.

    /// <summary>
    /// §8 (e) — the version of the purchase order's receipt guard (<c>grn_po_receipt_guards</c>; tenant + company + <c>poId</c>),
    /// or null when the order has no guard yet (its first receipt). Read ONCE, outside the guarded transaction.
    /// </summary>
    Task<int?> GetReceiptGuardVersionAsync(string poId, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Receipt guard: Mongo repository only.");

    /// <summary>
    /// §8 (e) (X-1, H-6) — the Draft of a receipt against a purchase order, in ONE Mongo transaction with the guard write
    /// (version-conditional update, or the first insert) and the order's <c>Version</c> + 1 (conditional on the version
    /// read for rule (a); status unchanged). The transaction files NO central-audit row. The guard or the order not taking
    /// the write, a duplicate guard key or a <c>WriteConflict</c> left after the driver's retries →
    /// <see cref="GrnReceiptGuardConflictException"/>; the key index refusing the Draft →
    /// <see cref="GrnIdempotencyKeyConflictException"/> (the FU01 path, unchanged).
    /// </summary>
    Task<GoodsReceipt> CreateDraftWithReceiptGuardAsync(GoodsReceipt entity, GrnReceiptGuardWrite guard, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Receipt guard: Mongo repository only.");

    /// <summary>
    /// §8 (c) — the lease holder's FINAL write (as <see cref="SaveClaimedAsync"/> with <c>enlistCentralAudit: true</c>) and the
    /// purchase order's <c>Status</c> / <c>Version</c> + 1 / <c>UpdatedAt</c> in the SAME transaction; the order write is
    /// conditional on tenant + company + live + the version read. The order not taking the write (or a <c>WriteConflict</c>
    /// left after the driver's retries) → <see cref="GrnPurchaseOrderWriteConflictException"/>, nothing written. False → the
    /// GRN write did not apply (lease / version), nothing written.
    /// </summary>
    Task<bool> SaveClaimedWithPurchaseOrderAsync(
        GoodsReceipt entity, int expectedVersion, string claimToken, GrnPurchaseOrderStatusWrite purchaseOrder, CancellationToken cancellationToken = default)
        => throw new NotSupportedException("Purchase order status write: Mongo repository only.");
}

/// <summary>MOD-0142 DL-6 §8 (e): the guard version read (null = no guard yet) and the order version read for rule (a).</summary>
public sealed record GrnReceiptGuardWrite(string PoId, int? ExpectedGuardVersion, Guid PurchaseOrderId, int ExpectedPurchaseOrderVersion);

/// <summary>MOD-0142 DL-6 §8 (c): the order to write, the version it was read at and the status the receipts give it.</summary>
public sealed record GrnPurchaseOrderStatusWrite(Guid PurchaseOrderId, int ExpectedVersion, PoStatus Status);

/// <summary>MOD-0142 DL-6 §8 (e): the receipt guard (or the order's version) changed between the read and the write — 409 <c>CONFLICT</c>.</summary>
public sealed class GrnReceiptGuardConflictException : Exception
{
    public GrnReceiptGuardConflictException(Exception? inner = null) : base("The purchase order's receipts changed at the same time.", inner)
    {
    }
}

/// <summary>MOD-0142 DL-6 §8 (c): the purchase order changed between the read and the completion's write.</summary>
public sealed class GrnPurchaseOrderWriteConflictException : Exception
{
    public GrnPurchaseOrderWriteConflictException(Exception? inner = null) : base("The purchase order changed while the receipt was completed.", inner)
    {
    }
}

/// <summary>The unique <c>Idempotency-Key</c> index refused a new Draft (§8.2 step 2 (ix)).</summary>
public sealed class GrnIdempotencyKeyConflictException : Exception
{
    public GrnIdempotencyKeyConflictException(Exception? inner = null) : base("A goods receipt with this Idempotency-Key already exists.", inner)
    {
    }
}

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5) — the list's filters: the purchase order (exact), the statuses (any of) and the search text.</summary>
public sealed record GrnListCriteria(string? PoId, IReadOnlyCollection<GrnStatus> Statuses, string? Search);

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0142 DL-5) — the keys the list may be ordered by: the screen's sortable columns (<c>receivedAt</c> orders by the stored instant's ticks — the DateTimeOffset is a [ticks, offset] array).</summary>
public static class GrnListKeys
{
    public const string Default = "grnId";

    public static readonly IReadOnlyList<string> OrderBy = ["grnId", "poId", "receivedAt", "status"];
}
