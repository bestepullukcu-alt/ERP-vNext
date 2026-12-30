using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Domain.Repositories;

public interface IAccountRelationshipRepository
{
    Task<AccountRelationship?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>
    /// Whether an active relationship with the same type already exists between the two accounts. When
    /// <paramref name="includeReverse"/> is true (bidirectional types) the reverse pair (Target→Source) also counts.
    /// </summary>
    Task<bool> ExistsActivePairAsync(
        Guid tenantId, Guid sourceAccountId, Guid targetAccountId, string relationshipType, bool includeReverse, Guid? excludeId, CancellationToken cancellationToken);

    /// <summary>All active relationships where the account is either source or target (for Account 360).</summary>
    Task<IReadOnlyList<AccountRelationship>> ListByAccountAsync(Guid tenantId, Guid accountId, CancellationToken cancellationToken);

    /// <summary>All active relationships for the tenant (export).</summary>
    /// <summary>WP-VP-3D (D5) — every non-deleted relationship touching one of <paramref name="accountIds"/> (as source
    /// OR target) in ONE read: the bulk twin of <see cref="ListByAccountAsync"/>. The default loops it; the Mongo
    /// repository answers with a single <c>$in</c> find.</summary>
    async Task<IReadOnlyList<AccountRelationship>> ListByAccountIdsAsync(
        Guid tenantId, IReadOnlyCollection<Guid> accountIds, CancellationToken cancellationToken)
    {
        if (accountIds is null || accountIds.Count == 0) return Array.Empty<AccountRelationship>();
        var result = new Dictionary<Guid, AccountRelationship>();
        foreach (var accountId in accountIds.Distinct())
        {
            foreach (var r in await ListByAccountAsync(tenantId, accountId, cancellationToken))
            {
                result[r.Id] = r;
            }
        }

        return result.Values.ToList();
    }

    /// <summary>MOD-0168-FU02 (XMC-001) — the non-deleted relationships of one type that START at one of <paramref name="sourceAccountIds"/>:
    /// who sells through a depot is asked for every order, and a distributor may have thousands of links that END at it. The type is compared
    /// trimmed and case-insensitively, as it is stored untouched. The default filters the bulk read; the Mongo repository asks for no more than these.</summary>
    async Task<IReadOnlyList<AccountRelationship>> ListBySourceAccountIdsAsync(
        Guid tenantId, IReadOnlyCollection<Guid> sourceAccountIds, string relationshipType, CancellationToken cancellationToken)
        => (await ListByAccountIdsAsync(tenantId, sourceAccountIds, cancellationToken))
            .Where(r => sourceAccountIds.Contains(r.SourceAccountId)
                        && string.Equals(r.RelationshipType?.Trim(), relationshipType, StringComparison.OrdinalIgnoreCase))
            .ToList();

    Task<IReadOnlyList<AccountRelationship>> ListAllAsync(Guid tenantId, CancellationToken cancellationToken);

    Task InsertAsync(AccountRelationship relationship, CancellationToken cancellationToken);

    Task UpdateAsync(AccountRelationship relationship, CancellationToken cancellationToken);
}
