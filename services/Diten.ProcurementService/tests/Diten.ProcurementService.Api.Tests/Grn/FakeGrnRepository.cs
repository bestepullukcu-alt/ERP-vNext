using Diten.ProcurementService.Domain.Entities;
using Diten.ProcurementService.Domain.Repositories;

namespace Diten.ProcurementService.Api.Tests.Grn;

/// <summary>
/// In-memory IGrnRepository test double for the MOD-0142 handler tests (<see cref="GrnBackendTests"/>). Models the PRODUCTION
/// repository's binding contract: every read/write is scoped to (TenantId, LegalEntityId, IsDeleted=false). Two instances
/// over the SAME shared store but DIFFERENT legal entities let handler tests prove cross-LE isolation.
/// The MOD-0142-FU01 conditional writes (lease, conditional delete, resolution) are measured against the REAL
/// <c>GrnRepository</c> over the test replica set (<c>Grn/Fu01</c>) — this double only keeps the older tests running.
/// </summary>
public sealed class FakeGrnRepository : IGrnRepository
{
    private readonly List<GoodsReceipt> _store;
    private readonly Guid _tenantId;
    private readonly Guid _legalEntityId;

    public FakeGrnRepository(List<GoodsReceipt> sharedStore, Guid tenantId, Guid legalEntityId)
    {
        _store = sharedStore;
        _tenantId = tenantId;
        _legalEntityId = legalEntityId;
    }

    private IEnumerable<GoodsReceipt> InScope()
        => _store.Where(x => x.TenantId == _tenantId && x.LegalEntityId == _legalEntityId);

    private IEnumerable<GoodsReceipt> Scoped() => InScope().Where(x => !x.IsDeleted);

    public Task<IReadOnlyList<GoodsReceipt>> GetAllAsync(string? poId = null, GrnStatus? status = null, CancellationToken cancellationToken = default)
    {
        var items = Scoped();
        if (!string.IsNullOrWhiteSpace(poId))
        {
            items = items.Where(x => x.PoId == poId);
        }
        if (status.HasValue)
        {
            items = items.Where(x => x.Status == status.Value);
        }
        return Task.FromResult<IReadOnlyList<GoodsReceipt>>(items.ToList());
    }

