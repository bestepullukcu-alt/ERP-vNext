using Diten.CrmService.Application.Features.Account.Visibility;
using DomainAccount = Diten.CrmService.Domain.Entities.Account;

namespace Diten.CrmService.Application.Tests.RowVisibility;

/// <summary>
/// MOD-0149-FU02 §17.2 — the "sees everything" double, ONLY for the pre-existing handler tests whose subject is not the row
/// visibility (their assertions stay unchanged). It answers a tenant-wide scope for both lists, so every handler takes its
/// old, unfiltered path. New visibility tests never use it: they run the real <see cref="AccountVisibility"/>.
/// </summary>
public sealed class AllSeeingAccountVisibility : IAccountVisibility
{
    public static readonly AllSeeingAccountVisibility Instance = new();

    public static readonly AccountRowScope TenantWideScope = new(
        new HashSet<Guid>(), Array.Empty<string>(), Array.Empty<string>(), VisibilityTerritoryStatuses.Unassigned,
        CompanyScopes.TenantWide, CompanyScopes.TenantWide);

    public Task<VisibilityOutcome> ScopeAsync(Guid tenantId, CancellationToken ct)
        => Task.FromResult(new VisibilityOutcome(TenantWideScope));

    public Task<bool> CanSeeAccountAsync(Guid tenantId, AccountRowScope scope, DomainAccount account, CancellationToken ct)
        => Task.FromResult(account is not null);

    public Task<IReadOnlySet<Guid>> VisibleAccountIdsAsync(
        Guid tenantId, AccountRowScope scope, IReadOnlyCollection<Guid> candidates, CancellationToken ct)
        => Task.FromResult<IReadOnlySet<Guid>>(candidates.ToHashSet());

    public Task<IReadOnlySet<Guid>> ContactIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct)
        => throw new InvalidOperationException("Tenant-wide: no contact-id set.");

    public Task<IReadOnlySet<Guid>> AccountIdsAsync(Guid tenantId, AccountRowScope scope, CancellationToken ct)
        => throw new InvalidOperationException("Tenant-wide: no account-id set.");

    public Task<bool> CanSeeContactAsync(Guid tenantId, AccountRowScope scope, Guid contactId, CancellationToken ct)
        => Task.FromResult(true);
}
