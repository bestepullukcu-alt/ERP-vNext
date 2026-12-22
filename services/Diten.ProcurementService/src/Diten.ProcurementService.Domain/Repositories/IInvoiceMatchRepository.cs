using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Domain.Repositories;

/// <summary>
/// Invoice + Match-Exception repository sözleşmesi (MOD-0143). Tek yazıcı (K15); Invoice ve MatchException
/// koleksiyonlarını sahiplenir. HER metot Tenant + LegalEntity + IsDeleted=false ile filtrelenir (implementasyon
/// zorunluluğu — multi-tenancy.md). Cross-tenant/LE → boş sonuç → handler 404 (sızıntı yok). Soft-delete zorunlu;
/// hard delete YOK. Idempotency-Key ile capture/match/resolve replay tespiti (yan etki yok). Duplicate lookup
/// (SupplierId+InvoiceNumber) → 409. Exception kuyruğu reasonCode + cursor filtreli listelenir.
/// </summary>
public interface IInvoiceMatchRepository
{
    // ── Invoice ────────────────────────────────────────────────────────────────
    /// <summary>Tenant+LE filtreli liste; opsiyonel supplierId + status filtresi.</summary>
    Task<IReadOnlyList<Invoice>> GetAllAsync(string? supplierId = null, InvoiceStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode page and the export read: counts and
    /// rows from the tenant + company + live-record scope, then <paramref name="criteria"/>, ordered by a key of
    /// <see cref="MatchExceptionListKeys.OrderBy"/> (then <c>_id</c>). A default body keeps the hand-written test doubles compiling;
    /// the Mongo repository is the only implementation.
    /// </summary>
    Task<ServerListPage<MatchException>> ListPageAsync(MatchExceptionListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default) => throw new NotSupportedException("Server-mode list: Mongo repository only.");

    /// <summary>İç Mongo Id ile getirir (tenant+LE filtreli).</summary>
    Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Public InvoiceId kodu ile getirir (contract path {invoiceId}; tenant+LE filtreli).</summary>
    Task<Invoice?> GetByInvoiceIdAsync(string invoiceId, CancellationToken cancellationToken = default);

    /// <summary>Idempotency-Key ile capture replay tespiti (tenant+LE filtreli).</summary>
    Task<Invoice?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>Duplicate tespiti: (SupplierId+InvoiceNumber) tenant+LE bazında var mı → 409 DUPLICATE_INVOICE.</summary>
    Task<bool> ExistsByInvoiceNumberAsync(string supplierId, string invoiceNumber, CancellationToken cancellationToken = default);

    Task<Invoice> CreateAsync(Invoice entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Optimistic concurrency update (state geçişi: match/resolve): yalnız Version == <paramref name="expectedVersion"/>
    /// iken uygular ve Version'ı bir artırır. Version uyuşmazsa hiçbir şey yazılmaz → false → handler 409.
    /// </summary>
    Task<bool> UpdateAsync(Invoice entity, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Soft delete (iç Mongo Id).</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Toplu soft delete (iç Mongo Id listesi).</summary>
    Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default);

    // ── Match Exception kuyruğu ──────────────────────────────────────────────────
    Task<MatchException> CreateExceptionAsync(MatchException entity, CancellationToken cancellationToken = default);

    /// <summary>Public ExceptionId kodu ile getirir (contract path {exceptionId}; tenant+LE filtreli).</summary>
    Task<MatchException?> GetExceptionByExceptionIdAsync(string exceptionId, CancellationToken cancellationToken = default);

    /// <summary>Resolve Idempotency-Key ile replay tespiti (tenant+LE filtreli).</summary>
    Task<MatchException?> GetExceptionByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>Exception kuyruğu — opsiyonel reasonCode filtresi (tenant+LE filtreli; ExceptionId sıralı).</summary>
    Task<IReadOnlyList<MatchException>> ListExceptionsAsync(MatchExceptionReason? reasonCode = null, CancellationToken cancellationToken = default);

    /// <summary>Exception state geçişi (resolve) optimistic concurrency altında.</summary>
    Task<bool> UpdateExceptionAsync(MatchException entity, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>
    /// MOD-0143 DL-6 (Y-2, D-04, R-5) — the match write, in ONE Mongo transaction: every <c>Open</c> exception of the invoice
    /// (tenant + company + live-record scope, <c>InvoiceId</c> equal — not only the one <c>invoice.ExceptionId</c> points at:
    /// an earlier attempt whose invoice write failed left orphans) is closed as <see cref="MatchExceptionResolution.Superseded"/>
    /// by <paramref name="resolvedBy"/> at <paramref name="resolvedAt"/>; then <paramref name="newException"/> (if any) is
    /// inserted; then the invoice is replaced only while its version is <paramref name="expectedVersion"/>; then the running
    /// marked command's central-audit row is enlisted. A step that does not take (version conflict, a failed write) rolls all of
    /// them back → false (handler 409 <c>INVALID_STATE</c>).
    /// </summary>
    Task<bool> SaveMatchAsync(Invoice invoice, int expectedVersion, MatchException? newException, string? resolvedBy, DateTimeOffset resolvedAt,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// MOD-0143 DL-7 (R-5) — the capture write, in ONE Mongo transaction: the invoice is inserted under the caller's tenant + company,
    /// then the running marked command's central-audit row is enlisted (entity = the invoice). A failing step writes neither.
    /// </summary>
    Task<Invoice> CreateCapturedAsync(Invoice entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// MOD-0143 DL-7 (R-5) — the resolution write, in ONE Mongo transaction: the exception is replaced only while its version is
    /// <paramref name="exceptionExpectedVersion"/>, then the invoice only while its version is <paramref name="invoiceExpectedVersion"/>,
    /// then the running marked command's central-audit row is enlisted (entity = the exception). A step that does not take (version
    /// conflict, a failed write) rolls all of them back → false (handler 409 <c>INVALID_STATE</c>).
    /// </summary>
    Task<bool> SaveResolutionAsync(MatchException exception, int exceptionExpectedVersion, Invoice invoice, int invoiceExpectedVersion,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// MOD-0143 DL-6 (Y-2, Q-2) — the internal <c>ResolutionDecision</c> of an exception closed by a later match of its invoice or
/// by the one-off stale close. Not a contract value: the contract's <c>MatchException</c> carries only <c>status</c>.
/// </summary>
public static class MatchExceptionResolution
{
    public const string Superseded = "superseded";
}

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5) — the list's filters: the reasons (any of), the exception statuses (any of) and the search text.</summary>
public sealed record MatchExceptionListCriteria(IReadOnlyCollection<MatchExceptionReason> Reasons, IReadOnlyCollection<MatchExceptionStatus> Statuses, string? Search);

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0143 DL-5) — the keys the list may be ordered by: the queue's sortable columns plus the exception code (the default order, as today).</summary>
public static class MatchExceptionListKeys
{
    public const string Default = "exceptionId";

    public static readonly IReadOnlyList<string> OrderBy = ["exceptionId", "invoiceId", "poId", "reasonCode", "status"];
}
