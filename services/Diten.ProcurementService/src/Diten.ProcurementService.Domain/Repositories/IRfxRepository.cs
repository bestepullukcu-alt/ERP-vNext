using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Domain.Repositories;

/// <summary>
/// Sourcing (RFx + Bid) repository sözleşmesi (MOD-0145). Her metot Tenant + LegalEntity + IsDeleted=false ile
/// filtrelenir (implementasyon zorunluluğu — multi-tenancy.md). Cross-tenant/LE → boş sonuç → handler 404 (sızıntı yok).
/// Soft-delete zorunlu; hard delete YOK. State geçişleri (publish/award) <see cref="UpdateRfxAsync"/> ile optimistic
/// concurrency altında yürür. Bid'ler RFx'e bağlı alt kaynaktır; aynı repository yönetir.
/// </summary>
public interface IRfxRepository
{
    // ── RFx events ───────────────────────────────────────────────────────────
    /// <summary>Tenant+LE filtreli liste; opsiyonel status filtresi (contract listRfxEvents).</summary>
    Task<IReadOnlyList<RfxEvent>> GetAllAsync(RfxStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode page and the export read: counts and
    /// rows from the tenant + company + live-record scope, then <paramref name="criteria"/>, ordered by a key of
    /// <see cref="RfxEventListKeys.OrderBy"/> (then <c>_id</c>). A default body keeps the hand-written test doubles compiling;
    /// the Mongo repository is the only implementation.
    /// </summary>
    Task<ServerListPage<RfxEvent>> ListPageAsync(RfxEventListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default) => throw new NotSupportedException("Server-mode list: Mongo repository only.");

    /// <summary>İç Mongo Id ile getirir (tenant+LE filtreli).</summary>
    Task<RfxEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Public RfxId kodu ile getirir (contract path {rfxId}; tenant+LE filtreli).</summary>
    Task<RfxEvent?> GetByRfxIdAsync(string rfxId, CancellationToken cancellationToken = default);

    /// <summary>Idempotency-Key ile create replay tespiti (tenant+LE filtreli).</summary>
    Task<RfxEvent?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task<RfxEvent> CreateAsync(RfxEvent entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Optimistic concurrency update (state geçişleri): yalnız Version == <paramref name="expectedVersion"/> iken
    /// uygular ve Version'ı bir artırır. Version uyuşmazsa hiçbir şey yazılmaz → false.
    /// </summary>
    Task<bool> UpdateRfxAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Soft delete (iç Mongo Id).</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Toplu soft delete (iç Mongo Id listesi).</summary>
    Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default);

    // ── Bids (RFx alt kaynağı) ─────────────────────────────────────────────────
    Task<Bid> CreateBidAsync(Bid entity, CancellationToken cancellationToken = default);

    /// <summary>Bir RFx'in teklifleri (tenant+LE filtreli; contract listBids).</summary>
    Task<IReadOnlyList<Bid>> GetBidsByRfxIdAsync(string rfxId, CancellationToken cancellationToken = default);

    /// <summary>Public BidId ile teklif getirir (award bid ownership gate; tenant+LE filtreli).</summary>
    Task<Bid?> GetBidByBidIdAsync(string bidId, CancellationToken cancellationToken = default);

    /// <summary>Idempotency-Key ile bid replay tespiti (tenant+LE filtreli).</summary>
    Task<Bid?> GetBidByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    // ── MOD-0145 DL-6 (pack §8, §21; H-7, Revizyon 8 F-2) ──────────────────────────────────────────────
    /// <summary>
    /// The score write: in ONE Mongo transaction, FIRST the bid (only while its version is <paramref name="expectedBidVersion"/>;
    /// version + 1), THEN — when <paramref name="rfxToEvaluating"/> is given (the first score: Published → Evaluating) — the RFx
    /// (only while its version is <paramref name="expectedRfxVersion"/>; version + 1), then the running marked command's
    /// central-audit row. A bid write that changes nothing → <see cref="BidEvaluationWrite.BidConflict"/>, an RFx write that
    /// changes nothing → <see cref="BidEvaluationWrite.RfxConflict"/>; either way the transaction is aborted and nothing is written.
    /// </summary>
    Task<BidEvaluationWrite> RecordBidEvaluationAsync(Bid bid, int expectedBidVersion, RfxEvent? rfxToEvaluating, int expectedRfxVersion,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// The award write: the RFx (award decision, Awarded, the embedded RfxAwarded record) only while its version is
    /// <paramref name="expectedVersion"/> (version + 1), together with the running marked command's central-audit row in ONE
    /// Mongo transaction. A version mismatch writes nothing and files nothing → false.
    /// </summary>
    Task<bool> AwardAsync(RfxEvent entity, int expectedVersion, CancellationToken cancellationToken = default);
}

/// <summary>MOD-0145 DL-6 — the outcome of <see cref="IRfxRepository.RecordBidEvaluationAsync"/>.</summary>
public enum BidEvaluationWrite
{
    /// <summary>The bid (and on the first score the RFx) and the audit row are committed.</summary>
    Written = 0,

    /// <summary>The bid's version moved (another score won) — nothing written; the handler answers 409 CONCURRENCY_CONFLICT.</summary>
    BidConflict = 1,

    /// <summary>The RFx's version moved (another first score / an award won) — nothing written; 409 INVALID_STATE.</summary>
    RfxConflict = 2
}

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5) — the list's filters: the statuses (any of), the RFx types (any of) and the search text.</summary>
public sealed record RfxEventListCriteria(IReadOnlyCollection<RfxStatus> Statuses, IReadOnlyCollection<RfxType> Types, string? Search);

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0145 DL-5) — the keys the list may be ordered by: the screen's sortable columns (<c>closesAt</c> orders by the stored instant's ticks — the DateTimeOffset is a [ticks, offset] array).</summary>
public static class RfxEventListKeys
{
    public const string Default = "rfxId";

    public static readonly IReadOnlyList<string> OrderBy = ["rfxId", "type", "title", "status", "closesAt"];
}
