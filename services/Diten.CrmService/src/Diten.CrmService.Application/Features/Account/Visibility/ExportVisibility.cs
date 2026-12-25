namespace Diten.CrmService.Application.Features.Account.Visibility;

/// <summary>
/// MOD-0149-FU02 §3.2 / AC-29 (OD-10) — the row filters of the exports. Each export computes the scope BEFORE it reads
/// (could not ask ⇒ 503, no file — AC-38), then keeps only the caller's visible accounts / contacts; a tenant-wide list
/// keeps every row (no id set is built).
/// </summary>
public sealed class ExportVisibility
{
    private readonly IReadOnlySet<Guid>? _accounts;
    private readonly IReadOnlySet<Guid>? _contacts;

    private ExportVisibility(IReadOnlySet<Guid>? accounts, IReadOnlySet<Guid>? contacts)
    {
        _accounts = accounts;
        _contacts = contacts;
    }

    public bool SeesAccount(Guid accountId) => _accounts is null || _accounts.Contains(accountId);

    public bool SeesContact(Guid contactId) => _contacts is null || _contacts.Contains(contactId);

    /// <summary>The account-id inclusion scope for a repository list (null = tenant-wide, every account).</summary>
    public IReadOnlyCollection<Guid>? AccountIdScope => _accounts;

    /// <summary>The filters this export needs (<paramref name="accounts"/> / <paramref name="contacts"/>), or null when the
    /// company scope could not be asked.</summary>
    public static async Task<ExportVisibility?> ForAsync(
        IAccountVisibility visibility, Guid tenantId, bool accounts, bool contacts, CancellationToken ct)
    {
        if ((await visibility.ScopeAsync(tenantId, ct)).Scope is not { } scope)
        {
            return null;
        }

        var accountIds = accounts && !scope.AccountTenantWide ? await visibility.AccountIdsAsync(tenantId, scope, ct) : null;
        var contactIds = contacts && !scope.ContactTenantWide ? await visibility.ContactIdsAsync(tenantId, scope, ct) : null;
        return new ExportVisibility(accountIds, contactIds);
    }
}
