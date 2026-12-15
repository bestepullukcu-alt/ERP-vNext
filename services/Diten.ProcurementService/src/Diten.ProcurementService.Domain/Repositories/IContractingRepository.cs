using Diten.ProcurementService.Domain.Entities;

namespace Diten.ProcurementService.Domain.Repositories;

/// <summary>
/// Contract + Clause-library repository sözleşmesi (MOD-0144). Tek yazıcı (K15); Contract ve Clause koleksiyonlarını
/// sahiplenir. HER metot Tenant + LegalEntity + IsDeleted=false ile filtrelenir (implementasyon zorunluluğu —
/// multi-tenancy.md). Cross-tenant/LE → boş sonuç → handler 404 (sızıntı yok). Soft-delete zorunlu; hard delete YOK.
/// Idempotency-Key ile create/activate/createClause replay tespiti (yan etki yok). Duplicate clause lookup
/// (Category+Title) → 409. Clause IMMUTABLE (ASSUMPTION-0144-03): clause update/delete YOK.
/// </summary>
public interface IContractingRepository
{
    // ── Contract ─────────────────────────────────────────────────────────────
    /// <summary>Tenant+LE filtreli liste; opsiyonel supplierId + status filtresi (contract listContracts). MOD-0144 DL-6 (W-4):
    /// <paramref name="status"/> GÖRÜNEN durumdur — <c>Active</c> / <c>Expired</c> <paramref name="today"/> (UTC günü) ile
    /// Mongo süzgecinde türetilir (saklanan Active + EffectiveTo &lt; bugün = Expired).</summary>
    Task<IReadOnlyList<Contract>> GetAllAsync(DateOnly today, string? supplierId = null, ContractStatus? status = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5, AC-C3 / AC-C5 / AC-C7) — the server-mode page and the export read: counts and
    /// rows from the tenant + company + live-record scope, then <paramref name="criteria"/>, ordered by a key of
    /// <see cref="ContractListKeys.OrderBy"/> (then <c>_id</c>). A default body keeps the hand-written test doubles compiling;
    /// the Mongo repository is the only implementation.
    /// </summary>
    Task<ServerListPage<Contract>> ListPageAsync(ContractListCriteria criteria, ServerListOrder order, ServerListWindow window,
        CancellationToken cancellationToken = default) => throw new NotSupportedException("Server-mode list: Mongo repository only.");

    /// <summary>İç Mongo Id ile getirir (tenant+LE filtreli).</summary>
    Task<Contract?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Public ContractId kodu ile getirir (contract path {contractId}; tenant+LE filtreli).</summary>
    Task<Contract?> GetByContractIdAsync(string contractId, CancellationToken cancellationToken = default);

    /// <summary>Create Idempotency-Key ile replay tespiti (tenant+LE filtreli).</summary>
    Task<Contract?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    Task<Contract> CreateAsync(Contract entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Optimistic concurrency update (state geçişi: activate/soft-delete-hazırlık): yalnız Version ==
    /// <paramref name="expectedVersion"/> iken uygular ve Version'ı bir artırır. Version uyuşmazsa hiçbir şey yazılmaz
    /// → false → handler 409. MOD-0144 DL-6 (§21, BL-501 yol b): yazım bir Mongo işlemindedir ve yalnız yazdığında
    /// çalışan işaretli komutun merkezi denetim satırını aynı işleme enlist eder (<see cref="CreateAsync"/> da öyle).
    /// </summary>
    Task<bool> UpdateAsync(Contract entity, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>Soft delete (iç Mongo Id).</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Toplu soft delete (iç Mongo Id listesi).</summary>
    Task<int> BulkDeleteAsync(IReadOnlyList<Guid> ids, CancellationToken cancellationToken = default);

    // ── Clause library ────────────────────────────────────────────────────────
    Task<Clause> CreateClauseAsync(Clause entity, CancellationToken cancellationToken = default);

    /// <summary>Public ClauseId kodu ile getirir (tenant+LE filtreli).</summary>
    Task<Clause?> GetClauseByClauseIdAsync(string clauseId, CancellationToken cancellationToken = default);

    /// <summary>Clause create Idempotency-Key ile replay tespiti (tenant+LE filtreli).</summary>
    Task<Clause?> GetClauseByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default);

    /// <summary>Duplicate tespiti: (Category+Title) tenant+LE bazında var mı → 409 DUPLICATE_CLAUSE.</summary>
    Task<bool> ExistsClauseByCategoryTitleAsync(string category, string title, CancellationToken cancellationToken = default);

    /// <summary>Contract clause referansı doğrulama: ClauseId clause library'de var mı (tenant+LE filtreli).</summary>
    Task<bool> ExistsClauseAsync(string clauseId, CancellationToken cancellationToken = default);

    /// <summary>Clause library — opsiyonel category filtresi (tenant+LE filtreli; ClauseId sıralı).</summary>
    Task<IReadOnlyList<Clause>> ListClausesAsync(string? category = null, CancellationToken cancellationToken = default);
}

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5) — the list's filters: the supplier (exact), the statuses (any of) and the search text.
/// MOD-0144 DL-6 (W-4): the statuses are the statuses a reader SEES — <c>Active</c> / <c>Expired</c> are derived against
/// <paramref name="Today"/> (the UTC day) in the Mongo filter.</summary>
public sealed record ContractListCriteria(string? SupplierId, IReadOnlyCollection<ContractStatus> Statuses, string? Search, DateOnly Today);

/// <summary>WP-PROC-COMMON-01 DL-4 (MOD-0144 DL-5) — the keys the list may be ordered by: the screen's sortable columns.</summary>
public static class ContractListKeys
{
    public const string Default = "contractId";

    public static readonly IReadOnlyList<string> OrderBy = ["contractId", "supplierId", "title", "status", "effectiveFrom"];
}
