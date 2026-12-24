using Diten.CrmService.Domain.Entities;

namespace Diten.CrmService.Domain.Repositories;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid tenantId, Guid id, CancellationToken cancellationToken);

    /// <summary>Batch point-read: the active contacts for the given ids (order unspecified; missing ids simply absent).
    /// Used to resolve display names / specialties for a set of planned visits in one round-trip.</summary>
    Task<IReadOnlyList<Contact>> ListByIdsAsync(Guid tenantId, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken);

    /// <summary>Server-side paged list. <paramref name="sortBy"/> accepts "displayName"/"contactType" (both backed
    /// by a {TenantId, field} index so descending stays an index scan, never a 32MB in-memory sort); any other value
    /// falls back to DisplayName ascending. <paramref name="statuses"/>/<paramref name="contactTypes"/> are cheap
    /// stored-field IN predicates. Returns the filtered <c>Total</c> plus the tenant-wide <c>UnfilteredTotal</c>
    /// (search + chip filters ignored) for DataTables recordsTotal.</summary>
    Task<(IReadOnlyList<Contact> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? contactTypes, CancellationToken cancellationToken);

    /// <summary>MOD-0149-FU02 (§4.3) — the same list plus the caller's ROW VISIBILITY as a contact-id scope
    /// (<c>_id $in</c>, ANDed onto the tenant filter). Null = no row filter (the contact read-all key with a tenant-wide
    /// company scope: today's query); an EMPTY set = no visible contact, answered without a query (zero rows,
    /// <c>UnfilteredTotal = 0</c>). <c>UnfilteredTotal</c> is the scoped count (tenant + scope; search and chips ignored).
    /// The default refuses: only the Mongo repository answers it.</summary>
    Task<(IReadOnlyList<Contact> Items, long Total, long UnfilteredTotal)> ListAsync(
        Guid tenantId, string? search, int page, int pageSize, string? sortBy, string? sortDir,
        IReadOnlyCollection<string>? statuses, IReadOnlyCollection<string>? contactTypes,
        IReadOnlyCollection<Guid>? contactIdScope, CancellationToken cancellationToken)
        => throw new NotSupportedException("This repository does not support the contact row filter.");

    /// <summary>WP-VP-2B (R2) — the ids of the tenant's SOFT-DELETED contacts (a link to one is not an active contact).
    /// The default answers "none" for alternate implementations; production reads the ids only.</summary>
    Task<IReadOnlyCollection<Guid>> ListDeletedIdsAsync(Guid tenantId, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyCollection<Guid>>(Array.Empty<Guid>());

    /// <summary>All active contacts for the tenant (export). Soft-deleted excluded.</summary>
    Task<IReadOnlyList<Contact>> ListAllAsync(Guid tenantId, CancellationToken cancellationToken);

    Task InsertAsync(Contact contact, CancellationToken cancellationToken);

    Task UpdateAsync(Contact contact, CancellationToken cancellationToken);
}
