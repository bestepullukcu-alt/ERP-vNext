using Diten.InventoryService.Domain.Expiry.Entities;

namespace Diten.InventoryService.Application.Features.Expiry.Services;

/// <summary>
/// D-28 (FEFO-BUNDLE 1.4.0, pack §4.2 <c>ChangedBy {userId, name}</c>) — the name of the person who changed the policy, AT THE TIME of the save:
/// the central audit queue's display name (<see cref="Common.IAuditActorNames"/>) of the save's correlation id AND the same user, this company only
/// (the WP-MVP1-NAMES1 rule of RECALL 1.8.0). Nothing recorded → no name (the screen then says "unknown user"); never the id, never a live
/// directory label, so the reader needs no AuthService key. ONE queue read per answer, whatever the number of rows.
/// </summary>
public sealed class ExpiryPolicyPeople
{
    private readonly Common.IAuditActorNames _audit;
    private readonly ExpirySupport _support;

    public ExpiryPolicyPeople(Common.IAuditActorNames audit, ExpirySupport support)
    {
        _audit = audit;
        _support = support;
    }

    /// <summary>The (correlation id, user) → name book of these history rows (rows without a correlation id are never asked).</summary>
    public async Task<IReadOnlyDictionary<(Guid CorrelationId, Guid ActorId), string>> NamesAsync(
        IReadOnlyCollection<ExpiryPolicyHistoryEntry> rows, CancellationToken ct)
    {
        var keys = rows.Where(r => r.CorrelationId != Guid.Empty && r.ChangedBy != Guid.Empty)
            .Select(r => (r.CorrelationId, r.ChangedBy)).Distinct().ToList();
        return keys.Count == 0
            ? new Dictionary<(Guid, Guid), string>()
            : await _audit.NamesAsync(keys, _support.LegalEntityId, ct);
    }

    public static ExpiryPolicyHistoryEntryDto Named(ExpiryPolicyHistoryEntry row, IReadOnlyDictionary<(Guid CorrelationId, Guid ActorId), string> names)
    {
        var dto = ExpiryMapping.History(row);
        return names.TryGetValue((row.CorrelationId, row.ChangedBy), out var name) ? dto with { ChangedBy = dto.ChangedBy with { Name = name } } : dto;
    }

    /// <summary>
    /// The policy's <c>updatedBy</c> named by the history rows of the policy's CURRENT version (one save writes them with one correlation id and
    /// the saving user) — a row of another version or another user never names it.
    /// </summary>
    public async Task<ExpiryPolicyDto> NamedAsync(ExpiryPolicyDto policy, ExpiryPolicy stored, IReadOnlyList<ExpiryPolicyHistoryEntry> latest, CancellationToken ct)
    {
        if (policy.UpdatedBy is null || stored.UpdatedBy is not { } user) return policy;
        var rows = latest.Where(r => r.PolicyVersion == stored.Version && r.ChangedBy == user).ToList();
        var names = await NamesAsync(rows, ct);
        var name = rows.Select(r => names.TryGetValue((r.CorrelationId, r.ChangedBy), out var n) ? n : null).FirstOrDefault(n => n is not null);
        return name is null ? policy : policy with { UpdatedBy = policy.UpdatedBy with { Name = name } };
    }
}