    public Task<GoodsReceipt?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Scoped().FirstOrDefault(x => x.Id == id));

    public Task<GoodsReceipt?> GetByGrnIdAsync(string grnId, CancellationToken cancellationToken = default)
        => Task.FromResult(Scoped().FirstOrDefault(x => x.GrnId == grnId));

    public Task<GoodsReceipt?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
        => Task.FromResult(Scoped().FirstOrDefault(x => x.IdempotencyKey == idempotencyKey));

    public Task<GoodsReceipt?> GetByIdempotencyKeyIncludingDeletedAsync(string idempotencyKey, CancellationToken cancellationToken = default)
        => Task.FromResult(InScope().FirstOrDefault(x => x.IdempotencyKey == idempotencyKey));

    public Task<GoodsReceipt?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(InScope().FirstOrDefault(x => x.Id == id));

    public Task<GoodsReceipt> CreateAsync(GoodsReceipt entity, CancellationToken cancellationToken = default)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.IsDeleted = false;
        entity.CreatedAt = DateTimeOffset.UtcNow;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        _store.Add(entity);
        return Task.FromResult(entity);
    }

    public Task<GoodsReceipt> CreateDraftAsync(GoodsReceipt entity, CancellationToken cancellationToken = default)
        => entity.IdempotencyKey is not null && InScope().Any(x => x.IdempotencyKey == entity.IdempotencyKey)
            ? throw new GrnIdempotencyKeyConflictException()
            : CreateAsync(entity, cancellationToken);

    public Task<bool> UpdateAsync(GoodsReceipt entity, int expectedVersion, CancellationToken cancellationToken = default)
    {
        var existing = Scoped().FirstOrDefault(x => x.Id == entity.Id && x.Version == expectedVersion);
        if (existing is null)
        {
            return Task.FromResult(false);
        }

        Replace(existing, entity, expectedVersion + 1);
        return Task.FromResult(true);
    }

    public Task<GoodsReceipt?> TryAcquireClaimAsync(Guid id, int expectedVersion, DateTimeOffset now, DateTimeOffset claimExpiresAt, CancellationToken cancellationToken = default)
    {
        var existing = Scoped().FirstOrDefault(x => x.Id == id && x.Version == expectedVersion && !x.HasLiveClaim(now));
        if (existing is null)
        {
            return Task.FromResult<GoodsReceipt?>(null);
        }

        existing.ClaimToken = Guid.NewGuid().ToString("D");
        existing.ClaimExpiresAt = claimExpiresAt;
        existing.Version += 1;
        return Task.FromResult<GoodsReceipt?>(existing);
    }

    public Task<bool> SaveClaimedAsync(GoodsReceipt entity, int expectedVersion, string claimToken, bool enlistCentralAudit, CancellationToken cancellationToken = default)
    {
        // The handler under test mutates the stored instance itself, so the lease token is compared with the one it was given.
        var existing = Scoped().FirstOrDefault(x => x.Id == entity.Id && x.Version == expectedVersion);
        if (existing is null)
        {
            return Task.FromResult(false);
        }

        Replace(existing, entity, expectedVersion + 1);
        return Task.FromResult(true);
    }

    public Task<bool> DeleteConditionalAsync(Guid id, int expectedVersion, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var existing = Scoped().FirstOrDefault(x => x.Id == id && x.Version == expectedVersion && x.IsDeletableState() && !x.HasLiveClaim(now));
        if (existing is null)
        {
            return Task.FromResult(false);
        }

        existing.IsDeleted = true;
        existing.DeletedAt = DateTimeOffset.UtcNow;
        existing.Version += 1;
        return Task.FromResult(true);
    }

    public async Task<bool> BulkDeleteConditionalAsync(IReadOnlyList<(Guid Id, int ExpectedVersion)> targets, DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        if (targets.Count == 0 || targets.Any(t => !Scoped().Any(x => x.Id == t.Id && x.Version == t.ExpectedVersion && x.IsDeletableState() && !x.HasLiveClaim(now))))
        {
            return false;
        }

        foreach (var (id, version) in targets)
        {
            await DeleteConditionalAsync(id, version, now, cancellationToken);
        }

        return true;
    }

    public Task<bool> ResolveCompensationAsync(Guid id, int expectedVersion, DateTimeOffset now, string resolvedBy, string note, CancellationToken cancellationToken = default)
    {
        var existing = Scoped().FirstOrDefault(x => x.Id == id && x.Version == expectedVersion
            && x.PostingState == GrnPostingState.CompensationBlocked && !x.HasLiveClaim(now));
        if (existing is null)
        {
            return Task.FromResult(false);
        }

        existing.PostingState = GrnPostingState.ManuallyResolved;
        existing.ResolvedBy = resolvedBy;
        existing.ResolvedAt = now;
        existing.ResolutionNote = note;
        existing.Version += 1;
        return Task.FromResult(true);
    }

    private void Replace(GoodsReceipt existing, GoodsReceipt entity, int version)
    {
        entity.TenantId = _tenantId;
        entity.LegalEntityId = _legalEntityId;
        entity.UpdatedAt = DateTimeOffset.UtcNow;
        entity.Version = version;
        if (!ReferenceEquals(existing, entity))
        {
            _store.Remove(existing);
            _store.Add(entity);
        }
    }

    // ── MOD-0142 DL-6 (additions): in memory, no transaction and no order write — the transactional behaviour is measured
    // against the real GrnRepository on the replica set (GrnPurchaseOrderLinkTests, GrnPoReceiptGuardRaceTests). ──

    private readonly Dictionary<string, int> _guards = new(StringComparer.Ordinal);

    public Task<int?> GetReceiptGuardVersionAsync(string poId, CancellationToken cancellationToken = default)
        => Task.FromResult(_guards.TryGetValue(poId, out var v) ? v : (int?)null);

    public async Task<GoodsReceipt> CreateDraftWithReceiptGuardAsync(GoodsReceipt entity, GrnReceiptGuardWrite guard, CancellationToken cancellationToken = default)
    {
        var current = _guards.TryGetValue(guard.PoId, out var v) ? v : (int?)null;
        if (current != guard.ExpectedGuardVersion)
        {
            throw new GrnReceiptGuardConflictException();
        }

        var created = await CreateDraftAsync(entity, cancellationToken);
        _guards[guard.PoId] = (current ?? 0) + 1;
        return created;
    }

    public Task<bool> SaveClaimedWithPurchaseOrderAsync(
        GoodsReceipt entity, int expectedVersion, string claimToken, GrnPurchaseOrderStatusWrite purchaseOrder, CancellationToken cancellationToken = default)
        => SaveClaimedAsync(entity, expectedVersion, claimToken, enlistCentralAudit: true, cancellationToken);
}
