using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Domain.Repositories;

/// <summary>
/// Requisition repository sözleşmesi (MOD-0141). Her metot Tenant + LegalEntity + IsDeleted=false ile filtrelenir
/// (implementasyon zorunluluğu — multi-tenancy.md). Cross-tenant/LE → boş sonuç → handler 404 (sızıntı yok).
/// Soft-delete zorunlu; hard delete YOK. State geçişi (submit) <see cref="UpdateAsync"/> ile optimistic concurrency
/// altında yürür.
/// </summary>
public interface IRequisitionRepository
{
    /// <summary>Tenant+LE filtreli liste; opsiyonel status filtresi (contract listRequisitions).</summary>
    Task<IReadOnlyList<Requisition>> GetAllAsync(RequisitionStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode page and the export read: counts and
    /// rows from the tenant + company + live-record scope, then <paramref name="criteria"/>, ordered by a key of
    /// <see cref="RequisitionListKeys.OrderBy"/> (then <c>_id</c>).
    /// </summary>
    /// A default body keeps the hand-written test doubles compiling; the Mongo repository is the only implementation.
    Task<ServerListPage<Requisition>> ListPageAsync(RequisitionListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default) => throw new NotSupportedException("Server-mode list: Mongo repository only.");

    /// <summary>İç Mongo Id ile getirir (tenant+LE filtreli).</summary>
    Task<Requisition?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Public RequisitionId kodu ile getirir (contract path {requisitionId}; tenant+LE filtreli).</summary>
    Task<Requisition?> GetByRequisitionIdAsync(string requisitionId, CancellationToken cancellationToken = default);

    /// <summary>Idempotency-Key ile create replay tespiti (tenant+LE filtreli).</summary>
    Task<Requisition?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task<Requisition> CreateAsync(Requisition entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Optimistic concurrency update (state geçişi): yalnız Version == <paramref name="expectedVersion"/> iken
    /// uygular ve Version'ı bir artırır. Version uyuşmazsa hiçbir şey yazılmaz → false → handler 409.
    /// </summary>
    Task<bool> UpdateAsync(Requisition entity, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Soft delete (iç Mongo Id).</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Toplu soft delete (iç Mongo Id listesi).</summary>
    Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default);
}

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0141 DL-5) — the requisition list's filters: the statuses (any of) and the search text.</summary>
public sealed record RequisitionListCriteria(IReadOnlyCollection<RequisitionStatus> Statuses, string? Search);

/// <summary>
/// WP-PROC-COMMON-01 DL-4 (MOD-0141 §8 Revizyon 5 / 6) — the keys a requisition list may be ordered by: the screen's
/// sortable columns. <c>lineCount</c> and <c>needBy</c> are computed from the lines and are NOT keys (400).
/// </summary>
public static class RequisitionListKeys
{
    public const string Default = "requisitionId";

    public static readonly IReadOnlyList<string> OrderBy = ["requisitionId", "status"];
}
